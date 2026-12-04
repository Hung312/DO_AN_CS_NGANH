using System.Drawing;

namespace QuanLyCuaHangMayTinh
{
    /// <summary>
    /// Flat 3-color renderer for MenuStrip and dropdown menus matching KUITheme.
    /// </summary>
    public sealed class FlatMenuRenderer : ToolStripProfessionalRenderer
    {
        public FlatMenuRenderer() : base(new FlatMenuColorTable())
        {
            RoundedEdges = false;
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            var rect = new Rectangle(Point.Empty, e.Item.Size);
            bool isTopLevel = e.ToolStrip is MenuStrip;

            if (!e.Item.Enabled)
            {
                using var bg = new SolidBrush(isTopLevel ? KUITheme.ForeColor : KUITheme.BackColor);
                e.Graphics.FillRectangle(bg, rect);
                return;
            }

            if (e.Item.Selected || e.Item.Pressed)
            {
                Color fill = e.Item.Pressed && isTopLevel
                    ? KUITheme.AccentColor
                    : KUITheme.SurfaceHoverColor;

                using var bg = new SolidBrush(fill);
                e.Graphics.FillRectangle(bg, rect);
            }
            else
            {
                using var bg = new SolidBrush(isTopLevel ? KUITheme.ForeColor : KUITheme.BackColor);
                e.Graphics.FillRectangle(bg, rect);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            bool isTopLevel = e.ToolStrip is MenuStrip;
            if (!e.Item.Enabled)
            {
                e.TextColor = KUITheme.MutedFontColor;
            }
            else if (e.Item.Pressed && isTopLevel)
            {
                e.TextColor = KUITheme.AccentTextColor;
            }
            else
            {
                e.TextColor = KUITheme.FontColor;
            }
            base.OnRenderItemText(e);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is ToolStripDropDown)
            {
                using var pen = new Pen(KUITheme.BorderColor);
                e.Graphics.DrawRectangle(pen, 0, 0, e.AffectedBounds.Width - 1, e.AffectedBounds.Height - 1);
            }
            else if (e.ToolStrip is MenuStrip)
            {
                using var pen = new Pen(KUITheme.BorderColor);
                e.Graphics.DrawLine(pen, 0, e.AffectedBounds.Height - 1, e.AffectedBounds.Width, e.AffectedBounds.Height - 1);
            }
        }
    }

    internal sealed class FlatMenuColorTable : ProfessionalColorTable
    {
        public override Color MenuStripGradientBegin => KUITheme.ForeColor;
        public override Color MenuStripGradientEnd => KUITheme.ForeColor;
        public override Color ToolStripDropDownBackground => KUITheme.BackColor;
        public override Color ImageMarginGradientBegin => KUITheme.BackColor;
        public override Color ImageMarginGradientMiddle => KUITheme.BackColor;
        public override Color ImageMarginGradientEnd => KUITheme.BackColor;
        public override Color MenuBorder => KUITheme.BorderColor;
        public override Color MenuItemBorder => KUITheme.BorderColor;
        public override Color MenuItemSelected => KUITheme.SurfaceHoverColor;
        public override Color MenuItemSelectedGradientBegin => KUITheme.SurfaceHoverColor;
        public override Color MenuItemSelectedGradientEnd => KUITheme.SurfaceHoverColor;
        public override Color MenuItemPressedGradientBegin => KUITheme.AccentColor;
        public override Color MenuItemPressedGradientEnd => KUITheme.AccentColor;
        public override Color SeparatorDark => KUITheme.BorderColor;
        public override Color SeparatorLight => KUITheme.BorderColor;
    }
}
