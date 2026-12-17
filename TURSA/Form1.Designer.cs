namespace TURSA
{
    partial class Form1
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
            this.pnlKart = new System.Windows.Forms.Panel();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.pnlModSecimi = new System.Windows.Forms.Panel();
            this.btnModKullanici = new System.Windows.Forms.Button();
            this.btnModYonetici = new System.Windows.Forms.Button();
            this.lblSatir1 = new System.Windows.Forms.Label();
            this.txtSatir1 = new System.Windows.Forms.TextBox();
            this.lblSatir2 = new System.Windows.Forms.Label();
            this.txtSatir2 = new System.Windows.Forms.TextBox();
            this.lblSatir3 = new System.Windows.Forms.Label();
            this.txtSatir3 = new System.Windows.Forms.TextBox();
            this.lblSatir4 = new System.Windows.Forms.Label();
            this.txtSatir4 = new System.Windows.Forms.TextBox();
            this.btnIslem = new System.Windows.Forms.Button();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.pnlKart.SuspendLayout();
            this.pnlModSecimi.SuspendLayout();
            this.SuspendLayout();
            this.pnlKart.BackColor = System.Drawing.Color.White;
            this.pnlKart.Location = new System.Drawing.Point(340, 158);
            this.pnlKart.Size = new System.Drawing.Size(440, 520);
            this.pnlKart.Name = "pnlKart";
            this.pnlKart.Controls.Add(this.lblBaslik);
            this.pnlKart.Controls.Add(this.lblAltBaslik);
            this.pnlKart.Controls.Add(this.pnlModSecimi);
            this.pnlKart.Controls.Add(this.lblSatir1);
            this.pnlKart.Controls.Add(this.txtSatir1);
            this.pnlKart.Controls.Add(this.lblSatir2);
            this.pnlKart.Controls.Add(this.txtSatir2);
            this.pnlKart.Controls.Add(this.lblSatir3);
            this.pnlKart.Controls.Add(this.txtSatir3);
            this.pnlKart.Controls.Add(this.lblSatir4);
            this.pnlKart.Controls.Add(this.txtSatir4);
            this.pnlKart.Controls.Add(this.btnIslem);
            this.pnlKart.Controls.Add(this.lblBilgi);
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(16, 42, 84);
            this.lblBaslik.Location = new System.Drawing.Point(30, 24);
            this.lblBaslik.Size = new System.Drawing.Size(380, 42);
            this.lblBaslik.Text = "TURSA";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBaslik.Name = "lblBaslik";
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAltBaslik.Location = new System.Drawing.Point(30, 68);
            this.lblAltBaslik.Size = new System.Drawing.Size(380, 24);
            this.lblAltBaslik.Text = "Sürüş bilgileriniz için giriş yapın";
            this.lblAltBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.pnlModSecimi.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.pnlModSecimi.Location = new System.Drawing.Point(30, 104);
            this.pnlModSecimi.Size = new System.Drawing.Size(380, 42);
            this.pnlModSecimi.Name = "pnlModSecimi";
            this.pnlModSecimi.Controls.Add(this.btnModKullanici);
            this.pnlModSecimi.Controls.Add(this.btnModYonetici);
            this.btnModKullanici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModKullanici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModKullanici.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnModKullanici.Location = new System.Drawing.Point(4, 4);
            this.btnModKullanici.Size = new System.Drawing.Size(184, 34);
            this.btnModKullanici.Text = "Kullanıcı";
            this.btnModKullanici.Name = "btnModKullanici";
            this.btnModKullanici.FlatAppearance.BorderSize = 0;
            this.btnModKullanici.Click += new System.EventHandler(this.btnModKullanici_Click);
            this.btnModYonetici.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnModYonetici.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModYonetici.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnModYonetici.Location = new System.Drawing.Point(192, 4);
            this.btnModYonetici.Size = new System.Drawing.Size(184, 34);
            this.btnModYonetici.Text = "Yönetici";
            this.btnModYonetici.Name = "btnModYonetici";
            this.btnModYonetici.FlatAppearance.BorderSize = 0;
            this.btnModYonetici.Click += new System.EventHandler(this.btnModYonetici_Click);
            this.lblSatir1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSatir1.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSatir1.Location = new System.Drawing.Point(30, 160);
            this.lblSatir1.Size = new System.Drawing.Size(380, 22);
            this.lblSatir1.Name = "lblSatir1";
            this.txtSatir1.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSatir1.Location = new System.Drawing.Point(30, 184);
            this.txtSatir1.Size = new System.Drawing.Size(380, 27);
            this.txtSatir1.Name = "txtSatir1";
            this.lblSatir2.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSatir2.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSatir2.Location = new System.Drawing.Point(30, 224);
            this.lblSatir2.Size = new System.Drawing.Size(380, 22);
            this.lblSatir2.Name = "lblSatir2";
            this.txtSatir2.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSatir2.Location = new System.Drawing.Point(30, 248);
            this.txtSatir2.Size = new System.Drawing.Size(380, 27);
            this.txtSatir2.Name = "txtSatir2";
            this.lblSatir3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSatir3.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSatir3.Location = new System.Drawing.Point(30, 288);
            this.lblSatir3.Size = new System.Drawing.Size(380, 22);
            this.lblSatir3.Name = "lblSatir3";
            this.txtSatir3.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSatir3.Location = new System.Drawing.Point(30, 312);
            this.txtSatir3.Size = new System.Drawing.Size(380, 27);
            this.txtSatir3.Name = "txtSatir3";
            this.lblSatir4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSatir4.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSatir4.Location = new System.Drawing.Point(30, 352);
            this.lblSatir4.Size = new System.Drawing.Size(380, 22);
            this.lblSatir4.Name = "lblSatir4";
            this.txtSatir4.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSatir4.Location = new System.Drawing.Point(30, 376);
            this.txtSatir4.Size = new System.Drawing.Size(380, 27);
            this.txtSatir4.Name = "txtSatir4";
            this.btnIslem.BackColor = System.Drawing.Color.FromArgb(29, 99, 220);
            this.btnIslem.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIslem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIslem.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnIslem.ForeColor = System.Drawing.Color.White;
            this.btnIslem.Location = new System.Drawing.Point(30, 420);
            this.btnIslem.Size = new System.Drawing.Size(380, 44);
            this.btnIslem.Text = "Giriş Yap";
            this.btnIslem.UseVisualStyleBackColor = false;
            this.btnIslem.Name = "btnIslem";
            this.btnIslem.FlatAppearance.BorderSize = 0;
            this.btnIslem.Click += new System.EventHandler(this.btnIslem_Click);
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblBilgi.ForeColor = System.Drawing.Color.FromArgb(29, 99, 220);
            this.lblBilgi.Location = new System.Drawing.Point(30, 472);
            this.lblBilgi.Size = new System.Drawing.Size(380, 36);
            this.lblBilgi.Text = "Numaranız sistemde kayıtlıysa ilk girişte şifre oluşturabilirsiniz.";
            this.lblBilgi.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBilgi.Name = "lblBilgi";
            this.BackColor = System.Drawing.Color.FromArgb(243, 246, 251);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Text = "TURSA - Go-Kart Sürüş ve Pist Takip Sistemi";
            this.ClientSize = new System.Drawing.Size(1120, 837);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.AcceptButton = this.btnIslem;
            this.Name = "Form1";
            this.Controls.Add(this.pnlKart);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlKart.ResumeLayout(false);
            this.pnlKart.PerformLayout();
            this.pnlModSecimi.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlKart;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Panel pnlModSecimi;
        private System.Windows.Forms.Button btnModKullanici;
        private System.Windows.Forms.Button btnModYonetici;
        private System.Windows.Forms.Label lblSatir1;
        private System.Windows.Forms.TextBox txtSatir1;
        private System.Windows.Forms.Label lblSatir2;
        private System.Windows.Forms.TextBox txtSatir2;
        private System.Windows.Forms.Label lblSatir3;
        private System.Windows.Forms.TextBox txtSatir3;
        private System.Windows.Forms.Label lblSatir4;
        private System.Windows.Forms.TextBox txtSatir4;
        private System.Windows.Forms.Button btnIslem;
        private System.Windows.Forms.Label lblBilgi;
    }
}
