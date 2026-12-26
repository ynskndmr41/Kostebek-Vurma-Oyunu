using System;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace KostebekVurmaca
{
    public static class VeritabaniYardimcisi
    {
        private static string baglantiCumlesi =
            "Data Source=" + Path.Combine(Application.StartupPath, "oyun_veritabani.db");

        public static void VeritabaniHazirla() // Tablolar burda
        {
            using (SqliteConnection baglanti = new SqliteConnection(baglantiCumlesi))
            {
                baglanti.Open();

                string sorgu = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT UNIQUE NOT NULL,
                        Sifre TEXT NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS Skorlar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT NOT NULL,
                        Seviye INTEGER NOT NULL,
                        Puan INTEGER NOT NULL,
                        Tarih TEXT NOT NULL
                    );";

                using (SqliteCommand komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.ExecuteNonQuery();
                }
            }
        }

        // Kullanıcı kaydı varsa false döndürecek
        public static bool KullaniciKaydet(string kullaniciAdi, string sifre)
        {
            using (SqliteConnection baglanti = new SqliteConnection(baglantiCumlesi))
            {
                baglanti.Open();

                
                string sorgu = "INSERT OR IGNORE INTO Kullanicilar (KullaniciAdi, Sifre) VALUES (@ad, @sifre)";

                using (SqliteCommand komut = new SqliteCommand(sorgu, baglanti))
                {
                    // Parametreli sorgu SQL Injection saldırısını engeller
                    komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                    komut.Parameters.AddWithValue("@sifre", sifre);

                    int eklenenSatir = komut.ExecuteNonQuery();
                    return eklenenSatir == 1;
                }
            }
        }

        // Kullanıcı adı ve şifre doğruysa true döner.
        public static bool GirisKontrol(string kullaniciAdi, string sifre)
        {
            using (SqliteConnection baglanti = new SqliteConnection(baglantiCumlesi))
            {
                baglanti.Open();

                string sorgu = "SELECT COUNT(*) FROM Kullanicilar WHERE KullaniciAdi = @ad AND Sifre = @sifre";

                using (SqliteCommand komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                    komut.Parameters.AddWithValue("@sifre", sifre);

                    long adet = (long)komut.ExecuteScalar();
                    return adet > 0;
                }
            }
        }

        // Oyun bitince skoru tarih ile birlikte kaydedilir.
        public static void SkorKaydet(string kullaniciAdi, int seviye, int puan)
        {
            using (SqliteConnection baglanti = new SqliteConnection(baglantiCumlesi))
            {
                baglanti.Open();

                string sorgu = "INSERT INTO Skorlar (KullaniciAdi, Seviye, Puan, Tarih) VALUES (@ad, @seviye, @puan, @tarih)";

                using (SqliteCommand komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", kullaniciAdi);
                    komut.Parameters.AddWithValue("@seviye", seviye);
                    komut.Parameters.AddWithValue("@puan", puan);
                    komut.Parameters.AddWithValue("@tarih", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));
                    komut.ExecuteNonQuery();
                }
            }
        }

        public static DataTable KullaniciSkorlariniGetir(string kullaniciAdi)
        {
            DataTable tablo = new DataTable();

            using (SqliteConnection baglanti = new SqliteConnection(baglantiCumlesi))
            {
                baglanti.Open();

                string sorgu = "SELECT Seviye, Puan, Tarih FROM Skorlar WHERE KullaniciAdi = @ad ORDER BY Id";

                using (SqliteCommand komut = new SqliteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@ad", kullaniciAdi);

                    using (SqliteDataReader okuyucu = komut.ExecuteReader())
                    {
                        tablo.Load(okuyucu);
                    }
                }
            }

            return tablo;
        }
    }
}
