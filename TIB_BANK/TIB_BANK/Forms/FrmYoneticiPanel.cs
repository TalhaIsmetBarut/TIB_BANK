using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TIB_BANK.Data;
using TIB_BANK.Helpers;
using TIB_BANK.Models;

namespace TIB_BANK.Forms
{
    public partial class FrmYoneticiPanel : Form
    {
        private readonly Kullanici _yonetici;
        private List<Kullanici> _kullanicilar = new List<Kullanici>();
        private int _seciliId = -1;

        public FrmYoneticiPanel() : this(null) { }

        public FrmYoneticiPanel(Kullanici yonetici)
        {
            _yonetici = yonetici;
            InitializeComponent();

            if (_yonetici != null)
            {
                Text = $"TIB BANK - Yönetici Paneli ({_yonetici.AdSoyad})";
                lblRole.Text = $"Yönetici Kontrol Merkezi\n{_yonetici.AdSoyad}";
            }

            cmbRolFiltre.Items.AddRange(new object[] { "Tümü", "Musteri", "Personel", "Yonetici" });
            cmbRolFiltre.SelectedIndex = 0;
            cmbEditRol.Items.AddRange(new object[] { "Musteri", "Personel", "Yonetici" });
            cmbEditDurum.Items.AddRange(new object[] { "Aktif", "OnayBekliyor", "Blokeli", "Pasif" });

            cmbRolFiltre.SelectedIndexChanged += (s, e) => KullanicilariYukle();
            txtArama.TextChanged += (s, e) => KullanicilariYukle();
            dgvKullanicilar.SelectionChanged += DgvKullanicilar_SelectionChanged;

            UiTheme.ThemeChanged += OnThemeChanged;
            FormClosed += (s, e) => UiTheme.ThemeChanged -= OnThemeChanged;
            ShowSection(pnlUsers, btnNavUsers);

            if (!DesignMode) TumunuYenile();
        }

        private void OnThemeChanged() => UiTheme.ApplyTheme(this);

        private void btnNavUsers_Click(object sender, EventArgs e) => ShowSection(pnlUsers, btnNavUsers);
        private void btnNavTx_Click(object sender, EventArgs e) { TumunuYenile(); ShowSection(pnlTx, btnNavTx); }
        private void btnNavYeniPer_Click(object sender, EventArgs e)
        {
            OpenEmbedded(
                new FrmKayit(true, true, () => { TumunuYenile(); ShowSection(pnlUsers, btnNavUsers); }, "Personel"),
                btnNavYeniPer);
        }
        private void btnNavGenelRapor_Click(object sender, EventArgs e) => OpenEmbedded(new FrmRapor(null, true, () => ShowSection(pnlUsers, btnNavUsers)), btnNavGenelRapor);
        private void btnNavAyarlar_Click(object sender, EventArgs e) => OpenEmbedded(new FrmAyarlar(true, () => ShowSection(pnlUsers, btnNavUsers)), btnNavAyarlar);
        private void btnGeri_Click(object sender, EventArgs e) => Close();
        private void btnSeciliRapor_Click(object sender, EventArgs e) { var u = _kullanicilar.FirstOrDefault(x => x.Id == _seciliId); if (u != null) OpenEmbedded(new FrmRapor(u, true, () => ShowSection(pnlUsers, btnNavUsers)), btnNavGenelRapor); }
        private void btnKaydet_Click(object sender, EventArgs e) => BtnKaydet_Click(sender, e);
        private void btnBlokeAc_Click(object sender, EventArgs e) => BtnBlokeAc_Click(sender, e);
        private void btnSil_Click(object sender, EventArgs e) => BtnSil_Click(sender, e);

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

        private void ShowSection(Panel active, Button activeBtn)
        {
            pnlUsers.Visible = active == pnlUsers;
            pnlTx.Visible = active == pnlTx;
            pnlEmbedded.Visible = active == pnlEmbedded;

            btnNavUsers.Tag = activeBtn == btnNavUsers ? "nav-active" : "nav";
            btnNavTx.Tag = activeBtn == btnNavTx ? "nav-active" : "nav";
            btnNavYeniPer.Tag = activeBtn == btnNavYeniPer ? "nav-active" : "nav";
            btnNavGenelRapor.Tag = activeBtn == btnNavGenelRapor ? "nav-active" : "nav";
            btnNavAyarlar.Tag = activeBtn == btnNavAyarlar ? "nav-active" : "nav";
            UiTheme.ApplyTheme(this);
        }

        private void TumunuYenile()
        {
            var st = DbHelper.BankaOzetIstatistikleri();
            lblOzetKart.Text =
                $"Müşteri: {st.ToplamMusteri}   |   Personel: {st.ToplamPersonel}   |   Onay Bekleyen: {st.OnayBekleyen}   |   " +
                $"Blokeli: {st.BlokeliHesap}   |   Toplam Mevduat: {st.ToplamMevduat:N2} ₺   |   Toplam İşlem: {st.ToplamIslem}";

            KullanicilariYukle();

            var txList = DbHelper.TumIslemleriGetir();
            dgvIslemler.DataSource = txList.Select(x => new
            {
                DekontNo = x.Id,
                Tarih = x.Tarih.ToString("dd.MM.yyyy HH:mm"),
                x.IslemTuru,
                Gonderen = x.GonderenHesapNo,
                Alici = x.AliciHesapNo,
                Tutar = x.Tutar.ToString("N2") + " ₺",
                x.Aciklama
            }).ToList();
        }

        private void KullanicilariYukle()
        {
            string rol = cmbRolFiltre?.SelectedItem?.ToString() ?? "Tümü";
            _kullanicilar = DbHelper.TumKullanicilariGetir(rol, txtArama?.Text);
            dgvKullanicilar.DataSource = _kullanicilar.Select(x => new
            {
                x.Id,
                TC = x.TCKimlik,
                x.AdSoyad,
                x.Telefon,
                x.HesapNo,
                Bakiye = x.Bakiye.ToString("N2") + " ₺",
                x.Rol,
                x.Durum,
                Hatali = x.HataliGirisSayisi
            }).ToList();
        }

        private void DgvKullanicilar_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKullanicilar.CurrentRow == null) return;
            _seciliId = Convert.ToInt32(dgvKullanicilar.CurrentRow.Cells["Id"].Value);
            var u = _kullanicilar.FirstOrDefault(x => x.Id == _seciliId);
            if (u == null) return;

            txtEditAd.Text = u.AdSoyad;
            txtEditTel.Text = u.Telefon;
            txtEditSifre.Text = u.Sifre;
            nudEditBakiye.Value = Math.Min(nudEditBakiye.Maximum, Math.Max(0, u.Bakiye));
            cmbEditRol.SelectedItem = u.Rol;
            cmbEditDurum.SelectedItem = u.Durum;
        }

        private void BtnKaydet_Click(object sender, EventArgs e)
        {
            var u = _kullanicilar.FirstOrDefault(x => x.Id == _seciliId);
            if (u == null) return;

            u.AdSoyad = txtEditAd.Text;
            u.Telefon = txtEditTel.Text;
            u.Sifre = txtEditSifre.Text;
            u.Bakiye = nudEditBakiye.Value;
            u.Rol = cmbEditRol.SelectedItem?.ToString() ?? u.Rol;
            u.Durum = cmbEditDurum.SelectedItem?.ToString() ?? u.Durum;
            if (u.Durum == "Aktif") u.HataliGirisSayisi = 0;

            DbHelper.KullaniciGuncelle(u);
            TumunuYenile();
            MessageBox.Show("Kullanıcı bilgileri başarıyla güncellendi.", "TIB BANK - Yönetici", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnBlokeAc_Click(object sender, EventArgs e)
        {
            var u = _kullanicilar.FirstOrDefault(x => x.Id == _seciliId);
            if (u == null) return;
            DbHelper.BlokeKaldirVeSifreSifirla(u.Id, string.IsNullOrWhiteSpace(txtEditSifre.Text) ? "1234" : txtEditSifre.Text);
            TumunuYenile();
            MessageBox.Show($"{u.AdSoyad} hesabının blokesi kaldırıldı.", "TIB BANK - Yönetici", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSil_Click(object sender, EventArgs e)
        {
            var u = _kullanicilar.FirstOrDefault(x => x.Id == _seciliId);
            if (u == null) return;
            if (_yonetici != null && u.Id == _yonetici.Id)
            {
                MessageBox.Show("Kendi yönetici hesabınızı silemezsiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (MessageBox.Show($"{u.AdSoyad} kaydını kalıcı olarak silmek istiyor musunuz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DbHelper.KullaniciSil(u.Id);
                TumunuYenile();
            }
        }

        private void BtnYeniPersonel_Click(object sender, EventArgs e)
        {
            string tc = Microsoft.VisualBasic.Interaction.InputBox("Yeni Banka Personeli TC Kimlik No (11 hane):", "Yeni Personel Ekle");
            if (string.IsNullOrWhiteSpace(tc) || tc.Trim().Length != 11) return;
            string ad = Microsoft.VisualBasic.Interaction.InputBox("Ad Soyad:", "Yeni Personel Ekle");
            if (string.IsNullOrWhiteSpace(ad)) return;
            string tel = Microsoft.VisualBasic.Interaction.InputBox("Telefon:", "Yeni Personel Ekle", "0532 000 00 00");
            string sifre = Microsoft.VisualBasic.Interaction.InputBox("Giriş Şifresi:", "Yeni Personel Ekle", "1234");
            if (string.IsNullOrWhiteSpace(sifre)) return;

            try
            {
                DbHelper.YeniHesapOlustur(tc, ad, tel, sifre, "Personel", "Aktif", 0m);
                TumunuYenile();
                MessageBox.Show("Yeni banka personeli başarıyla eklendi.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
