using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using AgressiveOptimizer.Core;
using AgressiveOptimizer.Localization;

namespace AgressiveOptimizer.UI
{
    public partial class MainForm : Form, IMessageFilter
    {
        private const int WM_MOUSEWHEEL = 0x020A;
        private System.Windows.Forms.Timer _timerTelemetry;
        private TrayManager _trayManager;
        private bool _isRealExit = false;
        private DateTime _lastAutoPurgeTime = DateTime.MinValue;
        private DateTime _lastThresholdAlertTime = DateTime.MinValue;
        private bool _isThresholdExceeded = false;
        private int _tickCounter = 0;
        private string _lastFreedFormatted = null;
        private System.Windows.Forms.Timer _viewAnimTimer;
        private Control _animatingPanel;
        private float _animTopOffset = 0f;

        public MainForm()
        {
            InitializeComponent();
            LoadAppIcon();

            _trayManager = new TrayManager(
                this.Icon,
                RestoreFromTray,
                () => ExecuteQuickRamPurge(fromUser: true),
                () => ExitApplication()
            );

            SetupEvents();

            UpdateTelemetry();
            UpdateTopProcesses(async: false);

            I18n.LanguageChanged += ApplyLocalization;
            ApplyLocalization();

            MemoryEngine.TrimSelfWorkingSet();
        }

        private void SetupEvents()
        {
            _timerTelemetry = new System.Windows.Forms.Timer { Interval = 1500 };
            _timerTelemetry.Tick += (s, e) => UpdateTelemetry();
            _timerTelemetry.Start();

            this.FormClosing += MainForm_FormClosing;
            this.FormClosed += (s, e) => Application.RemoveMessageFilter(this);
            this.Shown += (s, e) => UpdateTopProcesses(async: true);
            Application.AddMessageFilter(this);

            AppSettings.SettingsChanged += () =>
            {
                UpdateTelemetry();
                WatermarkPanel.ShowWatermark = AppSettings.ShowWatermark;
                _rootPanel?.Invalidate();
            };
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            NativeMethods.EnableDarkTitleBar(this.Handle);
        }

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg == WM_MOUSEWHEEL && this.Visible)
            {
                if (_pnlDashboard != null && _pnlDashboard.Visible && _processList != null && _pnlTopProcs != null)
                {
                    Point pt = _pnlTopProcs.PointToClient(Cursor.Position);
                    if (_pnlTopProcs.ClientRectangle.Contains(pt))
                    {
                        int delta = (short)((long)m.WParam >> 16);
                        _processList.ScrollBy(delta);
                        return true;
                    }
                }
                else if (_pnlSettings != null && _pnlSettings.Visible)
                {
                    Point pt = _pnlSettings.PointToClient(Cursor.Position);
                    if (_pnlSettings.ClientRectangle.Contains(pt))
                    {
                        int delta = (short)((long)m.WParam >> 16);
                        _pnlSettings.ScrollBy(delta);
                        return true;
                    }
                }
            }
            return false;
        }

        private void SwitchView(int viewIndex)
        {
            Control target = _pnlDashboard;
            if (viewIndex == 1) target = _pnlSettings;
            else if (viewIndex == 2) target = _pnlLanguage;

            bool changed = !target.Visible;
            _pnlDashboard.Visible = (viewIndex == 0);
            _pnlSettings.Visible = (viewIndex == 1);
            _pnlLanguage.Visible = (viewIndex == 2);
            _sidebar.ActiveIndex = viewIndex;

            if (changed)
            {
                AnimatePanelEntry(target);
            }
        }

        private void AnimatePanelEntry(Control panel)
        {
            if (panel == null) return;
            _animatingPanel = panel;
            _animTopOffset = 14f;
            panel.Top = (int)_animTopOffset;

            if (_viewAnimTimer == null)
            {
                _viewAnimTimer = new System.Windows.Forms.Timer { Interval = 16 };
                _viewAnimTimer.Tick += (s, e) =>
                {
                    if (_animatingPanel == null)
                    {
                        _viewAnimTimer.Stop();
                        return;
                    }
                    _animTopOffset *= 0.72f;
                    if (_animTopOffset < 0.6f)
                    {
                        _animatingPanel.Top = 0;
                        _viewAnimTimer.Stop();
                    }
                    else
                    {
                        _animatingPanel.Top = (int)Math.Round(_animTopOffset);
                    }
                };
            }
            _viewAnimTimer.Start();
        }

        private void LoadAppIcon()
        {
            try
            {
                string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "icons", "Sweeper.ico");
                if (!File.Exists(iconPath))
                {
                    iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sweeper.ico");
                }
                if (File.Exists(iconPath))
                {
                    this.Icon = new Icon(iconPath);
                    return;
                }

                Icon exeIcon = Icon.ExtractAssociatedIcon(typeof(MainForm).Assembly.Location);
                if (exeIcon != null)
                {
                    this.Icon = exeIcon;
                }
            }
            catch
            {
                this.Icon = SystemIcons.Application;
            }
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_isRealExit && AppSettings.MinimizeToTray)
            {
                e.Cancel = true;
                this.Hide();
                _trayManager?.ShowBalloon(1200, "Sweeper", I18n.Current.TrayRunningBalloon, ToolTipIcon.Info);
                MemoryEngine.TrimSelfWorkingSet();
            }
            else
            {
                _timerTelemetry?.Stop();
                _trayManager?.Dispose();
            }
        }

        private void UpdateTelemetry(bool animate = false)
        {
            try
            {
                var mem = MemoryEngine.GetMemoryInfo();
                int percent = (int)mem.UsagePercent;

                if (_gaugeRam != null)
                {
                    _gaugeRam.Percent = percent;
                }

                if (_pillUsed != null)
                {
                    _pillUsed.Value = mem.UsedFormatted;
                }

                if (_pillFree != null)
                {
                    _pillFree.Value = mem.AvailableFormatted;
                }

                _trayManager?.UpdateRamIcon(percent, $"{mem.UsedFormatted} / {mem.TotalFormatted}");

                // Alerta multilingüe al superar el umbral configurado (diferenciando umbral bajo <50% vs RAM alta)
                int threshold = AppSettings.AutoCleanThreshold;
                bool overThreshold = percent >= threshold;
                if (overThreshold)
                {
                    if (AppSettings.ThresholdAlertsEnabled)
                    {
                        _isThresholdExceeded = true;
                        bool isLowThresholdOnly = (threshold < 50 && percent < 85);
                        string alertMsg = isLowThresholdOnly
                            ? I18n.Current.RamThresholdLowActiveAlert(percent)
                            : I18n.Current.RamThresholdExceededAlert(percent);

                        _lblStatus.ForeColor = (isLowThresholdOnly && threshold > 34)
                            ? Color.FromArgb(251, 191, 36)
                            : Color.FromArgb(248, 113, 113);
                        _lblStatus.Text = alertMsg;

                        if ((DateTime.Now - _lastThresholdAlertTime).TotalSeconds >= 60)
                        {
                            _lastThresholdAlertTime = DateTime.Now;
                            _trayManager?.ShowBalloon(
                                4000,
                                I18n.Current.RamThresholdExceededTitle,
                                alertMsg,
                                ToolTipIcon.Warning
                            );
                        }
                    }
                    else if (_isThresholdExceeded)
                    {
                        _isThresholdExceeded = false;
                        _lblStatus.ForeColor = Color.FromArgb(161, 161, 170);
                        _lblStatus.Text = _lastFreedFormatted != null
                            ? I18n.Current.StatusFreed(_lastFreedFormatted)
                            : I18n.Current.StatusReady;
                    }

                    if (AppSettings.AutoCleanEnabled && (DateTime.Now - _lastAutoPurgeTime).TotalSeconds >= 45)
                    {
                        _lastAutoPurgeTime = DateTime.Now;
                        ExecuteQuickRamPurge(fromUser: false);
                    }
                }
                else if (_isThresholdExceeded)
                {
                    _isThresholdExceeded = false;
                    _lblStatus.ForeColor = Color.FromArgb(161, 161, 170);
                    _lblStatus.Text = _lastFreedFormatted != null
                        ? I18n.Current.StatusFreed(_lastFreedFormatted)
                        : I18n.Current.StatusReady;
                }

                // Si está minimizado o en segundo plano, recortar memoria propia periódicamente
                if (!this.Visible || this.WindowState == FormWindowState.Minimized)
                {
                    _tickCounter++;
                    if (_tickCounter % 20 == 0)
                    {
                        MemoryEngine.TrimSelfWorkingSet();
                    }
                    return;
                }

                // Actualizar Top Procesos cada ~3 segundos (cada 2 ticks)
                _tickCounter++;
                if (_tickCounter % 2 == 0)
                {
                    UpdateTopProcesses(async: true);
                }
            }
            catch { }
        }

        private void UpdateTopProcesses(bool async = true)
        {
            Action work = () =>
            {
                var top = MemoryEngine.GetTopProcesses(20);
                InvokeUI(() =>
                {
                    _processList?.SetItems(top);
                });
            };

            if (async) RunAsync(work);
            else work();
        }

        private void ExecuteOptimizationRam()
        {
            if (_btnOptimizeRam == null) return;
            SoundEffects.PlayOptimizeClick();
            _btnOptimizeRam.Enabled = false;
            _lblStatus.ForeColor = Color.FromArgb(161, 161, 170);
            _lblStatus.Text = I18n.Current.StatusOptimizing;

            bool purgeStandby = AppSettings.PurgeStandby;
            bool emptyWorkingSets = AppSettings.EmptyWorkingSets;
            bool flushModified = AppSettings.FlushModified;
            bool purgeFileCache = AppSettings.PurgeFileCache;

            RunAsync(() =>
            {
                var res = MemoryEngine.PurgeAll(
                    purgeStandby: purgeStandby,
                    emptyWorkingSets: emptyWorkingSets,
                    flushModified: flushModified,
                    purgeFileCache: purgeFileCache
                );

                Thread.Sleep(80);
                var afterMem = MemoryEngine.GetMemoryInfo();

                InvokeUI(() =>
                {
                    SoundEffects.PlayOptimizeDone();
                    _lastFreedFormatted = res.FreedFormatted;
                    UpdateTelemetry(animate: true);
                    UpdateTopProcesses(async: true);
                    if (!_isThresholdExceeded)
                    {
                        _lblStatus.ForeColor = Color.FromArgb(161, 161, 170);
                        _lblStatus.Text = I18n.Current.StatusFreed(_lastFreedFormatted);
                    }
                    if (AppSettings.NotificationsEnabled)
                    {
                        _trayManager?.ShowBalloon(
                            3200,
                            I18n.Current.NotifyOptimizeTitle,
                            I18n.Current.NotifyOptimizeBody(_lastFreedFormatted, afterMem.UsagePercent),
                            ToolTipIcon.Info
                        );
                    }
                    _btnOptimizeRam.Enabled = true;
                });
            });
        }

        private void ExecuteQuickRamPurge(bool fromUser = false)
        {
            if (fromUser) SoundEffects.PlayOptimizeClick();
            RunAsync(() =>
            {
                var res = MemoryEngine.PurgeAll(
                    purgeStandby: AppSettings.PurgeStandby,
                    emptyWorkingSets: AppSettings.EmptyWorkingSets,
                    flushModified: AppSettings.FlushModified,
                    purgeFileCache: AppSettings.PurgeFileCache
                );
                Thread.Sleep(80);
                var afterMem = MemoryEngine.GetMemoryInfo();
                InvokeUI(() =>
                {
                    if (fromUser) SoundEffects.PlayOptimizeDone();
                    _lastFreedFormatted = res.FreedFormatted;
                    UpdateTelemetry(animate: true);
                    UpdateTopProcesses(async: true);
                    if (!_isThresholdExceeded)
                    {
                        _lblStatus.ForeColor = Color.FromArgb(161, 161, 170);
                        _lblStatus.Text = I18n.Current.StatusFreed(_lastFreedFormatted);
                    }
                    if (AppSettings.NotificationsEnabled)
                    {
                        _trayManager?.ShowBalloon(
                            3200,
                            I18n.Current.NotifyOptimizeTitle,
                            I18n.Current.NotifyOptimizeBody(_lastFreedFormatted, afterMem.UsagePercent),
                            ToolTipIcon.Info
                        );
                    }
                });
            });
        }

        private void ChangeLanguage(string code)
        {
            I18n.SetLanguageByCode(code);
        }

        private void ApplyLocalization()
        {
            var t = I18n.Current;

            _sidebar?.UpdateLabels("Sweeper", t.MenuOptions, t.MenuLanguage);

            _pillUsed.Title = t.StatUtilized;
            _pillFree.Title = t.StatAvailable;

            _btnOptimizeRam.Text = t.BtnOptimize;
            _lblTopTitle.Text = t.TopProcesses;
            int curPercent = (int)(_gaugeRam?.Percent ?? 0);
            bool lowOnly = (AppSettings.AutoCleanThreshold < 50 && curPercent < 85);
            _lblStatus.Text = _isThresholdExceeded
                ? (lowOnly ? t.RamThresholdLowActiveAlert(curPercent) : t.RamThresholdExceededAlert(curPercent))
                : (_lastFreedFormatted != null ? t.StatusFreed(_lastFreedFormatted) : t.StatusReady);

            _pnlLanguage?.ApplyLocalization();
            _pnlSettings?.ApplyLocalization();
            if (_creditFooter != null) _creditFooter.Text = t.FooterCreatedBy;
            _gaugeRam?.Invalidate();
            _processList?.Invalidate();
            UpdateTelemetry();
        }

        private void LaunchSystemTool(string target)
        {
            try
            {
                Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAbout()
        {
            var t = I18n.Current;
            MessageBox.Show(
                this,
                t.AboutMessage,
                t.AboutTitle,
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void RestoreFromTray()
        {
            this.Show();
            if (this.WindowState == FormWindowState.Minimized)
                this.WindowState = FormWindowState.Normal;
            this.BringToFront();
            this.Activate();
            UpdateTelemetry();
        }

        private void ExitApplication()
        {
            _isRealExit = true;
            _timerTelemetry?.Stop();
            _trayManager?.Dispose();
            this.Close();
            Application.Exit();
        }

        private void RunAsync(Action work)
        {
            ThreadPool.QueueUserWorkItem(_ =>
            {
                try { work(); }
                catch { }
            });
        }

        private void InvokeUI(Action action)
        {
            if (this.IsDisposed) return;
            try
            {
                if (this.IsHandleCreated && this.InvokeRequired) this.BeginInvoke(action);
                else action();
            }
            catch { }
        }
    }
}
