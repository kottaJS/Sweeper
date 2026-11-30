using System;

namespace AgressiveOptimizer.Localization
{
    public class KoreanLanguage : ILanguage
    {
        public string Name => "한국어 (KO)";
        public string Code => "ko";

        public string MenuOptions => "옵션";
        public string MenuSettings => "설정...";
        public string MenuExit => "종료";
        public string MenuLanguage => "언어";
        public string MenuTools => "도구";
        public string MenuToolTaskMgr => "작업 관리자";
        public string MenuToolResMon => "리소스 모니터";
        public string MenuHelp => "도움말";
        public string MenuHelpAbout => "Sweeper 정보";

        public string DonutInUse => "사용 중";
        public string StatUtilized => "사용 중";
        public string StatAvailable => "사용 가능";

        public string TopProcesses => "최대 RAM 사용 프로세스";
        public string LoadingProcesses => "프로세스 불러오는 중...";

        public string BtnOptimize => "메모리 최적화";
        public string StatusReady => "실시간 모니터링 활성.";
        public string StatusOptimizing => "메모리 최적화 진행 중...";
        public string StatusFreed(string freed) => $"✓ {freed} 확보 완료";

        public string TrayOpen => "Sweeper 열기";
        public string TrayOptimize => "지금 메모리 정리";
        public string TrayExit => "종료";
        public string TrayRunningBalloon => "시스템 트레이에서 백그라운드로 실행 중입니다.";

        public string AboutTitle => "Sweeper 정보";
        public string AboutMessage => "Sweeper v2.0 - 고속 RAM 최적화 도구\n\nWindows NT용 네이티브 고성능 RAM 최적화 프로그램입니다.\n제작: KottaJS (github.com/KottaJS) · GPL-3.0";
        public string FooterCreatedBy => "제작: KottaJS";

        public string SettingsWindowTitle => "설정 - Sweeper";
        public string SettingsHeader => "설정";
        public string SettingsSubtitle => "메모리 및 백그라운드 기본 설정";
        public string SettingsSecAuto => "자동화";
        public string SettingsAutoTitle => "자동 RAM 최적화";
        public string SettingsAutoSub => "메모리가 가득 차면 자동으로 정리";
        public string SettingsThreshold => "정리 임계값:";
        public string SettingsSecMemory => "메모리 옵션";
        public string SettingsStandbyTitle => "대기 메모리 정리 (캐시)";
        public string SettingsStandbySub => "게임 중 미세한 끊김 현상을 줄입니다";
        public string SettingsWorkingTitle => "백그라운드 앱 정리";
        public string SettingsWorkingSub => "유휴 프로그램의 메모리 사용량 감소";
        public string SettingsFlushTitle => "수정된 페이지 플러시";
        public string SettingsFlushSub => "해제 전 대기 중인 메모리 페이지 기록";
        public string SettingsFileCacheTitle => "파일 및 레지스트리 캐시 정리";
        public string SettingsFileCacheSub => "과도한 Windows 캐시 버퍼 축소";
        public string SettingsSecNotifyBehavior => "알림 및 동작";
        public string SettingsSoundTitle => "효과음";
        public string SettingsSoundSub => "최적화 시 부드러운 알림음 재생";
        public string SettingsTrayTitle => "닫기(X) 시 트레이로 최소화";
        public string SettingsTraySub => "백그라운드에서 계속 실행";
        public string SettingsNotifyTitle => "알림";
        public string SettingsNotifySub => "메모리 최적화 완료 시 푸시 알림 표시";
        public string SettingsThreshAlertTitle => "임계값 초과 경고";
        public string SettingsThreshAlertSub => "RAM이 설정한 한도를 넘으면 경고 표시";
        public string SettingsSaveBtn => "변경 사항 저장";

        public string NotifyOptimizeTitle => "Sweeper - 메모리 최적화 완료";
        public string NotifyOptimizeBody(string freed, uint percent) => $"{freed} 확보됨 · 현재 RAM 사용량: {percent}%";

        public string ThresholdHintVeryLow => "매우 낮음";
        public string ThresholdHintSafe => "권장";
        public string ThresholdHintModerate => "높음";
        public string ThresholdHintDanger => "위험";
        public string ThresholdWarningLowBanner => "⚠ 위험: 50% 미만은 반복 정리가 계속 실행되어 렉과 끊김이 발생할 수 있습니다.";
        public string ThresholdWarningBanner => "⚠ 위험: 임계값을 초과하면 RAM이 부족해져 PC가 멈추거나 앱이 종료될 수 있습니다.";
        public string RamThresholdExceededTitle => "Sweeper - RAM 임계값 초과!";
        public string RamThresholdExceededAlert(int percent) => $"⚠ RAM {percent}%: 임계값 초과는 PC가 멈출 수 있어 위험합니다.";
        public string RamThresholdLowActiveAlert(int percent) => $"⚠ RAM {percent}%: 50% 미만 설정은 반복 정리로 렉을 유발합니다.";
    }
}
