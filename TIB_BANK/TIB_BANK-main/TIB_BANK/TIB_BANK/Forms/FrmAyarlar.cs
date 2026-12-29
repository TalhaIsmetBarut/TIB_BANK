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

            if (embedded) FormBorderStyle = FormBorderStyle.None;

            rbAcik.Checked = !UiTheme.IsDark;
            rbKoyu.Checked = UiTheme.IsDark;

            UiTheme.ThemeChanged += OnThemeChanged;
            FormClosed += (s, e) => UiTheme.ThemeChanged -= OnThemeChanged;
            UiTheme.ApplyTheme(this);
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
