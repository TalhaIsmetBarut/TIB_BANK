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
        private List<HesapTalebiDto> _talepler = new List<HesapTalebiDto>();
        private Kullanici _sorgulananMusteri;
        private TextBox txtAraTc;
        private TextBox txtAraHesapNo;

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
            UstMenuTasarimiUygula();
            AramaBariniAyir();
            Resize += (s, e) => LayoutResponsive();
            LayoutResponsive();
            FormClosed += (s, e) => UiTheme.ThemeChanged -= OnThemeChanged;
            ShowSection(pnlMusteriler, btnNavMusteri);

            if (!DesignMode)
            {
                MusterileriYukle();
            }
        }

        private void OnThemeChanged() => UiTheme.ApplyTheme(this);

        private void UstMenuTasarimiUygula()
        {
            pnlSidebar.Dock = DockStyle.Top;
            pnlSidebar.Height = 64;
            lblBrand.Location = new System.Drawing.Point(20, 14);
            lblBrand.Font = new System.Drawing.Font("Segoe UI", 16f, System.Drawing.FontStyle.Bold);
            lblRole.Visible = false;

            Button[] navs = { btnNavMusteri, btnNavIslem, btnNavTalepler, btnNavYeniHesap, btnNavRapor, btnNavAyarlar };
            string[] texts = { "Müşteri & Gişe", "İşlemler", "Talepler", "+ Yeni Müşteri", "Rapor / PDF", "Ayarlar" };
            int x = 160;
            for (int i = 0; i < navs.Length; i++)
            {
                navs[i].Text = texts[i];
                navs[i].Location = new System.Drawing.Point(x, 14);
                navs[i].Size = new System.Drawing.Size(118, 36);
                x += 124;
            }

            pnlSideBottom.Dock = DockStyle.Right;
            pnlSideBottom.Width = 116;
            pnlSideBottom.Padding = new Padding(8, 14, 16, 14);
            btnGeri.Text = "Çıkış";
        }

        private void LayoutResponsive()
        {
            int half = System.Math.Max(380, (pnlBottom.ClientSize.Width - 14) / 2);
            grpDurum.Width = half;
            txtGiseAciklama.Width = System.Math.Max(200, grpGise.ClientSize.Width - 116);
        }

        private void btnNavMusteri_Click(object sender, EventArgs e) => ShowSection(pnlMusteriler, btnNavMusteri);
        private void btnNavIslem_Click(object sender, EventArgs e)
        {
            dgvIslemler.DataSource = null;
            ShowSection(pnlIslemler, btnNavIslem);
            txtIslemSorgu.Focus();
        }

        private void btnIslemSorgula_Click(object sender, EventArgs e)
        {
            string tc = txtIslemSorgu.Text.Trim();
            string hesapNo = txtIslemHesap.Text.Trim();

            if (!string.IsNullOrEmpty(tc) && (tc.Length != 11 || !tc.All(char.IsDigit)))
            {
                MessageBox.Show("TC Kimlik Numarası 11 haneli rakamlardan oluşmalıdır.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string sorgu = !string.IsNullOrEmpty(tc) ? tc : hesapNo;
            var m = DbHelper.GetirKullaniciByTcVeyaHesapNo(sorgu);
            if (m == null || m.Rol != "Musteri")
            {
                _sorgulananMusteri = null;
                dgvIslemler.DataSource = null;
                MessageBox.Show("Girilen bilgilerle eşleşen müşteri bulunamadı.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _sorgulananMusteri = m;
            IslemleriYukle(m);
        }

        private void btnIslemRapor_Click(object sender, EventArgs e)
        {
            if (_sorgulananMusteri == null)
            {
                MessageBox.Show("Önce TC Kimlik No veya Hesap No ile bir müşteri sorgulayınız.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            OpenEmbedded(new FrmRapor(_sorgulananMusteri, true, () => ShowSection(pnlIslemler, btnNavIslem)), btnNavIslem);
        }
        private void btnNavTalepler_Click(object sender, EventArgs e) { TalepleriYukle(); ShowSection(pnlTalepler, btnNavTalepler); }
        private void btnTalepOnayla_Click(object sender, EventArgs e) => TalepDurumDegistir("Onaylandi");
        private void btnTalepReddet_Click(object sender, EventArgs e) => TalepDurumDegistir("Reddedildi");
        private void btnTalepYenile_Click(object sender, EventArgs e) => TalepleriYukle();
        private void btnNavYeniHesap_Click(object sender, EventArgs e) => OpenEmbedded(new FrmKayit(true, true, () => { MusterileriYukle(); ShowSection(pnlMusteriler, btnNavMusteri); }), btnNavYeniHesap);
        private void btnNavRapor_Click(object sender, EventArgs e)
        {
            if (_sorgulananMusteri != null)
            {
                OpenEmbedded(new FrmRapor(_sorgulananMusteri, true, () => ShowSection(pnlIslemler, btnNavIslem)), btnNavRapor);
                return;
            }
            using (var dlg = new Form())
            {
                dlg.Text = "TIB BANK - Müşteri Rapor Sorgula";
                dlg.Size = new System.Drawing.Size(400, 200);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.Font = new System.Drawing.Font("Segoe UI", 9.5f);

                var lbl = new Label { Text = "Rapor alınacak müşterinin TC Kimlik No veya Hesap No:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
                var txt = new TextBox { Location = new System.Drawing.Point(20, 50), Width = 344 };
                var btnIptal = new Button { Text = "İptal", Location = new System.Drawing.Point(154, 100), Size = new System.Drawing.Size(96, 36), DialogResult = DialogResult.Cancel };
                var btnAc = new Button { Text = "Raporu Aç", Location = new System.Drawing.Point(258, 100), Size = new System.Drawing.Size(106, 36), Tag = "primary", DialogResult = DialogResult.OK };

                dlg.Controls.AddRange(new Control[] { lbl, txt, btnIptal, btnAc });
                dlg.AcceptButton = btnAc;
                dlg.CancelButton = btnIptal;
                UiTheme.ApplyTheme(dlg);

                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                var m = DbHelper.GetirKullaniciByTcVeyaHesapNo(txt.Text);
                if (m == null || m.Rol != "Musteri")
                {
                    MessageBox.Show("Girilen TC Kimlik No veya Hesap No ile müşteri bulunamadı.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                OpenEmbedded(new FrmRapor(m, true, () => ShowSection(pnlMusteriler, btnNavMusteri)), btnNavRapor);
            }
        }
        private void btnNavAyarlar_Click(object sender, EventArgs e) => OpenEmbedded(new FrmAyarlar(true, () => ShowSection(pnlMusteriler, btnNavMusteri)), btnNavAyarlar);
        private void btnGeri_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Personel panelinden çıkış yapmak istediğinize emin misiniz?", "TIB BANK - Çıkış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Close();
        }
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
            pnlTalepler.Visible = active == pnlTalepler;
            pnlEmbedded.Visible = active == pnlEmbedded;

            btnNavMusteri.Tag = activeBtn == btnNavMusteri ? "nav-active" : "nav";
            btnNavIslem.Tag = activeBtn == btnNavIslem ? "nav-active" : "nav";
            btnNavTalepler.Tag = activeBtn == btnNavTalepler ? "nav-active" : "nav";
            btnNavYeniHesap.Tag = activeBtn == btnNavYeniHesap ? "nav-active" : "nav";
            btnNavRapor.Tag = activeBtn == btnNavRapor ? "nav-active" : "nav";
            btnNavAyarlar.Tag = activeBtn == btnNavAyarlar ? "nav-active" : "nav";
            UiTheme.ApplyTheme(this);
        }

        private void TalepleriYukle()
        {
            _talepler = DbHelper.TumHesapTalepleriniGetir();
            dgvTalepler.DataSource = _talepler.Select(x => new
            {
                TalepNo = x.Id,
                Tarih = x.Tarih.ToString("dd.MM.yyyy HH:mm"),
                Musteri = x.AdSoyad,
                TC = x.TCKimlik,
                x.HesapNo,
                x.HesapTuru,
                x.Durum
            }).ToList();
            TalepDetayGuncelle();
        }

        private void dgvTalepler_SelectionChanged(object sender, EventArgs e) => TalepDetayGuncelle();

        private void TalepDetayGuncelle()
        {
            if (dgvTalepler.CurrentRow == null)
            {
                lblTalepDetayIcerik.Text = "Detayları görmek için yukarıdan bir talep seçiniz.";
                return;
            }
            int idx = dgvTalepler.CurrentRow.Index;
            if (idx < 0 || idx >= _talepler.Count) return;

            var talep = _talepler[idx];
            var u = DbHelper.GetirKullaniciById(talep.KullaniciId);
            if (u == null) return;

            var hareketler = DbHelper.HesapHareketleriGetir(u.HesapNo);
            DateTime otuzGun = DateTime.Now.AddDays(-30);
            var aylik = hareketler.Where(h => h.Tarih >= otuzGun).ToList();
            decimal aylikHacim = aylik.Sum(h => h.Tutar);
            decimal aylikGelen = aylik.Where(h => h.IslemTuru == "Para Yatırma" || (h.IslemTuru == "Havale/EFT" && h.AliciHesapNo == u.HesapNo)).Sum(h => h.Tutar);
            decimal aylikGiden = aylik.Where(h => h.IslemTuru == "Para Çekme" || (h.IslemTuru == "Havale/EFT" && h.GonderenHesapNo == u.HesapNo)).Sum(h => h.Tutar);

            lblTalepDetayIcerik.Text =
                $"Müşteri: {u.AdSoyad}   |   TC: {u.TCKimlik}   |   Telefon: {u.Telefon}\n" +
                $"Hesap No: {u.HesapNo}   |   IBAN: {u.IBAN}   |   Durum: {u.Durum}\n" +
                $"Güncel Bakiye: {u.Bakiye:N2} ₺   |   Toplam İşlem: {hareketler.Count} adet\n" +
                $"Son 30 Gün Hacmi: {aylikHacim:N2} ₺ ({aylik.Count} işlem)   |   Gelen: +{aylikGelen:N2} ₺   |   Giden: -{aylikGiden:N2} ₺";
        }

        private void btnTalepGecmis_Click(object sender, EventArgs e)
        {
            if (dgvTalepler.CurrentRow == null) return;
            int idx = dgvTalepler.CurrentRow.Index;
            if (idx < 0 || idx >= _talepler.Count) return;
            var u = DbHelper.GetirKullaniciById(_talepler[idx].KullaniciId);
            if (u == null) return;
            OpenEmbedded(new FrmRapor(u, true, () => ShowSection(pnlTalepler, btnNavTalepler)), btnNavTalepler);
        }

        private void TalepDurumDegistir(string yeniDurum)
        {
            if (dgvTalepler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen listeden bir talep seçiniz.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int talepId = Convert.ToInt32(dgvTalepler.CurrentRow.Cells["TalepNo"].Value);
            DbHelper.HesapTalebiDurumGuncelle(talepId, yeniDurum);
            DbHelper.LogEkle(_personel?.AdSoyad ?? "Personel", "Personel", "Talep Güncelleme", $"Talep #{talepId} -> {yeniDurum}");
            TalepleriYukle();
            MessageBox.Show($"Talep #{talepId} '{yeniDurum}' olarak güncellendi.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void AramaBariniAyir()
        {
            lblAra.Text = "TC (11 Hane):";
            lblAra.Location = new System.Drawing.Point(14, 17);

            txtAraTc = new TextBox
            {
                Location = new System.Drawing.Point(108, 14),
                Width = 135,
                MaxLength = 11,
                Font = new System.Drawing.Font("Segoe UI", 10f)
            };
            txtAraTc.TextChanged += (s, e) => MusterileriYukle();

            var lAd = new Label { Text = "Ad / Soyad:", Location = new System.Drawing.Point(256, 17), AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold) };
            txtArama.Location = new System.Drawing.Point(342, 14);
            txtArama.Width = 165;

            var lHesap = new Label { Text = "Hesap No:", Location = new System.Drawing.Point(520, 17), AutoSize = true, Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold) };
            txtAraHesapNo = new TextBox
            {
                Location = new System.Drawing.Point(598, 14),
                Width = 135,
                MaxLength = 16,
                Font = new System.Drawing.Font("Segoe UI", 10f)
            };
            txtAraHesapNo.TextChanged += (s, e) => MusterileriYukle();

            btnYenile.Location = new System.Drawing.Point(748, 12);

            pnlTop.Controls.AddRange(new Control[] { txtAraTc, lAd, lHesap, txtAraHesapNo });
        }

        private void MusterileriYukle()
        {
            string tc = txtAraTc?.Text.Trim() ?? "";
            string ad = txtArama?.Text.Trim() ?? "";
            string hNo = txtAraHesapNo?.Text.Trim() ?? "";

            _musteriler = DbHelper.TumKullanicilariGetir("Musteri");
            if (!string.IsNullOrEmpty(tc))
                _musteriler = _musteriler.Where(x => x.TCKimlik.Contains(tc)).ToList();
            if (!string.IsNullOrEmpty(ad))
                _musteriler = _musteriler.Where(x =>
                    x.AdSoyad.IndexOf(ad, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    x.Ad.IndexOf(ad, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    x.Soyad.IndexOf(ad, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            if (!string.IsNullOrEmpty(hNo))
                _musteriler = _musteriler.Where(x => x.HesapNo.IndexOf(hNo, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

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

        private void IslemleriYukle(Kullanici musteri = null)
        {
            if (musteri == null)
            {
                dgvIslemler.DataSource = null;
                return;
            }
            var list = DbHelper.HesapHareketleriGetir(musteri.HesapNo);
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
            DbHelper.LogEkle(_personel?.AdSoyad ?? "Personel", "Personel", "Hesap Durumu", $"{m.AdSoyad} ({m.HesapNo}) -> {yeniDurum}");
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
            DbHelper.LogEkle(_personel?.AdSoyad ?? "Personel", "Personel", "Bloke Kaldırma", $"{m.AdSoyad} ({m.HesapNo}) blokesi kaldırıldı ve şifresi sıfırlandı.");
            MusterileriYukle();
            MessageBox.Show($"{m.AdSoyad} hesabının blokesi kaldırıldı, hatalı giriş sayacı sıfırlandı ve şifresi güncellendi.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void GiseIslem(bool yatir)
        {
            var m = SeciliMusteri();
            if (m == null) return;
            try
            {
                decimal t = nudGiseTutar.Value;
                if (yatir)
                    DbHelper.ParaYatir(m.Id, t, txtGiseAciklama.Text);
                else
                    DbHelper.ParaCek(m.Id, t, txtGiseAciklama.Text);

                DbHelper.LogEkle(_personel?.AdSoyad ?? "Personel", "Personel", yatir ? "Gişe Yatırma" : "Gişe Çekme", $"{m.AdSoyad} ({m.HesapNo}) hesabında {t:N2} ₺ gişe işlemi.");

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
