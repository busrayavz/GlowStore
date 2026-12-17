namespace GlowStore
{
    partial class FrmUrunler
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
            this.btnTemizle = new GlowStore.RoundedButton();
            this.btnSil = new GlowStore.RoundedButton();
            this.btnGuncelle = new GlowStore.RoundedButton();
            this.btnEkle = new GlowStore.RoundedButton();
            this.nudKritik = new System.Windows.Forms.NumericUpDown();
            this.lblKritik = new System.Windows.Forms.Label();
            this.nudStok = new System.Windows.Forms.NumericUpDown();
            this.lblStok = new System.Windows.Forms.Label();
            this.nudFiyat = new System.Windows.Forms.NumericUpDown();
            this.lblFiyat = new System.Windows.Forms.Label();
            this.cmbTedarikci = new System.Windows.Forms.ComboBox();
            this.lblTedarikci = new System.Windows.Forms.Label();
            this.cmbKategori = new System.Windows.Forms.ComboBox();
            this.lblKategori = new System.Windows.Forms.Label();
            this.txtUrunAdi = new GlowStore.ModernTextBox();
            this.lblUrunAdi = new System.Windows.Forms.Label();
            this.txtBarkod = new GlowStore.ModernTextBox();
            this.lblBarkod = new System.Windows.Forms.Label();
            this.lblKartBaslik = new System.Windows.Forms.Label();
            this.pnlListe = new GlowStore.RoundedPanel();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();
            this.pnlArama = new System.Windows.Forms.Panel();
            this.btnTumunuGoster = new GlowStore.RoundedButton();
            this.btnAra = new GlowStore.RoundedButton();
            this.cmbKategoriFiltre = new System.Windows.Forms.ComboBox();
            this.txtAra = new GlowStore.ModernTextBox();
            this.lblListeBaslik = new System.Windows.Forms.Label();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKritik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFiyat)).BeginInit();
            this.pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            this.pnlArama.SuspendLayout();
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
            this.pnlForm.Controls.Add(this.nudKritik);
            this.pnlForm.Controls.Add(this.lblKritik);
            this.pnlForm.Controls.Add(this.nudStok);
            this.pnlForm.Controls.Add(this.lblStok);
            this.pnlForm.Controls.Add(this.nudFiyat);
            this.pnlForm.Controls.Add(this.lblFiyat);
            this.pnlForm.Controls.Add(this.cmbTedarikci);
            this.pnlForm.Controls.Add(this.lblTedarikci);
            this.pnlForm.Controls.Add(this.cmbKategori);
            this.pnlForm.Controls.Add(this.lblKategori);
            this.pnlForm.Controls.Add(this.txtUrunAdi);
            this.pnlForm.Controls.Add(this.lblUrunAdi);
            this.pnlForm.Controls.Add(this.txtBarkod);
            this.pnlForm.Controls.Add(this.lblBarkod);
            this.pnlForm.Controls.Add(this.lblKartBaslik);
            this.pnlForm.Location = new System.Drawing.Point(20, 18);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Size = new System.Drawing.Size(324, 654);
            this.pnlForm.TabIndex = 0;
            // 
            // lblKartBaslik
            // 
            this.lblKartBaslik.AutoSize = true;
            this.lblKartBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblKartBaslik.Location = new System.Drawing.Point(20, 18);
            this.lblKartBaslik.Name = "lblKartBaslik";
            this.lblKartBaslik.Size = new System.Drawing.Size(130, 22);
            this.lblKartBaslik.TabIndex = 0;
            this.lblKartBaslik.Text = "Ürün Bilgileri";
            // 
            // lblBarkod
            // 
            this.lblBarkod.AutoSize = true;
            this.lblBarkod.BackColor = System.Drawing.Color.Transparent;
            this.lblBarkod.Location = new System.Drawing.Point(20, 54);
            this.lblBarkod.Name = "lblBarkod";
            this.lblBarkod.Size = new System.Drawing.Size(60, 17);
            this.lblBarkod.TabIndex = 1;
            this.lblBarkod.Text = "Barkod:";
            // 
            // txtBarkod
            // 
            this.txtBarkod.Location = new System.Drawing.Point(20, 74);
            this.txtBarkod.MaxLength = 30;
            this.txtBarkod.Name = "txtBarkod";
            this.txtBarkod.PlaceholderText = "Örn: 869000100026";
            this.txtBarkod.Size = new System.Drawing.Size(284, 34);
            this.txtBarkod.TabIndex = 2;
            // 
            // lblUrunAdi
            // 
            this.lblUrunAdi.AutoSize = true;
            this.lblUrunAdi.BackColor = System.Drawing.Color.Transparent;
            this.lblUrunAdi.Location = new System.Drawing.Point(20, 118);
            this.lblUrunAdi.Name = "lblUrunAdi";
            this.lblUrunAdi.Size = new System.Drawing.Size(70, 17);
            this.lblUrunAdi.TabIndex = 3;
            this.lblUrunAdi.Text = "Ürün Adı:";
            // 
            // txtUrunAdi
            // 
            this.txtUrunAdi.Location = new System.Drawing.Point(20, 138);
            this.txtUrunAdi.MaxLength = 150;
            this.txtUrunAdi.Name = "txtUrunAdi";
            this.txtUrunAdi.PlaceholderText = "Ürün adını girin...";
            this.txtUrunAdi.Size = new System.Drawing.Size(284, 34);
            this.txtUrunAdi.TabIndex = 4;
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.BackColor = System.Drawing.Color.Transparent;
            this.lblKategori.Location = new System.Drawing.Point(20, 182);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(65, 17);
            this.lblKategori.TabIndex = 5;
            this.lblKategori.Text = "Kategori:";
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(20, 202);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(284, 24);
            this.cmbKategori.TabIndex = 6;
            // 
            // lblTedarikci
            // 
            this.lblTedarikci.AutoSize = true;
            this.lblTedarikci.BackColor = System.Drawing.Color.Transparent;
            this.lblTedarikci.Location = new System.Drawing.Point(20, 238);
            this.lblTedarikci.Name = "lblTedarikci";
            this.lblTedarikci.Size = new System.Drawing.Size(70, 17);
            this.lblTedarikci.TabIndex = 7;
            this.lblTedarikci.Text = "Tedarikçi:";
            // 
            // cmbTedarikci
            // 
            this.cmbTedarikci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTedarikci.FormattingEnabled = true;
            this.cmbTedarikci.Location = new System.Drawing.Point(20, 258);
            this.cmbTedarikci.Name = "cmbTedarikci";
            this.cmbTedarikci.Size = new System.Drawing.Size(284, 24);
            this.cmbTedarikci.TabIndex = 8;
            // 
            // lblFiyat
            // 
            this.lblFiyat.AutoSize = true;
            this.lblFiyat.BackColor = System.Drawing.Color.Transparent;
            this.lblFiyat.Location = new System.Drawing.Point(20, 294);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Size = new System.Drawing.Size(75, 17);
            this.lblFiyat.TabIndex = 9;
            this.lblFiyat.Text = "Fiyat (₺):";
            // 
            // nudFiyat
            // 
            this.nudFiyat.DecimalPlaces = 2;
            this.nudFiyat.Location = new System.Drawing.Point(20, 314);
            this.nudFiyat.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudFiyat.Name = "nudFiyat";
            this.nudFiyat.Size = new System.Drawing.Size(284, 24);
            this.nudFiyat.TabIndex = 10;
            this.nudFiyat.ThousandsSeparator = true;
            // 
            // lblStok
            // 
            this.lblStok.AutoSize = true;
            this.lblStok.BackColor = System.Drawing.Color.Transparent;
            this.lblStok.Location = new System.Drawing.Point(20, 350);
            this.lblStok.Name = "lblStok";
            this.lblStok.Size = new System.Drawing.Size(90, 17);
            this.lblStok.TabIndex = 11;
            this.lblStok.Text = "Stok Miktarı:";
            // 
            // nudStok
            // 
            this.nudStok.Location = new System.Drawing.Point(20, 370);
            this.nudStok.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudStok.Name = "nudStok";
            this.nudStok.Size = new System.Drawing.Size(136, 24);
            this.nudStok.TabIndex = 12;
            // 
            // lblKritik
            // 
            this.lblKritik.AutoSize = true;
            this.lblKritik.BackColor = System.Drawing.Color.Transparent;
            this.lblKritik.Location = new System.Drawing.Point(168, 350);
            this.lblKritik.Name = "lblKritik";
            this.lblKritik.Size = new System.Drawing.Size(110, 17);
            this.lblKritik.TabIndex = 13;
            this.lblKritik.Text = "Kritik Seviye:";
            // 
            // nudKritik
            // 
            this.nudKritik.Location = new System.Drawing.Point(168, 370);
            this.nudKritik.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudKritik.Name = "nudKritik";
            this.nudKritik.Size = new System.Drawing.Size(136, 24);
            this.nudKritik.TabIndex = 14;
            this.nudKritik.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(20, 418);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(136, 38);
            this.btnEkle.TabIndex = 15;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(168, 418);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(136, 38);
            this.btnGuncelle.TabIndex = 16;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(20, 468);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(136, 38);
            this.btnSil.TabIndex = 17;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new System.Drawing.Point(168, 468);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(136, 38);
            this.btnTemizle.TabIndex = 18;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // pnlListe
            // 
            this.pnlListe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlListe.Controls.Add(this.dgvUrunler);
            this.pnlListe.Controls.Add(this.pnlArama);
            this.pnlListe.Controls.Add(this.lblListeBaslik);
            this.pnlListe.Location = new System.Drawing.Point(362, 18);
            this.pnlListe.Name = "pnlListe";
            this.pnlListe.Padding = new System.Windows.Forms.Padding(18);
            this.pnlListe.Size = new System.Drawing.Size(668, 654);
            this.pnlListe.TabIndex = 1;
            // 
            // lblListeBaslik
            // 
            this.lblListeBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblListeBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblListeBaslik.Location = new System.Drawing.Point(18, 18);
            this.lblListeBaslik.Name = "lblListeBaslik";
            this.lblListeBaslik.Size = new System.Drawing.Size(632, 28);
            this.lblListeBaslik.TabIndex = 0;
            this.lblListeBaslik.Text = "Ürün Kataloğu (Kritik stoklar bordo tonda vurgulanır)";
            // 
            // pnlArama
            // 
            this.pnlArama.BackColor = System.Drawing.Color.Transparent;
            this.pnlArama.Controls.Add(this.btnTumunuGoster);
            this.pnlArama.Controls.Add(this.btnAra);
            this.pnlArama.Controls.Add(this.cmbKategoriFiltre);
            this.pnlArama.Controls.Add(this.txtAra);
            this.pnlArama.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlArama.Location = new System.Drawing.Point(18, 46);
            this.pnlArama.Name = "pnlArama";
            this.pnlArama.Size = new System.Drawing.Size(632, 50);
            this.pnlArama.TabIndex = 1;
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(0, 7);
            this.txtAra.Name = "txtAra";
            this.txtAra.PlaceholderText = "Barkod, ürün adı veya tedarikçi ara...";
            this.txtAra.ShowSearchIcon = true;
            this.txtAra.Size = new System.Drawing.Size(250, 34);
            this.txtAra.TabIndex = 0;
            // 
            // cmbKategoriFiltre
            // 
            this.cmbKategoriFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategoriFiltre.FormattingEnabled = true;
            this.cmbKategoriFiltre.Location = new System.Drawing.Point(260, 12);
            this.cmbKategoriFiltre.Name = "cmbKategoriFiltre";
            this.cmbKategoriFiltre.Size = new System.Drawing.Size(170, 24);
            this.cmbKategoriFiltre.TabIndex = 1;
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(440, 7);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(92, 34);
            this.btnAra.TabIndex = 2;
            this.btnAra.Text = "Filtrele";
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // btnTumunuGoster
            // 
            this.btnTumunuGoster.Location = new System.Drawing.Point(540, 7);
            this.btnTumunuGoster.Name = "btnTumunuGoster";
            this.btnTumunuGoster.Size = new System.Drawing.Size(90, 34);
            this.btnTumunuGoster.TabIndex = 3;
            this.btnTumunuGoster.Text = "Tümü";
            this.btnTumunuGoster.Click += new System.EventHandler(this.btnTumunuGoster_Click);
            // 
            // dgvUrunler
            // 
            this.dgvUrunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUrunler.Location = new System.Drawing.Point(18, 96);
            this.dgvUrunler.Name = "dgvUrunler";
            this.dgvUrunler.Size = new System.Drawing.Size(632, 540);
            this.dgvUrunler.TabIndex = 2;
            this.dgvUrunler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUrunler_CellClick);
            // 
            // FrmUrunler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1050, 692);
            this.Controls.Add(this.pnlListe);
            this.Controls.Add(this.pnlForm);
            this.Name = "FrmUrunler";
            this.Text = "Ürün Yönetimi";
            this.Load += new System.EventHandler(this.FrmUrunler_Load);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKritik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFiyat)).EndInit();
            this.pnlListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            this.pnlArama.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private GlowStore.RoundedPanel pnlForm;
        private System.Windows.Forms.Label lblKartBaslik;
        private System.Windows.Forms.Label lblBarkod;
        private GlowStore.ModernTextBox txtBarkod;
        private System.Windows.Forms.Label lblUrunAdi;
        private GlowStore.ModernTextBox txtUrunAdi;
        private System.Windows.Forms.Label lblKategori;
        private System.Windows.Forms.ComboBox cmbKategori;
        private System.Windows.Forms.Label lblTedarikci;
        private System.Windows.Forms.ComboBox cmbTedarikci;
        private System.Windows.Forms.Label lblFiyat;
        private System.Windows.Forms.NumericUpDown nudFiyat;
        private System.Windows.Forms.Label lblStok;
        private System.Windows.Forms.NumericUpDown nudStok;
        private System.Windows.Forms.Label lblKritik;
        private System.Windows.Forms.NumericUpDown nudKritik;
        private GlowStore.RoundedButton btnEkle;
        private GlowStore.RoundedButton btnGuncelle;
        private GlowStore.RoundedButton btnSil;
        private GlowStore.RoundedButton btnTemizle;
        private GlowStore.RoundedPanel pnlListe;
        private System.Windows.Forms.Label lblListeBaslik;
        private System.Windows.Forms.Panel pnlArama;
        private GlowStore.ModernTextBox txtAra;
        private System.Windows.Forms.ComboBox cmbKategoriFiltre;
        private GlowStore.RoundedButton btnAra;
        private GlowStore.RoundedButton btnTumunuGoster;
        private System.Windows.Forms.DataGridView dgvUrunler;
    }
}
