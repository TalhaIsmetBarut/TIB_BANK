using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using TIB_BANK.Models;

namespace TIB_BANK.Data
{
    public class GirisSonucu
    {
        public bool Basarili { get; set; }
        public string Mesaj { get; set; }
        public Kullanici Kullanici { get; set; }
    }

    public class BankaIstatistik
    {
        public int ToplamMusteri { get; set; }
        public int ToplamPersonel { get; set; }
        public int OnayBekleyen { get; set; }
        public int BlokeliHesap { get; set; }
        public decimal ToplamMevduat { get; set; }
        public int ToplamIslem { get; set; }
    }

    public static class DbHelper
    {
        private static string _dbPath;

        public static string GetDatabasePath()
        {
            if (!string.IsNullOrEmpty(_dbPath) && File.Exists(_dbPath))
                return _dbPath;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string p1 = Path.Combine(baseDir, "Database", "TIB_BANK.accdb");
            if (File.Exists(p1))
            {
                _dbPath = p1;
                return _dbPath;
            }

            // Fallback when running from bin\Debug\net48
            DirectoryInfo dir = new DirectoryInfo(baseDir);
            for (int i = 0; i < 4 && dir != null; i++)
            {
                string candidate = Path.Combine(dir.FullName, "Database", "TIB_BANK.accdb");
                if (File.Exists(candidate))
                {
                    _dbPath = candidate;
                    return _dbPath;
                }
                dir = dir.Parent;
            }

            throw new FileNotFoundException("TIB_BANK.accdb veritabanı dosyası bulunamadı!", p1);
        }

        private static string ConnectionString =>
            $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={GetDatabasePath()};";

        public static void EnsureDatabaseReady()
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
            }
        }

        private static DateTime CleanDate(DateTime dt) =>
            new DateTime(dt.Year, dt.Month, dt.Day, dt.Hour, dt.Minute, dt.Second);

        private static void AddCurrencyParam(OleDbCommand cmd, string name, decimal val)
        {
            var p = cmd.Parameters.Add(name, OleDbType.Currency);
            p.Value = val;
        }

        private static void AddDateParam(OleDbCommand cmd, string name, DateTime val)
        {
            var p = cmd.Parameters.Add(name, OleDbType.Date);
            p.Value = CleanDate(val);
        }

        private static Kullanici MapKullanici(OleDbDataReader r)
        {
            return new Kullanici
            {
                Id = Convert.ToInt32(r["Id"]),
                TCKimlik = r["TCKimlik"].ToString(),
                AdSoyad = r["AdSoyad"].ToString(),
                Telefon = r["Telefon"] == DBNull.Value ? "" : r["Telefon"].ToString(),
                Sifre = r["Sifre"].ToString(),
                HesapNo = r["HesapNo"].ToString(),
                IBAN = r["IBAN"].ToString(),
                Bakiye = r["Bakiye"] == DBNull.Value ? 0m : Convert.ToDecimal(r["Bakiye"]),
                Rol = r["Rol"].ToString(),
                Durum = r["Durum"].ToString(),
                HataliGirisSayisi = r["HataliGirisSayisi"] == DBNull.Value ? 0 : Convert.ToInt32(r["HataliGirisSayisi"]),
                KayitTarihi = r["KayitTarihi"] == DBNull.Value ? DateTime.Now : Convert.ToDateTime(r["KayitTarihi"])
            };
        }

        private static Islem MapIslem(OleDbDataReader r)
        {
            return new Islem
            {
                Id = Convert.ToInt32(r["Id"]),
                GonderenHesapNo = r["GonderenHesapNo"].ToString(),
                AliciHesapNo = r["AliciHesapNo"].ToString(),
                IslemTuru = r["IslemTuru"].ToString(),
                Tutar = Convert.ToDecimal(r["Tutar"]),
                Aciklama = r["Aciklama"] == DBNull.Value ? "" : r["Aciklama"].ToString(),
                Tarih = Convert.ToDateTime(r["Tarih"])
            };
        }

        public static GirisSonucu GirisYap(string tcKimlik, string sifre)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                Kullanici user = null;

                using (var cmd = new OleDbCommand("SELECT * FROM Kullanicilar WHERE TCKimlik = ?", conn))
                {
                    cmd.Parameters.AddWithValue("p1", tcKimlik.Trim());
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read()) user = MapKullanici(r);
                    }
                }

                if (user == null)
                    return new GirisSonucu { Basarili = false, Mesaj = "Bu TC Kimlik Numarasına ait kayıt bulunamadı." };

                if (user.Durum == "Blokeli")
                    return new GirisSonucu { Basarili = false, Mesaj = "Hesabınız hatalı şifre girişi nedeniyle BLOKELİDİR.\nLütfen Banka Personeli veya Yönetici ile iletişime geçiniz." };

                if (user.Durum == "OnayBekliyor")
                    return new GirisSonucu { Basarili = false, Mesaj = "Hesabınız henüz onaylanmamıştır.\nBanka Personeli veya Yönetici onayından sonra giriş yapabilirsiniz." };

                if (user.Durum == "Pasif")
                    return new GirisSonucu { Basarili = false, Mesaj = "Hesabınız pasif durumdadır. Lütfen şubenizle iletişime geçiniz." };

                if (user.Sifre != sifre)
                {
                    int yeniHatali = user.HataliGirisSayisi + 1;
                    string yeniDurum = yeniHatali >= 3 ? "Blokeli" : user.Durum;

                    using (var upd = new OleDbCommand("UPDATE Kullanicilar SET HataliGirisSayisi = ?, Durum = ? WHERE Id = ?", conn))
                    {
                        upd.Parameters.AddWithValue("p1", yeniHatali);
                        upd.Parameters.AddWithValue("p2", yeniDurum);
                        upd.Parameters.AddWithValue("p3", user.Id);
                        upd.ExecuteNonQuery();
                    }

                    if (yeniHatali >= 3)
                    {
                        return new GirisSonucu
                        {
                            Basarili = false,
                            Mesaj = "3 kez hatalı şifre girdiniz! Güvenliğiniz için hesabınız BLOKE edildi.\nBanka Personeli veya Yönetici blokenizi kaldırabilir."
                        };
                    }

                    return new GirisSonucu
                    {
                        Basarili = false,
                        Mesaj = $"Hatalı şifre! Kalan deneme hakkınız: {3 - yeniHatali}"
                    };
                }

                if (user.HataliGirisSayisi > 0)
                {
                    using (var reset = new OleDbCommand("UPDATE Kullanicilar SET HataliGirisSayisi = 0 WHERE Id = ?", conn))
                    {
                        reset.Parameters.AddWithValue("p1", user.Id);
                        reset.ExecuteNonQuery();
                    }
                    user.HataliGirisSayisi = 0;
                }

                return new GirisSonucu { Basarili = true, Kullanici = user, Mesaj = "Giriş başarılı." };
            }
        }

        public static string YeniHesapOlustur(
            string tcKimlik,
            string adSoyad,
            string telefon,
            string sifre,
            string rol = "Musteri",
            string durum = "OnayBekliyor",
            decimal baslangicBakiye = 0m)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();

                using (var chk = new OleDbCommand("SELECT COUNT(*) FROM Kullanicilar WHERE TCKimlik = ?", conn))
                {
                    chk.Parameters.AddWithValue("p1", tcKimlik.Trim());
                    if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                        throw new InvalidOperationException("Bu TC Kimlik Numarası ile zaten bir hesap mevcut.");
                }

                int nextSeq = 100001;
                using (var maxCmd = new OleDbCommand("SELECT COUNT(*) FROM Kullanicilar", conn))
                {
                    nextSeq += Convert.ToInt32(maxCmd.ExecuteScalar()) + new Random().Next(10, 99);
                }

                string hesapNo = $"TIB-{nextSeq}";
                string iban = $"TR10 0009 9000 0000 0000 {nextSeq:0000 00}";

                using (var cmd = new OleDbCommand(
                    "INSERT INTO Kullanicilar (TCKimlik, AdSoyad, Telefon, Sifre, HesapNo, IBAN, Bakiye, Rol, Durum, HataliGirisSayisi, KayitTarihi) " +
                    "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, 0, ?)", conn))
                {
                    cmd.Parameters.AddWithValue("p1", tcKimlik.Trim());
                    cmd.Parameters.AddWithValue("p2", adSoyad.Trim());
                    cmd.Parameters.AddWithValue("p3", telefon.Trim());
                    cmd.Parameters.AddWithValue("p4", sifre);
                    cmd.Parameters.AddWithValue("p5", hesapNo);
                    cmd.Parameters.AddWithValue("p6", iban);
                    AddCurrencyParam(cmd, "p7", baslangicBakiye);
                    cmd.Parameters.AddWithValue("p8", rol);
                    cmd.Parameters.AddWithValue("p9", durum);
                    AddDateParam(cmd, "p10", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }

                return hesapNo;
            }
        }

        public static Kullanici GetirKullaniciById(int id)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("SELECT * FROM Kullanicilar WHERE Id = ?", conn))
                {
                    cmd.Parameters.AddWithValue("p1", id);
                    using (var r = cmd.ExecuteReader())
                    {
                        return r.Read() ? MapKullanici(r) : null;
                    }
                }
            }
        }

        private static string NormalizeHesapVeyaIban(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            return input.Replace(" ", "").Trim().ToUpperInvariant();
        }

        private static string NormalizeAdSoyad(string adSoyad)
        {
            if (string.IsNullOrWhiteSpace(adSoyad)) return string.Empty;
            return string.Join(" ", adSoyad.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }

        public static Kullanici GetirKullaniciByHesapNoVeyaIban(string hedef)
        {
            string clean = NormalizeHesapVeyaIban(hedef);
            if (string.IsNullOrEmpty(clean)) return null;

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("SELECT * FROM Kullanicilar WHERE HesapNo = ? OR IBAN = ?", conn))
                {
                    cmd.Parameters.AddWithValue("p1", clean);
                    cmd.Parameters.AddWithValue("p2", clean);
                    using (var r = cmd.ExecuteReader())
                    {
                        return r.Read() ? MapKullanici(r) : null;
                    }
                }
            }
        }

        public static List<Kullanici> TumKullanicilariGetir(string rolFiltre = null, string arama = null)
        {
            var list = new List<Kullanici>();
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Kullanicilar WHERE 1=1";
                var cmd = new OleDbCommand { Connection = conn };

                if (!string.IsNullOrEmpty(rolFiltre) && rolFiltre != "Tümü")
                {
                    sql += " AND Rol = ?";
                    cmd.Parameters.AddWithValue("pRol", rolFiltre);
                }

                if (!string.IsNullOrWhiteSpace(arama))
                {
                    sql += " AND (AdSoyad LIKE ? OR TCKimlik LIKE ? OR HesapNo LIKE ?)";
                    string like = "%" + arama.Trim() + "%";
                    cmd.Parameters.AddWithValue("pA1", like);
                    cmd.Parameters.AddWithValue("pA2", like);
                    cmd.Parameters.AddWithValue("pA3", like);
                }

                sql += " ORDER BY Id DESC";
                cmd.CommandText = sql;

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(MapKullanici(r));
                }
            }
            return list;
        }

        public static void ParaYatir(int kullaniciId, decimal tutar, string aciklama)
        {
            if (tutar <= 0) throw new ArgumentException("Tutar sıfırdan büyük olmalıdır.");

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    Kullanici u = null;
                    using (var get = new OleDbCommand("SELECT * FROM Kullanicilar WHERE Id = ?", conn, tx))
                    {
                        get.Parameters.AddWithValue("p1", kullaniciId);
                        using (var r = get.ExecuteReader())
                            if (r.Read()) u = MapKullanici(r);
                    }
                    if (u == null) throw new InvalidOperationException("Hesap bulunamadı.");

                    using (var upd = new OleDbCommand("UPDATE Kullanicilar SET Bakiye = Bakiye + ? WHERE Id = ?", conn, tx))
                    {
                        AddCurrencyParam(upd, "p1", tutar);
                        upd.Parameters.AddWithValue("p2", kullaniciId);
                        upd.ExecuteNonQuery();
                    }

                    using (var ins = new OleDbCommand(
                        "INSERT INTO Islemler (GonderenHesapNo, AliciHesapNo, IslemTuru, Tutar, Aciklama, Tarih) VALUES (?, ?, 'Para Yatırma', ?, ?, ?)",
                        conn, tx))
                    {
                        ins.Parameters.AddWithValue("p1", u.HesapNo);
                        ins.Parameters.AddWithValue("p2", u.HesapNo);
                        AddCurrencyParam(ins, "p3", tutar);
                        ins.Parameters.AddWithValue("p4", string.IsNullOrWhiteSpace(aciklama) ? "Hesaba para yatırma" : aciklama.Trim());
                        AddDateParam(ins, "p5", DateTime.Now);
                        ins.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
            }
        }

        public static void ParaCek(int kullaniciId, decimal tutar, string aciklama)
        {
            if (tutar <= 0) throw new ArgumentException("Tutar sıfırdan büyük olmalıdır.");

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    Kullanici u = null;
                    using (var get = new OleDbCommand("SELECT * FROM Kullanicilar WHERE Id = ?", conn, tx))
                    {
                        get.Parameters.AddWithValue("p1", kullaniciId);
                        using (var r = get.ExecuteReader())
                            if (r.Read()) u = MapKullanici(r);
                    }
                    if (u == null) throw new InvalidOperationException("Hesap bulunamadı.");
                    if (u.Bakiye < tutar) throw new InvalidOperationException("Yetersiz bakiye!");

                    using (var upd = new OleDbCommand("UPDATE Kullanicilar SET Bakiye = Bakiye - ? WHERE Id = ?", conn, tx))
                    {
                        AddCurrencyParam(upd, "p1", tutar);
                        upd.Parameters.AddWithValue("p2", kullaniciId);
                        upd.ExecuteNonQuery();
                    }

                    using (var ins = new OleDbCommand(
                        "INSERT INTO Islemler (GonderenHesapNo, AliciHesapNo, IslemTuru, Tutar, Aciklama, Tarih) VALUES (?, ?, 'Para Çekme', ?, ?, ?)",
                        conn, tx))
                    {
                        ins.Parameters.AddWithValue("p1", u.HesapNo);
                        ins.Parameters.AddWithValue("p2", u.HesapNo);
                        AddCurrencyParam(ins, "p3", tutar);
                        ins.Parameters.AddWithValue("p4", string.IsNullOrWhiteSpace(aciklama) ? "Hesaptan para çekme" : aciklama.Trim());
                        AddDateParam(ins, "p5", DateTime.Now);
                        ins.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
            }
        }

        public static void HavaleYap(int gonderenId, string aliciHesapVeyaIban, string aliciAdSoyad, decimal tutar, string aciklama)
        {
            if (tutar <= 0) throw new ArgumentException("Transfer tutarı sıfırdan büyük olmalıdır.");
            string normalizedIban = NormalizeHesapVeyaIban(aliciHesapVeyaIban);
            if (string.IsNullOrEmpty(normalizedIban))
                throw new ArgumentException("Alıcı IBAN veya Hesap No girilmelidir.");

            string normalizedAd = NormalizeAdSoyad(aliciAdSoyad);
            if (string.IsNullOrEmpty(normalizedAd))
                throw new ArgumentException("Alıcı Adı Soyadı girilmelidir.");

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var tx = conn.BeginTransaction())
                {
                    Kullanici gonderen = null;
                    using (var get = new OleDbCommand("SELECT * FROM Kullanicilar WHERE Id = ?", conn, tx))
                    {
                        get.Parameters.AddWithValue("p1", gonderenId);
                        using (var r = get.ExecuteReader())
                            if (r.Read()) gonderen = MapKullanici(r);
                    }

                    Kullanici alici = null;
                    using (var getA = new OleDbCommand("SELECT * FROM Kullanicilar WHERE HesapNo = ? OR IBAN = ?", conn, tx))
                    {
                        getA.Parameters.AddWithValue("p1", normalizedIban);
                        getA.Parameters.AddWithValue("p2", normalizedIban);
                        using (var r = getA.ExecuteReader())
                            if (r.Read()) alici = MapKullanici(r);
                    }

                    if (gonderen == null) throw new InvalidOperationException("Gönderen hesap bulunamadı.");
                    if (alici == null) throw new InvalidOperationException("Girilen IBAN veya Hesap No sistemde kayıtlı değil. Transfer gerçekleştirilemedi.");
                    if (alici.Id == gonderen.Id) throw new InvalidOperationException("Kendi hesabınıza havale yapamazsınız.");
                    if (alici.Durum != "Aktif") throw new InvalidOperationException("Alıcı hesap aktif değil.");

                    var trCulture = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");
                    if (!string.Equals(NormalizeAdSoyad(alici.AdSoyad), normalizedAd, StringComparison.OrdinalIgnoreCase) &&
                        string.Compare(NormalizeAdSoyad(alici.AdSoyad), normalizedAd, trCulture, System.Globalization.CompareOptions.IgnoreCase) != 0)
                    {
                        throw new InvalidOperationException("Alıcı Adı Soyadı, IBAN sahibi ile eşleşmiyor. Lütfen kontrol ediniz.");
                    }

                    if (gonderen.Bakiye < tutar) throw new InvalidOperationException("Yetersiz bakiye!");

                    using (var upd1 = new OleDbCommand("UPDATE Kullanicilar SET Bakiye = Bakiye - ? WHERE Id = ?", conn, tx))
                    {
                        AddCurrencyParam(upd1, "p1", tutar);
                        upd1.Parameters.AddWithValue("p2", gonderen.Id);
                        upd1.ExecuteNonQuery();
                    }

                    using (var upd2 = new OleDbCommand("UPDATE Kullanicilar SET Bakiye = Bakiye + ? WHERE Id = ?", conn, tx))
                    {
                        AddCurrencyParam(upd2, "p1", tutar);
                        upd2.Parameters.AddWithValue("p2", alici.Id);
                        upd2.ExecuteNonQuery();
                    }

                    using (var ins = new OleDbCommand(
                        "INSERT INTO Islemler (GonderenHesapNo, AliciHesapNo, IslemTuru, Tutar, Aciklama, Tarih) VALUES (?, ?, 'Havale/EFT', ?, ?, ?)",
                        conn, tx))
                    {
                        ins.Parameters.AddWithValue("p1", gonderen.HesapNo);
                        ins.Parameters.AddWithValue("p2", alici.HesapNo);
                        AddCurrencyParam(ins, "p3", tutar);
                        ins.Parameters.AddWithValue("p4", string.IsNullOrWhiteSpace(aciklama) ? $"{alici.AdSoyad} hesabına transfer" : aciklama.Trim());
                        AddDateParam(ins, "p5", DateTime.Now);
                        ins.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
            }
        }

        public static List<Islem> HesapHareketleriGetir(string hesapNo, string islemTuruFiltre = null)
        {
            var list = new List<Islem>();
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Islemler WHERE (GonderenHesapNo = ? OR AliciHesapNo = ?)";
                var cmd = new OleDbCommand { Connection = conn };
                cmd.Parameters.AddWithValue("p1", hesapNo);
                cmd.Parameters.AddWithValue("p2", hesapNo);

                if (!string.IsNullOrEmpty(islemTuruFiltre) && islemTuruFiltre != "Tümü")
                {
                    sql += " AND IslemTuru = ?";
                    cmd.Parameters.AddWithValue("p3", islemTuruFiltre);
                }

                sql += " ORDER BY Tarih DESC, Id DESC";
                cmd.CommandText = sql;

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(MapIslem(r));
                }
            }
            return list;
        }

        public static List<Islem> TumIslemleriGetir(string islemTuruFiltre = null)
        {
            var list = new List<Islem>();
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Islemler WHERE 1=1";
                var cmd = new OleDbCommand { Connection = conn };

                if (!string.IsNullOrEmpty(islemTuruFiltre) && islemTuruFiltre != "Tümü")
                {
                    sql += " AND IslemTuru = ?";
                    cmd.Parameters.AddWithValue("p1", islemTuruFiltre);
                }

                sql += " ORDER BY Tarih DESC, Id DESC";
                cmd.CommandText = sql;

                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read()) list.Add(MapIslem(r));
                }
            }
            return list;
        }

        public static void DurumGuncelle(int kullaniciId, string yeniDurum)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("UPDATE Kullanicilar SET Durum = ? WHERE Id = ?", conn))
                {
                    cmd.Parameters.AddWithValue("p1", yeniDurum);
                    cmd.Parameters.AddWithValue("p2", kullaniciId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void BlokeKaldirVeSifreSifirla(int kullaniciId, string yeniSifre)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(
                    "UPDATE Kullanicilar SET Durum = 'Aktif', HataliGirisSayisi = 0, Sifre = ? WHERE Id = ?", conn))
                {
                    cmd.Parameters.AddWithValue("p1", yeniSifre);
                    cmd.Parameters.AddWithValue("p2", kullaniciId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void KullaniciGuncelle(Kullanici u)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(
                    "UPDATE Kullanicilar SET AdSoyad = ?, Telefon = ?, Sifre = ?, Bakiye = ?, Rol = ?, Durum = ?, HataliGirisSayisi = ? WHERE Id = ?",
                    conn))
                {
                    cmd.Parameters.AddWithValue("p1", u.AdSoyad.Trim());
                    cmd.Parameters.AddWithValue("p2", u.Telefon.Trim());
                    cmd.Parameters.AddWithValue("p3", u.Sifre);
                    AddCurrencyParam(cmd, "p4", u.Bakiye);
                    cmd.Parameters.AddWithValue("p5", u.Rol);
                    cmd.Parameters.AddWithValue("p6", u.Durum);
                    cmd.Parameters.AddWithValue("p7", u.HataliGirisSayisi);
                    cmd.Parameters.AddWithValue("p8", u.Id);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void KullaniciSil(int kullaniciId)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("DELETE FROM Kullanicilar WHERE Id = ?", conn))
                {
                    cmd.Parameters.AddWithValue("p1", kullaniciId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static BankaIstatistik BankaOzetIstatistikleri()
        {
            var st = new BankaIstatistik();
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var c = new OleDbCommand("SELECT COUNT(*) FROM Kullanicilar WHERE Rol = 'Musteri'", conn))
                    st.ToplamMusteri = Convert.ToInt32(c.ExecuteScalar());
                using (var c = new OleDbCommand("SELECT COUNT(*) FROM Kullanicilar WHERE Rol = 'Personel'", conn))
                    st.ToplamPersonel = Convert.ToInt32(c.ExecuteScalar());
                using (var c = new OleDbCommand("SELECT COUNT(*) FROM Kullanicilar WHERE Durum = 'OnayBekliyor'", conn))
                    st.OnayBekleyen = Convert.ToInt32(c.ExecuteScalar());
                using (var c = new OleDbCommand("SELECT COUNT(*) FROM Kullanicilar WHERE Durum = 'Blokeli'", conn))
                    st.BlokeliHesap = Convert.ToInt32(c.ExecuteScalar());
                using (var c = new OleDbCommand("SELECT SUM(Bakiye) FROM Kullanicilar WHERE Rol = 'Musteri'", conn))
                {
                    object val = c.ExecuteScalar();
                    st.ToplamMevduat = (val == null || val == DBNull.Value) ? 0m : Convert.ToDecimal(val);
                }
                using (var c = new OleDbCommand("SELECT COUNT(*) FROM Islemler", conn))
                    st.ToplamIslem = Convert.ToInt32(c.ExecuteScalar());
            }
            return st;
        }
    }
}
