namespace TIB_BANK.Forms
{
    partial class FrmMusteriPanel
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnNavYatirCek;
        private System.Windows.Forms.Button btnNavHavale;
        private System.Windows.Forms.Button btnNavHareket;
        private System.Windows.Forms.Button btnNavKartlar;
        private System.Windows.Forms.Button btnNavRapor;
        private System.Windows.Forms.Button btnNavAyarlar;
        private System.Windows.Forms.Panel pnlSideBottom;
        private System.Windows.Forms.Button btnGeriCikis;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblHosgeldin;
        private System.Windows.Forms.Label lblHesapBilgi;
        private System.Windows.Forms.Button btnKopyala;
        private System.Windows.Forms.Label lblBakiyeBaslik;
        private System.Windows.Forms.Label lblBakiye;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlYatirCek;
        private System.Windows.Forms.Label lblYcBaslik;
        private System.Windows.Forms.Label lblYcHesap;
        private System.Windows.Forms.ComboBox cmbYcHesap;
        private System.Windows.Forms.Label lblYcTutar;
        private System.Windows.Forms.NumericUpDown nudTutarIslem;
        private System.Windows.Forms.Label lblYcAciklama;
        private System.Windows.Forms.TextBox txtAciklamaIslem;
        private System.Windows.Forms.Button btnYatir;
        private System.Windows.Forms.Button btnCek;
        private System.Windows.Forms.Button btnHesapTalep;
        private System.Windows.Forms.Label lblTalepBilgi;
        private System.Windows.Forms.Panel pnlKartlarim;
        private System.Windows.Forms.Label lblKartBaslik;
        private System.Windows.Forms.Panel pnlKartCanvas;
        private System.Windows.Forms.Button btnKartDondur;
        private System.Windows.Forms.Button btnKartBilgiGoster;
        private System.Windows.Forms.Button btnKartKopyala;
        private System.Windows.Forms.Label lblKartDetay;
        private System.Windows.Forms.Panel pnlHavale;
        private System.Windows.Forms.Label lblHavBaslik;
        private System.Windows.Forms.Label lblGonderenHesap;
        private System.Windows.Forms.ComboBox cmbGonderenHesap;
        private System.Windows.Forms.Label lblKayitliAlici;
        private System.Windows.Forms.ComboBox cmbKayitliAlici;
        private System.Windows.Forms.Button btnHizliKaydet;
        private System.Windows.Forms.Label lblHavAlici;
        private System.Windows.Forms.TextBox txtAliciHesap;
        private System.Windows.Forms.Label lblAliciAd;
        private System.Windows.Forms.Label lblHavTutar;
        private System.Windows.Forms.NumericUpDown nudHavaleTutar;
        private System.Windows.Forms.Label lblHavAcik;
        private System.Windows.Forms.TextBox txtHavaleAciklama;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Panel pnlHareketler;
        private System.Windows.Forms.Label lblHarTur;
        private System.Windows.Forms.ComboBox cmbHareketFiltre;
        private System.Windows.Forms.Label lblHarIpucu;
        private System.Windows.Forms.Button btnDekontGor;
        private System.Windows.Forms.Button btnDekontIndir;
        private System.Windows.Forms.DataGridView dgvHareketler;
        private System.Windows.Forms.Panel pnlEmbedded;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.btnNavYatirCek = new System.Windows.Forms.Button();
            this.btnNavHavale = new System.Windows.Forms.Button();
            this.btnNavHareket = new System.Windows.Forms.Button();
            this.btnNavKartlar = new System.Windows.Forms.Button();
            this.btnNavRapor = new System.Windows.Forms.Button();
            this.btnNavAyarlar = new System.Windows.Forms.Button();
            this.pnlSideBottom = new System.Windows.Forms.Panel();
            this.btnGeriCikis = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblHosgeldin = new System.Windows.Forms.Label();
            this.lblHesapBilgi = new System.Windows.Forms.Label();
            this.btnKopyala = new System.Windows.Forms.Button();
            this.lblBakiyeBaslik = new System.Windows.Forms.Label();
            this.lblBakiye = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlYatirCek = new System.Windows.Forms.Panel();
            this.lblYcBaslik = new System.Windows.Forms.Label();
            this.lblYcHesap = new System.Windows.Forms.Label();
            this.cmbYcHesap = new System.Windows.Forms.ComboBox();
            this.lblYcTutar = new System.Windows.Forms.Label();
            this.nudTutarIslem = new System.Windows.Forms.NumericUpDown();
            this.lblYcAciklama = new System.Windows.Forms.Label();
            this.txtAciklamaIslem = new System.Windows.Forms.TextBox();
            this.btnYatir = new System.Windows.Forms.Button();
            this.btnCek = new System.Windows.Forms.Button();
            this.btnHesapTalep = new System.Windows.Forms.Button();
            this.lblTalepBilgi = new System.Windows.Forms.Label();
            this.pnlKartlarim = new System.Windows.Forms.Panel();
            this.lblKartBaslik = new System.Windows.Forms.Label();
            this.pnlKartCanvas = new System.Windows.Forms.Panel();
            this.btnKartDondur = new System.Windows.Forms.Button();
            this.btnKartBilgiGoster = new System.Windows.Forms.Button();
            this.btnKartKopyala = new System.Windows.Forms.Button();
            this.lblKartDetay = new System.Windows.Forms.Label();
            this.pnlHavale = new System.Windows.Forms.Panel();
            this.lblHavBaslik = new System.Windows.Forms.Label();
            this.lblGonderenHesap = new System.Windows.Forms.Label();
            this.cmbGonderenHesap = new System.Windows.Forms.ComboBox();
            this.lblKayitliAlici = new System.Windows.Forms.Label();
            this.cmbKayitliAlici = new System.Windows.Forms.ComboBox();
            this.btnHizliKaydet = new System.Windows.Forms.Button();
            this.lblHavAlici = new System.Windows.Forms.Label();
            this.txtAliciHesap = new System.Windows.Forms.TextBox();
            this.lblAliciAd = new System.Windows.Forms.Label();
            this.lblHavTutar = new System.Windows.Forms.Label();
            this.nudHavaleTutar = new System.Windows.Forms.NumericUpDown();
            this.lblHavAcik = new System.Windows.Forms.Label();
            this.txtHavaleAciklama = new System.Windows.Forms.TextBox();
            this.btnGonder = new System.Windows.Forms.Button();
            this.pnlHareketler = new System.Windows.Forms.Panel();
            this.lblHarTur = new System.Windows.Forms.Label();
            this.cmbHareketFiltre = new System.Windows.Forms.ComboBox();
            this.lblHarIpucu = new System.Windows.Forms.Label();
            this.btnDekontGor = new System.Windows.Forms.Button();
            this.btnDekontIndir = new System.Windows.Forms.Button();
            this.dgvHareketler = new System.Windows.Forms.DataGridView();
            this.pnlEmbedded = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlSideBottom.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlYatirCek.SuspendLayout();
            this.pnlHavale.SuspendLayout();
            this.pnlHareketler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTutarIslem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHavaleTutar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHareketler)).BeginInit();
            this.SuspendLayout();

            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.btnNavYatirCek);
            this.pnlSidebar.Controls.Add(this.btnNavHavale);
            this.pnlSidebar.Controls.Add(this.btnNavHareket);
            this.pnlSidebar.Controls.Add(this.btnNavKartlar);
            this.pnlSidebar.Controls.Add(this.btnNavRapor);
            this.pnlSidebar.Controls.Add(this.btnNavAyarlar);
            this.pnlSidebar.Controls.Add(this.pnlSideBottom);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(1044, 64);
            this.pnlSidebar.Tag = "sidebar";

            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblBrand.Location = new System.Drawing.Point(20, 14);
            this.lblBrand.Tag = "gold";
            this.lblBrand.Text = "TIB BANK";

            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(160, 175, 200);
            this.lblRole.Location = new System.Drawing.Point(24, 62);
            this.lblRole.Tag = "muted";
            this.lblRole.Text = "Müşteri İnternet Şubesi";
            this.lblRole.Visible = false;

            this.btnNavYatirCek.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnNavYatirCek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavYatirCek.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavYatirCek.ForeColor = System.Drawing.Color.White;
            this.btnNavYatirCek.Location = new System.Drawing.Point(160, 14);
            this.btnNavYatirCek.Size = new System.Drawing.Size(112, 36);
            this.btnNavYatirCek.Tag = "nav-active";
            this.btnNavYatirCek.Text = "Yatır / Çek";
            this.btnNavYatirCek.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNavYatirCek.UseVisualStyleBackColor = false;
            this.btnNavYatirCek.Click += new System.EventHandler(this.btnNavYatirCek_Click);

            this.btnNavHavale.BackColor = System.Drawing.Color.Transparent;
            this.btnNavHavale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHavale.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavHavale.ForeColor = System.Drawing.Color.White;
            this.btnNavHavale.Location = new System.Drawing.Point(278, 14);
            this.btnNavHavale.Size = new System.Drawing.Size(112, 36);
            this.btnNavHavale.Tag = "nav";
            this.btnNavHavale.Text = "Havale / EFT";
            this.btnNavHavale.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNavHavale.Click += new System.EventHandler(this.btnNavHavale_Click);

            this.btnNavHareket.BackColor = System.Drawing.Color.Transparent;
            this.btnNavHareket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHareket.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavHareket.ForeColor = System.Drawing.Color.White;
            this.btnNavHareket.Location = new System.Drawing.Point(396, 14);
            this.btnNavHareket.Size = new System.Drawing.Size(112, 36);
            this.btnNavHareket.Tag = "nav";
            this.btnNavHareket.Text = "Hareketler";
            this.btnNavHareket.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNavHareket.Click += new System.EventHandler(this.btnNavHareket_Click);

            this.btnNavKartlar.BackColor = System.Drawing.Color.Transparent;
            this.btnNavKartlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavKartlar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavKartlar.ForeColor = System.Drawing.Color.White;
            this.btnNavKartlar.Location = new System.Drawing.Point(514, 14);
            this.btnNavKartlar.Size = new System.Drawing.Size(112, 36);
            this.btnNavKartlar.Tag = "nav";
            this.btnNavKartlar.Text = "Kartlarım";
            this.btnNavKartlar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNavKartlar.Click += new System.EventHandler(this.btnNavKartlar_Click);

            this.btnNavRapor.BackColor = System.Drawing.Color.Transparent;
            this.btnNavRapor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRapor.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavRapor.ForeColor = System.Drawing.Color.White;
            this.btnNavRapor.Location = new System.Drawing.Point(632, 14);
            this.btnNavRapor.Size = new System.Drawing.Size(112, 36);
            this.btnNavRapor.Tag = "nav";
            this.btnNavRapor.Text = "Rapor / PDF";
            this.btnNavRapor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNavRapor.Click += new System.EventHandler(this.btnNavRapor_Click);

            this.btnNavAyarlar.BackColor = System.Drawing.Color.Transparent;
            this.btnNavAyarlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAyarlar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavAyarlar.ForeColor = System.Drawing.Color.White;
            this.btnNavAyarlar.Location = new System.Drawing.Point(750, 14);
            this.btnNavAyarlar.Size = new System.Drawing.Size(112, 36);
            this.btnNavAyarlar.Tag = "nav";
            this.btnNavAyarlar.Text = "Ayarlar";
            this.btnNavAyarlar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNavAyarlar.Click += new System.EventHandler(this.btnNavAyarlar_Click);

            this.pnlSideBottom.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlSideBottom.Controls.Add(this.btnGeriCikis);
            this.pnlSideBottom.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSideBottom.Padding = new System.Windows.Forms.Padding(8, 14, 16, 14);
            this.pnlSideBottom.Size = new System.Drawing.Size(116, 64);
            this.pnlSideBottom.Tag = "sidebar";

            this.btnGeriCikis.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnGeriCikis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGeriCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeriCikis.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGeriCikis.ForeColor = System.Drawing.Color.White;
            this.btnGeriCikis.Tag = "danger";
            this.btnGeriCikis.Text = "Çıkış";
            this.btnGeriCikis.UseVisualStyleBackColor = false;
            this.btnGeriCikis.Click += new System.EventHandler(this.btnGeriCikis_Click);

            this.pnlMain.Controls.Add(this.pnlContent);
            this.pnlMain.Controls.Add(this.pnlCard);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Padding = new System.Windows.Forms.Padding(16);

            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.lblHosgeldin);
            this.pnlCard.Controls.Add(this.lblHesapBilgi);
            this.pnlCard.Controls.Add(this.btnKopyala);
            this.pnlCard.Controls.Add(this.lblBakiyeBaslik);
            this.pnlCard.Controls.Add(this.lblBakiye);
            this.pnlCard.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCard.Size = new System.Drawing.Size(782, 108);
            this.pnlCard.Tag = "card";

            this.lblHosgeldin.AutoSize = true;
            this.lblHosgeldin.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHosgeldin.Location = new System.Drawing.Point(18, 14);
            this.lblHosgeldin.Text = "Hoş Geldiniz";

            this.lblHesapBilgi.AutoSize = true;
            this.lblHesapBilgi.Location = new System.Drawing.Point(18, 46);
            this.lblHesapBilgi.Tag = "muted";
            this.lblHesapBilgi.Text = "Hesap No: TIB-100001  |  IBAN: TR10...";

            this.btnKopyala.Location = new System.Drawing.Point(18, 72);
            this.btnKopyala.Size = new System.Drawing.Size(118, 26);
            this.btnKopyala.Text = "IBAN Kopyala";
            this.btnKopyala.Click += new System.EventHandler(this.btnKopyala_Click);

            this.lblBakiyeBaslik.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblBakiyeBaslik.AutoSize = true;
            this.lblBakiyeBaslik.Location = new System.Drawing.Point(550, 16);
            this.lblBakiyeBaslik.Tag = "muted";
            this.lblBakiyeBaslik.Text = "Güncel Bakiye";

            this.lblBakiye.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblBakiye.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBakiye.ForeColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.lblBakiye.Location = new System.Drawing.Point(550, 42);
            this.lblBakiye.Size = new System.Drawing.Size(215, 42);
            this.lblBakiye.Tag = "success";
            this.lblBakiye.Text = "0,00 ₺";

            this.pnlContent.Controls.Add(this.pnlYatirCek);
            this.pnlContent.Controls.Add(this.pnlHavale);
            this.pnlContent.Controls.Add(this.pnlHareketler);
            this.pnlContent.Controls.Add(this.pnlKartlarim);
            this.pnlContent.Controls.Add(this.pnlEmbedded);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);

            this.pnlYatirCek.BackColor = System.Drawing.Color.White;
            this.pnlYatirCek.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlYatirCek.Controls.Add(this.lblYcBaslik);
            this.pnlYatirCek.Controls.Add(this.lblYcHesap);
            this.pnlYatirCek.Controls.Add(this.cmbYcHesap);
            this.pnlYatirCek.Controls.Add(this.lblYcTutar);
            this.pnlYatirCek.Controls.Add(this.nudTutarIslem);
            this.pnlYatirCek.Controls.Add(this.lblYcAciklama);
            this.pnlYatirCek.Controls.Add(this.txtAciklamaIslem);
            this.pnlYatirCek.Controls.Add(this.btnYatir);
            this.pnlYatirCek.Controls.Add(this.btnCek);
            this.pnlYatirCek.Controls.Add(this.btnHesapTalep);
            this.pnlYatirCek.Controls.Add(this.lblTalepBilgi);
            this.pnlYatirCek.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlYatirCek.Tag = "card";

            this.lblYcBaslik.AutoSize = true;
            this.lblYcBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblYcBaslik.Location = new System.Drawing.Point(24, 22);
            this.lblYcBaslik.Text = "Para Yatırma ve Çekme";

            this.lblYcHesap.AutoSize = true;
            this.lblYcHesap.Location = new System.Drawing.Point(24, 74);
            this.lblYcHesap.Text = "İşlem Hesabı:";

            this.cmbYcHesap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbYcHesap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbYcHesap.Location = new System.Drawing.Point(160, 70);
            this.cmbYcHesap.Size = new System.Drawing.Size(360, 25);

            this.lblYcTutar.AutoSize = true;
            this.lblYcTutar.Location = new System.Drawing.Point(24, 120);
            this.lblYcTutar.Text = "İşlem Tutarı (₺):";

            this.nudTutarIslem.DecimalPlaces = 2;
            this.nudTutarIslem.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudTutarIslem.Location = new System.Drawing.Point(160, 116);
            this.nudTutarIslem.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.nudTutarIslem.Size = new System.Drawing.Size(360, 27);
            this.nudTutarIslem.ThousandsSeparator = true;

            this.lblYcAciklama.AutoSize = true;
            this.lblYcAciklama.Location = new System.Drawing.Point(24, 168);
            this.lblYcAciklama.Text = "Açıklama:";

            this.txtAciklamaIslem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAciklamaIslem.Location = new System.Drawing.Point(160, 164);
            this.txtAciklamaIslem.Size = new System.Drawing.Size(360, 25);

            this.btnYatir.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnYatir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYatir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnYatir.ForeColor = System.Drawing.Color.White;
            this.btnYatir.Location = new System.Drawing.Point(160, 220);
            this.btnYatir.Size = new System.Drawing.Size(172, 44);
            this.btnYatir.Tag = "success";
            this.btnYatir.Text = "+  Para Yatır";
            this.btnYatir.UseVisualStyleBackColor = false;
            this.btnYatir.Click += new System.EventHandler(this.btnYatir_Click);

            this.btnCek.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnCek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCek.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCek.ForeColor = System.Drawing.Color.White;
            this.btnCek.Location = new System.Drawing.Point(348, 220);
            this.btnCek.Size = new System.Drawing.Size(172, 44);
            this.btnCek.Tag = "danger";
            this.btnCek.Text = "-  Para Çek";
            this.btnCek.UseVisualStyleBackColor = false;
            this.btnCek.Click += new System.EventHandler(this.btnCek_Click);

            this.btnHesapTalep.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnHesapTalep.Location = new System.Drawing.Point(532, 68);
            this.btnHesapTalep.Size = new System.Drawing.Size(165, 30);
            this.btnHesapTalep.Tag = "gold";
            this.btnHesapTalep.Text = "+ Yeni Hesap Talebi";
            this.btnHesapTalep.Click += new System.EventHandler(this.btnHesapTalep_Click);

            this.lblTalepBilgi.AutoSize = true;
            this.lblTalepBilgi.Location = new System.Drawing.Point(160, 282);
            this.lblTalepBilgi.Tag = "muted";
            this.lblTalepBilgi.Text = "";

            this.pnlKartlarim.BackColor = System.Drawing.Color.White;
            this.pnlKartlarim.Controls.Add(this.lblKartBaslik);
            this.pnlKartlarim.Controls.Add(this.pnlKartCanvas);
            this.pnlKartlarim.Controls.Add(this.btnKartDondur);
            this.pnlKartlarim.Controls.Add(this.btnKartBilgiGoster);
            this.pnlKartlarim.Controls.Add(this.btnKartKopyala);
            this.pnlKartlarim.Controls.Add(this.lblKartDetay);
            this.pnlKartlarim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKartlarim.Tag = "card";
            this.pnlKartlarim.Visible = false;

            this.lblKartBaslik.AutoSize = true;
            this.lblKartBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblKartBaslik.Location = new System.Drawing.Point(24, 22);
            this.lblKartBaslik.Text = "TIB BANK Kartlarım";

            this.pnlKartCanvas.Location = new System.Drawing.Point(24, 66);
            this.pnlKartCanvas.Size = new System.Drawing.Size(390, 220);
            this.pnlKartCanvas.Tag = "keepbg";

            this.lblKartDetay.AutoSize = true;
            this.lblKartDetay.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKartDetay.Location = new System.Drawing.Point(436, 74);
            this.lblKartDetay.Text = "Kart Durumu: AKTİF\r\nSon Kullanma: 12/29\r\nCVV: •••";

            this.btnKartDondur.Location = new System.Drawing.Point(436, 160);
            this.btnKartDondur.Size = new System.Drawing.Size(185, 40);
            this.btnKartDondur.Tag = "warning";
            this.btnKartDondur.Text = "🔒 Kartı Dondur";
            this.btnKartDondur.Click += new System.EventHandler(this.btnKartDondur_Click);

            this.btnKartBilgiGoster.Location = new System.Drawing.Point(436, 210);
            this.btnKartBilgiGoster.Size = new System.Drawing.Size(185, 40);
            this.btnKartBilgiGoster.Tag = "primary";
            this.btnKartBilgiGoster.Text = "👁 Kart Bilgilerini Göster";
            this.btnKartBilgiGoster.Click += new System.EventHandler(this.btnKartBilgiGoster_Click);

            this.btnKartKopyala.Location = new System.Drawing.Point(24, 300);
            this.btnKartKopyala.Size = new System.Drawing.Size(190, 38);
            this.btnKartKopyala.Tag = "gold";
            this.btnKartKopyala.Text = "📋 Kart No Kopyala";
            this.btnKartKopyala.Click += new System.EventHandler(this.btnKartKopyala_Click);

            this.pnlHavale.BackColor = System.Drawing.Color.White;
            this.pnlHavale.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHavale.Controls.Add(this.lblHavBaslik);
            this.pnlHavale.Controls.Add(this.lblGonderenHesap);
            this.pnlHavale.Controls.Add(this.cmbGonderenHesap);
            this.pnlHavale.Controls.Add(this.lblKayitliAlici);
            this.pnlHavale.Controls.Add(this.cmbKayitliAlici);
            this.pnlHavale.Controls.Add(this.btnHizliKaydet);
            this.pnlHavale.Controls.Add(this.lblHavAlici);
            this.pnlHavale.Controls.Add(this.txtAliciHesap);
            this.pnlHavale.Controls.Add(this.lblAliciAd);
            this.pnlHavale.Controls.Add(this.lblHavTutar);
            this.pnlHavale.Controls.Add(this.nudHavaleTutar);
            this.pnlHavale.Controls.Add(this.lblHavAcik);
            this.pnlHavale.Controls.Add(this.txtHavaleAciklama);
            this.pnlHavale.Controls.Add(this.btnGonder);
            this.pnlHavale.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHavale.Tag = "card";
            this.pnlHavale.Visible = false;

            this.lblHavBaslik.AutoSize = true;
            this.lblHavBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHavBaslik.Location = new System.Drawing.Point(24, 18);
            this.lblHavBaslik.Text = "Havale / EFT — Başka Hesaba Para Gönder";

            this.lblGonderenHesap.AutoSize = true;
            this.lblGonderenHesap.Location = new System.Drawing.Point(24, 64);
            this.lblGonderenHesap.Text = "Gönderen Hesap:";

            this.cmbGonderenHesap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGonderenHesap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbGonderenHesap.Location = new System.Drawing.Point(185, 60);
            this.cmbGonderenHesap.Size = new System.Drawing.Size(416, 25);

            this.lblKayitliAlici.AutoSize = true;
            this.lblKayitliAlici.Location = new System.Drawing.Point(24, 102);
            this.lblKayitliAlici.Text = "Hızlı Transfer:";

            this.cmbKayitliAlici.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKayitliAlici.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbKayitliAlici.Location = new System.Drawing.Point(185, 98);
            this.cmbKayitliAlici.Size = new System.Drawing.Size(416, 25);
            this.cmbKayitliAlici.SelectedIndexChanged += new System.EventHandler(this.cmbKayitliAlici_SelectedIndexChanged);

            this.btnHizliKaydet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnHizliKaydet.Location = new System.Drawing.Point(417, 290);
            this.btnHizliKaydet.Size = new System.Drawing.Size(184, 44);
            this.btnHizliKaydet.Tag = "gold";
            this.btnHizliKaydet.Text = "★ Alıcıyı Kaydet";
            this.btnHizliKaydet.Click += new System.EventHandler(this.btnHizliKaydet_Click);

            this.lblHavAlici.AutoSize = true;
            this.lblHavAlici.Location = new System.Drawing.Point(24, 142);
            this.lblHavAlici.Text = "Alıcı Hesap No / IBAN:";

            this.txtAliciHesap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAliciHesap.Location = new System.Drawing.Point(185, 138);
            this.txtAliciHesap.Size = new System.Drawing.Size(416, 25);
            this.txtAliciHesap.TextChanged += new System.EventHandler(this.txtAliciHesap_TextChanged);

            this.lblAliciAd.AutoSize = true;
            this.lblAliciAd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAliciAd.Location = new System.Drawing.Point(185, 172);
            this.lblAliciAd.Tag = "accent";
            this.lblAliciAd.Text = "Alıcı: -";

            this.lblHavTutar.AutoSize = true;
            this.lblHavTutar.Location = new System.Drawing.Point(24, 206);
            this.lblHavTutar.Text = "Gönderilecek Tutar (₺):";

            this.nudHavaleTutar.DecimalPlaces = 2;
            this.nudHavaleTutar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudHavaleTutar.Location = new System.Drawing.Point(185, 202);
            this.nudHavaleTutar.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.nudHavaleTutar.Size = new System.Drawing.Size(416, 27);
            this.nudHavaleTutar.ThousandsSeparator = true;

            this.lblHavAcik.AutoSize = true;
            this.lblHavAcik.Location = new System.Drawing.Point(24, 248);
            this.lblHavAcik.Text = "Açıklama:";

            this.txtHavaleAciklama.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtHavaleAciklama.Location = new System.Drawing.Point(185, 244);
            this.txtHavaleAciklama.Size = new System.Drawing.Size(416, 25);

            this.btnGonder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGonder.Location = new System.Drawing.Point(185, 290);
            this.btnGonder.Size = new System.Drawing.Size(220, 44);
            this.btnGonder.Tag = "primary";
            this.btnGonder.Text = "Havale / EFT Gönder  →";
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);

            this.pnlHareketler.BackColor = System.Drawing.Color.White;
            this.pnlHareketler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHareketler.Controls.Add(this.lblHarTur);
            this.pnlHareketler.Controls.Add(this.cmbHareketFiltre);
            this.pnlHareketler.Controls.Add(this.btnDekontGor);
            this.pnlHareketler.Controls.Add(this.btnDekontIndir);
            this.pnlHareketler.Controls.Add(this.lblHarIpucu);
            this.pnlHareketler.Controls.Add(this.dgvHareketler);
            this.pnlHareketler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHareketler.Tag = "card";
            this.pnlHareketler.Visible = false;

            this.lblHarTur.AutoSize = true;
            this.lblHarTur.Location = new System.Drawing.Point(16, 18);
            this.lblHarTur.Text = "İşlem Türü:";

            this.cmbHareketFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbHareketFiltre.Location = new System.Drawing.Point(94, 14);
            this.cmbHareketFiltre.Size = new System.Drawing.Size(155, 24);

            this.btnDekontGor.Location = new System.Drawing.Point(262, 11);
            this.btnDekontGor.Size = new System.Drawing.Size(145, 30);
            this.btnDekontGor.Tag = "primary";
            this.btnDekontGor.Text = "📄 Detay Gör";
            this.btnDekontGor.Click += new System.EventHandler(this.btnDekontGor_Click);

            this.btnDekontIndir.Location = new System.Drawing.Point(416, 11);
            this.btnDekontIndir.Size = new System.Drawing.Size(155, 30);
            this.btnDekontIndir.Tag = "danger";
            this.btnDekontIndir.Text = "📥 Dekont İndir (PDF)";
            this.btnDekontIndir.Click += new System.EventHandler(this.btnDekontIndir_Click);

            this.lblHarIpucu.AutoSize = true;
            this.lblHarIpucu.Location = new System.Drawing.Point(582, 18);
            this.lblHarIpucu.Tag = "muted";
            this.lblHarIpucu.Text = "(Çift tıkla detay gör)";

            this.dgvHareketler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvHareketler.Location = new System.Drawing.Point(16, 52);
            this.dgvHareketler.Size = new System.Drawing.Size(746, 396);

            this.pnlEmbedded.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmbedded.Visible = false;

            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1044, 621);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FrmMusteriPanel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TIB BANK - Müşteri Paneli";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlSideBottom.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlYatirCek.ResumeLayout(false);
            this.pnlYatirCek.PerformLayout();
            this.pnlHavale.ResumeLayout(false);
            this.pnlHavale.PerformLayout();
            this.pnlHareketler.ResumeLayout(false);
            this.pnlHareketler.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTutarIslem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHavaleTutar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHareketler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
