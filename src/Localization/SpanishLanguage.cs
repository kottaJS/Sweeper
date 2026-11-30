using System;

namespace AgressiveOptimizer.Localization
{
    public class SpanishLanguage : ILanguage
    {
        public string Name => "Español (ES)";
        public string Code => "es";

        public string MenuOptions => "Opciones";
        public string MenuSettings => "Configuración...";
        public string MenuExit => "Salir";
        public string MenuLanguage => "Idioma";
        public string MenuTools => "Herramientas";
        public string MenuToolTaskMgr => "Administrador de Tareas";
        public string MenuToolResMon => "Monitor de Recursos";
        public string MenuHelp => "Ayuda";
        public string MenuHelpAbout => "Acerca de Sweeper";

        public string DonutInUse => "EN USO";
        public string StatUtilized => "Utilizada";
        public string StatAvailable => "Disponible";

        public string TopProcesses => "TOP PROCESOS EN RAM";
        public string LoadingProcesses => "Cargando procesos...";

        public string BtnOptimize => "OPTIMIZAR MEMORIA";
        public string StatusReady => "Monitoreo en tiempo real activo.";
        public string StatusOptimizing => "Optimizando memoria física...";
        public string StatusFreed(string freed) => $"✓ {freed} liberados";

        public string TrayOpen => "Abrir Sweeper";
        public string TrayOptimize => "Limpiar memoria ahora";
        public string TrayExit => "Salir";
        public string TrayRunningBalloon => "Ejecutándose en segundo plano en la bandeja del sistema.";

        public string AboutTitle => "Acerca de Sweeper";
        public string AboutMessage => "Sweeper v2.0 - Optimizador de Memoria RAM\n\nOptimizador nativo de alto rendimiento para Windows NT.\nCreado por KottaJS (github.com/KottaJS) · GPL-3.0";
        public string FooterCreatedBy => "Creado por KottaJS";

        public string SettingsWindowTitle => "Configuración - Sweeper";
        public string SettingsHeader => "Configuración";
        public string SettingsSubtitle => "Ajustes de memoria y segundo plano";
        public string SettingsSecAuto => "AUTOMATIZACIÓN";
        public string SettingsAutoTitle => "Auto-optimizar RAM";
        public string SettingsAutoSub => "Limpia la memoria cuando esté muy llena";
        public string SettingsThreshold => "Limpiar al superar:";
        public string SettingsSecMemory => "OPCIONES DE MEMORIA";
        public string SettingsStandbyTitle => "Limpiar memoria en espera (Caché)";
        public string SettingsStandbySub => "Elimina micro-tirones y stuttering en juegos";
        public string SettingsWorkingTitle => "Liberar apps en segundo plano";
        public string SettingsWorkingSub => "Reduce la memoria de programas inactivos";
        public string SettingsFlushTitle => "Volcar páginas modificadas";
        public string SettingsFlushSub => "Prepara páginas pendientes para liberarlas";
        public string SettingsFileCacheTitle => "Limpiar caché de archivos y registro";
        public string SettingsFileCacheSub => "Reduce búferes acumulados por Windows";
        public string SettingsSecNotifyBehavior => "NOTIFICACIONES Y COMPORTAMIENTO";
        public string SettingsSoundTitle => "Sonidos de optimización";
        public string SettingsSoundSub => "Reproducir sonido sutil al limpiar la RAM";
        public string SettingsTrayTitle => "Minimizar a la bandeja al cerrar (X)";
        public string SettingsTraySub => "La app sigue activa en segundo plano";
        public string SettingsNotifyTitle => "Notificaciones";
        public string SettingsNotifySub => "Avisar con notificación al optimizar la RAM";
        public string SettingsThreshAlertTitle => "Alertas al superar el umbral";
        public string SettingsThreshAlertSub => "Avisar cuando la RAM pase el límite";
        public string SettingsSaveBtn => "Guardar cambios";

        public string NotifyOptimizeTitle => "Sweeper - ¡Memoria Optimizada!";
        public string NotifyOptimizeBody(string freed, uint percent) => $"{freed} liberados · Uso actual de RAM: {percent}%";

        public string ThresholdHintVeryLow => "Muy bajo";
        public string ThresholdHintSafe => "Recomendado";
        public string ThresholdHintModerate => "Alto";
        public string ThresholdHintDanger => "Peligroso";
        public string ThresholdWarningLowBanner => "⚠ Peligro: limpiar bajo el 50% purga en bucle, causa tirones y ralentiza la PC.";
        public string ThresholdWarningBanner => "⚠ Peligro: superar el umbral puede saturar la PC, congelar o cerrar apps.";
        public string RamThresholdExceededTitle => "Sweeper - ¡Límite de RAM superado!";
        public string RamThresholdExceededAlert(int percent) => $"⚠ RAM al {percent}%: superar el límite puede congelar tu PC.";
        public string RamThresholdLowActiveAlert(int percent) => $"⚠ RAM al {percent}%: umbral <50% limpia en bucle y puede dar tirones.";
    }
}
