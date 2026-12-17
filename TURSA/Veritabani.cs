using System;
using System.Data;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public static class Veritabani
    {
        private static readonly string Sunucu = "localhost";
        private static readonly uint Port = 3306;
        private static readonly string VeritabaniAdi = "tursa_db";
        private static readonly string KullaniciAdi = "root";
        private static readonly string Sifre = Environment.GetEnvironmentVariable("TURSA_DB_PASSWORD") ?? "";

        public static MySqlConnection BaglantiGetir()
        {
            MySqlConnectionStringBuilder olusturucu = new MySqlConnectionStringBuilder
            {
                Server = Sunucu,
                Port = Port,
                Database = VeritabaniAdi,
                UserID = KullaniciAdi,
                Password = Sifre,
                CharacterSet = "utf8mb4"
            };

            return new MySqlConnection(olusturucu.ConnectionString);
        }

        public static bool BaglantiTestEt(out string hataMesaji)
        {
            hataMesaji = string.Empty;
            try
            {
                using (MySqlConnection baglanti = BaglantiGetir())
                {
                    baglanti.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                hataMesaji = ex.Message;
                return false;
            }
        }

        public static DataTable VeriGetir(string sorgu, params MySqlParameter[] parametreler)
        {
            DataTable tablo = new DataTable();
            using (MySqlConnection baglanti = BaglantiGetir())
            {
                using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                {
                    if (parametreler != null)
                    {
                        komut.Parameters.AddRange(parametreler);
                    }

                    using (MySqlDataAdapter adaptor = new MySqlDataAdapter(komut))
                    {
                        adaptor.Fill(tablo);
                    }
                }
            }
            return tablo;
        }

        public static int KomutCalistir(string sorgu, params MySqlParameter[] parametreler)
        {
            using (MySqlConnection baglanti = BaglantiGetir())
            {
                baglanti.Open();
                using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                {
                    if (parametreler != null)
                    {
                        komut.Parameters.AddRange(parametreler);
                    }

                    return komut.ExecuteNonQuery();
                }
            }
        }

        public static object TekDegerGetir(string sorgu, params MySqlParameter[] parametreler)
        {
            using (MySqlConnection baglanti = BaglantiGetir())
            {
                baglanti.Open();
                using (MySqlCommand komut = new MySqlCommand(sorgu, baglanti))
                {
                    if (parametreler != null)
                    {
                        komut.Parameters.AddRange(parametreler);
                    }

                    return komut.ExecuteScalar();
                }
            }
        }
    }
}