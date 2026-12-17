using System;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;
using KartSinyal;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public partial class CanliSurusKontrol : UserControl
    {
        private YonetimAnaForm anaForm;
        private int surusId;
        private int hedefTur;
        private long baslangicFarki;
        private Stopwatch kronometre = new Stopwatch();
        private SinyalToplayici sinyalToplayici = new SinyalToplayici();
        private DataTable katilimcilar;

        public CanliSurusKontrol(YonetimAnaForm anaForm, int surusId)
        {
            InitializeComponent();
            this.anaForm = anaForm;
            this.surusId = surusId;
        }

        private void CanliSurusKontrol_Load(object sender, EventArgs e)
        {
            try
            {
                DataRow surus = Sorgular.SurusBilgisi(surusId);
                if (surus == null || surus["durum"].ToString() != "DEVAM")
                {
                    Yardimci.Uyari("Bu sürüş devam etmiyor.");
                    return;
                }

                hedefTur = Convert.ToInt32(surus["tur_sayisi"]);
                DateTime baslangic = Convert.ToDateTime(surus["baslangic_zamani"]);
                lblPistBilgisi.Text = surus["pist_adi"].ToString().ToUpper() + "   •   " + hedefTur + " TUR";
                lblBaslangic.Text = "Başlangıç: " + baslangic.ToString("HH:mm:ss");

                baslangicFarki = (long)(DateTime.Now - baslangic).TotalMilliseconds;
                kronometre.Restart();

                KatilimcilariYukle();
                SureyiGoster();
                zamanlayici.Start();
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Canlı sürüş yüklenemedi: " + ex.Message);
            }
        }

        private void KatilimcilariYukle()
        {
            DataTable ozet = Sorgular.KatilimciOzetleri(surusId);

            katilimcilar = new DataTable();
            katilimcilar.Columns.Add("katilimci_id", typeof(int));
            katilimcilar.Columns.Add("tamamlanan_tur", typeof(int));
            katilimcilar.Columns.Add("son_toplam", typeof(long));
            katilimcilar.Columns.Add("en_iyi", typeof(long));
            katilimcilar.Columns.Add("Katılımcı", typeof(string));
            katilimcilar.Columns.Add("Kart", typeof(string));
            katilimcilar.Columns.Add("Tur", typeof(string));
            katilimcilar.Columns.Add("Son Tur", typeof(string));
            katilimcilar.Columns.Add("En İyi Tur", typeof(string));

            foreach (DataRow satir in ozet.Rows)
            {
                int tamamlanan = Convert.ToInt32(satir["tamamlanan_tur"]);
                long sonToplam = Convert.ToInt64(satir["toplam_sure"]);
                long enIyi = satir["en_iyi_tur"] == DBNull.Value ? 0 : Convert.ToInt64(satir["en_iyi_tur"]);
                string sonTur = "-";
                if (satir["tur_listesi"] != DBNull.Value)
                {
                    string[] parcalar = satir["tur_listesi"].ToString().Split(',');
                    sonTur = Yardimci.SureYaz(Convert.ToInt64(parcalar[parcalar.Length - 1]));
                }

                katilimcilar.Rows.Add(
                    Convert.ToInt32(satir["katilimci_id"]), tamamlanan, sonToplam, enIyi,
                    satir["ad_soyad"].ToString(), satir["kart_no"].ToString(),
                    tamamlanan + " / " + hedefTur, sonTur, enIyi == 0 ? "-" : Yardimci.SureYaz(enIyi));

                if (tamamlanan < hedefTur)
                {
                    sinyalToplayici.KartEkle(satir["kart_no"].ToString(), GecenSure());
                }
            }

            tablo.DataSource = katilimcilar;

            if (!tablo.Columns.Contains("Islem"))
            {
                DataGridViewButtonColumn butonSutunu = new DataGridViewButtonColumn();
                butonSutunu.Name = "Islem";
                butonSutunu.HeaderText = "İşlem";
                butonSutunu.FlatStyle = FlatStyle.Flat;
                tablo.Columns.Add(butonSutunu);
            }
        }

        private long GecenSure()
        {
            return baslangicFarki + kronometre.ElapsedMilliseconds;
        }

        private void SureyiGoster()
        {
            lblSure.Text = Yardimci.SureYaz(GecenSure());
        }

        private bool HedefeUlasti(DataRow satir)
        {
            return (int)satir["tamamlanan_tur"] >= hedefTur;
        }

        private void zamanlayici_Tick(object sender, EventArgs e)
        {
            if (Parent == null)
            {
                zamanlayici.Stop();
                return;
            }

            SureyiGoster();

            if (chkSinyal.Checked)
            {
                foreach (TurSinyali sinyal in sinyalToplayici.SinyalleriTopla(GecenSure()))
                {
                    foreach (DataRow satir in katilimcilar.Rows)
                    {
                        if (satir["Kart"].ToString() == sinyal.KartNo)
                        {
                            TurKaydet(satir, sinyal.ZamanMs);
                            break;
                        }
                    }
                }
            }
        }

        private void tablo_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Yardimci.SutunGizle(tablo, "katilimci_id", "tamamlanan_tur", "son_toplam", "en_iyi");
        }

        private void tablo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || tablo.Columns[e.ColumnIndex].Name != "Islem")
            {
                return;
            }

            DataRow satir = ((DataRowView)tablo.Rows[e.RowIndex].DataBoundItem).Row;
            e.Value = HedefeUlasti(satir) ? "Tamamladı" : "Tur Kaydet";
            e.CellStyle.ForeColor = HedefeUlasti(satir) ? Yardimci.Yesil : Yardimci.Mavi;
            e.CellStyle.Font = Yardimci.KalinYazi;
        }

        private void tablo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || tablo.Columns[e.ColumnIndex].Name != "Islem")
            {
                return;
            }

            DataRow satir = ((DataRowView)tablo.Rows[e.RowIndex].DataBoundItem).Row;
            if (HedefeUlasti(satir))
            {
                Yardimci.Bilgi(satir["Katılımcı"] + " hedef tur sayısını tamamladı.");
                return;
            }

            long simdi = GecenSure();
            TurKaydet(satir, simdi);
            if (!HedefeUlasti(satir))
            {
                sinyalToplayici.KartEkle(satir["Kart"].ToString(), simdi);
            }
        }

        private void TurKaydet(DataRow satir, long toplam)
        {
            string kartNo = satir["Kart"].ToString();
            if (HedefeUlasti(satir))
            {
                sinyalToplayici.KartCikar(kartNo);
                return;
            }

            long turSuresi = toplam - (long)satir["son_toplam"];
            int turNo = (int)satir["tamamlanan_tur"] + 1;
            if (turSuresi <= 0)
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir(
                    "INSERT INTO turlar (katilimci_id, tur_no, sure_ms) VALUES (@katilimci, @no, @sure)",
                    new MySqlParameter("@katilimci", (int)satir["katilimci_id"]),
                    new MySqlParameter("@no", turNo),
                    new MySqlParameter("@sure", turSuresi));

                long enIyi = (long)satir["en_iyi"];
                if (enIyi == 0 || turSuresi < enIyi)
                {
                    enIyi = turSuresi;
                }

                satir["tamamlanan_tur"] = turNo;
                satir["son_toplam"] = toplam;
                satir["en_iyi"] = enIyi;
                satir["Tur"] = turNo + " / " + hedefTur;
                satir["Son Tur"] = Yardimci.SureYaz(turSuresi);
                satir["En İyi Tur"] = Yardimci.SureYaz(enIyi);

                if (HedefeUlasti(satir))
                {
                    sinyalToplayici.KartCikar(kartNo);
                }
                tablo.Invalidate();
            }
            catch (Exception ex)
            {
                if (Yardimci.TekrarKayitHatasiMi(ex))
                {
                    Yardimci.Uyari("Bu tur numarası bu katılımcı için zaten kaydedilmiş.");
                    KatilimcilariYukle();
                }
                else
                {
                    Yardimci.Hata("Tur kaydedilemedi: " + ex.Message);
                }
            }
        }

        private void btnBitir_Click(object sender, EventArgs e)
        {
            if (!Yardimci.Onayla("Sürüş bitirilsin ve sonuçlar kaydedilsin mi?"))
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir(
                    "UPDATE suruslar SET durum = 'TAMAMLANDI', bitis_zamani = @bitis WHERE surus_id = @id AND durum = 'DEVAM'",
                    new MySqlParameter("@bitis", DateTime.Now),
                    new MySqlParameter("@id", surusId));
                zamanlayici.Stop();
                anaForm.IcerikGoster(new SurusSonucuKontrol(anaForm, surusId, false));
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Sürüş bitirilemedi: " + ex.Message);
            }
        }

        private void btnSurusuIptalEt_Click(object sender, EventArgs e)
        {
            if (!Yardimci.Onayla("Sürüş iptal edilsin mi? İptal edilen sürüş sıralamaya katılmaz."))
            {
                return;
            }

            try
            {
                Veritabani.KomutCalistir(
                    "UPDATE suruslar SET durum = 'IPTAL', bitis_zamani = @bitis WHERE surus_id = @id AND durum = 'DEVAM'",
                    new MySqlParameter("@bitis", DateTime.Now),
                    new MySqlParameter("@id", surusId));
                zamanlayici.Stop();
                anaForm.IcerikGoster(new SurusHazirlikKontrol(anaForm));
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Sürüş iptal edilemedi: " + ex.Message);
            }
        }
    }
}
