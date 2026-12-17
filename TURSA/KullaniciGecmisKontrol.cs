using System;
using System.Data;
using System.Windows.Forms;

namespace TURSA
{
    public partial class KullaniciGecmisKontrol : UserControl
    {
        private int kullaniciId;

        public KullaniciGecmisKontrol(int kullaniciId)
        {
            InitializeComponent();
            this.kullaniciId = kullaniciId;
        }

        private void KullaniciGecmisKontrol_Load(object sender, EventArgs e)
        {
            try
            {
                tablo.DataSource = Sorgular.KullaniciGecmisi(kullaniciId);
                DetayGoster();
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Sürüş geçmişi yüklenemedi: " + ex.Message);
            }
        }

        private void tablo_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Yardimci.SutunGizle(tablo, "pist_id", "en_iyi_ms", "kart_no", "odeme", "tur_sureleri");
        }

        private void tablo_SelectionChanged(object sender, EventArgs e)
        {
            DetayGoster();
        }

        private void DetayGoster()
        {
            if (tablo.CurrentRow == null || tablo.CurrentRow.DataBoundItem == null)
            {
                lblDetayBilgi.Text = "Henüz tamamlanmış sürüşünüz yok.";
                lblTurSureleri.Text = string.Empty;
                lblOdeme.Text = string.Empty;
                lblEnIyi.Text = string.Empty;
                return;
            }

            DataRowView satir = (DataRowView)tablo.CurrentRow.DataBoundItem;
            lblDetayBilgi.Text = "Pist: " + satir["Pist"] + "     Tarih: " + satir["Tarih"] + "     Kart: " + satir["kart_no"];
            lblTurSureleri.Text = "Tur süreleri: " + satir["tur_sureleri"];
            lblOdeme.Text = "Ödeme: " + satir["odeme"];
            lblEnIyi.Text = "En iyi tur: " + satir["En İyi Tur"];
        }
    }
}
