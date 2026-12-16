using System.Collections.Generic;
using UnityEngine;

namespace CleverTapSDK
{
    /// <summary>
    /// Look of the native CleverTap App Inbox, for <see cref="CleverTap.ShowAppInbox(CleverTapInboxStyleConfig)"/>.
    /// Set only what you want to change; anything left unset keeps CleverTap's default.
    /// Colours are sent without alpha (as #RRGGBB).
    /// </summary>
    public class CleverTapInboxStyleConfig
    {
        /// <summary>Title shown in the navigation bar.</summary>
        public string NavBarTitle { get; set; }

        /// <summary>Colour of the navigation bar title.</summary>
        public Color? NavBarTitleColor { get; set; }

        /// <summary>Background colour of the navigation bar.</summary>
        public Color? NavBarColor { get; set; }

        /// <summary>Background colour of the inbox screen.</summary>
        public Color? BackgroundColor { get; set; }

        /// <summary>Colour of the back button. Android only.</summary>
        public Color? BackButtonColor { get; set; }

        /// <summary>
        /// Message tags to show as tabs, for example "Offers" and "Rewards" (CleverTap uses at most 2).
        /// A first tab with all messages is added before them. Without tags the inbox has no tabs.
        /// </summary>
        public List<string> Tabs { get; set; }

        /// <summary>Title of the first tab, which lists all messages. Only used when <see cref="Tabs"/> is set.</summary>
        public string FirstTabTitle { get; set; }

        /// <summary>Text colour of the selected tab.</summary>
        public Color? SelectedTabTextColor { get; set; }

        /// <summary>Text colour of the tabs that are not selected.</summary>
        public Color? UnselectedTabTextColor { get; set; }

        /// <summary>
        /// Highlight of the selected tab: the indicator line under it on Android, its background on iOS.
        /// </summary>
        public Color? SelectedTabIndicatorColor { get; set; }

        /// <summary>Background colour of the tab bar. Android only.</summary>
        public Color? TabBackgroundColor { get; set; }

        /// <summary>Text shown when there are no messages.</summary>
        public string NoMessageText { get; set; }

        /// <summary>Colour of the text shown when there are no messages.</summary>
        public Color? NoMessageTextColor { get; set; }

        /// <summary>
        /// The style as the dictionary that <see cref="CleverTap.ShowAppInbox(Dictionary{string, object})"/> takes.
        /// Only the values that are set are included.
        /// </summary>
        public Dictionary<string, object> ToDictionary()
        {
            var style = new Dictionary<string, object>();
            AddText(style, "navBarTitle", NavBarTitle);
            AddColor(style, "navBarTitleColor", NavBarTitleColor);
            AddColor(style, "navBarColor", NavBarColor);
            AddColor(style, "inboxBackgroundColor", BackgroundColor);
            AddColor(style, "backButtonColor", BackButtonColor);
            if (Tabs != null && Tabs.Count > 0)
            {
                style["tabs"] = new List<object>(Tabs);
            }
            AddText(style, "firstTabTitle", FirstTabTitle);
            AddColor(style, "selectedTabColor", SelectedTabTextColor);
            AddColor(style, "unselectedTabColor", UnselectedTabTextColor);
            AddColor(style, "selectedTabIndicatorColor", SelectedTabIndicatorColor);
            AddColor(style, "tabBackgroundColor", TabBackgroundColor);
            AddText(style, "noMessageText", NoMessageText);
            AddColor(style, "noMessageTextColor", NoMessageTextColor);
            return style;
        }

        private static void AddText(Dictionary<string, object> style, string key, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                style[key] = value;
            }
        }

        private static void AddColor(Dictionary<string, object> style, string key, Color? value)
        {
            if (value.HasValue)
            {
                style[key] = "#" + ColorUtility.ToHtmlStringRGB(value.Value);
            }
        }
    }
}
