using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TIB_BANK.Helpers
{
    public static class VisualEffects
    {
        private static Icon _appIcon;

        public static Icon AppIcon
        {
            get
            {
                if (_appIcon != null) return _appIcon;
                using (var bmp = new Bitmap(64, 64))
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    using (var path = GetRoundedRect(new Rectangle(2, 2, 60, 60), 14))
                    using (var bg = new LinearGradientBrush(new Rectangle(0, 0, 64, 64), Color.FromArgb(6, 78, 59), Color.FromArgb(16, 185, 129), 45f))
                    using (var pen = new Pen(Color.White, 2.5f))
                    {
                        g.FillPath(bg, path);
                        g.DrawPath(pen, path);
                    }
                    using (var f = new Font("Segoe UI", 28f, FontStyle.Bold))
                    using (var b = new SolidBrush(Color.White))
                    {
                        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                        g.DrawString("T", f, b, new RectangleF(0, 2, 64, 62), sf);
                    }
                    _appIcon = Icon.FromHandle(bmp.GetHicon());
                }
                return _appIcon;
            }
        }

        public static GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            if (bounds.Width <= d || bounds.Height <= d)
            {
                path.AddRectangle(bounds);
                return path;
            }
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void ApplyRounded(Control c, int radius)
        {
            if (c == null) return;
            UpdateRegion(c, radius);
            c.SizeChanged -= Rounded_SizeChanged;
            c.SizeChanged += Rounded_SizeChanged;
        }

        private static void Rounded_SizeChanged(object sender, EventArgs e)
        {
            if (sender is Control c) UpdateRegion(c, 8);
        }

        private static void UpdateRegion(Control c, int radius)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            using (var path = GetRoundedRect(new Rectangle(0, 0, c.Width, c.Height), radius))
            {
                c.Region = new Region(path);
            }
        }

        public static void AttachGradientPaint(Panel panel, bool vertical = true)
        {
            panel.Paint -= GradientPanel_Paint;
            panel.Paint += GradientPanel_Paint;
            panel.Resize -= GradientPanel_Resize;
            panel.Resize += GradientPanel_Resize;
        }

        private static void GradientPanel_Resize(object sender, EventArgs e)
        {
            if (sender is Control c) c.Invalidate();
        }

        private static void GradientPanel_Paint(object sender, PaintEventArgs e)
        {
            if (!(sender is Panel p) || p.Width <= 0 || p.Height <= 0) return;
            Color c1 = UiTheme.IsDark ? Color.FromArgb(17, 24, 39) : Color.FromArgb(15, 23, 42);
            Color c2 = UiTheme.IsDark ? Color.FromArgb(31, 41, 55) : Color.FromArgb(30, 41, 59);
            using (var br = new LinearGradientBrush(p.ClientRectangle, c1, c2, 135f))
            {
                e.Graphics.FillRectangle(br, p.ClientRectangle);
            }
        }

        public static void DrawVirtualBankCard(Graphics g, Rectangle rect, string adSoyad, string hesapNo, decimal bakiye)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = GetRoundedRect(rect, 14))
            using (var bg = new LinearGradientBrush(rect, Color.FromArgb(6, 78, 59), Color.FromArgb(16, 185, 129), 35f))
            using (var goldPen = new Pen(Color.FromArgb(167, 243, 208), 1.5f))
            {
                g.FillPath(bg, path);
                g.DrawPath(goldPen, path);
            }

            using (var chipBrush = new LinearGradientBrush(new Rectangle(rect.X + 16, rect.Y + 14, 34, 24), Color.FromArgb(253, 224, 71), Color.FromArgb(202, 138, 4), 45f))
            using (var chipPath = GetRoundedRect(new Rectangle(rect.X + 16, rect.Y + 14, 34, 24), 4))
            {
                g.FillPath(chipBrush, chipPath);
            }

            using (var fBrand = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (var fNum = new Font("Consolas", 9.5f, FontStyle.Bold))
            using (var fSmall = new Font("Segoe UI", 8f))
            using (var fBal = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (var bGold = new SolidBrush(Color.White))
            {
                g.DrawString("TIB BANK", fBrand, bGold, rect.Right - 86, rect.Y + 12);
                string digits = string.IsNullOrEmpty(hesapNo) ? "0000" : hesapNo.Replace("TIB-", "");
                g.DrawString($"4532  ••••  ••••  {digits}", fNum, Brushes.White, rect.X + 16, rect.Y + 46);
                g.DrawString(string.IsNullOrEmpty(adSoyad) ? "TIB MÜŞTERİ" : adSoyad.ToUpper(), fSmall, Brushes.LightGray, rect.X + 16, rect.Bottom - 24);
                g.DrawString($"{bakiye:N2} ₺", fBal, bGold, rect.Right - 118, rect.Bottom - 28);
            }
        }
    }
}
