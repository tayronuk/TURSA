using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public partial class Form1 : Form
    {
        public static int AktifKullaniciId { get; private set; }
        public static string AktifAdSoyad { get; private set; }
        public static string AktifRol { get; private set; }

        private bool ilkKurulumModu = false;
        private bool yoneticiSecili = false;
        private bool kullaniciIlkSifreModu = false;
        private int bekleyenKullaniciId = 0;
        private string bekleyenKullaniciAdSoyad = string.Empty;

        public Form1()
        {
            InitializeComponent();
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string hata;
            if (!Veritabani.BaglantiTestEt(out hata))
            {
                Yardimci.Hata("MySQL veritabanına bağlanılamadı.\n\n1. MySQL Server'ın çalıştığından ve veritabanının oluşturulduğundan emin olun.\n2. MySQL root şifrenizi TURSA_DB_PASSWORD ortam değişkenine yazın.\n\nTeknik Hata: " + hata);
                btnIslem.Enabled = false;
                lblBilgi.Text = "Veritabanı bağlantısı kurulamadı.";
                lblBilgi.ForeColor = Color.Firebrick;
                return;
            }

            IlkKurulumKontrolEt();
        }

        private void IlkKurulumKontrolEt()
        {
            try
            {
                int yoneticiSayisi = Convert.ToInt32(Veritabani.TekDegerGetir("SELECT COUNT(*) FROM yoneticiler"));

                if (yoneticiSayisi > 0)
                {
                    ilkKurulumModu = false;
                    pnlModSecimi.Visible = true;
                    ModDegistir(false);
                    return;
                }

                ilkKurulumModu = true;
                pnlModSecimi.Visible = false;
                lblAltBaslik.Text = "İlk kurulum: Yönetici hesabı oluşturun";
                lblSatir1.Text = "Yönetici Ad Soyad";
                lblSatir2.Text = "Kullanıcı Adı";
                lblSatir3.Text = "Şifre";
                lblSatir4.Text = "Şifre Tekrar";
                txtSatir2.UseSystemPasswordChar = false;
                txtSatir3.UseSystemPasswordChar = true;
                txtSatir4.UseSystemPasswordChar = true;
                lblSatir3.Visible = true;
                txtSatir3.Visible = true;
                lblSatir4.Visible = true;
                txtSatir4.Visible = true;
                btnIslem.Text = "Yönetici Hesabını Oluştur";
                lblBilgi.Text = "Sistemde henüz yönetici yok. İlk hesabı oluşturarak başlayın.";
                txtSatir1.Focus();
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Kurulum kontrolü sırasında hata oluştu: " + ex.Message);
            }
        }

        private void btnModKullanici_Click(object sender, EventArgs e)
        {
            ModDegistir(false);
        }

        private void btnModYonetici_Click(object sender, EventArgs e)
        {
            ModDegistir(true);
        }

        private void ModDegistir(bool yoneticiMi)
        {
            yoneticiSecili = yoneticiMi;
            kullaniciIlkSifreModu = false;
            bekleyenKullaniciId = 0;
            bekleyenKullaniciAdSoyad = string.Empty;

            txtSatir1.ReadOnly = false;
            txtSatir1.Text = string.Empty;
            txtSatir2.Text = string.Empty;
            txtSatir3.Text = string.Empty;
            txtSatir4.Text = string.Empty;
            txtSatir2.UseSystemPasswordChar = true;
            lblSatir3.Visible = false;
            txtSatir3.Visible = false;
            lblSatir4.Visible = false;
            txtSatir4.Visible = false;

            Color mavi = Color.FromArgb(29, 99, 220);
            Color koyu = Color.FromArgb(30, 41, 59);

            if (yoneticiSecili)
            {
                btnModYonetici.BackColor = mavi;
                btnModYonetici.ForeColor = Color.White;
                btnModKullanici.BackColor = Color.Transparent;
                btnModKullanici.ForeColor = koyu;
                lblAltBaslik.Text = "Yönetim paneli için giriş yapın";
                lblSatir1.Text = "Kullanıcı Adı";
                lblSatir2.Text = "Şifre";
                btnIslem.Text = "Yönetici Girişi Yap";
                lblBilgi.Text = "Yalnızca yetkili işletme yöneticileri giriş yapabilir.";
                lblBilgi.ForeColor = Color.FromArgb(100, 116, 139);
            }
            else
            {
                btnModKullanici.BackColor = mavi;
                btnModKullanici.ForeColor = Color.White;
                btnModYonetici.BackColor = Color.Transparent;
                btnModYonetici.ForeColor = koyu;
                lblAltBaslik.Text = "Sürüş bilgileriniz için giriş yapın";
                lblSatir1.Text = "Telefon Numarası";
                lblSatir2.Text = "Şifre (İlk girişte boş bırakabilirsiniz)";
                btnIslem.Text = "Giriş Yap";
                lblBilgi.Text = "Numaranız sistemde kayıtlıysa ilk girişte şifre oluşturabilirsiniz.";
                lblBilgi.ForeColor = mavi;
            }

            txtSatir1.Focus();
        }

        private void btnIslem_Click(object sender, EventArgs e)
        {
            if (ilkKurulumModu)
            {
                IlkYoneticiOlustur();
            }
            else if (yoneticiSecili)
            {
                YoneticiGirisYap();
            }
            else
            {
                KullaniciGirisYap();
            }
        }

        private void IlkYoneticiOlustur()
        {
            string adSoyad = txtSatir1.Text.Trim();
            string kullaniciAdi = txtSatir2.Text.Trim();
            string sifre = txtSatir3.Text;

            if (adSoyad == "" || kullaniciAdi == "" || sifre.Trim() == "")
            {
                Yardimci.Uyari("Lütfen tüm alanları doldurun.");
                return;
            }
            if (sifre.Length < 4)
            {
                Yardimci.Uyari("Şifre en az 4 karakter olmalıdır.");
                return;
            }
            if (sifre != txtSatir4.Text)
            {
                Yardimci.Uyari("Girilen şifreler uyuşmuyor.");
                return;
            }

            try
            {
                int eklenen = Veritabani.KomutCalistir(
                    "INSERT INTO yoneticiler (kullanici_adi, sifre, ad_soyad) " +
                    "SELECT @kadi, @sifre, @adsoyad FROM DUAL WHERE NOT EXISTS (SELECT 1 FROM yoneticiler)",
                    new MySqlParameter("@kadi", kullaniciAdi),
                    new MySqlParameter("@sifre", Guvenlik.SifreyiKoru(sifre)),
                    new MySqlParameter("@adsoyad", adSoyad));

                if (eklenen == 0)
                {
                    Yardimci.Uyari("Sistemde zaten bir yönetici var.");
                    IlkKurulumKontrolEt();
                    return;
                }

                Yardimci.Bilgi("Yönetici hesabı oluşturuldu. Şimdi giriş yapabilirsiniz.");
                IlkKurulumKontrolEt();
                ModDegistir(true);
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Yönetici oluşturulurken hata: " + ex.Message);
            }
        }

        private void YoneticiGirisYap()
        {
            string kullaniciAdi = txtSatir1.Text.Trim();
            string sifre = txtSatir2.Text;

            if (kullaniciAdi == "" || sifre.Trim() == "")
            {
                Yardimci.Uyari("Kullanıcı adı ve şifre girin.");
                return;
            }

            try
            {
                DataTable dt = Veritabani.VeriGetir(
                    "SELECT yonetici_id, ad_soyad, sifre FROM yoneticiler WHERE kullanici_adi = @kadi LIMIT 1",
                    new MySqlParameter("@kadi", kullaniciAdi));

                if (dt.Rows.Count == 0 || !Guvenlik.SifreDogrula(sifre, dt.Rows[0]["sifre"].ToString()))
                {
                    Yardimci.Uyari("Yönetici kullanıcı adı veya şifre hatalı.");
                    return;
                }

                AktifKullaniciId = Convert.ToInt32(dt.Rows[0]["yonetici_id"]);
                AktifAdSoyad = dt.Rows[0]["ad_soyad"].ToString();
                AktifRol = "Yonetici";
                AnaFormuAc(new YonetimAnaForm());
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Giriş sırasında hata: " + ex.Message);
            }
        }

        private void KullaniciGirisYap()
        {
            string telefon = Guvenlik.TelefonTemizle(txtSatir1.Text);
            if (telefon.Length < 10 || telefon.Length > 15)
            {
                Yardimci.Uyari("Lütfen geçerli bir telefon numarası girin (örn. 05551234567).");
                return;
            }

            try
            {
                if (kullaniciIlkSifreModu)
                {
                    IlkSifreyiKaydet();
                    return;
                }

                DataTable dt = Veritabani.VeriGetir(
                    "SELECT kullanici_id, ad, soyad, sifre FROM kullanicilar WHERE telefon = @tel LIMIT 1",
                    new MySqlParameter("@tel", telefon));

                if (dt.Rows.Count == 0)
                {
                    Yardimci.Uyari("Bu telefon numarası sistemde kayıtlı değil.\nLütfen işletme yöneticisinden kayıt açmasını isteyin.");
                    return;
                }

                DataRow satir = dt.Rows[0];
                int kullaniciId = Convert.ToInt32(satir["kullanici_id"]);
                string adSoyad = satir["ad"] + " " + satir["soyad"];
                string kayitliSifre = satir["sifre"].ToString();

                if (kayitliSifre == "")
                {
                    kullaniciIlkSifreModu = true;
                    bekleyenKullaniciId = kullaniciId;
                    bekleyenKullaniciAdSoyad = adSoyad;
                    txtSatir1.ReadOnly = true;
                    lblSatir2.Text = "Yeni Şifre Oluşturun";
                    txtSatir2.Text = string.Empty;
                    lblSatir3.Text = "Yeni Şifre Tekrar";
                    txtSatir3.Text = string.Empty;
                    txtSatir3.UseSystemPasswordChar = true;
                    lblSatir3.Visible = true;
                    txtSatir3.Visible = true;
                    btnIslem.Text = "Şifreyi Kaydet ve Giriş Yap";
                    lblBilgi.Text = "Merhaba " + adSoyad + ", ilk girişiniz için şifre belirleyin.";
                    txtSatir2.Focus();
                    return;
                }

                if (txtSatir2.Text.Trim() == "")
                {
                    Yardimci.Uyari("Lütfen şifrenizi girin.");
                    txtSatir2.Focus();
                    return;
                }

                if (!Guvenlik.SifreDogrula(txtSatir2.Text, kayitliSifre))
                {
                    Yardimci.Uyari("Girdiğiniz şifre hatalı.");
                    return;
                }

                AktifKullaniciId = kullaniciId;
                AktifAdSoyad = adSoyad;
                AktifRol = "Kullanici";
                AnaFormuAc(new KullaniciAnaForm());
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Giriş işlemi sırasında hata: " + ex.Message);
            }
        }

        private void IlkSifreyiKaydet()
        {
            string yeniSifre = txtSatir2.Text;
            if (yeniSifre.Length < 4)
            {
                Yardimci.Uyari("Şifre en az 4 karakter olmalıdır.");
                return;
            }
            if (yeniSifre != txtSatir3.Text)
            {
                Yardimci.Uyari("Şifreler birbiriyle eşleşmiyor.");
                return;
            }

            Veritabani.KomutCalistir(
                "UPDATE kullanicilar SET sifre = @sifre WHERE kullanici_id = @id",
                new MySqlParameter("@sifre", Guvenlik.SifreyiKoru(yeniSifre)),
                new MySqlParameter("@id", bekleyenKullaniciId));

            AktifKullaniciId = bekleyenKullaniciId;
            AktifAdSoyad = bekleyenKullaniciAdSoyad;
            AktifRol = "Kullanici";
            Yardimci.Bilgi("Şifreniz oluşturuldu! Hoş geldiniz, " + AktifAdSoyad + ".");
            AnaFormuAc(new KullaniciAnaForm());
        }

        private void AnaFormuAc(Form anaForm)
        {
            this.Hide();
            anaForm.FormClosed += new FormClosedEventHandler(AnaForm_FormClosed);
            anaForm.Show();
        }

        private void AnaForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            AktifKullaniciId = 0;
            AktifAdSoyad = string.Empty;
            AktifRol = string.Empty;
            this.Show();
            ModDegistir(yoneticiSecili);
        }
    }
}
