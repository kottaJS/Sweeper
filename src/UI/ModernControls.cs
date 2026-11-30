using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AgressiveOptimizer.Core;
using AgressiveOptimizer.Localization;

namespace AgressiveOptimizer.UI
{
    public class ModernButton : Button
    {
        public bool IsPrimary { get; set; } = true;

        // Estilo Verde Esmeralda (Wise Memory Optimizer)
        private Color _primaryBack = Color.FromArgb(16, 185, 129);
        private Color _primaryHover = Color.FromArgb(5, 150, 105);
        private Color _primaryDown = Color.FromArgb(4, 120, 87);

        private Color _secondaryBack = Color.FromArgb(20, 21, 27);
        private Color _secondaryHover = Color.FromArgb(30, 32, 40);
        private Color _secondaryDown = Color.FromArgb(14, 15, 19);

        private bool _isHovered = false;
        private bool _isPressed = false;
        private float _hoverAnim = 0f;
        private Timer _animTimer;

        public ModernButton()
        {
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.Cursor = Cursors.Hand;
            this.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            ThemeManager.ThemeChanged += () => this.Invalidate();
        }

        private void EnsureAnimTimer()
        {
            if (_animTimer == null)
            {
                _animTimer = new Timer { Interval = 16 };
                _animTimer.Tick += (s, e) =>
                {
                    float target = _isHovered ? 1f : 0f;
                    _hoverAnim += (target - _hoverAnim) * 0.28f;
                    if (Math.Abs(target - _hoverAnim) < 0.02f)
                    {
                        _hoverAnim = target;
                        _animTimer.Stop();
                    }
                    Invalidate();
                };
            }
            if (!_animTimer.Enabled) _animTimer.Start();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            EnsureAnimTimer();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            EnsureAnimTimer();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                _isPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _isPressed = false;
            Invalidate();
        }

        private static Color LerpColor(Color a, Color b, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t)
            );
        }

        private static bool LerpColorFloat(ref float r, ref float g, ref float b, Color target, float speed)
        {
            float dr = target.R - r;
            float dg = target.G - g;
            float db = target.B - b;
            if (Math.Abs(dr) < 0.8f && Math.Abs(dg) < 0.8f && Math.Abs(db) < 0.8f)
            {
                r = target.R;
                g = target.G;
                b = target.B;
                return false;
            }
            r += dr * speed;
            g += dg * speed;
            b += db * speed;
            return true;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color currentBack;
            Color currentFore = Color.White;

            if (IsPrimary)
            {
                currentBack = _isPressed ? _primaryDown : LerpColor(_primaryBack, _primaryHover, _hoverAnim);
            }
            else
            {
                currentBack = _isPressed ? _secondaryDown : LerpColor(_secondaryBack, _secondaryHover, _hoverAnim);
                currentFore = ThemeManager.IsDarkMode ? Color.FromArgb(244, 244, 245) : Color.FromArgb(15, 23, 42);
            }

            float inset = _isPressed ? 1f : 0f;
            RectangleF r = new RectangleF(inset, inset, Width - inset * 2, Height - inset * 2);

            // Sin bordes de 1px: fondo puro plano con esquinas redondeadas
            using (var path = GetRoundedRect(r, 8f))
            using (var b = new SolidBrush(currentBack))
            {
                g.FillPath(b, path);
            }

            TextRenderer.DrawText(
                g,
                this.Text,
                this.Font,
                ClientRectangle,
                currentFore,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
            );
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _animTimer != null)
            {
                _animTimer.Stop();
                _animTimer.Dispose();
                _animTimer = null;
            }
            base.Dispose(disposing);
        }

        private static GraphicsPath GetRoundedRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// Gráfico circular Donut estilo Wise Memory Optimizer en Rojo (Usada) y Verde (Libre)
    /// </summary>
    public class DonutRamGauge : Control
    {
        private float _displayPercent = 0f;
        private float _targetPercent = 0f;
        private Timer _animTimer;

        public Color UsedColor { get; set; } = Color.FromArgb(239, 68, 68);  // Rojo coral moderno
        public Color FreeColor { get; set; } = Color.FromArgb(16, 185, 129); // Verde esmeralda moderno

        public float Percent
        {
            get => _targetPercent;
            set
            {
                float clamped = Math.Max(0f, Math.Min(100f, value));
                if (Math.Abs(_targetPercent - clamped) > 0.05f)
                {
                    _targetPercent = clamped;
                    EnsureAnimTimer();
                }
            }
        }

        public DonutRamGauge()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
            this.Size = new Size(150, 150);
            ThemeManager.ThemeChanged += () => this.Invalidate();
            I18n.LanguageChanged += () => this.Invalidate();
        }

        private void EnsureAnimTimer()
        {
            if (_animTimer == null)
            {
                _animTimer = new Timer { Interval = 16 };
                _animTimer.Tick += OnAnimTick;
            }
            if (!_animTimer.Enabled) _animTimer.Start();
        }

        private void OnAnimTick(object sender, EventArgs e)
        {
            float diff = _targetPercent - _displayPercent;
            if (Math.Abs(diff) < 0.08f)
            {
                _displayPercent = _targetPercent;
                _animTimer.Stop();
            }
            else
            {
                // Interpolación suave continua sin saltos al actualizarse en tiempo real
                _displayPercent += diff * 0.14f;
            }
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float cx = Width / 2f;
            float cy = Height / 2f;
            float outerR = Math.Min(cx, cy) - 4f;
            float innerR = outerR * 0.65f; // Grosor estilizado

            float usedSweep = (_displayPercent / 100f) * 360f;
            float freeSweep = 360f - usedSweep;

            RectangleF outerRect = new RectangleF(cx - outerR, cy - outerR, outerR * 2, outerR * 2);
            RectangleF innerRect = new RectangleF(cx - innerR, cy - innerR, innerR * 2, innerR * 2);

            // 1. Arco Rojo (Memoria Utilizada)
            if (usedSweep > 0.5f)
            {
                using (var pathUsed = new GraphicsPath())
                {
                    pathUsed.AddArc(outerRect, -90f, usedSweep);
                    pathUsed.AddArc(innerRect, -90f + usedSweep, -usedSweep);
                    pathUsed.CloseFigure();
                    using (var br = new SolidBrush(UsedColor))
                    {
                        g.FillPath(br, pathUsed);
                    }
                }
            }

            // 2. Arco Verde (Memoria Disponible)
            if (freeSweep > 0.5f)
            {
                using (var pathFree = new GraphicsPath())
                {
                    pathFree.AddArc(outerRect, -90f + usedSweep, freeSweep);
                    pathFree.AddArc(innerRect, -90f + usedSweep + freeSweep, -freeSweep);
                    pathFree.CloseFigure();
                    using (var br = new SolidBrush(FreeColor))
                    {
                        g.FillPath(br, pathFree);
                    }
                }
            }

            // 3. Agujero central Donut (negro oscuro total)
            Color centerColor = ThemeManager.IsDarkMode ? Color.Black : Color.FromArgb(248, 249, 250);
            using (var brCenter = new SolidBrush(centerColor))
            {
                g.FillEllipse(brCenter, innerRect);
            }

            // 4. Texto Porcentaje en el centro
            string text = $"{(int)Math.Round(_displayPercent)}%";
            using (var font = new Font("Segoe UI", 21F, FontStyle.Bold))
            using (var brush = new SolidBrush(ThemeManager.IsDarkMode ? Color.White : Color.FromArgb(15, 23, 42)))
            {
                var sz = g.MeasureString(text, font);
                g.DrawString(text, font, brush, cx - sz.Width / 2f, cy - sz.Height / 2f - 4);
            }

            // 5. Subtexto traducible ("EN USO" / "IN USE" / etc.)
            using (var fontSub = new Font("Segoe UI", 7.5F, FontStyle.Bold))
            using (var brushSub = new SolidBrush(Color.FromArgb(161, 161, 170)))
            {
                string textSub = I18n.Current.DonutInUse;
                var szSub = g.MeasureString(textSub, fontSub);
                g.DrawString(textSub, fontSub, brushSub, cx - szSub.Width / 2f, cy + 13);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _animTimer != null)
            {
                _animTimer.Stop();
                _animTimer.Dispose();
                _animTimer = null;
            }
            base.Dispose(disposing);
        }
    }

    /// <summary>
    /// Tarjeta / Píldora de estadísticas limpia sin bordes de 1px y con márgenes internos garantizados
    /// </summary>
    public class StatPill : Control
    {
        private string _title = "Utilizada";
        private string _value = "-- GB";
        private Color _dotColor = Color.FromArgb(239, 68, 68);
        private bool _isHovered = false;
        private float _hoverAnim = 0f;
        private Timer _animTimer;

        public string Title { get => _title; set { _title = value; Invalidate(); } }
        public string Value { get => _value; set { _value = value; Invalidate(); } }
        public Color DotColor { get => _dotColor; set { _dotColor = value; Invalidate(); } }

        public StatPill(string title, string value, Color dotColor)
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
            this.Size = new Size(168, 36);
            _title = title;
            _value = value;
            _dotColor = dotColor;
            this.MouseEnter += (s, e) => { _isHovered = true; EnsureAnim(); };
            this.MouseLeave += (s, e) => { _isHovered = false; EnsureAnim(); };
            ThemeManager.ThemeChanged += () => Invalidate();
        }

        private void EnsureAnim()
        {
            if (_animTimer == null)
            {
                _animTimer = new Timer { Interval = 16 };
                _animTimer.Tick += (s, e) =>
                {
                    float target = _isHovered ? 1f : 0f;
                    _hoverAnim += (target - _hoverAnim) * 0.25f;
                    if (Math.Abs(target - _hoverAnim) < 0.02f)
                    {
                        _hoverAnim = target;
                        _animTimer.Stop();
                    }
                    Invalidate();
                };
            }
            if (!_animTimer.Enabled) _animTimer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Fondo plano oscuro sin borde con hover suave
            Color baseBg = ThemeManager.IsDarkMode ? Color.FromArgb(14, 14, 18) : Color.FromArgb(241, 245, 249);
            Color hoverBg = ThemeManager.IsDarkMode ? Color.FromArgb(21, 22, 29) : Color.FromArgb(226, 232, 240);
            int rCol = (int)(baseBg.R + (hoverBg.R - baseBg.R) * _hoverAnim);
            int gCol = (int)(baseBg.G + (hoverBg.G - baseBg.G) * _hoverAnim);
            int bCol = (int)(baseBg.B + (hoverBg.B - baseBg.B) * _hoverAnim);
            Color bg = Color.FromArgb(rCol, gCol, bCol);

            using (var path = GetRoundedRect(new RectangleF(0, 0, Width, Height), 6f))
            using (var br = new SolidBrush(bg))
            {
                g.FillPath(br, path);
            }

            // Indicador de color redondeado (Círculo de 8px centrado verticalmente con 10px de margen izquierdo)
            float dotSize = 8f;
            float dotX = 10f;
            float dotY = (Height - dotSize) / 2f;
            using (var dotBr = new SolidBrush(_dotColor))
            {
                g.FillEllipse(dotBr, dotX, dotY, dotSize, dotSize);
            }

            Color textMain = ThemeManager.IsDarkMode ? Color.FromArgb(244, 244, 245) : Color.FromArgb(15, 23, 42);
            Color textTitle = Color.FromArgb(161, 161, 170);

            // Ajuste dinámico de tamaño de fuente para garantizar que NADA se salga de los márgenes en cualquier DPI o idioma
            float fontSize = 8.5F;
            using (var testFont = new Font("Segoe UI", fontSize, FontStyle.Regular))
            using (var testFontBold = new Font("Segoe UI", fontSize, FontStyle.Bold))
            {
                int titleMeasured = TextRenderer.MeasureText(_title + ":", testFont).Width;
                int valMeasured = TextRenderer.MeasureText(_value, testFontBold).Width;
                int totalNeeded = 22 + titleMeasured + valMeasured + 14;

                if (totalNeeded > Width)
                {
                    fontSize = 7.75F;
                }
            }

            using (var font = new Font("Segoe UI", fontSize, FontStyle.Regular))
            using (var fontBold = new Font("Segoe UI", fontSize, FontStyle.Bold))
            {
                // Título a la izquierda después del punto (X = 22)
                int titleX = 22;
                Rectangle rectTitle = new Rectangle(titleX, 0, Width - titleX - 8, Height);
                TextRenderer.DrawText(
                    g,
                    _title + ":",
                    font,
                    rectTitle,
                    textTitle,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                );

                // Valor alineado a la derecha con 10px de margen interior garantizado
                Rectangle rectValue = new Rectangle(0, 0, Width - 10, Height);
                TextRenderer.DrawText(
                    g,
                    _value,
                    fontBold,
                    rectValue,
                    textMain,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                );
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _animTimer != null)
            {
                _animTimer.Stop();
                _animTimer.Dispose();
                _animTimer = null;
            }
            base.Dispose(disposing);
        }

        private static GraphicsPath GetRoundedRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    public class CompactSwitch : Control
    {
        private bool _checked = true;
        private string _text = "";
        private string _subtext = "";
        private bool _isHovered = false;

        public event EventHandler CheckedChanged;

        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    Invalidate();
                    CheckedChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public override string Text
        {
            get => _text;
            set { _text = value; Invalidate(); }
        }

        public string Subtext
        {
            get => _subtext;
            set { _subtext = value; Invalidate(); }
        }

        public CompactSwitch(string text, string subtext = "", bool defaultChecked = true)
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
            this.Size = new Size(330, string.IsNullOrEmpty(subtext) ? 30 : 44);
            this.Cursor = Cursors.Hand;
            _text = text;
            _subtext = subtext;
            _checked = defaultChecked;

            this.Click += (s, e) => this.Checked = !this.Checked;
            this.MouseEnter += (s, e) => { _isHovered = true; Invalidate(); };
            this.MouseLeave += (s, e) => { _isHovered = false; Invalidate(); };
            ThemeManager.ThemeChanged += () => Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            bool isDark = ThemeManager.IsDarkMode;

            // Switch
            float swX = 2f;
            float swY = string.IsNullOrEmpty(_subtext) ? 6f : 12f;
            float swW = 34f;
            float swH = 18f;
            RectangleF swRect = new RectangleF(swX, swY, swW, swH);

            Color pillColor = _checked
                ? (_isHovered ? Color.FromArgb(5, 150, 105) : Color.FromArgb(16, 185, 129)) // Verde esmeralda al activarse
                : (isDark ? (_isHovered ? Color.FromArgb(63, 63, 70) : Color.FromArgb(39, 39, 42)) : (_isHovered ? Color.FromArgb(203, 213, 225) : Color.FromArgb(226, 232, 240)));
            Color knobColor = Color.White;

            using (var path = GetPillPath(swRect))
            using (var brush = new SolidBrush(pillColor))
            {
                g.FillPath(brush, path);
            }

            float knobSize = 12f;
            float knobY = swY + (swH - knobSize) / 2f;
            float knobX = _checked ? (swX + swW - knobSize - 3f) : (swX + 3f);

            using (var knobBrush = new SolidBrush(knobColor))
            {
                g.FillEllipse(knobBrush, knobX, knobY, knobSize, knobSize);
            }

            // Text
            Color textCol = isDark ? Color.FromArgb(244, 244, 245) : Color.FromArgb(15, 23, 42);
            using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (var brush = new SolidBrush(textCol))
            {
                g.DrawString(_text, font, brush, new PointF(44, string.IsNullOrEmpty(_subtext) ? 5 : 4));
            }

            if (!string.IsNullOrEmpty(_subtext))
            {
                using (var fontSub = new Font("Segoe UI", 7.5F, FontStyle.Regular))
                using (var brushSub = new SolidBrush(Color.FromArgb(161, 161, 170)))
                {
                    g.DrawString(_subtext, fontSub, brushSub, new PointF(44, 23));
                }
            }
        }

        private static GraphicsPath GetPillPath(RectangleF r)
        {
            var p = new GraphicsPath();
            float d = r.Height;
            p.AddArc(r.X, r.Y, d, d, 90, 180);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 180);
            p.CloseFigure();
            return p;
        }
    }

    public class ModernSlider : Control
    {
        private int _value = 80;
        private int _minimum = 1;
        private int _maximum = 100;
        private bool _isDragging = false;
        private bool _isHovered = false;
        private float _hoverAnim = 0f;
        private float _visualRatio = (80f - 1f) / (100f - 1f);
        private float _enabledAnim = 1f;
        private Color _targetAccent = Color.FromArgb(96, 205, 255);
        private float _curR = 96f, _curG = 205f, _curB = 255f;
        private Timer _animTimer;

        public event EventHandler ValueChanged;

        public Color AccentColor
        {
            get => _targetAccent;
            set
            {
                if (_targetAccent != value)
                {
                    _targetAccent = value;
                    if (!IsHandleCreated)
                    {
                        _curR = value.R;
                        _curG = value.G;
                        _curB = value.B;
                        Invalidate();
                    }
                    else
                    {
                        EnsureSliderAnim();
                    }
                }
            }
        }

        public int Minimum
        {
            get => _minimum;
            set { _minimum = value; SyncRatioImmediateIfUncreated(); Invalidate(); }
        }

        public int Maximum
        {
            get => _maximum;
            set { _maximum = Math.Max(_minimum + 1, value); SyncRatioImmediateIfUncreated(); Invalidate(); }
        }

        public int Value
        {
            get => _value;
            set
            {
                int clamped = Math.Min(_maximum, Math.Max(_minimum, value));
                if (_value != clamped)
                {
                    _value = clamped;
                    if (!IsHandleCreated)
                    {
                        SyncRatioImmediateIfUncreated();
                        Invalidate();
                    }
                    else
                    {
                        EnsureSliderAnim();
                    }
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private float TargetRatio => (_maximum > _minimum) ? (float)(_value - _minimum) / (_maximum - _minimum) : 0f;

        private void SyncRatioImmediateIfUncreated()
        {
            if (!IsHandleCreated)
            {
                _visualRatio = TargetRatio;
            }
        }

        public ModernSlider()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
            this.Size = new Size(200, 24);
            this.Cursor = Cursors.Hand;
            ThemeManager.ThemeChanged += () => this.Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (!IsHandleCreated)
            {
                _enabledAnim = Enabled ? 1f : 0f;
                Invalidate();
            }
            else
            {
                EnsureSliderAnim();
            }
        }

        private void EnsureSliderAnim()
        {
            if (_animTimer == null)
            {
                _animTimer = new Timer { Interval = 16 };
                _animTimer.Tick += (s, e) =>
                {
                    bool moving = false;

                    float targetHover = (_isHovered || _isDragging) ? 1f : 0f;
                    if (Math.Abs(targetHover - _hoverAnim) > 0.015f)
                    {
                        _hoverAnim += (targetHover - _hoverAnim) * 0.25f;
                        moving = true;
                    }
                    else _hoverAnim = targetHover;

                    float targetRatio = TargetRatio;
                    if (Math.Abs(targetRatio - _visualRatio) > 0.002f)
                    {
                        float speed = _isDragging ? 0.36f : 0.24f;
                        _visualRatio += (targetRatio - _visualRatio) * speed;
                        moving = true;
                    }
                    else _visualRatio = targetRatio;

                    float targetEn = Enabled ? 1f : 0f;
                    if (Math.Abs(targetEn - _enabledAnim) > 0.015f)
                    {
                        _enabledAnim += (targetEn - _enabledAnim) * 0.22f;
                        moving = true;
                    }
                    else _enabledAnim = targetEn;

                    float dr = _targetAccent.R - _curR;
                    float dg = _targetAccent.G - _curG;
                    float db = _targetAccent.B - _curB;
                    if (Math.Abs(dr) > 0.8f || Math.Abs(dg) > 0.8f || Math.Abs(db) > 0.8f)
                    {
                        _curR += dr * 0.18f;
                        _curG += dg * 0.18f;
                        _curB += db * 0.18f;
                        moving = true;
                    }
                    else
                    {
                        _curR = _targetAccent.R;
                        _curG = _targetAccent.G;
                        _curB = _targetAccent.B;
                    }

                    Invalidate();
                    if (!moving) _animTimer.Stop();
                };
            }
            if (!_animTimer.Enabled) _animTimer.Start();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            EnsureSliderAnim();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            EnsureSliderAnim();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && Enabled)
            {
                _isDragging = true;
                EnsureSliderAnim();
                UpdateValueFromMouse(e.X);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_isDragging && Enabled)
            {
                UpdateValueFromMouse(e.X);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _isDragging = false;
            EnsureSliderAnim();
        }

        private void UpdateValueFromMouse(int mouseX)
        {
            int thumbRadius = 9;
            int trackStart = thumbRadius + 1;
            int trackWidth = Width - (trackStart * 2);
            if (trackWidth <= 0) return;

            float ratio = (float)(mouseX - trackStart) / trackWidth;
            ratio = Math.Max(0f, Math.Min(1f, ratio));
            int newVal = (int)Math.Round(_minimum + ratio * (_maximum - _minimum));
            this.Value = newVal;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int thumbRadius = 9;
            int trackStart = thumbRadius + 1;
            int trackWidth = Width - (trackStart * 2);
            float trackH = 5f;
            float trackY = (Height - trackH) / 2f;

            float ratio = Math.Max(0f, Math.Min(1f, _visualRatio));
            float thumbX = trackStart + (ratio * trackWidth);
            float thumbY = Height / 2f;

            Color inactiveTrackColor = ThemeManager.IsDarkMode ? Color.FromArgb(42, 43, 50) : Color.FromArgb(226, 232, 240);
            using (GraphicsPath path = GetRoundedRect(new RectangleF(trackStart, trackY, trackWidth, trackH), 2.5f))
            using (SolidBrush b = new SolidBrush(inactiveTrackColor))
            {
                g.FillPath(b, path);
            }

            Color disabledColor = ThemeManager.IsDarkMode ? Color.FromArgb(71, 85, 105) : Color.FromArgb(203, 213, 225);
            Color curColor = Color.FromArgb(
                Math.Max(0, Math.Min(255, (int)Math.Round(_curR))),
                Math.Max(0, Math.Min(255, (int)Math.Round(_curG))),
                Math.Max(0, Math.Min(255, (int)Math.Round(_curB)))
            );
            Color activeColor = Color.FromArgb(
                (int)(disabledColor.R + (curColor.R - disabledColor.R) * _enabledAnim),
                (int)(disabledColor.G + (curColor.G - disabledColor.G) * _enabledAnim),
                (int)(disabledColor.B + (curColor.B - disabledColor.B) * _enabledAnim)
            );

            if (thumbX > trackStart + 0.5f)
            {
                using (GraphicsPath path = GetRoundedRect(new RectangleF(trackStart, trackY, thumbX - trackStart, trackH), 2.5f))
                using (SolidBrush b = new SolidBrush(activeColor))
                {
                    g.FillPath(b, path);
                }
            }

            // Thumb estilo Windows 11 doble anillo animado
            float outerSize = 16f + (_hoverAnim * 2.2f);
            RectangleF outerRect = new RectangleF(thumbX - outerSize / 2f, thumbY - outerSize / 2f, outerSize, outerSize);
            using (SolidBrush outerBrush = new SolidBrush(Color.FromArgb(48, 49, 58)))
            {
                g.FillEllipse(outerBrush, outerRect);
            }

            float ringSize = outerSize - 2f;
            RectangleF ringRect = new RectangleF(thumbX - ringSize / 2f, thumbY - ringSize / 2f, ringSize, ringSize);
            using (SolidBrush whiteBrush = new SolidBrush(Color.FromArgb(244, 244, 248)))
            {
                g.FillEllipse(whiteBrush, ringRect);
            }

            float innerSize = 6.5f + (_hoverAnim * 2.5f);
            RectangleF innerRect = new RectangleF(thumbX - innerSize / 2f, thumbY - innerSize / 2f, innerSize, innerSize);
            using (SolidBrush innerBrush = new SolidBrush(activeColor))
            {
                g.FillEllipse(innerBrush, innerRect);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _animTimer != null)
            {
                _animTimer.Stop();
                _animTimer.Dispose();
                _animTimer = null;
            }
            base.Dispose(disposing);
        }

        private GraphicsPath GetRoundedRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// Lista de procesos desplazable con rueda del ratón o arrastre, sin barra de scroll visible
    /// </summary>
    public class SmoothProcessList : Control
    {
        private List<ProcessMemoryItem> _items = new List<ProcessMemoryItem>();
        private float _scrollOffset = 0f;
        private float _targetScrollOffset = 0f;
        private int _rowHeight = 32;
        private int _hoveredIndex = -1;
        private bool _isDragging = false;
        private int _dragStartY = 0;
        private float _dragStartScroll = 0f;
        private Timer _scrollTimer;

        public SmoothProcessList()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
            this.Cursor = Cursors.Default;
            I18n.LanguageChanged += () => this.Invalidate();
        }

        private void EnsureScrollTimer()
        {
            if (_scrollTimer == null)
            {
                _scrollTimer = new Timer { Interval = 16 };
                _scrollTimer.Tick += (s, e) =>
                {
                    _scrollOffset += (_targetScrollOffset - _scrollOffset) * 0.25f;
                    if (Math.Abs(_targetScrollOffset - _scrollOffset) < 0.5f)
                    {
                        _scrollOffset = _targetScrollOffset;
                        _scrollTimer.Stop();
                    }
                    UpdateHoverFromCursor();
                    Invalidate();
                };
            }
            if (!_scrollTimer.Enabled) _scrollTimer.Start();
        }

        public void SetItems(List<ProcessMemoryItem> items)
        {
            _items = items ?? new List<ProcessMemoryItem>();
            ClampScroll();
            Invalidate();
        }

        public void ScrollBy(int wheelDelta)
        {
            float step = (float)Math.Round((-wheelDelta / 120.0) * (_rowHeight * 1.25));
            if (Math.Abs(step) < 1f) step = wheelDelta > 0 ? -24f : 24f;
            _targetScrollOffset += step;
            ClampScroll();
            EnsureScrollTimer();
        }

        private void ClampScroll()
        {
            float maxScroll = Math.Max(0f, (_items.Count * _rowHeight) - Height);
            if (_targetScrollOffset < 0f) _targetScrollOffset = 0f;
            if (_targetScrollOffset > maxScroll) _targetScrollOffset = maxScroll;
            if (_scrollOffset < 0f) _scrollOffset = 0f;
            if (_scrollOffset > maxScroll) _scrollOffset = maxScroll;
        }

        private void UpdateHoverFromCursor()
        {
            Point pt = PointToClient(Cursor.Position);
            if (ClientRectangle.Contains(pt))
            {
                int idx = (int)(pt.Y + _scrollOffset) / _rowHeight;
                _hoveredIndex = (idx >= 0 && idx < _items.Count) ? idx : -1;
            }
            else
            {
                _hoveredIndex = -1;
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            ScrollBy(e.Delta);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && _items.Count * _rowHeight > Height)
            {
                _isDragging = true;
                _dragStartY = e.Y;
                _dragStartScroll = _targetScrollOffset;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (_isDragging)
            {
                int deltaY = e.Y - _dragStartY;
                _targetScrollOffset = _dragStartScroll - deltaY;
                _scrollOffset = _targetScrollOffset;
                ClampScroll();
                Invalidate();
            }
            else
            {
                int idx = (int)(e.Y + _scrollOffset) / _rowHeight;
                int newHover = (idx >= 0 && idx < _items.Count) ? idx : -1;
                if (newHover != _hoveredIndex)
                {
                    _hoveredIndex = newHover;
                    Invalidate();
                }
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _isDragging = false;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hoveredIndex = -1;
            _isDragging = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.SetClip(new Rectangle(0, 0, Width, Height));

            if (_items == null || _items.Count == 0)
            {
                using (var f = new Font("Segoe UI", 8.5F))
                {
                    TextRenderer.DrawText(g, I18n.Current.LoadingProcesses, f, ClientRectangle, Color.FromArgb(113, 113, 122),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
                return;
            }

            Color textName = ThemeManager.IsDarkMode ? Color.FromArgb(244, 244, 245) : Color.FromArgb(15, 23, 42);
            Color textMem = Color.FromArgb(16, 185, 129);
            Color hoverBg = Color.FromArgb(18, 18, 24);

            using (var fontName = new Font("Segoe UI", 8.75F, FontStyle.Regular))
            using (var fontMem = new Font("Segoe UI", 8.75F, FontStyle.Bold))
            {
                for (int i = 0; i < _items.Count; i++)
                {
                    int rowY = (int)Math.Round((i * _rowHeight) - _scrollOffset);
                    if (rowY + _rowHeight < 0 || rowY > Height) continue;

                    Rectangle rowRect = new Rectangle(0, rowY, Width, _rowHeight - 2);

                    if (i == _hoveredIndex)
                    {
                        using (var brHover = new SolidBrush(hoverBg))
                        using (var path = GetRoundedRectPath(new RectangleF(4, rowY + 1, Width - 8, _rowHeight - 4), 5f))
                        {
                            g.FillPath(brHover, path);
                        }
                    }

                    var item = _items[i];
                    string displayTitle = item.InstanceCount > 1
                        ? $"{i + 1}. {item.Name} ({item.InstanceCount})"
                        : $"{i + 1}. {item.Name}";

                    Rectangle rectName = new Rectangle(12, rowY, Width - 104, _rowHeight - 2);
                    TextRenderer.DrawText(
                        g,
                        displayTitle,
                        fontName,
                        rectName,
                        textName,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis
                    );

                    Rectangle rectMem = new Rectangle(Width - 92, rowY, 78, _rowHeight - 2);
                    TextRenderer.DrawText(
                        g,
                        item.Formatted,
                        fontMem,
                        rectMem,
                        textMem,
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                    );
                }
            }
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

        private static GraphicsPath GetRoundedRectPath(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// Barra lateral estilo Administrador de Tareas de Windows 11 (con botón hamburguesa ☰ expandible, sin menús flotantes)
    /// </summary>
    public class SidebarNav : Control
    {
        private int _activeIndex = 0; // 0 = Optimizer, 1 = Options, 2 = Language
        private int _hoveredSlot = -99; // -1 = Hamburger, 0..2 = Items
        private bool _isExpanded = false;
        private float _pillY = 50f;
        private float _targetPillY = 50f;
        private float _animWidth = 48f;
        private float _targetWidth = 48f;
        private readonly float[] _slotHover = new float[4]; // index 0 -> -1 (Ham), 1..3 -> 0..2
        private Timer _navAnimTimer;
        private readonly ToolTip _toolTip;
        private string[] _labels = new[] { "Optimizador", "Opciones", "Idioma" };

        private const int COLLAPSED_W = 48;
        private const int EXPANDED_W = 168;

        public event Action<int> PageSelected;

        public int ActiveIndex
        {
            get => _activeIndex;
            set
            {
                if (_activeIndex != value)
                {
                    _activeIndex = value;
                    _targetPillY = GetSlotRect(value).Y;
                    EnsureNavAnimTimer();
                }
            }
        }

        public bool IsExpanded
        {
            get => _isExpanded;
            set
            {
                if (_isExpanded != value)
                {
                    _isExpanded = value;
                    _targetWidth = _isExpanded ? EXPANDED_W : COLLAPSED_W;
                    if (_isExpanded) this.BringToFront();
                    EnsureNavAnimTimer();
                }
            }
        }

        private void EnsureNavAnimTimer()
        {
            if (_navAnimTimer == null)
            {
                _navAnimTimer = new Timer { Interval = 16 };
                _navAnimTimer.Tick += (s, e) =>
                {
                    bool moving = false;

                    if (Math.Abs(_targetPillY - _pillY) > 0.5f)
                    {
                        _pillY += (_targetPillY - _pillY) * 0.28f;
                        moving = true;
                    }
                    else
                    {
                        _pillY = _targetPillY;
                    }

                    if (Math.Abs(_targetWidth - _animWidth) > 0.8f)
                    {
                        _animWidth += (_targetWidth - _animWidth) * 0.28f;
                        this.Width = (int)Math.Round(_animWidth);
                        moving = true;
                    }
                    else
                    {
                        _animWidth = _targetWidth;
                        this.Width = (int)_targetWidth;
                    }

                    for (int idx = 0; idx < 4; idx++)
                    {
                        int slotVal = idx - 1;
                        float targetH = (_hoveredSlot == slotVal) ? 1f : 0f;
                        if (Math.Abs(targetH - _slotHover[idx]) > 0.02f)
                        {
                            _slotHover[idx] += (targetH - _slotHover[idx]) * 0.25f;
                            moving = true;
                        }
                        else
                        {
                            _slotHover[idx] = targetH;
                        }
                    }

                    Invalidate();
                    if (!moving) _navAnimTimer.Stop();
                };
            }
            if (!_navAnimTimer.Enabled) _navAnimTimer.Start();
        }

        public SidebarNav()
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.Width = COLLAPSED_W;
            this.BackColor = Color.FromArgb(10, 10, 13);
            this.Cursor = Cursors.Default;

            _toolTip = new ToolTip
            {
                InitialDelay = 300,
                ReshowDelay = 100
            };
        }

        public void UpdateLabels(string homeLabel, string optionsLabel, string langLabel)
        {
            _labels = new[] { homeLabel, optionsLabel, langLabel };
            Invalidate();
        }

        private Rectangle GetSlotRect(int slot)
        {
            int marginX = 4;
            int w = Width - (marginX * 2);
            switch (slot)
            {
                case -1: return new Rectangle(marginX, 8, w, 36);              // Hamburguesa ☰
                case 0: return new Rectangle(marginX, 50, w, 38);              // Optimizador
                case 1: return new Rectangle(marginX, 92, w, 38);              // Opciones (Configuración)
                case 2: return new Rectangle(marginX, 134, w, 38);             // Idioma
                default: return Rectangle.Empty;
            }
        }

        private int HitTest(Point pt)
        {
            for (int s = -1; s <= 2; s++)
            {
                if (GetSlotRect(s).Contains(pt)) return s;
            }
            return -99;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int hit = HitTest(e.Location);
            if (hit != _hoveredSlot)
            {
                _hoveredSlot = hit;
                this.Cursor = hit >= -1 ? Cursors.Hand : Cursors.Default;
                if (!_isExpanded && hit >= 0 && hit < _labels.Length)
                {
                    _toolTip.SetToolTip(this, _labels[hit]);
                }
                else
                {
                    _toolTip.SetToolTip(this, "");
                }
                EnsureNavAnimTimer();
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (_hoveredSlot != -99)
            {
                _hoveredSlot = -99;
                EnsureNavAnimTimer();
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button == MouseButtons.Left)
            {
                int hit = HitTest(e.Location);
                if (hit == -1)
                {
                    this.IsExpanded = !this.IsExpanded;
                }
                else if (hit >= 0)
                {
                    if (_isExpanded) this.IsExpanded = false;
                    PageSelected?.Invoke(hit);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Fondo estilo barra lateral Administrador de Tareas (sin bordes de 1px)
            using (var bgBrush = new SolidBrush(Color.FromArgb(10, 10, 13)))
            {
                g.FillRectangle(bgBrush, ClientRectangle);
            }

            // Acento azul Windows 11 Task Manager
            Color winBlue = Color.FromArgb(96, 205, 255);
            Color activeBg = Color.FromArgb(24, 24, 30);
            Color hoverBg = Color.FromArgb(18, 18, 23);

            // 1. Botón Hamburguesa (☰) con hover animado
            Rectangle hamRect = GetSlotRect(-1);
            float hamHover = _slotHover[0];
            if (hamHover > 0.02f)
            {
                Color hb = Color.FromArgb((int)(hamHover * 255), hoverBg.R, hoverBg.G, hoverBg.B);
                using (var path = GetRoundedRectPath(hamRect, 5f))
                using (var br = new SolidBrush(hb))
                {
                    g.FillPath(br, path);
                }
            }
            Color hamStroke = Color.FromArgb(
                (int)(180 + 75 * hamHover),
                (int)(184 + 71 * hamHover),
                (int)(194 + 61 * hamHover));
            DrawHamburgerIcon(g, new Rectangle(hamRect.X, hamRect.Y, 40, hamRect.Height), hamStroke);

            // 2. Ítems de navegación con hover suave y fade gradual de etiquetas al expandir
            float labelFade = Math.Max(0f, Math.Min(1f, (_animWidth - 62f) / 76f));
            using (var labelFont = new Font("Segoe UI", 9F, FontStyle.Regular))
            using (var labelFontBold = new Font("Segoe UI", 9F, FontStyle.Bold))
            {
                for (int i = 0; i < 3; i++)
                {
                    Rectangle r = GetSlotRect(i);
                    bool isActive = (i == _activeIndex);
                    float hv = _slotHover[i + 1];

                    Color slotBg = Color.FromArgb(10, 10, 13);
                    if (isActive)
                    {
                        slotBg = activeBg;
                    }
                    else if (hv > 0.02f)
                    {
                        slotBg = Color.FromArgb(
                            (int)(10 + (hoverBg.R - 10) * hv),
                            (int)(10 + (hoverBg.G - 10) * hv),
                            (int)(13 + (hoverBg.B - 13) * hv));
                    }

                    if (isActive || hv > 0.02f)
                    {
                        using (var path = GetRoundedRectPath(r, 5f))
                        using (var br = new SolidBrush(slotBg))
                        {
                            g.FillPath(br, path);
                        }
                    }

                    Color iconCol = isActive
                        ? Color.White
                        : Color.FromArgb(
                            (int)(161 + (228 - 161) * hv),
                            (int)(166 + (228 - 166) * hv),
                            (int)(178 + (231 - 178) * hv));
                    Rectangle iconBox = new Rectangle(r.X, r.Y, 40, r.Height);
                    DrawNavIcon(g, i, iconBox, iconCol, isActive ? winBlue : iconCol);

                    if (labelFade > 0.03f && i < _labels.Length)
                    {
                        Color targetTxt = isActive ? Color.White : Color.FromArgb(212, 212, 216);
                        Color fadeTxt = Color.FromArgb(
                            (int)(slotBg.R + (targetTxt.R - slotBg.R) * labelFade),
                            (int)(slotBg.G + (targetTxt.G - slotBg.G) * labelFade),
                            (int)(slotBg.B + (targetTxt.B - slotBg.B) * labelFade));
                        Rectangle textRect = new Rectangle(r.X + 42, r.Y, Math.Max(0, r.Width - 48), r.Height);
                        TextRenderer.DrawText(
                            g,
                            _labels[i],
                            isActive ? labelFontBold : labelFont,
                            textRect,
                            fadeTxt,
                            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                        );
                    }
                }

                // Píldora vertical azul animada deslizándose estilo Windows 11
                RectangleF pill = new RectangleF(5f, _pillY + (38 - 16) / 2f, 3f, 16f);
                using (var pillPath = GetRoundedRectPath(pill, 1.5f))
                using (var pillBr = new SolidBrush(winBlue))
                {
                    g.FillPath(pillBr, pillPath);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_navAnimTimer != null)
                {
                    _navAnimTimer.Stop();
                    _navAnimTimer.Dispose();
                    _navAnimTimer = null;
                }
                _toolTip?.Dispose();
            }
            base.Dispose(disposing);
        }

        private static string GetFluentIconFontName()
        {
            using (var col = new System.Drawing.Text.InstalledFontCollection())
            {
                foreach (var fam in col.Families)
                {
                    if (fam.Name == "Segoe Fluent Icons") return "Segoe Fluent Icons";
                }
                foreach (var fam in col.Families)
                {
                    if (fam.Name == "Segoe MDL2 Assets") return "Segoe MDL2 Assets";
                }
            }
            return "Segoe UI Symbol";
        }

        private static readonly string _iconFontName = GetFluentIconFontName();

        private void DrawHamburgerIcon(Graphics g, Rectangle r, Color stroke)
        {
            using (var font = new Font(_iconFontName, 12.5F, FontStyle.Regular))
            {
                TextRenderer.DrawText(g, "\uE700", font, r, stroke,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private void DrawNavIcon(Graphics g, int index, Rectangle r, Color stroke, Color accent)
        {
            string glyph = "\uEC4A";
            if (index == 0) glyph = "\uEC4A";      // Speedometer / Performance (Windows 11 Task Manager)
            else if (index == 1) glyph = "\uE713"; // Settings Gear (Windows 11 oficial)
            else if (index == 2) glyph = "\uE774"; // Globe / Language

            using (var font = new Font(_iconFontName, 13F, FontStyle.Regular))
            {
                TextRenderer.DrawText(g, glyph, font, r, stroke,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        private static GraphicsPath GetRoundedRectPath(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// Tarjeta de opción estilo Configuración de Windows 11 (Texto a la izquierda, Switch a la derecha)
    /// </summary>
    public class Win11SettingCard : Control
    {
        private bool _checked = true;
        private string _title = "";
        private string _subtitle = "";
        private bool _isHovered = false;
        private float _toggleAnim = 1f;
        private float _hoverAnim = 0f;
        private Timer _toggleTimer;

        public event EventHandler CheckedChanged;

        public bool Checked
        {
            get => _checked;
            set
            {
                if (_checked != value)
                {
                    _checked = value;
                    EnsureToggleTimer();
                    CheckedChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        public string Title { get => _title; set { _title = value; Invalidate(); } }
        public string Subtitle { get => _subtitle; set { _subtitle = value; Invalidate(); } }

        public Win11SettingCard(string title, string subtitle, bool defaultChecked = true)
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.Size = new Size(344, 54);
            this.BackColor = Color.Black;
            this.Cursor = Cursors.Hand;
            _title = title;
            _subtitle = subtitle;
            _checked = defaultChecked;
            _toggleAnim = defaultChecked ? 1f : 0f;

            this.Click += (s, e) => this.Checked = !this.Checked;
            this.MouseEnter += (s, e) => { _isHovered = true; EnsureToggleTimer(); };
            this.MouseLeave += (s, e) => { _isHovered = false; EnsureToggleTimer(); };
        }

        private void EnsureToggleTimer()
        {
            if (_toggleTimer == null)
            {
                _toggleTimer = new Timer { Interval = 16 };
                _toggleTimer.Tick += (s, e) =>
                {
                    bool moving = false;

                    float targetToggle = _checked ? 1f : 0f;
                    if (Math.Abs(targetToggle - _toggleAnim) > 0.015f)
                    {
                        _toggleAnim += (targetToggle - _toggleAnim) * 0.28f;
                        moving = true;
                    }
                    else _toggleAnim = targetToggle;

                    float targetHover = _isHovered ? 1f : 0f;
                    if (Math.Abs(targetHover - _hoverAnim) > 0.015f)
                    {
                        _hoverAnim += (targetHover - _hoverAnim) * 0.25f;
                        moving = true;
                    }
                    else _hoverAnim = targetHover;

                    Invalidate();
                    if (!moving) _toggleTimer.Stop();
                };
            }
            if (!_toggleTimer.Enabled) _toggleTimer.Start();
        }

        private static Color LerpColor(Color a, Color b, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return Color.FromArgb(
                (int)(a.A + (b.A - a.A) * t),
                (int)(a.R + (b.R - a.R) * t),
                (int)(a.G + (b.G - a.G) * t),
                (int)(a.B + (b.B - a.B) * t)
            );
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color cardBg = LerpColor(Color.FromArgb(14, 14, 19), Color.FromArgb(21, 22, 29), _hoverAnim);
            using (var path = GetRoundedRectPath(new RectangleF(0, 0, Width, Height), 6f))
            using (var br = new SolidBrush(cardBg))
            {
                g.FillPath(br, path);
            }

            // Textos a la izquierda (altura amplia para no cortar colas de letras g, j, p, q, y)
            int textMaxW = Width - 70;
            using (var fTitle = new Font("Segoe UI", 9.25F, FontStyle.Bold))
            using (var fSub = new Font("Segoe UI", 7.75F, FontStyle.Regular))
            {
                TextRenderer.DrawText(
                    g,
                    _title,
                    fTitle,
                    new Rectangle(14, 6, textMaxW, 20),
                    Color.FromArgb(244, 244, 245),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix
                );

                TextRenderer.DrawText(
                    g,
                    _subtitle,
                    fSub,
                    new Rectangle(14, 24, textMaxW, 19),
                    Color.FromArgb(152, 155, 166),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix
                );
            }

            // Switch Windows 11 animado a la derecha
            float swW = 38f;
            float swH = 19f;
            float swX = Width - swW - 14f;
            float swY = (Height - swH) / 2f;
            RectangleF swRect = new RectangleF(swX, swY, swW, swH);

            Color fillCol = LerpColor(Color.FromArgb(24, 24, 30), Color.FromArgb(96, 205, 255), _toggleAnim);
            using (var swPath = GetPillPath(swRect))
            using (var brFill = new SolidBrush(fillCol))
            {
                g.FillPath(brFill, swPath);
                if (_toggleAnim < 0.95f)
                {
                    int ringAlpha = (int)((1f - _toggleAnim) * 255);
                    using (var penRing = new Pen(Color.FromArgb(ringAlpha, 113, 113, 122), 1.3f))
                    {
                        g.DrawPath(penRing, swPath);
                    }
                }
            }

            float knobSize = 11f + (_toggleAnim * 2f);
            float minX = swX + 4f;
            float maxX = swX + swW - knobSize - 3f;
            float knobX = minX + (maxX - minX) * _toggleAnim;
            float knobY = swY + (swH - knobSize) / 2f;
            Color knobCol = LerpColor(Color.FromArgb(180, 184, 194), Color.FromArgb(10, 10, 14), _toggleAnim);
            using (var brKnob = new SolidBrush(knobCol))
            {
                g.FillEllipse(brKnob, knobX, knobY, knobSize, knobSize);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _toggleTimer != null)
            {
                _toggleTimer.Stop();
                _toggleTimer.Dispose();
                _toggleTimer = null;
            }
            base.Dispose(disposing);
        }

        private static GraphicsPath GetPillPath(RectangleF r)
        {
            GraphicsPath p = new GraphicsPath();
            float d = r.Height;
            p.AddArc(r.X, r.Y, d, d, 90, 180);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 180);
            p.CloseFigure();
            return p;
        }

        private static GraphicsPath GetRoundedRectPath(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// Tarjeta de umbral con transición suave de color, ancho de píldora y expansión del aviso de peligro
    /// </summary>
    public class ThresholdSettingCard : Control
    {
        public const int BaseCardHeight = 72;
        public const int WarnExtraHeight = 45;

        private readonly ModernSlider _slider;
        private string _title = "Limpiar al superar:";
        private string _hintVeryLow = "Muy bajo";
        private string _hintSafe = "Recomendado";
        private string _hintModerate = "Alto";
        private string _hintDanger = "Peligroso";
        private string _warningLowBanner = "";
        private string _warningBanner = "";
        private string _activeWarningText = "";
        private bool _autoEnabled = true;

        private float _curR = 96f, _curG = 205f, _curB = 255f;
        private float _badgeWidthAnim = 110f;
        private float _targetBadgeWidth = 110f;
        private float _warnAnim = 0f;
        private float _enabledAnim = 1f;
        private float _hoverAnim = 0f;
        private bool _isHovered = false;
        private Timer _animTimer;

        public event EventHandler ValueChanged;
        public event EventHandler LayoutHeightChanged;

        public int Value
        {
            get => _slider.Value;
            set
            {
                _slider.Value = value;
                SyncTargetVisuals(!IsHandleCreated);
            }
        }

        public bool AutoEnabled
        {
            get => _autoEnabled;
            set
            {
                if (_autoEnabled != value)
                {
                    _autoEnabled = value;
                    _slider.Enabled = value;
                    SyncTargetVisuals(!IsHandleCreated);
                }
            }
        }

        public string Title
        {
            get => _title;
            set { _title = value ?? ""; Invalidate(); }
        }

        public ModernSlider Slider => _slider;

        public void SetTexts(
            string title,
            string hintVeryLow,
            string hintSafe,
            string hintModerate,
            string hintDanger,
            string warningLowBanner,
            string warningHighBanner)
        {
            _title = title ?? "";
            _hintVeryLow = hintVeryLow ?? "";
            _hintSafe = hintSafe ?? "";
            _hintModerate = hintModerate ?? "";
            _hintDanger = hintDanger ?? "";
            _warningLowBanner = warningLowBanner ?? "";
            _warningBanner = warningHighBanner ?? "";
            UpdateActiveWarningText(_slider.Value);
            SyncTargetVisuals(!IsHandleCreated);
            Invalidate();
        }

        public ThresholdSettingCard(int initialValue, bool autoEnabled)
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.BackColor = Color.Black;
            this.Size = new Size(344, IsWarningZone(initialValue) ? BaseCardHeight + WarnExtraHeight : BaseCardHeight);

            _autoEnabled = autoEnabled;
            _enabledAnim = autoEnabled ? 1f : 0f;
            _warnAnim = IsWarningZone(initialValue) ? 1f : 0f;

            _slider = new ModernSlider
            {
                Location = new Point(10, 32),
                Size = new Size(324, 24),
                Minimum = 1,
                Maximum = 100,
                Value = initialValue,
                Enabled = autoEnabled,
                AccentColor = GetTargetAccent(initialValue, autoEnabled)
            };
            _slider.ValueChanged += (s, e) =>
            {
                UpdateActiveWarningText(_slider.Value);
                SyncTargetVisuals(false);
                ValueChanged?.Invoke(this, EventArgs.Empty);
            };
            _slider.MouseEnter += (s, e) => { _isHovered = true; EnsureAnim(); };
            _slider.MouseLeave += (s, e) => { _isHovered = false; EnsureAnim(); };
            this.Controls.Add(_slider);

            this.MouseEnter += (s, e) => { _isHovered = true; EnsureAnim(); };
            this.MouseLeave += (s, e) => { _isHovered = false; EnsureAnim(); };

            SyncTargetVisuals(true);
        }

        private static bool IsWarningZone(int val) => val < 50 || val >= 86;

        private void UpdateActiveWarningText(int val)
        {
            if (val < 50 && !string.IsNullOrEmpty(_warningLowBanner))
            {
                _activeWarningText = _warningLowBanner;
            }
            else if (val >= 86 && !string.IsNullOrEmpty(_warningBanner))
            {
                _activeWarningText = _warningBanner;
            }
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (_slider != null)
            {
                _slider.Size = new Size(Math.Max(60, Width - 20), 24);
            }
        }

        private Color GetTargetAccent(int val, bool enabled)
        {
            if (!enabled) return Color.FromArgb(113, 113, 122);
            if (val <= 34 || val >= 90) return Color.FromArgb(239, 68, 68);
            if (val < 50 || val >= 86) return Color.FromArgb(245, 158, 11);
            return Color.FromArgb(96, 205, 255);
        }

        private string GetHintText(int val)
        {
            if (val <= 34 || val >= 90) return _hintDanger;
            if (val < 50) return _hintVeryLow;
            if (val >= 86) return _hintModerate;
            return _hintSafe;
        }

        private int MeasureBadgeWidth(int val)
        {
            string badgeText = $"{val}% · {GetHintText(val)}";
            using (var font = new Font("Segoe UI", 7.75F, FontStyle.Bold))
            {
                int textW = TextRenderer.MeasureText(badgeText, font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding).Width;
                return Math.Max(64, Math.Min(175, textW + 20));
            }
        }

        private void SyncTargetVisuals(bool immediate)
        {
            int val = _slider.Value;
            UpdateActiveWarningText(val);
            Color rawAccent = GetTargetAccent(val, true);
            _slider.AccentColor = rawAccent;

            Color targetAccent = GetTargetAccent(val, _autoEnabled);
            _targetBadgeWidth = MeasureBadgeWidth(val);

            if (immediate)
            {
                _curR = targetAccent.R;
                _curG = targetAccent.G;
                _curB = targetAccent.B;
                _badgeWidthAnim = _targetBadgeWidth;
                _warnAnim = IsWarningZone(val) ? 1f : 0f;
                _enabledAnim = _autoEnabled ? 1f : 0f;
                int targetH = BaseCardHeight + (int)Math.Round(_warnAnim * WarnExtraHeight);
                if (this.Height != targetH) this.Height = targetH;
                Invalidate();
            }
            else
            {
                EnsureAnim();
            }
        }

        private void EnsureAnim()
        {
            if (_animTimer == null)
            {
                _animTimer = new Timer { Interval = 16 };
                _animTimer.Tick += OnAnimTick;
            }
            if (!_animTimer.Enabled) _animTimer.Start();
        }

        private void OnAnimTick(object sender, EventArgs e)
        {
            bool moving = false;
            int val = _slider.Value;

            Color targetAccent = GetTargetAccent(val, _autoEnabled);
            float dr = targetAccent.R - _curR;
            float dg = targetAccent.G - _curG;
            float db = targetAccent.B - _curB;
            if (Math.Abs(dr) > 0.8f || Math.Abs(dg) > 0.8f || Math.Abs(db) > 0.8f)
            {
                _curR += dr * 0.16f;
                _curG += dg * 0.16f;
                _curB += db * 0.16f;
                moving = true;
            }
            else
            {
                _curR = targetAccent.R;
                _curG = targetAccent.G;
                _curB = targetAccent.B;
            }

            if (Math.Abs(_targetBadgeWidth - _badgeWidthAnim) > 0.5f)
            {
                _badgeWidthAnim += (_targetBadgeWidth - _badgeWidthAnim) * 0.22f;
                moving = true;
            }
            else _badgeWidthAnim = _targetBadgeWidth;

            float targetWarn = IsWarningZone(val) ? 1f : 0f;
            if (Math.Abs(targetWarn - _warnAnim) > 0.015f)
            {
                _warnAnim += (targetWarn - _warnAnim) * 0.22f;
                moving = true;
            }
            else _warnAnim = targetWarn;

            float targetEn = _autoEnabled ? 1f : 0f;
            if (Math.Abs(targetEn - _enabledAnim) > 0.015f)
            {
                _enabledAnim += (targetEn - _enabledAnim) * 0.22f;
                moving = true;
            }
            else _enabledAnim = targetEn;

            float targetHv = _isHovered ? 1f : 0f;
            if (Math.Abs(targetHv - _hoverAnim) > 0.015f)
            {
                _hoverAnim += (targetHv - _hoverAnim) * 0.24f;
                moving = true;
            }
            else _hoverAnim = targetHv;

            int newH = BaseCardHeight + (int)Math.Round(_warnAnim * WarnExtraHeight);
            if (this.Height != newH)
            {
                this.Height = newH;
                LayoutHeightChanged?.Invoke(this, EventArgs.Empty);
            }

            Invalidate();
            if (!moving) _animTimer.Stop();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color cardBg = Color.FromArgb(
                (int)(14 + (19 - 14) * _hoverAnim),
                (int)(14 + (20 - 14) * _hoverAnim),
                (int)(19 + (26 - 19) * _hoverAnim));

            using (var path = GetRoundedRectPath(new RectangleF(0, 0, Width, Height), 6f))
            using (var br = new SolidBrush(cardBg))
            {
                g.FillPath(br, path);
            }

            Color curAccent = Color.FromArgb(
                Math.Max(0, Math.Min(255, (int)Math.Round(_curR))),
                Math.Max(0, Math.Min(255, (int)Math.Round(_curG))),
                Math.Max(0, Math.Min(255, (int)Math.Round(_curB))));

            // Título a la izquierda (animado enabled/disabled)
            Color titleCol = Color.FromArgb(
                (int)(113 + (244 - 113) * _enabledAnim),
                (int)(113 + (244 - 113) * _enabledAnim),
                (int)(122 + (245 - 122) * _enabledAnim));

            using (var fTitle = new Font("Segoe UI", 9F, FontStyle.Bold))
            {
                TextRenderer.DrawText(
                    g,
                    _title,
                    fTitle,
                    new Rectangle(14, 8, Width - 180, 22),
                    titleCol,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis
                );
            }

            // Píldora dinámica derecha con transición suave de ancho y color
            int val = _slider.Value;
            string badgeText = $"{val}% · {GetHintText(val)}";
            float pillW = Math.Max(40f, _badgeWidthAnim);
            RectangleF pillRect = new RectangleF(Width - 12f - pillW, 8f, pillW, 22f);

            using (var pillPath = GetRoundedRectPath(pillRect, 11f))
            using (var pillBr = new SolidBrush(Color.FromArgb(30, curAccent.R, curAccent.G, curAccent.B)))
            {
                g.FillPath(pillBr, pillPath);
            }

            using (var fontBadge = new Font("Segoe UI", 7.75F, FontStyle.Bold))
            {
                g.SetClip(Rectangle.Round(pillRect));
                TextRenderer.DrawText(
                    g,
                    badgeText,
                    fontBadge,
                    Rectangle.Round(pillRect),
                    curAccent,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                );
                g.ResetClip();
            }

            // Marcas de rango 1% y 100%
            Color tickCol = Color.FromArgb(108, 112, 124);
            using (var fTick = new Font("Segoe UI", 7.25F, FontStyle.Regular))
            {
                TextRenderer.DrawText(
                    g,
                    "1%",
                    fTick,
                    new Rectangle(14, 53, 48, 18),
                    tickCol,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter
                );

                TextRenderer.DrawText(
                    g,
                    "100%",
                    fTick,
                    new Rectangle(Width - 74, 53, 60, 18),
                    tickCol,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter
                );
            }

            // Tira de advertencia expandible suave (cuando umbral < 50% o >= 86%, con altura extra para descendentes)
            if (_warnAnim > 0.02f && !string.IsNullOrEmpty(_activeWarningText))
            {
                float stripH = Math.Max(0f, (Height - BaseCardHeight) - 6f);
                if (stripH > 8f)
                {
                    RectangleF warnRect = new RectangleF(10f, BaseCardHeight - 2f, Width - 20f, stripH);
                    int bgAlpha = Math.Max(0, Math.Min(255, (int)Math.Round(_warnAnim * 22f)));
                    using (var wPath = GetRoundedRectPath(warnRect, 5f))
                    using (var wBr = new SolidBrush(Color.FromArgb(bgAlpha, curAccent.R, curAccent.G, curAccent.B)))
                    {
                        g.FillPath(wBr, wPath);
                    }

                    Color warnTextTarget = (val <= 34 || val >= 90)
                        ? Color.FromArgb(248, 113, 113)
                        : Color.FromArgb(251, 191, 36);
                    Color warnBlend = Color.FromArgb(
                        (int)(cardBg.R + (warnTextTarget.R - cardBg.R) * _warnAnim),
                        (int)(cardBg.G + (warnTextTarget.G - cardBg.G) * _warnAnim),
                        (int)(cardBg.B + (warnTextTarget.B - cardBg.B) * _warnAnim));

                    using (var fWarn = new Font("Segoe UI", 7.35F, FontStyle.Regular))
                    {
                        Rectangle textRect = new Rectangle(16, BaseCardHeight - 1, Width - 32, (int)stripH - 2);
                        TextRenderer.DrawText(
                            g,
                            _activeWarningText,
                            fWarn,
                            textRect,
                            warnBlend,
                            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak
                        );
                    }
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _animTimer != null)
            {
                _animTimer.Stop();
                _animTimer.Dispose();
                _animTimer = null;
            }
            base.Dispose(disposing);
        }

        private static GraphicsPath GetRoundedRectPath(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = Math.Max(1f, radius * 2);
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    /// <summary>
    /// Enlace discreto en pie de página con hover suave hacia celeste Windows 11
    /// </summary>
    public class CreditLinkControl : Control
    {
        private readonly string _url;
        private readonly ToolTip _tt;
        private bool _hovered;
        private float _hoverAnim;
        private Timer _animTimer;

        public CreditLinkControl(string text, string url)
        {
            this.SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.BackColor = Color.Black;
            this.Text = text;
            _url = url;
            this.Cursor = Cursors.Hand;

            _tt = new ToolTip { InitialDelay = 250 };
            _tt.SetToolTip(this, url);

            this.MouseEnter += (s, e) => { _hovered = true; EnsureAnim(); };
            this.MouseLeave += (s, e) => { _hovered = false; EnsureAnim(); };
            this.Click += (s, e) =>
            {
                try
                {
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(_url) { UseShellExecute = true });
                }
                catch { }
            };
        }

        public override string Text
        {
            get => base.Text;
            set { base.Text = value; Invalidate(); }
        }

        private void EnsureAnim()
        {
            if (_animTimer == null)
            {
                _animTimer = new Timer { Interval = 16 };
                _animTimer.Tick += (s, e) =>
                {
                    float target = _hovered ? 1f : 0f;
                    _hoverAnim += (target - _hoverAnim) * 0.25f;
                    if (Math.Abs(target - _hoverAnim) < 0.02f)
                    {
                        _hoverAnim = target;
                        _animTimer.Stop();
                    }
                    Invalidate();
                };
            }
            if (!_animTimer.Enabled) _animTimer.Start();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Color idle = Color.FromArgb(132, 136, 148);
            Color active = Color.FromArgb(96, 205, 255);
            Color col = Color.FromArgb(
                (int)(idle.R + (active.R - idle.R) * _hoverAnim),
                (int)(idle.G + (active.G - idle.G) * _hoverAnim),
                (int)(idle.B + (active.B - idle.B) * _hoverAnim));

            using (var font = new Font("Segoe UI", 8.25F, FontStyle.Regular))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    this.Text,
                    font,
                    ClientRectangle,
                    col,
                    TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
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
                _tt?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
