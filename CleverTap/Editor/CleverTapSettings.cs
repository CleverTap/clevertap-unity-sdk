using System.IO;
using CleverTapSDK;
using CleverTapSDK.Utilities;
using UnityEngine;

namespace CleverTapSDK.Private
{
    [System.Serializable]
    public class CleverTapSettings : ScriptableObject
    {
        #region Project Settings
        public CleverTapEnvironmentKey DefaultEnvironment = CleverTapEnvironmentKey.PROD;

        public SerializableDictionary<CleverTapEnvironmentKey, CleverTapEnvironmentCredential> Environments = new SerializableDictionary<CleverTapEnvironmentKey, CleverTapEnvironmentCredential>();
        #endregion

        #region IOS Specific Settings
        /// <summary>
        /// Disable IDFV on iOS.
        /// </summary>
        public bool CleverTapDisableIDFV;

        /// <summary>
        /// Boolean whether to use auto integrate on iOS.
        /// Default value is true.
        /// </summary>
        public bool CleverTapIOSUseAutoIntegrate = true;

        /// <summary>
        /// Boolean whether to set UNUserNotificationCenter delegate on iOS.
        /// Default value is true.
        /// If set to false, you must implement the center delegate
        /// methods yourself and call the CleverTap methods.
        /// </summary>
        public bool CleverTapIOSUseUNUserNotificationCenter = true;

        /// <summary>
        /// Boolean whether to present remote notifications while app is on foreground on iOS.
        /// Default value is false. The UNNotificationPresentationOptionNone is used.
        /// If changed to true, notification will be presented using UNNotificationPresentationOptionBanner/Alert |
        /// UNNotificationPresentationOptionBadge | UNNotificationPresentationOptionSound.
        /// </summary>
        public bool CleverTapIOSPresentNotificationOnForeground;

        /// <summary>
        /// Adds a Notification Service Extension to the Xcode project so iOS pushes can show images, GIFs and video.
        /// Default value is false. Uses the CTNotificationService pod.
        /// </summary>
        public bool CleverTapIOSEnableRichPush;

        /// <summary>
        /// Adds a Notification Content Extension to the Xcode project for CleverTap push templates such as carousels.
        /// Default value is false. Uses the CTNotificationContent pod.
        /// </summary>
        public bool CleverTapIOSEnablePushTemplates;

        /// <summary>
        /// Records a Notification Viewed event when a push arrives, from the Notification Service Extension.
        /// Needs CleverTapIOSEnableRichPush. Turn on CleverTapIOSAddAppGroup too, so the event is recorded on the
        /// player's profile. Default value is false.
        /// </summary>
        public bool CleverTapIOSRecordPushImpressions;

        /// <summary>
        /// Adds the App Group group.{bundle id} to the app and the push extensions so they can share data.
        /// Used only when a push extension is turned on. Your provisioning profiles must include this App Group.
        /// Default value is false.
        /// </summary>
        public bool CleverTapIOSAddAppGroup;
        #endregion

        #region Encryption Settings
        public CleverTapEncryptionLevel EncryptionLevel = CleverTapEncryptionLevel.None;
        #endregion

        #region Other Settings
        /// <summary>
        /// Boolean whether to use your own CleverTap ID, passed in CleverTap.OnUserLogin(properties, cleverTapID).
        /// Default value is false.
        /// Writes CLEVERTAP_USE_CUSTOM_ID to the AndroidManifest.xml and CleverTapUseCustomId to the iOS Info.plist.
        /// When false, the native SDKs ignore the CleverTap ID passed to OnUserLogin.
        /// </summary>
        public bool UseCustomCleverTapId;

        /// <summary>
        /// Boolean whether the CleverTap settings should be saved to the streaming assets as JSON.
        /// Default value is false.
        /// Set this to true if you need to use the CleverTapSettings runtime.
        /// </summary>
        public bool CleverTapSettingsSaveToJSON;
        #endregion

        public override string ToString()
        {
            return $"CleverTapSettings:\n" +
                   $"CleverTap Default Environment : {DefaultEnvironment}\n" +
                   $"CleverTap Environments : {JsonUtility.ToJson(Environments)}\n" +
                   $"CleverTapDisableIDFV: {CleverTapDisableIDFV}\n" +
                   $"CleverTapIOSUseAutoIntegrate: {CleverTapIOSUseAutoIntegrate}\n" +
                   $"CleverTapIOSUseUNUserNotificationCenter: {CleverTapIOSUseUNUserNotificationCenter}\n" +
                   $"CleverTapIOSPresentNotificationOnForeground: {CleverTapIOSPresentNotificationOnForeground}\n" +
                   $"CleverTapIOSEnableRichPush: {CleverTapIOSEnableRichPush}\n" +
                   $"CleverTapIOSEnablePushTemplates: {CleverTapIOSEnablePushTemplates}\n" +
                   $"CleverTapIOSRecordPushImpressions: {CleverTapIOSRecordPushImpressions}\n" +
                   $"CleverTapIOSAddAppGroup: {CleverTapIOSAddAppGroup}\n" +
                   $"UseCustomCleverTapId: {UseCustomCleverTapId}\n" +
                   $"CleverTapSettingsSaveToJSON: {CleverTapSettingsSaveToJSON}";
        }

        public static readonly string settingsPath = Path.Combine("Assets", "CleverTapSettings.asset");
        public static readonly string jsonPath = Path.Combine(Application.streamingAssetsPath, "CleverTapSettings.json");
    }
}