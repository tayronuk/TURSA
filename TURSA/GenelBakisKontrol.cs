using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public partial class GenelBakisKontrol : UserControl
    {
        public GenelBakisKontrol()
        {
            InitializeComponent();
        }

        private void GenelBakisKontrol_Load(object sender, EventArgs e)
        {
            try
            {
                lblBugun.Text = Veritabani.TekDegerGetir(
                    "SELECT COUNT(*) FROM suruslar WHERE DATE(baslangic_zamani) = CURDATE() AND durum <> 'IPTAL'").ToString();
                lblDevam.Text = Veritabani.TekDegerGetir("SELECT COUNT(*) FROM suruslar WHERE durum = 'DEVAM'").ToString();
                lblKullanici.Text = Veritabani.TekDegerGetir("SELECT COUNT(*) FROM kullanicilar").ToString();
                lblBakim.Text = Sorgular.BakimUyarisiSayisi().ToString();

                tabloSonSuruslar.DataSource = Veritabani.VeriGetir(
                    "SELECT DATE_FORMAT(s.baslangic_zamani, '%d.%m.%Y %H:%i') AS `Tarih / Saat`, p.pist_adi AS `Pist`, " +
                    "CONCAT(s.tur_sayisi, ' tur') AS `Sürüş`, COUNT(ka.katilimci_id) AS `Katılımcı`, " +
                    "CONCAT(FORMAT(SUM(ka.odeme_alindi) * s.tur_sayisi * s.tur_ucreti, 2, 'tr_TR'), ' TL') AS `Gelir` " +
                    "FROM suruslar s " +
                    "JOIN pistler p ON p.pist_id = s.pist_id " +
                    "JOIN katilimcilar ka ON ka.surus_id = s.surus_id " +
                    "WHERE s.durum = 'TAMAMLANDI' " +
                    "GROUP BY s.surus_id " +
                    "ORDER BY s.baslangic_zamani DESC LIMIT 10");

                GrafikleriDoldur();
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Ana sayfa bilgileri yüklenemedi: " + ex.Message);
            }
        }

        private void GrafikleriDoldur()
        {
            grafikSurus.Series[0].Points.Clear();
            DateTime buAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            DataTable aylar = Veritabani.VeriGetir(
                "SELECT DATE_FORMAT(baslangic_zamani, '%Y-%m') AS ay, COUNT(*) AS sayi FROM suruslar " +
                "WHERE durum = 'TAMAMLANDI' AND baslangic_zamani >= @bas GROUP BY ay",
                new MySqlParameter("@bas", buAy.AddMonths(-5)));

            CultureInfo turkce = new CultureInfo("tr-TR");
            for (int i = 5; i >= 0; i--)
            {
                DateTime ay = buAy.AddMonths(-i);
                int sayi = 0;
                foreach (DataRow satir in aylar.Rows)
                {
                    if (satir["ay"].ToString() == ay.ToString("yyyy-MM"))
                    {
                        sayi = Convert.ToInt32(satir["sayi"]);
                    }
                }
                grafikSurus.Series[0].Points.AddXY(ay.ToString("MMM yyyy", turkce), sayi);
            }

            grafikGelir.Series[0].Points.Clear();
            DataTable pistler = Veritabani.VeriGetir(
                "SELECT p.pist_adi, COALESCE(SUM(CASE WHEN s.durum = 'TAMAMLANDI' AND ka.odeme_alindi = 1 THEN s.tur_sayisi * s.tur_ucreti END), 0) AS gelir " +
                "FROM pistler p " +
                "LEFT JOIN suruslar s ON s.pist_id = p.pist_id " +
                "LEFT JOIN katilimcilar ka ON ka.surus_id = s.surus_id " +
                "GROUP BY p.pist_id ORDER BY p.pist_adi");
            foreach (DataRow satir in pistler.Rows)
            {
                grafikGelir.Series[0].Points.AddXY(satir["pist_adi"].ToString(), Convert.ToDecimal(satir["gelir"]));
            }
            grafikGelir.Series[0].LabelFormat = "N0";
        }
    }
}
