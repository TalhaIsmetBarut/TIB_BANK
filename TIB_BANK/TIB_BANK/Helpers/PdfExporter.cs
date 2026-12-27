using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using TIB_BANK.Models;

namespace TIB_BANK.Helpers
{
    public static class PdfExporter
    {
        public static void ExportReportToPdf(
            string filePath,
            string raporBaslik,
            Kullanici musteri,
            List<Islem> islemler,
            string ozetBilgi)
        {
            string pdfPrinter = PrinterSettings.InstalledPrinters
                .Cast<string>()
                .FirstOrDefault(p => p.IndexOf("Microsoft Print to PDF", StringComparison.OrdinalIgnoreCase) >= 0);

            if (string.IsNullOrEmpty(pdfPrinter))
            {
                throw new InvalidOperationException("Bilgisayarda 'Microsoft Print to PDF' yazıcısı bulunamadı.");
            }

            int rowIndex = 0;
            int pageNumber = 1;

            using (var doc = new PrintDocument())
            {
                doc.DocumentName = "TIB BANK Rapor";
                doc.PrinterSettings.PrinterName = pdfPrinter;
                doc.PrinterSettings.PrintToFile = true;
                doc.PrinterSettings.PrintFileName = filePath;
                doc.DefaultPageSettings.Margins = new Margins(45, 45, 45, 45);

                doc.PrintPage += (s, e) =>
                {
                    Graphics g = e.Graphics;
                    int left = e.MarginBounds.Left;
                    int width = e.MarginBounds.Width;
                    int y = e.MarginBounds.Top;

                    using (var fBrand = new Font("Segoe UI", 18, FontStyle.Bold))
                    using (var fTitle = new Font("Segoe UI", 12, FontStyle.Bold))
                    using (var fBold = new Font("Segoe UI", 9.5f, FontStyle.Bold))
                    using (var fReg = new Font("Segoe UI", 9f))
                    using (var fSmall = new Font("Segoe UI", 8f))
                    using (var bNavy = new SolidBrush(Color.FromArgb(15, 32, 68)))
                    using (var bGold = new SolidBrush(Color.FromArgb(217, 160, 36)))
                    using (var bLight = new SolidBrush(Color.FromArgb(242, 245, 250)))
                    using (var pBorder = new Pen(Color.FromArgb(200, 210, 225)))
                    {
                        // Header banner
                        g.FillRectangle(bNavy, left, y, width, 54);
                        g.DrawString("TIB BANK", fBrand, bGold, left + 14, y + 10);
                        g.DrawString(raporBaslik, fTitle, Brushes.White, left + 165, y + 16);
                        g.DrawString("Tarih: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"), fSmall, Brushes.White, left + width - 160, y + 20);
                        y += 66;

                        // Summary box on first page
                        if (pageNumber == 1)
                        {
                            int boxH = musteri != null ? 92 : 62;
                            g.FillRectangle(bLight, left, y, width, boxH);
                            g.DrawRectangle(pBorder, left, y, width, boxH);

                            if (musteri != null)
                            {
                                g.DrawString($"Müşteri: {musteri.AdSoyad}   |   TC: {musteri.TCKimlik}", fBold, Brushes.Black, left + 10, y + 10);
                                g.DrawString($"Hesap No: {musteri.HesapNo}   |   IBAN: {musteri.IBAN}", fReg, Brushes.Black, left + 10, y + 32);
                                g.DrawString($"Güncel Bakiye: {musteri.Bakiye:N2} ₺   |   Durum: {musteri.Durum}", fBold, bNavy, left + 10, y + 54);
                                if (!string.IsNullOrEmpty(ozetBilgi))
                                    g.DrawString(ozetBilgi, fSmall, Brushes.DimGray, left + 10, y + 74);
                            }
                            else
                            {
                                g.DrawString("GENEL BANKA RAPORU", fBold, bNavy, left + 10, y + 10);
                                g.DrawString(ozetBilgi ?? string.Empty, fReg, Brushes.Black, left + 10, y + 34);
                            }

                            y += boxH + 14;
                        }

                        // Table columns
                        int[] colW = { 110, 105, 105, 105, 95, width - 520 };
                        string[] headers = { "Tarih", "İşlem Türü", "Gönderen", "Alıcı", "Tutar (₺)", "Açıklama" };

                        g.FillRectangle(bNavy, left, y, width, 26);
                        int cx = left;
                        for (int i = 0; i < headers.Length; i++)
                        {
                            g.DrawString(headers[i], fBold, Brushes.White, new RectangleF(cx + 4, y + 5, colW[i] - 6, 20));
                            cx += colW[i];
                        }
                        y += 26;

                        int bottomLimit = e.MarginBounds.Bottom - 26;
                        while (rowIndex < islemler.Count)
                        {
                            if (y + 24 > bottomLimit)
                            {
                                e.HasMorePages = true;
                                pageNumber++;
                                DrawFooter(g, fSmall, left, width, e.MarginBounds.Bottom, pageNumber - 1);
                                return;
                            }

                            var tx = islemler[rowIndex];
                            if (rowIndex % 2 == 1)
                                g.FillRectangle(bLight, left, y, width, 24);
                            g.DrawRectangle(pBorder, left, y, width, 24);

                            string[] vals =
                            {
                                tx.Tarih.ToString("dd.MM.yyyy HH:mm"),
                                tx.IslemTuru,
                                tx.GonderenHesapNo,
                                tx.AliciHesapNo,
                                tx.Tutar.ToString("N2") + " ₺",
                                tx.Aciklama ?? ""
                            };

                            cx = left;
                            for (int i = 0; i < vals.Length; i++)
                            {
                                g.DrawString(vals[i], fReg, Brushes.Black, new RectangleF(cx + 4, y + 4, colW[i] - 6, 18));
                                cx += colW[i];
                            }

                            y += 24;
                            rowIndex++;
                        }

                        if (islemler.Count == 0)
                        {
                            g.DrawString("Seçilen kriterlere uygun işlem bulunamadı.", fReg, Brushes.DimGray, left + 10, y + 10);
                        }

                        DrawFooter(g, fSmall, left, width, e.MarginBounds.Bottom, pageNumber);
                        e.HasMorePages = false;
                    }
                };

                doc.Print();
            }
        }

        private static void DrawFooter(Graphics g, Font font, int left, int width, int bottom, int pageNum)
        {
            g.DrawString("TIB BANK — Resmi Hesap Özeti / Rapor", font, Brushes.Gray, left, bottom - 14);
            g.DrawString("Sayfa " + pageNum, font, Brushes.Gray, left + width - 60, bottom - 14);
        }
    }
}
