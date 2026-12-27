namespace TIB_BANK.Forms
{
    partial class FrmKayit
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTc;
        private System.Windows.Forms.TextBox txtTc;
        private System.Windows.Forms.Label lblAdSoyad;
        private System.Windows.Forms.TextBox txtAdSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.Label lblSifreTekrar;
        private System.Windows.Forms.TextBox txtSifreTekrar;
        private System.Windows.Forms.Label lblBaslangicBakiye;
        private System.Windows.Forms.NumericUpDown nudBaslangicBakiye;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Button btnKayit;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTc = new System.Windows.Forms.Label();
            this.txtTc = new System.Windows.Forms.TextBox();
            this.lblAdSoyad = new System.Windows.Forms.Label();
            this.txtAdSoyad = new System.Windows.Forms.TextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.lblSifreTekrar = new System.Windows.Forms.Label();
            this.txtSifreTekrar = new System.Windows.Forms.TextBox();
            this.lblBaslangicBakiye = new System.Windows.Forms.Label();
            this.nudBaslangicBakiye = new System.Windows.Forms.NumericUpDown();
            this.btnGeri = new System.Windows.Forms.Button();
            this.btnKayit = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBaslangicBakiye)).BeginInit();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(464, 60);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Tag = "header";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(234, 179, 8);
            this.lblTitle.Location = new System.Drawing.Point(18, 17);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(235, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Tag = "gold";
            this.lblTitle.Text = "TIB BANK  |  Yeni Hesap Aç";

            // lblTc & txtTc
            this.lblTc.AutoSize = true;
            this.lblTc.Location = new System.Drawing.Point(28, 84);
            this.lblTc.Name = "lblTc";
            this.lblTc.Text = "TC Kimlik No (11 Hane):";
            this.txtTc.Location = new System.Drawing.Point(195, 80);
            this.txtTc.MaxLength = 11;
            this.txtTc.Name = "txtTc";
            this.txtTc.Size = new System.Drawing.Size(235, 24);

            // lblAdSoyad & txtAdSoyad
            this.lblAdSoyad.AutoSize = true;
            this.lblAdSoyad.Location = new System.Drawing.Point(28, 128);
            this.lblAdSoyad.Name = "lblAdSoyad";
            this.lblAdSoyad.Text = "Ad Soyad:";
            this.txtAdSoyad.Location = new System.Drawing.Point(195, 124);
            this.txtAdSoyad.MaxLength = 100;
            this.txtAdSoyad.Name = "txtAdSoyad";
            this.txtAdSoyad.Size = new System.Drawing.Size(235, 24);

            // lblTelefon & txtTelefon
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Location = new System.Drawing.Point(28, 172);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Text = "Telefon:";
            this.txtTelefon.Location = new System.Drawing.Point(195, 168);
            this.txtTelefon.MaxLength = 20;
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(235, 24);

            // lblSifre & txtSifre
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(28, 216);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Text = "Şifre:";
            this.txtSifre.Location = new System.Drawing.Point(195, 212);
            this.txtSifre.MaxLength = 50;
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(235, 24);
            this.txtSifre.UseSystemPasswordChar = true;

            // lblSifreTekrar & txtSifreTekrar
            this.lblSifreTekrar.AutoSize = true;
            this.lblSifreTekrar.Location = new System.Drawing.Point(28, 260);
            this.lblSifreTekrar.Name = "lblSifreTekrar";
            this.lblSifreTekrar.Text = "Şifre Tekrar:";
            this.txtSifreTekrar.Location = new System.Drawing.Point(195, 256);
            this.txtSifreTekrar.MaxLength = 50;
            this.txtSifreTekrar.Name = "txtSifreTekrar";
            this.txtSifreTekrar.Size = new System.Drawing.Size(235, 24);
            this.txtSifreTekrar.UseSystemPasswordChar = true;

            // lblBaslangicBakiye & nudBaslangicBakiye
            this.lblBaslangicBakiye.AutoSize = true;
            this.lblBaslangicBakiye.Location = new System.Drawing.Point(28, 304);
            this.lblBaslangicBakiye.Name = "lblBaslangicBakiye";
            this.lblBaslangicBakiye.Text = "Başlangıç Bakiyesi (₺):";
            this.nudBaslangicBakiye.DecimalPlaces = 2;
            this.nudBaslangicBakiye.Location = new System.Drawing.Point(195, 300);
            this.nudBaslangicBakiye.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.nudBaslangicBakiye.Name = "nudBaslangicBakiye";
            this.nudBaslangicBakiye.Size = new System.Drawing.Size(235, 24);
            this.nudBaslangicBakiye.ThousandsSeparator = true;

            // btnGeri
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Location = new System.Drawing.Point(28, 358);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(140, 40);
            this.btnGeri.Text = "← Geri Dön";
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);

            // btnKayit
            this.btnKayit.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnKayit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKayit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKayit.ForeColor = System.Drawing.Color.White;
            this.btnKayit.Location = new System.Drawing.Point(195, 358);
            this.btnKayit.Name = "btnKayit";
            this.btnKayit.Size = new System.Drawing.Size(235, 40);
            this.btnKayit.Tag = "success";
            this.btnKayit.Text = "Başvuruyu Tamamla";
            this.btnKayit.UseVisualStyleBackColor = false;
            this.btnKayit.Click += new System.EventHandler(this.btnKayit_Click);

            // FrmKayit
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(464, 430);
            this.Controls.Add(this.btnKayit);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.nudBaslangicBakiye);
            this.Controls.Add(this.lblBaslangicBakiye);
            this.Controls.Add(this.txtSifreTekrar);
            this.Controls.Add(this.lblSifreTekrar);
            this.Controls.Add(this.txtSifre);
            this.Controls.Add(this.lblSifre);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.txtAdSoyad);
            this.Controls.Add(this.lblAdSoyad);
            this.Controls.Add(this.txtTc);
            this.Controls.Add(this.lblTc);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "FrmKayit";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "TIB BANK - Yeni Hesap Başvurusu";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudBaslangicBakiye)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
