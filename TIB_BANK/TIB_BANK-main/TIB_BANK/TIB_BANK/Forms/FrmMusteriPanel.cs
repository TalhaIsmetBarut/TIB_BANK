using System;
using System.Linq;
using System.Windows.Forms;
using TIB_BANK.Data;
using TIB_BANK.Helpers;
using TIB_BANK.Models;

namespace TIB_BANK.Forms
{
    public partial class FrmMusteriPanel : Form
    {
        private Kullanici _kullanici;

        public FrmMusteriPanel() : this(null) { }

        public FrmMusteriPanel(Kullanici kullanici)
        {
            _kullanici = kullanici;
            InitializeComponent();

            cmbHareketFiltre.Items.AddRange(new object[] { "Tümü", "Para Yatırma", "Para Çekme", "Havale/EFT" });
            cmbHareketFiltre.SelectedIndex = 0;

            cmbHareketFiltre.SelectedIndexChanged += (s, e) => HareketleriYukle();
            dgvHareketler.CellDoubleClick += DgvHareketler_CellDoubleClick;

            UiTheme.ThemeChanged += OnThemeChanged;
            FormClosed += (s, e) => UiTheme.ThemeChanged -= OnThemeChanged;
            ShowSection(pnlYatirCek, btnNavYatirCek);

            if (_kullanici != null)
            {
                Text = $"TIB BANK - Müşteri Paneli ({_kullanici.AdSoyad})";
                VerileriYenile();
            }
        }

        private void OnThemeChanged() => UiTheme.ApplyTheme(this);

        private void btnNavYatirCek_Click(object sender, EventArgs e) => ShowSection(pnlYatirCek, btnNavYatirCek);
        private void btnNavHavale_Click(object sender, EventArgs e) => ShowSection(pnlHavale, btnNavHavale);
        private void btnNavHareket_Click(object sender, EventArgs e) => ShowSection(pnlHareketler, btnNavHareket);
        private void btnNavRapor_Click(object sender, EventArgs e) => OpenEmbedded(new FrmRapor(_kullanici, true, () => ShowSection(pnlYatirCek, btnNavYatirCek)), btnNavRapor);
        private void btnNavAyarlar_Click(object sender, EventArgs e) => OpenEmbedded(new FrmAyarlar(true, () => ShowSection(pnlYatirCek, btnNavYatirCek)), btnNavAyarlar);
        private void btnGeriCikis_Click(object sender, EventArgs e) => Close();
        private void btnYatir_Click(object sender, EventArgs e) => IslemYap(true);
        private void btnCek_Click(object sender, EventArgs e) => IslemYap(false);
        private void btnDogrula_Click(object sender, EventArgs e) => BtnDogrula_Click(sender, e);
        private void btnGonder_Click(object sender, EventArgs e) => BtnGonder_Click(sender, e);

        private void btnKopyala_Click(object sender, EventArgs e)
        {
            if (_kullanici == null) return;
            Clipboard.SetText(_kullanici.IBAN);
            MessageBox.Show("IBAN panoya kopyalandı: " + _kullanici.IBAN, "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OpenEmbedded(Form child, Button activeBtn)
        {
            pnlEmbedded.Controls.Clear();
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;
            pnlEmbedded.Controls.Add(child);
            child.Show();
            ShowSection(pnlEmbedded, activeBtn);
        }

        private void ShowSection(Panel activePanel, Button activeBtn)
        {
            pnlYatirCek.Visible = activePanel == pnlYatirCek;
            pnlHavale.Visible = activePanel == pnlHavale;
            pnlHareketler.Visible = activePanel == pnlHareketler;
            pnlEmbedded.Visible = activePanel == pnlEmbedded;

            btnNavYatirCek.Tag = activeBtn == btnNavYatirCek ? "nav-active" : "nav";
            btnNavHavale.Tag = activeBtn == btnNavHavale ? "nav-active" : "nav";
            btnNavHareket.Tag = activeBtn == btnNavHareket ? "nav-active" : "nav";
            btnNavRapor.Tag = activeBtn == btnNavRapor ? "nav-active" : "nav";
            btnNavAyarlar.Tag = activeBtn == btnNavAyarlar ? "nav-active" : "nav";
            UiTheme.ApplyTheme(this);
        }

        private void VerileriYenile()
        {
            if (_kullanici == null) return;
            _kullanici = DbHelper.GetirKullaniciById(_kullanici.Id) ?? _kullanici;
            lblHosgeldin.Text = $"Hoş Geldiniz, {_kullanici.AdSoyad}";
            lblHesapBilgi.Text = $"Hesap No: {_kullanici.HesapNo}   |   IBAN: {_kullanici.IBAN}";
            lblBakiye.Text = $"{_kullanici.Bakiye:N2} ₺";
            HareketleriYukle();
        }

        private void HareketleriYukle()
        {
            if (_kullanici == null) return;
            string tur = cmbHareketFiltre?.SelectedItem?.ToString() ?? "Tümü";
            var liste = DbHelper.HesapHareketleriGetir(_kullanici.HesapNo, tur);
            dgvHareketler.DataSource = liste.Select(x => new
            {
                DekontNo = x.Id,
                Tarih = x.Tarih.ToString("dd.MM.yyyy HH:mm"),
                IslemTuru = x.IslemTuru,
                Gonderen = x.GonderenHesapNo,
                Alici = x.AliciHesapNo,
                Tutar = x.Tutar.ToString("N2") + " ₺",
                Aciklama = x.Aciklama
            }).ToList();
        }

        private void IslemYap(bool yatir)
        {
            if (_kullanici == null) return;
            try
            {
                decimal tutar = nudTutarIslem.Value;
                if (tutar <= 0)
                {
                    MessageBox.Show("Lütfen 0'dan büyük bir tutar giriniz.", "TIB BANK - İşlem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (tutar > 50000m)
                {
                    MessageBox.Show("ATM / Hızlı İşlem tek seferlik limiti 50.000,00 ₺'dir.", "TIB BANK - Limit Aşımı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (yatir)
                {
                    string sifre = Microsoft.VisualBasic.Interaction.InputBox(
                        $"ATM / Kasa üzerinden {tutar:N2} ₺ para yatırma işlemini onaylamak için hesap şifrenizi giriniz:",
                        "TIB BANK - İşlem Onayı",
                        "");
                    if (string.IsNullOrEmpty(sifre)) return;
                    if (sifre != _kullanici.Sifre)
                    {
                        MessageBox.Show("Hatalı şifre! Para yatırma işlemi iptal edildi.", "TIB BANK - Güvenlik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    DbHelper.ParaYatir(_kullanici.Id, tutar, txtAciklamaIslem.Text);
                }
                else
                {
                    DbHelper.ParaCek(_kullanici.Id, tutar, txtAciklamaIslem.Text);
                }

                nudTutarIslem.Value = 0;
                txtAciklamaIslem.Clear();
                VerileriYenile();
                MessageBox.Show(yatir ? "Para yatırma işlemi tamamlandı." : "Para çekme işlemi tamamlandı.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "TIB BANK - İşlem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private static string MaskAdSoyad(string adSoyad)
        {
            if (string.IsNullOrWhiteSpace(adSoyad)) return "-";
            var parts = adSoyad.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int i = 0; i < parts.Length; i++)
            {
                string p = parts[i];
                parts[i] = p.Length <= 1 ? p : p[0] + new string('*', p.Length - 1);
            }
            return string.Join(" ", parts);
        }

        private void AliciBilgisiGuncelle()
        {
            string giris = txtAliciHesap.Text.Trim();
            if (string.IsNullOrEmpty(giris))
            {
                lblAliciAd.Text = "Alıcı: -";
                return;
            }

            var alici = DbHelper.GetirKullaniciByHesapNoVeyaIban(giris);
            lblAliciAd.Text = alici != null
                ? $"✓ Alıcı: {MaskAdSoyad(alici.AdSoyad)} ({alici.HesapNo})"
                : "✗ Bu IBAN / Hesap No sistemde kayıtlı değil";
        }

        private void txtAliciHesap_TextChanged(object sender, EventArgs e)
        {
            AliciBilgisiGuncelle();
        }

        private void BtnDogrula_Click(object sender, EventArgs e)
        {
            AliciBilgisiGuncelle();
        }

        private void BtnGonder_Click(object sender, EventArgs e)
        {
            if (_kullanici == null) return;
            try
            {
                DbHelper.HavaleYap(_kullanici.Id, txtAliciHesap.Text, txtAliciAdSoyad.Text, nudHavaleTutar.Value, txtHavaleAciklama.Text);
                nudHavaleTutar.Value = 0;
                txtHavaleAciklama.Clear();
                txtAliciHesap.Clear();
                txtAliciAdSoyad.Clear();
                lblAliciAd.Text = "Alıcı: -";
                VerileriYenile();
                MessageBox.Show("Havale / EFT işleminiz başarıyla gerçekleştirildi.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "TIB BANK - Transfer Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvHareketler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvHareketler.Rows[e.RowIndex];
            string dekont =
                "========== TIB BANK DEKONT ==========\n" +
                $"Dekont No : {row.Cells["DekontNo"].Value}\n" +
                $"Tarih     : {row.Cells["Tarih"].Value}\n" +
                $"İşlem     : {row.Cells["IslemTuru"].Value}\n" +
                $"Gönderen  : {row.Cells["Gonderen"].Value}\n" +
                $"Alıcı     : {row.Cells["Alici"].Value}\n" +
                $"Tutar     : {row.Cells["Tutar"].Value}\n" +
                $"Açıklama  : {row.Cells["Aciklama"].Value}\n" +
                "=====================================";
            MessageBox.Show(dekont, "TIB BANK - İşlem Dekontu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
