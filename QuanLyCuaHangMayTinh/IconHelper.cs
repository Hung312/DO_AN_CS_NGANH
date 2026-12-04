using System.Drawing;
using System.Drawing.Drawing2D;

namespace QuanLyCuaHangMayTinh
{
    public static class IconHelper
    {
        private static readonly string ImagesDir =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "assets", "images");

        public static Image LoadIcon(string fileName, int size = 18)
        {
            string fullPath = Path.Combine(ImagesDir, fileName);
            if (!File.Exists(fullPath))
                return null;

            using var original = Image.FromFile(fullPath);
            var resized = new Bitmap(size, size);
            using (var g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.DrawImage(original, 0, 0, size, size);
            }
            return resized;
        }

        public static void SetMenuIcon(ToolStripMenuItem item, string fileName)
        {
            if (item == null) return;
            var img = LoadIcon(fileName, 18);
            if (img != null)
            {
                item.Image = img;
                item.ImageScaling = ToolStripItemImageScaling.None;
            }
        }

        public static void SetButtonIcon(Button btn, string fileName, int size = 16)
        {
            if (btn == null) return;
            var img = LoadIcon(fileName, size);
            if (img != null)
            {
                btn.Image = img;
                btn.ImageAlign = ContentAlignment.MiddleLeft;
                btn.TextAlign = ContentAlignment.MiddleCenter;
                btn.TextImageRelation = TextImageRelation.ImageBeforeText;
                btn.Padding = new Padding(4, 0, 2, 0);
            }
        }
    }
}
