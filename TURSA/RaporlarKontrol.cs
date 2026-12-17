using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace TURSA
{
    public partial class RaporlarKontrol : UserControl
    {
        private DataTable raporTablosu;
        private int yazdirilanSatir = 0;
        private int sayfaNo = 0;

        public RaporlarKontrol()
        {
            InitializeComponent();
        }

        private void RaporlarKontrol_Load(object sender, EventArgs e)
        {
            dtpBaslangic.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpBitis.Value = DateTime.Today;

            try
            {
                DataTable pistler = Veritabani.VeriGetir("SELECT pist_id, pist_adi FROM pistler ORDER BY pist_adi");
                DataRow tumu = pistler.NewRow();
                tumu["pist_id"] = 0;
                tumu["pist_adi"] = "Tüm pistler";
                pistler.Rows.InsertAt(tumu, 0);
                cmbPist.DisplayMember = "pist_adi";
                cmbPist.ValueMember = "pist_id";
                cmbPist.DataSource = pistler;
                RaporuOlustur();
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Rapor ekranı yüklenemedi: " + ex.Message);
            }
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            RaporuOlustur();
        }

        private void RaporuOlustur()
        {
            if (dtpBaslangic.Value.Date > dtpBitis.Value.Date)
            {
                Yardimci.Uyari("Başlangıç tarihi bitiş tarihinden sonra olamaz.");
                return;
            }

            try
            {
                int pistId = cmbPist.SelectedValue == null ? 0 : Convert.ToInt32(cmbPist.SelectedValue);
                raporTablosu = Veritabani.VeriGetir(
                    "SELECT DATE_FORMAT(s.baslangic_zamani, '%d.%m.%Y %H:%i') AS `Tarih / Saat`, p.pist_adi AS `Pist`, " +
                    "CONCAT(s.tur_sayisi, ' tur') AS `Sürüş türü`, COUNT(ka.katilimci_id) AS `Katılımcı`, " +
                    "TIME_FORMAT(TIMEDIFF(s.bitis_zamani, s.baslangic_zamani), '%H:%i:%s') AS `Süre`, " +
                    "SUM(ka.odeme_alindi) * s.tur_sayisi * s.tur_ucreti AS `Tahsil Edilen (TL)` " +
                    "FROM suruslar s " +
                    "JOIN pistler p ON p.pist_id = s.pist_id " +
                    "JOIN katilimcilar ka ON ka.surus_id = s.surus_id " +
                    "WHERE s.durum = 'TAMAMLANDI' AND s.baslangic_zamani >= @bas AND s.baslangic_zamani < @bit " +
                    "AND (@pist = 0 OR s.pist_id = @pist) " +
                    "GROUP BY s.surus_id " +
                    "ORDER BY s.baslangic_zamani DESC",
                    new MySqlParameter("@bas", dtpBaslangic.Value.Date),
                    new MySqlParameter("@bit", dtpBitis.Value.Date.AddDays(1)),
                    new MySqlParameter("@pist", pistId));

                tablo.DataSource = raporTablosu;
                tablo.Columns["Tahsil Edilen (TL)"].DefaultCellStyle.Format = "N2";

                int katilimci = 0;
                decimal gelir = 0;
                foreach (DataRow satir in raporTablosu.Rows)
                {
                    katilimci += Convert.ToInt32(satir["Katılımcı"]);
                    gelir += Convert.ToDecimal(satir["Tahsil Edilen (TL)"]);
                }
                lblSurus.Text = raporTablosu.Rows.Count.ToString();
                lblKatilimci.Text = katilimci.ToString();
                lblGelir.Text = Yardimci.ParaYaz(gelir);
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Rapor oluşturulamadı: " + ex.Message);
            }
        }

        private void btnPdfOlarakKaydet_Click(object sender, EventArgs e)
        {
            DosyaKaydet("PDF dosyası (*.pdf)|*.pdf", true);
        }

        private void btnCsvOlarakKaydet_Click(object sender, EventArgs e)
        {
            DosyaKaydet("CSV dosyası (*.csv)|*.csv", false);
        }

        private void DosyaKaydet(string filtre, bool pdf)
        {
            if (raporTablosu == null || raporTablosu.Rows.Count == 0)
            {
                Yardimci.Uyari("Seçilen aralıkta dışa aktarılacak sürüş yok.");
                return;
            }

            SaveFileDialog kaydet = new SaveFileDialog();
            kaydet.Filter = filtre;
            kaydet.FileName = "TURSA_Rapor_" + dtpBaslangic.Value.ToString("yyyyMMdd") + "_" + dtpBitis.Value.ToString("yyyyMMdd");
            if (kaydet.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                if (pdf)
                {
                    PdfKaydet(kaydet.FileName);
                }
                else
                {
                    CsvKaydet(kaydet.FileName);
                }
                Yardimci.Bilgi("Rapor kaydedildi:\n" + kaydet.FileName);
            }
            catch (Exception ex)
            {
                Yardimci.Hata("Dosya kaydedilemedi: " + ex.Message);
            }
        }

        private string HucreMetni(object deger)
        {
            if (deger is decimal)
            {
                return ((decimal)deger).ToString("N2");
            }
            return deger.ToString();
        }

        private void CsvKaydet(string dosyaYolu)
        {
            StreamWriter yazici = new StreamWriter(dosyaYolu, false, new UTF8Encoding(true));

            string[] basliklar = new string[raporTablosu.Columns.Count];
            for (int i = 0; i < raporTablosu.Columns.Count; i++)
            {
                basliklar[i] = raporTablosu.Columns[i].ColumnName;
            }
            yazici.WriteLine(string.Join(";", basliklar));

            foreach (DataRow satir in raporTablosu.Rows)
            {
                string[] hucreler = new string[raporTablosu.Columns.Count];
                for (int i = 0; i < raporTablosu.Columns.Count; i++)
                {
                    hucreler[i] = HucreMetni(satir[i]).Replace(";", ",");
                }
                yazici.WriteLine(string.Join(";", hucreler));
            }

            yazici.Close();
        }

        private void PdfKaydet(string dosyaYolu)
        {
            PrintDocument belge = new PrintDocument();
            belge.PrinterSettings.PrinterName = "Microsoft Print to PDF";
            if (!belge.PrinterSettings.IsValid)
            {
                throw new Exception("Bu bilgisayarda \"Microsoft Print to PDF\" bulunamadı.");
            }
            belge.PrinterSettings.PrintToFile = true;
            belge.PrinterSettings.PrintFileName = dosyaYolu;
            belge.DocumentName = "TURSA Sürüş Raporu";
            belge.PrintController = new StandardPrintController();
            belge.DefaultPageSettings.Landscape = true;
            belge.DefaultPageSettings.Margins = new Margins(50, 50, 50, 50);
            yazdirilanSatir = 0;
            sayfaNo = 0;
            belge.PrintPage += new PrintPageEventHandler(Belge_PrintPage);
            belge.Print();
        }

        private void Belge_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle alan = e.MarginBounds;
            Font baslik = new Font("Segoe UI", 16F, FontStyle.Bold);
            Font normal = new Font("Segoe UI", 9.5F);
            Font kalin = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            Pen cizgi = new Pen(Color.FromArgb(200, 210, 225));
            int y = alan.Top;
            sayfaNo++;

            g.DrawString("Sayfa " + sayfaNo, normal, Brushes.Gray, alan.Right - 60, alan.Bottom + 10);
            if (sayfaNo == 1)
            {
                object isletme = Veritabani.TekDegerGetir("SELECT isletme_adi FROM isletme_ayarlari WHERE ayar_id = 1");
                string isletmeAdi = isletme == null ? "TURSA" : isletme.ToString();

                g.DrawString(isletmeAdi + " - Sürüş Raporu", baslik, Brushes.Black, alan.Left, y);
                y += 34;
                g.DrawString("Tarih aralığı: " + dtpBaslangic.Value.ToString("dd.MM.yyyy") + " - " + dtpBitis.Value.ToString("dd.MM.yyyy") +
                    "     Pist: " + cmbPist.Text + "     Oluşturma: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm"), normal, Brushes.Black, alan.Left, y);
                y += 24;
                g.DrawString("Tamamlanan sürüş: " + lblSurus.Text + "     Katılımcı: " + lblKatilimci.Text + "     Tahsil edilen toplam: " + lblGelir.Text,
                    kalin, Brushes.Black, alan.Left, y);
                y += 34;
            }

            int sutunSayisi = raporTablosu.Columns.Count;
            float sutunGenisligi = (float)alan.Width / sutunSayisi;
            for (int i = 0; i < sutunSayisi; i++)
            {
                g.DrawString(raporTablosu.Columns[i].ColumnName, kalin, Brushes.Black, alan.Left + i * sutunGenisligi, y);
            }
            y += 24;
            g.DrawLine(cizgi, alan.Left, y - 4, alan.Right, y - 4);

            e.HasMorePages = false;
            while (yazdirilanSatir < raporTablosu.Rows.Count)
            {
                if (y + 22 > alan.Bottom)
                {
                    e.HasMorePages = true;
                    break;
                }

                DataRow satir = raporTablosu.Rows[yazdirilanSatir];
                for (int i = 0; i < sutunSayisi; i++)
                {
                    g.DrawString(HucreMetni(satir[i]), normal, Brushes.Black, alan.Left + i * sutunGenisligi, y);
                }
                y += 22;
                g.DrawLine(cizgi, alan.Left, y - 3, alan.Right, y - 3);
                yazdirilanSatir++;
            }
        }
    }
}
