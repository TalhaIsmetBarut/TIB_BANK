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
        private List<HesapTalebiDto> _talepler = new List<HesapTalebiDto>();
        private int _seciliId = -1;
        private BankaIstatistik _sonIstatistik = new BankaIstatistik();
        private ComboBox cmbLogEylem;
        private ComboBox cmbLogDonem;
        private TextBox txtLogAra;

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
            cmbLogRol.Items.AddRange(new object[] { "Tümü", "Yonetici", "Personel", "Musteri" });
            cmbLogRol.SelectedIndex = 0;
            LogFiltreleriniKur();
            cmbEditRol.Items.AddRange(new object[] { "Musteri", "Personel", "Yonetici" });
            cmbEditDurum.Items.AddRange(new object[] { "Aktif", "OnayBekliyor", "Blokeli", "Pasif" });

            cmbRolFiltre.SelectedIndexChanged += (s, e) => KullanicilariYukle();
            txtArama.TextChanged += (s, e) => KullanicilariYukle();
            dgvKullanicilar.SelectionChanged += DgvKullanicilar_SelectionChanged;

            UiTheme.ThemeChanged += OnThemeChanged;
            UstMenuTasarimiUygula();
            pnlStats.Height = 76;
            pnlStats.Cursor = Cursors.Hand;
            lblOzetKart.Visible = false;
            pnlStats.Paint += PnlStats_Paint;
            pnlStats.MouseClick += PnlStats_MouseClick;
            Resize += (s, e) => { LayoutResponsive(); pnlStats.Invalidate(); };
            LayoutResponsive();
            FormClosed += (s, e) => UiTheme.ThemeChanged -= OnThemeChanged;
            ShowSection(pnlUsers, btnNavUsers);

            if (!DesignMode) TumunuYenile();
        }

        private void OnThemeChanged()
        {
            UiTheme.ApplyTheme(this);
            pnlStats.Invalidate();
        }

        private void UstMenuTasarimiUygula()
        {
            pnlSidebar.Dock = DockStyle.Top;
            pnlSidebar.Height = 64;
            lblBrand.Location = new System.Drawing.Point(20, 14);
            lblBrand.Font = new System.Drawing.Font("Segoe UI", 16f, System.Drawing.FontStyle.Bold);
            lblRole.Visible = false;
            btnNavTx.Visible = false;

            Button[] navs = { btnNavUsers, btnNavTalepler, btnNavLoglar, btnNavYeniPer, btnNavGenelRapor, btnNavAyarlar };
            string[] texts = { "Kullanıcılar", "Talepler", "Loglar", "+ Personel", "İşlemler & Rapor", "Ayarlar" };
            int x = 160;
            for (int i = 0; i < navs.Length; i++)
            {
                navs[i].Text = texts[i];
                navs[i].Location = new System.Drawing.Point(x, 14);
                navs[i].Size = new System.Drawing.Size(124, 36);
                x += 132;
            }

            pnlSideBottom.Dock = DockStyle.Right;
            pnlSideBottom.Width = 112;
            pnlSideBottom.Padding = new Padding(8, 14, 16, 14);
            btnGeri.Text = "Çıkış";
        }

        private void PnlStats_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            var items = new[]
            {
                ("Müşteri", _sonIstatistik.ToplamMusteri.ToString(), UiTheme.Accent),
                ("Personel", _sonIstatistik.ToplamPersonel.ToString(), UiTheme.AccentGold),
                ("Onay Bekleyen", _sonIstatistik.OnayBekleyen.ToString(), UiTheme.Warning),
                ("Blokeli", _sonIstatistik.BlokeliHesap.ToString(), UiTheme.Danger),
                ("Toplam Mevduat", $"{_sonIstatistik.ToplamMevduat:N2} ₺", UiTheme.Success)
            };

            int gap = 10;
            int totalW = pnlStats.ClientSize.Width - 16;
            int cardW = System.Math.Max(110, (totalW - gap * (items.Length - 1)) / items.Length);
            int cardH = pnlStats.ClientSize.Height - 12;

            using (var fLbl = new System.Drawing.Font("Segoe UI", 8.5f))
            using (var fVal = new System.Drawing.Font("Segoe UI", 12.5f, System.Drawing.FontStyle.Bold))
            using (var bCard = new System.Drawing.SolidBrush(UiTheme.BgPrimary))
            using (var bMuted = new System.Drawing.SolidBrush(UiTheme.TextMuted))
            using (var bText = new System.Drawing.SolidBrush(UiTheme.TextPrimary))
            {
                for (int i = 0; i < items.Length; i++)
                {
                    int x = 8 + i * (cardW + gap);
                    var rect = new System.Drawing.Rectangle(x, 6, cardW, cardH);
                    using (var path = VisualEffects.GetRoundedRect(rect, 8))
                    {
                        g.FillPath(bCard, path);
                    }
                    using (var bAccent = new System.Drawing.SolidBrush(items[i].Item3))
                    {
                        g.FillRectangle(bAccent, x, 12, 4, cardH - 12);
                    }
                    g.DrawString(items[i].Item1, fLbl, bMuted, x + 12, 12);
                    g.DrawString(items[i].Item2, fVal, bText, x + 12, 32);
                }
            }
        }

        private void LayoutResponsive()
        {
            int w = grpEdit.ClientSize.Width;
            if (w < 600) return;
            btnSil.Left = w - btnSil.Width - 16;
            btnKaydet.Left = btnSil.Left - btnKaydet.Width - 12;
            btnBlokeAc.Left = btnKaydet.Left;
        }

        private void btnNavUsers_Click(object sender, EventArgs e) => ShowSection(pnlUsers, btnNavUsers);
        private void btnNavTx_Click(object sender, EventArgs e) { TumunuYenile(); ShowSection(pnlTx, btnNavTx); }
        private void btnNavTalepler_Click(object sender, EventArgs e) { TalepleriYukle(); ShowSection(pnlTalepler, btnNavTalepler); }
        private void btnNavLoglar_Click(object sender, EventArgs e) { LoglariYukle(); ShowSection(pnlLoglar, btnNavLoglar); }
        private void btnTalepOnayla_Click(object sender, EventArgs e) => TalepDurumDegistir("Onaylandi");
        private void btnTalepReddet_Click(object sender, EventArgs e) => TalepDurumDegistir("Reddedildi");
        private void dgvTalepler_SelectionChanged(object sender, EventArgs e) => TalepDetayGuncelle();
        private void cmbLogRol_SelectedIndexChanged(object sender, EventArgs e) => LoglariYukle();
        private void btnLogYenile_Click(object sender, EventArgs e) => LoglariYukle();
        private void btnNavYeniPer_Click(object sender, EventArgs e)
        {
            OpenEmbedded(
                new FrmKayit(true, true, () => { TumunuYenile(); ShowSection(pnlUsers, btnNavUsers); }, "Personel"),
                btnNavYeniPer);
        }
        private void btnNavGenelRapor_Click(object sender, EventArgs e) => OpenEmbedded(new FrmRapor(null, true, () => ShowSection(pnlUsers, btnNavUsers)), btnNavGenelRapor);
        private void btnNavAyarlar_Click(object sender, EventArgs e) => OpenEmbedded(new FrmAyarlar(true, () => ShowSection(pnlUsers, btnNavUsers)), btnNavAyarlar);
        private void btnGeri_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Yönetici panelinden çıkış yapmak istediğinize emin misiniz?", "TIB BANK - Çıkış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Close();
        }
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
            pnlTalepler.Visible = active == pnlTalepler;
            pnlLoglar.Visible = active == pnlLoglar;
            pnlEmbedded.Visible = active == pnlEmbedded;

            btnNavUsers.Tag = activeBtn == btnNavUsers ? "nav-active" : "nav";
            btnNavTx.Tag = activeBtn == btnNavTx ? "nav-active" : "nav";
            btnNavTalepler.Tag = activeBtn == btnNavTalepler ? "nav-active" : "nav";
            btnNavLoglar.Tag = activeBtn == btnNavLoglar ? "nav-active" : "nav";
            btnNavYeniPer.Tag = activeBtn == btnNavYeniPer ? "nav-active" : "nav";
            btnNavGenelRapor.Tag = activeBtn == btnNavGenelRapor ? "nav-active" : "nav";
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

        private void TalepDetayGuncelle()
        {
            if (dgvTalepler.CurrentRow == null) return;
            int idx = dgvTalepler.CurrentRow.Index;
            if (idx < 0 || idx >= _talepler.Count) return;
            var u = DbHelper.GetirKullaniciById(_talepler[idx].KullaniciId);
            if (u == null) return;
            var har = DbHelper.HesapHareketleriGetir(u.HesapNo);
            var aylik = har.Where(h => h.Tarih >= DateTime.Now.AddDays(-30)).ToList();
            lblTalepDetay.Text =
                $"Müşteri: {u.AdSoyad}  |  TC: {u.TCKimlik}  |  Telefon: {u.Telefon}  |  Hesap: {u.HesapNo}\n" +
                $"Güncel Bakiye: {u.Bakiye:N2} ₺  |  Durum: {u.Durum}  |  Toplam İşlem: {har.Count} adet\n" +
                $"Son 30 Gün Hacmi: {aylik.Sum(h => h.Tutar):N2} ₺ ({aylik.Count} işlem)";
        }

        private void TalepDurumDegistir(string yeniDurum)
        {
            if (dgvTalepler.CurrentRow == null) return;
            int talepId = Convert.ToInt32(dgvTalepler.CurrentRow.Cells["TalepNo"].Value);
            DbHelper.HesapTalebiDurumGuncelle(talepId, yeniDurum);
            DbHelper.LogEkle(_yonetici?.AdSoyad ?? "Yönetici", "Yonetici", "Talep Güncelleme", $"Talep #{talepId} -> {yeniDurum}");
            TalepleriYukle();
        }

        private void LogFiltreleriniKur()
        {
            pnlLogTop.Height = 96;
            lblLogOzet.Location = new System.Drawing.Point(14, 12);

            var lRol = new Label { Text = "Rol:", Location = new System.Drawing.Point(14, 55), AutoSize = true };
            cmbLogRol.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            cmbLogRol.Location = new System.Drawing.Point(44, 51);
            cmbLogRol.Width = 105;

            var lEylem = new Label { Text = "Eylem:", Location = new System.Drawing.Point(158, 55), AutoSize = true };
            cmbLogEylem = new ComboBox
            {
                Location = new System.Drawing.Point(205, 51),
                Width = 145,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbLogEylem.Items.AddRange(new object[]
            {
                "Tümü", "Sisteme Giriş", "Para Yatırma", "Para Çekme", "Havale / EFT",
                "Fatura Ödeme", "Gişe Yatırma", "Gişe Çekme", "Hesap Durumu",
                "Bloke Kaldırma", "Hesap Talebi", "Yeni Kart Talebi",
                "Talep Güncelleme", "Kullanıcı Güncelleme", "Şifre Değişikliği"
            });
            cmbLogEylem.SelectedIndex = 0;
            cmbLogEylem.SelectedIndexChanged += (s, e) => LoglariYukle();

            var lDonem = new Label { Text = "Dönem:", Location = new System.Drawing.Point(358, 55), AutoSize = true };
            cmbLogDonem = new ComboBox
            {
                Location = new System.Drawing.Point(412, 51),
                Width = 115,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbLogDonem.Items.AddRange(new object[] { "Bugün", "Son 7 Gün", "Son 30 Gün", "Tüm Zamanlar" });
            cmbLogDonem.SelectedIndex = 3;
            cmbLogDonem.SelectedIndexChanged += (s, e) => LoglariYukle();

            var lAra = new Label { Text = "İsim / Detay Ara:", Location = new System.Drawing.Point(536, 55), AutoSize = true };
            txtLogAra = new TextBox
            {
                Location = new System.Drawing.Point(640, 51),
                Width = 165
            };
            txtLogAra.TextChanged += (s, e) => LoglariYukle();

            btnLogYenile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLogYenile.Location = new System.Drawing.Point(pnlLogTop.Width - 108, 47);

            pnlLogTop.Controls.AddRange(new Control[] { lRol, lEylem, cmbLogEylem, lDonem, cmbLogDonem, lAra, txtLogAra });
        }

        private void LoglariYukle()
        {
            string rol = cmbLogRol?.SelectedItem?.ToString() ?? "Tümü";
            string eylem = cmbLogEylem?.SelectedItem?.ToString() ?? "Tümü";
            int donemIdx = cmbLogDonem?.SelectedIndex ?? 3;
            string ara = txtLogAra?.Text.Trim() ?? "";

            var loglar = DbHelper.LoglariGetir(rol);
            if (eylem != "Tümü")
                loglar = loglar.Where(x => x.Eylem == eylem).ToList();
            if (donemIdx == 0)
                loglar = loglar.Where(x => x.Tarih.Date == DateTime.Today).ToList();
            else if (donemIdx == 1)
                loglar = loglar.Where(x => x.Tarih >= DateTime.Now.AddDays(-7)).ToList();
            else if (donemIdx == 2)
                loglar = loglar.Where(x => x.Tarih >= DateTime.Now.AddDays(-30)).ToList();
            if (!string.IsNullOrEmpty(ara))
                loglar = loglar.Where(x =>
                    x.YapanKisi.IndexOf(ara, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    x.Detay.IndexOf(ara, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    x.Eylem.IndexOf(ara, StringComparison.OrdinalIgnoreCase) >= 0).ToList();

            var bugunTx = DbHelper.TumIslemleriGetir().Where(t => t.Tarih.Date == DateTime.Today).ToList();
            lblLogOzet.Text = $"Bugünkü İşlem: {bugunTx.Count} adet  |  Bugünkü Hacim: {bugunTx.Sum(t => t.Tutar):N2} ₺  |  Listelenen Aktivite: {loglar.Count}";

            dgvLoglar.DataSource = loglar.Select(x => new
            {
                Tarih = x.Tarih.ToString("dd.MM.yyyy HH:mm:ss"),
                Yapan = x.YapanKisi,
                x.Rol,
                x.Eylem,
                x.Detay
            }).ToList();
        }

        private void TumunuYenile()
        {
            _sonIstatistik = DbHelper.BankaOzetIstatistikleri();
            pnlStats.Invalidate();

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

        private void PnlStats_MouseClick(object sender, MouseEventArgs e)
        {
            int gap = 10;
            int totalW = pnlStats.ClientSize.Width - 16;
            int cardW = System.Math.Max(110, (totalW - gap * 4) / 5);
            int idx = (e.X - 8) / (cardW + gap);
            if (idx < 0 || idx > 4) return;

            ShowSection(pnlUsers, btnNavUsers);
            txtArama.Clear();

            if (idx == 0)
            {
                cmbRolFiltre.SelectedItem = "Musteri";
                KullanicilariYukle();
            }
            else if (idx == 1)
            {
                cmbRolFiltre.SelectedItem = "Personel";
                KullanicilariYukle();
            }
            else if (idx == 2)
            {
                cmbRolFiltre.SelectedItem = "Tümü";
                KullanicilariYukle("OnayBekliyor");
            }
            else if (idx == 3)
            {
                cmbRolFiltre.SelectedItem = "Tümü";
                KullanicilariYukle("Blokeli");
            }
            else if (idx == 4)
            {
                cmbRolFiltre.SelectedItem = "Musteri";
                KullanicilariYukle(null, true);
            }
        }

        private void KullanicilariYukle(string durumFiltre = null, bool bakiyeyeGoreSirala = false)
        {
            string rol = cmbRolFiltre?.SelectedItem?.ToString() ?? "Tümü";
            _kullanicilar = DbHelper.TumKullanicilariGetir(rol, txtArama?.Text);
            if (!string.IsNullOrEmpty(durumFiltre))
                _kullanicilar = _kullanicilar.Where(x => x.Durum == durumFiltre).ToList();
            if (bakiyeyeGoreSirala)
                _kullanicilar = _kullanicilar.OrderByDescending(x => x.Bakiye).ToList();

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
            DbHelper.LogEkle(_yonetici?.AdSoyad ?? "Yönetici", "Yonetici", "Kullanıcı Güncelleme", $"{u.AdSoyad} ({u.HesapNo}) bilgileri güncellendi. Bakiye: {u.Bakiye:N2} ₺");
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
