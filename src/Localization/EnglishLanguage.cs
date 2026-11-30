using System;

namespace AgressiveOptimizer.Localization
{
    public class EnglishLanguage : ILanguage
    {
        public string Name => "English (EN)";
        public string Code => "en";

        public string MenuOptions => "Options";
        public string MenuSettings => "Settings...";
        public string MenuExit => "Exit";
        public string MenuLanguage => "Language";
        public string MenuTools => "Tools";
        public string MenuToolTaskMgr => "Task Manager";
        public string MenuToolResMon => "Resource Monitor";
        public string MenuHelp => "Help";
        public string MenuHelpAbout => "About Sweeper";

        public string DonutInUse => "IN USE";
        public string StatUtilized => "Used";
        public string StatAvailable => "Available";

        public string TopProcesses => "TOP PROCESSES IN RAM";
        public string LoadingProcesses => "Loading processes...";

        public string BtnOptimize => "OPTIMIZE MEMORY";
        public string StatusReady => "Real-time monitoring active.";
        public string StatusOptimizing => "Optimizing physical memory...";
        public string StatusFreed(string freed) => $"✓ {freed} freed";

        public string TrayOpen => "Open Sweeper";
        public string TrayOptimize => "Clean memory now";
        public string TrayExit => "Exit";
        public string TrayRunningBalloon => "Running in the background in the system tray.";

        public string AboutTitle => "About Sweeper";
        public string AboutMessage => "Sweeper v2.0 - Dedicated High-Speed RAM Optimizer\n\nNative high-performance RAM optimizer for Windows NT.\nCreated by KottaJS (github.com/KottaJS) · GPL-3.0";
        public string FooterCreatedBy => "Created by KottaJS";

        public string SettingsWindowTitle => "Settings - Sweeper";
        public string SettingsHeader => "Settings";
        public string SettingsSubtitle => "Memory and background preferences";
        public string SettingsSecAuto => "AUTOMATION";
        public string SettingsAutoTitle => "Auto-optimize RAM";
        public string SettingsAutoSub => "Automatically clean memory when it gets full";
        public string SettingsThreshold => "Clean when above:";
        public string SettingsSecMemory => "MEMORY OPTIONS";
        public string SettingsStandbyTitle => "Clean standby memory (Cache)";
        public string SettingsStandbySub => "Reduces micro-stutters in games";
        public string SettingsWorkingTitle => "Trim background apps";
        public string SettingsWorkingSub => "Reduces memory usage of idle programs";
        public string SettingsFlushTitle => "Flush modified pages";
        public string SettingsFlushSub => "Prepares dirty pages to be freed from RAM";
        public string SettingsFileCacheTitle => "Trim file & registry cache";
        public string SettingsFileCacheSub => "Reclaims oversized Windows cache buffers";
        public string SettingsSecNotifyBehavior => "NOTIFICATIONS & BEHAVIOR";
        public string SettingsSoundTitle => "Sound effects";
        public string SettingsSoundSub => "Play subtle audio feedback when optimizing";
        public string SettingsTrayTitle => "Minimize to tray on close (X)";
        public string SettingsTraySub => "Keep running silently in the background";
        public string SettingsNotifyTitle => "Optimization notifications";
        public string SettingsNotifySub => "Show push alert when memory is cleaned";
        public string SettingsThreshAlertTitle => "Threshold warning alerts";
        public string SettingsThreshAlertSub => "Warn when RAM crosses your configured limit";
        public string SettingsSaveBtn => "Save changes";

        public string NotifyOptimizeTitle => "Sweeper - Memory Optimized";
        public string NotifyOptimizeBody(string freed, uint percent) => $"{freed} freed · RAM usage is now {percent}%";

        public string ThresholdHintVeryLow => "Too Low";
        public string ThresholdHintSafe => "Recommended";
        public string ThresholdHintModerate => "High";
        public string ThresholdHintDanger => "Dangerous";
        public string ThresholdWarningLowBanner => "⚠ Danger: cleaning below 50% loops constantly, causing stutters and lag.";
        public string ThresholdWarningBanner => "⚠ Danger: exceeding this threshold saturates RAM and may freeze or crash your PC.";
        public string RamThresholdExceededTitle => "Sweeper - RAM Threshold Exceeded!";
        public string RamThresholdExceededAlert(int percent) => $"⚠ RAM at {percent}%: exceeding limit may freeze your PC.";
        public string RamThresholdLowActiveAlert(int percent) => $"⚠ RAM at {percent}%: <50% threshold loops purges & hurts speed.";
    }
}
