using System.Collections.Generic;
using CleverTapSDK;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CTExample
{
    public sealed class Inbox : MonoBehaviour
    {
        [Header("Header")]
        [SerializeField] private TMP_Text _inboxMessagesCountText = null;
        [SerializeField] private TMP_Text _inboxUnreadMessagesCountText = null;

        [Header("Messages")]
        [Space, SerializeField] private MessageItemPool _messageItemPool = null;
        [SerializeField] private TMP_Text _inboxStatus = null;
        [SerializeField] private MessageView _messageView = null;

        [Header("Footer")]
        [Space, SerializeField] private Button _messageButton = null;
        [SerializeField] private Button _unreadButton = null;

        private Dictionary<string, MessageItem> _messageItemRegistry = new Dictionary<string, MessageItem>();
        private CleverTapInboxStyleConfig _style;
        // Selected tab, so an inbox update reloads the same list
        private bool _showUnreadOnly;

        private void OnEnable()
        {
            _messageButton.onClick.AddListener(OnMessageButtonClicked);
            _unreadButton.onClick.AddListener(OnUnreadButtonClicked);
            ApplyStyle(AppInbox.InboxStyle);
            _showUnreadOnly = false;
            ShowSelectedTab();
            CleverTap.OnCleverTapInboxMessagesDidUpdateCallback += CleverTap_OnCleverTapInboxMessagesDidUpdateCallback;
            UpdateHeader();
        }

        private void OnDisable()
        {
            _messageButton.onClick.RemoveListener(OnMessageButtonClicked);
            _unreadButton.onClick.RemoveListener(OnUnreadButtonClicked);
            CleverTap.OnCleverTapInboxMessagesDidUpdateCallback -= CleverTap_OnCleverTapInboxMessagesDidUpdateCallback;
            _messageView.gameObject.SetActive(false);
        }

        private void CleverTap_OnCleverTapInboxMessagesDidUpdateCallback()
        {
            UpdateHeader();
            ShowSelectedTab();
        }

        private void OnMessageButtonClicked()
        {
            _showUnreadOnly = false;
            ShowSelectedTab();
        }

        private void OnUnreadButtonClicked()
        {
            _showUnreadOnly = true;
            ShowSelectedTab();
        }

        private void ShowSelectedTab()
        {
            if (_showUnreadOnly)
            {
                HighlightTab(_unreadButton, _messageButton);
                SpawnMessageItems(CleverTap.GetUnreadInboxMessagesParsed());
            }
            else
            {
                HighlightTab(_messageButton, _unreadButton);
                SpawnMessageItems(CleverTap.GetAllInboxMessagesParsed());
            }
        }

        private void SpawnMessageItems(List<CleverTapInboxMessage> messages)
        {
            _messageItemPool.DeactivateAll();

            if (messages == null || messages.Count == 0)
            {
                UpdateStatusMessage(EmptyText);
                return;
            }
            else
            {
                UpdateStatusMessage(string.Empty);
            }

            foreach (CleverTapInboxMessage message in messages)
            {
                SpawnMessageItem(message);
            }
        }

        private void SpawnMessageItem(CleverTapInboxMessage message)
        {
            MessageItem messageItem = _messageItemPool.Get();
            messageItem.Initialize(_messageView, message, OnMessageRead, OnMessageDelete);
            _messageItemRegistry[message.Id] = messageItem;
        }

        private void UpdateStatusMessage(string message)
        {
            if (_inboxStatus != null)
                _inboxStatus.text = message;
        }

        private void OnMessageRead(string messageId)
        {
            CleverTap.RecordInboxNotificationViewedEventForID(messageId);
            CleverTap.MarkReadInboxMessageForID(messageId);
        }

        private void OnMessageDelete(string messageId)
        {
            CleverTap.DeleteInboxMessageForID(messageId);

            if (_messageItemRegistry.TryGetValue(messageId, out MessageItem item))
            {
                _messageItemPool.SetMessageItemAsInactive(item);
                _messageItemRegistry.Remove(messageId);
            }
            else
            {
                Logger.LogWarning($"Attempted to delete message ID {messageId} that is not in the registry");
            }

            if (_messageItemRegistry.Count == 0)
            {
                UpdateStatusMessage(EmptyText);
            }
        }

        private void UpdateHeader()
        {
            int totalMessages = CleverTap.GetInboxMessageCount();
            int unreadMessages = CleverTap.GetInboxMessageUnreadCount();

            if (_inboxMessagesCountText != null)
                _inboxMessagesCountText.text = $"Total Messages: {totalMessages}";

            if (_inboxUnreadMessagesCountText != null)
                _inboxUnreadMessagesCountText.text = $"Unread Messages: {unreadMessages}";
        }

        private string EmptyText => string.IsNullOrEmpty(_style?.NoMessageText) ? "No Messages" : _style.NoMessageText;

        // Colours this Unity-UI inbox from the same CleverTapInboxStyleConfig the native inbox gets, so the
        // look can be checked in the Editor. Footer buttons act as the tabs. Unset values keep the prefab's colours.
        private void ApplyStyle(CleverTapInboxStyleConfig style)
        {
            _style = style;
            if (style == null) return;

            SetColor(transform.Find("Main"), style.NavBarColor);  // shows through behind the header
            SetColor(transform.Find("Main/Messages/All Messages Scroll/Background"), style.BackgroundColor);
            SetColor(transform.Find("Main/Footer"), style.TabBackgroundColor);
            SetColor(_inboxMessagesCountText, style.NavBarTitleColor);
            SetColor(_inboxUnreadMessagesCountText, style.NavBarTitleColor);
            SetColor(_inboxStatus, style.NoMessageTextColor);
            HighlightTab(_messageButton, _unreadButton);
        }

        private void HighlightTab(Button selected, Button other)
        {
            if (_style == null) return;
            SetColor(selected, _style.SelectedTabIndicatorColor);
            SetColor(selected.GetComponentInChildren<TMP_Text>(), _style.SelectedTabTextColor);
            SetColor(other, _style.TabBackgroundColor);
            SetColor(other.GetComponentInChildren<TMP_Text>(), _style.UnselectedTabTextColor);
        }

        private static void SetColor(Component target, Color? color)
        {
            if (target == null || !color.HasValue) return;
            var graphic = target as Graphic ?? target.GetComponent<Graphic>();
            if (graphic != null) graphic.color = color.Value;
        }

        public static class MessageType
        {
            public const string SIMPLE = "simple";
            public const string MESSAGE_ICON = "message-icon";
            public const string CAROUSEL = "carousel";
        }
    }
}