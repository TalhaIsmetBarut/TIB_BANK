using System;
using System.Windows.Forms;
using TIB_BANK.Helpers;

namespace TIB_BANK.Forms
{
    public partial class FrmAyarlar : Form
    {
        private readonly bool _embedded;
        private readonly Action _onBack;

        public FrmAyarlar() : this(false, null) { }

        public FrmAyarlar(bool embedded, Action onBack = null)
        {
            _embedded = embedded;
            _onBack = onBack;
            InitializeComponent();

            if (embedded)
            {
                FormBorderStyle = FormBorderStyle.None;
                pnlHeader.Visible = false;
            }

            rbAcik.Checked = !UiTheme.IsDark;
            rbKoyu.Checked = UiTheme.IsDark;

            UiTheme.ThemeChanged += OnThemeChanged;
            Resize += (s, e) => LayoutResponsive();
            LayoutResponsive();
            FormClosed += (s, e) => UiTheme.ThemeChanged -= OnThemeChanged;
            UiTheme.ApplyTheme(this);
        }

        private void LayoutResponsive()
        {
            pnlCard.Width = System.Math.Max(340, System.Math.Min(560, ClientSize.Width - 44));
            pnlCard.Location = new System.Drawing.Point((ClientSize.Width - pnlCard.Width) / 2, 76);
            btnGeri.Location = new System.Drawing.Point(pnlCard.Right - btnGeri.Width, pnlCard.Bottom + 14);
        }

        private void OnThemeChanged() => UiTheme.ApplyTheme(this);

        private void rbAcik_CheckedChanged(object sender, EventArgs e)
        {
            if (rbAcik.Checked) UiTheme.SetTheme(false);
        }

        private void rbKoyu_CheckedChanged(object sender, EventArgs e)
        {
            if (rbKoyu.Checked) UiTheme.SetTheme(true);
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            if (_embedded) _onBack?.Invoke();
            else Close();
        }
    }
}
