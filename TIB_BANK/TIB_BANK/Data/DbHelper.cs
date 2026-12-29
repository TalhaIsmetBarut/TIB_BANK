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

    public class HesapTalebiDto
    {
        public int Id { get; set; }
        public int KullaniciId { get; set; }
        public string AdSoyad { get; set; }
        public string TCKimlik { get; set; }
        public string HesapNo { get; set; }
        public string HesapTuru { get; set; }
        public string Durum { get; set; }
        public DateTime Tarih { get; set; }
    }

    public class AktiviteLog
    {
        public int Id { get; set; }
        public string YapanKisi { get; set; }
        public string Rol { get; set; }
        public string Eylem { get; set; }
        public string Detay { get; set; }
        public DateTime Tarih { get; set; }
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
                var schema = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, "KayitliAlicilar", "TABLE" });
                if (schema == null || schema.Rows.Count == 0)
                {
                    using (var cmd = new OleDbCommand(
                        "CREATE TABLE KayitliAlicilar (Id AUTOINCREMENT PRIMARY KEY, SahipId INTEGER NOT NULL, AliciAd TEXT(100) NOT NULL, AliciHesapNo TEXT(16) NOT NULL, AliciIBAN TEXT(32) NOT NULL)",
                        conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                var schema2 = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, "HesapTalepleri", "TABLE" });
                if (schema2 == null || schema2.Rows.Count == 0)
                {
                    using (var cmd = new OleDbCommand(
                        "CREATE TABLE HesapTalepleri (Id AUTOINCREMENT PRIMARY KEY, KullaniciId INTEGER NOT NULL, HesapTuru TEXT(50) NOT NULL, Durum TEXT(20) NOT NULL, Tarih DATETIME NOT NULL)",
                        conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                var schema3 = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, "AktiviteLoglari", "TABLE" });
                if (schema3 == null || schema3.Rows.Count == 0)
                {
                    using (var cmd = new OleDbCommand(
                        "CREATE TABLE AktiviteLoglari (Id AUTOINCREMENT PRIMARY KEY, YapanKisi TEXT(100) NOT NULL, Rol TEXT(20) NOT NULL, Eylem TEXT(60) NOT NULL, Detay TEXT(255), Tarih DATETIME NOT NULL)",
                        conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                var schema4 = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, "KayitliFaturalar", "TABLE" });
                if (schema4 == null || schema4.Rows.Count == 0)
                {
                    using (var cmd = new OleDbCommand(
                        "CREATE TABLE KayitliFaturalar (Id AUTOINCREMENT PRIMARY KEY, SahipId INTEGER NOT NULL, FaturaTuru TEXT(60) NOT NULL, AboneNo TEXT(40) NOT NULL)",
                        conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }
                var cols = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, new object[] { null, null, "Kullanicilar", "Ad" });
                if (cols == null || cols.Rows.Count == 0)
                {
                    using (var c1 = new OleDbCommand("ALTER TABLE Kullanicilar ADD COLUMN Ad TEXT(50)", conn)) c1.ExecuteNonQuery();
                    using (var c2 = new OleDbCommand("ALTER TABLE Kullanicilar ADD COLUMN Soyad TEXT(50)", conn)) c2.ExecuteNonQuery();

                    var rows = new List<(int id, string full)>();
                    using (var sel = new OleDbCommand("SELECT Id, AdSoyad FROM Kullanicilar", conn))
                    using (var r = sel.ExecuteReader())
                    {
                        while (r.Read()) rows.Add((Convert.ToInt32(r["Id"]), r["AdSoyad"].ToString().Trim()));
                    }
                    foreach (var row in rows)
                    {
                        int lastSpace = row.full.LastIndexOf(' ');
                        string ad = lastSpace > 0 ? row.full.Substring(0, lastSpace).Trim() : row.full;
                        string soyad = lastSpace > 0 ? row.full.Substring(lastSpace + 1).Trim() : "";
                        using (var upd = new OleDbCommand("UPDATE Kullanicilar SET Ad = ?, Soyad = ? WHERE Id = ?", conn))
                        {
                            upd.Parameters.AddWithValue("p1", ad);
                            upd.Parameters.AddWithValue("p2", soyad);
                            upd.Parameters.AddWithValue("p3", row.id);
                            upd.ExecuteNonQuery();
                        }
                    }
                }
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
            string full = r["AdSoyad"].ToString();
            string ad = "", soyad = "";
            try { ad = r["Ad"] == DBNull.Value ? "" : r["Ad"].ToString(); } catch { }
            try { soyad = r["Soyad"] == DBNull.Value ? "" : r["Soyad"].ToString(); } catch { }
            if (string.IsNullOrEmpty(ad) && !string.IsNullOrEmpty(full))
            {
                int sp = full.LastIndexOf(' ');
                ad = sp > 0 ? full.Substring(0, sp).Trim() : full;
                soyad = sp > 0 ? full.Substring(sp + 1).Trim() : "";
            }
            return new Kullanici
            {
                Id = Convert.ToInt32(r["Id"]),
                TCKimlik = r["TCKimlik"].ToString(),
                Ad = ad,
                Soyad = soyad,
                AdSoyad = full,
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

                string adSoyadTrim = adSoyad.Trim();
                int spIdx = adSoyadTrim.LastIndexOf(' ');
                string adPart = spIdx > 0 ? adSoyadTrim.Substring(0, spIdx).Trim() : adSoyadTrim;
                string soyadPart = spIdx > 0 ? adSoyadTrim.Substring(spIdx + 1).Trim() : "";

                using (var cmd = new OleDbCommand(
                    "INSERT INTO Kullanicilar (TCKimlik, Ad, Soyad, AdSoyad, Telefon, Sifre, HesapNo, IBAN, Bakiye, Rol, Durum, HataliGirisSayisi, KayitTarihi) " +
                    "VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, 0, ?)", conn))
                {
                    cmd.Parameters.AddWithValue("p1", tcKimlik.Trim());
                    cmd.Parameters.AddWithValue("p2", adPart);
                    cmd.Parameters.AddWithValue("p3", soyadPart);
                    cmd.Parameters.AddWithValue("p4", adSoyadTrim);
                    cmd.Parameters.AddWithValue("p5", telefon.Trim());
                    cmd.Parameters.AddWithValue("p6", sifre);
                    cmd.Parameters.AddWithValue("p7", hesapNo);
                    cmd.Parameters.AddWithValue("p8", iban);
                    AddCurrencyParam(cmd, "p9", baslangicBakiye);
                    cmd.Parameters.AddWithValue("p10", rol);
                    cmd.Parameters.AddWithValue("p11", durum);
                    AddDateParam(cmd, "p12", DateTime.Now);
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

        public static Kullanici GetirKullaniciByTcVeyaHesapNo(string sorgu)
        {
            if (string.IsNullOrWhiteSpace(sorgu)) return null;
            string clean = sorgu.Trim();
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("SELECT * FROM Kullanicilar WHERE TCKimlik = ? OR HesapNo = ?", conn))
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

        public static Kullanici GetirKullaniciByHesapNoVeyaIban(string hedef)
        {
            if (string.IsNullOrWhiteSpace(hedef)) return null;
            string clean = hedef.Trim();
            string noSpace = clean.Replace(" ", "");

            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("SELECT * FROM Kullanicilar WHERE HesapNo = ? OR IBAN = ?", conn))
                {
                    cmd.Parameters.AddWithValue("p1", clean);
                    cmd.Parameters.AddWithValue("p2", clean);
                    using (var r = cmd.ExecuteReader())
                    {
                        if (r.Read()) return MapKullanici(r);
                    }
                }

                using (var cmdAll = new OleDbCommand("SELECT * FROM Kullanicilar", conn))
                using (var r = cmdAll.ExecuteReader())
                {
                    while (r.Read())
                    {
                        var u = MapKullanici(r);
                        if (u.HesapNo.Equals(clean, StringComparison.OrdinalIgnoreCase) ||
                            u.IBAN.Replace(" ", "").Equals(noSpace, StringComparison.OrdinalIgnoreCase))
                        {
                            return u;
                        }
                    }
                }
            }
            return null;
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
                    sql += " AND (Ad LIKE ? OR Soyad LIKE ? OR AdSoyad LIKE ? OR TCKimlik LIKE ? OR HesapNo LIKE ?)";
                    string like = "%" + arama.Trim() + "%";
                    cmd.Parameters.AddWithValue("pA1", like);
                    cmd.Parameters.AddWithValue("pA2", like);
                    cmd.Parameters.AddWithValue("pA3", like);
                    cmd.Parameters.AddWithValue("pA4", like);
                    cmd.Parameters.AddWithValue("pA5", like);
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

        public static void FaturaOde(int kullaniciId, decimal tutar, string aciklama)
        {
            if (tutar <= 0) throw new ArgumentException("Fatura tutarı sıfırdan büyük olmalıdır.");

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
                        "INSERT INTO Islemler (GonderenHesapNo, AliciHesapNo, IslemTuru, Tutar, Aciklama, Tarih) VALUES (?, 'FATURA', 'Fatura Ödeme', ?, ?, ?)",
                        conn, tx))
                    {
                        ins.Parameters.AddWithValue("p1", u.HesapNo);
                        AddCurrencyParam(ins, "p2", tutar);
                        ins.Parameters.AddWithValue("p3", string.IsNullOrWhiteSpace(aciklama) ? "Fatura ödemesi" : aciklama.Trim());
                        AddDateParam(ins, "p4", DateTime.Now);
                        ins.ExecuteNonQuery();
                    }

                    tx.Commit();
                }
            }
        }

        public static string KayitliAboneGetir(int sahipId, string faturaTuru)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("SELECT TOP 1 AboneNo FROM KayitliFaturalar WHERE SahipId = ? AND FaturaTuru = ? ORDER BY Id DESC", conn))
                {
                    cmd.Parameters.AddWithValue("p1", sahipId);
                    cmd.Parameters.AddWithValue("p2", faturaTuru);
                    object val = cmd.ExecuteScalar();
                    return val == null || val == DBNull.Value ? "" : val.ToString();
                }
            }
        }

        public static void KayitliAboneKaydet(int sahipId, string faturaTuru, string aboneNo)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var del = new OleDbCommand("DELETE FROM KayitliFaturalar WHERE SahipId = ? AND FaturaTuru = ?", conn))
                {
                    del.Parameters.AddWithValue("p1", sahipId);
                    del.Parameters.AddWithValue("p2", faturaTuru);
                    del.ExecuteNonQuery();
                }
                using (var ins = new OleDbCommand("INSERT INTO KayitliFaturalar (SahipId, FaturaTuru, AboneNo) VALUES (?, ?, ?)", conn))
                {
                    ins.Parameters.AddWithValue("p1", sahipId);
                    ins.Parameters.AddWithValue("p2", faturaTuru);
                    ins.Parameters.AddWithValue("p3", aboneNo.Trim());
                    ins.ExecuteNonQuery();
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

        public static decimal KomisyonHesapla(decimal tutar)
        {
            if (tutar <= 0) return 0m;
            if (tutar <= 1000m) return 4.50m;
            if (tutar <= 50000m) return 9.00m;
            return 25.00m;
        }

        public static void HavaleYap(int gonderenId, string aliciHesapVeyaIban, decimal tutar, string aciklama)
        {
            if (tutar <= 0) throw new ArgumentException("Transfer tutarı sıfırdan büyük olmalıdır.");
            decimal komisyon = KomisyonHesapla(tutar);
            decimal toplamKesinti = tutar + komisyon;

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
                        getA.Parameters.AddWithValue("p1", aliciHesapVeyaIban.Trim());
                        getA.Parameters.AddWithValue("p2", aliciHesapVeyaIban.Trim());
                        using (var r = getA.ExecuteReader())
                            if (r.Read()) alici = MapKullanici(r);
                    }

                    if (gonderen == null) throw new InvalidOperationException("Gönderen hesap bulunamadı.");
                    if (alici == null) throw new InvalidOperationException("Alıcı Hesap No veya IBAN bulunamadı.");
                    if (alici.Id == gonderen.Id) throw new InvalidOperationException("Kendi hesabınıza havale yapamazsınız.");
                    if (alici.Durum != "Aktif") throw new InvalidOperationException("Alıcı hesap aktif değil.");
                    if (gonderen.Bakiye < toplamKesinti)
                        throw new InvalidOperationException($"Yetersiz bakiye! (Transfer: {tutar:N2} ₺ + Komisyon: {komisyon:N2} ₺ = Toplam: {toplamKesinti:N2} ₺)");

                    using (var upd1 = new OleDbCommand("UPDATE Kullanicilar SET Bakiye = Bakiye - ? WHERE Id = ?", conn, tx))
                    {
                        AddCurrencyParam(upd1, "p1", toplamKesinti);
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

                    if (komisyon > 0)
                    {
                        using (var insK = new OleDbCommand(
                            "INSERT INTO Islemler (GonderenHesapNo, AliciHesapNo, IslemTuru, Tutar, Aciklama, Tarih) VALUES (?, 'TIB-BANK', 'Komisyon', ?, ?, ?)",
                            conn, tx))
                        {
                            insK.Parameters.AddWithValue("p1", gonderen.HesapNo);
                            AddCurrencyParam(insK, "p2", komisyon);
                            insK.Parameters.AddWithValue("p3", $"{alici.HesapNo} transfer işlem ücreti");
                            AddDateParam(insK, "p4", DateTime.Now);
                            insK.ExecuteNonQuery();
                        }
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

        public static List<Kullanici> KayitliAlicilariGetir(int sahipId)
        {
            var list = new List<Kullanici>();
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("SELECT * FROM KayitliAlicilar WHERE SahipId = ? ORDER BY Id DESC", conn))
                {
                    cmd.Parameters.AddWithValue("p1", sahipId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add(new Kullanici
                            {
                                Id = Convert.ToInt32(r["Id"]),
                                AdSoyad = r["AliciAd"].ToString(),
                                HesapNo = r["AliciHesapNo"].ToString(),
                                IBAN = r["AliciIBAN"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static bool KayitliAliciVarMi(int sahipId, string hesapNo)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("SELECT COUNT(*) FROM KayitliAlicilar WHERE SahipId = ? AND AliciHesapNo = ?", conn))
                {
                    cmd.Parameters.AddWithValue("p1", sahipId);
                    cmd.Parameters.AddWithValue("p2", hesapNo);
                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        public static void KayitliAliciEkle(int sahipId, Kullanici alici)
        {
            if (alici == null || KayitliAliciVarMi(sahipId, alici.HesapNo)) return;
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(
                    "INSERT INTO KayitliAlicilar (SahipId, AliciAd, AliciHesapNo, AliciIBAN) VALUES (?, ?, ?, ?)", conn))
                {
                    cmd.Parameters.AddWithValue("p1", sahipId);
                    cmd.Parameters.AddWithValue("p2", alici.AdSoyad);
                    cmd.Parameters.AddWithValue("p3", alici.HesapNo);
                    cmd.Parameters.AddWithValue("p4", alici.IBAN);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void HesapTalebiOlustur(int kullaniciId, string hesapTuru)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand(
                    "INSERT INTO HesapTalepleri (KullaniciId, HesapTuru, Durum, Tarih) VALUES (?, ?, 'OnayBekliyor', ?)", conn))
                {
                    cmd.Parameters.AddWithValue("p1", kullaniciId);
                    cmd.Parameters.AddWithValue("p2", hesapTuru);
                    AddDateParam(cmd, "p3", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<string> HesapTalepleriniGetir(int kullaniciId)
        {
            var list = new List<string>();
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("SELECT * FROM HesapTalepleri WHERE KullaniciId = ? ORDER BY Id DESC", conn))
                {
                    cmd.Parameters.AddWithValue("p1", kullaniciId);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            list.Add($"{r["HesapTuru"]} — {r["Durum"]} ({Convert.ToDateTime(r["Tarih"]):dd.MM.yyyy})");
                        }
                    }
                }
            }
            return list;
        }

        public static List<HesapTalebiDto> TumHesapTalepleriniGetir()
        {
            var list = new List<HesapTalebiDto>();
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                string sql =
                    "SELECT t.Id, t.KullaniciId, k.AdSoyad, k.TCKimlik, k.HesapNo, t.HesapTuru, t.Durum, t.Tarih " +
                    "FROM HesapTalepleri t INNER JOIN Kullanicilar k ON t.KullaniciId = k.Id " +
                    "ORDER BY t.Id DESC";
                using (var cmd = new OleDbCommand(sql, conn))
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new HesapTalebiDto
                        {
                            Id = Convert.ToInt32(r["Id"]),
                            KullaniciId = Convert.ToInt32(r["KullaniciId"]),
                            AdSoyad = r["AdSoyad"].ToString(),
                            TCKimlik = r["TCKimlik"].ToString(),
                            HesapNo = r["HesapNo"].ToString(),
                            HesapTuru = r["HesapTuru"].ToString(),
                            Durum = r["Durum"].ToString(),
                            Tarih = Convert.ToDateTime(r["Tarih"])
                        });
                    }
                }
            }
            return list;
        }

        public static void HesapTalebiDurumGuncelle(int talepId, string yeniDurum)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new OleDbCommand("UPDATE HesapTalepleri SET Durum = ? WHERE Id = ?", conn))
                {
                    cmd.Parameters.AddWithValue("p1", yeniDurum);
                    cmd.Parameters.AddWithValue("p2", talepId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void LogEkle(string yapanKisi, string rol, string eylem, string detay)
        {
            try
            {
                using (var conn = new OleDbConnection(ConnectionString))
                {
                    conn.Open();
                    using (var cmd = new OleDbCommand(
                        "INSERT INTO AktiviteLoglari (YapanKisi, Rol, Eylem, Detay, Tarih) VALUES (?, ?, ?, ?, ?)", conn))
                    {
                        cmd.Parameters.AddWithValue("p1", yapanKisi ?? "Sistem");
                        cmd.Parameters.AddWithValue("p2", rol ?? "Sistem");
                        cmd.Parameters.AddWithValue("p3", eylem ?? "");
                        cmd.Parameters.AddWithValue("p4", detay ?? "");
                        AddDateParam(cmd, "p5", DateTime.Now);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        public static List<AktiviteLog> LoglariGetir(string rolFiltre = null)
        {
            var list = new List<AktiviteLog>();
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM AktiviteLoglari WHERE 1=1";
                var cmd = new OleDbCommand { Connection = conn };
                if (!string.IsNullOrEmpty(rolFiltre) && rolFiltre != "Tümü")
                {
                    sql += " AND Rol = ?";
                    cmd.Parameters.AddWithValue("p1", rolFiltre);
                }
                sql += " ORDER BY Id DESC";
                cmd.CommandText = sql;
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new AktiviteLog
                        {
                            Id = Convert.ToInt32(r["Id"]),
                            YapanKisi = r["YapanKisi"].ToString(),
                            Rol = r["Rol"].ToString(),
                            Eylem = r["Eylem"].ToString(),
                            Detay = r["Detay"] == DBNull.Value ? "" : r["Detay"].ToString(),
                            Tarih = Convert.ToDateTime(r["Tarih"])
                        });
                    }
                }
            }
            return list;
        }
    }
}
