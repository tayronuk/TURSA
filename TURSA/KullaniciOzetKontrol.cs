using System;
using System.Data;
using System.Windows.Forms;

namespace TURSA
{
    public partial class KullaniciOzetKontrol : UserControl
    {
        private int kullaniciId;

        public KullaniciOzetKontrol(int kullaniciId)
        {
            InitializeComponent();
            this.kullaniciId = kullaniciId;
        }

        private void KullaniciOzetKontrol_Load(object sender, EventArgs e)
        {
            try
            {
                DataTable gecmis = Sorgular.KullaniciGecmisi(kullaniciId);
                lblTamamlanan.Text = gecmis.Rows.Count.ToString();

                long enIyi = 0;
                string enIyiPist = string.Empty;
                foreach (DataRow satir in gecmis.Rows)
                {
                    long sure = (long)satir["en_iyi_ms"];
                    if (sure > 0 && (enIyi == 0 || sure < enIyi))
                    {
                        enIyi = sure;
                        enIyiPist = satir["Pist"].ToString();
                    }
                }
                lblEnIyiTur.Text = enIyi > 0 ? Yardimci.SureYaz(enIyi) : "-";
                lblEnIyiPist.Text = enIyiPist;

                lblSiralama.Text = "-";
                lblSiralamaPist.Text = string.Empty;
                if (gecmis.Rows.Count > 0)
                {
                    int sonPistId = (int)gecmis.Rows[0]["pist_id"];
                    DataTable siralama = Sorgular.AylikSiralama(sonPistId, DateTime.Now);
                    foreach (DataRow satir in siralama.Rows)
                    {
                        if ((int)satir["kullanici_id"] == kullaniciId)
                        {
                            lblSiralama.Text = satir["Sıra"] + ".";
                            lblSiralamaPist.Text = gecmis.Rows[0]["Pist"].ToString();
                        }
                    }
                }

                DataTable son = gecmis.Clone();
                for (int i = 0; i < gecmis.Rows.Count && i < 10; i++)
                {
                    son.ImportRow(gecmis.Rows[i]);
                }
                tablo.DataSource = son;
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Bilgiler yüklenemedi: " + ex.Message);
            }
        }

        private void tablo_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Yardimci.SutunGizle(tablo, "pist_id", "en_iyi_ms", "kart_no", "odeme", "tur_sureleri");
        }
    }
}
