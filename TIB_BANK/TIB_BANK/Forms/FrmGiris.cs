using System;
using System.Windows.Forms;
using TIB_BANK.Data;
using TIB_BANK.Helpers;

namespace TIB_BANK.Forms
{
    public partial class FrmGiris : Form
    {
        public FrmGiris()
        {
            InitializeComponent();
            Resize += (s, e) => CenterLoginCard();
            CenterLoginCard();
            UiTheme.ThemeChanged += OnThemeChanged;
            FormClosed += (s, e) => UiTheme.ThemeChanged -= OnThemeChanged;
            UiTheme.ApplyTheme(this);
        }

        private void CenterLoginCard()
        {
            int rightAreaW = ClientSize.Width - pnlLeft.Width;
            int cardX = pnlLeft.Width + System.Math.Max(20, (rightAreaW - pnlCard.Width) / 2);
            int cardY = System.Math.Max(24, (ClientSize.Height - (pnlCard.Height + 90)) / 2);
            pnlCard.Location = new System.Drawing.Point(cardX, cardY);
            lblDemo.Location = new System.Drawing.Point(cardX, cardY + pnlCard.Height + 12);
            btnDemoMus.Location = new System.Drawing.Point(cardX, cardY + pnlCard.Height + 36);
            btnDemoPer.Location = new System.Drawing.Point(cardX + 140, cardY + pnlCard.Height + 36);
            btnDemoYon.Location = new System.Drawing.Point(cardX + 280, cardY + pnlCard.Height + 36);
            btnAyarlar.Location = new System.Drawing.Point(34, System.Math.Max(320, ClientSize.Height - 72));
        }

        private void OnThemeChanged() => UiTheme.ApplyTheme(this);

        private void btnAyarlar_Click(object sender, EventArgs e)
        {
            using (var f = new FrmAyarlar()) f.ShowDialog(this);
        }

        private void chkSifreGoster_CheckedChanged(object sender, EventArgs e)
        {
            txtSifre.UseSystemPasswordChar = !chkSifreGoster.Checked;
        }

        private void btnKayit_Click(object sender, EventArgs e)
        {
            using (var f = new FrmKayit(false)) f.ShowDialog(this);
        }

        private void btnDemoMus_Click(object sender, EventArgs e)
        {
            txtTc.Text = "11111111101";
            txtSifre.Text = "1234";
        }

        private void btnDemoPer_Click(object sender, EventArgs e)
        {
            txtTc.Text = "20000000000";
            txtSifre.Text = "1234";
        }

        private void btnDemoYon_Click(object sender, EventArgs e)
        {
            txtTc.Text = "10000000000";
            txtSifre.Text = "1234";
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTc.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen TC Kimlik No ve şifrenizi giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var sonuc = DbHelper.GirisYap(txtTc.Text, txtSifre.Text);
                if (!sonuc.Basarili)
                {
                    MessageBox.Show(sonuc.Mesaj, "TIB BANK - Giriş Başarısız", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DbHelper.LogEkle(sonuc.Kullanici.AdSoyad, sonuc.Kullanici.Rol, "Sisteme Giriş", $"{sonuc.Kullanici.HesapNo} hesabı ile giriş yapıldı.");

                Form panel;
                switch (sonuc.Kullanici.Rol)
                {
                    case "Yonetici":
                        panel = new FrmYoneticiPanel(sonuc.Kullanici);
                        break;
                    case "Personel":
                        panel = new FrmPersonelPanel(sonuc.Kullanici);
                        break;
                    default:
                        panel = new FrmMusteriPanel(sonuc.Kullanici);
                        break;
                }

                txtSifre.Clear();
                Hide();
                panel.FormClosed += (s, args) => Show();
                panel.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
