using System;

namespace TIB_BANK.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string TCKimlik { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Sifre { get; set; }
        public string HesapNo { get; set; }
        public string IBAN { get; set; }
        public decimal Bakiye { get; set; }
        public string Rol { get; set; } // Musteri, Personel, Yonetici
        public string Durum { get; set; } // Aktif, OnayBekliyor, Blokeli, Pasif
        public int HataliGirisSayisi { get; set; }
        public DateTime KayitTarihi { get; set; }
    }
}
