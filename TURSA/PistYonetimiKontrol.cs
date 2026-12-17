using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public partial class PistYonetimiKontrol : UserControl
    {
        private DataTable pistTablosu;
        private int secilenId = 0;
        private string fotoYolu = string.Empty;

        public PistYonetimiKontrol()
        {
            InitializeComponent();
        }

        private void PistYonetimiKontrol_Load(object sender, EventArgs e)
        {
            Listele();
            FormuTemizle();
        }

        private void Listele()
        {
            try
            {
                pistTablosu = Veritabani.VeriGetir(
                    "SELECT p.pist_id, p.pist_adi, p.uzunluk_m, p.minimum_katilimci, p.kapasite, p.tur_ucreti, p.fotograf_yolu, p.durum, " +
                    "CASE WHEN EXISTS (SELECT 1 FROM suruslar s WHERE s.pist_id = p.pist_id AND s.durum = 'DEVAM') THEN 'Dolu' " +
                    "WHEN p.durum = 'ACIK' THEN 'Açık' ELSE 'Kapalı' END AS gorunen_durum " +
                    "FROM pistler p ORDER BY p.pist_adi");

                pnlPistler.Controls.Clear();
                foreach (DataRow satir in pistTablosu.Rows)
                {
                    PistKarti kart = new PistKarti(this, satir);
                    kart.Margin = new Padding(0, 0, 18, 18);
                    pnlPistler.Controls.Add(kart);
                }
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Pistler listelenemedi: " + ex.Message);
            }
        }

        public void PistSec(DataRow satir)
        {
            secilenId = Convert.ToInt32(satir["pist_id"]);
            txtPistAdi.Text = satir["pist_adi"].ToString();
            nudUzunluk.Value = Convert.ToDecimal(satir["uzunluk_m"]);
            nudKapasite.Value = Convert.ToDecimal(satir["kapasite"]);
            nudMinimum.Value = Convert.ToDecimal(satir["minimum_katilimci"]);
            nudTurUcreti.Value = Convert.ToDecimal(satir["tur_ucreti"]);
            cmbDurum.SelectedIndex = satir["durum"].ToString() == "ACIK" ? 0 : 1;
            fotoYolu = satir["fotograf_yolu"].ToString();
            btnKaydet.Text = "Güncelle";
            txtPistAdi.Focus();
        }

        private void FormuTemizle()
        {
            secilenId = 0;
            txtPistAdi.Clear();
            nudUzunluk.Value = 800;
            nudMinimum.Value = 1;
            nudKapasite.Value = 8;
            nudTurUcreti.Value = 0;
            cmbDurum.SelectedIndex = 0;
            fotoYolu = string.Empty;
            btnKaydet.Text = "Ekle";
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btnFotografSec_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosyaSec = new OpenFileDialog();
            dosyaSec.Title = "Pist fotoğrafı seçin";
            dosyaSec.Filter = "Resim dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
            if (dosyaSec.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                fotoYolu = Yardimci.FotografKopyala(dosyaSec.FileName);
                Yardimci.Bilgi("Fotoğraf seçildi. Kaydetmek için Ekle veya Güncelle butonuna basın.");
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Fotoğraf kopyalanamadı: " + ex.Message);
            }
        }

        private void lnkFotografiKaldir_Click(object sender, EventArgs e)
        {
            fotoYolu = string.Empty;
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string pistAdi = txtPistAdi.Text.Trim();
            if (pistAdi == "")
            {
                Yardimci.Uyari("Pist adı boş bırakılamaz.");
                return;
            }
            if (nudMinimum.Value > nudKapasite.Value)
            {
                Yardimci.Uyari("Minimum katılımcı sayısı kapasiteden büyük olamaz.");
                return;
            }

            string durum = cmbDurum.SelectedIndex == 0 ? "ACIK" : "KAPALI";

            try
            {
                if (secilenId != 0 && durum == "KAPALI")
                {
                    int devamEden = Convert.ToInt32(Veritabani.TekDegerGetir(
                        "SELECT COUNT(*) FROM suruslar WHERE pist_id = @id AND durum = 'DEVAM'", new MySqlParameter("@id", secilenId)));
                    if (devamEden > 0)
                    {
                        Yardimci.Uyari("Bu pistte devam eden bir sürüş var. Sürüş bitmeden pist kapatılamaz.");
                        return;
                    }
                }

                MySqlParameter[] parametreler =
                {
                    new MySqlParameter("@ad", pistAdi),
                    new MySqlParameter("@uzunluk", (int)nudUzunluk.Value),
                    new MySqlParameter("@min", (int)nudMinimum.Value),
                    new MySqlParameter("@kapasite", (int)nudKapasite.Value),
                    new MySqlParameter("@tur", nudTurUcreti.Value),
                    new MySqlParameter("@durum", durum),
                    new MySqlParameter("@foto", Yardimci.BosIseNull(fotoYolu)),
                    new MySqlParameter("@id", secilenId)
                };

                if (secilenId == 0)
                {
                    Veritabani.KomutCalistir(
                        "INSERT INTO pistler (pist_adi, uzunluk_m, minimum_katilimci, kapasite, tur_ucreti, fotograf_yolu, durum) " +
                        "VALUES (@ad, @uzunluk, @min, @kapasite, @tur, @foto, @durum)", parametreler);
                }
                else
                {
                    Veritabani.KomutCalistir(
                        "UPDATE pistler SET pist_adi = @ad, uzunluk_m = @uzunluk, minimum_katilimci = @min, kapasite = @kapasite, " +
                        "tur_ucreti = @tur, fotograf_yolu = @foto, durum = @durum WHERE pist_id = @id", parametreler);
                }

                Listele();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                if (Yardimci.TekrarKayitHatasiMi(ex))
                {
                    Yardimci.Uyari("Bu isimde bir pist zaten var.");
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
                Yardimci.Uyari("Silmek için listeden bir pist seçin.");
                return;
            }

            try
            {
                int surusSayisi = Convert.ToInt32(Veritabani.TekDegerGetir(
                    "SELECT COUNT(*) FROM suruslar WHERE pist_id = @id", new MySqlParameter("@id", secilenId)));
                if (surusSayisi > 0)
                {
                    Yardimci.Uyari("Bu pistte sürüş kaydı olduğu için silinemez. İsterseniz durumunu Kapalı yapabilirsiniz.");
                    return;
                }

                if (!Yardimci.Onayla(txtPistAdi.Text + " silinsin mi?"))
                {
                    return;
                }

                Veritabani.KomutCalistir("DELETE FROM pistler WHERE pist_id = @id", new MySqlParameter("@id", secilenId));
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
