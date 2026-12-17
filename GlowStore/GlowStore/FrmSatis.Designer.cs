namespace GlowStore
{
    partial class FrmSatis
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
            this.pnlSol = new System.Windows.Forms.Panel();
            this.pnlDetayIslem = new GlowStore.RoundedPanel();
            this.btnKalemSil = new GlowStore.RoundedButton();
            this.btnKalemGuncelle = new GlowStore.RoundedButton();
            this.btnKalemEkle = new GlowStore.RoundedButton();
            this.nudAdet = new System.Windows.Forms.NumericUpDown();
            this.lblAdet = new System.Windows.Forms.Label();
            this.cmbUrun = new System.Windows.Forms.ComboBox();
            this.lblUrun = new System.Windows.Forms.Label();
            this.lblToplamTutar = new System.Windows.Forms.Label();
            this.lblAktifFis = new System.Windows.Forms.Label();
            this.lblDetayBaslik = new System.Windows.Forms.Label();
            this.pnlSatisBaslik = new GlowStore.RoundedPanel();
            this.btnSatisSil = new GlowStore.RoundedButton();
            this.btnSatisGuncelle = new GlowStore.RoundedButton();
            this.btnYeniSatis = new GlowStore.RoundedButton();
            this.dtpSatisTarihi = new System.Windows.Forms.DateTimePicker();
            this.lblTarih = new System.Windows.Forms.Label();
            this.cmbMusteri = new System.Windows.Forms.ComboBox();
            this.lblMusteri = new System.Windows.Forms.Label();
            this.lblSatisKartBaslik = new System.Windows.Forms.Label();
            this.pnlSag = new System.Windows.Forms.Panel();
            this.pnlDetaylarListe = new GlowStore.RoundedPanel();
            this.dgvSatisDetaylari = new System.Windows.Forms.DataGridView();
            this.lblDetayListeBaslik = new System.Windows.Forms.Label();
            this.pnlSatislarListe = new GlowStore.RoundedPanel();
            this.dgvSatislar = new System.Windows.Forms.DataGridView();
            this.pnlFiltre = new System.Windows.Forms.Panel();
            this.btnTumu = new GlowStore.RoundedButton();
            this.btnFiltrele = new GlowStore.RoundedButton();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.lblTire = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblSatisListeBaslik = new System.Windows.Forms.Label();
            this.pnlSol.SuspendLayout();
            this.pnlDetayIslem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).BeginInit();
            this.pnlSatisBaslik.SuspendLayout();
            this.pnlSag.SuspendLayout();
            this.pnlDetaylarListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisDetaylari)).BeginInit();
            this.pnlSatislarListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).BeginInit();
            this.pnlFiltre.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSol
            // 
            this.pnlSol.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlSol.BackColor = System.Drawing.Color.Transparent;
            this.pnlSol.Controls.Add(this.pnlDetayIslem);
            this.pnlSol.Controls.Add(this.pnlSatisBaslik);
            this.pnlSol.Location = new System.Drawing.Point(20, 18);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Size = new System.Drawing.Size(348, 654);
            this.pnlSol.TabIndex = 0;
            // 
            // pnlSatisBaslik
            // 
            this.pnlSatisBaslik.Controls.Add(this.btnSatisSil);
            this.pnlSatisBaslik.Controls.Add(this.btnSatisGuncelle);
            this.pnlSatisBaslik.Controls.Add(this.btnYeniSatis);
            this.pnlSatisBaslik.Controls.Add(this.dtpSatisTarihi);
            this.pnlSatisBaslik.Controls.Add(this.lblTarih);
            this.pnlSatisBaslik.Controls.Add(this.cmbMusteri);
            this.pnlSatisBaslik.Controls.Add(this.lblMusteri);
            this.pnlSatisBaslik.Controls.Add(this.lblSatisKartBaslik);
            this.pnlSatisBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSatisBaslik.Location = new System.Drawing.Point(0, 0);
            this.pnlSatisBaslik.Name = "pnlSatisBaslik";
            this.pnlSatisBaslik.Size = new System.Drawing.Size(348, 250);
            this.pnlSatisBaslik.TabIndex = 0;
            // 
            // lblSatisKartBaslik
            // 
            this.lblSatisKartBaslik.AutoSize = true;
            this.lblSatisKartBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblSatisKartBaslik.Location = new System.Drawing.Point(18, 16);
            this.lblSatisKartBaslik.Name = "lblSatisKartBaslik";
            this.lblSatisKartBaslik.Size = new System.Drawing.Size(145, 22);
            this.lblSatisKartBaslik.TabIndex = 0;
            this.lblSatisKartBaslik.Text = "1. Sipariş Fişi İşlemleri";
            // 
            // lblMusteri
            // 
            this.lblMusteri.AutoSize = true;
            this.lblMusteri.BackColor = System.Drawing.Color.Transparent;
            this.lblMusteri.Location = new System.Drawing.Point(18, 50);
            this.lblMusteri.Name = "lblMusteri";
            this.lblMusteri.Size = new System.Drawing.Size(65, 17);
            this.lblMusteri.TabIndex = 1;
            this.lblMusteri.Text = "Müşteri:";
            // 
            // cmbMusteri
            // 
            this.cmbMusteri.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMusteri.FormattingEnabled = true;
            this.cmbMusteri.Location = new System.Drawing.Point(18, 70);
            this.cmbMusteri.Name = "cmbMusteri";
            this.cmbMusteri.Size = new System.Drawing.Size(312, 24);
            this.cmbMusteri.TabIndex = 2;
            // 
            // lblTarih
            // 
            this.lblTarih.AutoSize = true;
            this.lblTarih.BackColor = System.Drawing.Color.Transparent;
            this.lblTarih.Location = new System.Drawing.Point(18, 106);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(85, 17);
            this.lblTarih.TabIndex = 3;
            this.lblTarih.Text = "Sipariş Tarihi:";
            // 
            // dtpSatisTarihi
            // 
            this.dtpSatisTarihi.CustomFormat = "dd.MM.yyyy HH:mm";
            this.dtpSatisTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpSatisTarihi.Location = new System.Drawing.Point(18, 126);
            this.dtpSatisTarihi.Name = "dtpSatisTarihi";
            this.dtpSatisTarihi.Size = new System.Drawing.Size(312, 24);
            this.dtpSatisTarihi.TabIndex = 4;
            // 
            // btnYeniSatis
            // 
            this.btnYeniSatis.Location = new System.Drawing.Point(18, 162);
            this.btnYeniSatis.Name = "btnYeniSatis";
            this.btnYeniSatis.Size = new System.Drawing.Size(312, 36);
            this.btnYeniSatis.TabIndex = 5;
            this.btnYeniSatis.Text = "+ Yeni Sipariş Fişi Başlat";
            this.btnYeniSatis.Click += new System.EventHandler(this.btnYeniSatis_Click);
            // 
            // btnSatisGuncelle
            // 
            this.btnSatisGuncelle.Location = new System.Drawing.Point(18, 206);
            this.btnSatisGuncelle.Name = "btnSatisGuncelle";
            this.btnSatisGuncelle.Size = new System.Drawing.Size(150, 32);
            this.btnSatisGuncelle.TabIndex = 6;
            this.btnSatisGuncelle.Text = "Fişi Güncelle";
            this.btnSatisGuncelle.Click += new System.EventHandler(this.btnSatisGuncelle_Click);
            // 
            // btnSatisSil
            // 
            this.btnSatisSil.Location = new System.Drawing.Point(180, 206);
            this.btnSatisSil.Name = "btnSatisSil";
            this.btnSatisSil.Size = new System.Drawing.Size(150, 32);
            this.btnSatisSil.TabIndex = 7;
            this.btnSatisSil.Text = "Fişi Sil";
            this.btnSatisSil.Click += new System.EventHandler(this.btnSatisSil_Click);
            // 
            // pnlDetayIslem
            // 
            this.pnlDetayIslem.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDetayIslem.Controls.Add(this.btnKalemSil);
            this.pnlDetayIslem.Controls.Add(this.btnKalemGuncelle);
            this.pnlDetayIslem.Controls.Add(this.btnKalemEkle);
            this.pnlDetayIslem.Controls.Add(this.nudAdet);
            this.pnlDetayIslem.Controls.Add(this.lblAdet);
            this.pnlDetayIslem.Controls.Add(this.cmbUrun);
            this.pnlDetayIslem.Controls.Add(this.lblUrun);
            this.pnlDetayIslem.Controls.Add(this.lblToplamTutar);
            this.pnlDetayIslem.Controls.Add(this.lblAktifFis);
            this.pnlDetayIslem.Controls.Add(this.lblDetayBaslik);
            this.pnlDetayIslem.Location = new System.Drawing.Point(0, 264);
            this.pnlDetayIslem.Name = "pnlDetayIslem";
            this.pnlDetayIslem.Size = new System.Drawing.Size(348, 390);
            this.pnlDetayIslem.TabIndex = 1;
            // 
            // lblDetayBaslik
            // 
            this.lblDetayBaslik.AutoSize = true;
            this.lblDetayBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblDetayBaslik.Location = new System.Drawing.Point(18, 16);
            this.lblDetayBaslik.Name = "lblDetayBaslik";
            this.lblDetayBaslik.Size = new System.Drawing.Size(160, 22);
            this.lblDetayBaslik.TabIndex = 0;
            this.lblDetayBaslik.Text = "2. Sepet / Ürün Kalemleri";
            // 
            // lblAktifFis
            // 
            this.lblAktifFis.AutoSize = true;
            this.lblAktifFis.BackColor = System.Drawing.Color.Transparent;
            this.lblAktifFis.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblAktifFis.Location = new System.Drawing.Point(18, 48);
            this.lblAktifFis.Name = "lblAktifFis";
            this.lblAktifFis.Size = new System.Drawing.Size(170, 20);
            this.lblAktifFis.TabIndex = 1;
            this.lblAktifFis.Text = "Seçili Fiş: Henüz seçilmedi";
            // 
            // lblToplamTutar
            // 
            this.lblToplamTutar.AutoSize = true;
            this.lblToplamTutar.BackColor = System.Drawing.Color.Transparent;
            this.lblToplamTutar.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold);
            this.lblToplamTutar.Location = new System.Drawing.Point(18, 72);
            this.lblToplamTutar.Name = "lblToplamTutar";
            this.lblToplamTutar.Size = new System.Drawing.Size(180, 28);
            this.lblToplamTutar.TabIndex = 2;
            this.lblToplamTutar.Text = "Toplam: 0,00 ₺";
            // 
            // lblUrun
            // 
            this.lblUrun.AutoSize = true;
            this.lblUrun.BackColor = System.Drawing.Color.Transparent;
            this.lblUrun.Location = new System.Drawing.Point(18, 114);
            this.lblUrun.Name = "lblUrun";
            this.lblUrun.Size = new System.Drawing.Size(80, 17);
            this.lblUrun.TabIndex = 3;
            this.lblUrun.Text = "Ürün Seçimi:";
            // 
            // cmbUrun
            // 
            this.cmbUrun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrun.FormattingEnabled = true;
            this.cmbUrun.Location = new System.Drawing.Point(18, 134);
            this.cmbUrun.Name = "cmbUrun";
            this.cmbUrun.Size = new System.Drawing.Size(312, 24);
            this.cmbUrun.TabIndex = 4;
            // 
            // lblAdet
            // 
            this.lblAdet.AutoSize = true;
            this.lblAdet.BackColor = System.Drawing.Color.Transparent;
            this.lblAdet.Location = new System.Drawing.Point(18, 170);
            this.lblAdet.Name = "lblAdet";
            this.lblAdet.Size = new System.Drawing.Size(45, 17);
            this.lblAdet.TabIndex = 5;
            this.lblAdet.Text = "Adet:";
            // 
            // nudAdet
            // 
            this.nudAdet.Location = new System.Drawing.Point(18, 190);
            this.nudAdet.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudAdet.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudAdet.Name = "nudAdet";
            this.nudAdet.Size = new System.Drawing.Size(312, 24);
            this.nudAdet.TabIndex = 6;
            this.nudAdet.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnKalemEkle
            // 
            this.btnKalemEkle.Location = new System.Drawing.Point(18, 232);
            this.btnKalemEkle.Name = "btnKalemEkle";
            this.btnKalemEkle.Size = new System.Drawing.Size(312, 38);
            this.btnKalemEkle.TabIndex = 7;
            this.btnKalemEkle.Text = "Siparişe Ürün Ekle";
            this.btnKalemEkle.Click += new System.EventHandler(this.btnKalemEkle_Click);
            // 
            // btnKalemGuncelle
            // 
            this.btnKalemGuncelle.Location = new System.Drawing.Point(18, 280);
            this.btnKalemGuncelle.Name = "btnKalemGuncelle";
            this.btnKalemGuncelle.Size = new System.Drawing.Size(150, 34);
            this.btnKalemGuncelle.TabIndex = 8;
            this.btnKalemGuncelle.Text = "Kalemi Güncelle";
            this.btnKalemGuncelle.Click += new System.EventHandler(this.btnKalemGuncelle_Click);
            // 
            // btnKalemSil
            // 
            this.btnKalemSil.Location = new System.Drawing.Point(180, 280);
            this.btnKalemSil.Name = "btnKalemSil";
            this.btnKalemSil.Size = new System.Drawing.Size(150, 34);
            this.btnKalemSil.TabIndex = 9;
            this.btnKalemSil.Text = "Kalemi Çıkar";
            this.btnKalemSil.Click += new System.EventHandler(this.btnKalemSil_Click);
            // 
            // pnlSag
            // 
            this.pnlSag.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSag.BackColor = System.Drawing.Color.Transparent;
            this.pnlSag.Controls.Add(this.pnlDetaylarListe);
            this.pnlSag.Controls.Add(this.pnlSatislarListe);
            this.pnlSag.Location = new System.Drawing.Point(384, 18);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Size = new System.Drawing.Size(646, 654);
            this.pnlSag.TabIndex = 1;
            // 
            // pnlSatislarListe
            // 
            this.pnlSatislarListe.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSatislarListe.Controls.Add(this.dgvSatislar);
            this.pnlSatislarListe.Controls.Add(this.pnlFiltre);
            this.pnlSatislarListe.Controls.Add(this.lblSatisListeBaslik);
            this.pnlSatislarListe.Location = new System.Drawing.Point(0, 0);
            this.pnlSatislarListe.Name = "pnlSatislarListe";
            this.pnlSatislarListe.Padding = new System.Windows.Forms.Padding(16);
            this.pnlSatislarListe.Size = new System.Drawing.Size(646, 330);
            this.pnlSatislarListe.TabIndex = 0;
            // 
            // lblSatisListeBaslik
            // 
            this.lblSatisListeBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblSatisListeBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSatisListeBaslik.Location = new System.Drawing.Point(16, 16);
            this.lblSatisListeBaslik.Name = "lblSatisListeBaslik";
            this.lblSatisListeBaslik.Size = new System.Drawing.Size(614, 28);
            this.lblSatisListeBaslik.TabIndex = 0;
            this.lblSatisListeBaslik.Text = "Sipariş Fişleri (Detayını görmek için bir fişe tıklayın)";
            // 
            // pnlFiltre
            // 
            this.pnlFiltre.BackColor = System.Drawing.Color.Transparent;
            this.pnlFiltre.Controls.Add(this.btnTumu);
            this.pnlFiltre.Controls.Add(this.btnFiltrele);
            this.pnlFiltre.Controls.Add(this.dtpBitis);
            this.pnlFiltre.Controls.Add(this.lblTire);
            this.pnlFiltre.Controls.Add(this.dtpBaslangic);
            this.pnlFiltre.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltre.Location = new System.Drawing.Point(16, 44);
            this.pnlFiltre.Name = "pnlFiltre";
            this.pnlFiltre.Size = new System.Drawing.Size(614, 44);
            this.pnlFiltre.TabIndex = 1;
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(0, 8);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(118, 24);
            this.dtpBaslangic.TabIndex = 0;
            // 
            // lblTire
            // 
            this.lblTire.AutoSize = true;
            this.lblTire.BackColor = System.Drawing.Color.Transparent;
            this.lblTire.Location = new System.Drawing.Point(122, 11);
            this.lblTire.Name = "lblTire";
            this.lblTire.Size = new System.Drawing.Size(12, 17);
            this.lblTire.TabIndex = 1;
            this.lblTire.Text = "-";
            // 
            // dtpBitis
            // 
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(138, 8);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(118, 24);
            this.dtpBitis.TabIndex = 2;
            // 
            // btnFiltrele
            // 
            this.btnFiltrele.Location = new System.Drawing.Point(268, 5);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new System.Drawing.Size(116, 30);
            this.btnFiltrele.TabIndex = 3;
            this.btnFiltrele.Text = "Tarih Filtrele";
            this.btnFiltrele.Click += new System.EventHandler(this.btnFiltrele_Click);
            // 
            // btnTumu
            // 
            this.btnTumu.Location = new System.Drawing.Point(392, 5);
            this.btnTumu.Name = "btnTumu";
            this.btnTumu.Size = new System.Drawing.Size(84, 30);
            this.btnTumu.TabIndex = 4;
            this.btnTumu.Text = "Tümü";
            this.btnTumu.Click += new System.EventHandler(this.btnTumu_Click);
            // 
            // dgvSatislar
            // 
            this.dgvSatislar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSatislar.Location = new System.Drawing.Point(16, 88);
            this.dgvSatislar.Name = "dgvSatislar";
            this.dgvSatislar.Size = new System.Drawing.Size(614, 226);
            this.dgvSatislar.TabIndex = 2;
            this.dgvSatislar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSatislar_CellClick);
            // 
            // pnlDetaylarListe
            // 
            this.pnlDetaylarListe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDetaylarListe.Controls.Add(this.dgvSatisDetaylari);
            this.pnlDetaylarListe.Controls.Add(this.lblDetayListeBaslik);
            this.pnlDetaylarListe.Location = new System.Drawing.Point(0, 344);
            this.pnlDetaylarListe.Name = "pnlDetaylarListe";
            this.pnlDetaylarListe.Padding = new System.Windows.Forms.Padding(16);
            this.pnlDetaylarListe.Size = new System.Drawing.Size(646, 310);
            this.pnlDetaylarListe.TabIndex = 1;
            // 
            // lblDetayListeBaslik
            // 
            this.lblDetayListeBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblDetayListeBaslik.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDetayListeBaslik.Location = new System.Drawing.Point(16, 16);
            this.lblDetayListeBaslik.Name = "lblDetayListeBaslik";
            this.lblDetayListeBaslik.Size = new System.Drawing.Size(614, 28);
            this.lblDetayListeBaslik.TabIndex = 0;
            this.lblDetayListeBaslik.Text = "Seçili Siparişin Ürün Kalemleri";
            // 
            // dgvSatisDetaylari
            // 
            this.dgvSatisDetaylari.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvSatisDetaylari.Location = new System.Drawing.Point(16, 44);
            this.dgvSatisDetaylari.Name = "dgvSatisDetaylari";
            this.dgvSatisDetaylari.Size = new System.Drawing.Size(614, 250);
            this.dgvSatisDetaylari.TabIndex = 1;
            this.dgvSatisDetaylari.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSatisDetaylari_CellClick);
            // 
            // FrmSatis
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1050, 692);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlSol);
            this.Name = "FrmSatis";
            this.Text = "Siparişler ve Kasa";
            this.Load += new System.EventHandler(this.FrmSatis_Load);
            this.pnlSol.ResumeLayout(false);
            this.pnlDetayIslem.ResumeLayout(false);
            this.pnlDetayIslem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAdet)).EndInit();
            this.pnlSatisBaslik.ResumeLayout(false);
            this.pnlSatisBaslik.PerformLayout();
            this.pnlSag.ResumeLayout(false);
            this.pnlDetaylarListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatisDetaylari)).EndInit();
            this.pnlSatislarListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSatislar)).EndInit();
            this.pnlFiltre.ResumeLayout(false);
            this.pnlFiltre.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlSol;
        private GlowStore.RoundedPanel pnlSatisBaslik;
        private System.Windows.Forms.Label lblSatisKartBaslik;
        private System.Windows.Forms.Label lblMusteri;
        private System.Windows.Forms.ComboBox cmbMusteri;
        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpSatisTarihi;
        private GlowStore.RoundedButton btnYeniSatis;
        private GlowStore.RoundedButton btnSatisGuncelle;
        private GlowStore.RoundedButton btnSatisSil;
        private GlowStore.RoundedPanel pnlDetayIslem;
        private System.Windows.Forms.Label lblDetayBaslik;
        private System.Windows.Forms.Label lblAktifFis;
        private System.Windows.Forms.Label lblToplamTutar;
        private System.Windows.Forms.Label lblUrun;
        private System.Windows.Forms.ComboBox cmbUrun;
        private System.Windows.Forms.Label lblAdet;
        private System.Windows.Forms.NumericUpDown nudAdet;
        private GlowStore.RoundedButton btnKalemEkle;
        private GlowStore.RoundedButton btnKalemGuncelle;
        private GlowStore.RoundedButton btnKalemSil;
        private System.Windows.Forms.Panel pnlSag;
        private GlowStore.RoundedPanel pnlSatislarListe;
        private System.Windows.Forms.Label lblSatisListeBaslik;
        private System.Windows.Forms.Panel pnlFiltre;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblTire;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private GlowStore.RoundedButton btnFiltrele;
        private GlowStore.RoundedButton btnTumu;
        private System.Windows.Forms.DataGridView dgvSatislar;
        private GlowStore.RoundedPanel pnlDetaylarListe;
        private System.Windows.Forms.Label lblDetayListeBaslik;
        private System.Windows.Forms.DataGridView dgvSatisDetaylari;
    }
}
