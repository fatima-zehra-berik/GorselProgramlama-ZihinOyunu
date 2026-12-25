using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace projeUygulamsi
{
    public static class DbHelper
    {
        // Veritabanı dosyası projenin çalıştığı bin\Debug klasöründe otomatik oluşacak
        private static string dbPath = "Data Source=oyun_db.sqlite;Version=3;";

        // Formlar arası veri alışverişi için ortak oturum bilgileri
        public static int AktifKullaniciId { get; set; }
        public static string AktifKullaniciAdi { get; set; }

        public static SQLiteConnection BaglantiGetir()
        {
            return new SQLiteConnection(dbPath);
        }

        // Program ilk açıldığında tablolar yoksa otomatik oluşturur
        public static void VeritabaniHazirla()
        {
            if (!File.Exists("oyun_db.sqlite"))
            {
                SQLiteConnection.CreateFile("oyun_db.sqlite");
            }

            using (var conn = BaglantiGetir())
            {
                conn.Open();
                string sqlKullanicilar = @"
                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciAdi TEXT UNIQUE NOT NULL,
                        Sifre TEXT NOT NULL
                    );";

                string sqlSkorlar = @"
                    CREATE TABLE IF NOT EXISTS Skorlar (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciId INTEGER NOT NULL,
                        Seviye TEXT NOT NULL,
                        Puan INTEGER NOT NULL,
                        Tarih TEXT NOT NULL
                    );";

                new SQLiteCommand(sqlKullanicilar, conn).ExecuteNonQuery();
                new SQLiteCommand(sqlSkorlar, conn).ExecuteNonQuery();
            }
        }
    }
}

