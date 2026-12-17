using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public partial class KullaniciYonetimiKontrol : UserControl
    {
        private int secilenId = 0;
        private string fotoYolu = string.Empty;

        public KullaniciYonetimiKontrol()
        {
            InitializeComponent();
        }

        private void KullaniciYonetimiKontrol_Load(object sender, EventArgs e)
        {
            Listele();
            FormuTemizle();
        }

        private void Listele()
        {
            try
            {
                tablo.DataSource = Veritabani.VeriGetir(
                    "SELECT kullanici_id, fotograf_yolu, personel_notu, ad AS `Ad`, soyad AS `Soyad`, telefon AS `Telefon`, " +
                    "IF(sifre IS NULL, 'İlk giriş bekliyor', 'Belirlenmiş') AS `Şifre`, " +
                    "DATE_FORMAT(kayit_tarihi, '%d.%m.%Y') AS `Kayıt Tarihi` " +
                    "FROM kullanicilar WHERE CONCAT(ad, ' ', soyad, ' ', telefon) LIKE @ara COLLATE utf8mb4_tr_0900_ai_ci " +
                    "ORDER BY ad, soyad",
                    new MySqlParameter("@ara", "%" + txtArama.Text.Trim() + "%"));
                Yardimci.SutunGizle(tablo, "kullanici_id", "fotograf_yolu", "personel_notu");
                tablo.ClearSelection();
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Kullanıcılar listelenemedi: " + ex.Message);
            }
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            Listele();
        }

        private void tablo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow satir = tablo.Rows[e.RowIndex];
            secilenId = Convert.ToInt32(satir.Cells["kullanici_id"].Value);
            txtAd.Text = satir.Cells["Ad"].Value.ToString();
            txtSoyad.Text = satir.Cells["Soyad"].Value.ToString();
            txtTelefon.Text = satir.Cells["Telefon"].Value.ToString();
            txtNot.Text = satir.Cells["personel_notu"].Value.ToString();
            fotoYolu = satir.Cells["fotograf_yolu"].Value.ToString();
            pbFoto.Image = Yardimci.ResimYukle(fotoYolu);
            btnKaydet.Text = "Güncelle";
        }

        private void FormuTemizle()
        {
            secilenId = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtNot.Clear();
            fotoYolu = string.Empty;
            pbFoto.Image = null;
            btnKaydet.Text = "Ekle";
            tablo.ClearSelection();
            txtAd.Focus();
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btnFotografSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosyaSec = new OpenFileDialog();
            dosyaSec.Title = "Kullanıcı fotoğrafı seçin";
            dosyaSec.Filter = "Resim dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
            if (dosyaSec.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                fotoYolu = Yardimci.FotografKopyala(dosyaSec.FileName);
                pbFoto.Image = Yardimci.ResimYukle(fotoYolu);
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Fotoğraf kopyalanamadı: " + ex.Message);
            }
        }

        private void lnkFotografiKaldir_Click(object sender, EventArgs e)
        {
            fotoYolu = string.Empty;
            pbFoto.Image = null;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string telefon = Guvenlik.TelefonTemizle(txtTelefon.Text);

            if (ad == "" || soyad == "")
            {
                Yardimci.Uyari("Ad ve soyad alanları boş bırakılamaz.");
                return;
            }
            if (telefon.Length < 10 || telefon.Length > 15)
            {
                Yardimci.Uyari("Telefon numarası 10-15 rakamdan oluşmalıdır.");
                return;
            }

            try
            {
                MySqlParameter[] parametreler =
                {
                    new MySqlParameter("@ad", ad),
                    new MySqlParameter("@soyad", soyad),
                    new MySqlParameter("@tel", telefon),
                    new MySqlParameter("@foto", Yardimci.BosIseNull(fotoYolu)),
                    new MySqlParameter("@not", Yardimci.BosIseNull(txtNot.Text)),
                    new MySqlParameter("@id", secilenId)
                };

                if (secilenId == 0)
                {
                    Veritabani.KomutCalistir(
                        "INSERT INTO kullanicilar (ad, soyad, telefon, fotograf_yolu, personel_notu) VALUES (@ad, @soyad, @tel, @foto, @not)",
                        parametreler);
                    Yardimci.Bilgi("Kullanıcı eklendi. Kullanıcı ilk girişte kendi şifresini belirleyecek.");
                }
                else
                {
                    Veritabani.KomutCalistir(
                        "UPDATE kullanicilar SET ad = @ad, soyad = @soyad, telefon = @tel, fotograf_yolu = @foto, personel_notu = @not WHERE kullanici_id = @id",
                        parametreler);
                    Yardimci.Bilgi("Kullanıcı bilgileri güncellendi.");
                }

                Listele();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                if (Yardimci.TekrarKayitHatasiMi(ex))
                {
                    Yardimci.Uyari("Bu telefon numarası başka bir kullanıcıya kayıtlı.");
                }
                else
                {
                    Yardimci.Hata("Kayıt sırasında hata: " + ex.Message);
                }
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenId == 0)
            {
                Yardimci.Uyari("Silmek için listeden bir kullanıcı seçin.");
                return;
            }

            try
            {
                int surusSayisi = Convert.ToInt32(Veritabani.TekDegerGetir(
                    "SELECT COUNT(*) FROM katilimcilar WHERE kullanici_id = @id", new MySqlParameter("@id", secilenId)));
                if (surusSayisi > 0)
                {
                    Yardimci.Uyari("Bu kullanıcının sürüş geçmişi olduğu için silinemez.");
                    return;
                }

                if (!Yardimci.Onayla(txtAd.Text + " " + txtSoyad.Text + " silinsin mi?"))
                {
                    return;
                }

                Veritabani.KomutCalistir("DELETE FROM kullanicilar WHERE kullanici_id = @id", new MySqlParameter("@id", secilenId));
                Listele();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Silme sırasında hata: " + ex.Message);
            }
        }
    }
}
