using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace TURSA
{
    public partial class AylikSiralamaKontrol : UserControl
    {
        private int benimId;

        public AylikSiralamaKontrol(int benimId)
        {
            InitializeComponent();
            this.benimId = benimId;
            if (benimId > 0)
            {
                lblAciklama.Text += " Bu ekran yalnızca görüntüleme içindir.";
            }
        }

        private void AylikSiralamaKontrol_Load(object sender, EventArgs e)
        {
            try
            {
                cmbPist.DisplayMember = "pist_adi";
                cmbPist.ValueMember = "pist_id";
                cmbPist.DataSource = Sorgular.PistListesi(false);
                Listele();
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Pistler yüklenemedi: " + ex.Message);
            }
        }

        private void cmbPist_SelectedIndexChanged(object sender, EventArgs e)
        {
            Listele();
        }

        private void dtpAy_ValueChanged(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            if (cmbPist.SelectedValue == null || cmbPist.SelectedValue is DataRowView)
            {
                return;
            }

            try
            {
                DataTable sonuc = Sorgular.AylikSiralama(Convert.ToInt32(cmbPist.SelectedValue), dtpAy.Value);
                tablo.DataSource = sonuc;

                if (benimId == 0)
                {
                    lblBenimSiram.Text = sonuc.Rows.Count + " sürücü sıralamada";
                    return;
                }

                lblBenimSiram.Text = "Bu pist ve ayda sürüşünüz yok.";
                foreach (DataRow satir in sonuc.Rows)
                {
                    if ((int)satir["kullanici_id"] == benimId)
                    {
                        lblBenimSiram.Text = "Sıralamadaki yerim: " + satir["Sıra"] + " / " + sonuc.Rows.Count + "   •   En iyi turum: " + satir["En İyi Tur"];
                    }
                }
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Sıralama yüklenemedi: " + ex.Message);
            }
        }

        private void tablo_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Yardimci.SutunGizle(tablo, "kullanici_id");
            if (tablo.Columns.Contains("Sıra"))
            {
                tablo.Columns["Sıra"].FillWeight = 40;
            }
        }

        private void tablo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataRowView satir = tablo.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (satir == null)
            {
                return;
            }

            if (benimId > 0 && (int)satir["kullanici_id"] == benimId)
            {
                e.CellStyle.BackColor = Color.FromArgb(219, 232, 252);
                e.CellStyle.ForeColor = Yardimci.Mavi;
                e.CellStyle.Font = Yardimci.KalinYazi;
            }
            else if ((int)satir["Sıra"] <= 3)
            {
                e.CellStyle.Font = Yardimci.KalinYazi;
            }
        }
    }
}
