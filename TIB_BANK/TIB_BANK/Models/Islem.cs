using System;

namespace TIB_BANK.Models
{
    public class Islem
    {
        public int Id { get; set; }
        public string GonderenHesapNo { get; set; }
        public string AliciHesapNo { get; set; }
        public string IslemTuru { get; set; } // Para Yatırma, Para Çekme, Havale/EFT
        public decimal Tutar { get; set; }
        public string Aciklama { get; set; }
        public DateTime Tarih { get; set; }
    }
}
