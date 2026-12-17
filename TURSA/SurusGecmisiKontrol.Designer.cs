namespace TURSA
{
    partial class SurusGecmisiKontrol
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
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.btnDetayiAc = new System.Windows.Forms.Button();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).BeginInit();
            this.pnlIcerik.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            this.pnlIcerik.BackColor = System.Drawing.Color.White;
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(28, 68);
            this.pnlIcerik.Padding = new System.Windows.Forms.Padding(1);
            this.pnlIcerik.Size = new System.Drawing.Size(1034, 708);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Controls.Add(this.tablo);
            this.pnlIcerik.Controls.Add(this.label1);
            this.pnlIcerik.Controls.Add(this.panel1);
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
            this.tablo.Location = new System.Drawing.Point(1, 57);
            this.tablo.MultiSelect = false;
            this.tablo.ReadOnly = true;
            this.tablo.RowHeadersVisible = false;
            this.tablo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.tablo.Size = new System.Drawing.Size(1032, 614);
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
            this.tablo.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tablo_CellDoubleClick);
            this.tablo.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.tablo_CellFormatting);
            this.tablo.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.tablo_DataBindingComplete);
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.label1.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.label1.Location = new System.Drawing.Point(1, 671);
            this.label1.Padding = new System.Windows.Forms.Padding(16, 8, 0, 0);
            this.label1.Size = new System.Drawing.Size(1032, 36);
            this.label1.Text = "Sürüş ayrıntısında katılımcılar, kart numaraları, ödeme durumu ve tüm tur süreleri görüntülenir.";
            this.label1.Name = "label1";
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(1, 1);
            this.panel1.Size = new System.Drawing.Size(1032, 56);
            this.panel1.Name = "panel1";
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.btnDetayiAc);
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.label2.Location = new System.Drawing.Point(16, 16);
            this.label2.Size = new System.Drawing.Size(420, 26);
            this.label2.Text = "Geçmiş sürüşler (en yeni üstte)";
            this.label2.Name = "label2";
            this.btnDetayiAc.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDetayiAc.BackColor = System.Drawing.Color.FromArgb(41, 98, 216);
            this.btnDetayiAc.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDetayiAc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDetayiAc.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnDetayiAc.ForeColor = System.Drawing.Color.White;
            this.btnDetayiAc.Location = new System.Drawing.Point(866, 10);
            this.btnDetayiAc.Size = new System.Drawing.Size(150, 36);
            this.btnDetayiAc.Text = "Detayı Aç";
            this.btnDetayiAc.UseVisualStyleBackColor = false;
            this.btnDetayiAc.Name = "btnDetayiAc";
            this.btnDetayiAc.FlatAppearance.BorderSize = 0;
            this.btnDetayiAc.Click += new System.EventHandler(this.btnDetayiAc_Click);
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(28, 68);
            this.pnlUst.Padding = new System.Windows.Forms.Padding(0, 0, 0, 18);
            this.pnlUst.Size = new System.Drawing.Size(1034, 0);
            this.pnlUst.Name = "pnlUst";
            this.lblBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblBaslik.Location = new System.Drawing.Point(28, 20);
            this.lblBaslik.Size = new System.Drawing.Size(1034, 48);
            this.lblBaslik.Text = "Sürüş Geçmişi";
            this.lblBaslik.Name = "lblBaslik";
            this.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Padding = new System.Windows.Forms.Padding(28, 20, 28, 24);
            this.Size = new System.Drawing.Size(1090, 800);
            this.Name = "SurusGecmisiKontrol";
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.lblBaslik);
            this.Load += new System.EventHandler(this.SurusGecmisiKontrol_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tablo)).EndInit();
            this.pnlIcerik.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlIcerik;
        private System.Windows.Forms.DataGridView tablo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnDetayiAc;
        private System.Windows.Forms.Panel pnlUst;
        private System.Windows.Forms.Label lblBaslik;
    }
}
