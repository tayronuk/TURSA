using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public static class Yardimci
    {
        public static readonly Color Lacivert = Color.FromArgb(24, 54, 93);
        public static readonly Color LacivertAcik = Color.FromArgb(44, 78, 122);
        public static readonly Color Mavi = Color.FromArgb(41, 98, 216);
        public static readonly Color Yesil = Color.FromArgb(22, 148, 93);
        public static readonly Color Kirmizi = Color.FromArgb(196, 72, 72);
        public static readonly Color Turuncu = Color.FromArgb(214, 128, 24);
        public static readonly Font KalinYazi = new Font("Segoe UI", 10F, FontStyle.Bold);

        public static string SureYaz(long milisaniye)
        {
            if (milisaniye < 0)
            {
                milisaniye = 0;
            }
            TimeSpan sure = TimeSpan.FromMilliseconds(milisaniye);
            return string.Format("{0:00}:{1:00}.{2:000}", (int)sure.TotalMinutes, sure.Seconds, sure.Milliseconds);
        }

        public static string SureYaz(object deger)
        {
            if (deger == null || deger == DBNull.Value)
            {
                return "-";
            }
            return SureYaz(Convert.ToInt64(deger));
        }

        public static string ParaYaz(decimal tutar)
        {
            return tutar.ToString("N2") + " TL";
        }

        public static object BosIseNull(string metin)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                return DBNull.Value;
            }
            return metin.Trim();
        }

        public static bool TekrarKayitHatasiMi(Exception ex)
        {
            MySqlException mysqlHata = ex as MySqlException;
            return mysqlHata != null && mysqlHata.Number == 1062;
        }

        public static void Hata(string mesaj)
        {
            MessageBox.Show(mesaj, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void Uyari(string mesaj)
        {
            MessageBox.Show(mesaj, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Bilgi(string mesaj)
        {
            MessageBox.Show(mesaj, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Onayla(string mesaj)
        {
            return MessageBox.Show(mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void SutunGizle(DataGridView tablo, params string[] sutunlar)
        {
            foreach (string sutun in sutunlar)
            {
                if (tablo.Columns.Contains(sutun))
                {
                    tablo.Columns[sutun].Visible = false;
                }
            }
        }

        public static string FotografKopyala(string kaynakDosya)
        {
            string klasor = Path.Combine(Application.StartupPath, "Fotograflar");
            Directory.CreateDirectory(klasor);
            string yeniAd = DateTime.Now.ToString("yyyyMMddHHmmssfff") + Path.GetExtension(kaynakDosya).ToLower();
            File.Copy(kaynakDosya, Path.Combine(klasor, yeniAd));
            return Path.Combine("Fotograflar", yeniAd);
        }

        public static Image ResimYukle(string fotoYolu)
        {
            if (string.IsNullOrEmpty(fotoYolu))
            {
                return null;
            }

            string tamYol = Path.Combine(Application.StartupPath, fotoYolu);
            if (!File.Exists(tamYol))
            {
                return null;
            }

            using (MemoryStream akis = new MemoryStream(File.ReadAllBytes(tamYol)))
            using (Image resim = Image.FromStream(akis))
            {
                return new Bitmap(resim);
            }
        }
    }
}
