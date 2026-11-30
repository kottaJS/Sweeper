using System;

namespace AgressiveOptimizer.Core
{
    public static class AppSettings
    {
        public static bool PurgeStandby { get; set; } = true;
        public static bool EmptyWorkingSets { get; set; } = true;
        public static bool FlushModified { get; set; } = true;
        public static bool PurgeFileCache { get; set; } = true;

        public static bool AutoCleanEnabled { get; set; } = true;
        public static int AutoCleanThreshold { get; set; } = 80;

        public static bool MinimizeToTray { get; set; } = true;
        public static bool NotificationsEnabled { get; set; } = true;
        public static bool SoundsEnabled { get; set; } = true;
        public static bool ThresholdAlertsEnabled { get; set; } = true;
        public static bool ShowWatermark { get; set; } = false; // Sin marca de agua por defecto para mantener pure black impecable

        public static event Action SettingsChanged;

        public static void NotifyChanged()
        {
            SettingsChanged?.Invoke();
        }
    }
}
