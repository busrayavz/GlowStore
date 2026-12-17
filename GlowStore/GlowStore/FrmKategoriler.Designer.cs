namespace GlowStore
{
    partial class FrmKategoriler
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

        private void InitializeComponent()
        {
            this.pnlForm = new GlowStore.RoundedPanel();
            this.lblKartBaslik = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtKategoriAdi = new GlowStore.ModernTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAciklama = new GlowStore.ModernTextBox();
            this.btnEkle = new GlowStore.RoundedButton();
            this.btnGuncelle = new GlowStore.RoundedButton();
            this.btnSil = new GlowStore.RoundedButton();
            this.btnTemizle = new GlowStore.RoundedButton();
            this.pnlListe = new GlowStore.RoundedPanel();
            this.lblListeBaslik = new System.Windows.Forms.Label();
            this.dgvKategoriler = new System.Windows.Forms.DataGridView();
            this.pnlForm.SuspendLayout();
            this.pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriler)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlForm
            // 
            this.pnlForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlForm.Controls.Add(this.btnTemizle);
            this.pnlForm.Controls.Add(this.btnSil);
            this.pnlForm.Controls.Add(this.btnGuncelle);
            this.pnlForm.Controls.Add(this.btnEkle);
            this.pnlForm.Controls.Add(this.txtAciklama);
            this.pnlForm.Controls.Add(this.label2);
            this.pnlForm.Controls.Add(this.txtKategoriAdi);
            this.pnlForm.Controls.Add(this.label1);
            this.pnlForm.Controls.Add(this.lblKartBaslik);
            this.pnlForm.Location = new System.Drawing.Point(20, 18);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(316, 654);
            this.pnlForm.TabIndex = 0;
            // 
            // lblKartBaslik
            // 
            this.lblKartBaslik.AutoSize = true;
            this.lblKartBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblKartBaslik.Location = new System.Drawing.Point(20, 20);
            this.lblKartBaslik.Name = "lblKartBaslik";
            this.lblKartBaslik.Size = new System.Drawing.Size(145, 22);
            this.lblKartBaslik.TabIndex = 0;
            this.lblKartBaslik.Text = "Kategori Bilgileri";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Location = new System.Drawing.Point(20, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Kategori Adı:";
            // 
            // txtKategoriAdi
            // 
            this.txtKategoriAdi.Location = new System.Drawing.Point(20, 84);
            this.txtKategoriAdi.MaxLength = 50;
            this.txtKategoriAdi.Name = "txtKategoriAdi";
            this.txtKategoriAdi.PlaceholderText = "Örn: Cilt Bakımı";
            this.txtKategoriAdi.Size = new System.Drawing.Size(276, 36);
            this.txtKategoriAdi.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(20, 134);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Açıklama:";
            // 
            // txtAciklama
            // 
            this.txtAciklama.Location = new System.Drawing.Point(20, 156);
            this.txtAciklama.MaxLength = 200;
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(276, 92);
            this.txtAciklama.TabIndex = 4;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(20, 268);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(132, 38);
            this.btnEkle.TabIndex = 5;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(164, 268);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(132, 38);
            this.btnGuncelle.TabIndex = 6;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(20, 318);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(132, 38);
            this.btnSil.TabIndex = 7;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new System.Drawing.Point(164, 318);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(132, 38);
            this.btnTemizle.TabIndex = 8;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // pnlListe
            // 
            this.pnlListe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlListe.Controls.Add(this.dgvKategoriler);
            this.pnlListe.Controls.Add(this.lblListeBaslik);
            this.pnlListe.Location = new System.Drawing.Point(354, 18);
            this.pnlListe.Name = "pnlListe";
            this.pnlListe.Padding = new System.Windows.Forms.Padding(18);
            this.pnlListe.Size = new System.Drawing.Size(676, 654);
            this.pnlListe.TabIndex = 1;
            // 
            // lblListeBaslik
            // 
            this.lblListeBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblListeBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblListeBaslik.Location = new System.Drawing.Point(18, 18);
            this.lblListeBaslik.Name = "lblListeBaslik";
            this.lblListeBaslik.Size = new System.Drawing.Size(640, 32);
            this.lblListeBaslik.TabIndex = 0;
            this.lblListeBaslik.Text = "Kayıtlı Kategoriler";
            // 
            // dgvKategoriler
            // 
            this.dgvKategoriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKategoriler.Location = new System.Drawing.Point(18, 50);
            this.dgvKategoriler.Name = "dgvKategoriler";
            this.dgvKategoriler.Size = new System.Drawing.Size(640, 586);
            this.dgvKategoriler.TabIndex = 1;
            this.dgvKategoriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKategoriler_CellClick);
            // 
            // FrmKategoriler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1050, 692);
            this.Controls.Add(this.pnlListe);
            this.Controls.Add(this.pnlForm);
            this.Name = "FrmKategoriler";
            this.Text = "Kategori Yönetimi";
            this.Load += new System.EventHandler(this.FrmKategoriler_Load);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.pnlListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKategoriler)).EndInit();
            this.ResumeLayout(false);
        }

        private GlowStore.RoundedPanel pnlForm;
        private GlowStore.RoundedPanel pnlListe;
        private System.Windows.Forms.Label lblKartBaslik;
        private System.Windows.Forms.Label lblListeBaslik;
        private System.Windows.Forms.DataGridView dgvKategoriler;
        private System.Windows.Forms.Label label1;
        private GlowStore.ModernTextBox txtKategoriAdi;
        private System.Windows.Forms.Label label2;
        private GlowStore.ModernTextBox txtAciklama;
        private GlowStore.RoundedButton btnEkle;
        private GlowStore.RoundedButton btnGuncelle;
        private GlowStore.RoundedButton btnSil;
        private GlowStore.RoundedButton btnTemizle;
    }
}
