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
        private System.Windows.Forms.Label lblYcTutar;
        private System.Windows.Forms.NumericUpDown nudTutarIslem;
        private System.Windows.Forms.Label lblYcAciklama;
        private System.Windows.Forms.TextBox txtAciklamaIslem;
        private System.Windows.Forms.Button btnYatir;
        private System.Windows.Forms.Button btnCek;
        private System.Windows.Forms.Panel pnlHavale;
        private System.Windows.Forms.Label lblHavBaslik;
        private System.Windows.Forms.Label lblHavAlici;
        private System.Windows.Forms.TextBox txtAliciHesap;
        private System.Windows.Forms.Button btnDogrula;
        private System.Windows.Forms.Label lblAliciAd;
        private System.Windows.Forms.Label lblHavAliciAdSoyad;
        private System.Windows.Forms.TextBox txtAliciAdSoyad;
        private System.Windows.Forms.Label lblHavTutar;
        private System.Windows.Forms.NumericUpDown nudHavaleTutar;
        private System.Windows.Forms.Label lblHavAcik;
        private System.Windows.Forms.TextBox txtHavaleAciklama;
        private System.Windows.Forms.Button btnGonder;
        private System.Windows.Forms.Panel pnlHareketler;
        private System.Windows.Forms.Label lblHarTur;
        private System.Windows.Forms.ComboBox cmbHareketFiltre;
        private System.Windows.Forms.Label lblHarIpucu;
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
            this.lblYcTutar = new System.Windows.Forms.Label();
            this.nudTutarIslem = new System.Windows.Forms.NumericUpDown();
            this.lblYcAciklama = new System.Windows.Forms.Label();
            this.txtAciklamaIslem = new System.Windows.Forms.TextBox();
            this.btnYatir = new System.Windows.Forms.Button();
            this.btnCek = new System.Windows.Forms.Button();
            this.pnlHavale = new System.Windows.Forms.Panel();
            this.lblHavBaslik = new System.Windows.Forms.Label();
            this.lblHavAlici = new System.Windows.Forms.Label();
            this.txtAliciHesap = new System.Windows.Forms.TextBox();
            this.btnDogrula = new System.Windows.Forms.Button();
            this.lblAliciAd = new System.Windows.Forms.Label();
            this.lblHavAliciAdSoyad = new System.Windows.Forms.Label();
            this.txtAliciAdSoyad = new System.Windows.Forms.TextBox();
            this.lblHavTutar = new System.Windows.Forms.Label();
            this.nudHavaleTutar = new System.Windows.Forms.NumericUpDown();
            this.lblHavAcik = new System.Windows.Forms.Label();
            this.txtHavaleAciklama = new System.Windows.Forms.TextBox();
            this.btnGonder = new System.Windows.Forms.Button();
            this.pnlHareketler = new System.Windows.Forms.Panel();
            this.lblHarTur = new System.Windows.Forms.Label();
            this.cmbHareketFiltre = new System.Windows.Forms.ComboBox();
            this.lblHarIpucu = new System.Windows.Forms.Label();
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

            // pnlSidebar
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(11, 27, 58);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.btnNavYatirCek);
            this.pnlSidebar.Controls.Add(this.btnNavHavale);
            this.pnlSidebar.Controls.Add(this.btnNavHareket);
            this.pnlSidebar.Controls.Add(this.btnNavRapor);
            this.pnlSidebar.Controls.Add(this.btnNavAyarlar);
            this.pnlSidebar.Controls.Add(this.pnlSideBottom);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 621);
            this.pnlSidebar.Tag = "sidebar";

            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(234, 179, 8);
            this.lblBrand.Location = new System.Drawing.Point(22, 22);
            this.lblBrand.Tag = "gold";
            this.lblBrand.Text = "TIB BANK";

            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(160, 175, 200);
            this.lblRole.Location = new System.Drawing.Point(24, 62);
            this.lblRole.Tag = "muted";
            this.lblRole.Text = "Müşteri İnternet Şubesi";

            this.btnNavYatirCek.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnNavYatirCek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavYatirCek.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavYatirCek.ForeColor = System.Drawing.Color.White;
            this.btnNavYatirCek.Location = new System.Drawing.Point(12, 118);
            this.btnNavYatirCek.Size = new System.Drawing.Size(206, 42);
            this.btnNavYatirCek.Tag = "nav-active";
            this.btnNavYatirCek.Text = "💳  Para Yatır / Çek";
            this.btnNavYatirCek.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavYatirCek.UseVisualStyleBackColor = false;
            this.btnNavYatirCek.Click += new System.EventHandler(this.btnNavYatirCek_Click);

            this.btnNavHavale.BackColor = System.Drawing.Color.Transparent;
            this.btnNavHavale.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHavale.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavHavale.ForeColor = System.Drawing.Color.White;
            this.btnNavHavale.Location = new System.Drawing.Point(12, 168);
            this.btnNavHavale.Size = new System.Drawing.Size(206, 42);
            this.btnNavHavale.Tag = "nav";
            this.btnNavHavale.Text = "⇄  Havale / EFT";
            this.btnNavHavale.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHavale.Click += new System.EventHandler(this.btnNavHavale_Click);

            this.btnNavHareket.BackColor = System.Drawing.Color.Transparent;
            this.btnNavHareket.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavHareket.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavHareket.ForeColor = System.Drawing.Color.White;
            this.btnNavHareket.Location = new System.Drawing.Point(12, 218);
            this.btnNavHareket.Size = new System.Drawing.Size(206, 42);
            this.btnNavHareket.Tag = "nav";
            this.btnNavHareket.Text = "☰  Hesap Hareketleri";
            this.btnNavHareket.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavHareket.Click += new System.EventHandler(this.btnNavHareket_Click);

            this.btnNavRapor.BackColor = System.Drawing.Color.Transparent;
            this.btnNavRapor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRapor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavRapor.ForeColor = System.Drawing.Color.White;
            this.btnNavRapor.Location = new System.Drawing.Point(12, 268);
            this.btnNavRapor.Size = new System.Drawing.Size(206, 42);
            this.btnNavRapor.Tag = "nav";
            this.btnNavRapor.Text = "📄  Rapor / PDF Çıktı";
            this.btnNavRapor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRapor.Click += new System.EventHandler(this.btnNavRapor_Click);

            this.btnNavAyarlar.BackColor = System.Drawing.Color.Transparent;
            this.btnNavAyarlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAyarlar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavAyarlar.ForeColor = System.Drawing.Color.White;
            this.btnNavAyarlar.Location = new System.Drawing.Point(12, 318);
            this.btnNavAyarlar.Size = new System.Drawing.Size(206, 42);
            this.btnNavAyarlar.Tag = "nav";
            this.btnNavAyarlar.Text = "⚙  Tema Ayarları";
            this.btnNavAyarlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavAyarlar.Click += new System.EventHandler(this.btnNavAyarlar_Click);

            this.pnlSideBottom.BackColor = System.Drawing.Color.FromArgb(11, 27, 58);
            this.pnlSideBottom.Controls.Add(this.btnGeriCikis);
            this.pnlSideBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSideBottom.Padding = new System.Windows.Forms.Padding(14, 12, 14, 12);
            this.pnlSideBottom.Size = new System.Drawing.Size(230, 64);
            this.pnlSideBottom.Tag = "sidebar";

            this.btnGeriCikis.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnGeriCikis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGeriCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeriCikis.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGeriCikis.ForeColor = System.Drawing.Color.White;
            this.btnGeriCikis.Tag = "danger";
            this.btnGeriCikis.Text = "←  Giriş Ekranına Dön";
            this.btnGeriCikis.UseVisualStyleBackColor = false;
            this.btnGeriCikis.Click += new System.EventHandler(this.btnGeriCikis_Click);

            // pnlMain
            this.pnlMain.Controls.Add(this.pnlContent);
            this.pnlMain.Controls.Add(this.pnlCard);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Padding = new System.Windows.Forms.Padding(16);

            // pnlCard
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
            this.lblBakiye.ForeColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.lblBakiye.Location = new System.Drawing.Point(550, 42);
            this.lblBakiye.Size = new System.Drawing.Size(215, 42);
            this.lblBakiye.Tag = "success";
            this.lblBakiye.Text = "0,00 ₺";

            // pnlContent
            this.pnlContent.Controls.Add(this.pnlYatirCek);
            this.pnlContent.Controls.Add(this.pnlHavale);
            this.pnlContent.Controls.Add(this.pnlHareketler);
            this.pnlContent.Controls.Add(this.pnlEmbedded);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);

            // pnlYatirCek
            this.pnlYatirCek.BackColor = System.Drawing.Color.White;
            this.pnlYatirCek.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlYatirCek.Controls.Add(this.lblYcBaslik);
            this.pnlYatirCek.Controls.Add(this.lblYcTutar);
            this.pnlYatirCek.Controls.Add(this.nudTutarIslem);
            this.pnlYatirCek.Controls.Add(this.lblYcAciklama);
            this.pnlYatirCek.Controls.Add(this.txtAciklamaIslem);
            this.pnlYatirCek.Controls.Add(this.btnYatir);
            this.pnlYatirCek.Controls.Add(this.btnCek);
            this.pnlYatirCek.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlYatirCek.Tag = "card";

            this.lblYcBaslik.AutoSize = true;
            this.lblYcBaslik.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblYcBaslik.Location = new System.Drawing.Point(24, 22);
            this.lblYcBaslik.Text = "Para Yatırma ve Çekme";

            this.lblYcTutar.AutoSize = true;
            this.lblYcTutar.Location = new System.Drawing.Point(24, 78);
            this.lblYcTutar.Text = "İşlem Tutarı (₺):";

            this.nudTutarIslem.DecimalPlaces = 2;
            this.nudTutarIslem.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudTutarIslem.Location = new System.Drawing.Point(160, 74);
            this.nudTutarIslem.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.nudTutarIslem.Size = new System.Drawing.Size(280, 27);
            this.nudTutarIslem.ThousandsSeparator = true;

            this.lblYcAciklama.AutoSize = true;
            this.lblYcAciklama.Location = new System.Drawing.Point(24, 128);
            this.lblYcAciklama.Text = "Açıklama:";

            this.txtAciklamaIslem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAciklamaIslem.Location = new System.Drawing.Point(160, 124);
            this.txtAciklamaIslem.Size = new System.Drawing.Size(280, 25);

            this.btnYatir.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnYatir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYatir.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnYatir.ForeColor = System.Drawing.Color.White;
            this.btnYatir.Location = new System.Drawing.Point(160, 182);
            this.btnYatir.Size = new System.Drawing.Size(134, 44);
            this.btnYatir.Tag = "success";
            this.btnYatir.Text = "+  Para Yatır";
            this.btnYatir.UseVisualStyleBackColor = false;
            this.btnYatir.Click += new System.EventHandler(this.btnYatir_Click);

            this.btnCek.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnCek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCek.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCek.ForeColor = System.Drawing.Color.White;
            this.btnCek.Location = new System.Drawing.Point(306, 182);
            this.btnCek.Size = new System.Drawing.Size(134, 44);
            this.btnCek.Tag = "danger";
            this.btnCek.Text = "-  Para Çek";
            this.btnCek.UseVisualStyleBackColor = false;
            this.btnCek.Click += new System.EventHandler(this.btnCek_Click);

            // pnlHavale
            this.pnlHavale.BackColor = System.Drawing.Color.White;
            this.pnlHavale.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHavale.Controls.Add(this.lblHavBaslik);
            this.pnlHavale.Controls.Add(this.lblHavAlici);
            this.pnlHavale.Controls.Add(this.txtAliciHesap);
            this.pnlHavale.Controls.Add(this.btnDogrula);
            this.pnlHavale.Controls.Add(this.lblAliciAd);
            this.pnlHavale.Controls.Add(this.lblHavAliciAdSoyad);
            this.pnlHavale.Controls.Add(this.txtAliciAdSoyad);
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
            this.lblHavBaslik.Location = new System.Drawing.Point(24, 22);
            this.lblHavBaslik.Text = "Havale / EFT — Başka Hesaba Para Gönder";

            this.lblHavAlici.AutoSize = true;
            this.lblHavAlici.Location = new System.Drawing.Point(24, 78);
            this.lblHavAlici.Text = "Alıcı Hesap No / IBAN:";

            this.txtAliciHesap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAliciHesap.Location = new System.Drawing.Point(185, 74);
            this.txtAliciHesap.Size = new System.Drawing.Size(280, 25);
            this.txtAliciHesap.TextChanged += new System.EventHandler(this.txtAliciHesap_TextChanged);

            this.btnDogrula.Location = new System.Drawing.Point(476, 72);
            this.btnDogrula.Size = new System.Drawing.Size(125, 30);
            this.btnDogrula.Tag = "primary";
            this.btnDogrula.Text = "Alıcıyı Doğrula";
            this.btnDogrula.Click += new System.EventHandler(this.btnDogrula_Click);

            this.lblAliciAd.AutoSize = true;
            this.lblAliciAd.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAliciAd.Location = new System.Drawing.Point(185, 112);
            this.lblAliciAd.Tag = "accent";
            this.lblAliciAd.Text = "Alıcı: -";

            this.lblHavAliciAdSoyad.AutoSize = true;
            this.lblHavAliciAdSoyad.Location = new System.Drawing.Point(24, 150);
            this.lblHavAliciAdSoyad.Text = "Alıcı Adı Soyadı:";

            this.txtAliciAdSoyad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAliciAdSoyad.Location = new System.Drawing.Point(185, 146);
            this.txtAliciAdSoyad.Size = new System.Drawing.Size(280, 25);

            this.lblHavTutar.AutoSize = true;
            this.lblHavTutar.Location = new System.Drawing.Point(24, 196);
            this.lblHavTutar.Text = "Gönderilecek Tutar (₺):";

            this.nudHavaleTutar.DecimalPlaces = 2;
            this.nudHavaleTutar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.nudHavaleTutar.Location = new System.Drawing.Point(185, 192);
            this.nudHavaleTutar.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.nudHavaleTutar.Size = new System.Drawing.Size(280, 27);
            this.nudHavaleTutar.ThousandsSeparator = true;

            this.lblHavAcik.AutoSize = true;
            this.lblHavAcik.Location = new System.Drawing.Point(24, 246);
            this.lblHavAcik.Text = "Açıklama:";

            this.txtHavaleAciklama.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtHavaleAciklama.Location = new System.Drawing.Point(185, 242);
            this.txtHavaleAciklama.Size = new System.Drawing.Size(416, 25);

            this.btnGonder.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnGonder.Location = new System.Drawing.Point(185, 298);
            this.btnGonder.Size = new System.Drawing.Size(220, 44);
            this.btnGonder.Tag = "primary";
            this.btnGonder.Text = "Havale / EFT Gönder  →";
            this.btnGonder.Click += new System.EventHandler(this.btnGonder_Click);

            // pnlHareketler
            this.pnlHareketler.BackColor = System.Drawing.Color.White;
            this.pnlHareketler.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHareketler.Controls.Add(this.lblHarTur);
            this.pnlHareketler.Controls.Add(this.cmbHareketFiltre);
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

            this.lblHarIpucu.AutoSize = true;
            this.lblHarIpucu.Location = new System.Drawing.Point(265, 18);
            this.lblHarIpucu.Tag = "muted";
            this.lblHarIpucu.Text = "(Dekont görmek için bir satıra çift tıklayın)";

            this.dgvHareketler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvHareketler.Location = new System.Drawing.Point(16, 52);
            this.dgvHareketler.Size = new System.Drawing.Size(746, 396);

            // pnlEmbedded
            this.pnlEmbedded.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmbedded.Visible = false;

            // FrmMusteriPanel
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
