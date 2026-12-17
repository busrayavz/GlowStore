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
            this.lblGorselAdi = new System.Windows.Forms.Label();
            this.btnGorselTemizle = new GlowStore.RoundedButton();
            this.btnGorselSec = new GlowStore.RoundedButton();
            this.picUrunGorsel = new GlowStore.RoundedPictureBox();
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
            this.pnlIcerikGorunum = new System.Windows.Forms.Panel();
            this.flpVitrin = new System.Windows.Forms.FlowLayoutPanel();
            this.dgvUrunler = new System.Windows.Forms.DataGridView();
            this.flpKategoriBar = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlArama = new System.Windows.Forms.Panel();
            this.btnTabloGorunum = new GlowStore.RoundedButton();
            this.btnVitrinGorunum = new GlowStore.RoundedButton();
            this.btnTumunuGoster = new GlowStore.RoundedButton();
            this.btnAra = new GlowStore.RoundedButton();
            this.txtAra = new GlowStore.ModernTextBox();
            this.pnlListeUst = new System.Windows.Forms.Panel();
            this.lblUrunSayisi = new System.Windows.Forms.Label();
            this.lblListeBaslik = new System.Windows.Forms.Label();
            this.pnlForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKritik)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFiyat)).BeginInit();
            this.pnlListe.SuspendLayout();
            this.pnlIcerikGorunum.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).BeginInit();
            this.pnlArama.SuspendLayout();
            this.pnlListeUst.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlForm
            // 
            this.pnlForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlForm.AutoScroll = true;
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
            this.pnlForm.Controls.Add(this.lblGorselAdi);
            this.pnlForm.Controls.Add(this.btnGorselTemizle);
            this.pnlForm.Controls.Add(this.btnGorselSec);
            this.pnlForm.Controls.Add(this.picUrunGorsel);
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
            this.lblKartBaslik.Location = new System.Drawing.Point(18, 14);
            this.lblKartBaslik.Name = "lblKartBaslik";
            this.lblKartBaslik.Size = new System.Drawing.Size(130, 22);
            this.lblKartBaslik.TabIndex = 0;
            this.lblKartBaslik.Text = "Ürün Bilgileri";
            // 
            // picUrunGorsel
            // 
            this.picUrunGorsel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(160)))), ((int)(((byte)(89)))));
            this.picUrunGorsel.BorderRadius = 12;
            this.picUrunGorsel.Location = new System.Drawing.Point(18, 44);
            this.picUrunGorsel.Name = "picUrunGorsel";
            this.picUrunGorsel.Size = new System.Drawing.Size(108, 108);
            this.picUrunGorsel.TabIndex = 1;
            // 
            // btnGorselSec
            // 
            this.btnGorselSec.BorderRadius = 9;
            this.btnGorselSec.Location = new System.Drawing.Point(138, 46);
            this.btnGorselSec.Name = "btnGorselSec";
            this.btnGorselSec.Size = new System.Drawing.Size(166, 34);
            this.btnGorselSec.TabIndex = 2;
            this.btnGorselSec.Text = "Görsel Seç...";
            this.btnGorselSec.Click += new System.EventHandler(this.btnGorselSec_Click);
            // 
            // btnGorselTemizle
            // 
            this.btnGorselTemizle.BorderRadius = 9;
            this.btnGorselTemizle.Location = new System.Drawing.Point(138, 86);
            this.btnGorselTemizle.Name = "btnGorselTemizle";
            this.btnGorselTemizle.Size = new System.Drawing.Size(166, 30);
            this.btnGorselTemizle.TabIndex = 3;
            this.btnGorselTemizle.Text = "Görseli Kaldır";
            this.btnGorselTemizle.Click += new System.EventHandler(this.btnGorselTemizle_Click);
            // 
            // lblGorselAdi
            // 
            this.lblGorselAdi.AutoEllipsis = true;
            this.lblGorselAdi.BackColor = System.Drawing.Color.Transparent;
            this.lblGorselAdi.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblGorselAdi.Location = new System.Drawing.Point(138, 122);
            this.lblGorselAdi.Name = "lblGorselAdi";
            this.lblGorselAdi.Size = new System.Drawing.Size(166, 28);
            this.lblGorselAdi.TabIndex = 4;
            this.lblGorselAdi.Text = "Varsayılan görsel";
            // 
            // lblBarkod
            // 
            this.lblBarkod.AutoSize = true;
            this.lblBarkod.BackColor = System.Drawing.Color.Transparent;
            this.lblBarkod.Location = new System.Drawing.Point(18, 162);
            this.lblBarkod.Name = "lblBarkod";
            this.lblBarkod.Size = new System.Drawing.Size(60, 17);
            this.lblBarkod.TabIndex = 5;
            this.lblBarkod.Text = "Barkod:";
            // 
            // txtBarkod
            // 
            this.txtBarkod.Location = new System.Drawing.Point(18, 182);
            this.txtBarkod.MaxLength = 30;
            this.txtBarkod.Name = "txtBarkod";
            this.txtBarkod.PlaceholderText = "Örn: 869000100026";
            this.txtBarkod.Size = new System.Drawing.Size(286, 32);
            this.txtBarkod.TabIndex = 6;
            // 
            // lblUrunAdi
            // 
            this.lblUrunAdi.AutoSize = true;
            this.lblUrunAdi.BackColor = System.Drawing.Color.Transparent;
            this.lblUrunAdi.Location = new System.Drawing.Point(18, 222);
            this.lblUrunAdi.Name = "lblUrunAdi";
            this.lblUrunAdi.Size = new System.Drawing.Size(70, 17);
            this.lblUrunAdi.TabIndex = 7;
            this.lblUrunAdi.Text = "Ürün Adı:";
            // 
            // txtUrunAdi
            // 
            this.txtUrunAdi.Location = new System.Drawing.Point(18, 242);
            this.txtUrunAdi.MaxLength = 150;
            this.txtUrunAdi.Name = "txtUrunAdi";
            this.txtUrunAdi.PlaceholderText = "Ürün adını girin...";
            this.txtUrunAdi.Size = new System.Drawing.Size(286, 32);
            this.txtUrunAdi.TabIndex = 8;
            // 
            // lblKategori
            // 
            this.lblKategori.AutoSize = true;
            this.lblKategori.BackColor = System.Drawing.Color.Transparent;
            this.lblKategori.Location = new System.Drawing.Point(18, 282);
            this.lblKategori.Name = "lblKategori";
            this.lblKategori.Size = new System.Drawing.Size(65, 17);
            this.lblKategori.TabIndex = 9;
            this.lblKategori.Text = "Kategori:";
            // 
            // cmbKategori
            // 
            this.cmbKategori.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategori.FormattingEnabled = true;
            this.cmbKategori.Location = new System.Drawing.Point(18, 302);
            this.cmbKategori.Name = "cmbKategori";
            this.cmbKategori.Size = new System.Drawing.Size(286, 24);
            this.cmbKategori.TabIndex = 10;
            // 
            // lblTedarikci
            // 
            this.lblTedarikci.AutoSize = true;
            this.lblTedarikci.BackColor = System.Drawing.Color.Transparent;
            this.lblTedarikci.Location = new System.Drawing.Point(18, 334);
            this.lblTedarikci.Name = "lblTedarikci";
            this.lblTedarikci.Size = new System.Drawing.Size(70, 17);
            this.lblTedarikci.TabIndex = 11;
            this.lblTedarikci.Text = "Tedarikçi:";
            // 
            // cmbTedarikci
            // 
            this.cmbTedarikci.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTedarikci.FormattingEnabled = true;
            this.cmbTedarikci.Location = new System.Drawing.Point(18, 354);
            this.cmbTedarikci.Name = "cmbTedarikci";
            this.cmbTedarikci.Size = new System.Drawing.Size(286, 24);
            this.cmbTedarikci.TabIndex = 12;
            // 
            // lblFiyat
            // 
            this.lblFiyat.AutoSize = true;
            this.lblFiyat.BackColor = System.Drawing.Color.Transparent;
            this.lblFiyat.Location = new System.Drawing.Point(18, 386);
            this.lblFiyat.Name = "lblFiyat";
            this.lblFiyat.Size = new System.Drawing.Size(75, 17);
            this.lblFiyat.TabIndex = 13;
            this.lblFiyat.Text = "Fiyat (₺):";
            // 
            // nudFiyat
            // 
            this.nudFiyat.DecimalPlaces = 2;
            this.nudFiyat.Location = new System.Drawing.Point(18, 406);
            this.nudFiyat.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudFiyat.Name = "nudFiyat";
            this.nudFiyat.Size = new System.Drawing.Size(286, 24);
            this.nudFiyat.TabIndex = 14;
            this.nudFiyat.ThousandsSeparator = true;
            // 
            // lblStok
            // 
            this.lblStok.AutoSize = true;
            this.lblStok.BackColor = System.Drawing.Color.Transparent;
            this.lblStok.Location = new System.Drawing.Point(18, 438);
            this.lblStok.Name = "lblStok";
            this.lblStok.Size = new System.Drawing.Size(90, 17);
            this.lblStok.TabIndex = 15;
            this.lblStok.Text = "Stok Miktarı:";
            // 
            // nudStok
            // 
            this.nudStok.Location = new System.Drawing.Point(18, 458);
            this.nudStok.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudStok.Name = "nudStok";
            this.nudStok.Size = new System.Drawing.Size(136, 24);
            this.nudStok.TabIndex = 16;
            // 
            // lblKritik
            // 
            this.lblKritik.AutoSize = true;
            this.lblKritik.BackColor = System.Drawing.Color.Transparent;
            this.lblKritik.Location = new System.Drawing.Point(168, 438);
            this.lblKritik.Name = "lblKritik";
            this.lblKritik.Size = new System.Drawing.Size(110, 17);
            this.lblKritik.TabIndex = 17;
            this.lblKritik.Text = "Kritik Seviye:";
            // 
            // nudKritik
            // 
            this.nudKritik.Location = new System.Drawing.Point(168, 458);
            this.nudKritik.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudKritik.Name = "nudKritik";
            this.nudKritik.Size = new System.Drawing.Size(136, 24);
            this.nudKritik.TabIndex = 18;
            this.nudKritik.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(18, 498);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(136, 36);
            this.btnEkle.TabIndex = 19;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(168, 498);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(136, 36);
            this.btnGuncelle.TabIndex = 20;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(18, 544);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(136, 36);
            this.btnSil.TabIndex = 21;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new System.Drawing.Point(168, 544);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(136, 36);
            this.btnTemizle.TabIndex = 22;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // pnlListe
            // 
            this.pnlListe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlListe.Controls.Add(this.pnlIcerikGorunum);
            this.pnlListe.Controls.Add(this.flpKategoriBar);
            this.pnlListe.Controls.Add(this.pnlArama);
            this.pnlListe.Controls.Add(this.pnlListeUst);
            this.pnlListe.Location = new System.Drawing.Point(360, 18);
            this.pnlListe.Name = "pnlListe";
            this.pnlListe.Padding = new System.Windows.Forms.Padding(18, 14, 18, 14);
            this.pnlListe.Size = new System.Drawing.Size(670, 654);
            this.pnlListe.TabIndex = 1;
            // 
            // pnlListeUst
            // 
            this.pnlListeUst.BackColor = System.Drawing.Color.Transparent;
            this.pnlListeUst.Controls.Add(this.lblUrunSayisi);
            this.pnlListeUst.Controls.Add(this.lblListeBaslik);
            this.pnlListeUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlListeUst.Location = new System.Drawing.Point(18, 14);
            this.pnlListeUst.Name = "pnlListeUst";
            this.pnlListeUst.Size = new System.Drawing.Size(634, 28);
            this.pnlListeUst.TabIndex = 0;
            // 
            // lblListeBaslik
            // 
            this.lblListeBaslik.AutoSize = true;
            this.lblListeBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblListeBaslik.Location = new System.Drawing.Point(0, 2);
            this.lblListeBaslik.Name = "lblListeBaslik";
            this.lblListeBaslik.Size = new System.Drawing.Size(180, 22);
            this.lblListeBaslik.TabIndex = 0;
            this.lblListeBaslik.Text = "GlowStore Ürün Vitrini";
            // 
            // lblUrunSayisi
            // 
            this.lblUrunSayisi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblUrunSayisi.AutoSize = true;
            this.lblUrunSayisi.BackColor = System.Drawing.Color.Transparent;
            this.lblUrunSayisi.Location = new System.Drawing.Point(530, 5);
            this.lblUrunSayisi.Name = "lblUrunSayisi";
            this.lblUrunSayisi.Size = new System.Drawing.Size(96, 17);
            this.lblUrunSayisi.TabIndex = 1;
            this.lblUrunSayisi.Text = "25 ürün listelendi";
            // 
            // pnlArama
            // 
            this.pnlArama.BackColor = System.Drawing.Color.Transparent;
            this.pnlArama.Controls.Add(this.btnTabloGorunum);
            this.pnlArama.Controls.Add(this.btnVitrinGorunum);
            this.pnlArama.Controls.Add(this.btnTumunuGoster);
            this.pnlArama.Controls.Add(this.btnAra);
            this.pnlArama.Controls.Add(this.txtAra);
            this.pnlArama.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlArama.Location = new System.Drawing.Point(18, 42);
            this.pnlArama.Name = "pnlArama";
            this.pnlArama.Size = new System.Drawing.Size(634, 46);
            this.pnlArama.TabIndex = 1;
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(0, 6);
            this.txtAra.Name = "txtAra";
            this.txtAra.PlaceholderText = "Barkod, ürün adı veya tedarikçi ara...";
            this.txtAra.ShowSearchIcon = true;
            this.txtAra.Size = new System.Drawing.Size(268, 34);
            this.txtAra.TabIndex = 0;
            this.txtAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAra_KeyDown);
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(276, 6);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(78, 34);
            this.btnAra.TabIndex = 1;
            this.btnAra.Text = "Ara";
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // btnTumunuGoster
            // 
            this.btnTumunuGoster.Location = new System.Drawing.Point(362, 6);
            this.btnTumunuGoster.Name = "btnTumunuGoster";
            this.btnTumunuGoster.Size = new System.Drawing.Size(74, 34);
            this.btnTumunuGoster.TabIndex = 2;
            this.btnTumunuGoster.Text = "Tümü";
            this.btnTumunuGoster.Click += new System.EventHandler(this.btnTumunuGoster_Click);
            // 
            // btnVitrinGorunum
            // 
            this.btnVitrinGorunum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVitrinGorunum.BorderRadius = 9;
            this.btnVitrinGorunum.Location = new System.Drawing.Point(458, 6);
            this.btnVitrinGorunum.Name = "btnVitrinGorunum";
            this.btnVitrinGorunum.Size = new System.Drawing.Size(84, 34);
            this.btnVitrinGorunum.TabIndex = 3;
            this.btnVitrinGorunum.Text = "❖ Vitrin";
            this.btnVitrinGorunum.Click += new System.EventHandler(this.btnVitrinGorunum_Click);
            // 
            // btnTabloGorunum
            // 
            this.btnTabloGorunum.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTabloGorunum.BorderRadius = 9;
            this.btnTabloGorunum.Location = new System.Drawing.Point(548, 6);
            this.btnTabloGorunum.Name = "btnTabloGorunum";
            this.btnTabloGorunum.Size = new System.Drawing.Size(84, 34);
            this.btnTabloGorunum.TabIndex = 4;
            this.btnTabloGorunum.Text = "▤ Tablo";
            this.btnTabloGorunum.Click += new System.EventHandler(this.btnTabloGorunum_Click);
            // 
            // flpKategoriBar
            // 
            this.flpKategoriBar.BackColor = System.Drawing.Color.Transparent;
            this.flpKategoriBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.flpKategoriBar.Location = new System.Drawing.Point(18, 88);
            this.flpKategoriBar.Name = "flpKategoriBar";
            this.flpKategoriBar.Padding = new System.Windows.Forms.Padding(0, 4, 0, 6);
            this.flpKategoriBar.Size = new System.Drawing.Size(634, 72);
            this.flpKategoriBar.TabIndex = 2;
            // 
            // pnlIcerikGorunum
            // 
            this.pnlIcerikGorunum.BackColor = System.Drawing.Color.Transparent;
            this.pnlIcerikGorunum.Controls.Add(this.flpVitrin);
            this.pnlIcerikGorunum.Controls.Add(this.dgvUrunler);
            this.pnlIcerikGorunum.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerikGorunum.Location = new System.Drawing.Point(18, 160);
            this.pnlIcerikGorunum.Name = "pnlIcerikGorunum";
            this.pnlIcerikGorunum.Size = new System.Drawing.Size(634, 480);
            this.pnlIcerikGorunum.TabIndex = 3;
            // 
            // flpVitrin
            // 
            this.flpVitrin.AutoScroll = true;
            this.flpVitrin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(242)))), ((int)(((byte)(236)))));
            this.flpVitrin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpVitrin.Location = new System.Drawing.Point(0, 0);
            this.flpVitrin.Name = "flpVitrin";
            this.flpVitrin.Padding = new System.Windows.Forms.Padding(10);
            this.flpVitrin.Size = new System.Drawing.Size(634, 480);
            this.flpVitrin.TabIndex = 0;
            // 
            // dgvUrunler
            // 
            this.dgvUrunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvUrunler.Location = new System.Drawing.Point(0, 0);
            this.dgvUrunler.Name = "dgvUrunler";
            this.dgvUrunler.Size = new System.Drawing.Size(634, 480);
            this.dgvUrunler.TabIndex = 1;
            this.dgvUrunler.Visible = false;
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
            this.Text = "Ürünler ve Vitrin";
            this.Load += new System.EventHandler(this.FrmUrunler_Load);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKritik)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStok)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFiyat)).EndInit();
            this.pnlListe.ResumeLayout(false);
            this.pnlIcerikGorunum.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUrunler)).EndInit();
            this.pnlArama.ResumeLayout(false);
            this.pnlListeUst.ResumeLayout(false);
            this.pnlListeUst.PerformLayout();
            this.ResumeLayout(false);
        }

        private GlowStore.RoundedPanel pnlForm;
        private System.Windows.Forms.Label lblKartBaslik;
        private GlowStore.RoundedPictureBox picUrunGorsel;
        private GlowStore.RoundedButton btnGorselSec;
        private GlowStore.RoundedButton btnGorselTemizle;
        private System.Windows.Forms.Label lblGorselAdi;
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
        private System.Windows.Forms.Panel pnlListeUst;
        private System.Windows.Forms.Label lblListeBaslik;
        private System.Windows.Forms.Label lblUrunSayisi;
        private System.Windows.Forms.Panel pnlArama;
        private GlowStore.ModernTextBox txtAra;
        private GlowStore.RoundedButton btnAra;
        private GlowStore.RoundedButton btnTumunuGoster;
        private GlowStore.RoundedButton btnVitrinGorunum;
        private GlowStore.RoundedButton btnTabloGorunum;
        private System.Windows.Forms.FlowLayoutPanel flpKategoriBar;
        private System.Windows.Forms.Panel pnlIcerikGorunum;
        private System.Windows.Forms.FlowLayoutPanel flpVitrin;
        private System.Windows.Forms.DataGridView dgvUrunler;
    }
}
