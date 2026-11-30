using System;

namespace AgressiveOptimizer.Localization
{
    public class ChineseLanguage : ILanguage
    {
        public string Name => "简体中文 (ZH)";
        public string Code => "zh";

        public string MenuOptions => "选项";
        public string MenuSettings => "设置...";
        public string MenuExit => "退出";
        public string MenuLanguage => "语言";
        public string MenuTools => "工具";
        public string MenuToolTaskMgr => "任务管理器";
        public string MenuToolResMon => "资源监视器";
        public string MenuHelp => "帮助";
        public string MenuHelpAbout => "关于 Sweeper";

        public string DonutInUse => "已使用";
        public string StatUtilized => "已使用";
        public string StatAvailable => "可用";

        public string TopProcesses => "内存占用最高进程";
        public string LoadingProcesses => "正在加载进程...";

        public string BtnOptimize => "立即优化内存";
        public string StatusReady => "实时监控已激活。";
        public string StatusOptimizing => "正在优化内存...";
        public string StatusFreed(string freed) => $"✓ 已释放 {freed}";

        public string TrayOpen => "打开 Sweeper";
        public string TrayOptimize => "立即清理内存";
        public string TrayExit => "退出";
        public string TrayRunningBalloon => "正在系统托盘中后台运行。";

        public string AboutTitle => "关于 Sweeper";
        public string AboutMessage => "Sweeper v2.0 - 专业内存优化工具\n\n专为 Windows NT 打造的高性能原生内存优化器。\n作者: KottaJS (github.com/KottaJS) · GPL-3.0";
        public string FooterCreatedBy => "作者: KottaJS";

        public string SettingsWindowTitle => "设置 - Sweeper";
        public string SettingsHeader => "设置";
        public string SettingsSubtitle => "内存与后台运行偏好";
        public string SettingsSecAuto => "自动化";
        public string SettingsAutoTitle => "自动优化内存";
        public string SettingsAutoSub => "内存占用过高时自动清理";
        public string SettingsThreshold => "清理阈值:";
        public string SettingsSecMemory => "内存选项";
        public string SettingsStandbyTitle => "清理备用内存 (缓存)";
        public string SettingsStandbySub => "减少游戏中的微卡顿现象";
        public string SettingsWorkingTitle => "释放后台应用内存";
        public string SettingsWorkingSub => "降低空闲程序的物理内存占用";
        public string SettingsFlushTitle => "刷新已修改页面";
        public string SettingsFlushSub => "清理前将待处理页面写入后台存储";
        public string SettingsFileCacheTitle => "缩减文件与注册表缓存";
        public string SettingsFileCacheSub => "回收过大的 Windows 系统缓存占用";
        public string SettingsSecNotifyBehavior => "通知与行为";
        public string SettingsSoundTitle => "提示音效";
        public string SettingsSoundSub => "优化内存时播放轻柔提示音";
        public string SettingsTrayTitle => "关闭(X)时最小化到托盘";
        public string SettingsTraySub => "在后台保持静默运行";
        public string SettingsNotifyTitle => "通知提醒";
        public string SettingsNotifySub => "内存优化完成时发送推送通知";
        public string SettingsThreshAlertTitle => "阈值超限警告";
        public string SettingsThreshAlertSub => "内存超过设定阈值时显示警告提示";
        public string SettingsSaveBtn => "保存更改";

        public string NotifyOptimizeTitle => "Sweeper - 内存优化完成";
        public string NotifyOptimizeBody(string freed, uint percent) => $"已释放 {freed} · 当前内存占用: {percent}%";

        public string ThresholdHintVeryLow => "过低";
        public string ThresholdHintSafe => "推荐";
        public string ThresholdHintModerate => "偏高";
        public string ThresholdHintDanger => "危险";
        public string ThresholdWarningLowBanner => "⚠ 危险：低于 50% 会持续循环清理内存，导致卡顿、掉帧并拖慢电脑。";
        public string ThresholdWarningBanner => "⚠ 危险：超过此阈值会耗尽内存，可能导致电脑死机或程序崩溃。";
        public string RamThresholdExceededTitle => "Sweeper - 已超出内存阈值！";
        public string RamThresholdExceededAlert(int percent) => $"⚠ 内存 {percent}%：超过阈值极易导致电脑卡死或崩溃。";
        public string RamThresholdLowActiveAlert(int percent) => $"⚠ 内存 {percent}%：低于50%阈值会循环清理，容易引起卡顿。";
    }
}
