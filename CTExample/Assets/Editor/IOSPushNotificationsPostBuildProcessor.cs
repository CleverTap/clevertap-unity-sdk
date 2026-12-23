using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CleverTapSDK.Private;
using CleverTapSDK.Utilities;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEditor.iOS.Xcode.Extensions;
using UnityEngine;

namespace CTExample
{
    public static class IOSPushNotificationsPostBuildProcessor
    {
        private static readonly string UserNotificationsFramework = "UserNotifications.framework";
        private static readonly string UserNotificationsUIFramework = "UserNotificationsUI.framework";
        private static readonly string IPHONEOS_DEPLOYMENT_TARGET = "IPHONEOS_DEPLOYMENT_TARGET";
        private static readonly string GCC_PREPROCESSOR_DEFINITIONS = "GCC_PREPROCESSOR_DEFINITIONS";
        private static readonly string InfoPropertyList = "Info.plist";

        private static readonly string CTExampleNotificationService = "CTExampleNotificationService";
        private static readonly string CTExampleNotificationContent = "CTExampleNotificationContent";

        private static readonly string CTNotificationServicePod = "CTNotificationService";
        private static readonly string CTNotificationServiceVersion = "1.0.0";

        private static readonly string CTNotificationContentPod = "CTNotificationContent";
        private static readonly string CTNotificationContentVersion = "2.0.0";

        private static readonly string CleverTapIOSSDKPod = "CleverTap-iOS-SDK";

        private static string TeamID => PlayerSettings.iOS.appleDeveloperTeamID;
        private static string TargetVersion => PlayerSettings.iOS.targetOSVersionString;
        private static string BundleId => Application.identifier;

        private static readonly bool SetAppGroup = true;
        private static readonly string AppGroupName = $"group.{BundleId}";

        private static readonly bool EnablePushImpressions = true;
        private static readonly string RecordPushImpressionsMacro = "RECORD_PUSH_IMPRESSIONS";

        // Must be between 40 and 50 to ensure Pods are installed, see EDM4U
        [PostProcessBuild(45)]
        public static void OnPostProcessBuild(BuildTarget target, string path)
        {
            if (target == BuildTarget.iOS)
            {
                // The SDK adds its own push extensions when they are on in CleverTap Settings; don't add a second set
                CleverTapSettings sdkSettings = AssetDatabase.LoadAssetAtPath<CleverTapSettings>(CleverTapSettings.settingsPath);
                if (sdkSettings != null && (sdkSettings.CleverTapIOSEnableRichPush || sdkSettings.CleverTapIOSEnablePushTemplates))
                {
                    // An Append build keeps the sample's extensions from an earlier build, next to the SDK's
                    PBXProject existing = new PBXProject();
                    existing.ReadFromFile(PBXProject.GetPBXProjectPath(path));
                    if (!string.IsNullOrEmpty(existing.TargetGuidByName(CTExampleNotificationService))
                        || !string.IsNullOrEmpty(existing.TargetGuidByName(CTExampleNotificationContent)))
                    {
                        throw new BuildFailedException("[CTExample] The Xcode project still has the sample's push extensions from an earlier build. Build again and choose Replace, or build into a new folder.");
                    }
                    Debug.Log("[CTExample] Push extensions are on in CleverTap Settings; skipping the sample's own extensions.");
                    if (!sdkSettings.CleverTapIOSEnableRichPush || !sdkSettings.CleverTapIOSEnablePushTemplates || !sdkSettings.CleverTapIOSRecordPushImpressions)
                    {
                        Debug.LogWarning("[CTExample] The sample's own extensions cover rich push, push templates and push impressions. Turn on all three in CleverTap Settings to keep testing all of them.");
                    }
                    return;
                }

                try
                {
                    Debug.Log("[CTExample] IOSPushNotificationsPostBuildProcessor");
                    ConfigurePushNotificationExtensions(path);
                }
                catch (Exception e)
                {
                    throw new BuildFailedException($"[CTExample] Failed to configure push notification extensions: {e.Message}");
                }
            }
        }

        private static void ConfigurePushNotificationExtensions(string pathToBuildProject)
        {
            // Add and configure the Notification Service Extenstion. Record Push Impressions if enabled.
            string notificationServiceTargetGuid = AddNotificationService(pathToBuildProject);
            // Add and configure the Notification Content Extenstion
            string notificationContentTargetGuid = AddNotificationContent(pathToBuildProject);
            // Update Podfile to add the extensions' dependencies
            AddPodsForPushNotificationExtensions(pathToBuildProject);
            // Disable the CleverTapUnityAppController in favor of the CTExampleUnityAppController which inherits from it
            DisableCleverTapAppController(pathToBuildProject);

            // If App Groups should be set, add the group to the Main target, Notification Service and Notification Content targets
            AddAppGroups(pathToBuildProject, notificationServiceTargetGuid, notificationContentTargetGuid);

            // Set the CleverTap credentials to be able to create the default instance and record the impression events
            ConfigurePushImpressionsCredentials(pathToBuildProject);
        }

        private static void DisableCleverTapAppController(string pathToBuildProject)
        {
            string projPath = PBXProject.GetPBXProjectPath(pathToBuildProject);
            PBXProject proj = new PBXProject();
            proj.ReadFromFile(projPath);
            proj.UpdateBuildProperty(proj.GetUnityFrameworkTargetGuid(), GCC_PREPROCESSOR_DEFINITIONS, new string[] { "$(inherited)", "CT_NO_APP_CONTROLLER_SUBCLASS" }, null);
            proj.WriteToFile(projPath);
        }

        private static void ConfigurePushImpressionsCredentials(string pathToBuildProject)
        {
            if (EnablePushImpressions)
            {
                CleverTapSettings settings = AssetDatabase.LoadAssetAtPath<CleverTapSettings>(CleverTapSettings.settingsPath);
                UpdatePlistWithSettings(Path.Combine(pathToBuildProject, CTExampleNotificationService), settings);
            }
        }

        private static void AddAppGroups(string pathToBuildProject, string notificationServiceTargetGuid, string notificationContentTargetGuid)
        {
            if (SetAppGroup && !string.IsNullOrEmpty(AppGroupName))
            {
                string projPath = PBXProject.GetPBXProjectPath(pathToBuildProject);
                PBXProject proj = new PBXProject();
                proj.ReadFromFile(projPath);
                string appTargetGuid = proj.GetUnityMainTargetGuid();

                AddAppGroupToProjectCapabilities(AppGroupName, projPath, proj.GetEntitlementFilePathForTarget(appTargetGuid), appTargetGuid);

                AddAppGroup(AppGroupName, pathToBuildProject, CTExampleNotificationService, notificationServiceTargetGuid);
                AddAppGroup(AppGroupName, pathToBuildProject, CTExampleNotificationContent, notificationContentTargetGuid);
            }
        }

        private static void AddPodsForPushNotificationExtensions(string pathToBuildProject)
        {
            string podfilePath = Path.Combine(pathToBuildProject, "Podfile");
            if (!File.Exists(podfilePath))
            {
                throw new BuildFailedException($"[CTExample] Podfile does not exist at path: {podfilePath}");
            }

            var lines = File.ReadAllLines(podfilePath).ToList();
            const string targetString = "target 'Unity-iPhone' do";
            var targetLineIndex = lines.FindIndex(line => line.Contains(targetString));
            if (targetLineIndex == -1)
            {
                throw new BuildFailedException($"[CTExample] Could not find '{targetString}' in Podfile.");
            }

            var notificationServiceDependencies = new List<string>
            {
                $"  target '{CTExampleNotificationService}' do",
                $"    pod '{CTNotificationServicePod}', '{CTNotificationServiceVersion}'",
                "  end",
            };

            if (EnablePushImpressions)
            {
                string iOSSDKVersion = GetCleverTapIOSSDKVersion(lines);
                if (string.IsNullOrEmpty(iOSSDKVersion))
                {
                    throw new BuildFailedException($"[CTExample] Could not find '{CleverTapIOSSDKPod}' version in Podfile.");
                }

                notificationServiceDependencies.Insert(1, $"    pod '{CleverTapIOSSDKPod}', {iOSSDKVersion}");
            }

            var dependencies = new List<string>
            {
                $"  target '{CTExampleNotificationContent}' do",
                $"    pod '{CTNotificationContentPod}', '{CTNotificationContentVersion}'",
                "  end"
            };
            dependencies.AddRange(notificationServiceDependencies);

            int insertionIndex = targetLineIndex + 1;
            lines.InsertRange(insertionIndex, dependencies);

            File.WriteAllLines(podfilePath, lines);
        }

        private static string GetCleverTapIOSSDKVersion(List<string> podfileLines)
        {
            int targetLineIndex = podfileLines.FindIndex(line => line.Contains("pod 'CleverTap-iOS-SDK'"));
            if (targetLineIndex == -1)
            {
                return string.Empty;
            }

            string line = podfileLines[targetLineIndex].Trim();
            int commaIndex = line.IndexOf(',');
            if (commaIndex == -1)
            {
                return string.Empty;
            }

            // Extract everything after the first comma
            string dependencySpec = line.Substring(commaIndex + 1).Trim();
            return dependencySpec;
        }

        private static string AddNotificationService(string pathToBuildProject)
        {
            string projPath = PBXProject.GetPBXProjectPath(pathToBuildProject);
            PBXProject proj = new PBXProject();
            proj.ReadFromFile(projPath);

            string targetGuid = proj.TargetGuidByName(CTExampleNotificationService);
            if (!string.IsNullOrEmpty(targetGuid))
            {
                return targetGuid;
            }

            string appTargetGuid = proj.GetUnityMainTargetGuid();
            string extensionTargetGuid = proj.AddAppExtension(appTargetGuid, CTExampleNotificationService, $"{BundleId}.{CTExampleNotificationService}", $"{CTExampleNotificationService}/{InfoPropertyList}");

            proj.SetTeamId(extensionTargetGuid, TeamID);

            string path = Path.Combine(pathToBuildProject, CTExampleNotificationService);
            CopyFilesToBuildFolder(path, CTExampleNotificationService);

            AddFile(proj, extensionTargetGuid, $"{CTExampleNotificationService}/{InfoPropertyList}", $"{CTExampleNotificationService}/{InfoPropertyList}", false);
            AddFile(proj, extensionTargetGuid, $"{CTExampleNotificationService}/NotificationService.h", $"{CTExampleNotificationService}/NotificationService.h");
            AddFile(proj, extensionTargetGuid, $"{CTExampleNotificationService}/NotificationService.m", $"{CTExampleNotificationService}/NotificationService.m");

            proj.AddFrameworkToProject(extensionTargetGuid, UserNotificationsFramework, true);

            proj.AddBuildProperty(extensionTargetGuid, IPHONEOS_DEPLOYMENT_TARGET, TargetVersion);

            if (EnablePushImpressions)
            {
                proj.UpdateBuildProperty(extensionTargetGuid, GCC_PREPROCESSOR_DEFINITIONS, new string[] { "$(inherited)", RecordPushImpressionsMacro }, null);
            }
            else
            {
                proj.UpdateBuildProperty(extensionTargetGuid, GCC_PREPROCESSOR_DEFINITIONS, null, new string[] { RecordPushImpressionsMacro });
            }

            proj.WriteToFile(projPath);

            return extensionTargetGuid;
        }

        private static string AddNotificationContent(string pathToBuildProject)
        {
            string projPath = PBXProject.GetPBXProjectPath(pathToBuildProject);
            PBXProject proj = new PBXProject();
            proj.ReadFromFile(projPath);

            string targetGuid = proj.TargetGuidByName(CTExampleNotificationContent);
            if (!string.IsNullOrEmpty(targetGuid))
            {
                return targetGuid;
            }

            string appTargetGuid = proj.GetUnityMainTargetGuid();
            string extensionTargetGuid = proj.AddAppExtension(appTargetGuid, CTExampleNotificationContent, $"{BundleId}.{CTExampleNotificationContent}", $"{CTExampleNotificationContent}/{InfoPropertyList}");

            proj.SetTeamId(extensionTargetGuid, TeamID);

            string path = Path.Combine(pathToBuildProject, CTExampleNotificationContent);
            CopyFilesToBuildFolder(path, CTExampleNotificationContent);

            AddFile(proj, extensionTargetGuid, $"{CTExampleNotificationContent}/{InfoPropertyList}", $"{CTExampleNotificationContent}/{InfoPropertyList}", false);
            AddFile(proj, extensionTargetGuid, $"{CTExampleNotificationContent}/NotificationViewController.h", $"{CTExampleNotificationContent}/NotificationViewController.h");
            AddFile(proj, extensionTargetGuid, $"{CTExampleNotificationContent}/NotificationViewController.m", $"{CTExampleNotificationContent}/NotificationViewController.m");
            AddFile(proj, extensionTargetGuid, $"{CTExampleNotificationContent}/Base.lproj/MainInterface.storyboard", $"{CTExampleNotificationContent}/Base.lproj/MainInterface.storyboard");

            proj.AddFrameworkToProject(extensionTargetGuid, UserNotificationsFramework, true);
            proj.AddFrameworkToProject(extensionTargetGuid, UserNotificationsUIFramework, true);

            proj.AddBuildProperty(extensionTargetGuid, IPHONEOS_DEPLOYMENT_TARGET, TargetVersion);

            proj.WriteToFile(projPath);

            return extensionTargetGuid;
        }

        private static void AddFile(PBXProject project, string targetGuid, string source, string target, bool addToBuild = true)
        {
            string guid = project.AddFile(source, target);
            if (addToBuild)
            {
                string sectionGuid = project.GetSourcesBuildPhaseByTarget(targetGuid);
                project.AddFileToBuildSection(targetGuid, sectionGuid, guid);
            }
        }

        private static void CopyFilesToBuildFolder(string destinationPath, string sourcePath)
        {
            if (!Directory.Exists(sourcePath))
            {
                throw new BuildFailedException($"[CTExample] Source directory not found: {sourcePath}");
            }

            try
            {
                if (!Directory.Exists(destinationPath))
                {
                    Directory.CreateDirectory(destinationPath);
                }

                foreach (string dirPath in Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories))
                {
                    Directory.CreateDirectory(dirPath.Replace(sourcePath, destinationPath));
                }

                foreach (string newPath in Directory.GetFiles(sourcePath, "*", SearchOption.AllDirectories))
                {
                    File.Copy(newPath, newPath.Replace(sourcePath, destinationPath), true);
                }
            }
            catch (Exception e)
            {
                throw new BuildFailedException($"[CTExample] Failed to copy files from {sourcePath} to {destinationPath}: {e.Message}");
            }
        }

        private static void AddAppGroup(string appGroup, string pathToBuildProject, string productName, string targetGuid)
        {
            string projPath = PBXProject.GetPBXProjectPath(pathToBuildProject);
            string entitlementFile = string.Format("{0}.entitlements", productName);

            AddAppGroupToProjectCapabilities(appGroup, projPath, entitlementFile, targetGuid);
        }

        private static void AddAppGroupToProjectCapabilities(string appGroup, string projPath, string entitlementFile, string targetGuid)
        {
            ProjectCapabilityManager projectCapabilityManager = new ProjectCapabilityManager(projPath, entitlementFile, targetGuid: targetGuid);
            projectCapabilityManager.AddAppGroups(new string[] { appGroup });
            projectCapabilityManager.WriteToFile();
        }

        private static void UpdatePlistWithSettings(string path, CleverTapSettings settings)
        {
            if (settings == null)
            {
                throw new BuildFailedException("[CTExample] CleverTapSettings is null. Cannot configure push impressions.");
            }

            if (settings.Environments == null || settings.Environments.Items == null)
            {
                throw new BuildFailedException("[CTExample] CleverTapSettings - Environments are not configured.");
            }

            Dictionary<CleverTapEnvironmentKey, CleverTapEnvironmentCredential> environments = settings.Environments.ToDictionary();

            if (environments.Count == 0)
            {
                throw new BuildFailedException("[CTExample] CleverTapSettings - Environments are not configured.");
            }

            if (!environments.TryGetValue(settings.DefaultEnvironment, out CleverTapEnvironmentCredential environmentValue))
            {
                throw new BuildFailedException($"[CTExample] CleverTapSettings - Environment is null or not configured for {settings.DefaultEnvironment}");
            }

            string plistPath = Path.Combine(path, InfoPropertyList);
            if (!File.Exists(plistPath))
            {
                throw new BuildFailedException($"[CTExample] Info.plist not found at: {plistPath}");
            }

            PlistDocument plist = new PlistDocument();
            plist.ReadFromString(File.ReadAllText(plistPath));

            PlistElementDict rootDict = plist.root;
            if (!string.IsNullOrWhiteSpace(environmentValue.CleverTapAccountId))
            {
                rootDict.SetString("CleverTapAccountID", environmentValue.CleverTapAccountId);
            }
            else
            {
                throw new BuildFailedException($"CleverTapAccountID has not been set.\n" +
                    $"SDK initialization will fail without this. " +
                    $"Please set it from {CleverTapSettingsWindow.ITEM_NAME} or " +
                    $"manually in the project Info.plist.");
            }

            if (!string.IsNullOrWhiteSpace(environmentValue.CleverTapAccountToken))
            {
                rootDict.SetString("CleverTapToken", environmentValue.CleverTapAccountToken);
            }
            else
            {
                throw new BuildFailedException($"CleverTapToken has not been set.\n" +
                    $"SDK initialization will fail without this. " +
                    $"Please set it from {CleverTapSettingsWindow.ITEM_NAME} or " +
                    $"manually in the project Info.plist.");
            }

            if (!string.IsNullOrWhiteSpace(environmentValue.CleverTapAccountRegion))
            {
                rootDict.SetString("CleverTapRegion", environmentValue.CleverTapAccountRegion);
            }
            if (!string.IsNullOrWhiteSpace(environmentValue.CleverTapProxyDomain))
            {
                rootDict.SetString("CleverTapProxyDomain", environmentValue.CleverTapProxyDomain);
            }
            if (!string.IsNullOrWhiteSpace(environmentValue.CleverTapSpikyProxyDomain))
            {
                rootDict.SetString("CleverTapSpikyProxyDomain", environmentValue.CleverTapSpikyProxyDomain);
            }
            rootDict.SetBoolean("CleverTapDisableIDFV", settings.CleverTapDisableIDFV);

            File.WriteAllText(plistPath, plist.WriteToString());
        }
    }
}