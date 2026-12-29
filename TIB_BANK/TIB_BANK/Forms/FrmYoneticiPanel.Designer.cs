namespace TIB_BANK.Forms
{
    partial class FrmYoneticiPanel
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnNavUsers;
        private System.Windows.Forms.Button btnNavTx;
        private System.Windows.Forms.Button btnNavTalepler;
        private System.Windows.Forms.Button btnNavLoglar;
        private System.Windows.Forms.Button btnNavYeniPer;
        private System.Windows.Forms.Button btnNavGenelRapor;
        private System.Windows.Forms.Button btnNavAyarlar;
        private System.Windows.Forms.Panel pnlSideBottom;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlStats;
        private System.Windows.Forms.Label lblOzetKart;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlUsers;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblRol;
        private System.Windows.Forms.ComboBox cmbRolFiltre;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Button btnSeciliRapor;
        private System.Windows.Forms.Panel pnlGridWrap;
        private System.Windows.Forms.DataGridView dgvKullanicilar;
        private System.Windows.Forms.Panel pnlEditWrap;
        private System.Windows.Forms.GroupBox grpEdit;
        private System.Windows.Forms.Label lblEditAd;
        private System.Windows.Forms.TextBox txtEditAd;
        private System.Windows.Forms.Label lblEditTel;
        private System.Windows.Forms.TextBox txtEditTel;
        private System.Windows.Forms.Label lblEditSifre;
        private System.Windows.Forms.TextBox txtEditSifre;
        private System.Windows.Forms.Label lblEditBakiye;
        private System.Windows.Forms.NumericUpDown nudEditBakiye;
        private System.Windows.Forms.Label lblEditRol;
        private System.Windows.Forms.ComboBox cmbEditRol;
        private System.Windows.Forms.Label lblEditDurum;
        private System.Windows.Forms.ComboBox cmbEditDurum;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnBlokeAc;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Panel pnlTx;
        private System.Windows.Forms.Label lblTxBaslik;
        private System.Windows.Forms.DataGridView dgvIslemler;
        private System.Windows.Forms.Panel pnlTalepler;
        private System.Windows.Forms.Panel pnlTalepTop;
        private System.Windows.Forms.Label lblTalepBaslik;
        private System.Windows.Forms.Button btnTalepOnayla;
        private System.Windows.Forms.Button btnTalepReddet;
        private System.Windows.Forms.DataGridView dgvTalepler;
        private System.Windows.Forms.Panel pnlTalepDetay;
        private System.Windows.Forms.Label lblTalepDetay;
        private System.Windows.Forms.Panel pnlLoglar;
        private System.Windows.Forms.Panel pnlLogTop;
        private System.Windows.Forms.Label lblLogOzet;
        private System.Windows.Forms.ComboBox cmbLogRol;
        private System.Windows.Forms.Button btnLogYenile;
        private System.Windows.Forms.DataGridView dgvLoglar;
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
            this.btnNavUsers = new System.Windows.Forms.Button();
            this.btnNavTx = new System.Windows.Forms.Button();
            this.btnNavTalepler = new System.Windows.Forms.Button();
            this.btnNavLoglar = new System.Windows.Forms.Button();
            this.btnNavYeniPer = new System.Windows.Forms.Button();
            this.btnNavGenelRapor = new System.Windows.Forms.Button();
            this.btnNavAyarlar = new System.Windows.Forms.Button();
            this.pnlSideBottom = new System.Windows.Forms.Panel();
            this.btnGeri = new System.Windows.Forms.Button();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlStats = new System.Windows.Forms.Panel();
            this.lblOzetKart = new System.Windows.Forms.Label();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlUsers = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblRol = new System.Windows.Forms.Label();
            this.cmbRolFiltre = new System.Windows.Forms.ComboBox();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.btnSeciliRapor = new System.Windows.Forms.Button();
            this.pnlGridWrap = new System.Windows.Forms.Panel();
            this.dgvKullanicilar = new System.Windows.Forms.DataGridView();
            this.pnlEditWrap = new System.Windows.Forms.Panel();
            this.grpEdit = new System.Windows.Forms.GroupBox();
            this.lblEditAd = new System.Windows.Forms.Label();
            this.txtEditAd = new System.Windows.Forms.TextBox();
            this.lblEditTel = new System.Windows.Forms.Label();
            this.txtEditTel = new System.Windows.Forms.TextBox();
            this.lblEditSifre = new System.Windows.Forms.Label();
            this.txtEditSifre = new System.Windows.Forms.TextBox();
            this.lblEditBakiye = new System.Windows.Forms.Label();
            this.nudEditBakiye = new System.Windows.Forms.NumericUpDown();
            this.lblEditRol = new System.Windows.Forms.Label();
            this.cmbEditRol = new System.Windows.Forms.ComboBox();
            this.lblEditDurum = new System.Windows.Forms.Label();
            this.cmbEditDurum = new System.Windows.Forms.ComboBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.btnBlokeAc = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.pnlTx = new System.Windows.Forms.Panel();
            this.lblTxBaslik = new System.Windows.Forms.Label();
            this.dgvIslemler = new System.Windows.Forms.DataGridView();
            this.pnlTalepler = new System.Windows.Forms.Panel();
            this.pnlTalepTop = new System.Windows.Forms.Panel();
            this.lblTalepBaslik = new System.Windows.Forms.Label();
            this.btnTalepOnayla = new System.Windows.Forms.Button();
            this.btnTalepReddet = new System.Windows.Forms.Button();
            this.dgvTalepler = new System.Windows.Forms.DataGridView();
            this.pnlTalepDetay = new System.Windows.Forms.Panel();
            this.lblTalepDetay = new System.Windows.Forms.Label();
            this.pnlLoglar = new System.Windows.Forms.Panel();
            this.pnlLogTop = new System.Windows.Forms.Panel();
            this.lblLogOzet = new System.Windows.Forms.Label();
            this.cmbLogRol = new System.Windows.Forms.ComboBox();
            this.btnLogYenile = new System.Windows.Forms.Button();
            this.dgvLoglar = new System.Windows.Forms.DataGridView();
            this.pnlEmbedded = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlSideBottom.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.pnlStats.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlUsers.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlGridWrap.SuspendLayout();
            this.pnlEditWrap.SuspendLayout();
            this.grpEdit.SuspendLayout();
            this.pnlTx.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEditBakiye)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIslemler)).BeginInit();
            this.SuspendLayout();

            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.btnNavUsers);
            this.pnlSidebar.Controls.Add(this.btnNavTx);
            this.pnlSidebar.Controls.Add(this.btnNavTalepler);
            this.pnlSidebar.Controls.Add(this.btnNavLoglar);
            this.pnlSidebar.Controls.Add(this.btnNavYeniPer);
            this.pnlSidebar.Controls.Add(this.btnNavGenelRapor);
            this.pnlSidebar.Controls.Add(this.btnNavAyarlar);
            this.pnlSidebar.Controls.Add(this.pnlSideBottom);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSidebar.Size = new System.Drawing.Size(1184, 64);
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
            this.lblRole.Text = "Yönetici Kontrol Merkezi";
            this.lblRole.Visible = false;

            this.btnNavUsers.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnNavUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavUsers.ForeColor = System.Drawing.Color.White;
            this.btnNavUsers.Location = new System.Drawing.Point(156, 14);
            this.btnNavUsers.Size = new System.Drawing.Size(112, 36);
            this.btnNavUsers.Tag = "nav-active";
            this.btnNavUsers.Text = "Kullanıcılar";
            this.btnNavUsers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNavUsers.Click += new System.EventHandler(this.btnNavUsers_Click);

            this.btnNavTx.BackColor = System.Drawing.Color.Transparent;
            this.btnNavTx.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavTx.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavTx.ForeColor = System.Drawing.Color.White;
            this.btnNavTx.Location = new System.Drawing.Point(274, 14);
            this.btnNavTx.Size = new System.Drawing.Size(112, 36);
            this.btnNavTx.Tag = "nav";
            this.btnNavTx.Text = "İşlemler";
            this.btnNavTx.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNavTx.Click += new System.EventHandler(this.btnNavTx_Click);

            this.btnNavTalepler.BackColor = System.Drawing.Color.Transparent;
            this.btnNavTalepler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavTalepler.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavTalepler.ForeColor = System.Drawing.Color.White;
            this.btnNavTalepler.Location = new System.Drawing.Point(392, 14);
            this.btnNavTalepler.Size = new System.Drawing.Size(112, 36);
            this.btnNavTalepler.Tag = "nav";
            this.btnNavTalepler.Text = "Talepler";
            this.btnNavTalepler.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNavTalepler.Click += new System.EventHandler(this.btnNavTalepler_Click);

            this.btnNavLoglar.BackColor = System.Drawing.Color.Transparent;
            this.btnNavLoglar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavLoglar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavLoglar.ForeColor = System.Drawing.Color.White;
            this.btnNavLoglar.Location = new System.Drawing.Point(510, 14);
            this.btnNavLoglar.Size = new System.Drawing.Size(112, 36);
            this.btnNavLoglar.Tag = "nav";
            this.btnNavLoglar.Text = "Loglar";
            this.btnNavLoglar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNavLoglar.Click += new System.EventHandler(this.btnNavLoglar_Click);

            this.btnNavYeniPer.BackColor = System.Drawing.Color.Transparent;
            this.btnNavYeniPer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavYeniPer.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavYeniPer.ForeColor = System.Drawing.Color.White;
            this.btnNavYeniPer.Location = new System.Drawing.Point(628, 14);
            this.btnNavYeniPer.Size = new System.Drawing.Size(112, 36);
            this.btnNavYeniPer.Tag = "nav";
            this.btnNavYeniPer.Text = "+ Personel";
            this.btnNavYeniPer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNavYeniPer.Click += new System.EventHandler(this.btnNavYeniPer_Click);

            this.btnNavGenelRapor.BackColor = System.Drawing.Color.Transparent;
            this.btnNavGenelRapor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavGenelRapor.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavGenelRapor.ForeColor = System.Drawing.Color.White;
            this.btnNavGenelRapor.Location = new System.Drawing.Point(746, 14);
            this.btnNavGenelRapor.Size = new System.Drawing.Size(112, 36);
            this.btnNavGenelRapor.Tag = "nav";
            this.btnNavGenelRapor.Text = "Genel Rapor";
            this.btnNavGenelRapor.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNavGenelRapor.Click += new System.EventHandler(this.btnNavGenelRapor_Click);

            this.btnNavAyarlar.BackColor = System.Drawing.Color.Transparent;
            this.btnNavAyarlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAyarlar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnNavAyarlar.ForeColor = System.Drawing.Color.White;
            this.btnNavAyarlar.Location = new System.Drawing.Point(864, 14);
            this.btnNavAyarlar.Size = new System.Drawing.Size(112, 36);
            this.btnNavAyarlar.Tag = "nav";
            this.btnNavAyarlar.Text = "Ayarlar";
            this.btnNavAyarlar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnNavAyarlar.Click += new System.EventHandler(this.btnNavAyarlar_Click);

            this.pnlSideBottom.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlSideBottom.Controls.Add(this.btnGeri);
            this.pnlSideBottom.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSideBottom.Padding = new System.Windows.Forms.Padding(8, 14, 16, 14);
            this.pnlSideBottom.Size = new System.Drawing.Size(112, 64);
            this.pnlSideBottom.Tag = "sidebar";

            this.btnGeri.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnGeri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Tag = "danger";
            this.btnGeri.Text = "Çıkış";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);

            this.pnlMain.Controls.Add(this.pnlContent);
            this.pnlMain.Controls.Add(this.pnlStats);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Padding = new System.Windows.Forms.Padding(16);

            this.pnlStats.BackColor = System.Drawing.Color.White;
            this.pnlStats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlStats.Controls.Add(this.lblOzetKart);
            this.pnlStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStats.Size = new System.Drawing.Size(922, 52);
            this.pnlStats.Tag = "card";

            this.lblOzetKart.AutoSize = true;
            this.lblOzetKart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblOzetKart.Location = new System.Drawing.Point(16, 15);
            this.lblOzetKart.Text = "Banka Özet İstatistikleri";

            this.pnlContent.Controls.Add(this.pnlUsers);
            this.pnlContent.Controls.Add(this.pnlTx);
            this.pnlContent.Controls.Add(this.pnlTalepler);
            this.pnlContent.Controls.Add(this.pnlLoglar);
            this.pnlContent.Controls.Add(this.pnlEmbedded);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);

            this.pnlUsers.Controls.Add(this.pnlGridWrap);
            this.pnlUsers.Controls.Add(this.pnlTop);
            this.pnlUsers.Controls.Add(this.pnlEditWrap);
            this.pnlUsers.Dock = System.Windows.Forms.DockStyle.Fill;

            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTop.Controls.Add(this.lblRol);
            this.pnlTop.Controls.Add(this.cmbRolFiltre);
            this.pnlTop.Controls.Add(this.lblAra);
            this.pnlTop.Controls.Add(this.txtArama);
            this.pnlTop.Controls.Add(this.btnSeciliRapor);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(922, 52);
            this.pnlTop.Tag = "card";

            this.lblRol.AutoSize = true;
            this.lblRol.Location = new System.Drawing.Point(14, 16);
            this.lblRol.Text = "Rol:";

            this.cmbRolFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRolFiltre.Location = new System.Drawing.Point(48, 12);
            this.cmbRolFiltre.Size = new System.Drawing.Size(120, 24);

            this.lblAra.AutoSize = true;
            this.lblAra.Location = new System.Drawing.Point(182, 16);
            this.lblAra.Text = "Ara:";

            this.txtArama.Location = new System.Drawing.Point(216, 12);
            this.txtArama.Size = new System.Drawing.Size(220, 24);

            this.btnSeciliRapor.Location = new System.Drawing.Point(450, 10);
            this.btnSeciliRapor.Size = new System.Drawing.Size(155, 30);
            this.btnSeciliRapor.Tag = "primary";
            this.btnSeciliRapor.Text = "📄 Seçili Rapor / PDF";
            this.btnSeciliRapor.Click += new System.EventHandler(this.btnSeciliRapor_Click);

            this.pnlGridWrap.Controls.Add(this.dgvKullanicilar);
            this.pnlGridWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridWrap.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.dgvKullanicilar.Dock = System.Windows.Forms.DockStyle.Fill;

            this.pnlEditWrap.Controls.Add(this.grpEdit);
            this.pnlEditWrap.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlEditWrap.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.pnlEditWrap.Size = new System.Drawing.Size(922, 182);

            this.grpEdit.Controls.Add(this.lblEditAd);
            this.grpEdit.Controls.Add(this.txtEditAd);
            this.grpEdit.Controls.Add(this.lblEditTel);
            this.grpEdit.Controls.Add(this.txtEditTel);
            this.grpEdit.Controls.Add(this.lblEditSifre);
            this.grpEdit.Controls.Add(this.txtEditSifre);
            this.grpEdit.Controls.Add(this.lblEditBakiye);
            this.grpEdit.Controls.Add(this.nudEditBakiye);
            this.grpEdit.Controls.Add(this.lblEditRol);
            this.grpEdit.Controls.Add(this.cmbEditRol);
            this.grpEdit.Controls.Add(this.lblEditDurum);
            this.grpEdit.Controls.Add(this.cmbEditDurum);
            this.grpEdit.Controls.Add(this.btnKaydet);
            this.grpEdit.Controls.Add(this.btnBlokeAc);
            this.grpEdit.Controls.Add(this.btnSil);
            this.grpEdit.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpEdit.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpEdit.Text = "Seçili Kullanıcıyı Düzenle (Yönetici Tam Yetki)";

            this.lblEditAd.AutoSize = true;
            this.lblEditAd.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEditAd.Location = new System.Drawing.Point(16, 34);
            this.lblEditAd.Text = "Ad Soyad:";
            this.txtEditAd.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEditAd.Location = new System.Drawing.Point(92, 30);
            this.txtEditAd.Size = new System.Drawing.Size(200, 24);

            this.lblEditTel.AutoSize = true;
            this.lblEditTel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEditTel.Location = new System.Drawing.Point(16, 72);
            this.lblEditTel.Text = "Telefon:";
            this.txtEditTel.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEditTel.Location = new System.Drawing.Point(92, 68);
            this.txtEditTel.Size = new System.Drawing.Size(200, 24);

            this.lblEditSifre.AutoSize = true;
            this.lblEditSifre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEditSifre.Location = new System.Drawing.Point(16, 110);
            this.lblEditSifre.Text = "Şifre:";
            this.txtEditSifre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtEditSifre.Location = new System.Drawing.Point(92, 106);
            this.txtEditSifre.Size = new System.Drawing.Size(200, 24);

            this.lblEditBakiye.AutoSize = true;
            this.lblEditBakiye.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEditBakiye.Location = new System.Drawing.Point(316, 34);
            this.lblEditBakiye.Text = "Bakiye (₺):";
            this.nudEditBakiye.DecimalPlaces = 2;
            this.nudEditBakiye.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.nudEditBakiye.Location = new System.Drawing.Point(396, 30);
            this.nudEditBakiye.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.nudEditBakiye.Size = new System.Drawing.Size(165, 24);
            this.nudEditBakiye.ThousandsSeparator = true;

            this.lblEditRol.AutoSize = true;
            this.lblEditRol.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEditRol.Location = new System.Drawing.Point(316, 72);
            this.lblEditRol.Text = "Rol:";
            this.cmbEditRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEditRol.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbEditRol.Location = new System.Drawing.Point(396, 68);
            this.cmbEditRol.Size = new System.Drawing.Size(165, 24);

            this.lblEditDurum.AutoSize = true;
            this.lblEditDurum.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblEditDurum.Location = new System.Drawing.Point(316, 110);
            this.lblEditDurum.Text = "Durum:";
            this.cmbEditDurum.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbEditDurum.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbEditDurum.Location = new System.Drawing.Point(396, 106);
            this.cmbEditDurum.Size = new System.Drawing.Size(165, 24);

            this.btnKaydet.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(585, 30);
            this.btnKaydet.Size = new System.Drawing.Size(175, 38);
            this.btnKaydet.Tag = "success";
            this.btnKaydet.Text = "✓ Değişiklikleri Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            this.btnBlokeAc.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnBlokeAc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBlokeAc.ForeColor = System.Drawing.Color.White;
            this.btnBlokeAc.Location = new System.Drawing.Point(585, 78);
            this.btnBlokeAc.Size = new System.Drawing.Size(175, 36);
            this.btnBlokeAc.Tag = "warning";
            this.btnBlokeAc.Text = "🔓 Bloke Kaldır";
            this.btnBlokeAc.Click += new System.EventHandler(this.btnBlokeAc_Click);

            this.btnSil.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(772, 30);
            this.btnSil.Size = new System.Drawing.Size(140, 38);
            this.btnSil.Tag = "danger";
            this.btnSil.Text = "🗑 Kullanıcıyı Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);

            this.pnlTx.Controls.Add(this.dgvIslemler);
            this.pnlTx.Controls.Add(this.lblTxBaslik);
            this.pnlTx.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTx.Visible = false;

            this.pnlTalepler.Controls.Add(this.dgvTalepler);
            this.pnlTalepler.Controls.Add(this.pnlTalepTop);
            this.pnlTalepler.Controls.Add(this.pnlTalepDetay);
            this.pnlTalepler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlTalepler.Visible = false;

            this.pnlTalepTop.BackColor = System.Drawing.Color.White;
            this.pnlTalepTop.Controls.Add(this.lblTalepBaslik);
            this.pnlTalepTop.Controls.Add(this.btnTalepOnayla);
            this.pnlTalepTop.Controls.Add(this.btnTalepReddet);
            this.pnlTalepTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTalepTop.Size = new System.Drawing.Size(922, 56);
            this.pnlTalepTop.Tag = "card";

            this.lblTalepBaslik.AutoSize = true;
            this.lblTalepBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTalepBaslik.Location = new System.Drawing.Point(16, 16);
            this.lblTalepBaslik.Text = "Müşteri Hesap Açma Talepleri";

            this.btnTalepOnayla.Location = new System.Drawing.Point(320, 11);
            this.btnTalepOnayla.Size = new System.Drawing.Size(145, 34);
            this.btnTalepOnayla.Tag = "success";
            this.btnTalepOnayla.Text = "✓ Talebi Onayla";
            this.btnTalepOnayla.Click += new System.EventHandler(this.btnTalepOnayla_Click);

            this.btnTalepReddet.Location = new System.Drawing.Point(475, 11);
            this.btnTalepReddet.Size = new System.Drawing.Size(145, 34);
            this.btnTalepReddet.Tag = "danger";
            this.btnTalepReddet.Text = "✗ Talebi Reddet";
            this.btnTalepReddet.Click += new System.EventHandler(this.btnTalepReddet_Click);

            this.dgvTalepler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTalepler.SelectionChanged += new System.EventHandler(this.dgvTalepler_SelectionChanged);

            this.pnlTalepDetay.BackColor = System.Drawing.Color.White;
            this.pnlTalepDetay.Controls.Add(this.lblTalepDetay);
            this.pnlTalepDetay.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlTalepDetay.Size = new System.Drawing.Size(922, 118);
            this.pnlTalepDetay.Tag = "card";

            this.lblTalepDetay.Location = new System.Drawing.Point(16, 14);
            this.lblTalepDetay.Size = new System.Drawing.Size(880, 92);
            this.lblTalepDetay.Text = "Detayları görmek için bir talep seçiniz.";

            this.pnlLoglar.Controls.Add(this.dgvLoglar);
            this.pnlLoglar.Controls.Add(this.pnlLogTop);
            this.pnlLoglar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLoglar.Visible = false;

            this.pnlLogTop.BackColor = System.Drawing.Color.White;
            this.pnlLogTop.Controls.Add(this.lblLogOzet);
            this.pnlLogTop.Controls.Add(this.cmbLogRol);
            this.pnlLogTop.Controls.Add(this.btnLogYenile);
            this.pnlLogTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogTop.Size = new System.Drawing.Size(922, 58);
            this.pnlLogTop.Tag = "card";

            this.lblLogOzet.AutoSize = true;
            this.lblLogOzet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLogOzet.Location = new System.Drawing.Point(14, 18);
            this.lblLogOzet.Text = "Bugünkü Banka Özeti";

            this.cmbLogRol.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.cmbLogRol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLogRol.Location = new System.Drawing.Point(676, 15);
            this.cmbLogRol.Size = new System.Drawing.Size(130, 24);
            this.cmbLogRol.SelectedIndexChanged += new System.EventHandler(this.cmbLogRol_SelectedIndexChanged);

            this.btnLogYenile.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnLogYenile.Location = new System.Drawing.Point(816, 12);
            this.btnLogYenile.Size = new System.Drawing.Size(92, 32);
            this.btnLogYenile.Tag = "primary";
            this.btnLogYenile.Text = "↻ Yenile";
            this.btnLogYenile.Click += new System.EventHandler(this.btnLogYenile_Click);

            this.dgvLoglar.Dock = System.Windows.Forms.DockStyle.Fill;

            this.lblTxBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTxBaslik.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblTxBaslik.Size = new System.Drawing.Size(922, 36);
            this.lblTxBaslik.Text = "Bankadaki Tüm İşlem Hareketleri";
            this.dgvIslemler.Dock = System.Windows.Forms.DockStyle.Fill;

            this.pnlEmbedded.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmbedded.Visible = false;

            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1184, 681);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(1020, 640);
            this.Name = "FrmYoneticiPanel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TIB BANK - Yönetici Paneli";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlSideBottom.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.pnlStats.ResumeLayout(false);
            this.pnlStats.PerformLayout();
            this.pnlContent.ResumeLayout(false);
            this.pnlUsers.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlGridWrap.ResumeLayout(false);
            this.pnlEditWrap.ResumeLayout(false);
            this.grpEdit.ResumeLayout(false);
            this.grpEdit.PerformLayout();
            this.pnlTx.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKullanicilar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEditBakiye)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIslemler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
