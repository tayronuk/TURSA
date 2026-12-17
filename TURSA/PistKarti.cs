using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace TURSA
{
    public partial class PistKarti : UserControl
    {
        private PistYonetimiKontrol pistEkrani;
        private DataRow satir;

        public PistKarti(PistYonetimiKontrol pistEkrani, DataRow satir)
        {
            InitializeComponent();
            this.pistEkrani = pistEkrani;
            this.satir = satir;

            string durum = satir["gorunen_durum"].ToString();
            Color renk = Yardimci.Kirmizi;
            if (durum == "Açık")
            {
                renk = Yardimci.Yesil;
            }
            else if (durum == "Dolu")
            {
                renk = Yardimci.Turuncu;
            }

            lblPistAdi.Text = satir["pist_adi"].ToString();
            lblDurum.Text = durum;
            lblDurum.ForeColor = renk;
            lblDurum.BackColor = Color.FromArgb(30, renk);
            lblUcret.Text = "Tur: " + Yardimci.ParaYaz(Convert.ToDecimal(satir["tur_ucreti"]));
            lblBilgi.Text = "Kapasite: " + satir["kapasite"] + "   •   Min: " + satir["minimum_katilimci"] + "   •   " + satir["uzunluk_m"] + " m";
            pbResim.Image = Yardimci.ResimYukle(satir["fotograf_yolu"].ToString());
        }

        private void lnkDuzenle_Click(object sender, EventArgs e)
        {
            pistEkrani.PistSec(satir);
        }
    }
}
