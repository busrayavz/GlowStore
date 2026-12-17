namespace GlowStore
{
    partial class FrmRaporlar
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
            this.pnlSol = new GlowStore.RoundedPanel();
            this.btnTedarikciOzet = new GlowStore.RoundedButton();
            this.btnHicSatilmayan = new GlowStore.RoundedButton();
            this.btnTarihAraligi = new GlowStore.RoundedButton();
            this.btnKritikStok = new GlowStore.RoundedButton();
            this.btnKategoriSatis = new GlowStore.RoundedButton();
            this.btnEnCokSatilan = new GlowStore.RoundedButton();
            this.btnEnCokAlanMusteri = new GlowStore.RoundedButton();
            this.btnEnPahaliUrun = new GlowStore.RoundedButton();
            this.lblRaporMenuBaslik = new System.Windows.Forms.Label();
            this.pnlSag = new GlowStore.RoundedPanel();
            this.dgvRapor = new System.Windows.Forms.DataGridView();
            this.pnlRaporUst = new System.Windows.Forms.Panel();
            this.btnCsvAktar = new GlowStore.RoundedButton();
            this.lblKayitSayisi = new System.Windows.Forms.Label();
            this.btnTarihGetir = new GlowStore.RoundedButton();
            this.dtpBitis = new System.Windows.Forms.DateTimePicker();
            this.lblTire = new System.Windows.Forms.Label();
            this.dtpBaslangic = new System.Windows.Forms.DateTimePicker();
            this.lblRaporAciklama = new System.Windows.Forms.Label();
            this.lblRaporBaslik = new System.Windows.Forms.Label();
            this.pnlSol.SuspendLayout();
            this.pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).BeginInit();
            this.pnlRaporUst.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSol
            // 
            this.pnlSol.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlSol.Controls.Add(this.btnTedarikciOzet);
            this.pnlSol.Controls.Add(this.btnHicSatilmayan);
            this.pnlSol.Controls.Add(this.btnTarihAraligi);
            this.pnlSol.Controls.Add(this.btnKritikStok);
            this.pnlSol.Controls.Add(this.btnKategoriSatis);
            this.pnlSol.Controls.Add(this.btnEnCokSatilan);
            this.pnlSol.Controls.Add(this.btnEnCokAlanMusteri);
            this.pnlSol.Controls.Add(this.btnEnPahaliUrun);
            this.pnlSol.Controls.Add(this.lblRaporMenuBaslik);
            this.pnlSol.Location = new System.Drawing.Point(20, 18);
            this.pnlSol.Name = "pnlSol";
            this.pnlSol.Size = new System.Drawing.Size(276, 654);
            this.pnlSol.TabIndex = 0;
            // 
            // lblRaporMenuBaslik
            // 
            this.lblRaporMenuBaslik.AutoSize = true;
            this.lblRaporMenuBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblRaporMenuBaslik.Location = new System.Drawing.Point(18, 18);
            this.lblRaporMenuBaslik.Name = "lblRaporMenuBaslik";
            this.lblRaporMenuBaslik.Size = new System.Drawing.Size(145, 22);
            this.lblRaporMenuBaslik.TabIndex = 0;
            this.lblRaporMenuBaslik.Text = "Analiz Raporları";
            // 
            // btnEnPahaliUrun
            // 
            this.btnEnPahaliUrun.Location = new System.Drawing.Point(18, 56);
            this.btnEnPahaliUrun.Name = "btnEnPahaliUrun";
            this.btnEnPahaliUrun.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnEnPahaliUrun.Size = new System.Drawing.Size(240, 42);
            this.btnEnPahaliUrun.TabIndex = 1;
            this.btnEnPahaliUrun.Text = "En Pahalı Ürün";
            this.btnEnPahaliUrun.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEnPahaliUrun.Click += new System.EventHandler(this.btnEnPahaliUrun_Click);
            // 
            // btnEnCokAlanMusteri
            // 
            this.btnEnCokAlanMusteri.Location = new System.Drawing.Point(18, 106);
            this.btnEnCokAlanMusteri.Name = "btnEnCokAlanMusteri";
            this.btnEnCokAlanMusteri.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnEnCokAlanMusteri.Size = new System.Drawing.Size(240, 42);
            this.btnEnCokAlanMusteri.TabIndex = 2;
            this.btnEnCokAlanMusteri.Text = "En Çok Ürün Alan Müşteriler";
            this.btnEnCokAlanMusteri.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEnCokAlanMusteri.Click += new System.EventHandler(this.btnEnCokAlanMusteri_Click);
            // 
            // btnEnCokSatilan
            // 
            this.btnEnCokSatilan.Location = new System.Drawing.Point(18, 156);
            this.btnEnCokSatilan.Name = "btnEnCokSatilan";
            this.btnEnCokSatilan.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnEnCokSatilan.Size = new System.Drawing.Size(240, 42);
            this.btnEnCokSatilan.TabIndex = 3;
            this.btnEnCokSatilan.Text = "En Çok Satılan Ürünler";
            this.btnEnCokSatilan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnEnCokSatilan.Click += new System.EventHandler(this.btnEnCokSatilan_Click);
            // 
            // btnKategoriSatis
            // 
            this.btnKategoriSatis.Location = new System.Drawing.Point(18, 206);
            this.btnKategoriSatis.Name = "btnKategoriSatis";
            this.btnKategoriSatis.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnKategoriSatis.Size = new System.Drawing.Size(240, 42);
            this.btnKategoriSatis.TabIndex = 4;
            this.btnKategoriSatis.Text = "Kategori Bazlı Satış Özeti";
            this.btnKategoriSatis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKategoriSatis.Click += new System.EventHandler(this.btnKategoriSatis_Click);
            // 
            // btnKritikStok
            // 
            this.btnKritikStok.Location = new System.Drawing.Point(18, 256);
            this.btnKritikStok.Name = "btnKritikStok";
            this.btnKritikStok.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnKritikStok.Size = new System.Drawing.Size(240, 42);
            this.btnKritikStok.TabIndex = 5;
            this.btnKritikStok.Text = "Kritik Stoktaki Ürünler";
            this.btnKritikStok.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKritikStok.Click += new System.EventHandler(this.btnKritikStok_Click);
            // 
            // btnTarihAraligi
            // 
            this.btnTarihAraligi.Location = new System.Drawing.Point(18, 306);
            this.btnTarihAraligi.Name = "btnTarihAraligi";
            this.btnTarihAraligi.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnTarihAraligi.Size = new System.Drawing.Size(240, 42);
            this.btnTarihAraligi.TabIndex = 6;
            this.btnTarihAraligi.Text = "Tarih Aralıklı Satış Analizi";
            this.btnTarihAraligi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTarihAraligi.Click += new System.EventHandler(this.btnTarihAraligi_Click);
            // 
            // btnHicSatilmayan
            // 
            this.btnHicSatilmayan.Location = new System.Drawing.Point(18, 356);
            this.btnHicSatilmayan.Name = "btnHicSatilmayan";
            this.btnHicSatilmayan.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnHicSatilmayan.Size = new System.Drawing.Size(240, 42);
            this.btnHicSatilmayan.TabIndex = 7;
            this.btnHicSatilmayan.Text = "Hiç Satılmayan Ürünler";
            this.btnHicSatilmayan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnHicSatilmayan.Click += new System.EventHandler(this.btnHicSatilmayan_Click);
            // 
            // btnTedarikciOzet
            // 
            this.btnTedarikciOzet.Location = new System.Drawing.Point(18, 406);
            this.btnTedarikciOzet.Name = "btnTedarikciOzet";
            this.btnTedarikciOzet.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnTedarikciOzet.Size = new System.Drawing.Size(240, 42);
            this.btnTedarikciOzet.TabIndex = 8;
            this.btnTedarikciOzet.Text = "Tedarikçi Bazlı Stok Özeti";
            this.btnTedarikciOzet.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTedarikciOzet.Click += new System.EventHandler(this.btnTedarikciOzet_Click);
            // 
            // pnlSag
            // 
            this.pnlSag.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSag.Controls.Add(this.dgvRapor);
            this.pnlSag.Controls.Add(this.pnlRaporUst);
            this.pnlSag.Location = new System.Drawing.Point(314, 18);
            this.pnlSag.Name = "pnlSag";
            this.pnlSag.Padding = new System.Windows.Forms.Padding(18);
            this.pnlSag.Size = new System.Drawing.Size(716, 654);
            this.pnlSag.TabIndex = 1;
            // 
            // pnlRaporUst
            // 
            this.pnlRaporUst.BackColor = System.Drawing.Color.Transparent;
            this.pnlRaporUst.Controls.Add(this.btnCsvAktar);
            this.pnlRaporUst.Controls.Add(this.lblKayitSayisi);
            this.pnlRaporUst.Controls.Add(this.btnTarihGetir);
            this.pnlRaporUst.Controls.Add(this.dtpBitis);
            this.pnlRaporUst.Controls.Add(this.lblTire);
            this.pnlRaporUst.Controls.Add(this.dtpBaslangic);
            this.pnlRaporUst.Controls.Add(this.lblRaporAciklama);
            this.pnlRaporUst.Controls.Add(this.lblRaporBaslik);
            this.pnlRaporUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRaporUst.Location = new System.Drawing.Point(18, 18);
            this.pnlRaporUst.Name = "pnlRaporUst";
            this.pnlRaporUst.Size = new System.Drawing.Size(680, 98);
            this.pnlRaporUst.TabIndex = 0;
            // 
            // lblRaporBaslik
            // 
            this.lblRaporBaslik.AutoSize = true;
            this.lblRaporBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblRaporBaslik.Location = new System.Drawing.Point(0, 2);
            this.lblRaporBaslik.Name = "lblRaporBaslik";
            this.lblRaporBaslik.Size = new System.Drawing.Size(160, 22);
            this.lblRaporBaslik.TabIndex = 0;
            this.lblRaporBaslik.Text = "En Pahalı Ürün";
            // 
            // lblRaporAciklama
            // 
            this.lblRaporAciklama.AutoSize = true;
            this.lblRaporAciklama.BackColor = System.Drawing.Color.Transparent;
            this.lblRaporAciklama.Location = new System.Drawing.Point(0, 28);
            this.lblRaporAciklama.Name = "lblRaporAciklama";
            this.lblRaporAciklama.Size = new System.Drawing.Size(260, 17);
            this.lblRaporAciklama.TabIndex = 1;
            this.lblRaporAciklama.Text = "Mağazada birim fiyatı en yüksek ürün bilgisi.";
            // 
            // dtpBaslangic
            // 
            this.dtpBaslangic.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBaslangic.Location = new System.Drawing.Point(0, 58);
            this.dtpBaslangic.Name = "dtpBaslangic";
            this.dtpBaslangic.Size = new System.Drawing.Size(116, 24);
            this.dtpBaslangic.TabIndex = 2;
            // 
            // lblTire
            // 
            this.lblTire.AutoSize = true;
            this.lblTire.BackColor = System.Drawing.Color.Transparent;
            this.lblTire.Location = new System.Drawing.Point(120, 61);
            this.lblTire.Name = "lblTire";
            this.lblTire.Size = new System.Drawing.Size(12, 17);
            this.lblTire.TabIndex = 3;
            this.lblTire.Text = "-";
            // 
            // dtpBitis
            // 
            this.dtpBitis.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpBitis.Location = new System.Drawing.Point(136, 58);
            this.dtpBitis.Name = "dtpBitis";
            this.dtpBitis.Size = new System.Drawing.Size(116, 24);
            this.dtpBitis.TabIndex = 4;
            // 
            // btnTarihGetir
            // 
            this.btnTarihGetir.Location = new System.Drawing.Point(260, 54);
            this.btnTarihGetir.Name = "btnTarihGetir";
            this.btnTarihGetir.Size = new System.Drawing.Size(92, 32);
            this.btnTarihGetir.TabIndex = 5;
            this.btnTarihGetir.Text = "Uygula";
            this.btnTarihGetir.Click += new System.EventHandler(this.btnTarihGetir_Click);
            // 
            // lblKayitSayisi
            // 
            this.lblKayitSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKayitSayisi.AutoSize = true;
            this.lblKayitSayisi.BackColor = System.Drawing.Color.Transparent;
            this.lblKayitSayisi.Location = new System.Drawing.Point(416, 62);
            this.lblKayitSayisi.Name = "lblKayitSayisi";
            this.lblKayitSayisi.Size = new System.Drawing.Size(95, 17);
            this.lblKayitSayisi.TabIndex = 6;
            this.lblKayitSayisi.Text = "0 kayıt listelendi";
            // 
            // btnCsvAktar
            // 
            this.btnCsvAktar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCsvAktar.Location = new System.Drawing.Point(538, 54);
            this.btnCsvAktar.Name = "btnCsvAktar";
            this.btnCsvAktar.Size = new System.Drawing.Size(142, 34);
            this.btnCsvAktar.TabIndex = 7;
            this.btnCsvAktar.Text = "CSV Dışa Aktar";
            this.btnCsvAktar.Click += new System.EventHandler(this.btnCsvAktar_Click);
            // 
            // dgvRapor
            // 
            this.dgvRapor.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRapor.Location = new System.Drawing.Point(18, 116);
            this.dgvRapor.Name = "dgvRapor";
            this.dgvRapor.Size = new System.Drawing.Size(680, 520);
            this.dgvRapor.TabIndex = 1;
            // 
            // FrmRaporlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1050, 692);
            this.Controls.Add(this.pnlSag);
            this.Controls.Add(this.pnlSol);
            this.Name = "FrmRaporlar";
            this.Text = "Raporlar";
            this.Load += new System.EventHandler(this.FrmRaporlar_Load);
            this.pnlSol.ResumeLayout(false);
            this.pnlSol.PerformLayout();
            this.pnlSag.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRapor)).EndInit();
            this.pnlRaporUst.ResumeLayout(false);
            this.pnlRaporUst.PerformLayout();
            this.ResumeLayout(false);
        }

        private GlowStore.RoundedPanel pnlSol;
        private System.Windows.Forms.Label lblRaporMenuBaslik;
        private GlowStore.RoundedButton btnEnPahaliUrun;
        private GlowStore.RoundedButton btnEnCokAlanMusteri;
        private GlowStore.RoundedButton btnEnCokSatilan;
        private GlowStore.RoundedButton btnKategoriSatis;
        private GlowStore.RoundedButton btnKritikStok;
        private GlowStore.RoundedButton btnTarihAraligi;
        private GlowStore.RoundedButton btnHicSatilmayan;
        private GlowStore.RoundedButton btnTedarikciOzet;
        private GlowStore.RoundedPanel pnlSag;
        private System.Windows.Forms.Panel pnlRaporUst;
        private System.Windows.Forms.Label lblRaporBaslik;
        private System.Windows.Forms.Label lblRaporAciklama;
        private System.Windows.Forms.DateTimePicker dtpBaslangic;
        private System.Windows.Forms.Label lblTire;
        private System.Windows.Forms.DateTimePicker dtpBitis;
        private GlowStore.RoundedButton btnTarihGetir;
        private System.Windows.Forms.Label lblKayitSayisi;
        private GlowStore.RoundedButton btnCsvAktar;
        private System.Windows.Forms.DataGridView dgvRapor;
    }
}
