using System;

namespace AgressiveOptimizer.Localization
{
    public class PortugueseLanguage : ILanguage
    {
        public string Name => "Português (BR)";
        public string Code => "pt";

        public string MenuOptions => "Opções";
        public string MenuSettings => "Configurações...";
        public string MenuExit => "Sair";
        public string MenuLanguage => "Idioma";
        public string MenuTools => "Ferramentas";
        public string MenuToolTaskMgr => "Gerenciador de Tarefas";
        public string MenuToolResMon => "Monitor de Recursos";
        public string MenuHelp => "Ajuda";
        public string MenuHelpAbout => "Sobre o Sweeper";

        public string DonutInUse => "EM USO";
        public string StatUtilized => "Utilizada";
        public string StatAvailable => "Disponível";

        public string TopProcesses => "PRINCIPAIS PROCESSOS NA RAM";
        public string LoadingProcesses => "Carregando processos...";

        public string BtnOptimize => "OTIMIZAR MEMÓRIA";
        public string StatusReady => "Monitoramento em tempo real ativo.";
        public string StatusOptimizing => "Otimizando memória física...";
        public string StatusFreed(string freed) => $"✓ {freed} liberados";

        public string TrayOpen => "Abrir Sweeper";
        public string TrayOptimize => "Limpar memória agora";
        public string TrayExit => "Sair";
        public string TrayRunningBalloon => "Executando em segundo plano na bandeja do sistema.";

        public string AboutTitle => "Sobre o Sweeper";
        public string AboutMessage => "Sweeper v2.0 - Otimizador de Memória RAM\n\nOtimizador nativo de alto desempenho para Windows NT.\nCriado por KottaJS (github.com/KottaJS) · GPL-3.0";
        public string FooterCreatedBy => "Criado por KottaJS";

        public string SettingsWindowTitle => "Configurações - Sweeper";
        public string SettingsHeader => "Configurações";
        public string SettingsSubtitle => "Ajustes de memória e segundo plano";
        public string SettingsSecAuto => "AUTOMAÇÃO";
        public string SettingsAutoTitle => "Auto-otimizar RAM";
        public string SettingsAutoSub => "Limpa a memória quando estiver muito cheia";
        public string SettingsThreshold => "Limpar ao passar:";
        public string SettingsSecMemory => "OPÇÕES DE MEMÓRIA";
        public string SettingsStandbyTitle => "Limpar memória em espera (Cache)";
        public string SettingsStandbySub => "Reduz travamentos e micro-stutters em jogos";
        public string SettingsWorkingTitle => "Liberar apps em segundo plano";
        public string SettingsWorkingSub => "Reduz a memória de programas inativos";
        public string SettingsFlushTitle => "Descarregar páginas modificadas";
        public string SettingsFlushSub => "Prepara páginas pendentes para liberação";
        public string SettingsFileCacheTitle => "Limpar cache de arquivos e registro";
        public string SettingsFileCacheSub => "Reduz buffers acumulados do Windows";
        public string SettingsSecNotifyBehavior => "NOTIFICAÇÕES E COMPORTAMENTO";
        public string SettingsSoundTitle => "Efeitos sonoros";
        public string SettingsSoundSub => "Tocar som suave ao otimizar a RAM";
        public string SettingsTrayTitle => "Minimizar para a bandeja ao fechar (X)";
        public string SettingsTraySub => "Continua ativo em segundo plano";
        public string SettingsNotifyTitle => "Notificações";
        public string SettingsNotifySub => "Mostrar aviso ao concluir a otimização";
        public string SettingsThreshAlertTitle => "Alertas ao ultrapassar limite";
        public string SettingsThreshAlertSub => "Avisar quando a RAM passar do limite";
        public string SettingsSaveBtn => "Salvar alterações";

        public string NotifyOptimizeTitle => "Sweeper - Memória Otimizada!";
        public string NotifyOptimizeBody(string freed, uint percent) => $"{freed} liberados · Uso atual da RAM: {percent}%";

        public string ThresholdHintVeryLow => "Muito baixo";
        public string ThresholdHintSafe => "Recomendado";
        public string ThresholdHintModerate => "Alto";
        public string ThresholdHintDanger => "Perigoso";
        public string ThresholdWarningLowBanner => "⚠ Perigo: limpar abaixo de 50% cria loop contínuo, causa travamentos e lentidão.";
        public string ThresholdWarningBanner => "⚠ Perigo: ultrapassar este limite satura a RAM e pode travar ou fechar apps.";
        public string RamThresholdExceededTitle => "Sweeper - Limite de RAM ultrapassado!";
        public string RamThresholdExceededAlert(int percent) => $"⚠ RAM em {percent}%: passar o limite pode travar o PC.";
        public string RamThresholdLowActiveAlert(int percent) => $"⚠ RAM em {percent}%: limite <50% limpa em loop e dá engasgos.";
    }
}
