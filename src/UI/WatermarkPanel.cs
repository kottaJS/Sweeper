using System.Drawing;
using System.Windows.Forms;

namespace AgressiveOptimizer.UI
{
    public class WatermarkPanel : Panel
    {
        public static bool ShowWatermark { get; set; } = false;

        public WatermarkPanel()
        {
            this.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.BackColor = ThemeManager.IsDarkMode ? Color.FromArgb(10, 10, 13) : Color.FromArgb(248, 249, 250);
            ThemeManager.ThemeChanged += () =>
            {
                this.BackColor = ThemeManager.IsDarkMode ? Color.FromArgb(10, 10, 13) : Color.FromArgb(248, 249, 250);
                this.Invalidate();
            };
        }
    }
}
