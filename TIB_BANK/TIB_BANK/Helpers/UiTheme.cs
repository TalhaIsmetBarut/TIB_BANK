using System;
using System.Drawing;
using System.Windows.Forms;

namespace TIB_BANK.Helpers
{
    public static class UiTheme
    {
        public static bool IsDark { get; private set; } = false;

        public static event Action ThemeChanged;

        public static Color BgPrimary => IsDark ? Color.FromArgb(15, 17, 23) : Color.FromArgb(241, 245, 249);
        public static Color BgCard => IsDark ? Color.FromArgb(26, 30, 40) : Color.White;
        public static Color BgSidebar => IsDark ? Color.FromArgb(10, 13, 22) : Color.FromArgb(11, 27, 58);
        public static Color BgHeader => IsDark ? Color.FromArgb(18, 22, 34) : Color.FromArgb(15, 32, 68);
        public static Color BgInput => IsDark ? Color.FromArgb(38, 43, 56) : Color.FromArgb(248, 250, 252);
        public static Color TextPrimary => IsDark ? Color.FromArgb(241, 245, 249) : Color.FromArgb(15, 23, 42);
        public static Color TextMuted => IsDark ? Color.FromArgb(148, 163, 184) : Color.FromArgb(100, 116, 139);
        public static Color Accent => Color.FromArgb(37, 99, 235);
        public static Color AccentGold => Color.FromArgb(234, 179, 8);
        public static Color Success => Color.FromArgb(22, 163, 74);
        public static Color Danger => Color.FromArgb(220, 38, 38);
        public static Color Warning => Color.FromArgb(217, 119, 6);
        public static Color GridHeaderBg => IsDark ? Color.FromArgb(22, 32, 54) : Color.FromArgb(15, 32, 68);
        public static Color GridAltRow => IsDark ? Color.FromArgb(32, 37, 49) : Color.FromArgb(248, 250, 252);
        public static Color BorderColor => IsDark ? Color.FromArgb(51, 60, 78) : Color.FromArgb(226, 232, 240);

        public static void SetTheme(bool dark)
        {
            if (IsDark == dark) return;
            IsDark = dark;
            ThemeChanged?.Invoke();
        }

        public static void ApplyTheme(Form form)
        {
            if (form == null || form.IsDisposed) return;
            form.BackColor = BgPrimary;
            form.ForeColor = TextPrimary;
            ApplyToControls(form.Controls);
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
                    ApplyDarkContainerChildren(c.Controls);
                    continue;
                }

                if (c is Panel panel)
                {
                    panel.BackColor = tag == "card" ? BgCard : BgPrimary;
                    panel.ForeColor = TextPrimary;
                    ApplyToControls(panel.Controls);
                }
                else if (c is GroupBox gb)
                {
                    gb.BackColor = BgCard;
                    gb.ForeColor = TextPrimary;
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
                }
                else if (c is ComboBox cb)
                {
                    cb.BackColor = BgInput;
                    cb.ForeColor = TextPrimary;
                }
                else if (c is Label lbl)
                {
                    if (tag == "muted") lbl.ForeColor = TextMuted;
                    else if (tag == "accent") lbl.ForeColor = IsDark ? AccentGold : Accent;
                    else if (tag == "success") lbl.ForeColor = Success;
                    else if (tag == "danger") lbl.ForeColor = Danger;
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

        private static void ApplyDarkContainerChildren(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                string tag = c.Tag as string ?? string.Empty;
                if (c is Label lbl)
                {
                    if (tag == "gold") lbl.ForeColor = AccentGold;
                    else if (tag == "muted") lbl.ForeColor = Color.FromArgb(160, 175, 200);
                    else lbl.ForeColor = Color.White;
                }
                else if (c is Button btn)
                {
                    StyleButton(btn, tag);
                }
                else if (c is Panel p)
                {
                    p.BackColor = Color.FromArgb(20, 40, 80);
                    ApplyDarkContainerChildren(p.Controls);
                }
            }
        }

        public static void StyleButton(Button btn, string variant = "")
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;

            switch (variant)
            {
                case "primary":
                    btn.BackColor = Accent;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
                    break;
                case "success":
                    btn.BackColor = Success;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
                    break;
                case "danger":
                    btn.BackColor = Danger;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
                    break;
                case "warning":
                    btn.BackColor = Warning;
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(180, 83, 9);
                    break;
                case "gold":
                    btn.BackColor = AccentGold;
                    btn.ForeColor = Color.FromArgb(15, 23, 42);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(202, 138, 4);
                    break;
                case "nav":
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = Color.FromArgb(226, 232, 240);
                    btn.TextAlign = ContentAlignment.MiddleLeft;
                    btn.Padding = new Padding(14, 0, 0, 0);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(30, 58, 118);
                    break;
                case "nav-active":
                    btn.BackColor = Color.FromArgb(37, 99, 235);
                    btn.ForeColor = Color.White;
                    btn.TextAlign = ContentAlignment.MiddleLeft;
                    btn.Padding = new Padding(14, 0, 0, 0);
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(29, 78, 216);
                    break;
                default:
                    btn.BackColor = IsDark ? Color.FromArgb(51, 60, 78) : Color.FromArgb(226, 232, 240);
                    btn.ForeColor = TextPrimary;
                    btn.FlatAppearance.MouseOverBackColor = IsDark ? Color.FromArgb(65, 76, 98) : Color.FromArgb(203, 213, 225);
                    break;
            }
        }

        public static void StyleGrid(DataGridView dgv)
        {
            dgv.BackgroundColor = BgCard;
            dgv.GridColor = BorderColor;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ColumnHeadersDefaultCellStyle.BackColor = GridHeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;

            dgv.DefaultCellStyle.BackColor = BgCard;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgv.DefaultCellStyle.SelectionBackColor = Accent;
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;
            dgv.RowTemplate.Height = 32;
        }
    }
}
