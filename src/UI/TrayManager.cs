using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using AgressiveOptimizer.Localization;

namespace AgressiveOptimizer.UI
{
    public class TrayManager : IDisposable
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);

        [DllImport("user32.dll")]
        private static extern int GetSystemMetrics(int nIndex);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private const int SM_CXSMICON = 49;
        private const int SM_CYSMICON = 50;

        private readonly NotifyIcon _trayIcon;
        private readonly ContextMenuStrip _trayMenu;
        private readonly ToolStripMenuItem _trayOpen;
        private readonly ToolStripMenuItem _trayQuickRam;
        private readonly ToolStripMenuItem _trayExit;
        private readonly Action _onRestore;
        private Icon _currentDynamicIcon;
        private ToastNotificationForm _activeToast;
        private int _lastPercent = -1;

        public TrayManager(Icon appIcon, Action onRestore, Action onQuickRam, Action onExit)
        {
            _onRestore = onRestore;
            _trayMenu = new ContextMenuStrip();

            _trayOpen = new ToolStripMenuItem(I18n.Current.TrayOpen, null, (s, e) => onRestore())
            {
                Font = new Font(_trayMenu.Font, FontStyle.Bold)
            };
            _trayQuickRam = new ToolStripMenuItem(I18n.Current.TrayOptimize, null, (s, e) => onQuickRam())
            {
                Font = new Font(_trayMenu.Font, FontStyle.Bold)
            };
            _trayExit = new ToolStripMenuItem(I18n.Current.TrayExit, null, (s, e) => onExit());

            _trayMenu.Renderer = ThemeManager.IsDarkMode ? (ToolStripRenderer)new DarkMenuRenderer() : new ModernLightMenuRenderer();
            ThemeManager.ThemeChanged += () =>
            {
                _trayMenu.Renderer = ThemeManager.IsDarkMode ? (ToolStripRenderer)new DarkMenuRenderer() : new ModernLightMenuRenderer();
            };

            I18n.LanguageChanged += () =>
            {
                _trayOpen.Text = I18n.Current.TrayOpen;
                _trayQuickRam.Text = I18n.Current.TrayOptimize;
                _trayExit.Text = I18n.Current.TrayExit;
            };

            _trayMenu.Items.Add(_trayOpen);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_trayQuickRam);
            _trayMenu.Items.Add(new ToolStripSeparator());
            _trayMenu.Items.Add(_trayExit);

            _trayIcon = new NotifyIcon
            {
                Icon = appIcon ?? SystemIcons.Application,
                Text = "Sweeper - RAM Optimizer",
                ContextMenuStrip = _trayMenu,
                Visible = true
            };

            _trayIcon.MouseClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left) onRestore();
            };
            _trayIcon.MouseDoubleClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Left) onRestore();
            };
        }

        public void UpdateRamIcon(int percent, string tooltipDetail = null)
        {
            try
            {
                if (percent == _lastPercent && _currentDynamicIcon != null && string.IsNullOrEmpty(tooltipDetail))
                {
                    return;
                }
                _lastPercent = percent;

                // Renderizar a 64x64 borde a borde para máxima nitidez en bandeja y menú oculto de Windows 11
                int iconSize = 64;

                using (Bitmap bmp = new Bitmap(iconSize, iconSize))
                {
                    using (Graphics g = Graphics.FromImage(bmp))
                    {
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                        g.Clear(Color.Transparent);

                        float stroke = iconSize * 0.135f; // ~8.6px en 64x64 para dejar gran espacio al número
                        float pad = stroke / 2f + 0.5f;
                        RectangleF arcRect = new RectangleF(pad, pad, iconSize - pad * 2f, iconSize - pad * 2f);

                        // Centro oscuro dentro del aro para que el número blanco resalte en cualquier barra de tareas
                        float holePad = stroke;
                        RectangleF holeRect = new RectangleF(holePad, holePad, iconSize - holePad * 2f, iconSize - holePad * 2f);
                        using (SolidBrush holeBrush = new SolidBrush(Color.FromArgb(10, 10, 14)))
                        {
                            g.FillEllipse(holeBrush, holeRect);
                        }

                        float clamped = Math.Max(0f, Math.Min(100f, percent));
                        float usedSweep = (clamped / 100f) * 360f;
                        float freeSweep = 360f - usedSweep;

                        if (freeSweep > 1f)
                        {
                            using (Pen penFree = new Pen(Color.FromArgb(16, 185, 129), stroke))
                            {
                                g.DrawArc(penFree, arcRect, -90f + usedSweep, freeSweep);
                            }
                        }

                        if (usedSweep > 1f)
                        {
                            using (Pen penUsed = new Pen(Color.FromArgb(239, 68, 68), stroke))
                            {
                                g.DrawArc(penUsed, arcRect, -90f, usedSweep);
                            }
                        }

                        string text = percent.ToString();
                        float fontSize = iconSize * (text.Length > 2 ? 0.40f : 0.53f); // ~34px en 64x64 para 2 dígitos súper legibles

                        using (Font font = new Font("Segoe UI", fontSize, FontStyle.Bold, GraphicsUnit.Pixel))
                        using (SolidBrush textBrush = new SolidBrush(Color.White))
                        using (StringFormat sf = new StringFormat(StringFormat.GenericTypographic)
                        {
                            Alignment = StringAlignment.Center,
                            LineAlignment = StringAlignment.Center
                        })
                        {
                            RectangleF rect = new RectangleF(0.4f, -0.6f, iconSize, iconSize);
                            g.DrawString(text, font, textBrush, rect, sf);
                        }
                    }

                    IntPtr hIcon = bmp.GetHicon();
                    try
                    {
                        using (Icon temp = Icon.FromHandle(hIcon))
                        {
                            Icon old = _currentDynamicIcon;
                            _currentDynamicIcon = (Icon)temp.Clone();
                            _trayIcon.Icon = _currentDynamicIcon;
                            old?.Dispose();
                        }
                    }
                    finally
                    {
                        DestroyIcon(hIcon);
                    }
                }

                string tip = string.IsNullOrEmpty(tooltipDetail) ? $"Sweeper: {percent}% RAM" : $"Sweeper: {percent}% RAM\n{tooltipDetail}";
                if (tip.Length > 63) tip = tip.Substring(0, 63);
                _trayIcon.Text = tip;
            }
            catch { }
        }

        public void ShowBalloon(int timeout, string title, string text, ToolTipIcon icon)
        {
            try
            {
                if (_activeToast != null && !_activeToast.IsDisposed)
                {
                    _activeToast.Close();
                    _activeToast.Dispose();
                    _activeToast = null;
                }

                int displayPercent = _lastPercent >= 0 ? _lastPercent : 0;
                bool isWarning = (icon == ToolTipIcon.Warning || icon == ToolTipIcon.Error);
                _activeToast = new ToastNotificationForm(title, text, displayPercent, isWarning, timeout, () => _onRestore?.Invoke());
                _activeToast.Show();
            }
            catch { }
        }

        public void Dispose()
        {
            if (_activeToast != null && !_activeToast.IsDisposed)
            {
                _activeToast.Close();
                _activeToast.Dispose();
                _activeToast = null;
            }
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
            }
            if (_trayMenu != null)
            {
                _trayMenu.Dispose();
            }
            _currentDynamicIcon?.Dispose();
        }

        private class ToastNotificationForm : Form
        {
            private readonly string _title;
            private readonly string _body;
            private readonly int _percent;
            private readonly bool _isWarning;
            private readonly int _holdMs;
            private readonly Action _onClick;
            private readonly Timer _animTimer;
            private int _targetY;
            private float _currentY;
            private int _phase = 0; // 0 = entering, 1 = holding, 2 = leaving
            private DateTime _holdStart;
            private bool _isHovered = false;

            protected override bool ShowWithoutActivation => true;

            protected override CreateParams CreateParams
            {
                get
                {
                    CreateParams cp = base.CreateParams;
                    cp.ExStyle |= 0x08000000; // WS_EX_NOACTIVATE
                    cp.ExStyle |= 0x00000080; // WS_EX_TOOLWINDOW
                    cp.ExStyle |= 0x00000008; // WS_EX_TOPMOST
                    return cp;
                }
            }

            public ToastNotificationForm(string title, string body, int percent, bool isWarning, int holdMs, Action onClick)
            {
                _title = title ?? "Sweeper";
                _body = body ?? "";
                _percent = percent;
                _isWarning = isWarning;
                _holdMs = Math.Max(2200, holdMs);
                _onClick = onClick;

                this.FormBorderStyle = FormBorderStyle.None;
                this.ShowInTaskbar = false;
                this.StartPosition = FormStartPosition.Manual;
                this.Size = new Size(328, 68);
                this.BackColor = Color.FromArgb(14, 14, 19);
                this.Opacity = 0.0;
                this.Cursor = Cursors.Hand;
                this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);

                Rectangle wa = Screen.PrimaryScreen.WorkingArea;
                int x = wa.Right - this.Width - 14;
                _targetY = wa.Bottom - this.Height - 14;
                _currentY = wa.Bottom - 6f;
                this.Location = new Point(x, (int)_currentY);

                this.MouseEnter += (s, e) => { _isHovered = true; if (_phase == 2) { _phase = 1; _holdStart = DateTime.UtcNow; this.Opacity = 0.98; } };
                this.MouseLeave += (s, e) => { _isHovered = false; _holdStart = DateTime.UtcNow; };
                this.Click += (s, e) => { _onClick?.Invoke(); _phase = 2; };

                _animTimer = new Timer { Interval = 16 };
                _animTimer.Tick += OnAnimTick;
                _animTimer.Start();
            }

            protected override void OnHandleCreated(EventArgs e)
            {
                base.OnHandleCreated(e);
                try
                {
                    int round = 2; // DWMWCP_ROUND
                    DwmSetWindowAttribute(this.Handle, 33, ref round, sizeof(int));
                }
                catch { }
            }

            private void OnAnimTick(object sender, EventArgs e)
            {
                if (_phase == 0)
                {
                    _currentY += (_targetY - _currentY) * 0.28f;
                    this.Top = (int)Math.Round(_currentY);
                    this.Opacity = Math.Min(0.98, this.Opacity + 0.14);

                    if (Math.Abs(_targetY - _currentY) < 0.8f && this.Opacity >= 0.96)
                    {
                        this.Top = _targetY;
                        this.Opacity = 0.98;
                        _phase = 1;
                        _holdStart = DateTime.UtcNow;
                    }
                }
                else if (_phase == 1)
                {
                    if (!_isHovered && (DateTime.UtcNow - _holdStart).TotalMilliseconds >= _holdMs)
                    {
                        _phase = 2;
                    }
                }
                else if (_phase == 2)
                {
                    this.Opacity = Math.Max(0.0, this.Opacity - 0.10);
                    this.Top += 1;
                    if (this.Opacity <= 0.02)
                    {
                        _animTimer.Stop();
                        this.Close();
                        this.Dispose();
                    }
                }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

                using (var brBg = new SolidBrush(Color.FromArgb(14, 14, 19)))
                {
                    g.FillRectangle(brBg, ClientRectangle);
                }

                // Borde sutil Windows 11
                using (var penBorder = new Pen(Color.FromArgb(38, 40, 48), 1f))
                {
                    g.DrawRectangle(penBorder, 0, 0, Width - 1, Height - 1);
                }

                // Barra de acento izquierda
                Color accent = _isWarning ? Color.FromArgb(239, 68, 68) : Color.FromArgb(16, 185, 129);
                using (var brAccent = new SolidBrush(accent))
                {
                    g.FillRectangle(brAccent, 0, 0, 3, Height);
                }

                // Mini Donut gráfico en vivo
                float dSize = 34f;
                float dX = 14f;
                float dY = (Height - dSize) / 2f;
                float stroke = 4.6f;
                RectangleF arcRect = new RectangleF(dX + stroke / 2f, dY + stroke / 2f, dSize - stroke, dSize - stroke);

                float clamped = Math.Max(0f, Math.Min(100f, _percent));
                float usedSweep = (clamped / 100f) * 360f;
                float freeSweep = 360f - usedSweep;

                if (freeSweep > 1f)
                {
                    using (var penFree = new Pen(Color.FromArgb(16, 185, 129), stroke))
                    {
                        g.DrawArc(penFree, arcRect, -90f + usedSweep, freeSweep);
                    }
                }
                if (usedSweep > 1f)
                {
                    using (var penUsed = new Pen(Color.FromArgb(239, 68, 68), stroke))
                    {
                        g.DrawArc(penUsed, arcRect, -90f, usedSweep);
                    }
                }

                string pctTxt = _percent.ToString();
                using (var fPct = new Font("Segoe UI", pctTxt.Length > 2 ? 7.5F : 8.5F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(g, pctTxt, fPct, Rectangle.Round(new RectangleF(dX, dY, dSize, dSize)), Color.White,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                }

                // Título y mensaje
                using (var fTitle = new Font("Segoe UI", 9.25F, FontStyle.Bold))
                using (var fBody = new Font("Segoe UI", 8.25F, FontStyle.Regular))
                {
                    TextRenderer.DrawText(
                        g,
                        _title,
                        fTitle,
                        new Rectangle(58, 13, Width - 70, 20),
                        Color.White,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
                    );

                    TextRenderer.DrawText(
                        g,
                        _body,
                        fBody,
                        new Rectangle(58, 35, Width - 70, 20),
                        Color.FromArgb(180, 184, 196),
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
                    );
                }
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing && _animTimer != null)
                {
                    _animTimer.Stop();
                    _animTimer.Dispose();
                }
                base.Dispose(disposing);
            }
        }
    }
}
