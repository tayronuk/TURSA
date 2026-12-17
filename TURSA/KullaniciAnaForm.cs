using System;
using System.Drawing;
using System.Windows.Forms;

namespace TURSA
{
    public partial class KullaniciAnaForm : Form
    {
        public KullaniciAnaForm()
        {
            InitializeComponent();
            this.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        }

        private void KullaniciAnaForm_Load(object sender, EventArgs e)
        {
            if (Form1.AktifRol != "Kullanici" || Form1.AktifKullaniciId == 0)
            {
                Yardimci.Uyari("Bu ekran için kullanıcı girişi gerekir.");
                Close();
                return;
            }

            lblKullanici.Text = Form1.AktifAdSoyad + "\nKullanıcı";
            btnAnaSayfa_Click(null, EventArgs.Empty);
        }

        private void MenuSec(Button secilen, UserControl ekran)
        {
            Button[] menu = { btnAnaSayfa, btnSurusGecmisim, btnLiderlikTablosu, btnHesabim };
            foreach (Button buton in menu)
            {
                bool secili = buton == secilen;
                buton.BackColor = secili ? Yardimci.LacivertAcik : Yardimci.Lacivert;
                buton.Font = new Font("Segoe UI", 10.5F, secili ? FontStyle.Bold : FontStyle.Regular);
            }

            pnlIcerik.Controls.Clear();
            ekran.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(ekran);
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            MenuSec(btnAnaSayfa, new KullaniciOzetKontrol(Form1.AktifKullaniciId));
        }

        private void btnSurusGecmisim_Click(object sender, EventArgs e)
        {
            MenuSec(btnSurusGecmisim, new KullaniciGecmisKontrol(Form1.AktifKullaniciId));
        }

        private void btnLiderlikTablosu_Click(object sender, EventArgs e)
        {
            MenuSec(btnLiderlikTablosu, new AylikSiralamaKontrol(Form1.AktifKullaniciId));
        }

        private void btnHesabim_Click(object sender, EventArgs e)
        {
            MenuSec(btnHesabim, new HesabimKontrol(Form1.AktifKullaniciId));
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
