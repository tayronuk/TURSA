using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public partial class BakimKayitlariKontrol : UserControl
    {
        private int secilenId = 0;
        private int bakimAnindakiTur = 0;

        public BakimKayitlariKontrol()
        {
            InitializeComponent();
        }

        private void BakimKayitlariKontrol_Load(object sender, EventArgs e)
        {
            KartlariYukle();
            FormuTemizle();
        }

        private void KartlariYukle()
        {
            try
            {
                DataTable kartlar = Veritabani.VeriGetir(
                    "SELECT kart_id, CONCAT(kart_no, '  (', CASE durum WHEN 'KULLANILABILIR' THEN 'Kullanılabilir' WHEN 'BAKIMDA' THEN 'Bakımda' ELSE 'Arızalı' END, ')') AS gorunen " +
                    "FROM kartlar ORDER BY kart_no");
                cmbKart.DisplayMember = "gorunen";
                cmbKart.ValueMember = "kart_id";
                cmbKart.DataSource = kartlar;

                DataTable filtre = kartlar.Copy();
                DataRow tumu = filtre.NewRow();
                tumu["kart_id"] = 0;
                tumu["gorunen"] = "Tüm kartlar";
                filtre.Rows.InsertAt(tumu, 0);
                cmbFiltre.DisplayMember = "gorunen";
                cmbFiltre.ValueMember = "kart_id";
                cmbFiltre.DataSource = filtre;
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Kartlar yüklenemedi: " + ex.Message);
            }
        }

        private void cmbFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            if (cmbFiltre.SelectedValue == null || cmbFiltre.SelectedValue is DataRowView)
            {
                return;
            }

            try
            {
                tablo.DataSource = Veritabani.VeriGetir(
                    "SELECT b.bakim_id, b.kart_id, b.bakim_tarihi, b.aciklama, b.yapilan_islem, " +
                    "DATE_FORMAT(b.bakim_tarihi, '%d.%m.%Y %H:%i') AS `Tarih`, k.kart_no AS `Kart`, " +
                    "b.aciklama AS `Açıklama`, COALESCE(b.yapilan_islem, '') AS `Yapılan İşlem`, b.toplam_tur AS `Bakım Anındaki Tur` " +
                    "FROM bakimlar b JOIN kartlar k ON k.kart_id = b.kart_id " +
                    "WHERE @kart = 0 OR b.kart_id = @kart ORDER BY b.bakim_tarihi DESC, b.bakim_id DESC",
                    new MySqlParameter("@kart", Convert.ToInt32(cmbFiltre.SelectedValue)));
                Yardimci.SutunGizle(tablo, "bakim_id", "kart_id", "bakim_tarihi", "aciklama", "yapilan_islem");
                tablo.ClearSelection();
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Bakım kayıtları listelenemedi: " + ex.Message);
            }
        }

        private void cmbKart_SelectedIndexChanged(object sender, EventArgs e)
        {
            ToplamTuruGoster();
        }

        private void ToplamTuruGoster()
        {
            if (secilenId != 0 || cmbKart.SelectedValue == null || cmbKart.SelectedValue is DataRowView)
            {
                return;
            }

            try
            {
                bakimAnindakiTur = Sorgular.KartToplamTur(Convert.ToInt32(cmbKart.SelectedValue));
                lblToplamTur.Text = "Bakım anındaki toplam tur: " + bakimAnindakiTur;
            }
            catch (Exception ex)
            {
                lblToplamTur.Text = "Toplam tur hesaplanamadı: " + ex.Message;
            }
        }

        private void tablo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow satir = tablo.Rows[e.RowIndex];
            secilenId = Convert.ToInt32(satir.Cells["bakim_id"].Value);
            cmbKart.SelectedValue = satir.Cells["kart_id"].Value;
            cmbKart.Enabled = false;
            dtpTarih.Value = Convert.ToDateTime(satir.Cells["bakim_tarihi"].Value);
            txtAciklama.Text = satir.Cells["aciklama"].Value.ToString();
            txtYapilanIslem.Text = satir.Cells["yapilan_islem"].Value.ToString();
            bakimAnindakiTur = Convert.ToInt32(satir.Cells["Bakım Anındaki Tur"].Value);
            lblToplamTur.Text = "Bakım anındaki toplam tur: " + bakimAnindakiTur + " (kayıtlı değer)";
            chkKullanilabilir.Checked = false;
            chkKullanilabilir.Enabled = false;
            btnKaydet.Text = "Güncelle";
        }

        private void FormuTemizle()
        {
            secilenId = 0;
            cmbKart.Enabled = true;
            dtpTarih.Value = DateTime.Now;
            txtAciklama.Clear();
            txtYapilanIslem.Clear();
            chkKullanilabilir.Enabled = true;
            chkKullanilabilir.Checked = true;
            btnKaydet.Text = "Kaydet";
            tablo.ClearSelection();
            ToplamTuruGoster();
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbKart.SelectedValue == null)
            {
                Yardimci.Uyari("Önce Kartlar ekranından kart ekleyin.");
                return;
            }
            if (txtAciklama.Text.Trim() == "")
            {
                Yardimci.Uyari("Bakım açıklaması boş bırakılamaz.");
                return;
            }

            int kartId = Convert.ToInt32(cmbKart.SelectedValue);

            try
            {
                if (secilenId == 0)
                {
                    bakimAnindakiTur = Sorgular.KartToplamTur(kartId);
                    Veritabani.KomutCalistir(
                        "INSERT INTO bakimlar (kart_id, bakim_tarihi, aciklama, yapilan_islem, toplam_tur) " +
                        "VALUES (@kart, @tarih, @aciklama, @islem, @tur)",
                        new MySqlParameter("@kart", kartId),
                        new MySqlParameter("@tarih", dtpTarih.Value),
                        new MySqlParameter("@aciklama", txtAciklama.Text.Trim()),
                        new MySqlParameter("@islem", Yardimci.BosIseNull(txtYapilanIslem.Text)),
                        new MySqlParameter("@tur", bakimAnindakiTur));

                    if (chkKullanilabilir.Checked)
                    {
                        Veritabani.KomutCalistir(
                            "UPDATE kartlar SET durum = 'KULLANILABILIR' WHERE kart_id = @kart",
                            new MySqlParameter("@kart", kartId));
                    }
                    Yardimci.Bilgi("Bakım kaydedildi. Bakım anındaki toplam tur: " + bakimAnindakiTur);
                }
                else
                {
                    Veritabani.KomutCalistir(
                        "UPDATE bakimlar SET bakim_tarihi = @tarih, aciklama = @aciklama, yapilan_islem = @islem WHERE bakim_id = @id",
                        new MySqlParameter("@tarih", dtpTarih.Value),
                        new MySqlParameter("@aciklama", txtAciklama.Text.Trim()),
                        new MySqlParameter("@islem", Yardimci.BosIseNull(txtYapilanIslem.Text)),
                        new MySqlParameter("@id", secilenId));
                }

                KartlariYukle();
                FormuTemizle();
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Bakım kaydedilemedi: " + ex.Message);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (secilenId == 0)
            {
                Yardimci.Uyari("Silmek için listeden bir bakım kaydı seçin.");
                return;
            }
            if (!Yardimci.Onayla("Seçili bakım kaydı silinsin mi?"))
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir("DELETE FROM bakimlar WHERE bakim_id = @id", new MySqlParameter("@id", secilenId));
                FormuTemizle();
                Listele();
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Silme sırasında hata: " + ex.Message);
            }
        }
    }
}
