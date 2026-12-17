using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public static class Sorgular
    {
        public const string KartListesi =
            "SELECT k.kart_id, k.kart_no, k.durum, k.bakim_araligi_tur, COUNT(t.tur_id) AS toplam_tur, " +
            "COUNT(t.tur_id) - COALESCE((SELECT b.toplam_tur FROM bakimlar b WHERE b.kart_id = k.kart_id " +
            "ORDER BY b.bakim_tarihi DESC, b.bakim_id DESC LIMIT 1), 0) AS son_bakimdan_sonra " +
            "FROM kartlar k " +
            "LEFT JOIN katilimcilar ka ON ka.kart_id = k.kart_id " +
            "LEFT JOIN turlar t ON t.katilimci_id = ka.katilimci_id " +
            "GROUP BY k.kart_id";

        public static int KartToplamTur(int kartId)
        {
            object sonuc = Veritabani.TekDegerGetir(
                "SELECT COUNT(*) FROM turlar t JOIN katilimcilar ka ON ka.katilimci_id = t.katilimci_id WHERE ka.kart_id = @kart",
                new MySqlParameter("@kart", kartId));
            return Convert.ToInt32(sonuc);
        }

        public static int BakimUyarisiSayisi()
        {
            object sonuc = Veritabani.TekDegerGetir(
                "SELECT COUNT(*) FROM (" + KartListesi + ") liste WHERE liste.son_bakimdan_sonra >= liste.bakim_araligi_tur");
            return Convert.ToInt32(sonuc);
        }

        public static DataRow SurusBilgisi(int surusId)
        {
            DataTable tablo = Veritabani.VeriGetir(
                "SELECT s.surus_id, s.pist_id, p.pist_adi, s.tur_sayisi, s.tur_ucreti, s.baslangic_zamani, s.bitis_zamani, s.durum " +
                "FROM suruslar s JOIN pistler p ON p.pist_id = s.pist_id WHERE s.surus_id = @id",
                new MySqlParameter("@id", surusId));
            return tablo.Rows.Count > 0 ? tablo.Rows[0] : null;
        }

        public static DataTable KatilimciOzetleri(int surusId)
        {
            return Veritabani.VeriGetir(
                "SELECT ka.katilimci_id, ka.kullanici_id, CONCAT(u.ad, ' ', u.soyad) AS ad_soyad, k.kart_no, ka.odeme_alindi, " +
                "COUNT(t.tur_id) AS tamamlanan_tur, MIN(t.sure_ms) AS en_iyi_tur, COALESCE(SUM(t.sure_ms), 0) AS toplam_sure, " +
                "CAST(GROUP_CONCAT(t.sure_ms ORDER BY t.tur_no SEPARATOR ',') AS CHAR) AS tur_listesi " +
                "FROM katilimcilar ka " +
                "JOIN kullanicilar u ON u.kullanici_id = ka.kullanici_id " +
                "JOIN kartlar k ON k.kart_id = ka.kart_id " +
                "LEFT JOIN turlar t ON t.katilimci_id = ka.katilimci_id " +
                "WHERE ka.surus_id = @id " +
                "GROUP BY ka.katilimci_id",
                new MySqlParameter("@id", surusId));
        }

        public static DataTable SonucSiralamasi(int surusId, out DataRow surus)
        {
            surus = SurusBilgisi(surusId);
            DataTable sonuc = new DataTable();
            sonuc.Columns.Add("kullanici_id", typeof(int));
            sonuc.Columns.Add("Sıra", typeof(int));
            sonuc.Columns.Add("Katılımcı", typeof(string));
            sonuc.Columns.Add("Kart", typeof(string));
            sonuc.Columns.Add("Ödeme", typeof(string));
            sonuc.Columns.Add("Tur", typeof(string));
            sonuc.Columns.Add("En İyi Tur", typeof(string));
            sonuc.Columns.Add("Toplam Süre", typeof(string));
            sonuc.Columns.Add("Tur Süreleri", typeof(string));

            if (surus == null)
            {
                return sonuc;
            }

            int hedef = Convert.ToInt32(surus["tur_sayisi"]);
            DataView sirali = KatilimciOzetleri(surusId).DefaultView;
            sirali.Sort = "tamamlanan_tur DESC, toplam_sure ASC";

            int sira = 1;
            foreach (DataRowView satir in sirali)
            {
                sonuc.Rows.Add(
                    Convert.ToInt32(satir["kullanici_id"]),
                    sira,
                    satir["ad_soyad"].ToString(),
                    satir["kart_no"].ToString(),
                    Convert.ToInt32(satir["odeme_alindi"]) == 1 ? "Alındı" : "Bekliyor",
                    satir["tamamlanan_tur"] + " / " + hedef,
                    Yardimci.SureYaz(satir["en_iyi_tur"]),
                    Yardimci.SureYaz(satir["toplam_sure"]),
                    TurListesiYaz(satir["tur_listesi"]));
                sira++;
            }
            return sonuc;
        }

        public static string TurListesiYaz(object turListesi)
        {
            if (turListesi == null || turListesi == DBNull.Value)
            {
                return "-";
            }

            List<string> sureler = new List<string>();
            foreach (string parca in turListesi.ToString().Split(','))
            {
                sureler.Add(Yardimci.SureYaz(Convert.ToInt64(parca)));
            }
            return string.Join("  •  ", sureler);
        }

        public static DataTable AylikSiralama(int pistId, DateTime ay)
        {
            DateTime baslangic = new DateTime(ay.Year, ay.Month, 1);
            DateTime bitis = baslangic.AddMonths(1);

            DataTable ham = Veritabani.VeriGetir(
                "SELECT u.kullanici_id, CONCAT(u.ad, ' ', u.soyad) AS ad_soyad, MIN(t.sure_ms) AS en_iyi_tur, " +
                "COUNT(DISTINCT s.surus_id) AS surus_sayisi, COUNT(t.tur_id) AS tur_sayisi " +
                "FROM turlar t " +
                "JOIN katilimcilar ka ON ka.katilimci_id = t.katilimci_id " +
                "JOIN suruslar s ON s.surus_id = ka.surus_id " +
                "JOIN kullanicilar u ON u.kullanici_id = ka.kullanici_id " +
                "WHERE s.pist_id = @pist AND s.durum = 'TAMAMLANDI' AND s.baslangic_zamani >= @bas AND s.baslangic_zamani < @bit " +
                "GROUP BY u.kullanici_id ORDER BY en_iyi_tur ASC",
                new MySqlParameter("@pist", pistId),
                new MySqlParameter("@bas", baslangic),
                new MySqlParameter("@bit", bitis));

            DataTable sonuc = new DataTable();
            sonuc.Columns.Add("kullanici_id", typeof(int));
            sonuc.Columns.Add("Sıra", typeof(int));
            sonuc.Columns.Add("Kullanıcı", typeof(string));
            sonuc.Columns.Add("En İyi Tur", typeof(string));
            sonuc.Columns.Add("Sürüş Sayısı", typeof(int));
            sonuc.Columns.Add("Toplam Tur", typeof(int));

            int sira = 1;
            foreach (DataRow satir in ham.Rows)
            {
                sonuc.Rows.Add(
                    Convert.ToInt32(satir["kullanici_id"]),
                    sira,
                    satir["ad_soyad"].ToString(),
                    Yardimci.SureYaz(satir["en_iyi_tur"]),
                    Convert.ToInt32(satir["surus_sayisi"]),
                    Convert.ToInt32(satir["tur_sayisi"]));
                sira++;
            }
            return sonuc;
        }

        public static DataTable KullaniciGecmisi(int kullaniciId)
        {
            DataTable ham = Veritabani.VeriGetir(
                "SELECT s.pist_id, s.baslangic_zamani, p.pist_adi, s.tur_sayisi, k.kart_no, ka.odeme_alindi, " +
                "COUNT(t.tur_id) AS tamamlanan_tur, MIN(t.sure_ms) AS en_iyi_tur, " +
                "CAST(GROUP_CONCAT(t.sure_ms ORDER BY t.tur_no SEPARATOR ',') AS CHAR) AS tur_listesi " +
                "FROM katilimcilar ka " +
                "JOIN suruslar s ON s.surus_id = ka.surus_id " +
                "JOIN pistler p ON p.pist_id = s.pist_id " +
                "JOIN kartlar k ON k.kart_id = ka.kart_id " +
                "LEFT JOIN turlar t ON t.katilimci_id = ka.katilimci_id " +
                "WHERE ka.kullanici_id = @id AND s.durum = 'TAMAMLANDI' " +
                "GROUP BY ka.katilimci_id " +
                "ORDER BY s.baslangic_zamani DESC",
                new MySqlParameter("@id", kullaniciId));

            DataTable sonuc = new DataTable();
            sonuc.Columns.Add("pist_id", typeof(int));
            sonuc.Columns.Add("en_iyi_ms", typeof(long));
            sonuc.Columns.Add("kart_no", typeof(string));
            sonuc.Columns.Add("odeme", typeof(string));
            sonuc.Columns.Add("tur_sureleri", typeof(string));
            sonuc.Columns.Add("Tarih", typeof(string));
            sonuc.Columns.Add("Pist", typeof(string));
            sonuc.Columns.Add("Tur Sayısı", typeof(string));
            sonuc.Columns.Add("En İyi Tur", typeof(string));

            foreach (DataRow satir in ham.Rows)
            {
                sonuc.Rows.Add(
                    Convert.ToInt32(satir["pist_id"]),
                    satir["en_iyi_tur"] == DBNull.Value ? 0L : Convert.ToInt64(satir["en_iyi_tur"]),
                    satir["kart_no"].ToString(),
                    Convert.ToInt32(satir["odeme_alindi"]) == 1 ? "Alındı" : "Bekliyor",
                    TurListesiYaz(satir["tur_listesi"]),
                    Convert.ToDateTime(satir["baslangic_zamani"]).ToString("dd.MM.yyyy HH:mm"),
                    satir["pist_adi"].ToString(),
                    satir["tamamlanan_tur"] + " / " + satir["tur_sayisi"],
                    Yardimci.SureYaz(satir["en_iyi_tur"]));
            }
            return sonuc;
        }

        public static DataTable PistListesi(bool sadeceAcikVeBos)
        {
            string sorgu = "SELECT p.pist_id, p.pist_adi, p.minimum_katilimci, p.kapasite, p.tur_ucreti FROM pistler p";
            if (sadeceAcikVeBos)
            {
                sorgu += " WHERE p.durum = 'ACIK' AND NOT EXISTS (SELECT 1 FROM suruslar s WHERE s.pist_id = p.pist_id AND s.durum = 'DEVAM')";
            }
            sorgu += " ORDER BY p.pist_adi";
            return Veritabani.VeriGetir(sorgu);
        }
    }
}
