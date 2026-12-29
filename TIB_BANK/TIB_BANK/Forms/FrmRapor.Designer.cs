namespace TIB_BANK.Forms
{
    partial class FrmRapor
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Button btnGeri;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblOzet;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.Label lblBas;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblBit;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private System.Windows.Forms.Button btnFiltrele;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.DataGridView dgvIslemler;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnGeri = new System.Windows.Forms.Button();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblOzet = new System.Windows.Forms.Label();
            this.lblTur = new System.Windows.Forms.Label();
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.lblBas = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblBit = new System.Windows.Forms.Label();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.btnFiltrele = new System.Windows.Forms.Button();
            this.btnPdf = new System.Windows.Forms.Button();
            this.dgvIslemler = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIslemler)).BeginInit();
            this.SuspendLayout();

            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlHeader.Controls.Add(this.lblBrand);
            this.pnlHeader.Controls.Add(this.btnGeri);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(904, 62);
            this.pnlHeader.Tag = "header";

            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.lblBrand.Location = new System.Drawing.Point(20, 18);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Tag = "gold";
            this.lblBrand.Text = "TIB BANK  |  Hesap Özeti ve Rapor";

            this.btnGeri.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnGeri.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnGeri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeri.Location = new System.Drawing.Point(778, 14);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(110, 34);
            this.btnGeri.Tag = "gold";
            this.btnGeri.Text = "← Geri Dön";
            this.btnGeri.UseVisualStyleBackColor = false;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);

            this.pnlTop.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTop.Controls.Add(this.lblOzet);
            this.pnlTop.Controls.Add(this.lblTur);
            this.pnlTop.Controls.Add(this.cmbTur);
            this.pnlTop.Controls.Add(this.lblBas);
            this.pnlTop.Controls.Add(this.dtpBaslangic);
            this.pnlTop.Controls.Add(this.lblBit);
            this.pnlTop.Controls.Add(this.dtpBitis);
            this.pnlTop.Controls.Add(this.btnFiltrele);
            this.pnlTop.Controls.Add(this.btnPdf);
            this.pnlTop.Location = new System.Drawing.Point(16, 74);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(872, 118);
            this.pnlTop.Tag = "card";

            this.lblOzet.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblOzet.Location = new System.Drawing.Point(14, 12);
            this.lblOzet.Name = "lblOzet";
            this.lblOzet.Size = new System.Drawing.Size(840, 48);
            this.lblOzet.Text = "Hesap Özeti Bilgileri";

            this.lblTur.AutoSize = true;
            this.lblTur.Location = new System.Drawing.Point(14, 74);
            this.lblTur.Name = "lblTur";
            this.lblTur.Text = "İşlem Türü:";

            this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTur.Location = new System.Drawing.Point(92, 70);
            this.cmbTur.Name = "cmbTur";
            this.cmbTur.Size = new System.Drawing.Size(145, 24);

            this.lblBas.AutoSize = true;
            this.lblBas.Location = new System.Drawing.Point(252, 74);
            this.lblBas.Name = "lblBas";
            this.lblBas.Text = "Başlangıç:";

            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(324, 70);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(125, 24);

            this.lblBit.AutoSize = true;
            this.lblBit.Location = new System.Drawing.Point(462, 74);
            this.lblBit.Name = "lblBit";
            this.lblBit.Text = "Bitiş:";

            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(504, 70);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(125, 24);

            this.btnFiltrele.BackColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.btnFiltrele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltrele.ForeColor = System.Drawing.Color.White;
            this.btnFiltrele.Location = new System.Drawing.Point(644, 68);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new System.Drawing.Size(92, 32);
            this.btnFiltrele.Tag = "primary";
            this.btnFiltrele.Text = "Filtrele";
            this.btnFiltrele.UseVisualStyleBackColor = false;
            this.btnFiltrele.Click += new System.EventHandler(this.btnFiltrele_Click);

            this.btnPdf.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPdf.ForeColor = System.Drawing.Color.White;
            this.btnPdf.Location = new System.Drawing.Point(744, 68);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(112, 32);
            this.btnPdf.Tag = "danger";
            this.btnPdf.Text = "PDF Kaydet";
            this.btnPdf.UseVisualStyleBackColor = false;
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);

            this.dgvIslemler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.dgvIslemler.Location = new System.Drawing.Point(16, 204);
            this.dgvIslemler.Name = "dgvIslemler";
            this.dgvIslemler.Size = new System.Drawing.Size(872, 360);

            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(904, 581);
            this.Controls.Add(this.dgvIslemler);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "FrmRapor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "TIB BANK - Hesap Özeti ve Rapor";
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvIslemler)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
