namespace TURSA
{
    partial class PistKarti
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
            this.pbResim = new System.Windows.Forms.PictureBox();
            this.lblPistAdi = new System.Windows.Forms.Label();
            this.lblDurum = new System.Windows.Forms.Label();
            this.lblUcret = new System.Windows.Forms.Label();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.lnkDuzenle = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.pbResim)).BeginInit();
            this.SuspendLayout();
            this.pbResim.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.pbResim.Location = new System.Drawing.Point(0, 0);
            this.pbResim.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbResim.Size = new System.Drawing.Size(268, 150);
            this.pbResim.Name = "pbResim";
            this.lblPistAdi.AutoEllipsis = true;
            this.lblPistAdi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblPistAdi.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblPistAdi.Location = new System.Drawing.Point(16, 162);
            this.lblPistAdi.Size = new System.Drawing.Size(150, 26);
            this.lblPistAdi.Text = "Pist adı";
            this.lblPistAdi.Name = "lblPistAdi";
            this.lblDurum.BackColor = System.Drawing.Color.FromArgb(30, 22, 148, 93);
            this.lblDurum.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDurum.ForeColor = System.Drawing.Color.FromArgb(22, 148, 93);
            this.lblDurum.Location = new System.Drawing.Point(176, 164);
            this.lblDurum.Size = new System.Drawing.Size(78, 24);
            this.lblDurum.Text = "Açık";
            this.lblDurum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDurum.Name = "lblDurum";
            this.lblUcret.AutoSize = true;
            this.lblUcret.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblUcret.Location = new System.Drawing.Point(16, 196);
            this.lblUcret.Size = new System.Drawing.Size(74, 23);
            this.lblUcret.Text = "Tur: 0,00 TL";
            this.lblUcret.Name = "lblUcret";
            this.lblBilgi.AutoSize = true;
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBilgi.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblBilgi.Location = new System.Drawing.Point(16, 222);
            this.lblBilgi.Size = new System.Drawing.Size(182, 21);
            this.lblBilgi.Text = "Kapasite: 8   •   Min: 1   •   800 m";
            this.lblBilgi.Name = "lblBilgi";
            this.lnkDuzenle.AutoSize = true;
            this.lnkDuzenle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lnkDuzenle.Location = new System.Drawing.Point(16, 258);
            this.lnkDuzenle.Size = new System.Drawing.Size(57, 23);
            this.lnkDuzenle.Text = "Düzenle";
            this.lnkDuzenle.Name = "lnkDuzenle";
            this.lnkDuzenle.Click += new System.EventHandler(this.lnkDuzenle_Click);
            this.BackColor = System.Drawing.Color.White;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Size = new System.Drawing.Size(270, 300);
            this.Name = "PistKarti";
            this.Controls.Add(this.pbResim);
            this.Controls.Add(this.lblPistAdi);
            this.Controls.Add(this.lblDurum);
            this.Controls.Add(this.lblUcret);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.lnkDuzenle);
            ((System.ComponentModel.ISupportInitialize)(this.pbResim)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.PictureBox pbResim;
        private System.Windows.Forms.Label lblPistAdi;
        private System.Windows.Forms.Label lblDurum;
        private System.Windows.Forms.Label lblUcret;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.LinkLabel lnkDuzenle;
    }
}
