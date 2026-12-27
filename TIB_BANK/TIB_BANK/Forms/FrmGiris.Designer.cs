namespace TIB_BANK.Forms
{
    partial class FrmGiris
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlLeft;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblSlogan;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Button btnAyarlar;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblGiris;
        private System.Windows.Forms.Label lblTc;
        private System.Windows.Forms.TextBox txtTc;
        private System.Windows.Forms.Label lblSifre;
        private System.Windows.Forms.TextBox txtSifre;
        private System.Windows.Forms.CheckBox chkSifreGoster;
        private System.Windows.Forms.Button btnGiris;
        private System.Windows.Forms.Button btnKayit;
        private System.Windows.Forms.Label lblDemo;
        private System.Windows.Forms.Button btnDemoMus;
        private System.Windows.Forms.Button btnDemoPer;
        private System.Windows.Forms.Button btnDemoYon;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlLeft = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.lblInfo = new System.Windows.Forms.Label();
            this.btnAyarlar = new System.Windows.Forms.Button();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblGiris = new System.Windows.Forms.Label();
            this.lblTc = new System.Windows.Forms.Label();
            this.txtTc = new System.Windows.Forms.TextBox();
            this.lblSifre = new System.Windows.Forms.Label();
            this.txtSifre = new System.Windows.Forms.TextBox();
            this.chkSifreGoster = new System.Windows.Forms.CheckBox();
            this.btnGiris = new System.Windows.Forms.Button();
            this.btnKayit = new System.Windows.Forms.Button();
            this.lblDemo = new System.Windows.Forms.Label();
            this.btnDemoMus = new System.Windows.Forms.Button();
            this.btnDemoPer = new System.Windows.Forms.Button();
            this.btnDemoYon = new System.Windows.Forms.Button();
            this.pnlLeft.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();

            // pnlLeft
            this.pnlLeft.BackColor = System.Drawing.Color.FromArgb(11, 27, 58);
            this.pnlLeft.Controls.Add(this.lblLogo);
            this.pnlLeft.Controls.Add(this.lblSlogan);
            this.pnlLeft.Controls.Add(this.lblInfo);
            this.pnlLeft.Controls.Add(this.btnAyarlar);
            this.pnlLeft.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlLeft.Location = new System.Drawing.Point(0, 0);
            this.pnlLeft.Name = "pnlLeft";
            this.pnlLeft.Size = new System.Drawing.Size(300, 451);
            this.pnlLeft.TabIndex = 0;
            this.pnlLeft.Tag = "sidebar";

            // lblLogo
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(234, 179, 8);
            this.lblLogo.Location = new System.Drawing.Point(32, 60);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(185, 47);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Tag = "gold";
            this.lblLogo.Text = "TIB BANK";

            // lblSlogan
            this.lblSlogan.AutoSize = true;
            this.lblSlogan.Font = new System.Drawing.Font("Segoe UI", 12.5F);
            this.lblSlogan.ForeColor = System.Drawing.Color.White;
            this.lblSlogan.Location = new System.Drawing.Point(34, 118);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Size = new System.Drawing.Size(172, 46);
            this.lblSlogan.TabIndex = 1;
            this.lblSlogan.Text = "Geleceğin Güvenli\r\nBankacılık Deneyimi";

            // lblInfo
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(160, 175, 200);
            this.lblInfo.Location = new System.Drawing.Point(34, 195);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(218, 68);
            this.lblInfo.TabIndex = 2;
            this.lblInfo.Tag = "muted";
            this.lblInfo.Text = "• Anında Havale / EFT\r\n• 7/24 Hesap Özeti & PDF Rapor\r\n• 3 Kademeli Güvenlik Koruması\r\n• Açık & Koyu Tema Desteği";

            // btnAyarlar
            this.btnAyarlar.BackColor = System.Drawing.Color.FromArgb(234, 179, 8);
            this.btnAyarlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAyarlar.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.btnAyarlar.Location = new System.Drawing.Point(34, 375);
            this.btnAyarlar.Name = "btnAyarlar";
            this.btnAyarlar.Size = new System.Drawing.Size(220, 38);
            this.btnAyarlar.TabIndex = 3;
            this.btnAyarlar.Tag = "gold";
            this.btnAyarlar.Text = "⚙  Tema Ayarları";
            this.btnAyarlar.UseVisualStyleBackColor = false;
            this.btnAyarlar.Click += new System.EventHandler(this.btnAyarlar_Click);

            // pnlCard
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.lblGiris);
            this.pnlCard.Controls.Add(this.lblTc);
            this.pnlCard.Controls.Add(this.txtTc);
            this.pnlCard.Controls.Add(this.lblSifre);
            this.pnlCard.Controls.Add(this.txtSifre);
            this.pnlCard.Controls.Add(this.chkSifreGoster);
            this.pnlCard.Controls.Add(this.btnGiris);
            this.pnlCard.Controls.Add(this.btnKayit);
            this.pnlCard.Location = new System.Drawing.Point(332, 34);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(406, 330);
            this.pnlCard.TabIndex = 1;
            this.pnlCard.Tag = "card";

            // lblGiris
            this.lblGiris.AutoSize = true;
            this.lblGiris.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblGiris.Location = new System.Drawing.Point(26, 22);
            this.lblGiris.Name = "lblGiris";
            this.lblGiris.Size = new System.Drawing.Size(228, 25);
            this.lblGiris.TabIndex = 0;
            this.lblGiris.Text = "İnternet Şubesine Giriş";

            // lblTc
            this.lblTc.AutoSize = true;
            this.lblTc.Location = new System.Drawing.Point(26, 70);
            this.lblTc.Name = "lblTc";
            this.lblTc.Size = new System.Drawing.Size(134, 19);
            this.lblTc.TabIndex = 1;
            this.lblTc.Tag = "muted";
            this.lblTc.Text = "TC Kimlik Numarası";

            // txtTc
            this.txtTc.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTc.Location = new System.Drawing.Point(26, 94);
            this.txtTc.MaxLength = 11;
            this.txtTc.Name = "txtTc";
            this.txtTc.Size = new System.Drawing.Size(350, 27);
            this.txtTc.TabIndex = 2;

            // lblSifre
            this.lblSifre.AutoSize = true;
            this.lblSifre.Location = new System.Drawing.Point(26, 138);
            this.lblSifre.Name = "lblSifre";
            this.lblSifre.Size = new System.Drawing.Size(38, 19);
            this.lblSifre.TabIndex = 3;
            this.lblSifre.Tag = "muted";
            this.lblSifre.Text = "Şifre";

            // txtSifre
            this.txtSifre.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSifre.Location = new System.Drawing.Point(26, 162);
            this.txtSifre.Name = "txtSifre";
            this.txtSifre.Size = new System.Drawing.Size(350, 27);
            this.txtSifre.TabIndex = 4;
            this.txtSifre.UseSystemPasswordChar = true;

            // chkSifreGoster
            this.chkSifreGoster.AutoSize = true;
            this.chkSifreGoster.Location = new System.Drawing.Point(26, 198);
            this.chkSifreGoster.Name = "chkSifreGoster";
            this.chkSifreGoster.Size = new System.Drawing.Size(113, 23);
            this.chkSifreGoster.TabIndex = 5;
            this.chkSifreGoster.Text = "Şifreyi Göster";
            this.chkSifreGoster.CheckedChanged += new System.EventHandler(this.chkSifreGoster_CheckedChanged);

            // btnGiris
            this.btnGiris.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnGiris.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiris.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGiris.ForeColor = System.Drawing.Color.White;
            this.btnGiris.Location = new System.Drawing.Point(26, 236);
            this.btnGiris.Name = "btnGiris";
            this.btnGiris.Size = new System.Drawing.Size(170, 42);
            this.btnGiris.TabIndex = 6;
            this.btnGiris.Tag = "primary";
            this.btnGiris.Text = "Giriş Yap  →";
            this.btnGiris.UseVisualStyleBackColor = false;
            this.btnGiris.Click += new System.EventHandler(this.btnGiris_Click);

            // btnKayit
            this.btnKayit.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnKayit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKayit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnKayit.ForeColor = System.Drawing.Color.White;
            this.btnKayit.Location = new System.Drawing.Point(206, 236);
            this.btnKayit.Name = "btnKayit";
            this.btnKayit.Size = new System.Drawing.Size(170, 42);
            this.btnKayit.TabIndex = 7;
            this.btnKayit.Tag = "success";
            this.btnKayit.Text = "+ Yeni Hesap Aç";
            this.btnKayit.UseVisualStyleBackColor = false;
            this.btnKayit.Click += new System.EventHandler(this.btnKayit_Click);

            // lblDemo
            this.lblDemo.AutoSize = true;
            this.lblDemo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDemo.Location = new System.Drawing.Point(332, 376);
            this.lblDemo.Name = "lblDemo";
            this.lblDemo.Size = new System.Drawing.Size(185, 15);
            this.lblDemo.TabIndex = 2;
            this.lblDemo.Tag = "muted";
            this.lblDemo.Text = "Hızlı Test Girişi (Şifre: 1234):";

            // btnDemoMus
            this.btnDemoMus.Location = new System.Drawing.Point(332, 400);
            this.btnDemoMus.Name = "btnDemoMus";
            this.btnDemoMus.Size = new System.Drawing.Size(125, 30);
            this.btnDemoMus.TabIndex = 3;
            this.btnDemoMus.Text = "Müşteri";
            this.btnDemoMus.Click += new System.EventHandler(this.btnDemoMus_Click);

            // btnDemoPer
            this.btnDemoPer.Location = new System.Drawing.Point(472, 400);
            this.btnDemoPer.Name = "btnDemoPer";
            this.btnDemoPer.Size = new System.Drawing.Size(125, 30);
            this.btnDemoPer.TabIndex = 4;
            this.btnDemoPer.Text = "Personel";
            this.btnDemoPer.Click += new System.EventHandler(this.btnDemoPer_Click);

            // btnDemoYon
            this.btnDemoYon.Location = new System.Drawing.Point(612, 400);
            this.btnDemoYon.Name = "btnDemoYon";
            this.btnDemoYon.Size = new System.Drawing.Size(125, 30);
            this.btnDemoYon.TabIndex = 5;
            this.btnDemoYon.Text = "Yönetici";
            this.btnDemoYon.Click += new System.EventHandler(this.btnDemoYon_Click);

            // FrmGiris
            this.AcceptButton = this.btnGiris;
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(764, 451);
            this.Controls.Add(this.btnDemoYon);
            this.Controls.Add(this.btnDemoPer);
            this.Controls.Add(this.btnDemoMus);
            this.Controls.Add(this.lblDemo);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlLeft);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmGiris";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TIB BANK - İnternet Şubesi Giriş";
            this.pnlLeft.ResumeLayout(false);
            this.pnlLeft.PerformLayout();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
