using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public partial class KartYonetimiKontrol : UserControl
    {
        private string[] durumKodlari = { "KULLANILABILIR", "BAKIMDA", "ARIZALI" };
        private int secilenId = 0;

        public KartYonetimiKontrol()
        {
            InitializeComponent();
        }

        private void KartYonetimiKontrol_Load(object sender, EventArgs e)
        {
            Listele();
            FormuTemizle();
        }

        private void Listele()
        {
            try
            {
                DataTable dt = Veritabani.VeriGetir(
                    "SELECT liste.kart_id, liste.durum AS durum_kodu, liste.kart_no AS `Kart No`, " +
                    "CASE liste.durum WHEN 'KULLANILABILIR' THEN 'Kullanılabilir' WHEN 'BAKIMDA' THEN 'Bakımda' ELSE 'Arızalı' END AS `Durum`, " +
                    "liste.bakim_araligi_tur AS `Bakım Aralığı`, liste.toplam_tur AS `Toplam Tur`, " +
                    "liste.son_bakimdan_sonra AS `Son Bakımdan Sonra`, " +
                    "IF(liste.son_bakimdan_sonra >= liste.bakim_araligi_tur, 'Bakım zamanı', '') AS `Uyarı` " +
                    "FROM (" + Sorgular.KartListesi + ") liste " +
                    "ORDER BY FIELD(liste.durum, 'KULLANILABILIR', 'BAKIMDA', 'ARIZALI'), liste.kart_no");
                tablo.DataSource = dt;
                Yardimci.SutunGizle(tablo, "kart_id", "durum_kodu");
                tablo.ClearSelection();

                int kullanilabilir = 0, bakimda = 0, arizali = 0;
                foreach (DataRow satir in dt.Rows)
                {
                    string durum = satir["durum_kodu"].ToString();
                    if (durum == "KULLANILABILIR") kullanilabilir++;
                    else if (durum == "BAKIMDA") bakimda++;
                    else arizali++;
                }
                lblKullanilabilir.Text = kullanilabilir.ToString();
                lblBakimda.Text = bakimda.ToString();
                lblArizali.Text = arizali.ToString();
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Kartlar listelenemedi: " + ex.Message);
            }
        }

        private void tablo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            string sutun = tablo.Columns[e.ColumnIndex].Name;
            if (e.Value == null)
            {
                return;
            }

            if (sutun == "Durum")
            {
                string durum = e.Value.ToString();
                e.CellStyle.ForeColor = durum == "Kullanılabilir" ? Yardimci.Yesil : (durum == "Bakımda" ? Yardimci.Turuncu : Yardimci.Kirmizi);
                e.CellStyle.Font = Yardimci.KalinYazi;
            }
            else if (sutun == "Uyarı")
            {
                e.CellStyle.ForeColor = Yardimci.Turuncu;
                e.CellStyle.Font = Yardimci.KalinYazi;
            }
        }

        private void tablo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow satir = tablo.Rows[e.RowIndex];
            secilenId = Convert.ToInt32(satir.Cells["kart_id"].Value);
            txtKartNo.Text = satir.Cells["Kart No"].Value.ToString();
            cmbDurum.SelectedIndex = Array.IndexOf(durumKodlari, satir.Cells["durum_kodu"].Value.ToString());
            nudBakimAraligi.Value = Convert.ToDecimal(satir.Cells["Bakım Aralığı"].Value);
            btnKaydet.Text = "Güncelle";
        }

        private void FormuTemizle()
        {
            secilenId = 0;
            txtKartNo.Clear();
            cmbDurum.SelectedIndex = 0;
            nudBakimAraligi.Value = 500;
            btnKaydet.Text = "Ekle";
            tablo.ClearSelection();
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            string kartNo = txtKartNo.Text.Trim();
            if (kartNo == "")
            {
                Yardimci.Uyari("Kart numarası boş bırakılamaz.");
                return;
            }

            string durum = durumKodlari[cmbDurum.SelectedIndex];

            try
            {
                if (secilenId != 0 && durum != "KULLANILABILIR")
                {
                    int aktifSurus = Convert.ToInt32(Veritabani.TekDegerGetir(
                        "SELECT COUNT(*) FROM katilimcilar ka JOIN suruslar s ON s.surus_id = ka.surus_id " +
                        "WHERE ka.kart_id = @kart AND s.durum = 'DEVAM'",
                        new MySqlParameter("@kart", secilenId)));
                    if (aktifSurus > 0)
                    {
                        Yardimci.Uyari("Bu kart devam eden bir sürüşte kullanılıyor. Sürüş bitince durumunu değiştirebilirsiniz.");
                        return;
                    }
                }

                MySqlParameter[] parametreler =
                {
                    new MySqlParameter("@no", kartNo),
                    new MySqlParameter("@durum", durum),
                    new MySqlParameter("@aralik", (int)nudBakimAraligi.Value),
                    new MySqlParameter("@id", secilenId)
                };

                if (secilenId == 0)
                {
                    Veritabani.KomutCalistir(
                        "INSERT INTO kartlar (kart_no, durum, bakim_araligi_tur) VALUES (@no, @durum, @aralik)", parametreler);
                }
                else
                {
                    Veritabani.KomutCalistir(
                        "UPDATE kartlar SET kart_no = @no, durum = @durum, bakim_araligi_tur = @aralik WHERE kart_id = @id", parametreler);
                }

                Listele();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                if (Yardimci.TekrarKayitHatasiMi(ex))
                {
                    Yardimci.Uyari("Bu kart numarası zaten kayıtlı.");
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
                Yardimci.Uyari("Silmek için listeden bir kart seçin.");
                return;
            }

            try
            {
                int kayitSayisi = Convert.ToInt32(Veritabani.TekDegerGetir(
                    "SELECT (SELECT COUNT(*) FROM katilimcilar WHERE kart_id = @id) + (SELECT COUNT(*) FROM bakimlar WHERE kart_id = @id)",
                    new MySqlParameter("@id", secilenId)));
                if (kayitSayisi > 0)
                {
                    Yardimci.Uyari("Bu kartın sürüş veya bakım kaydı olduğu için silinemez.");
                    return;
                }

                if (!Yardimci.Onayla(txtKartNo.Text + " numaralı kart silinsin mi?"))
                {
                    return;
                }

                Veritabani.KomutCalistir("DELETE FROM kartlar WHERE kart_id = @id", new MySqlParameter("@id", secilenId));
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
