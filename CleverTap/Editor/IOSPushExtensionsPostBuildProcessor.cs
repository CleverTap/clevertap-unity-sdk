#if UNITY_IOS && UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CleverTapSDK.Utilities;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEditor.iOS.Xcode.Extensions;
using UnityEngine;

namespace CleverTapSDK.Private
{
    /// <summary>
    /// Adds CleverTap's iOS push extensions to the Xcode project when they are turned on in CleverTap Settings:
    /// a Notification Service Extension for images, GIFs and video (pod CTNotificationService) and a
    /// Notification Content Extension for push templates such as carousels (pod CTNotificationContent).
    /// The extension source files are generated here, so nothing has to be copied into the game's project.
    /// </summary>
    public static class IOSPushExtensionsPostBuildProcessor
    {
        public const string ServiceExtensionName = "CleverTapNotificationService";
        public const string ContentExtensionName = "CleverTapNotificationContent";

        private const string CTNotificationServicePod = "CTNotificationService";
        private const string CTNotificationServiceVersion = "1.0.0";
        private const string CTNotificationContentPod = "CTNotificationContent";
        private const string CTNotificationContentVersion = "2.0.0";
        private const string CleverTapIOSSDKPod = "CleverTap-iOS-SDK";
        // The extension pods need iOS 15
        private const string MinimumExtensionIOSVersion = "15.0";

        private const string RecordPushImpressionsMacro = "RECORD_PUSH_IMPRESSIONS";
        private const string InfoPlist = "Info.plist";
        // Read by CleverTapUnityManager.mm (app) and by the generated NotificationService.m (extension)
        private const string AppGroupPlistKey = "CleverTapUnityAppGroup";
        private const string SwiftSupportFile = "SwiftSupport.swift";
        private const string SwiftVersion = "5.0";
        private const string LogPrefix = "[CleverTap]";

        // EDM4U writes the Podfile at 40 and runs "pod install" at 50, so the Podfile must be edited in between
        [PostProcessBuild(45)]
        public static void OnPostProcessBuild(BuildTarget target, string path)
        {
            if (target != BuildTarget.iOS)
            {
                return;
            }

            CleverTapSettings settings = AssetDatabase.LoadAssetAtPath<CleverTapSettings>(CleverTapSettings.settingsPath);
            bool richPush = settings != null && settings.CleverTapIOSEnableRichPush;
            bool pushTemplates = settings != null && settings.CleverTapIOSEnablePushTemplates;

            try
            {
                CheckLeftoverTargets(path, richPush, pushTemplates);
                bool shareId = richPush && settings.CleverTapIOSRecordPushImpressions && settings.CleverTapIOSAddAppGroup;
                SetAppGroupInAppPlist(path, shareId ? AppGroup : null);
                if (!richPush && !pushTemplates)
                {
                    return;
                }
                AddPushExtensions(path, settings);
            }
            catch (BuildFailedException)
            {
                throw;
            }
            catch (Exception e)
            {
                throw new BuildFailedException($"{LogPrefix} Failed to add the iOS push extensions: {e.Message}");
            }
        }

        private static string AppGroup => $"group.{Application.identifier}";

        /// <summary>
        /// An Append build keeps the targets of the previous build and Unity cannot remove a target, so stop when an
        /// extension whose setting is now off is still in the project. It would ship in the app without its pod.
        /// </summary>
        private static void CheckLeftoverTargets(string buildPath, bool richPush, bool pushTemplates)
        {
            PBXProject proj = new PBXProject();
            proj.ReadFromFile(PBXProject.GetPBXProjectPath(buildPath));

            var leftovers = new List<string>();
            if (!richPush && !string.IsNullOrEmpty(proj.TargetGuidByName(ServiceExtensionName)))
            {
                leftovers.Add(ServiceExtensionName);
            }
            if (!pushTemplates && !string.IsNullOrEmpty(proj.TargetGuidByName(ContentExtensionName)))
            {
                leftovers.Add(ContentExtensionName);
            }
            if (leftovers.Count > 0)
            {
                throw new BuildFailedException($"{LogPrefix} {string.Join(" and ", leftovers)} is turned off in {CleverTapSettingsWindow.ITEM_NAME} but is still in the Xcode project from an earlier build. Build again and choose Replace, or build into a new folder.");
            }
        }

        /// <summary>Tells the app where to share its CleverTap ID with the service extension; null removes the key.</summary>
        private static void SetAppGroupInAppPlist(string buildPath, string appGroup)
        {
            string plistPath = Path.Combine(buildPath, InfoPlist);
            var plist = new PlistDocument();
            plist.ReadFromFile(plistPath);
            if (appGroup != null)
            {
                plist.root.SetString(AppGroupPlistKey, appGroup);
            }
            else if (!plist.root.values.Remove(AppGroupPlistKey))
            {
                return;
            }
            plist.WriteToFile(plistPath);
        }

        private static void AddPushExtensions(string buildPath, CleverTapSettings settings)
        {
            bool recordImpressions = settings.CleverTapIOSEnableRichPush && settings.CleverTapIOSRecordPushImpressions;
            if (settings.CleverTapIOSRecordPushImpressions && !settings.CleverTapIOSEnableRichPush)
            {
                Debug.LogWarning($"{LogPrefix} Record Push Impressions needs Enable Rich Push, so impressions are not recorded.");
            }
            if (recordImpressions && !settings.CleverTapIOSAddAppGroup)
            {
                Debug.LogWarning($"{LogPrefix} Record Push Impressions is on without Add App Group. The extension then cannot read the player's CleverTap ID, so Notification Viewed events can be recorded on a different profile.");
            }

            string projPath = PBXProject.GetPBXProjectPath(buildPath);
            PBXProject proj = new PBXProject();
            proj.ReadFromFile(projPath);
            string appTargetGuid = proj.GetUnityMainTargetGuid();

            var addedTargets = new List<(string name, string guid)>();
            if (settings.CleverTapIOSEnableRichPush)
            {
                WriteServiceExtensionFiles(buildPath, settings, recordImpressions);
                string guid = AddExtensionTarget(proj, appTargetGuid, ServiceExtensionName,
                    new[] { "NotificationService.h", "NotificationService.m", SwiftSupportFile },
                    new[] { "UserNotifications.framework" });
                if (recordImpressions)
                {
                    proj.UpdateBuildProperty(guid, "GCC_PREPROCESSOR_DEFINITIONS", new[] { "$(inherited)", RecordPushImpressionsMacro }, null);
                }
                else
                {
                    proj.UpdateBuildProperty(guid, "GCC_PREPROCESSOR_DEFINITIONS", null, new[] { RecordPushImpressionsMacro });
                }
                addedTargets.Add((ServiceExtensionName, guid));
            }

            if (settings.CleverTapIOSEnablePushTemplates)
            {
                WriteContentExtensionFiles(buildPath);
                string guid = AddExtensionTarget(proj, appTargetGuid, ContentExtensionName,
                    new[] { "NotificationViewController.h", "NotificationViewController.m", SwiftSupportFile, "Base.lproj/MainInterface.storyboard" },
                    new[] { "UserNotifications.framework", "UserNotificationsUI.framework" });
                addedTargets.Add((ContentExtensionName, guid));
            }

            proj.WriteToFile(projPath);

            if (settings.CleverTapIOSAddAppGroup)
            {
                AddAppGroup(buildPath, projPath, proj, appTargetGuid, addedTargets);
            }

            AddPods(buildPath, settings, recordImpressions);
            Debug.Log($"{LogPrefix} Added iOS push extensions: {string.Join(", ", addedTargets.Select(t => t.name))}");
        }

        /// <summary>Adds the extension target once; an Append build that already has it keeps it, with the current IDs.</summary>
        private static string AddExtensionTarget(PBXProject proj, string appTargetGuid, string name, string[] files, string[] frameworks)
        {
            string existing = proj.TargetGuidByName(name);
            if (!string.IsNullOrEmpty(existing))
            {
                // The bundle ID, team or iOS version may have changed since the project was generated
                SetTargetIdentity(proj, existing, name);
                return existing;
            }

            string guid = proj.AddAppExtension(appTargetGuid, name, ExtensionBundleId(name), $"{name}/{InfoPlist}");
            SetTargetIdentity(proj, guid, name);

            proj.AddFile($"{name}/{InfoPlist}", $"{name}/{InfoPlist}");
            // Add*BuildPhase returns the phase if it already exists
            string sources = proj.AddSourcesBuildPhase(guid);
            string resources = proj.AddResourcesBuildPhase(guid);
            foreach (string file in files)
            {
                string fileGuid = proj.AddFile($"{name}/{file}", $"{name}/{file}");
                if (!file.EndsWith(".h"))
                {
                    proj.AddFileToBuildSection(guid, file.EndsWith(".storyboard") ? resources : sources, fileGuid);
                }
            }

            foreach (string framework in frameworks)
            {
                proj.AddFrameworkToProject(guid, framework, true);
            }

            proj.SetBuildProperty(guid, "TARGETED_DEVICE_FAMILY", "1,2");
            proj.SetBuildProperty(guid, "SWIFT_VERSION", SwiftVersion);
            return guid;
        }

        private static string ExtensionBundleId(string name) => $"{Application.identifier}.{name}";

        private static void SetTargetIdentity(PBXProject proj, string guid, string name)
        {
            proj.SetBuildProperty(guid, "PRODUCT_BUNDLE_IDENTIFIER", ExtensionBundleId(name));
            proj.SetBuildProperty(guid, "IPHONEOS_DEPLOYMENT_TARGET", ExtensionDeploymentTarget());

            string teamId = PlayerSettings.iOS.appleDeveloperTeamID;
            if (!string.IsNullOrEmpty(teamId))
            {
                proj.SetTeamId(guid, teamId);
            }
        }

        private static string ExtensionDeploymentTarget()
        {
            string target = PlayerSettings.iOS.targetOSVersionString;
            if (Version.TryParse(target, out Version game) && Version.TryParse(MinimumExtensionIOSVersion, out Version min) && game >= min)
            {
                return target;
            }
            return MinimumExtensionIOSVersion;
        }

        private static void AddAppGroup(string buildPath, string projPath, PBXProject proj, string appTargetGuid, List<(string name, string guid)> extensions)
        {
            string appEntitlements = proj.GetEntitlementFilePathForTarget(appTargetGuid)
                ?? "Unity-iPhone/Unity-iPhone.entitlements";

            // AddAppGroups replaces the whole list, so pass the groups the game already has, e.g. for a widget.
            // The extensions only have the group added here; on an Append build after a bundle ID change it is outdated.
            var outdated = extensions.SelectMany(e => ReadAppGroups(buildPath, $"{e.name}/{e.name}.entitlements"));
            string[] appGroups = ReadAppGroups(buildPath, appEntitlements).Except(outdated).Append(AppGroup).Distinct().ToArray();
            var appCapabilities = new ProjectCapabilityManager(projPath, appEntitlements, targetGuid: appTargetGuid);
            appCapabilities.AddAppGroups(appGroups);
            appCapabilities.WriteToFile();

            foreach (var (name, guid) in extensions)
            {
                var capabilities = new ProjectCapabilityManager(projPath, $"{name}/{name}.entitlements", targetGuid: guid);
                capabilities.AddAppGroups(new[] { AppGroup });
                capabilities.WriteToFile();
            }
        }

        private static List<string> ReadAppGroups(string buildPath, string entitlementsPath)
        {
            string path = Path.Combine(buildPath, entitlementsPath);
            if (!File.Exists(path))
            {
                return new List<string>();
            }
            var plist = new PlistDocument();
            plist.ReadFromFile(path);
            return plist.root.values.TryGetValue("com.apple.security.application-groups", out PlistElement groups)
                ? groups.AsArray().values.Select(g => g.AsString()).ToList()
                : new List<string>();
        }

        private static void AddPods(string buildPath, CleverTapSettings settings, bool recordImpressions)
        {
            string podfilePath = Path.Combine(buildPath, "Podfile");
            if (!File.Exists(podfilePath))
            {
                throw new BuildFailedException($"{LogPrefix} Podfile not found at {podfilePath}. The iOS push extensions need the External Dependency Manager (CocoaPods) integration.");
            }

            var lines = File.ReadAllLines(podfilePath).ToList();
            const string appTarget = "target 'Unity-iPhone' do";
            int appTargetIndex = lines.FindIndex(l => l.Contains(appTarget));
            if (appTargetIndex == -1)
            {
                throw new BuildFailedException($"{LogPrefix} Could not find \"{appTarget}\" in the Podfile.");
            }

            var block = new List<string>();
            if (settings.CleverTapIOSEnableRichPush && !lines.Any(l => l.Contains($"target '{ServiceExtensionName}'")))
            {
                block.Add($"  target '{ServiceExtensionName}' do");
                block.Add($"    pod '{CTNotificationServicePod}', '{CTNotificationServiceVersion}'");
                if (recordImpressions)
                {
                    string sdkVersion = GetPodVersionSpec(lines, CleverTapIOSSDKPod);
                    if (string.IsNullOrEmpty(sdkVersion))
                    {
                        throw new BuildFailedException($"{LogPrefix} Could not find the {CleverTapIOSSDKPod} version in the Podfile.");
                    }
                    block.Add($"    pod '{CleverTapIOSSDKPod}', {sdkVersion}");
                }
                block.Add("  end");
            }

            if (settings.CleverTapIOSEnablePushTemplates && !lines.Any(l => l.Contains($"target '{ContentExtensionName}'")))
            {
                block.Add($"  target '{ContentExtensionName}' do");
                block.Add($"    pod '{CTNotificationContentPod}', '{CTNotificationContentVersion}'");
                block.Add("  end");
            }

            if (block.Count > 0)
            {
                // Nested in the app target, as CocoaPods expects for app extensions
                lines.InsertRange(appTargetIndex + 1, block);
                File.WriteAllLines(podfilePath, lines);
            }
        }

        /// <summary>Returns everything after the pod name on its Podfile line, e.g. '7.9.2'.</summary>
        private static string GetPodVersionSpec(List<string> podfileLines, string podName)
        {
            string line = podfileLines.FirstOrDefault(l => l.Contains($"pod '{podName}'"));
            if (line == null)
            {
                return string.Empty;
            }
            int comma = line.IndexOf(',');
            return comma == -1 ? string.Empty : line.Substring(comma + 1).Trim();
        }

        #region Generated extension files

        // Joined at run time: a line starting with '#' inside this file would be read as a C# preprocessor
        // directive when the file's own #if is off (non-iOS build targets)
        private static string Lines(params string[] lines) => string.Join("\n", lines) + "\n";

        /// <summary>
        /// The pods contain Swift code and are linked statically. Xcode only links the Swift runtime into a target
        /// that has a Swift file of its own; without one the extension fails to link (swiftCompatibility symbols).
        /// </summary>
        private static void WriteSwiftSupportFile(string dir)
        {
            File.WriteAllText(Path.Combine(dir, SwiftSupportFile),
                Lines(
                "// Generated by the CleverTap Unity SDK. Makes Xcode link the Swift runtime that the CleverTap pods need.",
                "import Foundation"));
        }

        private static void WriteServiceExtensionFiles(string buildPath, CleverTapSettings settings, bool recordImpressions)
        {
            string dir = Path.Combine(buildPath, ServiceExtensionName);
            Directory.CreateDirectory(dir);
            WriteSwiftSupportFile(dir);

            File.WriteAllText(Path.Combine(dir, "NotificationService.h"),
                Lines(
                "#import <CTNotificationService/CTNotificationService.h>",
                "",
                "@interface NotificationService : CTNotificationServiceExtension",
                "",
                "@end"));

            File.WriteAllText(Path.Combine(dir, "NotificationService.m"),
                Lines(
                "#import \"NotificationService.h\"",
                "#if RECORD_PUSH_IMPRESSIONS",
                "#import <CleverTapSDK/CleverTap.h>",
                "#endif",
                "",
                "// Generated by the CleverTap Unity SDK. Downloads and attaches push images, GIFs and video.",
                "@implementation NotificationService",
                "",
                "#if RECORD_PUSH_IMPRESSIONS",
                "// An extension has its own storage, so CleverTap would give it its own ID. Use the ID the game shared in the",
                "// App Group, so the event is recorded on the player's profile. The key is where the CleverTap SDK keeps its ID.",
                "- (void)useCleverTapIDOfApp {",
                "    NSString *appGroup = [[NSBundle mainBundle] objectForInfoDictionaryKey:@\"CleverTapUnityAppGroup\"];",
                "    NSString *accountId = [[NSBundle mainBundle] objectForInfoDictionaryKey:@\"CleverTapAccountID\"];",
                "    if (appGroup.length == 0 || accountId.length == 0) {",
                "        return;",
                "    }",
                "    NSUserDefaults *shared = [[NSUserDefaults alloc] initWithSuiteName:appGroup];",
                "    NSString *cleverTapID = [shared stringForKey:[@\"CleverTapUnityID:\" stringByAppendingString:accountId]];",
                "    if (cleverTapID.length > 0) {",
                "        NSString *key = [NSString stringWithFormat:@\"WizRocket%@:deviceId\", accountId];",
                "        [[NSUserDefaults standardUserDefaults] setObject:cleverTapID forKey:key];",
                "    }",
                "}",
                "#endif",
                "",
                "- (void)didReceiveNotificationRequest:(UNNotificationRequest *)request withContentHandler:(void (^)(UNNotificationContent * _Nonnull))contentHandler {",
                "#if RECORD_PUSH_IMPRESSIONS",
                "    [self useCleverTapIDOfApp];",
                "    // Records the Notification Viewed event for this push",
                "    [[CleverTap sharedInstance] recordNotificationViewedEventWithData:request.content.userInfo];",
                "#endif",
                "    [super didReceiveNotificationRequest:request withContentHandler:contentHandler];",
                "}",
                "",
                "@end"));

            PlistDocument plist = ExtensionPlist(ServiceExtensionName, "com.apple.usernotifications.service");
            plist.root["NSExtension"].AsDict().SetString("NSExtensionPrincipalClass", "NotificationService");
            if (recordImpressions)
            {
                AddCredentials(plist.root, settings);
                if (settings.CleverTapIOSAddAppGroup)
                {
                    // Same key as in the app's Info.plist; useCleverTapIDOfApp above reads it from the extension's own plist
                    plist.root.SetString(AppGroupPlistKey, AppGroup);
                }
            }
            File.WriteAllText(Path.Combine(dir, InfoPlist), plist.WriteToString());
        }

        private static void WriteContentExtensionFiles(string buildPath)
        {
            string dir = Path.Combine(buildPath, ContentExtensionName);
            Directory.CreateDirectory(Path.Combine(dir, "Base.lproj"));
            WriteSwiftSupportFile(dir);

            File.WriteAllText(Path.Combine(dir, "NotificationViewController.h"),
                Lines(
                "#import <CTNotificationContent/CTNotificationContent.h>",
                "",
                "@interface NotificationViewController : CTNotificationViewController",
                "",
                "@end"));

            File.WriteAllText(Path.Combine(dir, "NotificationViewController.m"),
                Lines(
                "#import \"NotificationViewController.h\"",
                "",
                "// Generated by the CleverTap Unity SDK. Shows CleverTap push templates such as carousels.",
                "@implementation NotificationViewController",
                "",
                "- (void)viewDidLoad {",
                "    [super viewDidLoad];",
                "}",
                "",
                "@end"));

            File.WriteAllText(Path.Combine(dir, "Base.lproj", "MainInterface.storyboard"),
@"<?xml version=""1.0"" encoding=""UTF-8""?>
<document type=""com.apple.InterfaceBuilder3.CocoaTouch.Storyboard.XIB"" version=""3.0"" toolsVersion=""11762"" systemVersion=""16D32"" targetRuntime=""iOS.CocoaTouch"" propertyAccessControl=""none"" useAutolayout=""YES"" useTraitCollections=""YES"" colorMatched=""YES"" initialViewController=""M4Y-Lb-cyx"">
    <device id=""retina4_7"" orientation=""portrait"">
        <adaptation id=""fullscreen""/>
    </device>
    <dependencies>
        <deployment identifier=""iOS""/>
        <plugIn identifier=""com.apple.InterfaceBuilder.IBCocoaTouchPlugin"" version=""11757""/>
        <capability name=""documents saved in the Xcode 8 format"" minToolsVersion=""8.0""/>
    </dependencies>
    <scenes>
        <!--Notification View Controller-->
        <scene sceneID=""cwh-vc-ff4"">
            <objects>
                <viewController id=""M4Y-Lb-cyx"" userLabel=""Notification View Controller"" customClass=""NotificationViewController"" sceneMemberID=""viewController"">
                    <layoutGuides>
                        <viewControllerLayoutGuide type=""top"" id=""Ft6-oW-KC0""/>
                        <viewControllerLayoutGuide type=""bottom"" id=""FKl-LY-JtV""/>
                    </layoutGuides>
                    <view key=""view"" contentMode=""scaleAspectFill"" simulatedAppContext=""notificationCenter"" id=""S3S-Oj-5AN"">
                        <rect key=""frame"" x=""0.0"" y=""0.0"" width=""320"" height=""320""/>
                        <autoresizingMask key=""autoresizingMask"" flexibleMinX=""YES"" flexibleMaxX=""YES"" flexibleMinY=""YES"" flexibleMaxY=""YES""/>
                    </view>
                    <extendedEdge key=""edgesForExtendedLayout""/>
                    <nil key=""simulatedStatusBarMetrics""/>
                    <nil key=""simulatedTopBarMetrics""/>
                    <nil key=""simulatedBottomBarMetrics""/>
                    <freeformSimulatedSizeMetrics key=""simulatedDestinationMetrics""/>
                    <size key=""freeformSize"" width=""320"" height=""320""/>
                </viewController>
                <placeholder placeholderIdentifier=""IBFirstResponder"" id=""vXp-U4-Rya"" userLabel=""First Responder"" sceneMemberID=""firstResponder""/>
            </objects>
        </scene>
    </scenes>
</document>
");

            PlistDocument plist = ExtensionPlist(ContentExtensionName, "com.apple.usernotifications.content-extension");
            PlistElementDict extension = plist.root["NSExtension"].AsDict();
            extension.SetString("NSExtensionMainStoryboard", "MainInterface");
            PlistElementDict attributes = extension.CreateDict("NSExtensionAttributes");
            // CleverTap push templates are sent with this category
            attributes.SetString("UNNotificationExtensionCategory", "CTNotification");
            attributes.SetString("UNNotificationExtensionUserInteractionEnabled", "1");
            attributes.SetBoolean("UNNotificationExtensionDefaultContentHidden", true);
            attributes.SetReal("UNNotificationExtensionInitialContentSizeRatio", 0.1f);
            File.WriteAllText(Path.Combine(dir, InfoPlist), plist.WriteToString());
        }

        private static PlistDocument ExtensionPlist(string name, string extensionPoint)
        {
            var plist = new PlistDocument();
            PlistElementDict root = plist.root;
            root.SetString("CFBundleDevelopmentRegion", "en");
            root.SetString("CFBundleDisplayName", name);
            root.SetString("CFBundleExecutable", "$(EXECUTABLE_NAME)");
            root.SetString("CFBundleIdentifier", "$(PRODUCT_BUNDLE_IDENTIFIER)");
            root.SetString("CFBundleInfoDictionaryVersion", "6.0");
            root.SetString("CFBundleName", "$(PRODUCT_NAME)");
            root.SetString("CFBundlePackageType", "XPC!");
            // App Store validation requires an extension's versions to match the app's
            root.SetString("CFBundleShortVersionString", PlayerSettings.bundleVersion);
            root.SetString("CFBundleVersion", PlayerSettings.iOS.buildNumber);
            root.CreateDict("NSExtension").SetString("NSExtensionPointIdentifier", extensionPoint);
            return plist;
        }

        /// <summary>The service extension creates its own CleverTap instance to record impressions, so it needs the credentials.</summary>
        private static void AddCredentials(PlistElementDict root, CleverTapSettings settings)
        {
            var environments = settings.Environments?.ToDictionary();
            if (environments == null || !environments.TryGetValue(settings.DefaultEnvironment, out CleverTapEnvironmentCredential credentials)
                || string.IsNullOrWhiteSpace(credentials.CleverTapAccountId) || string.IsNullOrWhiteSpace(credentials.CleverTapAccountToken))
            {
                throw new BuildFailedException($"{LogPrefix} Record Push Impressions needs the Account ID and Token of the default environment ({settings.DefaultEnvironment}) in {CleverTapSettingsWindow.ITEM_NAME}.");
            }

            root.SetString("CleverTapAccountID", credentials.CleverTapAccountId);
            root.SetString("CleverTapToken", credentials.CleverTapAccountToken);
            if (!string.IsNullOrWhiteSpace(credentials.CleverTapAccountRegion))
            {
                root.SetString("CleverTapRegion", credentials.CleverTapAccountRegion);
            }
            if (!string.IsNullOrWhiteSpace(credentials.CleverTapProxyDomain))
            {
                root.SetString("CleverTapProxyDomain", credentials.CleverTapProxyDomain);
            }
            if (!string.IsNullOrWhiteSpace(credentials.CleverTapSpikyProxyDomain))
            {
                root.SetString("CleverTapSpikyProxyDomain", credentials.CleverTapSpikyProxyDomain);
            }
            root.SetBoolean("CleverTapDisableIDFV", settings.CleverTapDisableIDFV);
        }

        #endregion
    }
}
#endif
