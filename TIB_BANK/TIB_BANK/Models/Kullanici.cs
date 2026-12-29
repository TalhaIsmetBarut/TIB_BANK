using System;

namespace TIB_BANK.Models
{
    public class Kullanici
    {
        public int Id { get; set; }
        public string TCKimlik { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Sifre { get; set; }
        public string HesapNo { get; set; }
        public string IBAN { get; set; }
        public decimal Bakiye { get; set; }
        public string Rol { get; set; }
        public string Durum { get; set; }
        public int HataliGirisSayisi { get; set; }
        public DateTime KayitTarihi { get; set; }
    }
}
