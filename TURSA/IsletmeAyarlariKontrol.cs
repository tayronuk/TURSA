using System;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public partial class IsletmeAyarlariKontrol : UserControl
    {
        public IsletmeAyarlariKontrol()
        {
            InitializeComponent();
        }

        private void IsletmeAyarlariKontrol_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = Veritabani.VeriGetir("SELECT isletme_adi, telefon, adres, harita_baglantisi FROM isletme_ayarlari WHERE ayar_id = 1");
                if (dt.Rows.Count > 0)
                {
                    txtIsletmeAdi.Text = dt.Rows[0]["isletme_adi"].ToString();
                    txtTelefon.Text = dt.Rows[0]["telefon"].ToString();
                    txtAdres.Text = dt.Rows[0]["adres"].ToString();
                    txtHarita.Text = dt.Rows[0]["harita_baglantisi"].ToString();
                }
            }
            catch (Exception ex)
            {
                Yardimci.Hata("İşletme ayarları yüklenemedi: " + ex.Message);
            }
        }

        private bool HaritaBaglantisiGecerli(string baglanti)
        {
            return baglanti.StartsWith("http://") || baglanti.StartsWith("https://");
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (txtIsletmeAdi.Text.Trim() == "")
            {
                Yardimci.Uyari("İşletme adı boş bırakılamaz.");
                return;
            }

            string harita = txtHarita.Text.Trim();
            if (harita != "" && !HaritaBaglantisiGecerli(harita))
            {
                Yardimci.Uyari("Harita bağlantısı http:// veya https:// ile başlamalıdır.");
                return;
            }

            try
            {
                Veritabani.KomutCalistir(
                    "INSERT INTO isletme_ayarlari (ayar_id, isletme_adi, telefon, adres, harita_baglantisi) VALUES (1, @ad, @tel, @adres, @harita) " +
                    "ON DUPLICATE KEY UPDATE isletme_adi = @ad, telefon = @tel, adres = @adres, harita_baglantisi = @harita",
                    new MySqlParameter("@ad", txtIsletmeAdi.Text.Trim()),
                    new MySqlParameter("@tel", Yardimci.BosIseNull(txtTelefon.Text)),
                    new MySqlParameter("@adres", Yardimci.BosIseNull(txtAdres.Text)),
                    new MySqlParameter("@harita", Yardimci.BosIseNull(harita)));
                Yardimci.Bilgi("İşletme bilgileri kaydedildi.");
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Kayıt sırasında hata: " + ex.Message);
            }
        }

        private void lnkKonumuHaritadaAc_Click(object sender, EventArgs e)
        {
            string baglanti = txtHarita.Text.Trim();
            if (!HaritaBaglantisiGecerli(baglanti))
            {
                Yardimci.Uyari("Geçerli bir harita bağlantısı kaydedilmemiş.");
                return;
            }

            try
            {
                Process.Start(baglanti);
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Bağlantı açılamadı: " + ex.Message);
            }
        }
    }
}
