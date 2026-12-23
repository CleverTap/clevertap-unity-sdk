using System.Collections.Generic;
using CleverTapSDK;
using CleverTapSDK.Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace CTExample
{
    public class AppInbox : MonoBehaviour
    {
        public Button buttonPrefab;
        public VerticalLayoutGroup verticalLayoutGroup;
        [SerializeField] private GameObject inboxPanel;
        private bool hasInboxInitialized = false;
        private bool shouldShowInbox = false;

        // One look for both inboxes: the native one ("Show Inbox", device only) and the Unity panel
        // ("Show Unity App Inbox", which Inbox.cs colours from this, so it can be checked in the Editor).
        public static readonly CleverTapInboxStyleConfig InboxStyle = new CleverTapInboxStyleConfig
        {
            NavBarTitle = "My App Inbox",
            NavBarTitleColor = new Color32(0xE5, 0x39, 0x35, 0xFF),        // red
            NavBarColor = new Color32(0x12, 0x12, 0x12, 0xFF),             // black
            BackgroundColor = new Color32(0x3A, 0x3A, 0x3A, 0xFF),         // dark grey
            BackButtonColor = new Color32(0xE5, 0x39, 0x35, 0xFF),         // red
            Tabs = new List<string> { "Offers", "Promotions" },
            FirstTabTitle = "All",
            TabBackgroundColor = new Color32(0x12, 0x12, 0x12, 0xFF),      // black
            SelectedTabTextColor = Color.white,
            UnselectedTabTextColor = new Color32(0x9E, 0x9E, 0x9E, 0xFF),  // grey
            SelectedTabIndicatorColor = new Color32(0x1E, 0x88, 0xE5, 0xFF), // blue
            NoMessageText = "No messages yet",
            NoMessageTextColor = new Color32(0xBD, 0xBD, 0xBD, 0xFF)       // light grey
        };

        private void Awake()
        {
            CleverTap.OnCleverTapInboxDidInitializeCallback += CleverTap_OnCleverTapInboxDidInitializeCallback;
            CreateButtonActions();
        }

        private void CreateButtonActions()
        {
            var models = new List<ButtonActionModel>
            {
                new ButtonActionModel("Initialize", (button) => CleverTap.InitializeInbox()),
            #if (UNITY_IOS || UNITY_ANDROID) && !UNITY_EDITOR
                // This button is only available on Android and iOS
                new ButtonActionModel("Show Inbox", (button) => ShowInbox()),
            #endif
                new ButtonActionModel("Show Unity App Inbox", (button) => ShowUnityAppInbox())
            };

            var parent = verticalLayoutGroup.GetComponent<RectTransform>();

            foreach (var model in models)
            {
                var button = Instantiate(buttonPrefab);
                button.name = model.Name;
                button.transform.SetParent(parent, false);
                button.GetComponentInChildren<Text>().text = model.Name;
                if (!string.IsNullOrEmpty(model.Tag))
                {
                    button.gameObject.tag = model.Tag;
                }
                button.onClick.AddListener(() =>
                {
                    model.Action.Invoke(button);
                });
            }
        }

        private void ShowInbox()
        {
            if (!hasInboxInitialized)
            {
                Logger.LogWarning("Inbox not initialized.");
                shouldShowInbox = true;
                return;
            }

            var styleConfig = InboxStyle;
            CleverTap.ShowAppInbox(styleConfig);
            Logger.Log($"Showing app inbox with config: {Json.Serialize(styleConfig.ToDictionary())}");
        }

        private void ShowUnityAppInbox()
        {
            if (!hasInboxInitialized)
            {
                Logger.LogWarning("Inbox not initialized.");
                return;
            }

            inboxPanel.SetActive(true);
        }

        private void CleverTap_OnCleverTapInboxDidInitializeCallback()
        {
            hasInboxInitialized = true;

            if (shouldShowInbox)
            {
                ShowInbox();
                shouldShowInbox = false;
            }
            Toast.Show("On CleverTap Inbox Initialize");
        }

        public void Restore()
        {
            if (inboxPanel.activeInHierarchy)
            {
                inboxPanel.SetActive(false);
            }
        }

        private void OnDisable()
        {
            inboxPanel.SetActive(false);
        }
    }
}