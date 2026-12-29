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
        private readonly Timer _bakiyeTimer = new Timer { Interval = 3000 };
        private System.Collections.Generic.List<Kullanici> _kayitliAlicilar = new System.Collections.Generic.List<Kullanici>();
        private System.Collections.Generic.List<Islem> _guncelHareketler = new System.Collections.Generic.List<Islem>();
        private System.Collections.Generic.Dictionary<string, string> _adMap = new System.Collections.Generic.Dictionary<string, string>();
        private bool _kartDonduruldu = false;
        private bool _kartBilgiAcik = false;
        private Label lblKartTalepDurum;
        private Label lblKomisyonBilgi;

        public FrmMusteriPanel() : this(null) { }

        public FrmMusteriPanel(Kullanici kullanici)
        {
            _kullanici = kullanici;
            InitializeComponent();

            cmbHareketFiltre.Items.AddRange(new object[] { "Tümü", "Para Yatırma", "Para Çekme", "Havale/EFT", "Fatura Ödeme", "Komisyon" });
            cmbHareketFiltre.SelectedIndex = 0;

            cmbHareketFiltre.SelectedIndexChanged += (s, e) => HareketleriYukle();
            dgvHareketler.CellDoubleClick += DgvHareketler_CellDoubleClick;

            UiTheme.ThemeChanged += OnThemeChanged;
            pnlCard.Height = 132;
            lblBakiyeBaslik.Visible = false;
            lblBakiye.Visible = false;
            pnlCard.Paint += (s, e) =>
            {
                if (_kullanici == null) return;
                int cardW = 290;
                int cardH = 112;
                var rect = new System.Drawing.Rectangle(System.Math.Max(360, pnlCard.ClientSize.Width - cardW - 14), 10, cardW, cardH);
                VisualEffects.DrawVirtualBankCard(e.Graphics, rect, _kullanici.AdSoyad, _kullanici.HesapNo, _kullanici.Bakiye);
            };
            pnlKartCanvas.Paint += PnlKartCanvas_Paint;
            UstMenuTasarimiUygula();
            EkstraMusteriKontrolleriEkle();
            Resize += (s, e) => { LayoutResponsive(); pnlCard.Invalidate(); };
            LayoutResponsive();
            Activated += (s, e) => { if (!DesignMode && _kullanici != null) BakiyeKontrolEt(); };
            _bakiyeTimer.Tick += (s, e) => BakiyeKontrolEt();
            FormClosed += (s, e) =>
            {
                _bakiyeTimer.Stop();
                _bakiyeTimer.Dispose();
                UiTheme.ThemeChanged -= OnThemeChanged;
            };
            ShowSection(pnlYatirCek, btnNavYatirCek);

            if (_kullanici != null)
            {
                Text = $"TIB BANK - Müşteri Paneli ({_kullanici.AdSoyad})";
                VerileriYenile();
                _bakiyeTimer.Start();
            }
        }

        private void BakiyeKontrolEt()
        {
            if (_kullanici == null) return;
            try
            {
                var guncel = DbHelper.GetirKullaniciById(_kullanici.Id);
                if (guncel != null && guncel.Bakiye != _kullanici.Bakiye)
                {
                    _kullanici = guncel;
                    lblBakiye.Text = $"{_kullanici.Bakiye:N2} ₺";
                    pnlCard.Invalidate();
                    HareketleriYukle();
                }
            }
            catch { }
        }

        private void UstMenuTasarimiUygula()
        {
            pnlSidebar.Dock = DockStyle.Top;
            pnlSidebar.Height = 64;
            lblBrand.Location = new System.Drawing.Point(20, 14);
            lblBrand.Font = new System.Drawing.Font("Segoe UI", 16f, System.Drawing.FontStyle.Bold);
            lblRole.Visible = false;

            Button[] navs = { btnNavYatirCek, btnNavHavale, btnNavHareket, btnNavKartlar, btnNavRapor, btnNavAyarlar };
            string[] texts = { "Yatır / Çek", "Havale / EFT", "Hareketler", "Kartlarım", "Rapor / PDF", "Ayarlar" };
            int x = 160;
            for (int i = 0; i < navs.Length; i++)
            {
                navs[i].Text = texts[i];
                navs[i].Location = new System.Drawing.Point(x, 14);
                navs[i].Size = new System.Drawing.Size(112, 36);
                x += 118;
            }

            pnlSideBottom.Dock = DockStyle.Right;
            pnlSideBottom.Width = 116;
            pnlSideBottom.Padding = new Padding(8, 14, 16, 14);
            btnGeriCikis.Text = "Çıkış";
        }

        private void EkstraMusteriKontrolleriEkle()
        {
            int[] tutarlar = { 100, 500, 1000, 5000 };
            for (int i = 0; i < tutarlar.Length; i++)
            {
                int val = tutarlar[i];
                var b = new Button
                {
                    Text = $"+{val:N0} ₺",
                    Location = new System.Drawing.Point(160 + i * 92, 272),
                    Size = new System.Drawing.Size(84, 30),
                    Font = new System.Drawing.Font("Segoe UI Semibold", 8.5f)
                };
                b.Click += (s, e) => nudTutarIslem.Value = System.Math.Min(nudTutarIslem.Maximum, nudTutarIslem.Value + val);
                pnlYatirCek.Controls.Add(b);
            }

            var btnFatura = new Button
            {
                Text = "⚡ Fatura Öde",
                Location = new System.Drawing.Point(532, 220),
                Size = new System.Drawing.Size(165, 44),
                Tag = "primary",
                Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold)
            };
            btnFatura.Click += BtnFaturaOde_Click;
            pnlYatirCek.Controls.Add(btnFatura);
            lblTalepBilgi.Top = 314;

            var btnSifreDegistir = new Button
            {
                Text = "🔑 Şifre Değiştir",
                Location = new System.Drawing.Point(436, 260),
                Size = new System.Drawing.Size(185, 40),
                Tag = "gold",
                Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold)
            };
            btnSifreDegistir.Click += BtnSifreDegistir_Click;
            pnlKartlarim.Controls.Add(btnSifreDegistir);

            var btnYeniKartTalep = new Button
            {
                Text = "+ Yeni Kart Talebi",
                Location = new System.Drawing.Point(224, 300),
                Size = new System.Drawing.Size(190, 38),
                Tag = "success",
                Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold)
            };
            btnYeniKartTalep.Click += BtnYeniKartTalep_Click;
            pnlKartlarim.Controls.Add(btnYeniKartTalep);

            lblKartTalepDurum = new Label
            {
                Location = new System.Drawing.Point(24, 352),
                Size = new System.Drawing.Size(640, 68),
                Font = new System.Drawing.Font("Segoe UI Semibold", 9.5f),
                Tag = "accent",
                Text = ""
            };
            pnlKartlarim.Controls.Add(lblKartTalepDurum);

            lblKomisyonBilgi = new Label
            {
                Location = new System.Drawing.Point(185, 342),
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI Semibold", 9f),
                Tag = "muted",
                Text = "İşlem Ücreti (Komisyon): 0,00 ₺  |  Toplam Kesinti: 0,00 ₺"
            };
            pnlHavale.Controls.Add(lblKomisyonBilgi);
            nudHavaleTutar.ValueChanged += (s, e) =>
            {
                decimal t = nudHavaleTutar.Value;
                decimal k = DbHelper.KomisyonHesapla(t);
                lblKomisyonBilgi.Text = $"İşlem Ücreti (Komisyon): {k:N2} ₺  |  Toplam Kesinti: {(t + k):N2} ₺";
            };
        }

        private void KartTalepleriniYukle()
        {
            if (_kullanici == null || lblKartTalepDurum == null) return;
            var kartTalepleri = DbHelper.HesapTalepleriniGetir(_kullanici.Id)
                .Where(t => t.StartsWith("Kart Talebi:"))
                .Take(3)
                .Select(t =>
                {
                    string temiz = t.Replace("Kart Talebi: ", "");
                    if (temiz.Contains("Onaylandi")) return "✅ " + temiz.Replace("Onaylandi", "Onaylandı — Kartınız Aktif");
                    if (temiz.Contains("Reddedildi")) return "❌ " + temiz.Replace("Reddedildi", "Reddedildi");
                    return "⏳ " + temiz.Replace("OnayBekliyor", "İşlem Bekleniyor (Personel/Yönetici Onayında)");
                })
                .ToList();

            lblKartTalepDurum.Text = kartTalepleri.Count == 0
                ? ""
                : "Kart Başvuru Durumlarınız:\n" + string.Join("\n", kartTalepleri);
        }

        private void BtnYeniKartTalep_Click(object sender, EventArgs e)
        {
            if (_kullanici == null) return;
            using (var dlg = new Form())
            {
                dlg.Text = "TIB BANK - Yeni Kart Talebi";
                dlg.Size = new System.Drawing.Size(390, 210);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.Font = new System.Drawing.Font("Segoe UI", 9.5f);

                var lbl = new Label { Text = "Talep etmek istediğiniz kart türünü seçiniz:", Location = new System.Drawing.Point(20, 22), AutoSize = true };
                var cmb = new ComboBox { Location = new System.Drawing.Point(20, 52), Width = 334, DropDownStyle = ComboBoxStyle.DropDownList };
                cmb.Items.AddRange(new object[]
                {
                    "TIB BANK Banka Kartı (Debit)",
                    "TIB BANK Kredi Kartı (Gold)",
                    "TIB BANK Sanal Kart",
                    "TIB BANK Platinum Kart"
                });
                cmb.SelectedIndex = 0;

                var btnIptal = new Button { Text = "İptal", Location = new System.Drawing.Point(150, 108), Size = new System.Drawing.Size(96, 36), DialogResult = DialogResult.Cancel };
                var btnGonderTalep = new Button { Text = "Talep Gönder", Location = new System.Drawing.Point(254, 108), Size = new System.Drawing.Size(100, 36), Tag = "success", DialogResult = DialogResult.OK };

                dlg.Controls.AddRange(new Control[] { lbl, cmb, btnIptal, btnGonderTalep });
                dlg.AcceptButton = btnGonderTalep;
                dlg.CancelButton = btnIptal;
                UiTheme.ApplyTheme(dlg);

                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                string kartTur = cmb.SelectedItem.ToString();
                DbHelper.HesapTalebiOlustur(_kullanici.Id, "Kart Talebi: " + kartTur);
                DbHelper.LogEkle(_kullanici.AdSoyad, "Musteri", "Yeni Kart Talebi", $"{_kullanici.HesapNo} için '{kartTur}' talep edildi.");
                KartTalepleriniYukle();
                MessageBox.Show($"'{kartTur}' talebiniz alındı! Banka Personeli veya Yönetici onayından sonra aktif edilecektir.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnFaturaOde_Click(object sender, EventArgs e)
        {
            if (_kullanici == null) return;
            using (var dlg = new Form())
            {
                dlg.Text = "TIB BANK - Fatura Ödeme";
                dlg.Size = new System.Drawing.Size(400, 290);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.Font = new System.Drawing.Font("Segoe UI", 9.5f);

                var lblK = new Label { Text = "Fatura Türü:", Location = new System.Drawing.Point(20, 20), AutoSize = true };
                var cmbK = new ComboBox { Location = new System.Drawing.Point(130, 16), Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbK.Items.AddRange(new object[] { "Elektrik Faturası", "Su Faturası", "Doğalgaz Faturası", "İnternet / Telefon" });
                cmbK.SelectedIndex = 0;

                var lblA = new Label { Text = "Abone No:", Location = new System.Drawing.Point(20, 64), AutoSize = true };
                var txtA = new TextBox { Location = new System.Drawing.Point(130, 60), Width = 230 };
                cmbK.SelectedIndexChanged += (s2, e2) =>
                {
                    txtA.Text = DbHelper.KayitliAboneGetir(_kullanici.Id, cmbK.SelectedItem.ToString());
                };
                txtA.Text = DbHelper.KayitliAboneGetir(_kullanici.Id, cmbK.SelectedItem.ToString());

                var lblT = new Label { Text = "Tutar (₺):", Location = new System.Drawing.Point(20, 108), AutoSize = true };
                var nudT = new NumericUpDown { Location = new System.Drawing.Point(130, 104), Width = 230, Maximum = 100000, DecimalPlaces = 2, ThousandsSeparator = true };

                var btnIptal = new Button { Text = "İptal", Location = new System.Drawing.Point(150, 175), Size = new System.Drawing.Size(96, 38), DialogResult = DialogResult.Cancel };
                var btnOde = new Button { Text = "Öde", Location = new System.Drawing.Point(256, 175), Size = new System.Drawing.Size(104, 38), Tag = "success", DialogResult = DialogResult.OK };

                dlg.Controls.AddRange(new Control[] { lblK, cmbK, lblA, txtA, lblT, nudT, btnIptal, btnOde });
                dlg.AcceptButton = btnOde;
                dlg.CancelButton = btnIptal;
                UiTheme.ApplyTheme(dlg);

                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                if (string.IsNullOrWhiteSpace(txtA.Text) || nudT.Value <= 0)
                {
                    MessageBox.Show("Lütfen abone numarası ve geçerli bir tutar giriniz.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                try
                {
                    string fTur = cmbK.SelectedItem.ToString();
                    string aboneNo = txtA.Text.Trim();
                    string aciklama = $"{fTur} (Abone: {aboneNo})";
                    DbHelper.FaturaOde(_kullanici.Id, nudT.Value, aciklama);
                    DbHelper.LogEkle(_kullanici.AdSoyad, "Musteri", "Fatura Ödeme", $"{aciklama} — {nudT.Value:N2} ₺ ödendi.");
                    VerileriYenile();

                    string mevcutKayit = DbHelper.KayitliAboneGetir(_kullanici.Id, fTur);
                    if (mevcutKayit != aboneNo)
                    {
                        var cvp = MessageBox.Show(
                            $"{aciklama} için {nudT.Value:N2} ₺ ödeme tamamlandı!\n\nBu abone numarasını ({aboneNo}) hızlı ödeme için kaydetmek ister misiniz?",
                            "TIB BANK - Abone Kaydet",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);
                        if (cvp == DialogResult.Yes)
                            DbHelper.KayitliAboneKaydet(_kullanici.Id, fTur, aboneNo);
                    }
                    else
                    {
                        MessageBox.Show($"{aciklama} için {nudT.Value:N2} ₺ ödeme tamamlandı!", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "TIB BANK - Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void BtnSifreDegistir_Click(object sender, EventArgs e)
        {
            if (_kullanici == null) return;
            using (var dlg = new Form())
            {
                dlg.Text = "TIB BANK - Şifre Değiştir";
                dlg.Size = new System.Drawing.Size(390, 270);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.Font = new System.Drawing.Font("Segoe UI", 9.5f);

                var l1 = new Label { Text = "Mevcut Şifre:", Location = new System.Drawing.Point(20, 24), AutoSize = true };
                var t1 = new TextBox { Location = new System.Drawing.Point(145, 20), Width = 205, UseSystemPasswordChar = true };
                var l2 = new Label { Text = "Yeni Şifre:", Location = new System.Drawing.Point(20, 68), AutoSize = true };
                var t2 = new TextBox { Location = new System.Drawing.Point(145, 64), Width = 205, UseSystemPasswordChar = true };
                var l3 = new Label { Text = "Yeni Şifre Tekrar:", Location = new System.Drawing.Point(20, 112), AutoSize = true };
                var t3 = new TextBox { Location = new System.Drawing.Point(145, 108), Width = 205, UseSystemPasswordChar = true };

                var btnIptal = new Button { Text = "İptal", Location = new System.Drawing.Point(145, 166), Size = new System.Drawing.Size(96, 36), DialogResult = DialogResult.Cancel };
                var btnKaydet = new Button { Text = "Güncelle", Location = new System.Drawing.Point(250, 166), Size = new System.Drawing.Size(100, 36), Tag = "primary", DialogResult = DialogResult.OK };

                dlg.Controls.AddRange(new Control[] { l1, t1, l2, t2, l3, t3, btnIptal, btnKaydet });
                dlg.AcceptButton = btnKaydet;
                dlg.CancelButton = btnIptal;
                UiTheme.ApplyTheme(dlg);

                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                if (t1.Text != _kullanici.Sifre)
                {
                    MessageBox.Show("Mevcut şifreniz hatalı!", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (t2.Text.Length < 4 || t2.Text != t3.Text)
                {
                    MessageBox.Show("Yeni şifre en az 4 karakter olmalı ve tekrarıyla eşleşmelidir.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                DbHelper.BlokeKaldirVeSifreSifirla(_kullanici.Id, t2.Text);
                _kullanici.Sifre = t2.Text;
                DbHelper.LogEkle(_kullanici.AdSoyad, "Musteri", "Şifre Değişikliği", $"{_kullanici.HesapNo} giriş şifresini güncelledi.");
                MessageBox.Show("Şifreniz başarıyla güncellendi!", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void OnThemeChanged() => UiTheme.ApplyTheme(this);

        private void LayoutResponsive()
        {
            int inputW = System.Math.Max(340, System.Math.Min(520, pnlContent.ClientSize.Width - 360));
            cmbYcHesap.Width = inputW;
            btnHesapTalep.Left = cmbYcHesap.Right + 10;
            nudTutarIslem.Width = inputW;
            txtAciklamaIslem.Width = inputW;
            cmbGonderenHesap.Width = inputW;
            cmbKayitliAlici.Width = inputW;
            txtAliciHesap.Width = inputW;
            nudHavaleTutar.Width = inputW;
            txtHavaleAciklama.Width = inputW;
            btnHizliKaydet.Left = btnGonder.Right + 12;
            lblBakiyeBaslik.Left = System.Math.Max(420, pnlCard.ClientSize.Width - 230);
            lblBakiye.Left = lblBakiyeBaslik.Left;
            dgvHareketler.Width = System.Math.Max(400, pnlHareketler.ClientSize.Width - 32);
            dgvHareketler.Height = System.Math.Max(200, pnlHareketler.ClientSize.Height - 68);
        }

        private void btnNavKartlar_Click(object sender, EventArgs e)
        {
            VerileriYenile();
            KartDetayGuncelle();
            ShowSection(pnlKartlarim, btnNavKartlar);
        }

        private void btnHesapTalep_Click(object sender, EventArgs e)
        {
            if (_kullanici == null) return;
            using (var dlg = new Form())
            {
                dlg.Text = "TIB BANK - Yeni Hesap Talebi";
                dlg.Size = new System.Drawing.Size(390, 210);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.Font = new System.Drawing.Font("Segoe UI", 9.5f);

                var lbl = new Label { Text = "Açmak istediğiniz hesap türünü seçiniz:", Location = new System.Drawing.Point(20, 22), AutoSize = true };
                var cmb = new ComboBox
                {
                    Location = new System.Drawing.Point(20, 52),
                    Width = 334,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmb.Items.AddRange(new object[]
                {
                    "Vadesiz TL Hesabı",
                    "Vadeli Mevduat Hesabı",
                    "Döviz Hesabı (USD)",
                    "Döviz Hesabı (EUR)",
                    "Altın Hesabı"
                });
                cmb.SelectedIndex = 0;

                var btnIptal = new Button { Text = "İptal", Location = new System.Drawing.Point(150, 108), Size = new System.Drawing.Size(96, 36), DialogResult = DialogResult.Cancel };
                var btnGonderTalep = new Button { Text = "Talep Gönder", Location = new System.Drawing.Point(254, 108), Size = new System.Drawing.Size(100, 36), Tag = "success", DialogResult = DialogResult.OK };

                dlg.Controls.AddRange(new Control[] { lbl, cmb, btnIptal, btnGonderTalep });
                dlg.AcceptButton = btnGonderTalep;
                dlg.CancelButton = btnIptal;
                UiTheme.ApplyTheme(dlg);

                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                string secim = cmb.SelectedItem.ToString();
                DbHelper.HesapTalebiOlustur(_kullanici.Id, secim);
                DbHelper.LogEkle(_kullanici.AdSoyad, "Musteri", "Hesap Talebi", $"{_kullanici.HesapNo} için '{secim}' talebi gönderildi.");
                TalepleriYukle();
                MessageBox.Show($"'{secim}' açma talebiniz alındı ve onaya gönderildi.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void TalepleriYukle()
        {
            if (_kullanici == null) return;
            var talepler = DbHelper.HesapTalepleriniGetir(_kullanici.Id);
            lblTalepBilgi.Text = talepler.Count == 0
                ? ""
                : "Son Hesap Talepleri: " + string.Join("  |  ", talepler.Take(2));
        }

        private void PnlKartCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (_kullanici == null) return;
            e.Graphics.Clear(UiTheme.BgCard);
            var rect = new System.Drawing.Rectangle(4, 4, pnlKartCanvas.Width - 10, pnlKartCanvas.Height - 10);
            VisualEffects.DrawVirtualBankCard(e.Graphics, rect, _kullanici.AdSoyad, _kullanici.HesapNo, _kullanici.Bakiye);
            if (_kartDonduruldu)
            {
                using (var br = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(160, 15, 23, 42)))
                using (var f = new System.Drawing.Font("Segoe UI", 16f, System.Drawing.FontStyle.Bold))
                {
                    e.Graphics.FillRectangle(br, rect);
                    e.Graphics.DrawString("KART DONDURULDU", f, System.Drawing.Brushes.OrangeRed, rect.X + 78, rect.Y + 92);
                }
            }
        }

        private void KartDetayGuncelle()
        {
            if (_kullanici == null) return;
            string digits = _kullanici.HesapNo.Replace("TIB-", "");
            string kartNo = _kartBilgiAcik ? $"4532 8910 2400 {digits}" : $"4532 •••• •••• {digits}";
            string cvv = _kartBilgiAcik ? "482" : "•••";
            string durum = _kartDonduruldu ? "DONDURULDU" : "AKTİF";
            lblKartDetay.Text =
                $"Kart Sahibi: {_kullanici.AdSoyad}\n" +
                $"Kart Numarası: {kartNo}\n" +
                $"Son Kullanma: 12/29   |   CVV: {cvv}\n" +
                $"Kart Durumu: {durum}";
            btnKartDondur.Text = _kartDonduruldu ? "🔓 Kartı Aktif Et" : "🔒 Kartı Dondur";
            btnKartDondur.Tag = _kartDonduruldu ? "success" : "warning";
            btnKartBilgiGoster.Text = _kartBilgiAcik ? "🙈 Bilgileri Gizle" : "👁 Kart Bilgilerini Göster";
            UiTheme.ApplyTheme(this);
            pnlKartCanvas.Invalidate();
            KartTalepleriniYukle();
        }

        private void btnKartDondur_Click(object sender, EventArgs e)
        {
            _kartDonduruldu = !_kartDonduruldu;
            KartDetayGuncelle();
        }

        private void btnKartBilgiGoster_Click(object sender, EventArgs e)
        {
            _kartBilgiAcik = !_kartBilgiAcik;
            KartDetayGuncelle();
        }

        private void btnKartKopyala_Click(object sender, EventArgs e)
        {
            if (_kullanici == null) return;
            string kartNo = $"4532 8910 2400 {_kullanici.HesapNo.Replace("TIB-", "")}";
            Clipboard.SetText(kartNo);
            MessageBox.Show("Kart numarası panoya kopyalandı: " + kartNo, "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void cmbKayitliAlici_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = cmbKayitliAlici.SelectedIndex - 1;
            if (idx >= 0 && idx < _kayitliAlicilar.Count)
            {
                txtAliciHesap.Text = _kayitliAlicilar[idx].IBAN;
            }
        }

        private void btnHizliKaydet_Click(object sender, EventArgs e)
        {
            if (_kullanici == null) return;
            var alici = DbHelper.GetirKullaniciByHesapNoVeyaIban(txtAliciHesap.Text);
            if (alici == null)
            {
                MessageBox.Show("Kaydetmek için önce geçerli bir alıcı Hesap No veya IBAN giriniz.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (alici.Id == _kullanici.Id)
            {
                MessageBox.Show("Kendi hesabınızı hızlı alıcı olarak kaydedemezsiniz.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (DbHelper.KayitliAliciVarMi(_kullanici.Id, alici.HesapNo))
            {
                MessageBox.Show($"{alici.AdSoyad} zaten Hızlı Transfer listenizde kayıtlı.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DbHelper.KayitliAliciEkle(_kullanici.Id, alici);
            KayitliAlicilariYukle();
            MessageBox.Show($"{alici.AdSoyad} ({alici.HesapNo}) Hızlı Transfer listesine kaydedildi!", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnDekontGor_Click(object sender, EventArgs e)
        {
            if (dgvHareketler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen detayını görmek istediğiniz işlemi listeden seçiniz.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DekontGoster(dgvHareketler.CurrentRow);
        }

        private void btnDekontIndir_Click(object sender, EventArgs e)
        {
            if (dgvHareketler.CurrentRow == null)
            {
                MessageBox.Show("Lütfen dekontunu indirmek istediğiniz işlemi listeden seçiniz.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int idx = dgvHareketler.CurrentRow.Index;
            if (idx < 0 || idx >= _guncelHareketler.Count) return;

            var x = _guncelHareketler[idx];
            string gAd = _adMap.TryGetValue(x.GonderenHesapNo, out var ga) ? $"{ga} ({x.GonderenHesapNo})" : x.GonderenHesapNo;
            string aAd = _adMap.TryGetValue(x.AliciHesapNo, out var aa) ? $"{aa} ({x.AliciHesapNo})" : x.AliciHesapNo;

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Dosyası (*.pdf)|*.pdf";
                sfd.FileName = $"TIB_BANK_Dekont_{x.Id}_{x.Tarih:yyyyMMdd}.pdf";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    PdfExporter.ExportDekontToPdf(sfd.FileName, x, gAd, aAd);
                    MessageBox.Show("Dekont PDF olarak başarıyla kaydedildi:\n" + sfd.FileName, "TIB BANK - Dekont", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dekont oluşturulurken hata oluştu:\n" + ex.Message, "TIB BANK - Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnNavYatirCek_Click(object sender, EventArgs e) { VerileriYenile(); ShowSection(pnlYatirCek, btnNavYatirCek); }
        private void btnNavHavale_Click(object sender, EventArgs e) { VerileriYenile(); ShowSection(pnlHavale, btnNavHavale); }
        private void btnNavHareket_Click(object sender, EventArgs e) { VerileriYenile(); ShowSection(pnlHareketler, btnNavHareket); }
        private void btnNavRapor_Click(object sender, EventArgs e) { VerileriYenile(); OpenEmbedded(new FrmRapor(_kullanici, true, () => { VerileriYenile(); ShowSection(pnlYatirCek, btnNavYatirCek); }), btnNavRapor); }
        private void btnNavAyarlar_Click(object sender, EventArgs e) => OpenEmbedded(new FrmAyarlar(true, () => ShowSection(pnlYatirCek, btnNavYatirCek)), btnNavAyarlar);
        private void btnGeriCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Hesabınızdan çıkış yapmak istediğinize emin misiniz?", "TIB BANK - Çıkış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Close();
        }
        private void btnYatir_Click(object sender, EventArgs e) => IslemYap(true);
        private void btnCek_Click(object sender, EventArgs e) => IslemYap(false);
        private void txtAliciHesap_TextChanged(object sender, EventArgs e) => AliciKontrolEt(false);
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
            pnlKartlarim.Visible = activePanel == pnlKartlarim;
            pnlEmbedded.Visible = activePanel == pnlEmbedded;

            btnNavYatirCek.Tag = activeBtn == btnNavYatirCek ? "nav-active" : "nav";
            btnNavHavale.Tag = activeBtn == btnNavHavale ? "nav-active" : "nav";
            btnNavHareket.Tag = activeBtn == btnNavHareket ? "nav-active" : "nav";
            btnNavKartlar.Tag = activeBtn == btnNavKartlar ? "nav-active" : "nav";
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
            pnlCard.Invalidate();
            cmbYcHesap.Items.Clear();
            cmbYcHesap.Items.Add($"{_kullanici.HesapNo}  |  Bakiye: {_kullanici.Bakiye:N2} ₺");
            cmbYcHesap.SelectedIndex = 0;
            cmbGonderenHesap.Items.Clear();
            cmbGonderenHesap.Items.Add($"{_kullanici.HesapNo}  |  Bakiye: {_kullanici.Bakiye:N2} ₺");
            cmbGonderenHesap.SelectedIndex = 0;
            KayitliAlicilariYukle();
            TalepleriYukle();
            HareketleriYukle();
        }

        private void KayitliAlicilariYukle()
        {
            if (_kullanici == null) return;
            _kayitliAlicilar = DbHelper.KayitliAlicilariGetir(_kullanici.Id);
            cmbKayitliAlici.Items.Clear();
            cmbKayitliAlici.Items.Add("— Kayıtlı alıcı seçin —");
            foreach (var a in _kayitliAlicilar)
            {
                cmbKayitliAlici.Items.Add($"{a.AdSoyad} ({a.HesapNo})");
            }
            cmbKayitliAlici.SelectedIndex = 0;
        }

        private void HareketleriYukle()
        {
            if (_kullanici == null) return;
            string tur = cmbHareketFiltre?.SelectedItem?.ToString() ?? "Tümü";
            _guncelHareketler = DbHelper.HesapHareketleriGetir(_kullanici.HesapNo, tur);
            _adMap = DbHelper.TumKullanicilariGetir().ToDictionary(u => u.HesapNo, u => u.AdSoyad);

            dgvHareketler.DataSource = _guncelHareketler.Select(x =>
            {
                bool giden = x.IslemTuru == "Para Çekme" || x.IslemTuru == "Fatura Ödeme" || x.IslemTuru == "Komisyon" || (x.IslemTuru == "Havale/EFT" && x.GonderenHesapNo == _kullanici.HesapNo);
                string karsiNo = x.GonderenHesapNo == _kullanici.HesapNo ? x.AliciHesapNo : x.GonderenHesapNo;
                string karsiAd = karsiNo == "TIB-BANK"
                    ? "TIB BANK (Komisyon)"
                    : karsiNo == "FATURA"
                        ? "Fatura Kurumu"
                        : karsiNo == _kullanici.HesapNo
                            ? "Kendi Hesabım"
                            : (_adMap.TryGetValue(karsiNo, out var ad) ? ad : karsiNo);
                return new
                {
                    Tarih = x.Tarih.ToString("dd.MM.yyyy HH:mm"),
                    IslemTuru = x.IslemTuru,
                    KarsiTaraf = karsiAd,
                    Aciklama = x.Aciklama,
                    Tutar = (giden ? "- " : "+ ") + x.Tutar.ToString("N2") + " ₺"
                };
            }).ToList();

            if (dgvHareketler.Columns.Count >= 5)
            {
                dgvHareketler.Columns["Tarih"].HeaderText = "Tarih";
                dgvHareketler.Columns["IslemTuru"].HeaderText = "İşlem";
                dgvHareketler.Columns["KarsiTaraf"].HeaderText = "Karşı Taraf";
                dgvHareketler.Columns["Aciklama"].HeaderText = "Açıklama";
                dgvHareketler.Columns["Tutar"].HeaderText = "Tutar";
                dgvHareketler.Columns["Tarih"].FillWeight = 18;
                dgvHareketler.Columns["IslemTuru"].FillWeight = 16;
                dgvHareketler.Columns["KarsiTaraf"].FillWeight = 22;
                dgvHareketler.Columns["Aciklama"].FillWeight = 26;
                dgvHareketler.Columns["Tutar"].FillWeight = 18;
                dgvHareketler.Columns["Tutar"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }
        }

        private void IslemYap(bool yatir)
        {
            if (_kullanici == null) return;
            try
            {
                if (yatir)
                    DbHelper.ParaYatir(_kullanici.Id, nudTutarIslem.Value, txtAciklamaIslem.Text);
                else
                    DbHelper.ParaCek(_kullanici.Id, nudTutarIslem.Value, txtAciklamaIslem.Text);

                DbHelper.LogEkle(_kullanici.AdSoyad, "Musteri", yatir ? "Para Yatırma" : "Para Çekme", $"{_kullanici.HesapNo} hesabında {nudTutarIslem.Value:N2} ₺ işlem yapıldı.");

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

        private void AliciKontrolEt(bool uyariGoster)
        {
            string girilen = txtAliciHesap.Text.Trim();
            if (string.IsNullOrEmpty(girilen))
            {
                lblAliciAd.Text = "Alıcı: -";
                lblAliciAd.Tag = "accent";
                UiTheme.ApplyTheme(this);
                return;
            }

            if (!uyariGoster && girilen.Length < 6)
            {
                lblAliciAd.Text = "Alıcı: -";
                return;
            }

            var alici = DbHelper.GetirKullaniciByHesapNoVeyaIban(girilen);
            if (alici != null)
            {
                lblAliciAd.Text = $"✓ Alıcı: {alici.AdSoyad} ({alici.HesapNo})";
                lblAliciAd.Tag = "success";
            }
            else
            {
                lblAliciAd.Text = uyariGoster ? "✗ Alıcı bulunamadı!" : "Alıcı bulunamadı...";
                lblAliciAd.Tag = "danger";
            }
            UiTheme.ApplyTheme(this);
        }

        private void BtnGonder_Click(object sender, EventArgs e)
        {
            if (_kullanici == null) return;
            try
            {
                var hedefAlici = DbHelper.GetirKullaniciByHesapNoVeyaIban(txtAliciHesap.Text);
                decimal gonderilenTutar = nudHavaleTutar.Value;
                decimal komisyon = DbHelper.KomisyonHesapla(gonderilenTutar);
                DbHelper.HavaleYap(_kullanici.Id, txtAliciHesap.Text, gonderilenTutar, txtHavaleAciklama.Text);
                DbHelper.LogEkle(_kullanici.AdSoyad, "Musteri", "Havale / EFT", $"{hedefAlici?.AdSoyad} ({hedefAlici?.HesapNo}) hesabına {gonderilenTutar:N2} ₺ gönderildi (Komisyon: {komisyon:N2} ₺).");
                nudHavaleTutar.Value = 0;
                txtHavaleAciklama.Clear();
                txtAliciHesap.Clear();
                lblAliciAd.Text = "Alıcı: -";
                VerileriYenile();

                if (hedefAlici != null && !DbHelper.KayitliAliciVarMi(_kullanici.Id, hedefAlici.HesapNo))
                {
                    var cvp = MessageBox.Show(
                        $"Havale / EFT işleminiz başarıyla gerçekleştirildi.\n\n{hedefAlici.AdSoyad} ({hedefAlici.HesapNo}) kişisini Hızlı Transfer listesine kaydetmek ister misiniz?",
                        "TIB BANK - Hızlı Transfer",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    if (cvp == DialogResult.Yes)
                    {
                        DbHelper.KayitliAliciEkle(_kullanici.Id, hedefAlici);
                        KayitliAlicilariYukle();
                    }
                }
                else
                {
                    MessageBox.Show("Havale / EFT işleminiz başarıyla gerçekleştirildi.", "TIB BANK", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "TIB BANK - Transfer Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void DgvHareketler_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DekontGoster(dgvHareketler.Rows[e.RowIndex]);
        }

        private void DekontGoster(DataGridViewRow row)
        {
            int idx = row.Index;
            if (idx < 0 || idx >= _guncelHareketler.Count) return;
            var x = _guncelHareketler[idx];
            string gAd = _adMap.TryGetValue(x.GonderenHesapNo, out var ga) ? $"{ga} ({x.GonderenHesapNo})" : x.GonderenHesapNo;
            string aAd = _adMap.TryGetValue(x.AliciHesapNo, out var aa) ? $"{aa} ({x.AliciHesapNo})" : x.AliciHesapNo;
            string dekont =
                "========== TIB BANK DEKONT ==========\n" +
                $"Dekont No : #{x.Id}\n" +
                $"Tarih     : {x.Tarih:dd.MM.yyyy HH:mm}\n" +
                $"İşlem     : {x.IslemTuru}\n" +
                $"Gönderen  : {gAd}\n" +
                $"Alıcı     : {aAd}\n" +
                $"Tutar     : {x.Tutar:N2} ₺\n" +
                $"Açıklama  : {x.Aciklama}\n" +
                "=====================================";
            MessageBox.Show(dekont, "TIB BANK - İşlem Dekontu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
