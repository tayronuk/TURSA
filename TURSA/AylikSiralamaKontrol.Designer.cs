namespace TURSA
{
    partial class AylikSiralamaKontrol
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.tablo = new System.Windows.Forms.DataGridView();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbPist = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpAy = new System.Windows.Forms.DateTimePicker();
            this.lblBenimSiram = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.pnlIcerik.SuspendLayout();
            this.pnlUst.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            this.pnlIcerik.BackColor = System.Drawing.Color.White;
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(28, 164);
            this.pnlIcerik.Padding = new System.Windows.Forms.Padding(1);
            this.pnlIcerik.Size = new System.Drawing.Size(1034, 612);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Controls.Add(this.tablo);
            this.pnlIcerik.Controls.Add(this.lblAciklama);
            this.tablo.AllowUserToAddRows = false;
            this.tablo.AllowUserToDeleteRows = false;
            this.tablo.AllowUserToResizeRows = false;
            this.tablo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tablo.BackgroundColor = System.Drawing.Color.White;
            this.tablo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.tablo.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.tablo.ColumnHeadersHeight = 38;
            this.tablo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.tablo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tablo.EnableHeadersVisualStyles = false;
            this.tablo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tablo.GridColor = System.Drawing.Color.FromArgb(220, 228, 240);
            this.tablo.Location = new System.Drawing.Point(1, 41);
            this.tablo.MultiSelect = false;
            this.tablo.ReadOnly = true;
            this.tablo.RowHeadersVisible = false;
            this.tablo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablo.Size = new System.Drawing.Size(1032, 570);
            this.tablo.Name = "tablo";
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(233, 239, 248);
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(24, 54, 93);
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(233, 239, 248);
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.tablo.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(219, 232, 252);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.tablo.DefaultCellStyle = dataGridViewCellStyle2;
            this.tablo.RowTemplate.Height = 34;
            this.tablo.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.tablo_DataBindingComplete);
            this.tablo.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.tablo_CellFormatting);
            this.lblAciklama.BackColor = System.Drawing.Color.White;
            this.lblAciklama.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblAciklama.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAciklama.Location = new System.Drawing.Point(1, 1);
            this.lblAciklama.Padding = new System.Windows.Forms.Padding(16, 12, 0, 0);
            this.lblAciklama.Size = new System.Drawing.Size(1032, 40);
            this.lblAciklama.Text = "Seçilen pist ve aydaki tamamlanan sürüşlerin en iyi tur süresine göre sıralama.";
            this.lblAciklama.Name = "lblAciklama";
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(28, 68);
            this.pnlUst.Padding = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.pnlUst.Size = new System.Drawing.Size(1034, 96);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Controls.Add(this.panel1);
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Size = new System.Drawing.Size(1034, 78);
            this.panel1.Name = "panel1";
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cmbPist);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dtpAy);
            this.panel1.Controls.Add(this.lblBenimSiram);
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label2.Location = new System.Drawing.Point(20, 10);
            this.label2.MaximumSize = new System.Drawing.Size(200, 0);
            this.label2.Size = new System.Drawing.Size(24, 21);
            this.label2.Text = "Pist";
            this.label2.Name = "label2";
            this.cmbPist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPist.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.cmbPist.Location = new System.Drawing.Point(20, 32);
            this.cmbPist.Size = new System.Drawing.Size(240, 21);
            this.cmbPist.Name = "cmbPist";
            this.cmbPist.SelectedIndexChanged += new System.EventHandler(this.cmbPist_SelectedIndexChanged);
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label3.Location = new System.Drawing.Point(280, 10);
            this.label3.MaximumSize = new System.Drawing.Size(200, 0);
            this.label3.Size = new System.Drawing.Size(18, 21);
            this.label3.Text = "Ay";
            this.label3.Name = "label3";
            this.dtpAy.CustomFormat = "MMMM yyyy";
            this.dtpAy.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.dtpAy.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpAy.Location = new System.Drawing.Point(280, 32);
            this.dtpAy.ShowUpDown = true;
            this.dtpAy.Size = new System.Drawing.Size(200, 26);
            this.dtpAy.Name = "dtpAy";
            this.dtpAy.ValueChanged += new System.EventHandler(this.dtpAy_ValueChanged);
            this.lblBenimSiram.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBenimSiram.ForeColor = System.Drawing.Color.FromArgb(41, 98, 216);
            this.lblBenimSiram.Location = new System.Drawing.Point(510, 26);
            this.lblBenimSiram.Size = new System.Drawing.Size(370, 40);
            this.lblBenimSiram.Name = "lblBenimSiram";
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblBaslik.Location = new System.Drawing.Point(28, 20);
            this.lblBaslik.Size = new System.Drawing.Size(1034, 48);
            this.lblBaslik.Text = "Liderlik Tablosu";
            this.lblBaslik.Name = "lblBaslik";
            this.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Padding = new System.Windows.Forms.Padding(28, 20, 28, 24);
            this.Size = new System.Drawing.Size(1090, 800);
            this.Name = "AylikSiralamaKontrol";
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.lblBaslik);
            this.Load += new System.EventHandler(this.AylikSiralamaKontrol_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).EndInit();
            this.pnlIcerik.ResumeLayout(false);
            this.pnlUst.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlIcerik;
        private System.Windows.Forms.DataGridView tablo;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbPist;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpAy;
        private System.Windows.Forms.Label lblBenimSiram;
        private System.Windows.Forms.Label lblBaslik;
    }
}
