
<p align="center">
    <img src="https://github.com/CleverTap/clevertap-ios-sdk/blob/master/docs/images/clevertap-logo.png" width="50%"/>
</p>


# CleverTap Unity Plugin
[![codebeat badge](https://codebeat.co/badges/f66e4e0c-4989-4caa-b0ec-ee405c30cb4d)](https://codebeat.co/projects/github-com-clevertap-clevertap-unity-sdk-master)
<a href="https://github.com/CleverTap/clevertap-unity-sdk/releases">
    <img src="https://img.shields.io/github/release/CleverTap/clevertap-unity-sdk.svg" />
</a>

## 👋 Introduction

The CleverTap Unity Plugin for Mobile Customer Engagement and Analytics solutions.

For more information check out our [website](https://clevertap.com/ "CleverTap")  and  [documentation](https://developer.clevertap.com/docs/ "CleverTap Technical Documentation").

To get started, sign up [here](https://clevertap.com/live-product-demo/).

## 📋 Prerequisites

| Requirement | Minimum |
|-------------|---------|
| Unity Editor | 2021.3 LTS |
| Android API level | 26 |
| Android compile / target SDK | 36 |
| Android Gradle Plugin (AGP) | 8.1.1 (required by CleverTap Android SDK 9.0.0) |
| iOS deployment target | 15.0 (CleverTap iOS SDK 7.9.1+) |

### ⚠️ Android — Java 17 Required

CleverTap Android SDK 8.x and 9.x use AGP (Android Gradle Plugin) 8.x, which requires **Java 17**. Unity ships with a bundled JDK 11 that will cause the Android build to fail.

**You must configure an external JDK 17 before building for Android:**

1. Install JDK 17
2. In Unity: **Preferences → External Tools → Android → JDK** — uncheck *Unity's Built-in JDK* and set the path to your JDK 17 installation

The `AndroidProjectPostProcessor` automatically patches the generated Gradle files to use `JavaVersion.VERSION_17` for all pre-Unity-6 editors (Unity 2021, 2022, 2023), but the **build toolchain itself must be invoked with Java 17** — the patch alone is not sufficient if Unity still uses JDK 11 to run Gradle.

### iOS — CocoaPods Required

iOS builds require [CocoaPods](https://cocoapods.org/) to resolve the CleverTap iOS SDK dependency. Run `pod repo update` after upgrading the iOS SDK version.

CocoaPods trunk became read-only on December 2, 2026, so new CleverTap iOS SDK versions are published to CleverTap's own spec repo. The SDK's `CleverTapDependencies.xml` adds `https://github.com/CleverTap/podspecs.git` and `https://cdn.cocoapods.org/` as Podfile sources, so EDM4U-generated Podfiles pick them up. If you maintain your own Podfile, add both lines at the top:

```ruby
source 'https://github.com/CleverTap/podspecs.git'
source 'https://cdn.cocoapods.org/'
```

The CleverTap iOS SDK needs an iOS deployment target of **15.0** or higher (**Player Settings → iOS → Target minimum iOS Version**). If other pods (for example `SDWebImage`) set a lower minimum, raise them to 15.0 in a Podfile `post_install` hook.

---

## 🛠 Installation and Setup #

You can install the CleverTap Unity SDK using the `.unitypackage` Unity package or as a local package through Unity Package Manager (UPM).

### Import the CleverTap Unity Package

1. Download the latest version of the CleverTap Unity package. Import the `.unitypackage` into your Unity Project. **Go to Assets** > **Import Package** > **Custom Package**. 
2. Add the **PlayServiceResolver** and the **ExternalDependencyManager** folders. These folders will install the **EDM4U** plugin, which automatically adds all the Android and iOS dependencies when building your project.
3. Ensure that the scripts inside the `Editor` folder are added. The `AndroidPostImport` script sets up `clevertap-android-wrapper` library for Android. `IOSPostBuildProcessor` and `AndroidProjectPostProcessor` scripts helps iOS and Android setup.

### Import the CleverTap Unity Package as a Local Dependency

Clone the latest release version of CleverTap Unity SDK. The SDK can be imported as a local package through the Unity Package Manager.

### Set Up the Unity SDK

CleverTap API can be accessed anywhere in your project by simply calling the static `CleverTap` class. _No_ need to create `GameObject` or attach _any_ script. The SDK handles the following: 

- Instantiation of platform-specific binding (iOS, Android, Native)
- Creation of `GameObject`
- Script attachment.

Use the Unity Editor CleverTap Settings dialog (_Assets -> CleverTap Settings_) to automatically set your account configuration for iOS and Android builds.

You can view your `CleverTap Account ID` and `CleverTap Account Token` from the _CleverTap Dashboard -> Settings_.

For Unity Native builds initialize the SDK with the following code:
```csharp
// Initialize CleverTap
CleverTap.LaunchWithCredentialsForRegion({YOUR_CLEVERTAP_ACCOUNT_ID}, {YOUR_CLEVERTAP_ACCOUNT_TOKEN}, {CLEVERTAP_ACCOUNT_REGION});
```

#### Callbacks

Add an event listener for a callback directly through the `CleverTap` static events.

```csharp
CleverTap.OnCleverTapDeepLinkCallback += YOUR_CALLBACK_METHOD;  
CleverTap.OnCleverTapProfileInitializedCallback += YOUR_CALLBACK_METHOD;  
CleverTap.OnCleverTapInAppNotificationButtonTapped += YOUR_CALLBACK_METHOD;
```

### iOS Instructions

iOS specific setup is described in the [iOS Instructions](/docs/Instructions-iOS.md)

### Android Instructions

Android specific setup is described in the [Android Instructions](/docs/Instructions-Android.md)

### WebGL Instructions

WebGL specific setup is described in the [WebGL Instructions](/docs/Instructions-WebGL.md)

## 💻 Example Usage #

- [See the CleverTap Unity Usage Documentation](/docs/Usage.md)

## 🎮 Gaming #

The SDK includes lifecycle controls designed for game loops:

- **PauseSDK / ResumeSDK** — Temporarily halt data collection during performance-critical gameplay. Events recorded while paused are buffered in memory and flushed automatically on resume, so no data is lost. Call `PauseSDK()` when entering an active match or level and `ResumeSDK()` when the player returns to a menu, lobby, or any screen where engagement tracking is meaningful.

```csharp
void OnGameplayStart() => CleverTap.PauseSDK();
void OnGameplayEnd()   => CleverTap.ResumeSDK(); // buffered events flush here
```

See [Usage Documentation](/docs/Usage.md#sdk-lifecycle-controls) for full details.

## 🆕 Changelog #

Check out the CleverTap Unity plugin SDK [Change Log](/CHANGELOG.md) here.

## ⁉️ Questions? #

 If you have questions or concerns, you can reach out to the CleverTap support team from the CleverTap Dashboard. 
 
**TroubleShooting Guide:** Please refer [here](docs/Troubleshooting.md) if you are facing common integration issue.
