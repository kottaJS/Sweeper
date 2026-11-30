using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AgressiveOptimizer.Localization;

namespace AgressiveOptimizer.UI
{
    public partial class MainForm
    {
        private WatermarkPanel _rootPanel;
        private SidebarNav _sidebar;
        private Panel _pnlContentHost;

        private Panel _pnlDashboard;
        private SettingsPanel _pnlSettings;
        private LanguagePanel _pnlLanguage;

        // Gráfico Circular Donut estilo Wise Optimizer
        private DonutRamGauge _gaugeRam;

        // Píldoras de Estadísticas (Rojo y Verde)
        private StatPill _pillUsed;
        private StatPill _pillFree;

        // Botón Principal y Estado
        private ModernButton _btnOptimizeRam;
        private Label _lblStatus;

        // Tarjeta Top Procesos
        private Panel _pnlTopProcs;
        private Label _lblTopTitle;
        private SmoothProcessList _processList;
        private CreditLinkControl _creditFooter;

        private void InitializeComponent()
        {
            this.Text = "Sweeper - RAM Optimizer";
            this.ClientSize = new Size(428, 514);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.AutoScaleMode = AutoScaleMode.None;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            this.BackColor = Color.FromArgb(10, 10, 13);

            _rootPanel = new WatermarkPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(10, 10, 13)
            };
            this.Controls.Add(_rootPanel);

            SetupContentContainer();
            BuildDashboardView();
            BuildSubPages();
            SetupFooter();
            SetupSidebar();
        }

        private void SetupContentContainer()
        {
            // Contenedor principal negro puro con esquina superior izquierda redondeada estilo Windows 11 Task Manager
            _pnlContentHost = new Panel
            {
                Location = new Point(48, 2),
                Size = new Size(380, 512),
                BackColor = Color.FromArgb(10, 10, 13)
            };
            _pnlContentHost.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = GetTopLeftRoundedRect(_pnlContentHost.ClientRectangle, 10f))
                using (var br = new SolidBrush(Color.Black))
                {
                    e.Graphics.FillPath(br, path);
                }
            };
            _rootPanel.Controls.Add(_pnlContentHost);
        }

        private void SetupSidebar()
        {
            var t = I18n.Current;

            _sidebar = new SidebarNav
            {
                Location = new Point(0, 0),
                Size = new Size(48, 486),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left
            };
            _sidebar.UpdateLabels("Sweeper", t.MenuOptions, t.MenuLanguage);
            _sidebar.PageSelected += idx => SwitchView(idx);
            _rootPanel.Controls.Add(_sidebar);
            _sidebar.BringToFront();
        }

        private void BuildDashboardView()
        {
            var t = I18n.Current;
            int contentAreaW = 380;
            int startX = 18;
            int contentW = 344;

            _pnlDashboard = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(contentAreaW, 484),
                BackColor = Color.Black
            };

            // 1. Gráfico Circular Donut estilo Wise Optimizer (Centrado)
            int donutSize = 146;
            _gaugeRam = new DonutRamGauge
            {
                Location = new Point((contentAreaW - donutSize) / 2, 14),
                Size = new Size(donutSize, donutSize),
                UsedColor = Color.FromArgb(239, 68, 68),  // Rojo Coral
                FreeColor = Color.FromArgb(16, 185, 129) // Verde Esmeralda
            };

            // 2. Indicadores Utilizada y Disponible (Sin bordes de 1px)
            int pillW = 166;
            int pillH = 36;
            int pillY = 170;

            _pillUsed = new StatPill(t.StatUtilized, "-- GB", Color.FromArgb(239, 68, 68))
            {
                Location = new Point(startX, pillY),
                Size = new Size(pillW, pillH)
            };

            _pillFree = new StatPill(t.StatAvailable, "-- GB", Color.FromArgb(16, 185, 129))
            {
                Location = new Point(startX + contentW - pillW, pillY),
                Size = new Size(pillW, pillH)
            };

            // 3. Botón Principal de Optimización (Verde Esmeralda Wise)
            _btnOptimizeRam = new ModernButton
            {
                Text = t.BtnOptimize,
                Location = new Point(startX, 214),
                Size = new Size(contentW, 44),
                IsPrimary = true
            };
            _btnOptimizeRam.Click += (s, e) => ExecuteOptimizationRam();

            // 4. Estado / Alerta de umbral
            _lblStatus = new Label
            {
                Text = t.StatusReady,
                Location = new Point(startX, 261),
                Size = new Size(contentW, 24),
                Font = new Font("Segoe UI", 7.75F),
                ForeColor = Color.FromArgb(161, 161, 170),
                TextAlign = ContentAlignment.MiddleCenter,
                AutoEllipsis = true,
                BackColor = Color.Transparent
            };

            // 5. Tarjeta Top Procesos RAM (Fondo negro profundo plano, sin bordes de 1px)
            int procsY = 288;
            int procsH = 190;

            _pnlTopProcs = new Panel
            {
                Location = new Point(startX, procsY),
                Size = new Size(contentW, procsH),
                BackColor = Color.FromArgb(10, 10, 14)
            };
            _pnlTopProcs.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Color bg = Color.FromArgb(10, 10, 14);
                using (var path = GetCardRect(new RectangleF(0, 0, _pnlTopProcs.Width, _pnlTopProcs.Height), 8f))
                using (var br = new SolidBrush(bg))
                {
                    e.Graphics.FillPath(br, path);
                }
            };

            _lblTopTitle = new Label
            {
                Text = t.TopProcesses,
                Location = new Point(14, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(113, 113, 122),
                BackColor = Color.Transparent
            };
            _pnlTopProcs.Controls.Add(_lblTopTitle);

            _processList = new SmoothProcessList
            {
                Location = new Point(4, 34),
                Size = new Size(contentW - 8, 148)
            };
            _pnlTopProcs.Controls.Add(_processList);

            _pnlDashboard.Controls.Add(_gaugeRam);
            _pnlDashboard.Controls.Add(_pillUsed);
            _pnlDashboard.Controls.Add(_pillFree);
            _pnlDashboard.Controls.Add(_btnOptimizeRam);
            _pnlDashboard.Controls.Add(_lblStatus);
            _pnlDashboard.Controls.Add(_pnlTopProcs);

            _pnlContentHost.Controls.Add(_pnlDashboard);
        }

        private void BuildSubPages()
        {
            _pnlSettings = new SettingsPanel
            {
                Location = new Point(0, 0),
                Size = new Size(380, 484),
                BackColor = Color.Black,
                Visible = false
            };
            _pnlContentHost.Controls.Add(_pnlSettings);

            _pnlLanguage = new LanguagePanel
            {
                Location = new Point(0, 0),
                Size = new Size(380, 484),
                BackColor = Color.Black,
                Visible = false
            };
            _pnlLanguage.LanguageSelected += code => ChangeLanguage(code);
            _pnlContentHost.Controls.Add(_pnlLanguage);
        }

        private void SetupFooter()
        {
            _creditFooter = new CreditLinkControl(I18n.Current.FooterCreatedBy, "https://github.com/KottaJS")
            {
                Location = new Point(18, 487),
                Size = new Size(344, 20)
            };
            _pnlContentHost.Controls.Add(_creditFooter);
            _creditFooter.BringToFront();
        }

        private static GraphicsPath GetTopLeftRoundedRect(Rectangle r, float radius)
        {
            var p = new GraphicsPath();
            float d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddLine(r.X + radius, r.Y, r.Right, r.Y);
            p.AddLine(r.Right, r.Y, r.Right, r.Bottom);
            p.AddLine(r.Right, r.Bottom, r.X, r.Bottom);
            p.AddLine(r.X, r.Bottom, r.X, r.Y + radius);
            p.CloseFigure();
            return p;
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
