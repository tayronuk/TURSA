using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public partial class SurusHazirlikKontrol : UserControl
    {
        private YonetimAnaForm anaForm;
        private DataTable katilimcilar = new DataTable();

        public SurusHazirlikKontrol(YonetimAnaForm anaForm)
        {
            InitializeComponent();
            this.anaForm = anaForm;

            katilimcilar.Columns.Add("kullanici_id", typeof(int));
            katilimcilar.Columns.Add("kart_id", typeof(int));
            katilimcilar.Columns.Add("Kullanıcı", typeof(string));
            katilimcilar.Columns.Add("Kart", typeof(string));
            katilimcilar.Columns.Add("Kart Durumu", typeof(string));
            katilimcilar.Columns.Add("Ücret", typeof(decimal));
            katilimcilar.Columns.Add("Ödeme Alındı", typeof(bool));
            tablo.DataSource = katilimcilar;
        }

        private void SurusHazirlikKontrol_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            try
            {
                cmbPist.DisplayMember = "pist_adi";
                cmbPist.ValueMember = "pist_id";
                cmbPist.DataSource = Sorgular.PistListesi(true);

                cmbKullanici.DisplayMember = "gorunen";
                cmbKullanici.ValueMember = "kullanici_id";
                cmbKullanici.DataSource = Veritabani.VeriGetir(
                    "SELECT kullanici_id, CONCAT(ad, ' ', soyad, '  -  ', telefon) AS gorunen FROM kullanicilar ORDER BY ad, soyad");

                cmbKart.DisplayMember = "kart_no";
                cmbKart.ValueMember = "kart_id";
                cmbKart.DataSource = Veritabani.VeriGetir(
                    "SELECT k.kart_id, k.kart_no FROM kartlar k WHERE k.durum = 'KULLANILABILIR' AND NOT EXISTS (" +
                    "SELECT 1 FROM katilimcilar ka JOIN suruslar s ON s.surus_id = ka.surus_id " +
                    "WHERE ka.kart_id = k.kart_id AND s.durum = 'DEVAM') ORDER BY k.kart_no");

                DataTable devamEdenler = Veritabani.VeriGetir(
                    "SELECT s.surus_id, CONCAT(p.pist_adi, '  -  ', DATE_FORMAT(s.baslangic_zamani, '%H:%i'), ' başladı') AS gorunen " +
                    "FROM suruslar s JOIN pistler p ON p.pist_id = s.pist_id WHERE s.durum = 'DEVAM' ORDER BY s.baslangic_zamani");
                cmbDevamEden.DisplayMember = "gorunen";
                cmbDevamEden.ValueMember = "surus_id";
                cmbDevamEden.DataSource = devamEdenler;
                pnlDevamEden.Visible = devamEdenler.Rows.Count > 0;

                UcretleriGuncelle();
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Sürüş hazırlığı bilgileri yüklenemedi: " + ex.Message);
            }
        }

        private DataRowView SeciliPist()
        {
            return cmbPist.SelectedItem as DataRowView;
        }

        private decimal UcretHesapla()
        {
            DataRowView pist = SeciliPist();
            if (pist == null)
            {
                return 0;
            }
            return nudTurSayisi.Value * Convert.ToDecimal(pist["tur_ucreti"]);
        }

        private void cmbPist_SelectedIndexChanged(object sender, EventArgs e)
        {
            UcretleriGuncelle();
        }

        private void nudTurSayisi_ValueChanged(object sender, EventArgs e)
        {
            UcretleriGuncelle();
        }

        private void UcretleriGuncelle()
        {
            DataRowView pist = SeciliPist();
            if (pist == null)
            {
                lblUcret.Text = "-";
                lblPistBilgisi.Text = "Sürüş başlatılabilecek açık ve boş pist yok.";
                DurumuKontrolEt();
                return;
            }

            decimal ucret = UcretHesapla();
            lblUcret.Text = Yardimci.ParaYaz(ucret);
            lblPistBilgisi.Text = "Katılımcı sınırı: en az " + pist["minimum_katilimci"] + ", en fazla " + pist["kapasite"] +
                "   •   Tur ücreti: " + Yardimci.ParaYaz(Convert.ToDecimal(pist["tur_ucreti"]));

            foreach (DataRow satir in katilimcilar.Rows)
            {
                satir["Ücret"] = ucret;
            }
            DurumuKontrolEt();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            DataRowView pist = SeciliPist();
            if (pist == null)
            {
                Yardimci.Uyari("Önce açık ve boş bir pist seçin.");
                return;
            }
            if (cmbKullanici.SelectedValue == null || cmbKart.SelectedValue == null)
            {
                Yardimci.Uyari("Kullanıcı ve müsait kart seçin.");
                return;
            }

            int kullaniciId = Convert.ToInt32(cmbKullanici.SelectedValue);
            int kartId = Convert.ToInt32(cmbKart.SelectedValue);
            int kapasite = Convert.ToInt32(pist["kapasite"]);

            if (katilimcilar.Rows.Count >= kapasite)
            {
                Yardimci.Uyari("Pistin kapasitesi doldu (" + kapasite + " kişi).");
                return;
            }

            foreach (DataRow satir in katilimcilar.Rows)
            {
                if ((int)satir["kullanici_id"] == kullaniciId)
                {
                    Yardimci.Uyari("Bu kullanıcı zaten listede.");
                    return;
                }
                if ((int)satir["kart_id"] == kartId)
                {
                    Yardimci.Uyari("Bu kart başka bir katılımcıya atandı.");
                    return;
                }
            }

            string adSoyad = cmbKullanici.Text;
            int ayrac = adSoyad.IndexOf("  -  ");
            if (ayrac > 0)
            {
                adSoyad = adSoyad.Substring(0, ayrac);
            }

            katilimcilar.Rows.Add(kullaniciId, kartId, adSoyad, cmbKart.Text, "Kullanılabilir", UcretHesapla(), false);
            DurumuKontrolEt();
        }

        private void btnSeciliyiCikar_Click(object sender, EventArgs e)
        {
            if (tablo.CurrentRow == null || tablo.CurrentRow.DataBoundItem == null)
            {
                Yardimci.Uyari("Çıkarmak için listeden bir katılımcı seçin.");
                return;
            }
            katilimcilar.Rows.Remove(((DataRowView)tablo.CurrentRow.DataBoundItem).Row);
            DurumuKontrolEt();
        }

        private void tablo_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Yardimci.SutunGizle(tablo, "kullanici_id", "kart_id");
            foreach (DataGridViewColumn sutun in tablo.Columns)
            {
                sutun.ReadOnly = sutun.Name != "Ödeme Alındı";
            }
            if (tablo.Columns.Contains("Ücret"))
            {
                tablo.Columns["Ücret"].DefaultCellStyle.Format = "N2";
            }
        }

        private void tablo_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (tablo.IsCurrentCellDirty)
            {
                tablo.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void tablo_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            DurumuKontrolEt();
        }

        private void DurumuKontrolEt()
        {
            string sorun = BaslatmaSorunu();
            if (sorun == null)
            {
                lblDurum.Text = "Tüm katılımcıların ödemesi alındı ve seçilen kartlar kullanılabilir durumda.";
                lblDurum.ForeColor = Yardimci.Yesil;
                btnBaslat.Enabled = true;
                btnBaslat.BackColor = Yardimci.Mavi;
            }
            else
            {
                lblDurum.Text = sorun;
                lblDurum.ForeColor = Yardimci.Turuncu;
                btnBaslat.Enabled = false;
                btnBaslat.BackColor = Color.FromArgb(160, 174, 192);
            }
        }

        private string BaslatmaSorunu()
        {
            DataRowView pist = SeciliPist();
            if (pist == null)
            {
                return "Açık ve boş bir pist seçin.";
            }

            int minimum = Convert.ToInt32(pist["minimum_katilimci"]);
            int kapasite = Convert.ToInt32(pist["kapasite"]);
            int sayi = katilimcilar.Rows.Count;

            if (sayi < minimum)
            {
                return "En az " + minimum + " katılımcı gerekli (şu an " + sayi + ").";
            }
            if (sayi > kapasite)
            {
                return "Katılımcı sayısı kapasiteyi aşıyor (" + kapasite + ").";
            }
            foreach (DataRow satir in katilimcilar.Rows)
            {
                if (!(bool)satir["Ödeme Alındı"])
                {
                    return "Tüm katılımcıların ödemesi alınmadan sürüş başlatılamaz.";
                }
            }
            return null;
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            string sorun = BaslatmaSorunu();
            if (sorun != null)
            {
                Yardimci.Uyari(sorun);
                return;
            }

            DataRowView pist = SeciliPist();
            int pistId = Convert.ToInt32(pist["pist_id"]);
            int surusId = 0;

            MySqlConnection baglanti = Veritabani.BaglantiGetir();
            MySqlTransaction islem = null;
            try
            {
                baglanti.Open();
                islem = baglanti.BeginTransaction();

                MySqlCommand komut = new MySqlCommand("SELECT durum FROM pistler WHERE pist_id = @pist FOR UPDATE", baglanti, islem);
                komut.Parameters.AddWithValue("@pist", pistId);
                object pistDurumu = komut.ExecuteScalar();
                if (pistDurumu == null || pistDurumu.ToString() != "ACIK")
                {
                    throw new Exception("Seçilen pist kapalı.");
                }

                komut = new MySqlCommand("SELECT COUNT(*) FROM suruslar WHERE pist_id = @pist AND durum = 'DEVAM'", baglanti, islem);
                komut.Parameters.AddWithValue("@pist", pistId);
                if (Convert.ToInt32(komut.ExecuteScalar()) > 0)
                {
                    throw new Exception("Bu pistte devam eden bir sürüş var.");
                }

                foreach (DataRow satir in katilimcilar.Rows)
                {
                    komut = new MySqlCommand("SELECT durum FROM kartlar WHERE kart_id = @kart FOR UPDATE", baglanti, islem);
                    komut.Parameters.AddWithValue("@kart", satir["kart_id"]);
                    object kartDurumu = komut.ExecuteScalar();
                    if (kartDurumu == null || kartDurumu.ToString() != "KULLANILABILIR")
                    {
                        throw new Exception(satir["Kart"] + " numaralı kart kullanılabilir değil.");
                    }

                    komut = new MySqlCommand(
                        "SELECT COUNT(*) FROM katilimcilar ka JOIN suruslar s ON s.surus_id = ka.surus_id " +
                        "WHERE ka.kart_id = @kart AND s.durum = 'DEVAM'", baglanti, islem);
                    komut.Parameters.AddWithValue("@kart", satir["kart_id"]);
                    if (Convert.ToInt32(komut.ExecuteScalar()) > 0)
                    {
                        throw new Exception(satir["Kart"] + " numaralı kart başka bir sürüşte kullanılıyor.");
                    }
                }

                komut = new MySqlCommand(
                    "INSERT INTO suruslar (pist_id, yonetici_id, tur_sayisi, tur_ucreti, baslangic_zamani, durum) " +
                    "VALUES (@pist, @yonetici, @tur, @ucret, @baslangic, 'DEVAM')", baglanti, islem);
                komut.Parameters.AddWithValue("@pist", pistId);
                komut.Parameters.AddWithValue("@yonetici", Form1.AktifKullaniciId);
                komut.Parameters.AddWithValue("@tur", (int)nudTurSayisi.Value);
                komut.Parameters.AddWithValue("@ucret", Convert.ToDecimal(pist["tur_ucreti"]));
                komut.Parameters.AddWithValue("@baslangic", DateTime.Now);
                komut.ExecuteNonQuery();
                surusId = (int)komut.LastInsertedId;

                foreach (DataRow satir in katilimcilar.Rows)
                {
                    komut = new MySqlCommand(
                        "INSERT INTO katilimcilar (surus_id, kullanici_id, kart_id, odeme_alindi) " +
                        "VALUES (@surus, @kullanici, @kart, 1)", baglanti, islem);
                    komut.Parameters.AddWithValue("@surus", surusId);
                    komut.Parameters.AddWithValue("@kullanici", satir["kullanici_id"]);
                    komut.Parameters.AddWithValue("@kart", satir["kart_id"]);
                    komut.ExecuteNonQuery();
                }

                islem.Commit();
            }
            catch (Exception ex)
            {
                try
                {
                    if (islem != null)
                    {
                        islem.Rollback();
                    }
                }
                catch
                {
                }
                surusId = 0;
                Yardimci.Hata("Sürüş başlatılamadı, işlem geri alındı.\n\n" + ex.Message);
                VerileriYukle();
            }
            finally
            {
                baglanti.Close();
            }

            if (surusId > 0)
            {
                anaForm.IcerikGoster(new CanliSurusKontrol(anaForm, surusId));
            }
        }

        private void btnCanliEkraniAc_Click(object sender, EventArgs e)
        {
            if (cmbDevamEden.SelectedValue == null)
            {
                return;
            }
            anaForm.IcerikGoster(new CanliSurusKontrol(anaForm, Convert.ToInt32(cmbDevamEden.SelectedValue)));
        }
    }
}
