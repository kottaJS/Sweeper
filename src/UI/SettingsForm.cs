using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AgressiveOptimizer.Core;
using AgressiveOptimizer.Localization;

namespace AgressiveOptimizer.UI
{
    public class SettingsPanel : Panel
    {
        private Label _lblTitle;
        private Label _lblSubtitle;
        private Panel _pnlViewport;
        private Panel _pnlScrollContent;

        private Label _lblSec1;
        private Win11SettingCard _cardAutoClean;
        private ThresholdSettingCard _cardThreshold;

        private Label _lblSec2;
        private Win11SettingCard _cardStandby;
        private Win11SettingCard _cardWorkingSets;
        private Win11SettingCard _cardFlushModified;
        private Win11SettingCard _cardFileCache;

        private Label _lblSec3;
        private Win11SettingCard _cardSounds;
        private Win11SettingCard _cardNotifications;
        private Win11SettingCard _cardThresholdAlerts;
        private Win11SettingCard _cardMinimizeTray;

        private float _scrollOffset = 0f;
        private float _targetScrollOffset = 0f;
        private float _indicatorAlpha = 0f;
        private Timer _scrollTimer;

        public SettingsPanel()
        {
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            this.Size = new Size(380, 484);
            this.BackColor = Color.Black;
            BuildCleanUI();
            ApplyLocalization();
        }

        public void ScrollBy(int wheelDelta)
        {
            float step = (float)Math.Round((-wheelDelta / 120.0) * 58.0);
            if (Math.Abs(step) < 1f) step = wheelDelta > 0 ? -36f : 36f;
            _targetScrollOffset += step;
            ClampScroll();
            _indicatorAlpha = 1f;
            EnsureScrollTimer();
        }

        private float GetMaxScroll()
        {
            if (_pnlScrollContent == null || _pnlViewport == null) return 0f;
            return Math.Max(0f, _pnlScrollContent.Height - _pnlViewport.Height);
        }

        private void ClampScroll()
        {
            float maxScroll = GetMaxScroll();
            if (_targetScrollOffset < 0f) _targetScrollOffset = 0f;
            if (_targetScrollOffset > maxScroll) _targetScrollOffset = maxScroll;
            if (_scrollOffset < 0f) _scrollOffset = 0f;
            if (_scrollOffset > maxScroll) _scrollOffset = maxScroll;
        }

        private void EnsureScrollTimer()
        {
            if (_scrollTimer == null)
            {
                _scrollTimer = new Timer { Interval = 16 };
                _scrollTimer.Tick += (s, e) =>
                {
                    bool moving = false;

                    float diff = _targetScrollOffset - _scrollOffset;
                    if (Math.Abs(diff) > 0.5f)
                    {
                        _scrollOffset += diff * 0.25f;
                        moving = true;
                    }
                    else
                    {
                        _scrollOffset = _targetScrollOffset;
                    }

                    if (_pnlScrollContent != null)
                    {
                        _pnlScrollContent.Top = -(int)Math.Round(_scrollOffset);
                    }

                    if (!moving && _indicatorAlpha > 0.02f)
                    {
                        _indicatorAlpha = Math.Max(0f, _indicatorAlpha - 0.05f);
                        moving = _indicatorAlpha > 0.02f;
                    }

                    _pnlViewport?.Invalidate();
                    if (!moving)
                    {
                        _indicatorAlpha = 0f;
                        _scrollTimer.Stop();
                    }
                };
            }
            if (!_scrollTimer.Enabled) _scrollTimer.Start();
        }

        private void BuildCleanUI()
        {
            var t = I18n.Current;
            int startX = 18;
            int contentW = 344;

            // 1. Encabezado fijo (sin recortar descendentes p/q/g ni pisar subtítulo)
            _lblTitle = new Label
            {
                Text = t.MenuOptions,
                Location = new Point(startX, 6),
                Size = new Size(contentW, 33),
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Black
            };
            this.Controls.Add(_lblTitle);

            _lblSubtitle = new Label
            {
                Text = t.SettingsSubtitle,
                Location = new Point(startX, 40),
                Size = new Size(contentW, 18),
                Font = new Font("Segoe UI", 8.25F),
                ForeColor = Color.FromArgb(142, 145, 156),
                BackColor = Color.Black
            };
            this.Controls.Add(_lblSubtitle);

            // Contenedor con recorte para scroll suave con la rueda del ratón
            _pnlViewport = new Panel
            {
                Location = new Point(0, 60),
                Size = new Size(380, 422),
                BackColor = Color.Black
            };
            _pnlViewport.Paint += (s, e) =>
            {
                float maxScroll = GetMaxScroll();
                if (maxScroll <= 1f || _indicatorAlpha <= 0.02f) return;

                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                float viewH = _pnlViewport.Height;
                float contentH = _pnlScrollContent.Height;
                float thumbH = Math.Max(28f, (viewH / contentH) * viewH);
                float trackH = viewH - thumbH - 8f;
                float thumbY = 4f + (_scrollOffset / maxScroll) * trackH;
                int alpha = Math.Max(0, Math.Min(130, (int)Math.Round(_indicatorAlpha * 130f)));

                using (var path = GetThumbPath(new RectangleF(373f, thumbY, 3f, thumbH), 1.5f))
                using (var br = new SolidBrush(Color.FromArgb(alpha, 161, 165, 178)))
                {
                    e.Graphics.FillPath(br, path);
                }
            };
            this.Controls.Add(_pnlViewport);

            _pnlScrollContent = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(372, 680),
                BackColor = Color.Black
            };
            _pnlViewport.Controls.Add(_pnlScrollContent);

            // 2. Sección 1: AUTOMATIZACIÓN
            _lblSec1 = new Label
            {
                Text = t.SettingsSecAuto,
                Location = new Point(startX, 4),
                Size = new Size(contentW, 16),
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(113, 113, 122),
                BackColor = Color.Transparent
            };
            _pnlScrollContent.Controls.Add(_lblSec1);

            _cardAutoClean = new Win11SettingCard(t.SettingsAutoTitle, t.SettingsAutoSub, AppSettings.AutoCleanEnabled)
            {
                Location = new Point(startX, 21),
                Size = new Size(contentW, 48)
            };
            _pnlScrollContent.Controls.Add(_cardAutoClean);

            _cardThreshold = new ThresholdSettingCard(AppSettings.AutoCleanThreshold, AppSettings.AutoCleanEnabled)
            {
                Location = new Point(startX, 74),
                Width = contentW
            };
            _cardThreshold.SetTexts(
                t.SettingsThreshold,
                t.ThresholdHintVeryLow,
                t.ThresholdHintSafe,
                t.ThresholdHintModerate,
                t.ThresholdHintDanger,
                t.ThresholdWarningLowBanner,
                t.ThresholdWarningBanner);
            _cardThreshold.ValueChanged += (s, e) => SaveSettingsLive();
            _cardThreshold.LayoutHeightChanged += (s, e) => RepositionSections();
            _pnlScrollContent.Controls.Add(_cardThreshold);

            _cardAutoClean.CheckedChanged += (s, e) =>
            {
                _cardThreshold.AutoEnabled = _cardAutoClean.Checked;
                SaveSettingsLive();
            };

            // 3. Sección 2: MEMORIA Y SISTEMA
            _lblSec2 = new Label
            {
                Text = t.SettingsSecMemory,
                Location = new Point(startX, 158),
                Size = new Size(contentW, 16),
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(113, 113, 122),
                BackColor = Color.Transparent
            };
            _pnlScrollContent.Controls.Add(_lblSec2);

            _cardStandby = new Win11SettingCard(t.SettingsStandbyTitle, t.SettingsStandbySub, AppSettings.PurgeStandby)
            {
                Location = new Point(startX, 176),
                Size = new Size(contentW, 48)
            };
            _cardStandby.CheckedChanged += (s, e) => SaveSettingsLive();
            _pnlScrollContent.Controls.Add(_cardStandby);

            _cardWorkingSets = new Win11SettingCard(t.SettingsWorkingTitle, t.SettingsWorkingSub, AppSettings.EmptyWorkingSets)
            {
                Location = new Point(startX, 229),
                Size = new Size(contentW, 48)
            };
            _cardWorkingSets.CheckedChanged += (s, e) => SaveSettingsLive();
            _pnlScrollContent.Controls.Add(_cardWorkingSets);

            _cardFlushModified = new Win11SettingCard(t.SettingsFlushTitle, t.SettingsFlushSub, AppSettings.FlushModified)
            {
                Location = new Point(startX, 282),
                Size = new Size(contentW, 48)
            };
            _cardFlushModified.CheckedChanged += (s, e) => SaveSettingsLive();
            _pnlScrollContent.Controls.Add(_cardFlushModified);

            _cardFileCache = new Win11SettingCard(t.SettingsFileCacheTitle, t.SettingsFileCacheSub, AppSettings.PurgeFileCache)
            {
                Location = new Point(startX, 335),
                Size = new Size(contentW, 48)
            };
            _cardFileCache.CheckedChanged += (s, e) => SaveSettingsLive();
            _pnlScrollContent.Controls.Add(_cardFileCache);

            // 4. Sección 3: NOTIFICACIONES Y COMPORTAMIENTO
            _lblSec3 = new Label
            {
                Text = t.SettingsSecNotifyBehavior,
                Location = new Point(startX, 396),
                Size = new Size(contentW, 16),
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(113, 113, 122),
                UseMnemonic = false,
                BackColor = Color.Transparent
            };
            _pnlScrollContent.Controls.Add(_lblSec3);

            _cardSounds = new Win11SettingCard(t.SettingsSoundTitle, t.SettingsSoundSub, AppSettings.SoundsEnabled)
            {
                Location = new Point(startX, 414),
                Size = new Size(contentW, 48)
            };
            _cardSounds.CheckedChanged += (s, e) => SaveSettingsLive();
            _pnlScrollContent.Controls.Add(_cardSounds);

            _cardNotifications = new Win11SettingCard(t.SettingsNotifyTitle, t.SettingsNotifySub, AppSettings.NotificationsEnabled)
            {
                Location = new Point(startX, 467),
                Size = new Size(contentW, 48)
            };
            _cardNotifications.CheckedChanged += (s, e) => SaveSettingsLive();
            _pnlScrollContent.Controls.Add(_cardNotifications);

            _cardThresholdAlerts = new Win11SettingCard(t.SettingsThreshAlertTitle, t.SettingsThreshAlertSub, AppSettings.ThresholdAlertsEnabled)
            {
                Location = new Point(startX, 520),
                Size = new Size(contentW, 48)
            };
            _cardThresholdAlerts.CheckedChanged += (s, e) => SaveSettingsLive();
            _pnlScrollContent.Controls.Add(_cardThresholdAlerts);

            _cardMinimizeTray = new Win11SettingCard(t.SettingsTrayTitle, t.SettingsTraySub, AppSettings.MinimizeToTray)
            {
                Location = new Point(startX, 573),
                Size = new Size(contentW, 48)
            };
            _cardMinimizeTray.CheckedChanged += (s, e) => SaveSettingsLive();
            _pnlScrollContent.Controls.Add(_cardMinimizeTray);

            RepositionSections();
        }

        private void RepositionSections()
        {
            if (_cardThreshold == null || _lblSec2 == null) return;
            int baseY = _cardThreshold.Bottom + 10;

            _lblSec2.Top = baseY;
            _cardStandby.Top = baseY + 18;
            _cardWorkingSets.Top = baseY + 71;
            _cardFlushModified.Top = baseY + 124;
            _cardFileCache.Top = baseY + 177;

            int sec3Y = baseY + 237;
            _lblSec3.Top = sec3Y;
            _cardSounds.Top = sec3Y + 18;
            _cardNotifications.Top = sec3Y + 71;
            _cardThresholdAlerts.Top = sec3Y + 124;
            _cardMinimizeTray.Top = sec3Y + 177;

            _pnlScrollContent.Height = _cardMinimizeTray.Bottom + 10;
            ClampScroll();
            _pnlScrollContent.Top = -(int)Math.Round(_scrollOffset);
        }

        private void SaveSettingsLive()
        {
            AppSettings.AutoCleanEnabled = _cardAutoClean.Checked;
            AppSettings.AutoCleanThreshold = _cardThreshold.Value;

            AppSettings.PurgeStandby = _cardStandby.Checked;
            AppSettings.EmptyWorkingSets = _cardWorkingSets.Checked;
            AppSettings.FlushModified = _cardFlushModified.Checked;
            AppSettings.PurgeFileCache = _cardFileCache.Checked;

            AppSettings.SoundsEnabled = _cardSounds.Checked;
            AppSettings.NotificationsEnabled = _cardNotifications.Checked;
            AppSettings.ThresholdAlertsEnabled = _cardThresholdAlerts.Checked;
            AppSettings.MinimizeToTray = _cardMinimizeTray.Checked;

            AppSettings.NotifyChanged();
        }

        public void ApplyLocalization()
        {
            var t = I18n.Current;
            _lblTitle.Text = t.MenuOptions;
            _lblSubtitle.Text = t.SettingsSubtitle;
            _lblSec1.Text = t.SettingsSecAuto;
            _cardAutoClean.Title = t.SettingsAutoTitle;
            _cardAutoClean.Subtitle = t.SettingsAutoSub;
            _cardThreshold.SetTexts(
                t.SettingsThreshold,
                t.ThresholdHintVeryLow,
                t.ThresholdHintSafe,
                t.ThresholdHintModerate,
                t.ThresholdHintDanger,
                t.ThresholdWarningLowBanner,
                t.ThresholdWarningBanner);

            _lblSec2.Text = t.SettingsSecMemory;
            _cardStandby.Title = t.SettingsStandbyTitle;
            _cardStandby.Subtitle = t.SettingsStandbySub;
            _cardWorkingSets.Title = t.SettingsWorkingTitle;
            _cardWorkingSets.Subtitle = t.SettingsWorkingSub;
            _cardFlushModified.Title = t.SettingsFlushTitle;
            _cardFlushModified.Subtitle = t.SettingsFlushSub;
            _cardFileCache.Title = t.SettingsFileCacheTitle;
            _cardFileCache.Subtitle = t.SettingsFileCacheSub;

            _lblSec3.Text = t.SettingsSecNotifyBehavior;
            _cardSounds.Title = t.SettingsSoundTitle;
            _cardSounds.Subtitle = t.SettingsSoundSub;
            _cardNotifications.Title = t.SettingsNotifyTitle;
            _cardNotifications.Subtitle = t.SettingsNotifySub;
            _cardThresholdAlerts.Title = t.SettingsThreshAlertTitle;
            _cardThresholdAlerts.Subtitle = t.SettingsThreshAlertSub;
            _cardMinimizeTray.Title = t.SettingsTrayTitle;
            _cardMinimizeTray.Subtitle = t.SettingsTraySub;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _scrollTimer != null)
            {
                _scrollTimer.Stop();
                _scrollTimer.Dispose();
                _scrollTimer = null;
            }
            base.Dispose(disposing);
        }

        private static GraphicsPath GetThumbPath(RectangleF rect, float radius)
        {
            var p = new GraphicsPath();
            float d = radius * 2f;
            p.AddArc(rect.X, rect.Y, d, d, 180, 90);
            p.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            p.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            p.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    /// <summary>
    /// Página integrada de Selector de Idioma (sin menús emergentes flotantes)
    /// </summary>
    public class LanguagePanel : Panel
    {
        private Label _lblTitle;
        private readonly System.Collections.Generic.List<LangRowControl> _rows = new System.Collections.Generic.List<LangRowControl>();

        public event Action<string> LanguageSelected;

        public LanguagePanel()
        {
            this.Size = new Size(380, 462);
            this.BackColor = Color.Transparent;
            BuildUI();
            ApplyLocalization();
        }

        private void BuildUI()
        {
            var t = I18n.Current;
            int startX = 18;
            int contentW = 344;

            _lblTitle = new Label
            {
                Text = t.MenuLanguage,
                Location = new Point(startX, 16),
                AutoSize = true,
                Font = new Font("Segoe UI", 14.5F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent
            };
            this.Controls.Add(_lblTitle);

            int curY = 62;
            foreach (var lang in I18n.SupportedLanguages)
            {
                string code = lang.Code;
                var row = new LangRowControl(lang.Name, code == I18n.Current.Code)
                {
                    Location = new Point(startX, curY),
                    Size = new Size(contentW, 46)
                };
                row.Tag = code;
                row.Click += (s, e) => LanguageSelected?.Invoke(code);
                _rows.Add(row);
                this.Controls.Add(row);
                curY += 54;
            }
        }

        public void ApplyLocalization()
        {
            _lblTitle.Text = I18n.Current.MenuLanguage;
            foreach (var row in _rows)
            {
                row.IsSelected = string.Equals(row.Tag as string, I18n.Current.Code, StringComparison.OrdinalIgnoreCase);
            }
        }

        private class LangRowControl : Control
        {
            private readonly string _title;
            private bool _selected;
            private bool _hovered;
            private float _hoverAnim = 0f;
            private float _selectAnim = 0f;
            private Timer _animTimer;

            public bool IsSelected
            {
                get => _selected;
                set
                {
                    if (_selected != value)
                    {
                        _selected = value;
                        if (!IsHandleCreated)
                        {
                            _selectAnim = value ? 1f : 0f;
                            Invalidate();
                        }
                        else
                        {
                            EnsureAnim();
                        }
                    }
                }
            }

            public LangRowControl(string title, bool selected)
            {
                this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
                _title = title;
                _selected = selected;
                _selectAnim = selected ? 1f : 0f;
                this.Cursor = Cursors.Hand;
                this.MouseEnter += (s, e) => { _hovered = true; EnsureAnim(); };
                this.MouseLeave += (s, e) => { _hovered = false; EnsureAnim(); };
            }

            private void EnsureAnim()
            {
                if (_animTimer == null)
                {
                    _animTimer = new Timer { Interval = 16 };
                    _animTimer.Tick += (s, e) =>
                    {
                        bool moving = false;

                        float tH = _hovered ? 1f : 0f;
                        if (Math.Abs(tH - _hoverAnim) > 0.015f)
                        {
                            _hoverAnim += (tH - _hoverAnim) * 0.25f;
                            moving = true;
                        }
                        else _hoverAnim = tH;

                        float tS = _selected ? 1f : 0f;
                        if (Math.Abs(tS - _selectAnim) > 0.015f)
                        {
                            _selectAnim += (tS - _selectAnim) * 0.24f;
                            moving = true;
                        }
                        else _selectAnim = tS;

                        Invalidate();
                        if (!moving) _animTimer.Stop();
                    };
                }
                if (!_animTimer.Enabled) _animTimer.Start();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                float bgMix = Math.Max(_hoverAnim * 0.75f, _selectAnim);
                Color bg = Color.FromArgb(
                    (int)(14 + (22 - 14) * bgMix),
                    (int)(14 + (25 - 14) * bgMix),
                    (int)(19 + (32 - 19) * bgMix));

                using (var path = GetCardRect(new RectangleF(0, 0, Width, Height), 6f))
                using (var br = new SolidBrush(bg))
                {
                    g.FillPath(br, path);
                }

                if (_selectAnim > 0.03f)
                {
                    float pillH = 6f + (_selectAnim * 12f);
                    int pillAlpha = Math.Max(0, Math.Min(255, (int)Math.Round(_selectAnim * 255f)));
                    using (var pillPath = GetCardRect(new RectangleF(2, (Height - pillH) / 2f, 3.5f, pillH), 1.5f))
                    using (var pillBr = new SolidBrush(Color.FromArgb(pillAlpha, 96, 205, 255)))
                    {
                        g.FillPath(pillBr, pillPath);
                    }
                }

                Color txtCol = Color.FromArgb(
                    (int)(212 + (255 - 212) * _selectAnim),
                    (int)(212 + (255 - 212) * _selectAnim),
                    (int)(216 + (255 - 216) * _selectAnim));

                using (var font = new Font("Segoe UI", 9.5F, _selected ? FontStyle.Bold : FontStyle.Regular))
                {
                    TextRenderer.DrawText(
                        g,
                        _title,
                        font,
                        new Rectangle(18, 0, Width - 36, Height),
                        txtCol,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                    );
                }
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    if (_animTimer != null)
                    {
                        _animTimer.Stop();
                        _animTimer.Dispose();
                        _animTimer = null;
                    }
                }
                base.Dispose(disposing);
            }

            private static GraphicsPath GetCardRect(RectangleF r, float radius)
            {
                var p = new GraphicsPath();
                float d = radius * 2;
                p.AddArc(r.X, r.Y, d, d, 180, 90);
                p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                p.CloseFigure();
                return p;
            }
        }
    }
}
