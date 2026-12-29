using System;
using System.Linq;
using System.Windows.Forms;
using TIB_BANK.Data;
using TIB_BANK.Helpers;

namespace TIB_BANK.Forms
{
    public partial class FrmKayit : Form
    {
        private readonly bool _personelAcilisi;
        private readonly bool _embedded;
        private readonly Action _onDone;
        private readonly string _hedefRol;

        public FrmKayit() : this(false, false, null, "Musteri") { }

        public FrmKayit(bool personelAcilisi, bool embedded = false, Action onDone = null, string hedefRol = "Musteri")
        {
            _personelAcilisi = personelAcilisi;
            _embedded = embedded;
            _onDone = onDone;
            _hedefRol = hedefRol;
            InitializeComponent();

            if (embedded) FormBorderStyle = FormBorderStyle.None;
            bool bakiyeGoster = personelAcilisi && hedefRol == "Musteri";
            lblBaslangicBakiye.Visible = bakiyeGoster;
            nudBaslangicBakiye.Visible = bakiyeGoster;
            if (hedefRol == "Personel")
            {
                Text = "TIB BANK - Yeni Banka Personeli Ekle";
                lblTitle.Text = "TIB BANK  |  Yeni Banka Personeli Ekle";
                btnKayit.Text = "Personeli Kaydet (Aktif)";
            }
            else if (personelAcilisi)
            {
                Text = "TIB BANK - Yeni Müşteri Hesabı Aç (Personel)";
                lblTitle.Text = "TIB BANK  |  Müşteri Hesabı Aç";
                btnKayit.Text = "Hesabı Aç (Aktif)";
            }

            UiTheme.ThemeChanged += OnThemeChanged;
            FormClosed += (s, e) => UiTheme.ThemeChanged -= OnThemeChanged;
            UiTheme.ApplyTheme(this);
        }

        private void OnThemeChanged() => UiTheme.ApplyTheme(this);

        private void btnGeri_Click(object sender, EventArgs e)
        {
            if (_embedded) _onDone?.Invoke();
            else Close();
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            string tc = txtTc.Text.Trim();
            if (tc.Length != 11 || !tc.All(char.IsDigit))
            {
                MessageBox.Show("TC Kimlik Numarası 11 haneli rakamlardan oluşmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text))
            {
                MessageBox.Show("Ad Soyad alanı boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtSifre.Text.Length < 4)
            {
                MessageBox.Show("Şifre en az 4 karakter olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (txtSifre.Text != txtSifreTekrar.Text)
            {
                MessageBox.Show("Şifreler eşleşmiyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string durum = (_personelAcilisi || _hedefRol == "Personel") ? "Aktif" : "OnayBekliyor";
                decimal bakiye = (_personelAcilisi && _hedefRol == "Musteri") ? nudBaslangicBakiye.Value : 0m;
                string hesapNo = DbHelper.YeniHesapOlustur(tc, txtAdSoyad.Text, txtTelefon.Text, txtSifre.Text, _hedefRol, durum, bakiye);

                string msg = _hedefRol == "Personel"
                    ? $"Yeni Banka Personeli başarıyla eklendi!\nPersonel Hesap No: {hesapNo}"
                    : _personelAcilisi
                        ? $"Müşteri hesabı başarıyla açıldı ve AKTİF edildi!\nHesap No: {hesapNo}"
                        : $"Başvurunuz alındı!\nHesap No: {hesapNo}\nBanka Personeli veya Yönetici onayından sonra giriş yapabilirsiniz.";

                MessageBox.Show(msg, "TIB BANK - Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (_embedded)
                {
                    txtTc.Clear(); txtAdSoyad.Clear(); txtTelefon.Clear(); txtSifre.Clear(); txtSifreTekrar.Clear();
                    nudBaslangicBakiye.Value = 0;
                    _onDone?.Invoke();
                }
                else
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "TIB BANK - Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
