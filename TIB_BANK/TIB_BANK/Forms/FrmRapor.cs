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

        public FrmRapor() : this(null, false, null) { }

        public FrmRapor(Kullanici hedefMusteri, bool embedded = false, Action onBack = null)
        {
            _hedefMusteri = hedefMusteri;
            _embedded = embedded;
            _onBack = onBack;
            InitializeComponent();

            if (embedded) FormBorderStyle = FormBorderStyle.None;
            Text = hedefMusteri == null
                ? "TIB BANK - Genel Banka Raporu"
                : $"TIB BANK - Hesap Özeti ve Rapor ({hedefMusteri.AdSoyad})";
            lblBrand.Text = hedefMusteri == null
                ? "TIB BANK  |  Genel Banka Raporu"
                : $"TIB BANK  |  Hesap Özeti — {hedefMusteri.AdSoyad}";

            cmbTur.Items.AddRange(new object[] { "Tümü", "Para Yatırma", "Para Çekme", "Havale/EFT" });
            cmbTur.SelectedIndex = 0;
            dtpBaslangic.Value = DateTime.Now.AddMonths(-1);
            dtpBitis.Value = DateTime.Now;

            UiTheme.ThemeChanged += OnThemeChanged;
            FormClosed += (s, e) => UiTheme.ThemeChanged -= OnThemeChanged;
            UiTheme.ApplyTheme(this);

            if (!DesignMode) YukleRapor();
        }

        private void OnThemeChanged() => UiTheme.ApplyTheme(this);

        private void btnGeri_Click(object sender, EventArgs e)
        {
            if (_embedded) _onBack?.Invoke();
            else Close();
        }

        private void btnFiltrele_Click(object sender, EventArgs e) => YukleRapor();

        private void YukleRapor()
        {
            string tur = cmbTur.SelectedItem?.ToString() ?? "Tümü";
            DateTime bas = dtpBaslangic.Value.Date;
            DateTime bit = dtpBitis.Value.Date.AddDays(1).AddSeconds(-1);

            List<Islem> tum = _hedefMusteri == null
                ? DbHelper.TumIslemleriGetir(tur)
                : DbHelper.HesapHareketleriGetir(_hedefMusteri.HesapNo, tur);

            _guncelListe = tum.Where(x => x.Tarih >= bas && x.Tarih <= bit).ToList();

            decimal toplamTutar = _guncelListe.Sum(x => x.Tutar);
            if (_hedefMusteri != null)
            {
                var guncel = DbHelper.GetirKullaniciById(_hedefMusteri.Id) ?? _hedefMusteri;
                lblOzet.Text =
                    $"Müşteri: {guncel.AdSoyad}  |  Hesap No: {guncel.HesapNo}  |  IBAN: {guncel.IBAN}\n" +
                    $"Güncel Bakiye: {guncel.Bakiye:N2} ₺  |  Listelenen İşlem: {_guncelListe.Count} adet  |  Toplam Hacim: {toplamTutar:N2} ₺";
            }
            else
            {
                var st = DbHelper.BankaOzetIstatistikleri();
                lblOzet.Text =
                    $"Toplam Müşteri: {st.ToplamMusteri}  |  Personel: {st.ToplamPersonel}  |  Toplam Mevduat: {st.ToplamMevduat:N2} ₺\n" +
                    $"Listelenen İşlem: {_guncelListe.Count} adet  |  Listelenen Hacim: {toplamTutar:N2} ₺";
            }

            dgvIslemler.DataSource = _guncelListe.Select(x => new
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
