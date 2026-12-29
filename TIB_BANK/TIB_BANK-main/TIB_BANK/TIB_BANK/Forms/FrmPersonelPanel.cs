using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TIB_BANK.Data;
using TIB_BANK.Helpers;
using TIB_BANK.Models;

namespace TIB_BANK.Forms
{
    public partial class FrmPersonelPanel : Form
    {
        private readonly Kullanici _personel;
        private List<Kullanici> _musteriler = new List<Kullanici>();

        public FrmPersonelPanel() : this(null) { }

        public FrmPersonelPanel(Kullanici personel)
        {
            _personel = personel;
            InitializeComponent();

            if (_personel != null)
            {
                Text = $"TIB BANK - Banka Personeli Paneli ({_personel.AdSoyad})";
                lblRole.Text = $"Banka Personeli\n{_personel.AdSoyad}";
            }

            txtArama.TextChanged += (s, e) => MusterileriYukle();

            UiTheme.ThemeChanged += OnThemeChanged;
            FormClosed += (s, e) => UiTheme.ThemeChanged -= OnThemeChanged;
            ShowSection(pnlMusteriler, btnNavMusteri);

            if (!DesignMode)
            {
                MusterileriYukle();
                IslemleriYukle();
            }
        }

        private void OnThemeChanged() => UiTheme.ApplyTheme(this);

        private void btnNavMusteri_Click(object sender, EventArgs e) => ShowSection(pnlMusteriler, btnNavMusteri);
        private void btnNavIslem_Click(object sender, EventArgs e) { IslemleriYukle(); ShowSection(pnlIslemler, btnNavIslem); }
        private void btnNavYeniHesap_Click(object sender, EventArgs e) => OpenEmbedded(new FrmKayit(true, true, () => { MusterileriYukle(); ShowSection(pnlMusteriler, btnNavMusteri); }), btnNavYeniHesap);
        private void btnNavRapor_Click(object sender, EventArgs e) { var m = SeciliMusteri(); if (m != null) OpenEmbedded(new FrmRapor(m, true, () => ShowSection(pnlMusteriler, btnNavMusteri)), btnNavRapor); }
        private void btnNavAyarlar_Click(object sender, EventArgs e) => OpenEmbedded(new FrmAyarlar(true, () => ShowSection(pnlMusteriler, btnNavMusteri)), btnNavAyarlar);
        private void btnGeri_Click(object sender, EventArgs e) => Close();
        private void btnYenile_Click(object sender, EventArgs e) => MusterileriYukle();
        private void btnOnayla_Click(object sender, EventArgs e) => DurumDegistir("Aktif");
        private void btnPasif_Click(object sender, EventArgs e) => DurumDegistir("Pasif");
        private void btnBlokeKaldir_Click(object sender, EventArgs e) => BtnBlokeKaldir_Click(sender, e);
        private void btnGiseYatir_Click(object sender, EventArgs e) => GiseIslem(true);
        private void btnGiseCek_Click(object sender, EventArgs e) => GiseIslem(false);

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
            pnlMusteriler.Visible = active == pnlMusteriler;
            pnlIslemler.Visible = active == pnlIslemler;
            pnlEmbedded.Visible = active == pnlEmbedded;

            btnNavMusteri.Tag = activeBtn == btnNavMusteri ? "nav-active" : "nav";
            btnNavIslem.Tag = activeBtn == btnNavIslem ? "nav-active" : "nav";
            btnNavYeniHesap.Tag = activeBtn == btnNavYeniHesap ? "nav-active" : "nav";
            btnNavRapor.Tag = activeBtn == btnNavRapor ? "nav-active" : "nav";
            btnNavAyarlar.Tag = activeBtn == btnNavAyarlar ? "nav-active" : "nav";
            UiTheme.ApplyTheme(this);
        }

        private Kullanici SeciliMusteri()
        {
            if (dgvMusteriler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen listeden bir müşteri seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }
            int id = Convert.ToInt32(dgvMusteriler.CurrentRow.Cells["Id"].Value);
            return _musteriler.FirstOrDefault(x => x.Id == id);
        }

        private void MusterileriYukle()
        {
            _musteriler = DbHelper.TumKullanicilariGetir("Musteri", txtArama?.Text);
            dgvMusteriler.DataSource = _musteriler.Select(x => new
            {
                x.Id,
                TC = x.TCKimlik,
                x.AdSoyad,
                x.Telefon,
                x.HesapNo,
                Bakiye = x.Bakiye.ToString("N2") + " ₺",
                x.Durum,
                HataliGiris = x.HataliGirisSayisi
            }).ToList();
        }

        private void IslemleriYukle()
        {
            var list = DbHelper.TumIslemleriGetir();
            dgvIslemler.DataSource = list.Select(x => new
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

        private void DurumDegistir(string yeniDurum)
        {
            var m = SeciliMusteri();
            if (m == null) return;
            DbHelper.DurumGuncelle(m.Id, yeniDurum);
            MusterileriYukle();
            MessageBox.Show($"{m.AdSoyad} hesabının durumu '{yeniDurum}' olarak güncellendi.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnBlokeKaldir_Click(object sender, EventArgs e)
        {
            var m = SeciliMusteri();
            if (m == null) return;
            if (txtYeniSifre.Text.Length < 4)
            {
                MessageBox.Show("Yeni şifre en az 4 karakter olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DbHelper.BlokeKaldirVeSifreSifirla(m.Id, txtYeniSifre.Text);
            MusterileriYukle();
            MessageBox.Show($"{m.AdSoyad} hesabının blokesi kaldırıldı, hatalı giriş sayacı sıfırlandı ve şifresi güncellendi.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void GiseIslem(bool yatir)
        {
            var m = SeciliMusteri();
            if (m == null) return;
            try
            {
                if (yatir)
                    DbHelper.ParaYatir(m.Id, nudGiseTutar.Value, txtGiseAciklama.Text);
                else
                    DbHelper.ParaCek(m.Id, nudGiseTutar.Value, txtGiseAciklama.Text);

                nudGiseTutar.Value = 0;
                MusterileriYukle();
                IslemleriYukle();
                MessageBox.Show("Gişe işlemi başarıyla tamamlandı.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "TIB BANK - Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
