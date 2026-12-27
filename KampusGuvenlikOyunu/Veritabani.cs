using System.Data;
using Microsoft.Data.Sqlite;

namespace KampusGuvenlikOyunu
{
    // SQLite veritabani islemlerini yapan sade yardimci sinif
    public static class Veritabani
    {
        // Veritabani dosyasi uygulamanin calistigi klasorde otomatik olusur
        private static readonly string DosyaYolu = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "kampus_guvenlik.db");
        private static readonly string BaglantiCumlesi = $"Data Source={DosyaYolu}";

        // Program acilirken tablolari olusturur (zaten varsa dokunmaz)
        public static void TablolariOlustur()
        {
            using (SqliteConnection baglanti = new SqliteConnection(BaglantiCumlesi))
            {
                baglanti.Open();

                // 1. Kullanicilar tablosu
                string kullaniciTabloSql = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        AdSoyad TEXT NOT NULL,
                        KullaniciAdi TEXT NOT NULL UNIQUE,
                        Sifre TEXT NOT NULL
                    );";

                using (SqliteCommand komut = new SqliteCommand(kullaniciTabloSql, baglanti))
                {
                    komut.ExecuteNonQuery();
                }

                // 2. OyunSkorlari tablosu
                string skorTabloSql = @"
                    CREATE TABLE IF NOT EXISTS OyunSkorlari (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciId INTEGER NOT NULL,
                        KullaniciAdi TEXT NOT NULL,
                        Seviye INTEGER NOT NULL,
                        Puan INTEGER NOT NULL,
                        DogruSayisi INTEGER NOT NULL,
                        YanlisSayisi INTEGER NOT NULL,
                        Tarih TEXT NOT NULL
                    );";

                using (SqliteCommand komut = new SqliteCommand(skorTabloSql, baglanti))
                {
                    komut.ExecuteNonQuery();
                }

                // Hizli test icin hic kullanici yoksa 1 adet ornek hesap ekle
                string sayimSql = "SELECT COUNT(*) FROM Kullanicilar;";
                using (SqliteCommand sayimKomut = new SqliteCommand(sayimSql, baglanti))
                {
                    long adet = (long)sayimKomut.ExecuteScalar();
                    if (adet == 0)
                    {
                        string ekleSql = "INSERT INTO Kullanicilar (AdSoyad, KullaniciAdi, Sifre) VALUES ('Demo Guvenlik', 'admin', '1234');";
                        using (SqliteCommand ekleKomut = new SqliteCommand(ekleSql, baglanti))
                        {
                            ekleKomut.ExecuteNonQuery();
                        }
                    }
                }
            }
        }

        // Yeni kullanici kaydi yapar. Kullanici adi zaten varsa false doner.
        public static bool KayitOl(string adSoyad, string kullaniciAdi, string sifre)
        {
            using (SqliteConnection baglanti = new SqliteConnection(BaglantiCumlesi))
            {
                baglanti.Open();

                // Ayni kullanici adi var mi kontrol et
                string kontrolSql = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @kadi;";
                using (SqliteCommand kontrolKomut = new SqliteCommand(kontrolSql, baglanti))
                {
                    kontrolKomut.Parameters.AddWithValue("@kadi", kullaniciAdi);
                    long varMi = (long)kontrolKomut.ExecuteScalar();
                    if (varMi > 0)
                    {
                        return false;
                    }
                }

                // Yeni kullaniciyi ekle
                string ekleSql = "INSERT INTO Kullanicilar (AdSoyad, KullaniciAdi, Sifre) VALUES (@ad, @kadi, @sifre);";
                using (SqliteCommand ekleKomut = new SqliteCommand(ekleSql, baglanti))
                {
                    ekleKomut.Parameters.AddWithValue("@ad", adSoyad);
                    ekleKomut.Parameters.AddWithValue("@kadi", kullaniciAdi);
                    ekleKomut.Parameters.AddWithValue("@sifre", sifre);
                    ekleKomut.ExecuteNonQuery();
                }

                return true;
            }
        }

        // Kullanici girisini dogrular
        public static bool GirisYap(string kullaniciAdi, string sifre, out int kullaniciId, out string adSoyad)
        {
            kullaniciId = 0;
            adSoyad = "";

            using (SqliteConnection baglanti = new SqliteConnection(BaglantiCumlesi))
            {
                baglanti.Open();

                string sql = "SELECT Id, AdSoyad FROM Kullanicilar WHERE KullaniciAdi = @kadi AND Sifre = @sifre;";
                using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@kadi", kullaniciAdi);
                    komut.Parameters.AddWithValue("@sifre", sifre);

                    using (SqliteDataReader okuyucu = komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            kullaniciId = okuyucu.GetInt32(0);
                            adSoyad = okuyucu.GetString(1);
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        // Biten oyunun skorunu veritabanina kaydeder
        public static void SkorKaydet(int kullaniciId, string kullaniciAdi, int seviye, int puan, int dogruSayisi, int yanlisSayisi)
        {
            using (SqliteConnection baglanti = new SqliteConnection(BaglantiCumlesi))
            {
                baglanti.Open();

                string sql = @"
                    INSERT INTO OyunSkorlari (KullaniciId, KullaniciAdi, Seviye, Puan, DogruSayisi, YanlisSayisi, Tarih)
                    VALUES (@uid, @kadi, @seviye, @puan, @dogru, @yanlis, @tarih);";

                using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@uid", kullaniciId);
                    komut.Parameters.AddWithValue("@kadi", kullaniciAdi);
                    komut.Parameters.AddWithValue("@seviye", seviye);
                    komut.Parameters.AddWithValue("@puan", puan);
                    komut.Parameters.AddWithValue("@dogru", dogruSayisi);
                    komut.Parameters.AddWithValue("@yanlis", yanlisSayisi);
                    komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                    komut.ExecuteNonQuery();
                }
            }
        }

        // Belirli bir kullanicinin skorlarini DataTable olarak getirir (Tablo ve Grafik icin)
        public static DataTable KullaniciSkorlariniGetir(int kullaniciId)
        {
            DataTable tablo = new DataTable();
            tablo.Columns.Add("OyunNo", typeof(int));
            tablo.Columns.Add("Kullanici", typeof(string));
            tablo.Columns.Add("Seviye", typeof(int));
            tablo.Columns.Add("Puan", typeof(int));
            tablo.Columns.Add("Dogru", typeof(int));
            tablo.Columns.Add("Yanlis", typeof(int));
            tablo.Columns.Add("Tarih", typeof(string));

            using (SqliteConnection baglanti = new SqliteConnection(BaglantiCumlesi))
            {
                baglanti.Open();

                string sql = @"
                    SELECT KullaniciAdi, Seviye, Puan, DogruSayisi, YanlisSayisi, Tarih
                    FROM OyunSkorlari
                    WHERE KullaniciId = @uid
                    ORDER BY Id ASC;";

                using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
                {
                    komut.Parameters.AddWithValue("@uid", kullaniciId);

                    using (SqliteDataReader okuyucu = komut.ExecuteReader())
                    {
                        int sira = 1;
                        while (okuyucu.Read())
                        {
                            tablo.Rows.Add(
                                sira,
                                okuyucu.GetString(0),
                                okuyucu.GetInt32(1),
                                okuyucu.GetInt32(2),
                                okuyucu.GetInt32(3),
                                okuyucu.GetInt32(4),
                                okuyucu.GetString(5)
                            );
                            sira++;
                        }
                    }
                }
            }

            return tablo;
        }

        // Tum kullanicilarin en yuksek skorlarini getirir
        public static DataTable TumSkorlariGetir()
        {
            DataTable tablo = new DataTable();
            tablo.Columns.Add("OyunNo", typeof(int));
            tablo.Columns.Add("Kullanici", typeof(string));
            tablo.Columns.Add("Seviye", typeof(int));
            tablo.Columns.Add("Puan", typeof(int));
            tablo.Columns.Add("Dogru", typeof(int));
            tablo.Columns.Add("Yanlis", typeof(int));
            tablo.Columns.Add("Tarih", typeof(string));

            using (SqliteConnection baglanti = new SqliteConnection(BaglantiCumlesi))
            {
                baglanti.Open();

                string sql = @"
                    SELECT KullaniciAdi, Seviye, Puan, DogruSayisi, YanlisSayisi, Tarih
                    FROM OyunSkorlari
                    ORDER BY Puan DESC, Id DESC;";

                using (SqliteCommand komut = new SqliteCommand(sql, baglanti))
                {
                    using (SqliteDataReader okuyucu = komut.ExecuteReader())
                    {
                        int sira = 1;
                        while (okuyucu.Read())
                        {
                            tablo.Rows.Add(
                                sira,
                                okuyucu.GetString(0),
                                okuyucu.GetInt32(1),
                                okuyucu.GetInt32(2),
                                okuyucu.GetInt32(3),
                                okuyucu.GetInt32(4),
                                okuyucu.GetString(5)
                            );
                            sira++;
                        }
                    }
                }
            }

            return tablo;
        }
    }
}
