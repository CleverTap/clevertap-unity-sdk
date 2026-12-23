# Unity Usage


## User Profiles

#### Update User Profile(Push Profile)

```csharp
Dictionary<string, object> props = new Dictionary<string, object>();
props.Add("Name", "Jack Montana");
props.Add("DOB", DateTime.Now);
props.Add("FavouriteNumber", 33);
CleverTap.ProfilePush(props);
```

#### Set Multi Values For Key 

```csharp
List<string> stringList = new List<string>();
stringList.Add("one");
stringList.Add("two");
CleverTap.ProfileSetMultiValuesForKey("multiKey", stringList);
```

#### Remove Multi Value For Key

```csharp
List<string> stringList = new List<string>();
stringList.Add("two");
CleverTap.ProfileRemoveMultiValuesForKey("multiKey", stringList);
```

#### Add Multi Value For Key

```csharp
CleverTap.ProfileAddMultiValueForKey("multiKey", "three");
```

#### Increment a numerical value for a single-value profile property (if it exists)

```csharp
CleverTap.ProfileIncrementValueForKey("score", 10); // INTEGER PROFERTY
CleverTap.ProfileIncrementValueForKey("profit", 1.5); // DOUBLE PROPERTY
```

#### Decrement a numerical value for a single-value profile property (if it exists)

```csharp
CleverTap.ProfileDecrementValueForKey("score", 10); // INTEGER PROFERTY
CleverTap.ProfileDecrementValueForKey("profit", 1.5); // DOUBLE PROPERTY
```

#### Create a User profile when user logs in (On User Login)

```csharp
Dictionary<string, object> newProps = new Dictionary<string, object>();
newProps.Add("email", "test@test.com");
newProps.Add("Identity", "123456");
CleverTap.OnUserLogin(newProps);
```

#### Log in with your own CleverTap ID

By default CleverTap creates its own ID for each user profile. To use your own ID instead (for example your player account ID), turn on **Use Custom Clever Tap Id** in **Assets → CleverTap Settings**, rebuild the app, and pass the ID when the user logs in:

```csharp
Dictionary<string, object> newProps = new Dictionary<string, object>();
newProps.Add("Identity", "player_123");
CleverTap.OnUserLogin(newProps, "player_123");
```

The setting is applied at build time (`CLEVERTAP_USE_CUSTOM_ID` in the AndroidManifest.xml, `CleverTapUseCustomId` in the iOS Info.plist). Without it, the native SDKs ignore the ID and CleverTap keeps creating its own. There is no way to change the CleverTap ID except at login.

> **Note:** The custom ID is only used when the identity is new on this device. If `Identity` already belongs to a user who logged in before, CleverTap switches back to that user's existing CleverTap ID and ignores the one you pass.

When a new custom ID is assigned, the SDK stores it with a platform prefix: `__h` on Android and `-h` on iOS. So reading it back (for example with `ProfileGetCleverTapID()`) returns `__hplayer_123` on Android and `-hplayer_123` on iOS for `player_123`. On standalone and Editor builds the ID is ignored and a normal login is done.

#### Set Location to User Profile

```csharp
CleverTap.SetLocation(34.147785, -118.144516);
```

#### Set Locale

By default CleverTap reports the device's OS locale, which campaigns use to choose the message language. If your game has its own language setting, override it with the player's choice so campaigns follow the in-game language instead of the phone's. Use the `language_COUNTRY` format. Call it at startup with the saved choice and again whenever the player changes language.

```csharp
CleverTap.SetLocale("fr_FR");
```

Empty strings are ignored. No-op on standalone and Editor builds.

## User Events

#### Record an event  

```csharp
CleverTap.RecordEvent("My event");
```

```csharp
Dictionary<string, object> eventProperties = new Dictionary<string, object>
{
   { "Item name", "Book 1" },
   { "Product category", "books" },
   { "Price", 14.99 }
};
CleverTap.RecordEvent("Product Viewed", eventProperties);
```

#### Record Charged event

```csharp
var chargeDetails = new Dictionary<string, object>(){
    { "Amount", 53.43 },
    { "Currency", "USD" },
    { "Payment Mode", "Cash" },
    { "Date", DateTime.UtcNow },
    { "Charged ID", 24052013 }
};
var items = new List<Dictionary<string, object>> {
    new Dictionary<string, object> {
        { "Price", 24.99 },
        { "Product category", "books" },
        { "Item name", "Achieving inner zen" },
        { "Quantity", 1 }
    },
    new Dictionary<string, object> {
        { "Price", 24.99 },
        { "Product category", "books" },
        { "Item name", "Taming the chaos" },
        { "Quantity", 1 }
    },
    new Dictionary<string, object> {
        { "Price", 0.49 },
        { "Product category", "supplies" },
        { "Item name", "Ballpoint pen" },
        { "Quantity", 5 }
    },
    new Dictionary<string, object> {
        { "Price", 1 },
        { "Product category", "supplies" },
        { "Item name", "Notebook" },
        { "Quantity", 5 }
    }
};

CleverTap.RecordChargedEventWithDetailsAndItems(chargeDetails, items);
```

## Game Events

`CleverTapGameEvents` provides typed helpers for common gameplay events. Each one wraps `CleverTap.RecordEvent` with a fixed event name and property set, so events are consistent across games and group together in the CleverTap dashboard (all event names start with `GameEvent_`). Optional parameters are left out of the event when not passed.

> **Note:** These are custom events, not CleverTap system events. They work like any event you record yourself with `CleverTap.RecordEvent`. They show up with your other custom events in the dashboard and count toward your custom event limit. CleverTap doesn't treat them specially: for example, a subscription event doesn't record revenue the way a Charged event does. You can use them in segments, campaigns and reports like any other event.

#### Record a Resource Event

Currency or items earned or spent. Sent as `GameEvent_Resource` with properties `flow`, `currency`, `amount`, `category`, `item`.

```csharp
CleverTapGameEvents.RecordResourceEvent(CleverTapGameEvents.ResourceFlow.Earned, "Gems", 100f, "DailyReward", "LoginBonus");
CleverTapGameEvents.RecordResourceEvent(CleverTapGameEvents.ResourceFlow.Spent, "Coins", 250f, "Shop", "SpeedBoost");
```

#### Record a Level Event

Level progress: `Started`, `Completed` or `Failed`. Sent as `GameEvent_Level` with `status`, `world` and optional `level`, `stage`, `score`.

```csharp
CleverTapGameEvents.RecordLevelEvent(CleverTapGameEvents.LevelStatus.Started, "World1", "Level3");
CleverTapGameEvents.RecordLevelEvent(CleverTapGameEvents.LevelStatus.Completed, "World1", "Level3", score: 4200);
```

#### Record a Custom Game Event

Any other gameplay moment, with an optional numeric value. Sent as `GameEvent_Design` with `event` and optional `value`. A `Category:Action:Detail` naming style keeps these easy to filter.

```csharp
CleverTapGameEvents.RecordGameEvent("Chest:Opened:Rare", 1f);
```

#### Record an Ad Event

Ad interactions: `Shown`, `Clicked`, `Skipped`, `RewardGranted`. Sent as `GameEvent_Ad` with `action` and optional `format` (`Banner`, `Interstitial`, `RewardedVideo`, `OfferWall`, `Playable`) and `placement`.

```csharp
CleverTapGameEvents.RecordAdEvent(CleverTapGameEvents.AdEvent.RewardGranted, CleverTapGameEvents.AdFormat.RewardedVideo, "PostLevel");
```

#### Record an Error Event

In-game errors, with severity `Low`, `Medium`, `High` or `Critical`. Sent as `GameEvent_Error` with `severity` and `description`.

```csharp
CleverTapGameEvents.RecordErrorEvent(CleverTapGameEvents.ErrorSeverity.Low, "Inventory failed to load");
```

#### Record a Subscription Event

Subscription lifecycle changes: `TrialStarted`, `PaidConversion`, `Renewed`, `Cancelled`, `BillingFailed`, `Expired`, `Restored`, `Refunded`. Sent as `GameEvent_Subscription` with `status`, `product_id` and optional `price`, `currency`, `period` (`Weekly`, `Monthly`, `Yearly`).

The SDK does not listen to the App Store or Google Play itself. Call this from your own store / IAP callbacks when the subscription state changes.

```csharp
CleverTapGameEvents.RecordSubscriptionEvent(
    CleverTapGameEvents.SubscriptionStatus.PaidConversion,
    "com.mygame.premium_monthly",
    price: 4.99f,
    currency: "USD",
    period: CleverTapGameEvents.SubscriptionPeriod.Monthly);

CleverTapGameEvents.RecordSubscriptionEvent(CleverTapGameEvents.SubscriptionStatus.Cancelled, "com.mygame.premium_monthly");
```

## In-App Notifications

#### On In App Show

```csharp
CleverTap.OnCleverTapInAppNotificationShowCallback += CleverTapInAppNotificationShowCallback;
private void CleverTapInAppNotificationShowCallback(string message)
{
   Debug.Log($"InAppNotification Show callback: {message}");
}
```

#### On In App Button Click

```csharp
CleverTap.OnCleverTapInAppNotificationButtonTapped += CleverTapInAppNotificationButtonTapped;
private void CleverTapInAppNotificationButtonTapped(string message)
{
   Debug.Log($"InAppNotification ButtonTapped: {message}");
}
```

#### On Dismissed

```csharp
CleverTap.OnCleverTapInAppNotificationDismissedCallback += CleverTapInAppNotificationDismissedCallback;
private void CleverTapInAppNotificationDismissedCallback(string message)
{
   Debug.Log($"InAppNotification Dismissed callback: {message}");
}
```

## SDK Lifecycle Controls

Use `PauseSDK` and `ResumeSDK` to temporarily halt CleverTap data collection. Events recorded while the SDK is paused are **buffered in memory** and flushed automatically the moment `ResumeSDK` is called — no events are lost.

**Gaming use case:** Pause the SDK when entering an active gameplay loop where analytics overhead or incomplete mid-session events are undesirable. Resume when the player reaches a natural breakpoint — a menu screen, a lobby, an interstitial, or when the app returns to the foreground — so buffered events are sent together as a coherent batch.

```csharp
// Entering active gameplay — pause tracking
void OnGameplayStart()
{
    CleverTap.PauseSDK();
}

// Returning to menu / lobby — resume and flush buffered events
void OnGameplayEnd()
{
    CleverTap.ResumeSDK();
}
```

#### Pause SDK

```csharp
CleverTap.PauseSDK();
```

#### Resume SDK

```csharp
CleverTap.ResumeSDK();
```

## In-App Notification Controls

#### Suspend In-App Notifications

```csharp
CleverTap.SuspendInAppNotifications();
```

#### Discard In-App Notifications

```csharp
CleverTap.DiscardInAppNotifications();
```

#### Resume In-App Notifications

```csharp
CleverTap.ResumeInAppNotifications();
```

#### Dismiss PiP In-App

Programmatically dismisses a currently visible Picture-in-Picture (PiP) in-app notification.

```csharp
CleverTap.DismissPipInApp();
```

## App Inbox

#### Initialize the CleverTap App Inbox Method

```csharp
CleverTap.InitializeInbox();
Debug.Log("InboxInit started");
```

#### Show the App Inbox

Open the inbox with CleverTap's default look:

```csharp
CleverTap.ShowAppInbox(new CleverTapInboxStyleConfig());
```

Or set your own look with `CleverTapInboxStyleConfig`. Set only what you want to change; everything else keeps the default.

```csharp
var style = new CleverTapInboxStyleConfig
{
    NavBarTitle = "My App Inbox",
    NavBarTitleColor = Color.white,
    NavBarColor = new Color32(0x1E, 0x88, 0xE5, 0xFF),
    BackgroundColor = Color.white,

    // Optional tabs, one per message tag (up to 2), after a first tab with all messages
    Tabs = new List<string> { "Offers", "Rewards" },
    FirstTabTitle = "All",
    SelectedTabTextColor = Color.black,
    UnselectedTabTextColor = Color.gray,
    SelectedTabIndicatorColor = new Color32(0x1E, 0x88, 0xE5, 0xFF),

    NoMessageText = "No messages yet",
    NoMessageTextColor = Color.gray
};
CleverTap.ShowAppInbox(style);
```

| Property | What it styles | Platforms |
|---|---|---|
| `NavBarTitle`, `NavBarTitleColor` | Title in the navigation bar | Android, iOS |
| `NavBarColor` | Navigation bar background | Android, iOS |
| `BackgroundColor` | Inbox screen background | Android, iOS |
| `BackButtonColor` | Back button | Android |
| `Tabs`, `FirstTabTitle` | Tabs per message tag, and the title of the "all messages" tab | Android, iOS |
| `SelectedTabTextColor`, `UnselectedTabTextColor` | Tab text | Android, iOS |
| `SelectedTabIndicatorColor` | Selected tab highlight: underline on Android, background on iOS | Android, iOS |
| `TabBackgroundColor` | Tab bar background | Android |
| `NoMessageText`, `NoMessageTextColor` | Text shown when the inbox is empty | Android, iOS |

Colours are Unity `Color` values; transparency is ignored. The inbox opens only on Android and iOS devices; on standalone and Editor builds nothing happens.

> You can still pass the style as a `Dictionary<string, object>` or a JSON string with the same keys as before (`navBarTitle`, `selectedTabColor`, …). `CleverTapInboxStyleConfig.ToDictionary()` shows the key for each property.

#### Android: required dependencies for App Inbox

On Android, the App Inbox screen needs a few extra libraries. Add them to the `dependencies` block of your `mainTemplate.gradle` (**Project Settings → Player → Android → Publishing Settings → Custom Main Gradle Template**):

```gradle
implementation 'androidx.appcompat:appcompat:1.7.0'
implementation 'androidx.recyclerview:recyclerview:1.3.2'
implementation 'androidx.viewpager:viewpager:1.0.0'
implementation 'com.google.android.material:material:1.12.0'
implementation 'com.github.bumptech.glide:glide:4.12.0'

// Only if your inbox or in-app messages contain audio or video
implementation 'androidx.media3:media3-exoplayer:1.4.0'
implementation 'androidx.media3:media3-exoplayer-hls:1.4.0'
implementation 'androidx.media3:media3-ui:1.4.0'
```

> **Note:** From CleverTap Android SDK 9.0.0, audio and video playback uses AndroidX Media3 instead of ExoPlayer. If Media3 is missing, audio/video in-app messages are not shown and audio/video inbox messages are skipped.

#### Dismiss the App Inbox

```csharp
CleverTap.DismissAppInbox();
```

#### Get All Inbox Messages

```csharp
JSONArray jsonMessages = CleverTap.GetAllInboxMessages();
List<CleverTapInboxMessage> messages = CleverTap.GetAllInboxMessagesParsed();
```

#### Get Unread Inbox Messages

```csharp
JSONArray jsonMessages = CleverTap.GetUnreadInboxMessages();
List<CleverTapInboxMessage> messages = CleverTap.GetUnreadInboxMessagesParsed();
```

#### Get Inbox Message

```csharp
JSONClass jsonMessage = CleverTap.GetInboxMessageForId(id);
CleverTapInboxMessage message = CleverTap.GetInboxMessageForIdParsed(id);
```

#### Delete Inbox Message

```csharp
CleverTap.DeleteInboxMessageForID(id);
```

## Native Display

#### Listen for Display Units

```csharp
CleverTap.OnCleverTapNativeDisplayUnitsUpdated += (string message) => {
    JSONArray units = CleverTap.GetAllDisplayUnits();
};
```

#### Get Display Units

```csharp
JSONArray units = CleverTap.GetAllDisplayUnits();
JSONClass unit = CleverTap.GetDisplayUnitForID(unitID);
```

#### Record Display Unit Viewed / Clicked

```csharp
CleverTap.RecordDisplayUnitViewedEventForID(unitID);
CleverTap.RecordDisplayUnitClickedEventForID(unitID);
```

Display unit views count toward Native Display frequency caps, so record one view each time the unit becomes visible to the user, including when they scroll away and back to it. Don't record extra views while it stays on screen, for example when your UI refreshes or rebinds it.

#### Record Viewed / Clicked for a Single Element (e.g. a Carousel Slide)

Use these when a unit has several items and you want each one attributed separately. Get the item's attribution with `GetDisplayUnitContentMetaData` and pass it back. The properties are required, because they tell CleverTap which item the event is for:

```csharp
Dictionary<string, object> slideMeta = CleverTap.GetDisplayUnitContentMetaData(unitID, slideIndex);

CleverTap.RecordDisplayUnitElementViewedEventForID(unitID, slideMeta);   // slide came on screen
CleverTap.RecordDisplayUnitElementClickedEventForID(unitID, slideMeta);  // slide tapped
```

`GetDisplayUnitContentMetaData` returns an empty dictionary for an unknown unit or an invalid index.

#### Refresh Frequency Cap Rules

Cap rules are delivered on app launch. To request fresh rules mid-session:

```csharp
CleverTap.FetchNativeDisplayMeta();
```

The new rules arrive on a later response from CleverTap.

On standalone and Editor builds, the record and fetch APIs have no effect, and the getters return empty values: `GetAllDisplayUnits()` returns an empty `JSONArray`, `GetDisplayUnitForID()` an empty `JSONClass`, and `GetDisplayUnitContentMetaData()` an empty dictionary.

## Enable Debugging

#### Set Debug Level

```csharp
CleverTap.SetDebugLevel(CLEVERTAP_DEBUG_LEVEL);
```

## Push Notifications

#### Creating Notification Channel

```csharp
CleverTap.CreateNotificationChannel("YourChannelId", "Your Channel Name", "Your Channel Description", 5, true);
```

The last argument, `showBadge`, controls the app icon badge on Android: when it is `true`, the launcher shows a badge on the app icon while a notification from that channel is unread. Android has no API for the app to set a badge number. A push can carry its own count instead: the Android SDK reads `wzrk_bc` (badge count) and `wzrk_bi` (badge icon type) from the push payload and applies them to the notification. Whether the launcher shows a number or only a dot depends on the device. `SetApplicationIconBadgeNumber` only works on iOS.

#### Get the number of notifications in the tray

Use this to build your own badge, for example an unread indicator in your game's UI, or an app icon badge on Android with a launcher badge library of your choice. It returns how many of your app's notifications are currently shown in the notification tray (Android) or Notification Center (iOS). Dismissed notifications are not counted. A tapped notification is not counted either, unless it is set to stay in the tray after a tap; CleverTap's standard notifications are removed when tapped.

```csharp
CleverTap.GetActiveNotificationCount(count => {
    Debug.Log($"{count} notification(s) in the tray");
    // e.g. update your badge here
});
```

The result arrives in the callback. On Android, group summary notifications are not counted. On standalone and Editor builds the count is always 0. Call it again whenever you need a fresh value, for example when the app comes back to the foreground.

#### iOS: choose what happens when a push arrives during the game

By default, a push that arrives while the game is open is handled by the **Present Notification On Foreground** setting. To change it while the game runs, for example to keep pushes from interrupting a match, call:

```csharp
// During a match: no banner and no sound; the push waits in Notification Center
CleverTap.SetForegroundPushMode(CleverTapForegroundPushMode.NotificationCenterOnly);

// Back in the menus: show pushes as a banner
CleverTap.SetForegroundPushMode(CleverTapForegroundPushMode.ShowBanner);
```

| Mode | What happens |
|------|--------------|
| `ShowBanner` | Banner, sound and badge. A push the player does not tap is not kept in Notification Center. Default when the setting is on. |
| `OpenImmediately` | No banner. The push is handled as if it was tapped: its deep link opens and a Notification Clicked event is recorded. Default when the setting is off. |
| `NotificationCenterOnly` | No banner, no sound, nothing opens. The player can open the push later from Notification Center. |

The choice lasts until the app is restarted. iOS only; it does nothing on Android, standalone and Editor builds.

This works only when the SDK handles notifications, which is the default. If you turned off **CleverTapIOSUseUNUserNotificationCenter** and use your own `UNUserNotificationCenterDelegate`, this call has no effect: your delegate decides what happens to the push.

#### iOS: rich push (images, GIFs, video) and push templates

iOS needs app extensions to show images and video in a push, or CleverTap push templates such as carousels. The SDK can add them to the Xcode project for you. In **Assets > CleverTap Settings**, turn on:

| Setting | What it adds |
|---------|--------------|
| **Enable Rich Push** | A Notification Service Extension that downloads the push image, GIF or video. |
| **Enable Push Templates** | A Notification Content Extension that shows CleverTap push templates. |
| **Record Push Impressions** | Records a Notification Viewed event when a visible push with `mutable-content` set to `1` arrives. Silent pushes are not recorded. Needs **Enable Rich Push**, and **Add App Group** to record the event on the right player. |
| **Add App Group** | Adds the App Group `group.<your bundle ID>` to the app and the extensions. App Groups the app already has are kept. |

Then build for iOS. The extensions are named `CleverTapNotificationService` and `CleverTapNotificationContent`, with bundle IDs `<your bundle ID>.CleverTapNotificationService` and `<your bundle ID>.CleverTapNotificationContent`.

Before you ship:
- Each extension needs its own App ID and provisioning profile. With automatic signing and your Team ID set in Player Settings, Xcode creates them.
- If you turn on **Add App Group**, register the App Group in your Apple Developer account and include it in all three profiles.
- The extensions need iOS 15 or higher and the CocoaPods integration of the External Dependency Manager.
- If your project already adds its own push extensions, leave these settings off, or you will have two of each.
- Turn on **Add App Group** together with **Record Push Impressions**. The game uses the App Group to share the player's CleverTap ID with the extension. Without it, the event can be recorded on a different profile, for example when you use your own CleverTap IDs or when a second player logs in on the same device.
- If you turn any of these settings off later, build into a new folder or choose **Replace**. An **Append** build keeps the App Group from the previous build, and stops with an error if an extension you turned off is still in the Xcode project.
- **Record Push Impressions** always uses the account of the default environment in CleverTap Settings. If a development build switches to another environment with `SelectCleverTapEnvironmentCredential`, its push impressions still go to the default one.

#### Delete Notification Channel

```csharp
CleverTap.DeleteNotificationChannel("YourChannelId");		
```

#### Creating a group notification channel

```csharp
CleverTap.CreateNotificationChannelGroup("YourGroupId", "Your Group Name");		
```

#### Delete a group notification channel

```csharp
CleverTap.DeleteNotificationChannelGroup("YourGroupId");			
```

#### Create Notification Channel

```csharp
CleverTap.CreateNotificationChannel("YourChannelId", "Your Channel Name", "Your Channel Description", 5, true);
```

## Push Primer

### Half-Interstitial Local In-App 

```csharp
Dictionary<string, object> item = new Dictionary<string, object>();
item.Add("inAppType", "half-interstitial");
item.Add("titleText", "Get Notified");
item.Add("messageText", "Please enable notifications on your device to use Push Notifications.");
item.Add("followDeviceOrientation", true);
item.Add("positiveBtnText", "Allow");
item.Add("negativeBtnText", "Cancel");
item.Add("backgroundColor", "#FFFFFF");
item.Add("btnBorderColor", "#0000FF");
item.Add("titleTextColor", "#0000FF");
item.Add("messageTextColor", "#000000");
item.Add("btnTextColor", "#FFFFFF");
item.Add("btnBackgroundColor", "#0000FF");
item.Add("imageUrl", "https://icons.iconarchive.com/icons/treetog/junior/64/camera-icon.png");
item.Add("btnBorderRadius", "2");
item.Add("fallbackToSettings", true);

CleverTap.PromptPushPrimer(item);
```

### Alert Local In-App

```csharp
Dictionary<string, object> item = new Dictionary<string, object>();
item.Add("inAppType", "half-interstitial");
item.Add("titleText", "Get Notified");
item.Add("messageText", "Please enable notifications on your device to use Push Notifications.");
item.Add("followDeviceOrientation", true);
item.Add("fallbackToSettings", true);

CleverTap.PromptPushPrimer(item);
```

## Prompt to show hard notification permission dialog. 
### true - fallbacks to app's notification settings if permission is denied,
### false - does not fallback to app's notification settings if permission is denied

```csharp
CleverTap.PromptForPushPermission(false);
```

### Returns a boolean to indicate whether notification permission is granted or not

```csharp
bool isPushPermissionGranted = CleverTap.IsPushPermissionGranted();
```

