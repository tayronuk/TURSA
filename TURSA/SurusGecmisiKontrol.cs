using System;
using System.Windows.Forms;

namespace TURSA
{
    public partial class SurusGecmisiKontrol : UserControl
    {
        private YonetimAnaForm anaForm;

        public SurusGecmisiKontrol(YonetimAnaForm anaForm)
        {
            InitializeComponent();
            this.anaForm = anaForm;
        }

        private void SurusGecmisiKontrol_Load(object sender, EventArgs e)
        {
            try
            {
                tablo.DataSource = Veritabani.VeriGetir(
                    "SELECT s.surus_id, DATE_FORMAT(s.baslangic_zamani, '%d.%m.%Y %H:%i') AS `Tarih / Saat`, p.pist_adi AS `Pist`, " +
                    "CONCAT(s.tur_sayisi, ' tur') AS `Sürüş`, CONCAT(COUNT(ka.katilimci_id), ' kişi') AS `Katılımcı`, " +
                    "IF(s.durum = 'TAMAMLANDI', CONCAT(FORMAT(SUM(ka.odeme_alindi) * s.tur_sayisi * s.tur_ucreti, 2, 'tr_TR'), ' TL'), '-') AS `Gelir`, " +
                    "IF(s.durum = 'TAMAMLANDI', 'Tamamlandı', 'İptal') AS `Durum` " +
                    "FROM suruslar s " +
                    "JOIN pistler p ON p.pist_id = s.pist_id " +
                    "JOIN katilimcilar ka ON ka.surus_id = s.surus_id " +
                    "WHERE s.durum <> 'DEVAM' " +
                    "GROUP BY s.surus_id " +
                    "ORDER BY s.baslangic_zamani DESC");
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Sürüş geçmişi yüklenemedi: " + ex.Message);
            }
        }

        private void tablo_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            Yardimci.SutunGizle(tablo, "surus_id");
        }

        private void tablo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (tablo.Columns[e.ColumnIndex].Name == "Durum" && e.Value != null)
            {
                e.CellStyle.ForeColor = e.Value.ToString() == "Tamamlandı" ? Yardimci.Yesil : Yardimci.Kirmizi;
                e.CellStyle.Font = Yardimci.KalinYazi;
            }
        }

        private void tablo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DetayAc();
            }
        }

        private void btnDetayiAc_Click(object sender, EventArgs e)
        {
            DetayAc();
        }

        private void DetayAc()
        {
            if (tablo.CurrentRow == null)
            {
                Yardimci.Uyari("Listeden bir sürüş seçin.");
                return;
            }

            int surusId = Convert.ToInt32(tablo.CurrentRow.Cells["surus_id"].Value);
            anaForm.IcerikGoster(new SurusSonucuKontrol(anaForm, surusId, true));
        }
    }
}
