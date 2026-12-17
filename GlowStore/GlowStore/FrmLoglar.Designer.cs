namespace GlowStore
{
    partial class FrmLoglar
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
            this.pnlFiltre = new GlowStore.RoundedPanel();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.btnYenile = new GlowStore.RoundedButton();
            this.btnAra = new GlowStore.RoundedButton();
            this.txtAra = new GlowStore.ModernTextBox();
            this.cmbIslemTuru = new System.Windows.Forms.ComboBox();
            this.lblTur = new System.Windows.Forms.Label();
            this.lblAltBaslik = new System.Windows.Forms.Label();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.pnlListe = new GlowStore.RoundedPanel();
            this.dgvLoglar = new System.Windows.Forms.DataGridView();
            this.pnlFiltre.SuspendLayout();
            this.pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoglar)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlFiltre
            // 
            this.pnlFiltre.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlFiltre.Controls.Add(this.lblKayitSayisi);
            this.pnlFiltre.Controls.Add(this.btnYenile);
            this.pnlFiltre.Controls.Add(this.btnAra);
            this.pnlFiltre.Controls.Add(this.txtAra);
            this.pnlFiltre.Controls.Add(this.cmbIslemTuru);
            this.pnlFiltre.Controls.Add(this.lblTur);
            this.pnlFiltre.Controls.Add(this.lblAltBaslik);
            this.pnlFiltre.Controls.Add(this.lblBaslik);
            this.pnlFiltre.Location = new System.Drawing.Point(20, 18);
            this.pnlFiltre.Name = "pnlFiltre";
            this.pnlFiltre.Size = new System.Drawing.Size(1010, 114);
            this.pnlFiltre.TabIndex = 0;
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBaslik.Location = new System.Drawing.Point(20, 14);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(260, 22);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Sistem İşlem ve Denetim Logları";
            // 
            // lblAltBaslik
            // 
            this.lblAltBaslik.AutoSize = true;
            this.lblAltBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAltBaslik.Location = new System.Drawing.Point(20, 38);
            this.lblAltBaslik.Name = "lblAltBaslik";
            this.lblAltBaslik.Size = new System.Drawing.Size(480, 18);
            this.lblAltBaslik.TabIndex = 1;
            this.lblAltBaslik.Text = "Ürün, sipariş ve kritik stok hareketleri SQL Trigger ve Stored Procedure'ler ile otomatik kaydedilir.";
            // 
            // lblTur
            // 
            this.lblTur.AutoSize = true;
            this.lblTur.BackColor = System.Drawing.Color.Transparent;
            this.lblTur.Location = new System.Drawing.Point(20, 72);
            this.lblTur.Name = "lblTur";
            this.lblTur.Size = new System.Drawing.Size(78, 17);
            this.lblTur.TabIndex = 2;
            this.lblTur.Text = "İşlem Türü:";
            // 
            // cmbIslemTuru
            // 
            this.cmbIslemTuru.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIslemTuru.FormattingEnabled = true;
            this.cmbIslemTuru.Items.AddRange(new object[] {
            "Tümü",
            "Ekleme",
            "Güncelleme",
            "Silme",
            "Satış",
            "Kritik Stok"});
            this.cmbIslemTuru.Location = new System.Drawing.Point(104, 69);
            this.cmbIslemTuru.Name = "cmbIslemTuru";
            this.cmbIslemTuru.Size = new System.Drawing.Size(156, 24);
            this.cmbIslemTuru.TabIndex = 3;
            this.cmbIslemTuru.SelectedIndexChanged += new System.EventHandler(this.cmbIslemTuru_SelectedIndexChanged);
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(276, 64);
            this.txtAra.Name = "txtAra";
            this.txtAra.PlaceholderText = "Açıklama, tablo veya kullanıcı ara...";
            this.txtAra.ShowSearchIcon = true;
            this.txtAra.Size = new System.Drawing.Size(330, 34);
            this.txtAra.TabIndex = 4;
            this.txtAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAra_KeyDown);
            // 
            // btnAra
            // 
            this.btnAra.BorderRadius = 9;
            this.btnAra.Location = new System.Drawing.Point(618, 64);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(96, 34);
            this.btnAra.TabIndex = 5;
            this.btnAra.Text = "Filtrele";
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // lblKayitSayisi
            // 
            this.lblKayitSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKayitSayisi.AutoSize = true;
            this.lblKayitSayisi.BackColor = System.Drawing.Color.Transparent;
            this.lblKayitSayisi.Location = new System.Drawing.Point(744, 72);
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.Size = new System.Drawing.Size(95, 17);
            this.lblKayitSayisi.TabIndex = 6;
            this.lblKayitSayisi.Text = "0 kayıt listelendi";
            // 
            // btnYenile
            // 
            this.btnYenile.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnYenile.BorderRadius = 9;
            this.btnYenile.Location = new System.Drawing.Point(856, 63);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(134, 36);
            this.btnYenile.TabIndex = 7;
            this.btnYenile.Text = "Listeyi Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // pnlListe
            // 
            this.pnlListe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlListe.Controls.Add(this.dgvLoglar);
            this.pnlListe.Location = new System.Drawing.Point(20, 146);
            this.pnlListe.Name = "pnlListe";
            this.pnlListe.Padding = new System.Windows.Forms.Padding(18);
            this.pnlListe.Size = new System.Drawing.Size(1010, 526);
            this.pnlListe.TabIndex = 1;
            // 
            // dgvLoglar
            // 
            this.dgvLoglar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLoglar.Location = new System.Drawing.Point(18, 18);
            this.dgvLoglar.Name = "dgvLoglar";
            this.dgvLoglar.Size = new System.Drawing.Size(974, 490);
            this.dgvLoglar.TabIndex = 0;
            // 
            // FrmLoglar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1050, 692);
            this.Controls.Add(this.pnlListe);
            this.Controls.Add(this.pnlFiltre);
            this.Name = "FrmLoglar";
            this.Text = "İşlem Logları";
            this.Load += new System.EventHandler(this.FrmLoglar_Load);
            this.pnlFiltre.ResumeLayout(false);
            this.pnlFiltre.PerformLayout();
            this.pnlListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLoglar)).EndInit();
            this.ResumeLayout(false);
        }

        private GlowStore.RoundedPanel pnlFiltre;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblAltBaslik;
        private System.Windows.Forms.Label lblTur;
        private System.Windows.Forms.ComboBox cmbIslemTuru;
        private GlowStore.ModernTextBox txtAra;
        private GlowStore.RoundedButton btnAra;
        private System.Windows.Forms.Label lblKayitSayisi;
        private GlowStore.RoundedButton btnYenile;
        private GlowStore.RoundedPanel pnlListe;
        private System.Windows.Forms.DataGridView dgvLoglar;
    }
}
