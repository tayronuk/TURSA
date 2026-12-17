using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public partial class HesabimKontrol : UserControl
    {
        private int kullaniciId;

        public HesabimKontrol(int kullaniciId)
        {
            InitializeComponent();
            this.kullaniciId = kullaniciId;
        }

        private void HesabimKontrol_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = Veritabani.VeriGetir(
                    "SELECT ad, soyad, telefon FROM kullanicilar WHERE kullanici_id = @id",
                    new MySqlParameter("@id", kullaniciId));
                if (dt.Rows.Count > 0)
                {
                    lblAdSoyad.Text = dt.Rows[0]["ad"] + " " + dt.Rows[0]["soyad"];
                    lblTelefon.Text = dt.Rows[0]["telefon"].ToString();
                }
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Hesap bilgileri yüklenemedi: " + ex.Message);
            }
        }

        private void btnSifreyiDegistir_Click(object sender, EventArgs e)
        {
            if (txtYeniSifre.Text.Length < 4)
            {
                Yardimci.Uyari("Yeni şifre en az 4 karakter olmalıdır.");
                return;
            }
            if (txtYeniSifre.Text != txtYeniSifreTekrar.Text)
            {
                Yardimci.Uyari("Yeni şifreler birbiriyle eşleşmiyor.");
                return;
            }

            try
            {
                object kayitli = Veritabani.TekDegerGetir(
                    "SELECT sifre FROM kullanicilar WHERE kullanici_id = @id",
                    new MySqlParameter("@id", kullaniciId));

                if (kayitli == null || !Guvenlik.SifreDogrula(txtMevcutSifre.Text, kayitli.ToString()))
                {
                    Yardimci.Uyari("Mevcut şifre hatalı.");
                    return;
                }

                Veritabani.KomutCalistir(
                    "UPDATE kullanicilar SET sifre = @sifre WHERE kullanici_id = @id",
                    new MySqlParameter("@sifre", Guvenlik.SifreyiKoru(txtYeniSifre.Text)),
                    new MySqlParameter("@id", kullaniciId));

                txtMevcutSifre.Clear();
                txtYeniSifre.Clear();
                txtYeniSifreTekrar.Clear();
                Yardimci.Bilgi("Şifreniz değiştirildi.");
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Şifre değiştirilemedi: " + ex.Message);
            }
        }
    }
}
