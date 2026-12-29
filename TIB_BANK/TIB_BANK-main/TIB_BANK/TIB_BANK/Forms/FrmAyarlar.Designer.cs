namespace TIB_BANK.Forms
{
    partial class FrmAyarlar
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlCard;
        private System.Windows.Forms.Label lblTema;
        private System.Windows.Forms.RadioButton rbAcik;
        private System.Windows.Forms.RadioButton rbKoyu;
        private System.Windows.Forms.Button btnGeri;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlCard = new System.Windows.Forms.Panel();
            this.lblTema = new System.Windows.Forms.Label();
            this.rbAcik = new System.Windows.Forms.RadioButton();
            this.rbKoyu = new System.Windows.Forms.RadioButton();
            this.btnGeri = new System.Windows.Forms.Button();
            this.pnlHeader.SuspendLayout();
            this.pnlCard.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 32, 68);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(414, 58);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Tag = "header";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(234, 179, 8);
            this.lblTitle.Location = new System.Drawing.Point(18, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(185, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Tag = "gold";
            this.lblTitle.Text = "TIB BANK  |  Ayarlar";

            // pnlCard
            this.pnlCard.BackColor = System.Drawing.Color.White;
            this.pnlCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCard.Controls.Add(this.lblTema);
            this.pnlCard.Controls.Add(this.rbAcik);
            this.pnlCard.Controls.Add(this.rbKoyu);
            this.pnlCard.Location = new System.Drawing.Point(22, 76);
            this.pnlCard.Name = "pnlCard";
            this.pnlCard.Size = new System.Drawing.Size(370, 128);
            this.pnlCard.TabIndex = 1;
            this.pnlCard.Tag = "card";

            // lblTema
            this.lblTema.AutoSize = true;
            this.lblTema.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTema.Location = new System.Drawing.Point(16, 14);
            this.lblTema.Name = "lblTema";
            this.lblTema.Size = new System.Drawing.Size(172, 19);
            this.lblTema.TabIndex = 0;
            this.lblTema.Text = "Görünüm / Tema Seçimi";

            // rbAcik
            this.rbAcik.AutoSize = true;
            this.rbAcik.Checked = true;
            this.rbAcik.Location = new System.Drawing.Point(22, 50);
            this.rbAcik.Name = "rbAcik";
            this.rbAcik.Size = new System.Drawing.Size(154, 23);
            this.rbAcik.TabIndex = 1;
            this.rbAcik.TabStop = true;
            this.rbAcik.Text = "☀  Açık (Beyaz) Tema";
            this.rbAcik.CheckedChanged += new System.EventHandler(this.rbAcik_CheckedChanged);

            // rbKoyu
            this.rbKoyu.AutoSize = true;
            this.rbKoyu.Location = new System.Drawing.Point(22, 84);
            this.rbKoyu.Name = "rbKoyu";
            this.rbKoyu.Size = new System.Drawing.Size(152, 23);
            this.rbKoyu.TabIndex = 2;
            this.rbKoyu.Text = "☾  Koyu (Siyah) Tema";
            this.rbKoyu.CheckedChanged += new System.EventHandler(this.rbKoyu_CheckedChanged);

            // btnGeri
            this.btnGeri.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.ForeColor = System.Drawing.Color.White;
            this.btnGeri.Location = new System.Drawing.Point(262, 216);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(130, 38);
            this.btnGeri.TabIndex = 2;
            this.btnGeri.Tag = "primary";
            this.btnGeri.Text = "← Geri Dön";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);

            // FrmAyarlar
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(414, 266);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.pnlCard);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmAyarlar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "TIB BANK - Ayarlar";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlCard.ResumeLayout(false);
            this.pnlCard.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
