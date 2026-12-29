using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace TIB_BANK.Helpers
{
    public static class UiTheme
    {
        public static bool IsDark { get; private set; } = false;

        public static event Action ThemeChanged;

        public static Color BgPrimary => IsDark ? Color.FromArgb(17, 24, 39) : Color.FromArgb(243, 244, 246);
        public static Color BgCard => IsDark ? Color.FromArgb(31, 41, 55) : Color.White;
        public static Color BgSidebar => IsDark ? Color.FromArgb(17, 24, 39) : Color.FromArgb(15, 23, 42);
        public static Color BgHeader => IsDark ? Color.FromArgb(17, 24, 39) : Color.FromArgb(15, 23, 42);
        public static Color BgInput => IsDark ? Color.FromArgb(55, 65, 81) : Color.FromArgb(249, 250, 251);
        public static Color TextPrimary => IsDark ? Color.FromArgb(249, 250, 251) : Color.FromArgb(17, 24, 39);
        public static Color TextMuted => IsDark ? Color.FromArgb(156, 163, 175) : Color.FromArgb(107, 114, 128);
        public static Color Accent => Color.FromArgb(5, 150, 105);
        public static Color AccentGold => Color.FromArgb(16, 185, 129);
        public static Color Success => Color.FromArgb(5, 150, 105);
        public static Color Danger => Color.FromArgb(220, 38, 38);
        public static Color Warning => Color.FromArgb(217, 119, 6);
        public static Color GridHeaderBg => IsDark ? Color.FromArgb(31, 41, 55) : Color.FromArgb(249, 250, 251);
        public static Color GridHeaderFg => IsDark ? Color.FromArgb(209, 213, 219) : Color.FromArgb(75, 85, 99);
        public static Color GridAltRow => IsDark ? Color.FromArgb(38, 49, 65) : Color.FromArgb(249, 250, 251);
        public static Color BorderColor => IsDark ? Color.FromArgb(55, 65, 81) : Color.FromArgb(229, 231, 235);

        public static void SetTheme(bool dark)
        {
            if (IsDark == dark) return;
            IsDark = dark;
            ThemeChanged?.Invoke();
        }

        public static void ApplyTheme(Form form)
        {
            if (form == null || form.IsDisposed) return;
            form.Icon = VisualEffects.AppIcon;
            form.BackColor = BgPrimary;
            form.ForeColor = TextPrimary;
            ApplyToControls(form.Controls);
            FixTabOrder(form);
        }

        private static void FixTabOrder(Control container)
        {
            var list = new System.Collections.Generic.List<Control>();
            foreach (Control c in container.Controls)
            {
                list.Add(c);
                if (c.HasChildren) FixTabOrder(c);
            }
            list.Sort((a, b) =>
            {
                int rowDiff = (a.Top / 18).CompareTo(b.Top / 18);
                return rowDiff != 0 ? rowDiff : a.Left.CompareTo(b.Left);
            });
            for (int i = 0; i < list.Count; i++)
                list[i].TabIndex = i;
        }

        private static void ApplyToControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                string tag = c.Tag as string ?? string.Empty;

                if (tag == "header" || tag == "sidebar")
                {
                    c.BackColor = tag == "sidebar" ? BgSidebar : BgHeader;
                    c.ForeColor = Color.White;
                    if (c is Panel gp) VisualEffects.AttachGradientPaint(gp);
                    ApplyDarkContainerChildren(c.Controls);
                    continue;
                }

                if (c is Panel panel)
                {
                    if (tag == "card")
                    {
                        panel.BackColor = BgCard;
                        panel.BorderStyle = BorderStyle.None;
                        panel.Paint -= CardPanel_Paint;
                        panel.Paint += CardPanel_Paint;
                        panel.Resize -= InvalidateOnResize;
                        panel.Resize += InvalidateOnResize;
                        panel.Invalidate();
                    }
                    else if (tag != "keepbg")
                    {
                        panel.BackColor = BgPrimary;
                    }
                    panel.ForeColor = TextPrimary;
                    ApplyToControls(panel.Controls);
                }
                else if (c is GroupBox gb)
                {
                    gb.BackColor = BgCard;
                    gb.ForeColor = TextPrimary;
                    gb.Paint -= ModernGroupBox_Paint;
                    gb.Paint += ModernGroupBox_Paint;
                    gb.Resize -= InvalidateOnResize;
                    gb.Resize += InvalidateOnResize;
                    gb.Invalidate();
                    ApplyToControls(gb.Controls);
                }
                else if (c is TextBox tb)
                {
                    tb.BackColor = BgInput;
                    tb.ForeColor = TextPrimary;
                    tb.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is NumericUpDown nud)
                {
                    nud.BackColor = BgInput;
                    nud.ForeColor = TextPrimary;
                    nud.BorderStyle = BorderStyle.FixedSingle;
                }
                else if (c is ComboBox cb)
                {
                    cb.BackColor = BgInput;
                    cb.ForeColor = TextPrimary;
                    cb.FlatStyle = FlatStyle.Flat;
                }
                else if (c is Label lbl)
                {
                    if (tag == "muted") lbl.ForeColor = TextMuted;
                    else if (tag == "accent") lbl.ForeColor = IsDark ? AccentGold : Accent;
                    else if (tag == "success") lbl.ForeColor = Success;
                    else if (tag == "danger") lbl.ForeColor = Danger;
                    else if (tag == "warning") lbl.ForeColor = Warning;
                    else if (tag == "gold") lbl.ForeColor = AccentGold;
                    else if (tag != "keepcolor") lbl.ForeColor = TextPrimary;
                }
                else if (c is RadioButton rb)
                {
                    rb.ForeColor = TextPrimary;
                }
                else if (c is CheckBox chk)
                {
                    chk.ForeColor = TextPrimary;
                }
                else if (c is Button btn)
                {
                    StyleButton(btn, tag);
                }
                else if (c is DataGridView dgv)
                {
                    StyleGrid(dgv);
                }
            }
        }

        private static void InvalidateOnResize(object sender, EventArgs e)
        {
            if (sender is Control c) c.Invalidate();
        }

        private static void CardPanel_Paint(object sender, PaintEventArgs e)
        {
            if (!(sender is Panel p) || p.Width <= 2 || p.Height <= 2) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, p.Width - 2, p.Height - 3);
            using (var shadowPath = VisualEffects.GetRoundedRect(new Rectangle(1, 2, p.Width - 2, p.Height - 3), 14))
            using (var shadowPen = new Pen(IsDark ? Color.FromArgb(40, 0, 0, 0) : Color.FromArgb(24, 15, 23, 42), 2f))
            using (var path = VisualEffects.GetRoundedRect(rect, 14))
            using (var pen = new Pen(BorderColor, 1f))
            {
                e.Graphics.DrawPath(shadowPen, shadowPath);
                e.Graphics.DrawPath(pen, path);
            }
        }

        private static void ModernGroupBox_Paint(object sender, PaintEventArgs e)
        {
            if (!(sender is GroupBox gb) || gb.Width <= 2 || gb.Height <= 2) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BgPrimary);
            var rect = new Rectangle(0, 0, gb.Width - 1, gb.Height - 1);
            using (var path = VisualEffects.GetRoundedRect(rect, 10))
            using (var bg = new SolidBrush(BgCard))
            using (var pen = new Pen(BorderColor, 1f))
            {
                g.FillPath(bg, path);
                g.DrawPath(pen, path);
            }
            using (var f = new Font("Segoe UI Semibold", 9.5f))
            using (var b = new SolidBrush(TextPrimary))
            {
                g.DrawString(gb.Text, f, b, 14, 8);
            }
        }

        private static void NavButton_Paint(object sender, PaintEventArgs e)
        {
            if (!(sender is Button btn)) return;
            string tag = btn.Tag as string ?? string.Empty;
            if (tag == "nav-active")
            {
                using (var b = new SolidBrush(AccentGold))
                {
                    e.Graphics.FillRectangle(b, 0, 7, 4, btn.Height - 14);
                }
            }
        }

        private static void ApplyDarkContainerChildren(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                string tag = c.Tag as string ?? string.Empty;
                if (c is Label lbl)
                {
                    lbl.BackColor = Color.Transparent;
                    if (tag == "gold") lbl.ForeColor = AccentGold;
                    else if (tag == "muted") lbl.ForeColor = Color.FromArgb(148, 163, 184);
                    else lbl.ForeColor = Color.White;
                }
                else if (c is Button btn)
                {
                    StyleButton(btn, tag);
                }
                else if (c is Panel p)
                {
                    p.BackColor = Color.Transparent;
                    ApplyDarkContainerChildren(p.Controls);
                }
            }
        }

        public static void StyleButton(Button btn, string variant = "")
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Paint -= NavButton_Paint;

            switch (variant)
            {
                case "primary":
                    btn.BackColor = Accent;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
                    VisualEffects.ApplyRounded(btn, 8);
                    break;
                case "success":
                    btn.BackColor = Success;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(5, 150, 105);
                    VisualEffects.ApplyRounded(btn, 10);
                    break;
                case "danger":
                    btn.BackColor = Danger;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(225, 29, 72);
                    VisualEffects.ApplyRounded(btn, 10);
                    break;
                case "warning":
                    btn.BackColor = Warning;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(217, 119, 6);
                    VisualEffects.ApplyRounded(btn, 10);
                    break;
                case "gold":
                    btn.BackColor = AccentGold;
                    btn.ForeColor = Color.FromArgb(18, 10, 40);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(56, 189, 248);
                    VisualEffects.ApplyRounded(btn, 10);
                    break;
                case "nav":
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = Color.FromArgb(209, 213, 219);
                    btn.Font = new Font("Segoe UI Semibold", 9.3f);
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.Padding = new Padding(0);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
                    btn.Region = null;
                    break;
                case "nav-active":
                    btn.BackColor = Color.FromArgb(5, 150, 105);
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI Semibold", 9.3f);
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.Padding = new Padding(0);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(4, 120, 87);
                    VisualEffects.ApplyRounded(btn, 8);
                    break;
                default:
                    btn.BackColor = IsDark ? Color.FromArgb(55, 65, 81) : Color.FromArgb(229, 231, 235);
                    btn.ForeColor = TextPrimary;
                    btn.FlatAppearance.MouseOverBackColor = IsDark ? Color.FromArgb(75, 85, 99) : Color.FromArgb(209, 213, 219);
                    VisualEffects.ApplyRounded(btn, 8);
                    break;
            }
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = BgCard;
            dgv.GridColor = BorderColor;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText;

            if (dgv.ContextMenuStrip == null)
            {
                var menu = new ContextMenuStrip();
                var mHucre = new ToolStripMenuItem("📋 Hücreyi Kopyala");
                mHucre.Click += (s, e) =>
                {
                    if (dgv.CurrentCell?.Value != null)
                        Clipboard.SetText(dgv.CurrentCell.Value.ToString());
                };
                var mSatir = new ToolStripMenuItem("📋 Satırı Kopyala");
                mSatir.Click += (s, e) =>
                {
                    if (dgv.CurrentRow == null) return;
                    var vals = new System.Collections.Generic.List<string>();
                    foreach (DataGridViewCell cell in dgv.CurrentRow.Cells)
                        vals.Add(cell.Value?.ToString() ?? "");
                    Clipboard.SetText(string.Join(" | ", vals));
                };
                menu.Items.AddRange(new ToolStripItem[] { mHucre, mSatir });
                dgv.ContextMenuStrip = menu;
            }

            dgv.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = GridHeaderFg;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.2f);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 6, 0);
            dgv.ColumnHeadersHeight = 42;

            dgv.DefaultCellStyle.BackColor = BgCard;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.Padding = new Padding(10, 0, 6, 0);
            dgv.DefaultCellStyle.SelectionBackColor = IsDark ? Color.FromArgb(30, 58, 118) : Color.FromArgb(219, 234, 254);
            dgv.DefaultCellStyle.SelectionForeColor = IsDark ? Color.White : Color.FromArgb(15, 23, 42);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;
            dgv.RowTemplate.Height = 38;

            dgv.CellFormatting -= Dgv_CellFormatting;
            dgv.CellFormatting += Dgv_CellFormatting;
        }

        private static void Dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (!(sender is DataGridView dgv) || e.Value == null) return;
            string col = dgv.Columns[e.ColumnIndex].Name;
            string val = e.Value.ToString();

            if (col == "Durum")
            {
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.2f);
                if (val == "Aktif") e.CellStyle.ForeColor = Success;
                else if (val == "OnayBekliyor") e.CellStyle.ForeColor = Warning;
                else if (val == "Blokeli") e.CellStyle.ForeColor = Danger;
                else e.CellStyle.ForeColor = TextMuted;
            }
            else if (col == "IslemTuru")
            {
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.2f);
                if (val == "Para Yatırma") e.CellStyle.ForeColor = Success;
                else if (val == "Para Çekme") e.CellStyle.ForeColor = Danger;
                else if (val == "Fatura Ödeme") e.CellStyle.ForeColor = Warning;
                else if (val == "Havale/EFT") e.CellStyle.ForeColor = IsDark ? AccentGold : Accent;
            }
            else if (col == "Tutar")
            {
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5f);
                if (val.StartsWith("+")) e.CellStyle.ForeColor = Success;
                else if (val.StartsWith("-")) e.CellStyle.ForeColor = Danger;
            }
        }
    }
}
