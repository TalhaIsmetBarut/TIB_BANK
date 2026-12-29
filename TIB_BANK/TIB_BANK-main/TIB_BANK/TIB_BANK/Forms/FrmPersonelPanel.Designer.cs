namespace TIB_BANK.Forms
{
    partial class FrmPersonelPanel
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnNavMusteri;
        private System.Windows.Forms.Button btnNavIslem;
        private System.Windows.Forms.Button btnNavYeniHesap;
        private System.Windows.Forms.Button btnNavRapor;
        private System.Windows.Forms.Button btnNavAyarlar;
        private System.Windows.Forms.Panel pnlSideBottom;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Panel pnlMusteriler;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblAra;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Panel pnlGridWrap;
        private System.Windows.Forms.DataGridView dgvMusteriler;
        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.GroupBox grpDurum;
        private System.Windows.Forms.Button btnOnayla;
        private System.Windows.Forms.Button btnPasif;
        private System.Windows.Forms.Label lblYeniSifre;
        private System.Windows.Forms.TextBox txtYeniSifre;
        private System.Windows.Forms.Button btnBlokeKaldir;
        private System.Windows.Forms.Panel pnlSpacer;
        private System.Windows.Forms.GroupBox grpGise;
        private System.Windows.Forms.Label lblGiseTutar;
        private System.Windows.Forms.NumericUpDown nudGiseTutar;
        private System.Windows.Forms.Label lblGiseAcik;
        private System.Windows.Forms.TextBox txtGiseAciklama;
        private System.Windows.Forms.Button btnGiseYatir;
        private System.Windows.Forms.Button btnGiseCek;
        private System.Windows.Forms.Panel pnlIslemler;
        private System.Windows.Forms.Label lblIslemBaslik;
        private System.Windows.Forms.DataGridView dgvIslemler;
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
            this.btnNavMusteri = new System.Windows.Forms.Button();
            this.btnNavIslem = new System.Windows.Forms.Button();
            this.btnNavYeniHesap = new System.Windows.Forms.Button();
            this.btnNavRapor = new System.Windows.Forms.Button();
            this.btnNavAyarlar = new System.Windows.Forms.Button();
            this.pnlSideBottom = new System.Windows.Forms.Panel();
            this.btnGeri = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlMusteriler = new System.Windows.Forms.Panel();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblAra = new System.Windows.Forms.Label();
            this.txtArama = new System.Windows.Forms.TextBox();
            this.btnYenile = new System.Windows.Forms.Button();
            this.pnlGridWrap = new System.Windows.Forms.Panel();
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.grpDurum = new System.Windows.Forms.GroupBox();
            this.btnOnayla = new System.Windows.Forms.Button();
            this.btnPasif = new System.Windows.Forms.Button();
            this.lblYeniSifre = new System.Windows.Forms.Label();
            this.txtYeniSifre = new System.Windows.Forms.TextBox();
            this.btnBlokeKaldir = new System.Windows.Forms.Button();
            this.pnlSpacer = new System.Windows.Forms.Panel();
            this.grpGise = new System.Windows.Forms.GroupBox();
            this.lblGiseTutar = new System.Windows.Forms.Label();
            this.nudGiseTutar = new System.Windows.Forms.NumericUpDown();
            this.lblGiseAcik = new System.Windows.Forms.Label();
            this.txtGiseAciklama = new System.Windows.Forms.TextBox();
            this.btnGiseYatir = new System.Windows.Forms.Button();
            this.btnGiseCek = new System.Windows.Forms.Button();
            this.pnlIslemler = new System.Windows.Forms.Panel();
            this.lblIslemBaslik = new System.Windows.Forms.Label();
            this.dgvIslemler = new System.Windows.Forms.DataGridView();
            this.pnlEmbedded = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.pnlSideBottom.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlMusteriler.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.pnlGridWrap.SuspendLayout();
            this.pnlBottom.SuspendLayout();
            this.grpDurum.SuspendLayout();
            this.grpGise.SuspendLayout();
            this.pnlIslemler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiseTutar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIslemler)).BeginInit();
            this.SuspendLayout();

            // Sidebar
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(11, 27, 58);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.lblRole);
            this.pnlSidebar.Controls.Add(this.btnNavMusteri);
            this.pnlSidebar.Controls.Add(this.btnNavIslem);
            this.pnlSidebar.Controls.Add(this.btnNavYeniHesap);
            this.pnlSidebar.Controls.Add(this.btnNavRapor);
            this.pnlSidebar.Controls.Add(this.btnNavAyarlar);
            this.pnlSidebar.Controls.Add(this.pnlSideBottom);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Size = new System.Drawing.Size(230, 661);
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
            this.lblRole.Text = "Banka Personeli";

            this.btnNavMusteri.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnNavMusteri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavMusteri.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavMusteri.ForeColor = System.Drawing.Color.White;
            this.btnNavMusteri.Location = new System.Drawing.Point(12, 126);
            this.btnNavMusteri.Size = new System.Drawing.Size(206, 42);
            this.btnNavMusteri.Tag = "nav-active";
            this.btnNavMusteri.Text = "👥  Müşteri & Gişe";
            this.btnNavMusteri.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavMusteri.Click += new System.EventHandler(this.btnNavMusteri_Click);

            this.btnNavIslem.BackColor = System.Drawing.Color.Transparent;
            this.btnNavIslem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavIslem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavIslem.ForeColor = System.Drawing.Color.White;
            this.btnNavIslem.Location = new System.Drawing.Point(12, 176);
            this.btnNavIslem.Size = new System.Drawing.Size(206, 42);
            this.btnNavIslem.Tag = "nav";
            this.btnNavIslem.Text = "☰  İşlem Hareketleri";
            this.btnNavIslem.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavIslem.Click += new System.EventHandler(this.btnNavIslem_Click);

            this.btnNavYeniHesap.BackColor = System.Drawing.Color.Transparent;
            this.btnNavYeniHesap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavYeniHesap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavYeniHesap.ForeColor = System.Drawing.Color.White;
            this.btnNavYeniHesap.Location = new System.Drawing.Point(12, 226);
            this.btnNavYeniHesap.Size = new System.Drawing.Size(206, 42);
            this.btnNavYeniHesap.Tag = "nav";
            this.btnNavYeniHesap.Text = "➕  Yeni Müşteri Aç";
            this.btnNavYeniHesap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavYeniHesap.Click += new System.EventHandler(this.btnNavYeniHesap_Click);

            this.btnNavRapor.BackColor = System.Drawing.Color.Transparent;
            this.btnNavRapor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRapor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavRapor.ForeColor = System.Drawing.Color.White;
            this.btnNavRapor.Location = new System.Drawing.Point(12, 276);
            this.btnNavRapor.Size = new System.Drawing.Size(206, 42);
            this.btnNavRapor.Tag = "nav";
            this.btnNavRapor.Text = "📄  Müşteri Rapor / PDF";
            this.btnNavRapor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRapor.Click += new System.EventHandler(this.btnNavRapor_Click);

            this.btnNavAyarlar.BackColor = System.Drawing.Color.Transparent;
            this.btnNavAyarlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavAyarlar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnNavAyarlar.ForeColor = System.Drawing.Color.White;
            this.btnNavAyarlar.Location = new System.Drawing.Point(12, 326);
            this.btnNavAyarlar.Size = new System.Drawing.Size(206, 42);
            this.btnNavAyarlar.Tag = "nav";
            this.btnNavAyarlar.Text = "⚙  Tema Ayarları";
            this.btnNavAyarlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavAyarlar.Click += new System.EventHandler(this.btnNavAyarlar_Click);

            this.pnlSideBottom.BackColor = System.Drawing.Color.FromArgb(11, 27, 58);
            this.pnlSideBottom.Controls.Add(this.btnGeri);
            this.pnlSideBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlSideBottom.Padding = new System.Windows.Forms.Padding(14, 12, 14, 12);
            this.pnlSideBottom.Size = new System.Drawing.Size(230, 64);
            this.pnlSideBottom.Tag = "sidebar";

            this.btnGeri.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnGeri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Tag = "danger";
            this.btnGeri.Text = "←  Giriş Ekranına Dön";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);

            // Main Content
            this.pnlContent.Controls.Add(this.pnlMusteriler);
            this.pnlContent.Controls.Add(this.pnlIslemler);
            this.pnlContent.Controls.Add(this.pnlEmbedded);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Padding = new System.Windows.Forms.Padding(16);

            // pnlMusteriler
            this.pnlMusteriler.Controls.Add(this.pnlGridWrap);
            this.pnlMusteriler.Controls.Add(this.pnlTop);
            this.pnlMusteriler.Controls.Add(this.pnlBottom);
            this.pnlMusteriler.Dock = System.Windows.Forms.DockStyle.Fill;

            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTop.Controls.Add(this.lblAra);
            this.pnlTop.Controls.Add(this.txtArama);
            this.pnlTop.Controls.Add(this.btnYenile);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Size = new System.Drawing.Size(882, 56);
            this.pnlTop.Tag = "card";

            this.lblAra.AutoSize = true;
            this.lblAra.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblAra.Location = new System.Drawing.Point(14, 17);
            this.lblAra.Text = "Müşteri Ara (Ad / TC / Hesap No):";

            this.txtArama.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtArama.Location = new System.Drawing.Point(235, 14);
            this.txtArama.Size = new System.Drawing.Size(260, 25);

            this.btnYenile.Location = new System.Drawing.Point(510, 12);
            this.btnYenile.Size = new System.Drawing.Size(92, 30);
            this.btnYenile.Tag = "primary";
            this.btnYenile.Text = "↻ Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);

            this.pnlGridWrap.Controls.Add(this.dgvMusteriler);
            this.pnlGridWrap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridWrap.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.dgvMusteriler.Dock = System.Windows.Forms.DockStyle.Fill;

            this.pnlBottom.Controls.Add(this.grpGise);
            this.pnlBottom.Controls.Add(this.pnlSpacer);
            this.pnlBottom.Controls.Add(this.grpDurum);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.pnlBottom.Size = new System.Drawing.Size(882, 186);

            this.grpDurum.Controls.Add(this.btnOnayla);
            this.grpDurum.Controls.Add(this.btnPasif);
            this.grpDurum.Controls.Add(this.lblYeniSifre);
            this.grpDurum.Controls.Add(this.txtYeniSifre);
            this.grpDurum.Controls.Add(this.btnBlokeKaldir);
            this.grpDurum.Dock = System.Windows.Forms.DockStyle.Left;
            this.grpDurum.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpDurum.Size = new System.Drawing.Size(440, 174);
            this.grpDurum.Text = "Hesap Onay & Hatalı Şifre Bloke Müdahalesi";

            this.btnOnayla.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnOnayla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOnayla.ForeColor = System.Drawing.Color.White;
            this.btnOnayla.Location = new System.Drawing.Point(14, 30);
            this.btnOnayla.Size = new System.Drawing.Size(160, 36);
            this.btnOnayla.Tag = "success";
            this.btnOnayla.Text = "✓ Onayla (Aktif Et)";
            this.btnOnayla.Click += new System.EventHandler(this.btnOnayla_Click);

            this.btnPasif.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnPasif.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPasif.ForeColor = System.Drawing.Color.White;
            this.btnPasif.Location = new System.Drawing.Point(186, 30);
            this.btnPasif.Size = new System.Drawing.Size(125, 36);
            this.btnPasif.Tag = "warning";
            this.btnPasif.Text = "⏸ Pasife Al";
            this.btnPasif.Click += new System.EventHandler(this.btnPasif_Click);

            this.lblYeniSifre.AutoSize = true;
            this.lblYeniSifre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblYeniSifre.Location = new System.Drawing.Point(14, 84);
            this.lblYeniSifre.Text = "Yeni Geçici Şifre:";

            this.txtYeniSifre.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtYeniSifre.Location = new System.Drawing.Point(136, 80);
            this.txtYeniSifre.Size = new System.Drawing.Size(140, 24);
            this.txtYeniSifre.Text = "1234";

            this.btnBlokeKaldir.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnBlokeKaldir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBlokeKaldir.ForeColor = System.Drawing.Color.White;
            this.btnBlokeKaldir.Location = new System.Drawing.Point(14, 118);
            this.btnBlokeKaldir.Size = new System.Drawing.Size(297, 38);
            this.btnBlokeKaldir.Tag = "primary";
            this.btnBlokeKaldir.Text = "🔓 Bloke Kaldır & Şifre Sıfırla";
            this.btnBlokeKaldir.Click += new System.EventHandler(this.btnBlokeKaldir_Click);

            this.pnlSpacer.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSpacer.Size = new System.Drawing.Size(14, 174);

            this.grpGise.Controls.Add(this.lblGiseTutar);
            this.grpGise.Controls.Add(this.nudGiseTutar);
            this.grpGise.Controls.Add(this.lblGiseAcik);
            this.grpGise.Controls.Add(this.txtGiseAciklama);
            this.grpGise.Controls.Add(this.btnGiseYatir);
            this.grpGise.Controls.Add(this.btnGiseCek);
            this.grpGise.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpGise.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.grpGise.Text = "Gişe Nakit İşlemleri (Seçili Müşteri)";

            this.lblGiseTutar.AutoSize = true;
            this.lblGiseTutar.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGiseTutar.Location = new System.Drawing.Point(16, 36);
            this.lblGiseTutar.Text = "Tutar (₺):";

            this.nudGiseTutar.DecimalPlaces = 2;
            this.nudGiseTutar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.nudGiseTutar.Location = new System.Drawing.Point(96, 32);
            this.nudGiseTutar.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.nudGiseTutar.Size = new System.Drawing.Size(185, 25);
            this.nudGiseTutar.ThousandsSeparator = true;

            this.lblGiseAcik.AutoSize = true;
            this.lblGiseAcik.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblGiseAcik.Location = new System.Drawing.Point(16, 76);
            this.lblGiseAcik.Text = "Açıklama:";

            this.txtGiseAciklama.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtGiseAciklama.Location = new System.Drawing.Point(96, 72);
            this.txtGiseAciklama.Size = new System.Drawing.Size(310, 24);
            this.txtGiseAciklama.Text = "Gişe işlemi";

            this.btnGiseYatir.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnGiseYatir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiseYatir.ForeColor = System.Drawing.Color.White;
            this.btnGiseYatir.Location = new System.Drawing.Point(96, 116);
            this.btnGiseYatir.Size = new System.Drawing.Size(155, 38);
            this.btnGiseYatir.Tag = "success";
            this.btnGiseYatir.Text = "+ Gişeden Para Yatır";
            this.btnGiseYatir.Click += new System.EventHandler(this.btnGiseYatir_Click);

            this.btnGiseCek.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnGiseCek.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGiseCek.ForeColor = System.Drawing.Color.White;
            this.btnGiseCek.Location = new System.Drawing.Point(261, 116);
            this.btnGiseCek.Size = new System.Drawing.Size(145, 38);
            this.btnGiseCek.Tag = "danger";
            this.btnGiseCek.Text = "- Gişeden Para Çek";
            this.btnGiseCek.Click += new System.EventHandler(this.btnGiseCek_Click);

            // pnlIslemler
            this.pnlIslemler.Controls.Add(this.dgvIslemler);
            this.pnlIslemler.Controls.Add(this.lblIslemBaslik);
            this.pnlIslemler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIslemler.Visible = false;

            this.lblIslemBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblIslemBaslik.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblIslemBaslik.Size = new System.Drawing.Size(882, 36);
            this.lblIslemBaslik.Text = "Tüm Banka İşlem Hareketleri";
            this.dgvIslemler.Dock = System.Windows.Forms.DockStyle.Fill;

            this.pnlEmbedded.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlEmbedded.Visible = false;

            // FrmPersonelPanel
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1144, 661);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.MinimumSize = new System.Drawing.Size(980, 620);
            this.Name = "FrmPersonelPanel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TIB BANK - Banka Personeli Paneli";
            this.pnlSidebar.ResumeLayout(false);
            this.pnlSidebar.PerformLayout();
            this.pnlSideBottom.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlMusteriler.ResumeLayout(false);
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlGridWrap.ResumeLayout(false);
            this.pnlBottom.ResumeLayout(false);
            this.grpDurum.ResumeLayout(false);
            this.grpDurum.PerformLayout();
            this.grpGise.ResumeLayout(false);
            this.grpGise.PerformLayout();
            this.pnlIslemler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudGiseTutar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIslemler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
