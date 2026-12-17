using System;
using System.Data;
using System.Windows.Forms;

namespace TURSA
{
    public partial class SurusSonucuKontrol : UserControl
    {
        private YonetimAnaForm anaForm;
        private int surusId;
        private bool gecmistenAcildi;

        public SurusSonucuKontrol(YonetimAnaForm anaForm, int surusId, bool gecmistenAcildi)
        {
            InitializeComponent();
            this.anaForm = anaForm;
            this.surusId = surusId;
            this.gecmistenAcildi = gecmistenAcildi;
            btnGeri.Text = gecmistenAcildi ? "Geçmişe Dön" : "Yeni Sürüş";
        }

        private void SurusSonucuKontrol_Load(object sender, EventArgs e)
        {
            try
            {
                DataRow surus;
                DataTable sonuc = Sorgular.SonucSiralamasi(surusId, out surus);
                if (surus == null)
                {
                    Yardimci.Hata("Sürüş bulunamadı.");
                    return;
                }

                string durum = surus["durum"].ToString();
                string durumMetni = "Sürüş devam ediyor";
                if (durum == "TAMAMLANDI")
                {
                    durumMetni = "Sürüş tamamlandı";
                }
                else if (durum == "IPTAL")
                {
                    durumMetni = "Sürüş iptal edildi";
                }

                lblOzet.Text = durumMetni + "\n" + surus["pist_adi"] + "   •   " + surus["tur_sayisi"] + " tur" +
                               "   •   " + sonuc.Rows.Count + " katılımcı   •   " + Convert.ToDateTime(surus["baslangic_zamani"]).ToString("dd.MM.yyyy HH:mm");

                tablo.DataSource = sonuc;
                PodyumuDoldur(sonuc);
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Sonuçlar yüklenemedi: " + ex.Message);
            }
        }

        private void PodyumuDoldur(DataTable sonuc)
        {
            Panel[] kartlar = { pnlBirinci, pnlIkinci, pnlUcuncu };
            Label[] adlar = { lblAd1, lblAd2, lblAd3 };
            Label[] sureler = { lblSure1, lblSure2, lblSure3 };

            for (int i = 0; i < 3; i++)
            {
                if (i < sonuc.Rows.Count)
                {
                    kartlar[i].Visible = true;
                    adlar[i].Text = sonuc.Rows[i]["Katılımcı"].ToString();
                    sureler[i].Text = sonuc.Rows[i]["Toplam Süre"].ToString();
                }
                else
                {
                    kartlar[i].Visible = false;
                }
            }
        }

        private void tablo_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Yardimci.SutunGizle(tablo, "kullanici_id");
            if (tablo.Columns.Contains("Sıra"))
            {
                tablo.Columns["Sıra"].FillWeight = 40;
            }
            if (tablo.Columns.Contains("Tur Süreleri"))
            {
                tablo.Columns["Tur Süreleri"].FillWeight = 260;
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            if (gecmistenAcildi)
            {
                anaForm.IcerikGoster(new SurusGecmisiKontrol(anaForm));
            }
            else
            {
                anaForm.IcerikGoster(new SurusHazirlikKontrol(anaForm));
            }
        }
    }
}
