namespace GlowStore
{
    partial class FrmAna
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.btnCikis = new GlowStore.RoundedButton();
            this.btnAyarlar = new GlowStore.RoundedButton();
            this.btnRaporlar = new GlowStore.RoundedButton();
            this.btnMusteriler = new GlowStore.RoundedButton();
            this.btnStok = new GlowStore.RoundedButton();
            this.btnSatis = new GlowStore.RoundedButton();
            this.btnTedarikciler = new GlowStore.RoundedButton();
            this.btnKategoriler = new GlowStore.RoundedButton();
            this.btnUrunler = new GlowStore.RoundedButton();
            this.btnAnaSayfa = new GlowStore.RoundedButton();
            this.lblMarkaAlt = new System.Windows.Forms.Label();
            this.lblLogo = new System.Windows.Forms.Label();
            this.pnlUst = new System.Windows.Forms.Panel();
            this.pnlProfil = new GlowStore.RoundedPanel();
            this.lblKullaniciRol = new System.Windows.Forms.Label();
            this.lblKullaniciAd = new System.Windows.Forms.Label();
            this.pnlAvatar = new GlowStore.RoundedPanel();
            this.lblAvatar = new System.Windows.Forms.Label();
            this.badgeBaglanti = new GlowStore.StatusBadge();
            this.btnBildirim = new GlowStore.RoundedButton();
            this.txtGlobalAra = new GlowStore.ModernTextBox();
            this.pnlIcerik = new System.Windows.Forms.Panel();
            this.pnlMenu.SuspendLayout();
            this.pnlUst.SuspendLayout();
            this.pnlProfil.SuspendLayout();
            this.pnlAvatar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(17)))), ((int)(((byte)(26)))));
            this.pnlMenu.Controls.Add(this.lblSlogan);
            this.pnlMenu.Controls.Add(this.btnCikis);
            this.pnlMenu.Controls.Add(this.btnAyarlar);
            this.pnlMenu.Controls.Add(this.btnRaporlar);
            this.pnlMenu.Controls.Add(this.btnMusteriler);
            this.pnlMenu.Controls.Add(this.btnStok);
            this.pnlMenu.Controls.Add(this.btnSatis);
            this.pnlMenu.Controls.Add(this.btnTedarikciler);
            this.pnlMenu.Controls.Add(this.btnKategoriler);
            this.pnlMenu.Controls.Add(this.btnUrunler);
            this.pnlMenu.Controls.Add(this.btnAnaSayfa);
            this.pnlMenu.Controls.Add(this.lblMarkaAlt);
            this.pnlMenu.Controls.Add(this.lblLogo);
            this.pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(230, 760);
            this.pnlMenu.TabIndex = 0;
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.BackColor = System.Drawing.Color.Transparent;
            this.lblLogo.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(213)))), ((int)(((byte)(196)))));
            this.lblLogo.Location = new System.Drawing.Point(22, 22);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(175, 29);
            this.lblLogo.TabIndex = 0;
            this.lblLogo.Text = "GLOWSTORE";
            // 
            // lblMarkaAlt
            // 
            this.lblMarkaAlt.AutoSize = true;
            this.lblMarkaAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblMarkaAlt.Font = new System.Drawing.Font("Segoe UI Semibold", 7.5F, System.Drawing.FontStyle.Bold);
            this.lblMarkaAlt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(160)))), ((int)(((byte)(89)))));
            this.lblMarkaAlt.Location = new System.Drawing.Point(24, 52);
            this.lblMarkaAlt.Name = "lblMarkaAlt";
            this.lblMarkaAlt.Size = new System.Drawing.Size(145, 17);
            this.lblMarkaAlt.TabIndex = 1;
            this.lblMarkaAlt.Text = "LÜKS KOZMETİK YÖNETİMİ";
            // 
            // btnAnaSayfa
            // 
            this.btnAnaSayfa.BorderRadius = 10;
            this.btnAnaSayfa.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAnaSayfa.IconGlyph = "⌂";
            this.btnAnaSayfa.Location = new System.Drawing.Point(14, 92);
            this.btnAnaSayfa.Name = "btnAnaSayfa";
            this.btnAnaSayfa.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnAnaSayfa.Size = new System.Drawing.Size(202, 42);
            this.btnAnaSayfa.TabIndex = 2;
            this.btnAnaSayfa.Text = "Ana Sayfa";
            this.btnAnaSayfa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAnaSayfa.Click += new System.EventHandler(this.btnAnaSayfa_Click);
            // 
            // btnUrunler
            // 
            this.btnUrunler.BorderRadius = 10;
            this.btnUrunler.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUrunler.IconGlyph = "✦";
            this.btnUrunler.Location = new System.Drawing.Point(14, 140);
            this.btnUrunler.Name = "btnUrunler";
            this.btnUrunler.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnUrunler.Size = new System.Drawing.Size(202, 42);
            this.btnUrunler.TabIndex = 3;
            this.btnUrunler.Text = "Ürünler";
            this.btnUrunler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUrunler.Click += new System.EventHandler(this.btnUrunler_Click);
            // 
            // btnKategoriler
            // 
            this.btnKategoriler.BorderRadius = 10;
            this.btnKategoriler.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnKategoriler.IconGlyph = "▤";
            this.btnKategoriler.Location = new System.Drawing.Point(14, 188);
            this.btnKategoriler.Name = "btnKategoriler";
            this.btnKategoriler.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnKategoriler.Size = new System.Drawing.Size(202, 42);
            this.btnKategoriler.TabIndex = 4;
            this.btnKategoriler.Text = "Kategoriler";
            this.btnKategoriler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnKategoriler.Click += new System.EventHandler(this.btnKategoriler_Click);
            // 
            // btnTedarikciler
            // 
            this.btnTedarikciler.BorderRadius = 10;
            this.btnTedarikciler.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTedarikciler.IconGlyph = "❖";
            this.btnTedarikciler.Location = new System.Drawing.Point(14, 236);
            this.btnTedarikciler.Name = "btnTedarikciler";
            this.btnTedarikciler.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnTedarikciler.Size = new System.Drawing.Size(202, 42);
            this.btnTedarikciler.TabIndex = 5;
            this.btnTedarikciler.Text = "Tedarikçiler";
            this.btnTedarikciler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTedarikciler.Click += new System.EventHandler(this.btnTedarikciler_Click);
            // 
            // btnSatis
            // 
            this.btnSatis.BorderRadius = 10;
            this.btnSatis.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSatis.IconGlyph = "✧";
            this.btnSatis.Location = new System.Drawing.Point(14, 284);
            this.btnSatis.Name = "btnSatis";
            this.btnSatis.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnSatis.Size = new System.Drawing.Size(202, 42);
            this.btnSatis.TabIndex = 6;
            this.btnSatis.Text = "Siparişler & Kasa";
            this.btnSatis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSatis.Click += new System.EventHandler(this.btnSatis_Click);
            // 
            // btnStok
            // 
            this.btnStok.BorderRadius = 10;
            this.btnStok.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnStok.IconGlyph = "▣";
            this.btnStok.Location = new System.Drawing.Point(14, 332);
            this.btnStok.Name = "btnStok";
            this.btnStok.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnStok.Size = new System.Drawing.Size(202, 42);
            this.btnStok.TabIndex = 7;
            this.btnStok.Text = "Stok Yönetimi";
            this.btnStok.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnStok.Click += new System.EventHandler(this.btnStok_Click);
            // 
            // btnMusteriler
            // 
            this.btnMusteriler.BorderRadius = 10;
            this.btnMusteriler.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnMusteriler.IconGlyph = "◉";
            this.btnMusteriler.Location = new System.Drawing.Point(14, 380);
            this.btnMusteriler.Name = "btnMusteriler";
            this.btnMusteriler.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnMusteriler.Size = new System.Drawing.Size(202, 42);
            this.btnMusteriler.TabIndex = 8;
            this.btnMusteriler.Text = "Müşteriler";
            this.btnMusteriler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnMusteriler.Click += new System.EventHandler(this.btnMusteriler_Click);
            // 
            // btnRaporlar
            // 
            this.btnRaporlar.BorderRadius = 10;
            this.btnRaporlar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRaporlar.IconGlyph = "▥";
            this.btnRaporlar.Location = new System.Drawing.Point(14, 428);
            this.btnRaporlar.Name = "btnRaporlar";
            this.btnRaporlar.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnRaporlar.Size = new System.Drawing.Size(202, 42);
            this.btnRaporlar.TabIndex = 9;
            this.btnRaporlar.Text = "Raporlar";
            this.btnRaporlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRaporlar.Click += new System.EventHandler(this.btnRaporlar_Click);
            // 
            // btnAyarlar
            // 
            this.btnAyarlar.BorderRadius = 10;
            this.btnAyarlar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAyarlar.IconGlyph = "⚙";
            this.btnAyarlar.Location = new System.Drawing.Point(14, 476);
            this.btnAyarlar.Name = "btnAyarlar";
            this.btnAyarlar.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnAyarlar.Size = new System.Drawing.Size(202, 42);
            this.btnAyarlar.TabIndex = 10;
            this.btnAyarlar.Text = "Ayarlar";
            this.btnAyarlar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAyarlar.Click += new System.EventHandler(this.btnAyarlar_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCikis.BorderRadius = 10;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCikis.IconGlyph = "↪";
            this.btnCikis.Location = new System.Drawing.Point(14, 650);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Padding = new System.Windows.Forms.Padding(12, 0, 8, 0);
            this.btnCikis.Size = new System.Drawing.Size(202, 38);
            this.btnCikis.TabIndex = 11;
            this.btnCikis.Text = "Çıkış Yap";
            this.btnCikis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // lblSlogan
            // 
            this.lblSlogan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSlogan.AutoSize = false;
            this.lblSlogan.BackColor = System.Drawing.Color.Transparent;
            this.lblSlogan.Font = new System.Drawing.Font("Georgia", 8.5F, System.Drawing.FontStyle.Italic);
            this.lblSlogan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(213)))), ((int)(((byte)(196)))));
            this.lblSlogan.Location = new System.Drawing.Point(18, 708);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Size = new System.Drawing.Size(194, 36);
            this.lblSlogan.TabIndex = 12;
            this.lblSlogan.Text = "\"Güzellik, her detayında başlar.\"";
            this.lblSlogan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlUst
            // 
            this.pnlUst.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(247)))));
            this.pnlUst.Controls.Add(this.pnlProfil);
            this.pnlUst.Controls.Add(this.badgeBaglanti);
            this.pnlUst.Controls.Add(this.btnBildirim);
            this.pnlUst.Controls.Add(this.txtGlobalAra);
            this.pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUst.Location = new System.Drawing.Point(230, 0);
            this.pnlUst.Name = "pnlUst";
            this.pnlUst.Size = new System.Drawing.Size(1050, 68);
            this.pnlUst.TabIndex = 1;
            // 
            // txtGlobalAra
            // 
            this.txtGlobalAra.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(223)))), ((int)(((byte)(213)))));
            this.txtGlobalAra.BorderRadius = 12;
            this.txtGlobalAra.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(242)))), ((int)(((byte)(236)))));
            this.txtGlobalAra.FocusBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(160)))), ((int)(((byte)(89)))));
            this.txtGlobalAra.Location = new System.Drawing.Point(24, 16);
            this.txtGlobalAra.Name = "txtGlobalAra";
            this.txtGlobalAra.PlaceholderText = "Ürün, müşteri veya sipariş ara...";
            this.txtGlobalAra.ShowSearchIcon = true;
            this.txtGlobalAra.Size = new System.Drawing.Size(360, 36);
            this.txtGlobalAra.TabIndex = 0;
            this.txtGlobalAra.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGlobalAra_KeyDown);
            // 
            // btnBildirim
            // 
            this.btnBildirim.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBildirim.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(223)))), ((int)(((byte)(213)))));
            this.btnBildirim.BorderRadius = 10;
            this.btnBildirim.BorderThickness = 1F;
            this.btnBildirim.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(242)))), ((int)(((byte)(236)))));
            this.btnBildirim.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(17)))), ((int)(((byte)(26)))));
            this.btnBildirim.HoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(213)))), ((int)(((byte)(196)))));
            this.btnBildirim.Location = new System.Drawing.Point(626, 16);
            this.btnBildirim.Name = "btnBildirim";
            this.btnBildirim.Size = new System.Drawing.Size(112, 36);
            this.btnBildirim.TabIndex = 1;
            this.btnBildirim.Text = "🔔 0 Uyarı";
            this.btnBildirim.Click += new System.EventHandler(this.btnBildirim_Click);
            // 
            // badgeBaglanti
            // 
            this.badgeBaglanti.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.badgeBaglanti.BadgeFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(243)))), ((int)(((byte)(234)))));
            this.badgeBaglanti.BadgeTextColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(107)))), ((int)(((byte)(71)))));
            this.badgeBaglanti.Location = new System.Drawing.Point(748, 22);
            this.badgeBaglanti.Name = "badgeBaglanti";
            this.badgeBaglanti.Size = new System.Drawing.Size(96, 24);
            this.badgeBaglanti.TabIndex = 2;
            this.badgeBaglanti.Text = "● SQL Bağlı";
            // 
            // pnlProfil
            // 
            this.pnlProfil.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlProfil.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(223)))), ((int)(((byte)(213)))));
            this.pnlProfil.BorderRadius = 12;
            this.pnlProfil.Controls.Add(this.lblKullaniciRol);
            this.pnlProfil.Controls.Add(this.lblKullaniciAd);
            this.pnlProfil.Controls.Add(this.pnlAvatar);
            this.pnlProfil.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(242)))), ((int)(((byte)(236)))));
            this.pnlProfil.Location = new System.Drawing.Point(854, 12);
            this.pnlProfil.Name = "pnlProfil";
            this.pnlProfil.Size = new System.Drawing.Size(174, 44);
            this.pnlProfil.TabIndex = 3;
            // 
            // pnlAvatar
            // 
            this.pnlAvatar.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(160)))), ((int)(((byte)(89)))));
            this.pnlAvatar.BorderRadius = 16;
            this.pnlAvatar.Controls.Add(this.lblAvatar);
            this.pnlAvatar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(17)))), ((int)(((byte)(26)))));
            this.pnlAvatar.Location = new System.Drawing.Point(7, 6);
            this.pnlAvatar.Name = "pnlAvatar";
            this.pnlAvatar.Size = new System.Drawing.Size(32, 32);
            this.pnlAvatar.TabIndex = 0;
            // 
            // lblAvatar
            // 
            this.lblAvatar.BackColor = System.Drawing.Color.Transparent;
            this.lblAvatar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblAvatar.Font = new System.Drawing.Font("Georgia", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAvatar.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(213)))), ((int)(((byte)(196)))));
            this.lblAvatar.Location = new System.Drawing.Point(0, 0);
            this.lblAvatar.Name = "lblAvatar";
            this.lblAvatar.Size = new System.Drawing.Size(32, 32);
            this.lblAvatar.TabIndex = 0;
            this.lblAvatar.Text = "BY";
            this.lblAvatar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKullaniciAd
            // 
            this.lblKullaniciAd.AutoSize = true;
            this.lblKullaniciAd.BackColor = System.Drawing.Color.Transparent;
            this.lblKullaniciAd.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);
            this.lblKullaniciAd.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(30)))), ((int)(((byte)(27)))));
            this.lblKullaniciAd.Location = new System.Drawing.Point(45, 5);
            this.lblKullaniciAd.Name = "lblKullaniciAd";
            this.lblKullaniciAd.Size = new System.Drawing.Size(90, 17);
            this.lblKullaniciAd.TabIndex = 1;
            this.lblKullaniciAd.Text = "Büşra Yavuz";
            // 
            // lblKullaniciRol
            // 
            this.lblKullaniciRol.AutoSize = true;
            this.lblKullaniciRol.BackColor = System.Drawing.Color.Transparent;
            this.lblKullaniciRol.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblKullaniciRol.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(101)))), ((int)(((byte)(96)))));
            this.lblKullaniciRol.Location = new System.Drawing.Point(46, 22);
            this.lblKullaniciRol.Name = "lblKullaniciRol";
            this.lblKullaniciRol.Size = new System.Drawing.Size(58, 15);
            this.lblKullaniciRol.TabIndex = 2;
            this.lblKullaniciRol.Text = "Yönetici";
            // 
            // pnlIcerik
            // 
            this.pnlIcerik.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(242)))), ((int)(((byte)(236)))));
            this.pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlIcerik.Location = new System.Drawing.Point(230, 68);
            this.pnlIcerik.Name = "pnlIcerik";
            this.pnlIcerik.Size = new System.Drawing.Size(1050, 692);
            this.pnlIcerik.TabIndex = 2;
            // 
            // FrmAna
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(242)))), ((int)(((byte)(236)))));
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.Controls.Add(this.pnlIcerik);
            this.Controls.Add(this.pnlUst);
            this.Controls.Add(this.pnlMenu);
            this.MinimumSize = new System.Drawing.Size(1120, 680);
            this.Name = "FrmAna";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GlowStore — Kozmetik Mağazası Yönetim Otomasyonu";
            this.pnlMenu.ResumeLayout(false);
            this.pnlMenu.PerformLayout();
            this.pnlUst.ResumeLayout(false);
            this.pnlProfil.ResumeLayout(false);
            this.pnlProfil.PerformLayout();
            this.pnlAvatar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblMarkaAlt;
        private GlowStore.RoundedButton btnAnaSayfa;
        private GlowStore.RoundedButton btnUrunler;
        private GlowStore.RoundedButton btnKategoriler;
        private GlowStore.RoundedButton btnTedarikciler;
        private GlowStore.RoundedButton btnSatis;
        private GlowStore.RoundedButton btnStok;
        private GlowStore.RoundedButton btnMusteriler;
        private GlowStore.RoundedButton btnRaporlar;
        private GlowStore.RoundedButton btnAyarlar;
        private GlowStore.RoundedButton btnCikis;
        private System.Windows.Forms.Label lblSlogan;
        private System.Windows.Forms.Panel pnlUst;
        private GlowStore.ModernTextBox txtGlobalAra;
        private GlowStore.RoundedButton btnBildirim;
        private GlowStore.StatusBadge badgeBaglanti;
        private GlowStore.RoundedPanel pnlProfil;
        private GlowStore.RoundedPanel pnlAvatar;
        private System.Windows.Forms.Label lblAvatar;
        private System.Windows.Forms.Label lblKullaniciAd;
        private System.Windows.Forms.Label lblKullaniciRol;
        private System.Windows.Forms.Panel pnlIcerik;
    }
}
