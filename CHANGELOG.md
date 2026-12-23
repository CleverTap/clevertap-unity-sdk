Change Log
==========

Version 5.7.0 *(Dec 2026)*
-------------------------------------------
- Updated to [CleverTap Android SDK v9.0.1](https://github.com/CleverTap/clevertap-android-sdk/blob/master/docs/CTCORECHANGELOG.md)
- Updated to [CleverTap iOS SDK v7.9.2](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.9.2)
- **Breaking (Android):** CleverTap Android SDK 9.0.0 no longer supports ExoPlayer. Add AndroidX Media3 (`androidx.media3:media3-exoplayer`, `media3-exoplayer-hls`, `media3-ui`) to show audio and video In-Apps and App Inbox messages; without it, audio/video In-Apps are not shown and audio/video inbox messages are deleted from the device. See `docs/Instructions-Android.md`.
- **Change (Android):** In-Apps that are still waiting to be shown when a session ends are no longer shown in the next session (CleverTap Android SDK 9.0.1, same as iOS). For example, In-Apps queued while `SuspendInAppNotifications()` was on are dropped when the app is started again, and a stopped campaign is no longer shown on later app starts.
- **Breaking (iOS):** The CleverTap iOS SDK now needs iOS 15.0 or higher (from 7.9.1). Set **Target minimum iOS Version** to 15.0.
- **Change (iOS):** CocoaPods trunk is read-only from December 2, 2026. `CleverTapDependencies.xml` now adds CleverTap's spec repo (`https://github.com/CleverTap/podspecs.git`) and the CocoaPods CDN as Podfile sources.
- **New:** `CleverTapInboxStyleConfig` and `ShowAppInbox(CleverTapInboxStyleConfig)` — style the App Inbox with typed properties and Unity `Color` values instead of a dictionary of string keys. The dictionary and JSON string overloads still work.
- **Fix (Android):** `ShowAppInbox(Dictionary<string, object>)` did nothing on Android. It now opens the inbox with the given style.
- **Fix (iOS):** `ShowAppInbox(string)` ignored the style and always showed the default look on iOS. It now applies the style, like on Android.
- **New (iOS):** `SetForegroundPushMode(CleverTapForegroundPushMode)` — choose at runtime what happens when a push arrives while the game is open: `ShowBanner` (the old behaviour with the setting on; a push the player does not tap is not kept in Notification Center), `OpenImmediately` (the old behaviour with the setting off) or `NotificationCenterOnly`, which shows no banner, plays no sound and opens nothing, and leaves the push in Notification Center. Use it to keep pushes from interrupting a match. Overrides the **Present Notification On Foreground** setting until the app restarts. Does nothing on Android, standalone and Editor builds.
- **New (iOS):** Rich push and push templates without writing Xcode code. Turn on **Enable Rich Push** (images, GIFs, video), **Enable Push Templates** (carousels and other CleverTap templates), and optionally **Record Push Impressions** and **Add App Group** in CleverTap Settings. Turn on both together, so that Notification Viewed events are recorded on the right player's profile. The SDK then adds the Notification Service and Notification Content extensions, their pods (`CTNotificationService` 1.0.0, `CTNotificationContent` 2.0.0) and the App Group to the Xcode project at build time. All are off by default. If you already add these extensions yourself, leave the settings off.
- **New:** `GetActiveNotificationCount(Action<int> callback)` — returns how many of the app's notifications are currently shown in the notification tray, so you can show your own badge or counter. Counts all the app's notifications, not only CleverTap's. On Android, group summary notifications are not counted (two notifications and their group summary return 2). Returns 0 on standalone and Editor builds.
- **New:** The SDK now registers its own name and version (`Unity`, e.g. `50700` for 5.7.0) with the native CleverTap SDKs, so CleverTap can tell which Unity SDK version sent the data. No code change needed.
- **New:** `OnUserLogin(properties, cleverTapID)` — log a user in with your own CleverTap ID (e.g. your player account ID). Turn on **Use Custom Clever Tap Id** in CleverTap Settings; it writes `CLEVERTAP_USE_CUSTOM_ID` to the AndroidManifest.xml and `CleverTapUseCustomId` to the iOS Info.plist at build time. Without the setting, the native SDKs ignore the ID. On standalone and Editor builds the ID is ignored and a normal login is done.
- **Fix (iOS):** The App Inbox `tabBackgroundColor` style key overwrote the navigation bar colour. It is Android only and is now ignored on iOS.
- **Fix:** App Inbox tab colours now work on both platforms with the same keys. iOS accepts the Android keys `selectedTabColor`, `unselectedTabColor` and `selectedTabIndicatorColor`; Android accepts the iOS keys `tabSelectedTextColor`, `tabUnSelectedTextColor` and `tabSelectedBgColor`. `firstTabTitle` is now applied on iOS too.
- **Fix (Android):** `GetInboxMessageForId()` threw an exception for an unknown or deleted message ID. It now returns an empty result (`null` for the parsed overload).
- **Fix (Android):** `GetUserEventLog()` and `GetUserEventLogCount()` with a `null` event name threw an exception instead of calling back.
- **Fix (Android):** Removed outdated copies of the CleverTap In-App and App Inbox layouts and images from the Android wrapper (from SDK 3.0.0, using pre-AndroidX classes). The native SDK's own layouts are used. If you installed the SDK by importing the `.unitypackage`, delete the old `clevertap-android-wrapper.androidlib/res` folder yourself, because a package import does not remove files.
- **Fix (Android):** The wrapper logged every callback payload (profile data, CleverTap ID, push payloads, deep links, inbox messages) to logcat, also in release builds. Payloads are now logged only when the CleverTap debug level is DEBUG or higher.
- **Docs (Android):** The push service in the integration guide is now declared with `android:exported="false"`. Firebase delivers messages through its own protected receiver, so the service does not need to be exported; exported, any app on the device could make CleverTap show a notification. Update your `AndroidManifest.xml` the same way.
- **Docs:** Listed the Android libraries the App Inbox needs (`material`, `appcompat`, `recyclerview`, `viewpager`, `glide`, Media3), in `docs/Usage.md`.
- **Docs:** `SetApplicationIconBadgeNumber()` is iOS only. On Android, the app icon badge is turned on per channel with the `showBadge` argument of `CreateNotificationChannel()`, and a push can set its own count with the `wzrk_bc` payload key.

Version 5.6.0 *(Oct 2026)*
-------------------------------------------
- Updated to [CleverTap Android SDK v8.5.0](https://github.com/CleverTap/clevertap-android-sdk/blob/master/docs/CTCORECHANGELOG.md)
- Updated to [CleverTap iOS SDK v7.9.0](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.9.0)
- **New:** `CleverTapGameEvents` — typed gameplay event helpers that wrap `RecordEvent`: `RecordResourceEvent`, `RecordLevelEvent`, `RecordGameEvent`, `RecordAdEvent` and `RecordErrorEvent`, sent as `GameEvent_Resource`, `GameEvent_Level`, `GameEvent_Design`, `GameEvent_Ad` and `GameEvent_Error`.
- **New:** `CleverTapGameEvents.RecordSubscriptionEvent()` — typed subscription lifecycle events (`TrialStarted`, `PaidConversion`, `Renewed`, `Cancelled`, `BillingFailed`, `Expired`, `Restored`, `Refunded`) with optional price, currency and period, sent as `GameEvent_Subscription`. Call it from your own store/IAP callbacks.
- **New:** `SetLocale(string)` — overrides the locale CleverTap reports for the user (e.g. `"fr_FR"`), so campaigns follow an in-game language choice instead of the device language. No-op on standalone and Editor builds.
- **New:** `RecordDisplayUnitElementViewedEventForID()`, `RecordDisplayUnitElementClickedEventForID()` and `GetDisplayUnitContentMetaData()` — per-element (e.g. carousel slide) view and click attribution for Native Display units. Pass the element's `GetDisplayUnitContentMetaData()` result as the properties. On standalone and Editor builds the record APIs have no effect and `GetDisplayUnitContentMetaData()` returns an empty dictionary.
- **New:** `FetchNativeDisplayMeta()` — requests fresh Native Display frequency-cap rules mid-session. No-op on standalone and Editor builds.
- **Behaviour change:** `RecordDisplayUnitViewedEventForID()` now counts toward Native Display frequency caps (from the native SDKs). Record one view each time the unit becomes visible (including scrolling back to it), not on UI refreshes or rebinds while it stays on screen.
- **Behaviour change:** The App-Launch In-App can now wait up to 3 seconds for personalized (recommendations) content before it is shown, so only one In-App is displayed (from the native SDKs).
- **New:** Added a `CleverTap.Editor` assembly definition, so projects that organise their code in assembly definitions can reference CleverTap's Editor scripts (e.g. `CleverTapSettings`). Also declared the package's dependency on the built-in `com.unity.modules.unitywebrequest` module ([#259](https://github.com/CleverTap/clevertap-unity-sdk/pull/259), thanks [@gustavopsantos](https://github.com/gustavopsantos)). `CleverTapSettings.settingsPath`, `CleverTapSettings.jsonPath` and `CleverTapSettingsWindow.ITEM_NAME` are now `public`, so custom Editor build scripts (e.g. the sample's iOS push-impressions post-build processor) can still load CleverTap settings now that the Editor code is in its own assembly.
- **Fix:** `GetInboxMessageUnreadCount()` returned the total inbox message count on Android instead of the unread count.

Version 5.5.6 *(Sep 2026)*
-------------------------------------------
- Updated to [CleverTap iOS SDK v7.8.2](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.8.2)
- **New:** `SetPushTokenAsString(string)` — exposes the iOS APNs token setter through the full Unity call chain, allowing developers to pass a push token string directly without converting to `NSData` first.
- **New:** `CleverTapEncryptionLevel` setting in CleverTap Settings — configure PII field encryption level at build time (`None`, `Medium`, `High`). Written to `AndroidManifest.xml` (`CLEVERTAP_ENCRYPTION_LEVEL`) and iOS `Info.plist` (`CleverTapEncryptionLevel`) automatically during post-build. No runtime API changes needed.
- **Fix:** Native (Editor/PC/Mac/WebGL) event queue thread safety — all `eventsQueue` mutations are now protected by a dedicated lock. The in-flight batch is snapshotted before `await` so concurrent `QueueEvent` calls during network dispatch are never silently dropped or double-sent. Flush ownership (`isInFlushProcess`) check-and-set is now atomic, closing the race between timer-triggered and `SetOffline`-triggered flushes. The `StopTimer` race that could strand queued events is eliminated; `QueueEvent` now owns all timer restarts.
- **Fix:** Native event queue — app fields (`USE_IP`, `NETWORK_TYPE`, `CONNECTED_TO_WIFI`) were cached indefinitely; they are now invalidated and rebuilt whenever `EnableNetworkInfoReporting` changes, preventing stale privacy-sensitive fields after disabling network reporting.
- **Fix:** Native event queue — after `OnUserLogin` switches to a new profile, the validator-dependent event builders (`RaisedEvent`, `Profile`, `Notification`) are now rebuilt immediately with the new validator, preventing events from being validated against the previous user's discard list.
- **Fix:** Native event queue — `isInFlushProcess` was not reset on the exception drop path, permanently blocking all future flushes after any unretryable exception.
- **Fix:** String variable defaults containing quotes or backslashes were corrupted on iOS — `defineVar:withString:` now uses `NSJSONSerialization` to decode the default value instead of raw substring stripping. A null default (`"null"` fragment) is now handled explicitly rather than producing garbage output.
- **Fix:** String variables on Android whose server value itself parses as valid JSON were deserialized to the wrong type. The raw JSON representation is now preserved in that case.
- **Fix:** `AndroidVar.Value` and `IOSVar.Value` no longer crash when a dictionary variable is defined with a null default — `FillInValues` is skipped safely when the local value is null.
- **Fix:** String variable values with inner quotes or backslashes were serialized incorrectly on Android — the Java wrapper now uses `JSONObject.quote()` instead of manual string concatenation.
- **Fix:** Log prefix corrected from `[CTExample]` to `[CleverTap]` in `AndroidProjectPostProcessor` and `IOSPostBuildProcessor`.
- **Documentation correction:** The effective minimum Android API level for Unity projects using this plugin is 26, not 23. The `AndroidProjectPostProcessor` has always enforced `minSdk 26` in generated Gradle files (since Android SDK 8.x was integrated). The v5.5.4 entry stating API 23 reflected only the CleverTap Android SDK's own requirement; the Unity-generated Gradle configuration has enforced API 26 since that integration. No behaviour changed in this release.

Version 5.5.5 *(Aug 2026)*
-------------------------------------------
- Updated to [CleverTap Android SDK v8.4.1](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev8.4.1)
- Updated to [CleverTap iOS SDK v7.8.1](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.8.1)
- **New:** `PauseSDK()` / `ResumeSDK()` — pause and resume all CleverTap event tracking and network operations. Events recorded while paused are buffered in the queue and flushed automatically on resume. Supported on Android, iOS, and Unity Native (Editor/PC/Mac/WebGL).
- **New:** `DismissPipInApp()` — dismisses the currently visible Picture-in-Picture (PiP) in-app notification, freeing the display slot for the next queued in-app. No-op on Native/Editor.
- **New (QA):** Tap-to-open factory variable files in the example app opens `.json` variable files directly from the device on Android and iOS. Desktop/Editor fallback uses `Application.OpenURL`.
- **Fix:** [#253](https://github.com/CleverTap/clevertap-unity-sdk/issues/253) `SetOffline` had no effect on Android — the `setOffline` method was missing from the Java wrapper (`CleverTapUnityPlugin.java`), causing the JNI call to silently fail. The method is now implemented and correctly delegates to the native CleverTap Android SDK.
- **Fix:** [#252](https://github.com/CleverTap/clevertap-unity-sdk/issues/252) Crash on second Play session in Unity Editor when **Domain Reload** is disabled — static factory fields (`BindingFactory`, `VariableFactory`, `CustomTemplatesFactory`, `InAppsFactory`) survived the domain but the GameObjects they referenced were destroyed. A `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]` hook in `CleverTap.cs` now resets all factories in dependency order at the start of every Play session, preventing stale object references.

Version 5.5.4 *(June 2026)*
-------------------------------------------
- Updated to [CleverTap Android SDK v8.3.0](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev8.3.0)
- Updated to [CleverTap iOS SDK v7.7.1](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.7.1)
- **New:** `FetchInbox()` — triggers an on-demand App Inbox refresh from the server (limited to once every 5 minutes). Subscribe to `OnCleverTapFetchInboxCallback` to receive the success/failure result.
- **New:** `Unmute()` (Android) — resumes SDK event tracking and network operations without waiting for the backend-set mute period to expire.
- **Fix:** `OnUserLogin` — profile properties (email, name, etc.) passed when switching to a new user are no longer silently dropped. They are now reliably pushed after the App Launched server acknowledgement.
- **Breaking Change:** Minimum supported Android API level is now 23, as required by CleverTap Android SDK v8.1.0+. Apps targeting API level below 23 cannot integrate this version.

Version 5.5.3 *(14 April, 2026)*
-------------------------------------------
- Updated to [CleverTap Android SDK v8.0.0](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev8.0.0)
- Updated to [CleverTap iOS SDK v7.5.1](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.5.1)
- **Unity Build Support:** Automated Android build fixes via `AndroidProjectPostProcessor` — injects namespace into generated `build.gradle` for AGP 8.x compatibility, strips duplicate Unity classes from androidlib JAR, and correctly compiles wrapper Java sources alongside `unityLibrary`.
- Fix: `SetDebugLevel` was a not working on desktop/editor builds. Now correctly routes to `CleverTapLogger` — use `-1` to disable all logs, `0` for errors only, `1,2,3` for debug.
- Fix: `DllNotFoundException` for SQLite on Unity 2021 — corrected `.meta` file platform assignments to use `serializedVersion: 2` list format with proper OS targeting.

Version 5.5.2 *(13 February, 2026)*
-------------------------------------------
- Fix: [#243](https://github.com/CleverTap/clevertap-unity-sdk/issues/243)
- **Nested Objects Ingestion:** Adds support for ingestion of nested objects in both event and profile properties
- Updated to [CleverTap Android SDK v7.8.0](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev7.8.0)
- Updated to [CleverTap iOS SDK v7.5.0](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.5.0)

Version 5.5.1 *(02 February, 2026)*
-------------------------------------------
- Fix: IOSPostBuildProcessor excluded on iOS, now included for a build. [#240](https://github.com/CleverTap/clevertap-unity-sdk/issues/240)
- GetVariants method support added

Version 5.5.0 *(22 January, 2026)*
-------------------------------------------
- BREAKING CHANGES - [Multi-Environment Settings](docs/multi-environment-crendential-support.md)
- Updated x64 and x86 sqlite3.dll binaries and updated their .meta files - SQLite version has been updated to 3.51.1 (latest).
- Updated to [CleverTap Android SDK v7.7.1](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev7.7.1)
- Updated to [CleverTap iOS SDK v7.4.1](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.4.1)
- Track app launch event processing state - Queue Custom Events

Version 5.4.0 *(25 November, 2025)*
-------------------------------------------
- Improved JSON Handling: Platform string variables that contain JSON data are now correctly detected and returned as proper JSON objects instead of plain quoted strings.
- Unity 2021 Compatibility in UnityNativeRequest: Added support for Unity 2021* by including the required using System.Text; directive.
- Updated to [CleverTap Android SDK v7.7.0](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev7.7.0)
- Updated to [CleverTap iOS SDK v7.4.0](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.4.0)

Version 5.3.7 *(3 November, 2025)*
-------------------------------------------
- Added - "Preserve" attribute to address IL2CPP stripping of non-referenced property setters in UnityNativeEventDBEntry.
- Updated to [CleverTap Android SDK v7.6.0](https://github.com/CleverTap/clevertap-android-sdk/tree/corev7.6.0_ptv2.2.0)
- Updated to [CleverTap iOS SDK v7.3.4](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.3.4)

Version 5.3.6 *(8 October, 2025)*
-------------------------------------------
- Aligned AndroidPlatformBinding by linking Native Display methods from androidlib to C#, ensuring consistent CleverTap SDK behavior across platforms.

Version 5.3.5 *(6 October, 2025)*
-------------------------------------------
- Fix: Added internal Path property in UnityNativeRequest to resolve request.Path access issue [#218](https://github.com/CleverTap/clevertap-unity-sdk/issues/218)

Version 5.3.4 *(23 September, 2025)*
-------------------------------------------
- Introduced enhanced setOptOut(boolean userOptOut, boolean allowSystemEvents) overload for finer control over system events.

Version 5.3.3 *(15 September, 2025)*
-------------------------------------------
- Updated to [CleverTap Android SDK v7.5.2](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev7.5.2)
- Updated to [CleverTap iOS SDK v7.3.3](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.3.3)

Version 5.3.2 *(1 September, 2025)*
-------------------------------------------
- Updated to [CleverTap Android SDK v7.5.1](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev7.5.1)
- Updated to [CleverTap iOS SDK v7.3.2](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.3.2)

Version 5.3.1 *(19 August, 2025)*
-------------------------------------------
- Fix - JSON serialization to use InvariantCulture for consistent number formatting.

Version 5.3.0 *(7 August, 2025)*
-------------------------------------------
- Updated to [CleverTap Android SDK v7.5.0](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev7.5.0)
- Updated to [CleverTap iOS SDK v7.3.1](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.3.1)
- Supports - Unity Native App Inbox
- Adds support for Unity 6
- Added geofencing support with example activity for Android & iOS, including permissions and initialization.
- Enabled iOS push notification service & content extensions with sample implementations.
- Added custom in-app template sync support in Unity Editor.

Version 5.2.0 *(31 March, 2025)*
-------------------------------------------
- Unity Native Variables - allows defining and syncing Variables in Unity Editor and other builds.
- Compatibility fixes Unity Native for Unity 2021
- Compatibility fixes WebGL for Unity 6000

Version 5.1.0 *(20 March, 2025)*
-------------------------------------------
- Updated to [CleverTap iOS SDK v7.1.1](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.1.1)
- Variables Callbacks improvements
- Allow setting custom instance of CleverTap to iOS CleverTapUnityManager
- Allow custom instance of CleverTapAPI to be set to Android CleverTapUnityPlugin
- Replace Handler with Timer in Android CleverTapUnityPlugin
- Add macro to disable iOS UnityAppController subclass

Version 5.0.1 *(11 February, 2025)*
-------------------------------------------
- Fixes Android Gradle project build when building bundle/apk
- Fixes In-app messages not displayed full screen on Android
- Fixes Android empty assets copying
- Fixes iOS empty assets copying

Version 5.0.0 *(31 January, 2025)*
-------------------------------------------
- Updated to [CleverTap Android SDK v7.1.2](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev7.1.2)
- Updated to [CleverTap iOS SDK v7.1.0](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.1.0)
- Supports triggering InApps based on first-time event filtering in multiple triggers (iOS and Android SDK updates)
- Supports [Custom Code Templates](docs/CustomCodeTemplates.md)
- Improvements to Android and iOS integration and SDK initialization
- Improvements to Callbacks
- Adds `CleverTapInboxMessage` model. Adds new methods that use the model `GetAllInboxMessagesParsed`, `GetUnreadInboxMessagesParsed`, `GetInboxMessageForIdParsed`
- Adds missing Android `GetUnreadInboxMessages` and `GetInboxMessageForId` bindings
- Adds iOS `OnCleverTapPushNotificationPermissionStatusCallback` callback
- Implements `CleverTapInAppNotificationShowCallback` on iOS (available from iOS SDK update)
- Fixes iOS Push Permission Response Received message
- Adds UserEventLog methods `GetUserEventLog`, `GetUserEventLogCount`, `GetUserAppLaunchCount`, `GetUserEventLogHistory`, `GetUserLastVisitTs`
- Deprecates `EventGetDetail`, `EventGetFirstTime`, `EventGetLastTime`, `EventGetOccurrences`, `UserGetEventHistory`, `UserGetPreviousVisitTime`, `UserGetTotalVisits`
- Deprecates Product Config and Feature Flags methods

Version 4.1.0 *(13 December, 2024)*
-------------------------------------------
- Updated to [CleverTap Android SDK v7.0.3](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev7.0.3)
- Updated to [CleverTap iOS SDK v7.0.3](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/7.0.3)
- Supports triggering InApps based on user attribute changes (iOS and Android SDK updates).
- Supports custom key-value pairs for Image Interstitial and Advanced Builder (iOS and Android SDK updates).
- Supports previewing in-apps created through the new dashboard advanced builder (iOS and Android SDK updates).
- Supports launch with proxy and spiky proxy domain
- Supports file type variables
- Unity native networking improvements
- Fixes missing GetAllInboxMessages() in Android plugin
- Fixes string variables on Android always having default values
- Fixes json messages send from Android Unity plugin

Version 4.0.0 *(07 August, 2024)*
-------------------------------------------
- Added native support for WebGL, Mac and Windows platform

Version 3.1.0 *(24 April, 2024)*
-------------------------------------------
- Updated to [CleverTap Android SDK v6.2.1](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev6.2.1)
- Updated to [CleverTap iOS SDK v6.2.1](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/6.2.1)
- Added privacy manifests support for iOS.
- Supports Android 14, made it compliant with Android 14 requirements. Details [here](https://developer.android.com/about/versions/14/summary)
- Upgrades AGP to 8.2.2 for building the SDK and adds related consumer proguard rules
- Deprecates Xiaomi public methods as we are sunsetting SDK. Details [here](https://dev.mi.com/distribute/doc/details?pId=1555).

Version 3.0.0 *(15 Jan, 2024)*
-------------------------------------------
- Updated to [CleverTap Android SDK v6.0.0](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev6.0.0)
- Updated to [CleverTap iOS SDK v6.0.0](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/6.0.0)
- Support `DateTime` objects for `ProfilePush`, `OnUserLogin`, `RecordEvent` and `RecordChargedEventWithDetailsAndItems`
- Support for [Product Experiences - Remote Config/Variables](docs/Variables.md)  
- Unity Package Manager support
- CleverTap structure and interface changes:
    - Use the static `CleverTap.cs` methods. 
    - `CleverTapBinding.cs` and `CleveTapUnity.cs` are now obsolete. They are still usable with minor changes but will be removed in the future.
    - Improved mechanism to handle callbacks - add an event listener for a callback directly through the `CleverTap` static events. _No need_ to set all callbacks in the `CleverTapUnity.cs` _anymore_.
    - iOS Settings are configured from Assets -> CleverTap Settings
- CleverTap SDK uses EDM4U for dependency management

Version 2.4.2 *(24 October, 2023)*
-------------------------------------------
- Profile APIs support for multiple data types
    - Adds `OnUserLogin(Dictionary<string, object> properties)` and `ProfilePush(Dictionary<string, object> properties)`

Version 2.4.1 *(18 Sept, 2023)*
-------------------------------------------
- Updated to [CleverTap Android SDK v5.1.0](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev5.1.0_ptv1.1.0)
- Fixes push notification clicked event handling for Android 12+

Version 2.4.0 *(15 May, 2023)*
-------------------------------------------
- Adds below new public APIs to support [CleverTap Android SDK v5.0.0](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev5.0.0_ptv1.0.9)
    - `CleverTapBinding.IsPushPermissionGranted()`, `CleverTapBinding.PromptPushPrimer(object)`, `CleverTapBinding.PromptForPushPermission(boolean)`
- Adds push permission callback method `CleverTapOnPushPermissionResponseCallback` which returns true/false after user allows/denies the notification permission.
- Adds `CleverTapInAppNotificationShowCallback` to handle InApp notification shown - Only for Android.
- Adds `DeleteInboxMessagesForIDs` for deleting multiple app inbox messages by passing a collection of messageIDs.
- Adds `DeleteInboxMessageForID` for deleting single app inbox messages by passing a messageID.
- Adds `MarkReadInboxMessagesForIDs` for marking multiple app inbox messages as read messages by passing a collection of messageIDs.
- Adds `MarkReadInboxMessageForID` for marking an app inbox messages as read message by passing a messageID.

Version 2.3.1 *(13 April, 2023)*
-------------------------------------------
- Updated to [CleverTap Android SDK v4.6.9](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev4.6.9)
- Updated to [CleverTap iOS SDK v4.2.2](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/4.2.2)
- Fixes `CreateNotificationChannelWithSound`, `CreateNotificationChannelWithGroup`, `CreateNotificationChannelWithGroupAndSound` - Only for Android
- Updates the callback `CleverTapInboxItemClicked` to receive inbox item click with item payload.The `ContentPageIndex` corresponds the index of the item clicked in the list whereas the `ButtonIndex` for the App Inbox button clicked (0, 1, or 2). A value of -1 indicates the App Inbox item is clicked.
- Adds `DismissAppInbox` to dismiss the App Inbox.

Version 2.3.0 *(16 March, 2023)*
-------------------------------------------
- Updated to [CleverTap Android SDK v4.6.7](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/corev4.6.7_ptv1.0.5.1)
- Updated to [CleverTap iOS SDK v4.1.6](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/4.1.6)
- Support for Exoplayer v2.17.1 - Only for Android.
- Adds new callback `CleverTapInboxItemClicked` to receive inbox item click.
- Adds a public method `deleteInboxMessagesForIds()` for deleting multiple App Inbox messages by passing a collection of messageIDs. Please note that this is only for iOS, and NO-OP for Android as of now.

Version 2.2.0 *(14 FEB, 2022)*
-------------------------------------------
- Add public APIs for Increment/Decrement ops and InApp Controls
- Deprecates `profileGetCleverTapID()`and `profileGetCleverTapAttributionIdentifier()`.
- Adds a new public method `getCleverTapID()` as an alternative to above-deprecated methods.
- Updated to [CleverTap Android SDK v4.4.0](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/core-v4.4.0)
- Updated to [CleverTap iOS SDK v4.0.0](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/4.0.0)

Version 2.1.2 *(19 May, 2021)*
-------------------------------------------
- Updated to [CleverTap iOS SDK v3.9.4](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/3.9.4)
- Updated to [CleverTap Android SDK v4.1.1](https://github.com/CleverTap/clevertap-android-sdk/releases/tag/core-v4.1.1)
- Removed Product Experiences (Dynamic Variables) related code
- Removed pushGooglePlusPerson and profileSetGraphUser API

Version 2.1.1 *(1 February, 2021)*
-------------------------------------------
- Update iOS CleverTapPostBuildProcessor.cs to fix Project Target issue on **UNITY_2019_3_OR_NEWER**
- Updated to CleverTap Android SDK v4.0.2

Version 2.1.0 *(16 October, 2020)*
-------------------------------------------
- Supports [CleverTap iOS SDK v3.9.1](https://github.com/CleverTap/clevertap-ios-sdk/releases/tag/3.9.1)
- Supports **Major release** of [CleverTap Android SDK v4.0.0](https://github.com/CleverTap/clevertap-android-sdk/blob/master/docs/CTCORECHANGELOG.md), which will break your existing integration. Please go through [Migration guide](https://github.com/CleverTap/clevertap-android-sdk/blob/master/docs/CTV4CHANGES.md) for smooth integration.

Version 1.3.0 *(19 May, 2020)*
-------------------------------------------
- Updated to CleverTap Android SDK v3.8.0
- Updated to CleverTap iOS SDK v3.8.0

Version 2.0.1 *(19 May, 2020)*
-------------------------------------------
- Updated to CleverTap Android SDK v3.8.0
- Updated to CleverTap iOS SDK v3.8.0
- Supports Android X

Version 1.2.9 *(27 February, 2020)*
-------------------------------------------
* Updated to CleverTap Android SDK v3.6.4

Version 1.2.7 *(24 February, 2020)*
-------------------------------------------
* Updated to CleverTap Android SDK v3.6.3

Version 1.2.6 *(20 February, 2020)*
-------------------------------------------
* Bug fixes

Version 1.2.5 *(15 January, 2020)*
-------------------------------------------
* Bug fixes and performance improvement

Version 1.2.4 *(31 October, 2019)*
-------------------------------------------
* Exposed method to pass custom install referrer parameters in Android

Version 2.0.0 *(30 October, 2019)*
-------------------------------------------
* Update Play Services Resolver to support Androidx dependencies

Version 1.2.3 *(11 October, 2019)*
-------------------------------------------
* Update to CleverTap Android SDK v3.6.0
* Update to CleverTap iOS SDK v3.7.0

Version 1.2.2 *(30 May, 2019)*
-------------------------------------------
* Update to CleverTap Android SDK v3.5.1
* Update to CleverTap iOS SDK v3.5.0

Version 1.2.1 *(08 March, 2019)*
-------------------------------------------
* Update Play Services Resolver to support FCM in Android

Version 1.2.0 *(15 February, 2019)*
-------------------------------------------
* Update to CleverTap Android SDK v3.4.2
* Update to CleverTap iOS SDK v3.4.1

Version 1.1.5 *(13 November, 2018)*
-------------------------------------------
* Update to CleverTap Android SDK v3.3.2

Version 1.1.4 *(01 November, 2018)*
-------------------------------------------
* Update to CleverTap Android SDK v3.3.1
* Update to CleverTap iOS SDK v3.3.0

Version 1.1.3 *(26 September, 2018)*
-------------------------------------------
* Update to CleverTap iOS SDK v 3.2.2

Version 1.1.2 *(12 September, 2018)*
-------------------------------------------
* Update to CleverTap Android SDK v 3.2.0
* Update to CleverTap iOS SDK v 3.2.0

Version 1.1.1 *(22 May, 2018)*
-------------------------------------------
* Update to CleverTap Android SDK v 3.1.10

Version 1.1.0 *(18 May, 2018)*
-------------------------------------------
* Update to CleverTap Android SDK v 3.1.9
* Update to CleverTap iOS SDK v 3.1.7

Version 1.0.9 *(15 January, 2018)*
-------------------------------------------
* Update to CleverTap Android SDK v 3.1.8


Version 1.0.8 *(13 October, 2017)*
-------------------------------------------
* Update to CleverTap iOS SDK v 3.1.6

Version 1.0.7 *(10 October, 2017)*
-------------------------------------------
* Update to CleverTapAndroidSDK v 3.1.7

Version 1.0.6 *(21 September, 2017)*
-------------------------------------------
*(Supports CleverTap 3.1.5/3.1.6)*

Version 1.0.5 *(17 August, 2017)*
-------------------------------------------
*expose iOS pushInstallReferrerSource api to unity*

Version 1.0.4 *(18 July, 2017)*
-------------------------------------------
*add unitypackage*
*remove library aars in favor of PlayServicesResolver*

Version 1.0.3 *(30 June, 2017)*
-------------------------------------------
*(Supports CleverTap 3.1.4)*

Version 1.0.2 *(22 February, 2017)*
-------------------------------------------
*(Supports CleverTap 3.1.2)*

adds setApplicationIconBadgeNumber api

Version 1.0.1 *(30 January, 2017)*
-------------------------------------------
*(Supports CleverTap 3.1.2)*

Version 1.0.0 *(23 October, 2016)*
-------------------------------------------
*(Supports CleverTap 3.1.0)*


