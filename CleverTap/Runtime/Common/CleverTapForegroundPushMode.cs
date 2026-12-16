namespace CleverTapSDK
{
    /// <summary>
    /// What happens on iOS when a push arrives while the game is open, for
    /// <see cref="CleverTap.SetForegroundPushMode(CleverTapForegroundPushMode)"/>.
    /// </summary>
    public enum CleverTapForegroundPushMode
    {
        /// <summary>
        /// No banner. The push is handled as if the player tapped it: its deep link opens and a
        /// Notification Clicked event is recorded. Default when "Present notification on foreground" is off.
        /// </summary>
        OpenImmediately = 0,

        /// <summary>
        /// Banner, sound and badge, the same as when the game is in the background.
        /// Default when "Present notification on foreground" is on.
        /// </summary>
        ShowBanner = 1,

        /// <summary>
        /// No banner and no sound, and nothing opens. The push goes to Notification Center, where the player
        /// can open it later. Use this during gameplay.
        /// </summary>
        NotificationCenterOnly = 2
    }
}
