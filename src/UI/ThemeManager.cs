using System;
using System.Drawing;
using System.Windows.Forms;

namespace AgressiveOptimizer.UI
{
    public static class ThemeManager
    {
        public static bool IsDarkMode { get; private set; } = true;
        public static event Action ThemeChanged;

        public static void SetDarkMode(bool dark)
        {
            if (IsDarkMode != dark)
            {
                IsDarkMode = dark;
                ThemeChanged?.Invoke();
            }
        }
    }

    public class DarkColorTable : ProfessionalColorTable
    {
        public override Color ToolStripDropDownBackground => Color.FromArgb(6, 6, 8);
        public override Color ImageMarginGradientBegin => Color.FromArgb(6, 6, 8);
        public override Color ImageMarginGradientMiddle => Color.FromArgb(6, 6, 8);
        public override Color ImageMarginGradientEnd => Color.FromArgb(6, 6, 8);
        public override Color MenuBorder => Color.FromArgb(24, 24, 28);
        public override Color MenuItemBorder => Color.Transparent;
        public override Color MenuItemSelected => Color.FromArgb(24, 24, 30);
        public override Color MenuItemSelectedGradientBegin => Color.FromArgb(24, 24, 30);
        public override Color MenuItemSelectedGradientEnd => Color.FromArgb(24, 24, 30);
        public override Color MenuItemPressedGradientBegin => Color.FromArgb(16, 16, 20);
        public override Color MenuItemPressedGradientMiddle => Color.FromArgb(16, 16, 20);
        public override Color MenuItemPressedGradientEnd => Color.FromArgb(16, 16, 20);
        public override Color MenuStripGradientBegin => Color.FromArgb(0, 0, 0);
        public override Color MenuStripGradientEnd => Color.FromArgb(0, 0, 0);
        public override Color CheckBackground => Color.FromArgb(16, 185, 129);
        public override Color CheckSelectedBackground => Color.FromArgb(16, 185, 129);
        public override Color CheckPressedBackground => Color.FromArgb(5, 150, 105);
        public override Color SeparatorDark => Color.FromArgb(28, 28, 34);
        public override Color SeparatorLight => Color.Transparent;
        public override Color ButtonSelectedHighlight => Color.FromArgb(24, 24, 30);
        public override Color ButtonPressedHighlight => Color.FromArgb(16, 16, 20);
    }

    public class DarkMenuRenderer : ToolStripProfessionalRenderer
    {
        public DarkMenuRenderer() : base(new DarkColorTable()) { }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.Item.Font != null && e.Item.Font.Bold && e.Item.Enabled)
            {
                e.TextColor = Color.FromArgb(16, 185, 129); // Verde esmeralda acento
            }
            else
            {
                e.TextColor = e.Item.Enabled ? Color.FromArgb(244, 244, 245) : Color.FromArgb(113, 113, 122);
            }
            base.OnRenderItemText(e);
        }
    }

    public class ModernLightMenuRenderer : ToolStripProfessionalRenderer
    {
        public ModernLightMenuRenderer() : base() { }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            if (e.Item.Font != null && e.Item.Font.Bold && e.Item.Enabled)
            {
                e.TextColor = Color.FromArgb(16, 185, 129);
            }
            else
            {
                e.TextColor = e.Item.Enabled ? Color.FromArgb(15, 23, 42) : Color.FromArgb(100, 116, 139);
            }
            base.OnRenderItemText(e);
        }
    }
}
