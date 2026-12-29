using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using TIB_BANK.Data;
using TIB_BANK.Helpers;
using TIB_BANK.Models;

namespace TIB_BANK.Forms
{
    public partial class FrmRapor : Form
    {
        private readonly Kullanici _hedefMusteri;
        private readonly bool _embedded;
        private readonly Action _onBack;
        private List<Islem> _guncelListe = new List<Islem>();
        private (string, string, System.Drawing.Color)[] _kpiKartlar = new (string, string, System.Drawing.Color)[0];
        private ComboBox cmbDonem;
        private TextBox txtBasTarih;
        private TextBox txtBitTarih;
        private Label lblTire;
        private Label lblRaporAra;
        private TextBox txtRaporAra;

        public FrmRapor() : this(null, false, null) { }

        public FrmRapor(Kullanici hedefMusteri, bool embedded = false, Action onBack = null)
        {
            _hedefMusteri = hedefMusteri;
            _embedded = embedded;
            _onBack = onBack;
            InitializeComponent();

            if (embedded)
            {
                FormBorderStyle = FormBorderStyle.None;
                pnlHeader.Visible = false;
                pnlTop.Top = 8;
            }
            Text = hedefMusteri == null
                ? "TIB BANK - Genel Banka Raporu"
                : $"TIB BANK - Hesap Özeti ve Rapor ({hedefMusteri.AdSoyad})";
            lblBrand.Text = hedefMusteri == null
                ? "TIB BANK  |  Genel Banka Raporu"
                : $"TIB BANK  |  Hesap Özeti — {hedefMusteri.AdSoyad}";

            cmbTur.Items.AddRange(new object[] { "Tümü", "Para Yatırma", "Para Çekme", "Havale/EFT", "Fatura Ödeme", "Komisyon" });
            cmbTur.SelectedIndex = 0;
            cmbTur.SelectedIndexChanged += (s, e) => YukleRapor();
            dtpBaslangic.Value = DateTime.Now.AddMonths(-1);
            dtpBitis.Value = DateTime.Now;
            dtpBaslangic.Visible = false;
            dtpBitis.Visible = false;
            lblBit.Visible = false;
            lblBas.Text = "Dönem:";

            cmbDonem = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Width = 145,
                FlatStyle = FlatStyle.Flat
            };
            cmbDonem.Items.AddRange(new object[] { "Son 7 Gün", "Son 30 Gün", "Son 3 Ay", "Bu Yıl", "Tüm Zamanlar", "Özel Tarih Aralığı" });
            cmbDonem.SelectedIndex = 1;
            cmbDonem.SelectedIndexChanged += (s, e) => { DonemUygula(); YukleRapor(); };

            txtBasTarih = new TextBox { Width = 86, Text = DateTime.Now.AddDays(-30).ToString("dd.MM.yyyy"), Visible = false };
            lblTire = new Label { Text = "-", AutoSize = true, Visible = false };
            txtBitTarih = new TextBox { Width = 86, Text = DateTime.Now.ToString("dd.MM.yyyy"), Visible = false };

            lblRaporAra = new Label { Text = "Ara:", AutoSize = true, Visible = hedefMusteri == null };
            txtRaporAra = new TextBox { Width = 150, Visible = hedefMusteri == null };
            txtRaporAra.TextChanged += (s, e) => YukleRapor();

            pnlTop.Controls.Add(cmbDonem);
            pnlTop.Controls.Add(txtBasTarih);
            pnlTop.Controls.Add(lblTire);
            pnlTop.Controls.Add(txtBitTarih);
            pnlTop.Controls.Add(lblRaporAra);
            pnlTop.Controls.Add(txtRaporAra);

            UiTheme.ThemeChanged += OnThemeChanged;
            pnlTop.Height = 146;
            lblOzet.Visible = false;
            pnlTop.Paint += PnlTop_Paint;
            Resize += (s, e) => { LayoutResponsive(); pnlTop.Invalidate(); };
            LayoutResponsive();
            FormClosed += (s, e) => UiTheme.ThemeChanged -= OnThemeChanged;
            UiTheme.ApplyTheme(this);

            if (!DesignMode) YukleRapor();
        }

        private void DonemUygula()
        {
            bool ozel = (cmbDonem?.SelectedIndex ?? 1) == 5;
            if (txtBasTarih != null) txtBasTarih.Visible = ozel;
            if (lblTire != null) lblTire.Visible = ozel;
            if (txtBitTarih != null) txtBitTarih.Visible = ozel;
            LayoutResponsive();

            if (ozel)
            {
                if (DateTime.TryParseExact(txtBasTarih.Text.Trim(), "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out var b1))
                    dtpBaslangic.Value = b1;
                if (DateTime.TryParseExact(txtBitTarih.Text.Trim(), "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out var b2))
                    dtpBitis.Value = b2;
                return;
            }

            dtpBitis.Value = DateTime.Now;
            switch (cmbDonem?.SelectedIndex ?? 1)
            {
                case 0: dtpBaslangic.Value = DateTime.Now.AddDays(-7); break;
                case 1: dtpBaslangic.Value = DateTime.Now.AddDays(-30); break;
                case 2: dtpBaslangic.Value = DateTime.Now.AddMonths(-3); break;
                case 3: dtpBaslangic.Value = new DateTime(DateTime.Now.Year, 1, 1); break;
                default: dtpBaslangic.Value = new DateTime(2000, 1, 1); break;
            }
        }

        private void LayoutResponsive()
        {
            pnlTop.Width = System.Math.Max(660, ClientSize.Width - 32);
            int rowY = 98;
            lblTur.Location = new System.Drawing.Point(14, rowY + 4);
            cmbTur.Location = new System.Drawing.Point(86, rowY);
            cmbTur.Width = 120;

            lblBas.Location = new System.Drawing.Point(216, rowY + 4);
            if (cmbDonem != null)
            {
                cmbDonem.Location = new System.Drawing.Point(272, rowY);
                cmbDonem.Width = 134;
                txtBasTarih.Location = new System.Drawing.Point(412, rowY);
                lblTire.Location = new System.Drawing.Point(501, rowY + 4);
                txtBitTarih.Location = new System.Drawing.Point(514, rowY);
                int araX = txtBasTarih.Visible ? 608 : 418;
                lblRaporAra.Location = new System.Drawing.Point(araX, rowY + 4);
                txtRaporAra.Location = new System.Drawing.Point(araX + 34, rowY);
                txtRaporAra.Width = System.Math.Max(110, btnFiltrele.Left - (araX + 46));
            }

            btnPdf.Size = new System.Drawing.Size(112, 34);
            btnPdf.Location = new System.Drawing.Point(pnlTop.Width - btnPdf.Width - 14, rowY - 4);
            btnFiltrele.Size = new System.Drawing.Size(84, 34);
            btnFiltrele.Location = new System.Drawing.Point(btnPdf.Left - btnFiltrele.Width - 8, rowY - 4);

            dgvIslemler.Top = pnlTop.Bottom + 12;
            dgvIslemler.Width = pnlTop.Width;
            dgvIslemler.Height = System.Math.Max(180, ClientSize.Height - dgvIslemler.Top - 16);
        }

        private void PnlTop_Paint(object sender, PaintEventArgs e)
        {
            if (_kpiKartlar == null || _kpiKartlar.Length == 0) return;
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int gap = 12;
            int totalW = pnlTop.ClientSize.Width - 28;
            int cardW = System.Math.Max(140, (totalW - gap * (_kpiKartlar.Length - 1)) / _kpiKartlar.Length);
            int cardH = 68;

            using (var fLbl = new System.Drawing.Font("Segoe UI", 8.5f))
            using (var fVal = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold))
            using (var bCard = new System.Drawing.SolidBrush(UiTheme.BgPrimary))
            using (var bMuted = new System.Drawing.SolidBrush(UiTheme.TextMuted))
            using (var bText = new System.Drawing.SolidBrush(UiTheme.TextPrimary))
            {
                for (int i = 0; i < _kpiKartlar.Length; i++)
                {
                    int x = 14 + i * (cardW + gap);
                    var rect = new System.Drawing.Rectangle(x, 12, cardW, cardH);
                    using (var path = VisualEffects.GetRoundedRect(rect, 8))
                        g.FillPath(bCard, path);
                    using (var bAccent = new System.Drawing.SolidBrush(_kpiKartlar[i].Item3))
                        g.FillRectangle(bAccent, x, 18, 4, cardH - 12);
                    g.DrawString(_kpiKartlar[i].Item1, fLbl, bMuted, x + 14, 20);
                    g.DrawString(_kpiKartlar[i].Item2, fVal, bText, x + 14, 40);
                }
            }
        }

        private void OnThemeChanged()
        {
            UiTheme.ApplyTheme(this);
            pnlTop.Invalidate();
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            if (_embedded) _onBack?.Invoke();
            else Close();
        }

        private void btnFiltrele_Click(object sender, EventArgs e) { DonemUygula(); YukleRapor(); }

        private void YukleRapor()
        {
            string tur = cmbTur.SelectedItem?.ToString() ?? "Tümü";
            DateTime bas = dtpBaslangic.Value.Date;
            DateTime bit = dtpBitis.Value.Date.AddDays(1).AddSeconds(-1);

            List<Islem> tum = _hedefMusteri == null
                ? DbHelper.TumIslemleriGetir(tur)
                : DbHelper.HesapHareketleriGetir(_hedefMusteri.HesapNo, tur);

            var adMap = DbHelper.TumKullanicilariGetir().ToDictionary(u => u.HesapNo, u => u.AdSoyad);
            string FormatHesap(string hNo)
            {
                if (hNo == "TIB-BANK") return "TIB BANK (Komisyon)";
                if (hNo == "FATURA") return "Fatura Kurumu";
                return adMap.TryGetValue(hNo, out var ad) ? $"{ad} ({hNo})" : hNo;
            }

            _guncelListe = tum.Where(x => x.Tarih >= bas && x.Tarih <= bit).ToList();
            string ara = txtRaporAra?.Text.Trim() ?? "";
            if (!string.IsNullOrEmpty(ara))
            {
                _guncelListe = _guncelListe.Where(x =>
                    FormatHesap(x.GonderenHesapNo).IndexOf(ara, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    FormatHesap(x.AliciHesapNo).IndexOf(ara, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    (x.Aciklama ?? "").IndexOf(ara, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            }

            decimal toplamTutar = _guncelListe.Sum(x => x.Tutar);
            if (_hedefMusteri != null)
            {
                var guncel = DbHelper.GetirKullaniciById(_hedefMusteri.Id) ?? _hedefMusteri;
                _kpiKartlar = new[]
                {
                    ("Güncel Bakiye", $"{guncel.Bakiye:N2} ₺", UiTheme.Success),
                    ("Listelenen İşlem", $"{_guncelListe.Count} adet", UiTheme.Accent),
                    ("Toplam İşlem Hacmi", $"{toplamTutar:N2} ₺", UiTheme.AccentGold)
                };
            }
            else
            {
                var st = DbHelper.BankaOzetIstatistikleri();
                _kpiKartlar = new[]
                {
                    ("Toplam Mevduat", $"{st.ToplamMevduat:N2} ₺", UiTheme.Success),
                    ("Müşteri / Personel", $"{st.ToplamMusteri} / {st.ToplamPersonel}", UiTheme.Accent),
                    ("Listelenen Hacim", $"{toplamTutar:N2} ₺ ({_guncelListe.Count})", UiTheme.AccentGold)
                };
            }
            pnlTop.Invalidate();

            dgvIslemler.DataSource = _guncelListe.Select(x => new
            {
                DekontNo = x.Id,
                Tarih = x.Tarih.ToString("dd.MM.yyyy HH:mm"),
                IslemTuru = x.IslemTuru,
                Gonderen = FormatHesap(x.GonderenHesapNo),
                Alici = FormatHesap(x.AliciHesapNo),
                Tutar = x.Tutar.ToString("N2") + " ₺",
                Aciklama = x.Aciklama
            }).ToList();
        }

        private void btnPdf_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF Dosyası (*.pdf)|*.pdf";
                string ad = _hedefMusteri == null ? "Genel_Banka_Raporu" : $"Hesap_Ozeti_{_hedefMusteri.HesapNo}";
                sfd.FileName = $"TIB_BANK_{ad}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    Kullanici guncel = _hedefMusteri == null ? null : (DbHelper.GetirKullaniciById(_hedefMusteri.Id) ?? _hedefMusteri);
                    string baslik = guncel == null ? "Genel Banka İşlem Raporu" : "Müşteri Hesap Özeti ve İşlem Listesi";
                    string ozet = $"Dönem: {dtpBaslangic.Value:dd.MM.yyyy} - {dtpBitis.Value:dd.MM.yyyy} | İşlem Sayısı: {_guncelListe.Count} | Toplam Hacim: {_guncelListe.Sum(x => x.Tutar):N2} ₺";

                    PdfExporter.ExportReportToPdf(sfd.FileName, baslik, guncel, _guncelListe, ozet);
                    MessageBox.Show("PDF raporu başarıyla oluşturuldu:\n" + sfd.FileName, "TIB BANK - PDF Rapor", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("PDF oluşturulurken hata oluştu:\n" + ex.Message, "TIB BANK - Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
