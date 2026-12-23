using System.Collections;
using System.Collections.Generic;
using CleverTapSDK;
using UnityEngine;
using UnityEngine.UI;

namespace CTExample
{
    public class SDKPanel : MonoBehaviour
    {
        public GameObject optionsPanel;

        public GameObject messagesPanel;
        public GameObject pushPanel;

        public Button messagesButton;
        public Button pushButton;

        public Button consoleButton;
        public GameObject console;

        public Button pauseSDKButton;
        public Button resumeSDKButton;
        public Button testGameEventsButton;
        public Button testSubscriptionEventsButton;
        public Button testSetLocaleButton;
        public Button testCustomIdLoginButton;
        public Button testNotificationCountButton;
        public Button testForegroundPushModeButton;
        private CleverTapForegroundPushMode foregroundPushMode = CleverTapForegroundPushMode.OpenImmediately;

        void Start()
        {
#if !(UNITY_IOS || UNITY_ANDROID) || UNITY_EDITOR
            messagesButton.interactable = false;
#endif
#if !(UNITY_IOS || UNITY_ANDROID) || UNITY_EDITOR
            pushButton.interactable = false;
#endif
            messagesButton.onClick.AddListener(DidTapMessages);
            pushButton.onClick.AddListener(DidTapPush);
            consoleButton.onClick.AddListener(DidTapConsole);
            pauseSDKButton.onClick.AddListener(DidTapPauseSDK);
            resumeSDKButton.onClick.AddListener(DidTapResumeSDK);
            testGameEventsButton.onClick.AddListener(DidTapTestGameEvents);
            testSubscriptionEventsButton.onClick.AddListener(CallSubscriptionEvents);
            testSetLocaleButton.onClick.AddListener(CallSetLocale);
            if (testCustomIdLoginButton != null)
            {
                testCustomIdLoginButton.onClick.AddListener(CallLoginWithCustomCleverTapId);
            }
            if (testNotificationCountButton != null)
            {
                testNotificationCountButton.onClick.AddListener(CallGetActiveNotificationCount);
            }
            if (testForegroundPushModeButton != null)
            {
                testForegroundPushModeButton.onClick.AddListener(CallCycleForegroundPushMode);
            }

            Restore();
            RefreshContentHelper.RefreshContentFitters((RectTransform)transform);
        }

        public void Restore()
        {
            optionsPanel.SetActive(true);
            messagesPanel.SetActive(false);
            pushPanel.SetActive(false);
        }

        public void DidTapMessages()
        {
            optionsPanel.SetActive(false);
            messagesPanel.SetActive(true);
        }

        public void DidTapPush()
        {
            optionsPanel.SetActive(false);
            pushPanel.SetActive(true);
        }

        public void DidTapConsole()
        {
            console.SetActive(!console.activeInHierarchy);
            var text = consoleButton.GetComponentInChildren<Text>();
            text.text = console.activeInHierarchy ? "Hide Console" : "Show Console";
        }

        public void DidTapPauseSDK()
        {
            CleverTap.PauseSDK();
            Logger.Log("SDK Paused");
            Toast.Show("SDK Paused");
        }

        public void DidTapResumeSDK()
        {
            CleverTap.ResumeSDK();
            Logger.Log("SDK Resumed");
            Toast.Show("SDK Resumed");
        }

        public void DidTapTestGameEvents()
        {
            CleverTapGameEvents.RecordResourceEvent(
                CleverTapGameEvents.ResourceFlow.Earned,
                "Gems", 100f, "DailyReward", "LoginBonus");

            CleverTapGameEvents.RecordLevelEvent(
                CleverTapGameEvents.LevelStatus.Completed,
                "World1", "Level3", score: 4200);

            CleverTapGameEvents.RecordGameEvent("Chest:Opened:Rare", 1f);

            CleverTapGameEvents.RecordAdEvent(
                CleverTapGameEvents.AdEvent.RewardGranted,
                CleverTapGameEvents.AdFormat.RewardedVideo,
                "PostLevel");

            CleverTapGameEvents.RecordErrorEvent(
                CleverTapGameEvents.ErrorSeverity.Low,
                "Inventory failed to load");
        }

        public void CallSubscriptionEvents()
        {
            Logger.Log("[GameEvents] Firing 8 subscription lifecycle events...");

            const string product = "com.clevertap.premium_monthly";
            var monthly = CleverTapGameEvents.SubscriptionPeriod.Monthly;

            CleverTapGameEvents.RecordSubscriptionEvent(
                CleverTapGameEvents.SubscriptionStatus.TrialStarted, product, period: monthly);
            Logger.Log("[GameEvents] Subscription fired: status=TrialStarted period=Monthly");

            CleverTapGameEvents.RecordSubscriptionEvent(
                CleverTapGameEvents.SubscriptionStatus.PaidConversion, product, 4.99f, "USD", monthly);
            Logger.Log("[GameEvents] Subscription fired: status=PaidConversion price=4.99 currency=USD");

            CleverTapGameEvents.RecordSubscriptionEvent(
                CleverTapGameEvents.SubscriptionStatus.Renewed, product, 4.99f, "USD", monthly);
            Logger.Log("[GameEvents] Subscription fired: status=Renewed price=4.99 currency=USD");

            CleverTapGameEvents.RecordSubscriptionEvent(
                CleverTapGameEvents.SubscriptionStatus.BillingFailed, product);
            Logger.Log("[GameEvents] Subscription fired: status=BillingFailed");

            CleverTapGameEvents.RecordSubscriptionEvent(
                CleverTapGameEvents.SubscriptionStatus.Cancelled, product);
            Logger.Log("[GameEvents] Subscription fired: status=Cancelled");

            CleverTapGameEvents.RecordSubscriptionEvent(
                CleverTapGameEvents.SubscriptionStatus.Expired, product);
            Logger.Log("[GameEvents] Subscription fired: status=Expired");

            CleverTapGameEvents.RecordSubscriptionEvent(
                CleverTapGameEvents.SubscriptionStatus.Restored, product, period: monthly);
            Logger.Log("[GameEvents] Subscription fired: status=Restored period=Monthly");

            CleverTapGameEvents.RecordSubscriptionEvent(
                CleverTapGameEvents.SubscriptionStatus.Refunded, product, 4.99f, "USD");
            Logger.Log("[GameEvents] Subscription fired: status=Refunded price=4.99 currency=USD");

            Logger.Log("[GameEvents] All 8 subscription events sent.");
            Toast.Show("Subscription events sent");
        }

        private bool _useFrenchLocale = true;
        
        public void CallSetLocale()
        {
            string locale = _useFrenchLocale ? "fr_FR" : "en_US";
            _useFrenchLocale = !_useFrenchLocale;

            CleverTap.SetLocale(locale);
            CleverTap.RecordEvent("Locale Test", new Dictionary<string, object> { { "locale_set", locale } });

            Logger.Log($"[Locale] SetLocale({locale}) called, 'Locale Test' event recorded");
            Toast.Show($"Locale set to {locale}");
        }

        // Bumped on every custom-ID login so a check from an earlier tap doesn't report a false mismatch
        private int customIdLoginGeneration;

        // Needs "Use Custom Clever Tap Id" on in CleverTap Settings, otherwise the native SDKs ignore the ID
        public void CallLoginWithCustomCleverTapId()
        {
            string cleverTapId = "player_" + System.Guid.NewGuid().ToString("N").Substring(0, 8);
            var profile = new Dictionary<string, object> { { "Identity", cleverTapId } };

            CleverTap.OnUserLogin(profile, cleverTapId);

            Logger.Log($"[CustomId] OnUserLogin with CleverTap ID {cleverTapId} called");
            Toast.Show($"Logging in as {cleverTapId}");
            StartCoroutine(LogCleverTapIdAfterLogin(cleverTapId, ++customIdLoginGeneration));
        }

        private IEnumerator LogCleverTapIdAfterLogin(string expectedId, int generation)
        {
            // The profile switch is async, so wait before reading the ID back.
            // GetCleverTapID() returns empty on Android (the ID arrives in OnCleverTapInitCleverTapIdCallback),
            // so read it with ProfileGetCleverTapID(). The native SDKs store a custom ID with a prefix:
            // "__h" on Android, "-h" on iOS.
            yield return new WaitForSeconds(2f);
            if (generation != customIdLoginGeneration)
            {
                yield break; // a newer login started; only its check is meaningful
            }
            string currentId = CleverTap.ProfileGetCleverTapID() ?? "";
            bool matches = currentId == expectedId || currentId == "__h" + expectedId || currentId == "-h" + expectedId;
            Logger.Log($"[CustomId] ProfileGetCleverTapID() = {currentId} (expected __h{expectedId} on Android or -h{expectedId} on iOS)");
            Toast.Show(matches ? $"CleverTap ID is {currentId}" : $"CleverTap ID is {currentId}, not {expectedId}");
        }

        // Send a few pushes and leave them in the tray, then tap; dismiss some and tap again
        public void CallGetActiveNotificationCount()
        {
            CleverTap.GetActiveNotificationCount(count =>
            {
                Logger.Log($"[NotificationCount] {count} notification(s) in the tray");
                Toast.Show($"{count} notification(s) in the tray");
            });
        }

        // iOS only: each tap moves to the next mode; send a push with the app open to see the effect
        public void CallCycleForegroundPushMode()
        {
            foregroundPushMode = (CleverTapForegroundPushMode)(((int)foregroundPushMode + 1) % 3);
            CleverTap.SetForegroundPushMode(foregroundPushMode);
            Logger.Log($"[ForegroundPush] Mode set to {foregroundPushMode}");
            Toast.Show($"Foreground push: {foregroundPushMode}");
        }
    }
}