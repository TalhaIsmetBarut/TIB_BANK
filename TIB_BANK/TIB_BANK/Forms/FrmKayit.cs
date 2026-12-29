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
        private Panel pnlFormCard;
        private Label lblKartBaslik;
        private Label lblSoyad;
        private TextBox txtSoyad;

        public FrmKayit() : this(false, false, null, "Musteri") { }

        public FrmKayit(bool personelAcilisi, bool embedded = false, Action onDone = null, string hedefRol = "Musteri")
        {
            _personelAcilisi = personelAcilisi;
            _embedded = embedded;
            _onDone = onDone;
            _hedefRol = hedefRol;
            InitializeComponent();

            if (embedded)
            {
                FormBorderStyle = FormBorderStyle.None;
                pnlHeader.Visible = false;
            }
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
            KartTasariminiKur();
            Resize += (s, e) => LayoutResponsive();
            LayoutResponsive();
            FormClosed += (s, e) => UiTheme.ThemeChanged -= OnThemeChanged;
            UiTheme.ApplyTheme(this);
        }

        private void KartTasariminiKur()
        {
            bool bakiyeVar = _personelAcilisi && _hedefRol == "Musteri";
            pnlFormCard = new Panel
            {
                Size = new System.Drawing.Size(680, bakiyeVar ? 395 : 315),
                Tag = "card"
            };
            lblKartBaslik = new Label
            {
                Text = _hedefRol == "Personel" ? "Yeni Banka Personeli Ekle" : (_personelAcilisi ? "Yeni Müşteri Hesabı Aç" : "Yeni Hesap Başvurusu"),
                Font = new System.Drawing.Font("Segoe UI", 13.5f, System.Drawing.FontStyle.Bold),
                AutoSize = true,
                Location = new System.Drawing.Point(28, 20)
            };
            pnlFormCard.Controls.Add(lblKartBaslik);

            Control[] items = { lblTc, txtTc, lblAdSoyad, txtAdSoyad, lblTelefon, txtTelefon, lblSifre, txtSifre, lblSifreTekrar, txtSifreTekrar, lblBaslangicBakiye, nudBaslangicBakiye, btnGeri, btnKayit };
            foreach (var c in items)
            {
                Controls.Remove(c);
                pnlFormCard.Controls.Add(c);
            }
            Controls.Add(pnlFormCard);

            lblAdSoyad.Text = "Ad:";
            lblSoyad = new Label { Text = "Soyad:", AutoSize = true };
            txtSoyad = new TextBox { MaxLength = 50 };
            pnlFormCard.Controls.Add(lblSoyad);
            pnlFormCard.Controls.Add(txtSoyad);

            int col1 = 28;
            int col2 = 356;
            int w = 296;

            lblTc.Location = new System.Drawing.Point(col1, 66);
            txtTc.Location = new System.Drawing.Point(col1, 88); txtTc.Width = w;

            lblTelefon.Location = new System.Drawing.Point(col2, 66);
            txtTelefon.Location = new System.Drawing.Point(col2, 88); txtTelefon.Width = w;

            lblAdSoyad.Location = new System.Drawing.Point(col1, 130);
            txtAdSoyad.Location = new System.Drawing.Point(col1, 152); txtAdSoyad.Width = w;

            lblSoyad.Location = new System.Drawing.Point(col2, 130);
            txtSoyad.Location = new System.Drawing.Point(col2, 152); txtSoyad.Width = w;

            lblSifre.Location = new System.Drawing.Point(col1, 194);
            txtSifre.Location = new System.Drawing.Point(col1, 216); txtSifre.Width = w;

            lblSifreTekrar.Location = new System.Drawing.Point(col2, 194);
            txtSifreTekrar.Location = new System.Drawing.Point(col2, 216); txtSifreTekrar.Width = w;

            if (bakiyeVar)
            {
                pnlFormCard.Height = 395;
                lblBaslangicBakiye.Location = new System.Drawing.Point(col1, 258);
                nudBaslangicBakiye.Location = new System.Drawing.Point(col1, 280); nudBaslangicBakiye.Width = w;
            }

            int btnY = bakiyeVar ? 330 : 256;
            btnGeri.Location = new System.Drawing.Point(col1, btnY);
            btnGeri.Size = new System.Drawing.Size(140, 40);
            btnKayit.Location = new System.Drawing.Point(col2, btnY);
            btnKayit.Size = new System.Drawing.Size(w, 40);
        }

        private void LayoutResponsive()
        {
            if (pnlFormCard == null) return;
            int topOffset = pnlHeader.Visible ? pnlHeader.Height + 16 : 20;
            int x = System.Math.Max(16, (ClientSize.Width - pnlFormCard.Width) / 2);
            int y = System.Math.Max(topOffset, (ClientSize.Height - pnlFormCard.Height) / 2);
            pnlFormCard.Location = new System.Drawing.Point(x, y);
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
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ad ve Soyad alanları boş bırakılamaz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                string tamAd = $"{txtAdSoyad.Text.Trim()} {txtSoyad.Text.Trim()}";
                string hesapNo = DbHelper.YeniHesapOlustur(tc, tamAd, txtTelefon.Text, txtSifre.Text, _hedefRol, durum, bakiye);

                string msg = _hedefRol == "Personel"
                    ? $"Yeni Banka Personeli başarıyla eklendi!\nPersonel Hesap No: {hesapNo}"
                    : _personelAcilisi
                        ? $"Müşteri hesabı başarıyla açıldı ve AKTİF edildi!\nHesap No: {hesapNo}"
                        : $"Başvurunuz alındı!\nHesap No: {hesapNo}\nBanka Personeli veya Yönetici onayından sonra giriş yapabilirsiniz.";

                MessageBox.Show(msg, "TIB BANK - Kayıt Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (_embedded)
                {
                    txtTc.Clear(); txtAdSoyad.Clear(); txtSoyad.Clear(); txtTelefon.Clear(); txtSifre.Clear(); txtSifreTekrar.Clear();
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
