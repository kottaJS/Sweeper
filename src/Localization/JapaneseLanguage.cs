using System;

namespace AgressiveOptimizer.Localization
{
    public class JapaneseLanguage : ILanguage
    {
        public string Name => "日本語 (JA)";
        public string Code => "ja";

        public string MenuOptions => "オプション";
        public string MenuSettings => "設定...";
        public string MenuExit => "終了";
        public string MenuLanguage => "言語";
        public string MenuTools => "ツール";
        public string MenuToolTaskMgr => "タスクマネージャー";
        public string MenuToolResMon => "リソースモニター";
        public string MenuHelp => "ヘルプ";
        public string MenuHelpAbout => "Sweeperについて";

        public string DonutInUse => "使用中";
        public string StatUtilized => "使用中";
        public string StatAvailable => "空き";

        public string TopProcesses => "上位RAM消費プロセス";
        public string LoadingProcesses => "プロセスを読み込み中...";

        public string BtnOptimize => "メモリを最適化";
        public string StatusReady => "リアルタイム監視中。";
        public string StatusOptimizing => "メモリを最適化しています...";
        public string StatusFreed(string freed) => $"✓ {freed} 解放完了";

        public string TrayOpen => "Sweeperを開く";
        public string TrayOptimize => "今すぐメモリ解放";
        public string TrayExit => "終了";
        public string TrayRunningBalloon => "システムトレイでバックグラウンド実行中です。";

        public string AboutTitle => "Sweeperについて";
        public string AboutMessage => "Sweeper v2.0 - 高速RAMオプティマイザー\n\nWindows NT向けのネイティブRAM最適化ツールです。\n制作: KottaJS (github.com/KottaJS) · GPL-3.0";
        public string FooterCreatedBy => "制作: KottaJS";

        public string SettingsWindowTitle => "設定 - Sweeper";
        public string SettingsHeader => "設定";
        public string SettingsSubtitle => "メモリおよびバックグラウンド設定";
        public string SettingsSecAuto => "自動化";
        public string SettingsAutoTitle => "RAMの自動最適化";
        public string SettingsAutoSub => "メモリ使用率が高いときに自動解放";
        public string SettingsThreshold => "実行しきい値:";
        public string SettingsSecMemory => "メモリオプション";
        public string SettingsStandbyTitle => "スタンバイメモリを解放 (キャッシュ)";
        public string SettingsStandbySub => "ゲーム中のカクつきを軽減します";
        public string SettingsWorkingTitle => "バックグラウンドアプリを縮小";
        public string SettingsWorkingSub => "非アクティブなアプリのメモリ使用量を削減";
        public string SettingsFlushTitle => "変更済みページをフラッシュ";
        public string SettingsFlushSub => "解放前に保留中のメモリページを書き出し";
        public string SettingsFileCacheTitle => "ファイルとレジストリのキャッシュ削除";
        public string SettingsFileCacheSub => "過剰なWindowsキャッシュ領域を解放";
        public string SettingsSecNotifyBehavior => "通知と動作設定";
        public string SettingsSoundTitle => "効果音";
        public string SettingsSoundSub => "最適化時に控えめな通知音を再生";
        public string SettingsTrayTitle => "閉じる(X)でトレイに最小化";
        public string SettingsTraySub => "バックグラウンドで動作を継続します";
        public string SettingsNotifyTitle => "通知";
        public string SettingsNotifySub => "最適化完了時にプッシュ通知を表示";
        public string SettingsThreshAlertTitle => "しきい値超過アラート";
        public string SettingsThreshAlertSub => "設定上限を超えたときに警告を表示";
        public string SettingsSaveBtn => "変更を保存";

        public string NotifyOptimizeTitle => "Sweeper - メモリ最適化完了";
        public string NotifyOptimizeBody(string freed, uint percent) => $"{freed} 解放 · 現在のRAM使用率: {percent}%";

        public string ThresholdHintVeryLow => "低すぎ";
        public string ThresholdHintSafe => "推奨";
        public string ThresholdHintModerate => "高め";
        public string ThresholdHintDanger => "危険";
        public string ThresholdWarningLowBanner => "⚠ 危険: 50%未満の設定は常時ループ解放となり、カクつきや遅延の原因になります。";
        public string ThresholdWarningBanner => "⚠ 危険: この上限を超えるとRAMが枯渇し、PCのフリーズや強制終了の原因になります。";
        public string RamThresholdExceededTitle => "Sweeper - RAM上限を超過しました！";
        public string RamThresholdExceededAlert(int percent) => $"⚠ RAM {percent}%: 上限超過はPC停止の原因となり危険です。";
        public string RamThresholdLowActiveAlert(int percent) => $"⚠ RAM {percent}%: 50%未満は連続解放となり動作が重くなります。";
    }
}
