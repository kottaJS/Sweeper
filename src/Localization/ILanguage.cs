using System;

namespace AgressiveOptimizer.Localization
{
    public interface ILanguage
    {
        string Name { get; }
        string Code { get; }

        // Menús
        string MenuOptions { get; }
        string MenuSettings { get; }
        string MenuExit { get; }
        string MenuLanguage { get; }
        string MenuTools { get; }
        string MenuToolTaskMgr { get; }
        string MenuToolResMon { get; }
        string MenuHelp { get; }
        string MenuHelpAbout { get; }

        // Estadísticas Wise
        string DonutInUse { get; }
        string StatUtilized { get; }
        string StatAvailable { get; }

        // Procesos
        string TopProcesses { get; }
        string LoadingProcesses { get; }

        // Acciones y Estados
        string BtnOptimize { get; }
        string StatusReady { get; }
        string StatusOptimizing { get; }
        string StatusFreed(string freed);

        // Bandeja del sistema
        string TrayOpen { get; }
        string TrayOptimize { get; }
        string TrayExit { get; }
        string TrayRunningBalloon { get; }

        // Acerca de y Créditos
        string AboutTitle { get; }
        string AboutMessage { get; }
        string FooterCreatedBy { get; }

        // Configuración
        string SettingsWindowTitle { get; }
        string SettingsHeader { get; }
        string SettingsSubtitle { get; }
        string SettingsSecAuto { get; }
        string SettingsAutoTitle { get; }
        string SettingsAutoSub { get; }
        string SettingsThreshold { get; }
        string SettingsSecMemory { get; }
        string SettingsStandbyTitle { get; }
        string SettingsStandbySub { get; }
        string SettingsWorkingTitle { get; }
        string SettingsWorkingSub { get; }
        string SettingsFlushTitle { get; }
        string SettingsFlushSub { get; }
        string SettingsFileCacheTitle { get; }
        string SettingsFileCacheSub { get; }
        string SettingsSecNotifyBehavior { get; }
        string SettingsSoundTitle { get; }
        string SettingsSoundSub { get; }
        string SettingsTrayTitle { get; }
        string SettingsTraySub { get; }
        string SettingsNotifyTitle { get; }
        string SettingsNotifySub { get; }
        string SettingsThreshAlertTitle { get; }
        string SettingsThreshAlertSub { get; }
        string SettingsSaveBtn { get; }

        // Notificación Push de Optimización
        string NotifyOptimizeTitle { get; }
        string NotifyOptimizeBody(string freed, uint percent);

        // Alertas de Umbral (Threshold)
        string ThresholdHintVeryLow { get; }
        string ThresholdHintSafe { get; }
        string ThresholdHintModerate { get; }
        string ThresholdHintDanger { get; }
        string ThresholdWarningLowBanner { get; }
        string ThresholdWarningBanner { get; }
        string RamThresholdExceededTitle { get; }
        string RamThresholdExceededAlert(int percent);
        string RamThresholdLowActiveAlert(int percent);
    }
}
