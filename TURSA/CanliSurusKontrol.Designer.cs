namespace TURSA
{
    partial class CanliSurusKontrol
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
            this.components = new System.ComponentModel.Container();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.tablo = new System.Windows.Forms.DataGridView();
            this.pnlAlt = new System.Windows.Forms.Panel();
            this.chkSinyal = new System.Windows.Forms.CheckBox();
            this.btnSurusuIptalEt = new System.Windows.Forms.Button();
            this.btnBitir = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblPistBilgisi = new System.Windows.Forms.Label();
            this.lblSure = new System.Windows.Forms.Label();
            this.lblBaslangic = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.zamanlayici = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.pnlIcerik.SuspendLayout();
            this.pnlAlt.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlUst.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            this.pnlIcerik.BackColor = System.Drawing.Color.White;
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(28, 218);
            this.pnlIcerik.Padding = new System.Windows.Forms.Padding(1);
            this.pnlIcerik.Size = new System.Drawing.Size(1034, 558);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Controls.Add(this.tablo);
            this.pnlIcerik.Controls.Add(this.pnlAlt);
            this.pnlIcerik.Controls.Add(this.panel2);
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
            this.tablo.Location = new System.Drawing.Point(1, 47);
            this.tablo.MultiSelect = false;
            this.tablo.ReadOnly = true;
            this.tablo.RowHeadersVisible = false;
            this.tablo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablo.Size = new System.Drawing.Size(1032, 444);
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
            this.tablo.RowTemplate.Height = 44;
            this.tablo.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tablo_CellContentClick);
            this.tablo.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.tablo_CellFormatting);
            this.tablo.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.tablo_DataBindingComplete);
            this.pnlAlt.BackColor = System.Drawing.Color.White;
            this.pnlAlt.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlAlt.Location = new System.Drawing.Point(1, 491);
            this.pnlAlt.Size = new System.Drawing.Size(1032, 66);
            this.pnlAlt.Name = "pnlAlt";
            this.pnlAlt.Controls.Add(this.btnSurusuIptalEt);
            this.pnlAlt.Controls.Add(this.chkSinyal);
            this.pnlAlt.Controls.Add(this.btnBitir);
            this.btnSurusuIptalEt.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnSurusuIptalEt.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSurusuIptalEt.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSurusuIptalEt.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSurusuIptalEt.ForeColor = System.Drawing.Color.White;
            this.btnSurusuIptalEt.Location = new System.Drawing.Point(16, 14);
            this.btnSurusuIptalEt.Size = new System.Drawing.Size(170, 36);
            this.btnSurusuIptalEt.Text = "Sürüşü İptal Et";
            this.btnSurusuIptalEt.UseVisualStyleBackColor = false;
            this.btnSurusuIptalEt.Name = "btnSurusuIptalEt";
            this.btnSurusuIptalEt.FlatAppearance.BorderSize = 0;
            this.btnSurusuIptalEt.Click += new System.EventHandler(this.btnSurusuIptalEt_Click);
            this.btnBitir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBitir.BackColor = System.Drawing.Color.FromArgb(196, 72, 72);
            this.btnBitir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBitir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBitir.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnBitir.ForeColor = System.Drawing.Color.White;
            this.btnBitir.Location = new System.Drawing.Point(816, 12);
            this.btnBitir.Size = new System.Drawing.Size(200, 42);
            this.btnBitir.Text = "Bitir";
            this.btnBitir.UseVisualStyleBackColor = false;
            this.btnBitir.Name = "btnBitir";
            this.btnBitir.FlatAppearance.BorderSize = 0;
            this.btnBitir.Click += new System.EventHandler(this.btnBitir_Click);
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(1, 1);
            this.panel2.Size = new System.Drawing.Size(1032, 46);
            this.panel2.Name = "panel2";
            this.panel2.Controls.Add(this.label1);
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.label1.Location = new System.Drawing.Point(16, 12);
            this.label1.Size = new System.Drawing.Size(300, 26);
            this.label1.Text = "Katılımcı tur takibi";
            this.label1.Name = "label1";
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(28, 68);
            this.pnlUst.Padding = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.pnlUst.Size = new System.Drawing.Size(1034, 150);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Controls.Add(this.panel3);
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Size = new System.Drawing.Size(1034, 132);
            this.panel3.Name = "panel3";
            this.panel3.Controls.Add(this.lblPistBilgisi);
            this.panel3.Controls.Add(this.lblSure);
            this.panel3.Controls.Add(this.lblBaslangic);
            this.lblPistBilgisi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPistBilgisi.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblPistBilgisi.Location = new System.Drawing.Point(24, 16);
            this.lblPistBilgisi.Size = new System.Drawing.Size(600, 26);
            this.lblPistBilgisi.Name = "lblPistBilgisi";
            this.lblSure.Font = new System.Drawing.Font("Segoe UI", 40F, System.Drawing.FontStyle.Bold);
            this.lblSure.ForeColor = System.Drawing.Color.FromArgb(24, 54, 93);
            this.lblSure.Location = new System.Drawing.Point(20, 44);
            this.lblSure.Size = new System.Drawing.Size(520, 76);
            this.lblSure.Text = "00:00.000";
            this.lblSure.Name = "lblSure";
            this.lblBaslangic.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblBaslangic.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblBaslangic.Location = new System.Drawing.Point(620, 66);
            this.lblBaslangic.Size = new System.Drawing.Size(260, 26);
            this.lblBaslangic.Name = "lblBaslangic";
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblBaslik.Location = new System.Drawing.Point(28, 20);
            this.lblBaslik.Size = new System.Drawing.Size(1034, 48);
            this.lblBaslik.Text = "Canlı Sürüş";
            this.lblBaslik.Name = "lblBaslik";
            this.chkSinyal.Checked = true;
            this.chkSinyal.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkSinyal.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.chkSinyal.Location = new System.Drawing.Point(206, 20);
            this.chkSinyal.Size = new System.Drawing.Size(420, 26);
            this.chkSinyal.Text = "Kart sinyallerini otomatik al (KartSinyal kütüphanesi)";
            this.chkSinyal.Name = "chkSinyal";
            this.zamanlayici.Interval = 47;
            this.zamanlayici.Tick += new System.EventHandler(this.zamanlayici_Tick);
            this.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Padding = new System.Windows.Forms.Padding(28, 20, 28, 24);
            this.Size = new System.Drawing.Size(1090, 800);
            this.Name = "CanliSurusKontrol";
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.lblBaslik);
            this.Load += new System.EventHandler(this.CanliSurusKontrol_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).EndInit();
            this.pnlIcerik.ResumeLayout(false);
            this.pnlAlt.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.pnlUst.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlIcerik;
        private System.Windows.Forms.DataGridView tablo;
        private System.Windows.Forms.Panel pnlAlt;
        private System.Windows.Forms.Button btnSurusuIptalEt;
        private System.Windows.Forms.CheckBox chkSinyal;
        private System.Windows.Forms.Button btnBitir;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblPistBilgisi;
        private System.Windows.Forms.Label lblSure;
        private System.Windows.Forms.Label lblBaslangic;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Timer zamanlayici;
    }
}
