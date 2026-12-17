using System;
using System.Security.Cryptography;
using System.Text;

namespace TURSA
{
    public static class Guvenlik
    {
        private const int TuzUzunlugu = 16;
        private const int SonucUzunlugu = 32;
        private const int TekrarSayisi = 100000;

        public static string SifreyiKoru(string acikSifre)
        {
            byte[] tuz = new byte[TuzUzunlugu];
            using (RandomNumberGenerator rastgele = RandomNumberGenerator.Create())
            {
                rastgele.GetBytes(tuz);
            }

            byte[] sonuc = Pbkdf2Hesapla(acikSifre, tuz, TekrarSayisi);
            return "PBKDF2$" + TekrarSayisi + "$" + Convert.ToBase64String(tuz) + "$" + Convert.ToBase64String(sonuc);
        }

        public static bool SifreDogrula(string girilenSifre, string kayitliSifre)
        {
            if (string.IsNullOrWhiteSpace(girilenSifre) || string.IsNullOrWhiteSpace(kayitliSifre))
            {
                return false;
            }

            string[] parcalar = kayitliSifre.Split('$');
            if (parcalar.Length != 4 || parcalar[0] != "PBKDF2")
            {
                return false;
            }

            int tekrar = int.Parse(parcalar[1]);
            byte[] tuz = Convert.FromBase64String(parcalar[2]);
            byte[] hesaplanan = Pbkdf2Hesapla(girilenSifre, tuz, tekrar);
            return Convert.ToBase64String(hesaplanan) == parcalar[3];
        }

        public static string TelefonTemizle(string hamTelefon)
        {
            if (string.IsNullOrWhiteSpace(hamTelefon))
            {
                return string.Empty;
            }

            StringBuilder temiz = new StringBuilder();
            foreach (char c in hamTelefon)
            {
                if (c >= '0' && c <= '9')
                {
                    temiz.Append(c);
                }
            }
            return temiz.ToString();
        }

        private static byte[] Pbkdf2Hesapla(string sifre, byte[] tuz, int tekrar)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(sifre, tuz, tekrar, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(SonucUzunlugu);
            }
        }
    }
}
