using System;
using System.Drawing;
using System.Windows.Forms;

namespace TURSA
{
    public partial class YonetimAnaForm : Form
    {
        public YonetimAnaForm()
        {
            InitializeComponent();
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }

        private void YonetimAnaForm_Load(object sender, EventArgs e)
        {
            if (Form1.AktifRol != "Yonetici" || Form1.AktifKullaniciId == 0)
            {
                Yardimci.Uyari("Bu ekran için yönetici girişi gerekir.");
                Close();
                return;
            }

            lblKullanici.Text = Form1.AktifAdSoyad + "\nYönetici";
            btnGenelBakis_Click(null, EventArgs.Empty);
        }

        public void IcerikGoster(UserControl ekran)
        {
            pnlIcerik.Controls.Clear();
            ekran.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(ekran);
        }

        private void MenuSec(Button secilen, UserControl ekran)
        {
            Button[] menu = { btnGenelBakis, btnKullanicilar, btnPistler, btnKartlar, btnBakimKayitlari,
                              btnSurusBaslat, btnSurusGecmisi, btnLiderlikTablosu, btnRaporlar, btnAyarlar };
            foreach (Button buton in menu)
            {
                bool secili = buton == secilen;
                buton.BackColor = secili ? Yardimci.LacivertAcik : Yardimci.Lacivert;
                buton.Font = new Font("Segoe UI", 10.5F, secili ? FontStyle.Bold : FontStyle.Regular);
            }
            IcerikGoster(ekran);
        }

        private void btnGenelBakis_Click(object sender, EventArgs e)
        {
            MenuSec(btnGenelBakis, new GenelBakisKontrol());
        }

        private void btnKullanicilar_Click(object sender, EventArgs e)
        {
            MenuSec(btnKullanicilar, new KullaniciYonetimiKontrol());
        }

        private void btnPistler_Click(object sender, EventArgs e)
        {
            MenuSec(btnPistler, new PistYonetimiKontrol());
        }

        private void btnKartlar_Click(object sender, EventArgs e)
        {
            MenuSec(btnKartlar, new KartYonetimiKontrol());
        }

        private void btnBakimKayitlari_Click(object sender, EventArgs e)
        {
            MenuSec(btnBakimKayitlari, new BakimKayitlariKontrol());
        }

        private void btnSurusBaslat_Click(object sender, EventArgs e)
        {
            MenuSec(btnSurusBaslat, new SurusHazirlikKontrol(this));
        }

        private void btnSurusGecmisi_Click(object sender, EventArgs e)
        {
            MenuSec(btnSurusGecmisi, new SurusGecmisiKontrol(this));
        }

        private void btnLiderlikTablosu_Click(object sender, EventArgs e)
        {
            MenuSec(btnLiderlikTablosu, new AylikSiralamaKontrol(0));
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            MenuSec(btnRaporlar, new RaporlarKontrol());
        }

        private void btnAyarlar_Click(object sender, EventArgs e)
        {
            MenuSec(btnAyarlar, new IsletmeAyarlariKontrol());
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
