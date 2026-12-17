namespace GlowStore
{
    partial class FrmAnaSayfa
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
            this.pnlRoot = new System.Windows.Forms.Panel();
            this.tlpAlt = new System.Windows.Forms.TableLayoutPanel();
            this.pnlHizliKart = new GlowStore.RoundedPanel();
            this.btnHizliRapor = new GlowStore.RoundedButton();
            this.btnHizliMusteri = new GlowStore.RoundedButton();
            this.btnHizliSiparis = new GlowStore.RoundedButton();
            this.btnHizliUrun = new GlowStore.RoundedButton();
            this.lblHizliAlt = new System.Windows.Forms.Label();
            this.lblHizliBaslik = new System.Windows.Forms.Label();
            this.pnlStokKart = new GlowStore.RoundedPanel();
            this.pnlDonutLegend = new System.Windows.Forms.Panel();
            this.donutStok = new GlowStore.DonutChart();
            this.lblStokBaslik = new System.Windows.Forms.Label();
            this.pnlSiparislerKart = new GlowStore.RoundedPanel();
            this.dgvSonSiparisler = new System.Windows.Forms.DataGridView();
            this.lblSiparisBaslik = new System.Windows.Forms.Label();
            this.tlpOrta = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCokSatanKart = new GlowStore.RoundedPanel();
            this.pnlCokSatanListe = new System.Windows.Forms.Panel();
            this.lnkTumunuGor = new System.Windows.Forms.LinkLabel();
            this.lblCokSatanBaslik = new System.Windows.Forms.Label();
            this.pnlGrafikKart = new GlowStore.RoundedPanel();
            this.splineSatis = new GlowStore.SplineAreaChart();
            this.btn1Y = new GlowStore.RoundedButton();
            this.btn3A = new GlowStore.RoundedButton();
            this.btn30G = new GlowStore.RoundedButton();
            this.btn7G = new GlowStore.RoundedButton();
            this.lblGrafikBaslik = new System.Windows.Forms.Label();
            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.pnlKpiStok = new GlowStore.RoundedPanel();
            this.lblKpiStokDelta = new System.Windows.Forms.Label();
            this.lblKpiStokDeger = new System.Windows.Forms.Label();
            this.lblKpiStokBaslik = new System.Windows.Forms.Label();
            this.lblKpiStokIkon = new System.Windows.Forms.Label();
            this.pnlKpiMusteri = new GlowStore.RoundedPanel();
            this.lblKpiMusteriDelta = new System.Windows.Forms.Label();
            this.lblKpiMusteriDeger = new System.Windows.Forms.Label();
            this.lblKpiMusteriBaslik = new System.Windows.Forms.Label();
            this.lblKpiMusteriIkon = new System.Windows.Forms.Label();
            this.pnlKpiCiro = new GlowStore.RoundedPanel();
            this.lblKpiCiroDelta = new System.Windows.Forms.Label();
            this.lblKpiCiroDeger = new System.Windows.Forms.Label();
            this.lblKpiCiroBaslik = new System.Windows.Forms.Label();
            this.lblKpiCiroIkon = new System.Windows.Forms.Label();
            this.pnlKpiSiparis = new GlowStore.RoundedPanel();
            this.lblKpiSiparisDelta = new System.Windows.Forms.Label();
            this.lblKpiSiparisDeger = new System.Windows.Forms.Label();
            this.lblKpiSiparisBaslik = new System.Windows.Forms.Label();
            this.lblKpiSiparisIkon = new System.Windows.Forms.Label();
            this.pnlBanner = new GlowStore.RoundedPanel();
            this.btnBannerVitrin = new GlowStore.RoundedButton();
            this.btnBannerHizli = new GlowStore.RoundedButton();
            this.lblBannerAlt = new System.Windows.Forms.Label();
            this.lblBannerBaslik = new System.Windows.Forms.Label();
            this.pnlRoot.SuspendLayout();
            this.tlpAlt.SuspendLayout();
            this.pnlHizliKart.SuspendLayout();
            this.pnlStokKart.SuspendLayout();
            this.pnlSiparislerKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonSiparisler)).BeginInit();
            this.tlpOrta.SuspendLayout();
            this.pnlCokSatanKart.SuspendLayout();
            this.pnlGrafikKart.SuspendLayout();
            this.tlpKpi.SuspendLayout();
            this.pnlKpiStok.SuspendLayout();
            this.pnlKpiMusteri.SuspendLayout();
            this.pnlKpiCiro.SuspendLayout();
            this.pnlKpiSiparis.SuspendLayout();
            this.pnlBanner.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRoot
            // 
            this.pnlRoot.AutoScroll = true;
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(242)))), ((int)(((byte)(236)))));
            this.pnlRoot.Controls.Add(this.tlpAlt);
            this.pnlRoot.Controls.Add(this.tlpOrta);
            this.pnlRoot.Controls.Add(this.tlpKpi);
            this.pnlRoot.Controls.Add(this.pnlBanner);
            this.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoot.Location = new System.Drawing.Point(0, 0);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(20, 14, 20, 16);
            this.pnlRoot.Size = new System.Drawing.Size(1050, 692);
            this.pnlRoot.TabIndex = 0;
            // 
            // pnlBanner
            // 
            this.pnlBanner.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(204)))), ((int)(((byte)(184)))));
            this.pnlBanner.BorderRadius = 14;
            this.pnlBanner.Controls.Add(this.btnBannerVitrin);
            this.pnlBanner.Controls.Add(this.btnBannerHizli);
            this.pnlBanner.Controls.Add(this.lblBannerAlt);
            this.pnlBanner.Controls.Add(this.lblBannerBaslik);
            this.pnlBanner.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBanner.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(251)))), ((int)(((byte)(247)))));
            this.pnlBanner.GradientAngle = 15F;
            this.pnlBanner.GradientEndColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(219)))), ((int)(((byte)(204)))));
            this.pnlBanner.Location = new System.Drawing.Point(20, 14);
            this.pnlBanner.Name = "pnlBanner";
            this.pnlBanner.Size = new System.Drawing.Size(1010, 78);
            this.pnlBanner.TabIndex = 0;
            // 
            // lblBannerBaslik
            // 
            this.lblBannerBaslik.AutoSize = true;
            this.lblBannerBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblBannerBaslik.Font = new System.Drawing.Font("Georgia", 15F, System.Drawing.FontStyle.Bold);
            this.lblBannerBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(17)))), ((int)(((byte)(26)))));
            this.lblBannerBaslik.Location = new System.Drawing.Point(22, 13);
            this.lblBannerBaslik.Name = "lblBannerBaslik";
            this.lblBannerBaslik.Size = new System.Drawing.Size(195, 29);
            this.lblBannerBaslik.TabIndex = 0;
            this.lblBannerBaslik.Text = "Merhaba Büşra";
            // 
            // lblBannerAlt
            // 
            this.lblBannerAlt.AutoSize = true;
            this.lblBannerAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblBannerAlt.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblBannerAlt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(122)))), ((int)(((byte)(101)))), ((int)(((byte)(96)))));
            this.lblBannerAlt.Location = new System.Drawing.Point(24, 46);
            this.lblBannerAlt.Name = "lblBannerAlt";
            this.lblBannerAlt.Size = new System.Drawing.Size(440, 20);
            this.lblBannerAlt.TabIndex = 1;
            this.lblBannerAlt.Text = "GlowStore mağaza performansınız, stok dengeniz ve güncel sipariş özetiniz.";
            // 
            // btnBannerVitrin
            // 
            this.btnBannerVitrin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBannerVitrin.BorderRadius = 10;
            this.btnBannerVitrin.Location = new System.Drawing.Point(658, 20);
            this.btnBannerVitrin.Name = "btnBannerVitrin";
            this.btnBannerVitrin.Size = new System.Drawing.Size(156, 38);
            this.btnBannerVitrin.TabIndex = 2;
            this.btnBannerVitrin.Text = "Ürün Vitrini →";
            this.btnBannerVitrin.Click += new System.EventHandler(this.btnHizliUrun_Click);
            // 
            // btnBannerHizli
            // 
            this.btnBannerHizli.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBannerHizli.BorderRadius = 10;
            this.btnBannerHizli.Location = new System.Drawing.Point(824, 20);
            this.btnBannerHizli.Name = "btnBannerHizli";
            this.btnBannerHizli.Size = new System.Drawing.Size(162, 38);
            this.btnBannerHizli.TabIndex = 3;
            this.btnBannerHizli.Text = "Hızlı Erişim →";
            this.btnBannerHizli.Click += new System.EventHandler(this.btnHizliSiparis_Click);
            // 
            // tlpKpi
            // 
            this.tlpKpi.ColumnCount = 4;
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.Controls.Add(this.pnlKpiSiparis, 0, 0);
            this.tlpKpi.Controls.Add(this.pnlKpiCiro, 1, 0);
            this.tlpKpi.Controls.Add(this.pnlKpiMusteri, 2, 0);
            this.tlpKpi.Controls.Add(this.pnlKpiStok, 3, 0);
            this.tlpKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKpi.Location = new System.Drawing.Point(20, 92);
            this.tlpKpi.Name = "tlpKpi";
            this.tlpKpi.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpi.Size = new System.Drawing.Size(1010, 108);
            this.tlpKpi.TabIndex = 1;
            // 
            // pnlKpiSiparis
            // 
            this.pnlKpiSiparis.BorderRadius = 14;
            this.pnlKpiSiparis.Controls.Add(this.lblKpiSiparisIkon);
            this.pnlKpiSiparis.Controls.Add(this.lblKpiSiparisDelta);
            this.pnlKpiSiparis.Controls.Add(this.lblKpiSiparisDeger);
            this.pnlKpiSiparis.Controls.Add(this.lblKpiSiparisBaslik);
            this.pnlKpiSiparis.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiSiparis.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlKpiSiparis.Name = "pnlKpiSiparis";
            this.pnlKpiSiparis.TabIndex = 0;
            // 
            // lblKpiSiparisBaslik
            // 
            this.lblKpiSiparisBaslik.AutoSize = true;
            this.lblKpiSiparisBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiSiparisBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiSiparisBaslik.Location = new System.Drawing.Point(16, 14);
            this.lblKpiSiparisBaslik.Name = "lblKpiSiparisBaslik";
            this.lblKpiSiparisBaslik.Size = new System.Drawing.Size(115, 19);
            this.lblKpiSiparisBaslik.TabIndex = 0;
            this.lblKpiSiparisBaslik.Text = "Toplam Sipariş";
            // 
            // lblKpiSiparisDeger
            // 
            this.lblKpiSiparisDeger.AutoSize = true;
            this.lblKpiSiparisDeger.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiSiparisDeger.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiSiparisDeger.Location = new System.Drawing.Point(16, 36);
            this.lblKpiSiparisDeger.Name = "lblKpiSiparisDeger";
            this.lblKpiSiparisDeger.Size = new System.Drawing.Size(45, 38);
            this.lblKpiSiparisDeger.TabIndex = 1;
            this.lblKpiSiparisDeger.Text = "0";
            // 
            // lblKpiSiparisDelta
            // 
            this.lblKpiSiparisDelta.AutoSize = true;
            this.lblKpiSiparisDelta.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiSiparisDelta.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiSiparisDelta.Location = new System.Drawing.Point(16, 74);
            this.lblKpiSiparisDelta.Name = "lblKpiSiparisDelta";
            this.lblKpiSiparisDelta.Size = new System.Drawing.Size(120, 17);
            this.lblKpiSiparisDelta.TabIndex = 2;
            this.lblKpiSiparisDelta.Text = "↗ +14,2% dönem artışı";
            // 
            // lblKpiSiparisIkon
            // 
            this.lblKpiSiparisIkon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKpiSiparisIkon.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiSiparisIkon.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblKpiSiparisIkon.Location = new System.Drawing.Point(194, 12);
            this.lblKpiSiparisIkon.Name = "lblKpiSiparisIkon";
            this.lblKpiSiparisIkon.Size = new System.Drawing.Size(34, 30);
            this.lblKpiSiparisIkon.TabIndex = 3;
            this.lblKpiSiparisIkon.Text = "✧";
            this.lblKpiSiparisIkon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlKpiCiro
            // 
            this.pnlKpiCiro.BorderRadius = 14;
            this.pnlKpiCiro.Controls.Add(this.lblKpiCiroIkon);
            this.pnlKpiCiro.Controls.Add(this.lblKpiCiroDelta);
            this.pnlKpiCiro.Controls.Add(this.lblKpiCiroDeger);
            this.pnlKpiCiro.Controls.Add(this.lblKpiCiroBaslik);
            this.pnlKpiCiro.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiCiro.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.pnlKpiCiro.Name = "pnlKpiCiro";
            this.pnlKpiCiro.TabIndex = 1;
            // 
            // lblKpiCiroBaslik
            // 
            this.lblKpiCiroBaslik.AutoSize = true;
            this.lblKpiCiroBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiCiroBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiCiroBaslik.Location = new System.Drawing.Point(16, 14);
            this.lblKpiCiroBaslik.Name = "lblKpiCiroBaslik";
            this.lblKpiCiroBaslik.Size = new System.Drawing.Size(95, 19);
            this.lblKpiCiroBaslik.TabIndex = 0;
            this.lblKpiCiroBaslik.Text = "Toplam Ciro";
            // 
            // lblKpiCiroDeger
            // 
            this.lblKpiCiroDeger.AutoSize = true;
            this.lblKpiCiroDeger.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiCiroDeger.Font = new System.Drawing.Font("Segoe UI", 17.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiCiroDeger.Location = new System.Drawing.Point(16, 37);
            this.lblKpiCiroDeger.Name = "lblKpiCiroDeger";
            this.lblKpiCiroDeger.Size = new System.Drawing.Size(110, 35);
            this.lblKpiCiroDeger.TabIndex = 1;
            this.lblKpiCiroDeger.Text = "0,00 ₺";
            // 
            // lblKpiCiroDelta
            // 
            this.lblKpiCiroDelta.AutoSize = true;
            this.lblKpiCiroDelta.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiCiroDelta.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiCiroDelta.Location = new System.Drawing.Point(16, 74);
            this.lblKpiCiroDelta.Name = "lblKpiCiroDelta";
            this.lblKpiCiroDelta.Size = new System.Drawing.Size(120, 17);
            this.lblKpiCiroDelta.TabIndex = 2;
            this.lblKpiCiroDelta.Text = "↗ +18,4% büyüme";
            // 
            // lblKpiCiroIkon
            // 
            this.lblKpiCiroIkon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKpiCiroIkon.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiCiroIkon.Font = new System.Drawing.Font("Georgia", 13F, System.Drawing.FontStyle.Bold);
            this.lblKpiCiroIkon.Location = new System.Drawing.Point(194, 12);
            this.lblKpiCiroIkon.Name = "lblKpiCiroIkon";
            this.lblKpiCiroIkon.Size = new System.Drawing.Size(34, 30);
            this.lblKpiCiroIkon.TabIndex = 3;
            this.lblKpiCiroIkon.Text = "₺";
            this.lblKpiCiroIkon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlKpiMusteri
            // 
            this.pnlKpiMusteri.BorderRadius = 14;
            this.pnlKpiMusteri.Controls.Add(this.lblKpiMusteriIkon);
            this.pnlKpiMusteri.Controls.Add(this.lblKpiMusteriDelta);
            this.pnlKpiMusteri.Controls.Add(this.lblKpiMusteriDeger);
            this.pnlKpiMusteri.Controls.Add(this.lblKpiMusteriBaslik);
            this.pnlKpiMusteri.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiMusteri.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.pnlKpiMusteri.Name = "pnlKpiMusteri";
            this.pnlKpiMusteri.TabIndex = 2;
            // 
            // lblKpiMusteriBaslik
            // 
            this.lblKpiMusteriBaslik.AutoSize = true;
            this.lblKpiMusteriBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiMusteriBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiMusteriBaslik.Location = new System.Drawing.Point(16, 14);
            this.lblKpiMusteriBaslik.Name = "lblKpiMusteriBaslik";
            this.lblKpiMusteriBaslik.Size = new System.Drawing.Size(110, 19);
            this.lblKpiMusteriBaslik.TabIndex = 0;
            this.lblKpiMusteriBaslik.Text = "Aktif Müşteri";
            // 
            // lblKpiMusteriDeger
            // 
            this.lblKpiMusteriDeger.AutoSize = true;
            this.lblKpiMusteriDeger.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiMusteriDeger.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiMusteriDeger.Location = new System.Drawing.Point(16, 36);
            this.lblKpiMusteriDeger.Name = "lblKpiMusteriDeger";
            this.lblKpiMusteriDeger.Size = new System.Drawing.Size(45, 38);
            this.lblKpiMusteriDeger.TabIndex = 1;
            this.lblKpiMusteriDeger.Text = "0";
            // 
            // lblKpiMusteriDelta
            // 
            this.lblKpiMusteriDelta.AutoSize = true;
            this.lblKpiMusteriDelta.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiMusteriDelta.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiMusteriDelta.Location = new System.Drawing.Point(16, 74);
            this.lblKpiMusteriDelta.Name = "lblKpiMusteriDelta";
            this.lblKpiMusteriDelta.Size = new System.Drawing.Size(120, 17);
            this.lblKpiMusteriDelta.TabIndex = 2;
            this.lblKpiMusteriDelta.Text = "↗ +26,7% yeni kayıt";
            // 
            // lblKpiMusteriIkon
            // 
            this.lblKpiMusteriIkon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKpiMusteriIkon.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiMusteriIkon.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblKpiMusteriIkon.Location = new System.Drawing.Point(194, 12);
            this.lblKpiMusteriIkon.Name = "lblKpiMusteriIkon";
            this.lblKpiMusteriIkon.Size = new System.Drawing.Size(34, 30);
            this.lblKpiMusteriIkon.TabIndex = 3;
            this.lblKpiMusteriIkon.Text = "◉";
            this.lblKpiMusteriIkon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlKpiStok
            // 
            this.pnlKpiStok.BorderRadius = 14;
            this.pnlKpiStok.Controls.Add(this.lblKpiStokIkon);
            this.pnlKpiStok.Controls.Add(this.lblKpiStokDelta);
            this.pnlKpiStok.Controls.Add(this.lblKpiStokDeger);
            this.pnlKpiStok.Controls.Add(this.lblKpiStokBaslik);
            this.pnlKpiStok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlKpiStok.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlKpiStok.Name = "pnlKpiStok";
            this.pnlKpiStok.TabIndex = 3;
            // 
            // lblKpiStokBaslik
            // 
            this.lblKpiStokBaslik.AutoSize = true;
            this.lblKpiStokBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiStokBaslik.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiStokBaslik.Location = new System.Drawing.Point(16, 14);
            this.lblKpiStokBaslik.Name = "lblKpiStokBaslik";
            this.lblKpiStokBaslik.Size = new System.Drawing.Size(95, 19);
            this.lblKpiStokBaslik.TabIndex = 0;
            this.lblKpiStokBaslik.Text = "Stokta Ürün";
            // 
            // lblKpiStokDeger
            // 
            this.lblKpiStokDeger.AutoSize = true;
            this.lblKpiStokDeger.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiStokDeger.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblKpiStokDeger.Location = new System.Drawing.Point(16, 36);
            this.lblKpiStokDeger.Name = "lblKpiStokDeger";
            this.lblKpiStokDeger.Size = new System.Drawing.Size(45, 38);
            this.lblKpiStokDeger.TabIndex = 1;
            this.lblKpiStokDeger.Text = "0";
            // 
            // lblKpiStokDelta
            // 
            this.lblKpiStokDelta.AutoSize = true;
            this.lblKpiStokDelta.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiStokDelta.Font = new System.Drawing.Font("Segoe UI Semibold", 8F, System.Drawing.FontStyle.Bold);
            this.lblKpiStokDelta.Location = new System.Drawing.Point(16, 74);
            this.lblKpiStokDelta.Name = "lblKpiStokDelta";
            this.lblKpiStokDelta.Size = new System.Drawing.Size(130, 17);
            this.lblKpiStokDelta.TabIndex = 2;
            this.lblKpiStokDelta.Text = "0 ürün kritik seviyede";
            // 
            // lblKpiStokIkon
            // 
            this.lblKpiStokIkon.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblKpiStokIkon.BackColor = System.Drawing.Color.Transparent;
            this.lblKpiStokIkon.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.lblKpiStokIkon.Location = new System.Drawing.Point(194, 12);
            this.lblKpiStokIkon.Name = "lblKpiStokIkon";
            this.lblKpiStokIkon.Size = new System.Drawing.Size(34, 30);
            this.lblKpiStokIkon.TabIndex = 3;
            this.lblKpiStokIkon.Text = "▣";
            this.lblKpiStokIkon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tlpOrta
            // 
            this.tlpOrta.ColumnCount = 2;
            this.tlpOrta.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.tlpOrta.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.tlpOrta.Controls.Add(this.pnlGrafikKart, 0, 0);
            this.tlpOrta.Controls.Add(this.pnlCokSatanKart, 1, 0);
            this.tlpOrta.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpOrta.Location = new System.Drawing.Point(20, 200);
            this.tlpOrta.Name = "tlpOrta";
            this.tlpOrta.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tlpOrta.RowCount = 1;
            this.tlpOrta.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpOrta.Size = new System.Drawing.Size(1010, 240);
            this.tlpOrta.TabIndex = 2;
            // 
            // pnlGrafikKart
            // 
            this.pnlGrafikKart.BorderRadius = 14;
            this.pnlGrafikKart.Controls.Add(this.splineSatis);
            this.pnlGrafikKart.Controls.Add(this.btn1Y);
            this.pnlGrafikKart.Controls.Add(this.btn3A);
            this.pnlGrafikKart.Controls.Add(this.btn30G);
            this.pnlGrafikKart.Controls.Add(this.btn7G);
            this.pnlGrafikKart.Controls.Add(this.lblGrafikBaslik);
            this.pnlGrafikKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrafikKart.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlGrafikKart.Name = "pnlGrafikKart";
            this.pnlGrafikKart.TabIndex = 0;
            // 
            // lblGrafikBaslik
            // 
            this.lblGrafikBaslik.AutoSize = true;
            this.lblGrafikBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblGrafikBaslik.Location = new System.Drawing.Point(18, 16);
            this.lblGrafikBaslik.Name = "lblGrafikBaslik";
            this.lblGrafikBaslik.Size = new System.Drawing.Size(130, 22);
            this.lblGrafikBaslik.TabIndex = 0;
            this.lblGrafikBaslik.Text = "Satış Grafiği";
            // 
            // btn7G
            // 
            this.btn7G.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn7G.BorderRadius = 8;
            this.btn7G.Location = new System.Drawing.Point(456, 13);
            this.btn7G.Name = "btn7G";
            this.btn7G.Size = new System.Drawing.Size(42, 26);
            this.btn7G.TabIndex = 1;
            this.btn7G.Text = "7G";
            this.btn7G.Click += new System.EventHandler(this.btn7G_Click);
            // 
            // btn30G
            // 
            this.btn30G.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn30G.BorderRadius = 8;
            this.btn30G.Location = new System.Drawing.Point(502, 13);
            this.btn30G.Name = "btn30G";
            this.btn30G.Size = new System.Drawing.Size(44, 26);
            this.btn30G.TabIndex = 2;
            this.btn30G.Text = "30G";
            this.btn30G.Click += new System.EventHandler(this.btn30G_Click);
            // 
            // btn3A
            // 
            this.btn3A.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn3A.BorderRadius = 8;
            this.btn3A.Location = new System.Drawing.Point(550, 13);
            this.btn3A.Name = "btn3A";
            this.btn3A.Size = new System.Drawing.Size(42, 26);
            this.btn3A.TabIndex = 3;
            this.btn3A.Text = "3A";
            this.btn3A.Click += new System.EventHandler(this.btn3A_Click);
            // 
            // btn1Y
            // 
            this.btn1Y.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn1Y.BorderRadius = 8;
            this.btn1Y.Location = new System.Drawing.Point(596, 13);
            this.btn1Y.Name = "btn1Y";
            this.btn1Y.Size = new System.Drawing.Size(42, 26);
            this.btn1Y.TabIndex = 4;
            this.btn1Y.Text = "1Y";
            this.btn1Y.Click += new System.EventHandler(this.btn1Y_Click);
            // 
            // splineSatis
            // 
            this.splineSatis.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splineSatis.Location = new System.Drawing.Point(12, 46);
            this.splineSatis.Name = "splineSatis";
            this.splineSatis.Size = new System.Drawing.Size(624, 172);
            this.splineSatis.TabIndex = 5;
            // 
            // pnlCokSatanKart
            // 
            this.pnlCokSatanKart.BorderRadius = 14;
            this.pnlCokSatanKart.Controls.Add(this.pnlCokSatanListe);
            this.pnlCokSatanKart.Controls.Add(this.lnkTumunuGor);
            this.pnlCokSatanKart.Controls.Add(this.lblCokSatanBaslik);
            this.pnlCokSatanKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCokSatanKart.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlCokSatanKart.Name = "pnlCokSatanKart";
            this.pnlCokSatanKart.TabIndex = 1;
            // 
            // lblCokSatanBaslik
            // 
            this.lblCokSatanBaslik.AutoSize = true;
            this.lblCokSatanBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblCokSatanBaslik.Location = new System.Drawing.Point(18, 16);
            this.lblCokSatanBaslik.Name = "lblCokSatanBaslik";
            this.lblCokSatanBaslik.Size = new System.Drawing.Size(175, 22);
            this.lblCokSatanBaslik.TabIndex = 0;
            this.lblCokSatanBaslik.Text = "En Çok Satan Ürünler";
            // 
            // lnkTumunuGor
            // 
            this.lnkTumunuGor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lnkTumunuGor.AutoSize = true;
            this.lnkTumunuGor.BackColor = System.Drawing.Color.Transparent;
            this.lnkTumunuGor.Font = new System.Drawing.Font("Segoe UI Semibold", 8.5F, System.Drawing.FontStyle.Bold);
            this.lnkTumunuGor.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.lnkTumunuGor.Location = new System.Drawing.Point(242, 18);
            this.lnkTumunuGor.Name = "lnkTumunuGor";
            this.lnkTumunuGor.Size = new System.Drawing.Size(88, 19);
            this.lnkTumunuGor.TabIndex = 1;
            this.lnkTumunuGor.TabStop = true;
            this.lnkTumunuGor.Text = "Tümünü Gör →";
            this.lnkTumunuGor.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkTumunuGor_LinkClicked);
            // 
            // pnlCokSatanListe
            // 
            this.pnlCokSatanListe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlCokSatanListe.BackColor = System.Drawing.Color.Transparent;
            this.pnlCokSatanListe.Location = new System.Drawing.Point(16, 46);
            this.pnlCokSatanListe.Name = "pnlCokSatanListe";
            this.pnlCokSatanListe.Size = new System.Drawing.Size(314, 172);
            this.pnlCokSatanListe.TabIndex = 2;
            // 
            // tlpAlt
            // 
            this.tlpAlt.ColumnCount = 3;
            this.tlpAlt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 44F));
            this.tlpAlt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32F));
            this.tlpAlt.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 24F));
            this.tlpAlt.Controls.Add(this.pnlSiparislerKart, 0, 0);
            this.tlpAlt.Controls.Add(this.pnlStokKart, 1, 0);
            this.tlpAlt.Controls.Add(this.pnlHizliKart, 2, 0);
            this.tlpAlt.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpAlt.Location = new System.Drawing.Point(20, 440);
            this.tlpAlt.Name = "tlpAlt";
            this.tlpAlt.Padding = new System.Windows.Forms.Padding(0, 12, 0, 0);
            this.tlpAlt.RowCount = 1;
            this.tlpAlt.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpAlt.Size = new System.Drawing.Size(1010, 236);
            this.tlpAlt.TabIndex = 3;
            // 
            // pnlSiparislerKart
            // 
            this.pnlSiparislerKart.BorderRadius = 14;
            this.pnlSiparislerKart.Controls.Add(this.dgvSonSiparisler);
            this.pnlSiparislerKart.Controls.Add(this.lblSiparisBaslik);
            this.pnlSiparislerKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSiparislerKart.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlSiparislerKart.Name = "pnlSiparislerKart";
            this.pnlSiparislerKart.TabIndex = 0;
            // 
            // lblSiparisBaslik
            // 
            this.lblSiparisBaslik.AutoSize = true;
            this.lblSiparisBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblSiparisBaslik.Location = new System.Drawing.Point(18, 14);
            this.lblSiparisBaslik.Name = "lblSiparisBaslik";
            this.lblSiparisBaslik.Size = new System.Drawing.Size(120, 22);
            this.lblSiparisBaslik.TabIndex = 0;
            this.lblSiparisBaslik.Text = "Son Siparişler";
            // 
            // dgvSonSiparisler
            // 
            this.dgvSonSiparisler.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvSonSiparisler.Location = new System.Drawing.Point(14, 42);
            this.dgvSonSiparisler.Name = "dgvSonSiparisler";
            this.dgvSonSiparisler.Size = new System.Drawing.Size(408, 170);
            this.dgvSonSiparisler.TabIndex = 1;
            // 
            // pnlStokKart
            // 
            this.pnlStokKart.BorderRadius = 14;
            this.pnlStokKart.Controls.Add(this.pnlDonutLegend);
            this.pnlStokKart.Controls.Add(this.donutStok);
            this.pnlStokKart.Controls.Add(this.lblStokBaslik);
            this.pnlStokKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlStokKart.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.pnlStokKart.Name = "pnlStokKart";
            this.pnlStokKart.TabIndex = 1;
            // 
            // lblStokBaslik
            // 
            this.lblStokBaslik.AutoSize = true;
            this.lblStokBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblStokBaslik.Location = new System.Drawing.Point(18, 14);
            this.lblStokBaslik.Name = "lblStokBaslik";
            this.lblStokBaslik.Size = new System.Drawing.Size(125, 22);
            this.lblStokBaslik.TabIndex = 0;
            this.lblStokBaslik.Text = "Stok Dağılımı";
            // 
            // donutStok
            // 
            this.donutStok.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.donutStok.Location = new System.Drawing.Point(10, 44);
            this.donutStok.Name = "donutStok";
            this.donutStok.Size = new System.Drawing.Size(148, 168);
            this.donutStok.TabIndex = 1;
            // 
            // pnlDonutLegend
            // 
            this.pnlDonutLegend.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlDonutLegend.BackColor = System.Drawing.Color.Transparent;
            this.pnlDonutLegend.Location = new System.Drawing.Point(162, 46);
            this.pnlDonutLegend.Name = "pnlDonutLegend";
            this.pnlDonutLegend.Size = new System.Drawing.Size(144, 164);
            this.pnlDonutLegend.TabIndex = 2;
            // 
            // pnlHizliKart
            // 
            this.pnlHizliKart.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(160)))), ((int)(((byte)(89)))));
            this.pnlHizliKart.BorderRadius = 14;
            this.pnlHizliKart.Controls.Add(this.btnHizliRapor);
            this.pnlHizliKart.Controls.Add(this.btnHizliMusteri);
            this.pnlHizliKart.Controls.Add(this.btnHizliSiparis);
            this.pnlHizliKart.Controls.Add(this.btnHizliUrun);
            this.pnlHizliKart.Controls.Add(this.lblHizliAlt);
            this.pnlHizliKart.Controls.Add(this.lblHizliBaslik);
            this.pnlHizliKart.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlHizliKart.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(17)))), ((int)(((byte)(26)))));
            this.pnlHizliKart.GradientAngle = 135F;
            this.pnlHizliKart.GradientEndColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(11)))), ((int)(((byte)(17)))));
            this.pnlHizliKart.Margin = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.pnlHizliKart.Name = "pnlHizliKart";
            this.pnlHizliKart.TabIndex = 2;
            // 
            // lblHizliBaslik
            // 
            this.lblHizliBaslik.AutoSize = true;
            this.lblHizliBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblHizliBaslik.Font = new System.Drawing.Font("Georgia", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblHizliBaslik.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(213)))), ((int)(((byte)(196)))));
            this.lblHizliBaslik.Location = new System.Drawing.Point(16, 14);
            this.lblHizliBaslik.Name = "lblHizliBaslik";
            this.lblHizliBaslik.Size = new System.Drawing.Size(120, 22);
            this.lblHizliBaslik.TabIndex = 0;
            this.lblHizliBaslik.Text = "Hızlı İşlemler";
            // 
            // lblHizliAlt
            // 
            this.lblHizliAlt.AutoSize = true;
            this.lblHizliAlt.BackColor = System.Drawing.Color.Transparent;
            this.lblHizliAlt.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblHizliAlt.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(160)))), ((int)(((byte)(89)))));
            this.lblHizliAlt.Location = new System.Drawing.Point(16, 38);
            this.lblHizliAlt.Name = "lblHizliAlt";
            this.lblHizliAlt.Size = new System.Drawing.Size(140, 17);
            this.lblHizliAlt.TabIndex = 1;
            this.lblHizliAlt.Text = "Tek tıkla modül kısayolları";
            // 
            // btnHizliUrun
            // 
            this.btnHizliUrun.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHizliUrun.BorderRadius = 9;
            this.btnHizliUrun.Location = new System.Drawing.Point(16, 62);
            this.btnHizliUrun.Name = "btnHizliUrun";
            this.btnHizliUrun.Size = new System.Drawing.Size(202, 32);
            this.btnHizliUrun.TabIndex = 2;
            this.btnHizliUrun.Text = "+ Yeni Ürün Ekle";
            this.btnHizliUrun.Click += new System.EventHandler(this.btnHizliUrun_Click);
            // 
            // btnHizliSiparis
            // 
            this.btnHizliSiparis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHizliSiparis.BorderRadius = 9;
            this.btnHizliSiparis.Location = new System.Drawing.Point(16, 100);
            this.btnHizliSiparis.Name = "btnHizliSiparis";
            this.btnHizliSiparis.Size = new System.Drawing.Size(202, 32);
            this.btnHizliSiparis.TabIndex = 3;
            this.btnHizliSiparis.Text = "✧ Sipariş Oluştur";
            this.btnHizliSiparis.Click += new System.EventHandler(this.btnHizliSiparis_Click);
            // 
            // btnHizliMusteri
            // 
            this.btnHizliMusteri.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHizliMusteri.BorderRadius = 9;
            this.btnHizliMusteri.Location = new System.Drawing.Point(16, 138);
            this.btnHizliMusteri.Name = "btnHizliMusteri";
            this.btnHizliMusteri.Size = new System.Drawing.Size(202, 32);
            this.btnHizliMusteri.TabIndex = 4;
            this.btnHizliMusteri.Text = "◉ Müşteri Ekle";
            this.btnHizliMusteri.Click += new System.EventHandler(this.btnHizliMusteri_Click);
            // 
            // btnHizliRapor
            // 
            this.btnHizliRapor.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnHizliRapor.BorderRadius = 9;
            this.btnHizliRapor.Location = new System.Drawing.Point(16, 176);
            this.btnHizliRapor.Name = "btnHizliRapor";
            this.btnHizliRapor.Size = new System.Drawing.Size(202, 32);
            this.btnHizliRapor.TabIndex = 5;
            this.btnHizliRapor.Text = "▥ Rapor Al →";
            this.btnHizliRapor.Click += new System.EventHandler(this.btnHizliRapor_Click);
            // 
            // FrmAnaSayfa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1050, 692);
            this.Controls.Add(this.pnlRoot);
            this.Name = "FrmAnaSayfa";
            this.Text = "Ana Sayfa";
            this.Load += new System.EventHandler(this.FrmAnaSayfa_Load);
            this.pnlRoot.ResumeLayout(false);
            this.tlpAlt.ResumeLayout(false);
            this.pnlHizliKart.ResumeLayout(false);
            this.pnlHizliKart.PerformLayout();
            this.pnlStokKart.ResumeLayout(false);
            this.pnlStokKart.PerformLayout();
            this.pnlSiparislerKart.ResumeLayout(false);
            this.pnlSiparislerKart.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSonSiparisler)).EndInit();
            this.tlpOrta.ResumeLayout(false);
            this.pnlCokSatanKart.ResumeLayout(false);
            this.pnlCokSatanKart.PerformLayout();
            this.pnlGrafikKart.ResumeLayout(false);
            this.pnlGrafikKart.PerformLayout();
            this.tlpKpi.ResumeLayout(false);
            this.pnlKpiStok.ResumeLayout(false);
            this.pnlKpiStok.PerformLayout();
            this.pnlKpiMusteri.ResumeLayout(false);
            this.pnlKpiMusteri.PerformLayout();
            this.pnlKpiCiro.ResumeLayout(false);
            this.pnlKpiCiro.PerformLayout();
            this.pnlKpiSiparis.ResumeLayout(false);
            this.pnlKpiSiparis.PerformLayout();
            this.pnlBanner.ResumeLayout(false);
            this.pnlBanner.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlRoot;
        private GlowStore.RoundedPanel pnlBanner;
        private System.Windows.Forms.Label lblBannerBaslik;
        private System.Windows.Forms.Label lblBannerAlt;
        private GlowStore.RoundedButton btnBannerVitrin;
        private GlowStore.RoundedButton btnBannerHizli;
        private System.Windows.Forms.TableLayoutPanel tlpKpi;
        private GlowStore.RoundedPanel pnlKpiSiparis;
        private System.Windows.Forms.Label lblKpiSiparisBaslik;
        private System.Windows.Forms.Label lblKpiSiparisDeger;
        private System.Windows.Forms.Label lblKpiSiparisDelta;
        private System.Windows.Forms.Label lblKpiSiparisIkon;
        private GlowStore.RoundedPanel pnlKpiCiro;
        private System.Windows.Forms.Label lblKpiCiroBaslik;
        private System.Windows.Forms.Label lblKpiCiroDeger;
        private System.Windows.Forms.Label lblKpiCiroDelta;
        private System.Windows.Forms.Label lblKpiCiroIkon;
        private GlowStore.RoundedPanel pnlKpiMusteri;
        private System.Windows.Forms.Label lblKpiMusteriBaslik;
        private System.Windows.Forms.Label lblKpiMusteriDeger;
        private System.Windows.Forms.Label lblKpiMusteriDelta;
        private System.Windows.Forms.Label lblKpiMusteriIkon;
        private GlowStore.RoundedPanel pnlKpiStok;
        private System.Windows.Forms.Label lblKpiStokBaslik;
        private System.Windows.Forms.Label lblKpiStokDeger;
        private System.Windows.Forms.Label lblKpiStokDelta;
        private System.Windows.Forms.Label lblKpiStokIkon;
        private System.Windows.Forms.TableLayoutPanel tlpOrta;
        private GlowStore.RoundedPanel pnlGrafikKart;
        private System.Windows.Forms.Label lblGrafikBaslik;
        private GlowStore.RoundedButton btn7G;
        private GlowStore.RoundedButton btn30G;
        private GlowStore.RoundedButton btn3A;
        private GlowStore.RoundedButton btn1Y;
        private GlowStore.SplineAreaChart splineSatis;
        private GlowStore.RoundedPanel pnlCokSatanKart;
        private System.Windows.Forms.Label lblCokSatanBaslik;
        private System.Windows.Forms.LinkLabel lnkTumunuGor;
        private System.Windows.Forms.Panel pnlCokSatanListe;
        private System.Windows.Forms.TableLayoutPanel tlpAlt;
        private GlowStore.RoundedPanel pnlSiparislerKart;
        private System.Windows.Forms.Label lblSiparisBaslik;
        private System.Windows.Forms.DataGridView dgvSonSiparisler;
        private GlowStore.RoundedPanel pnlStokKart;
        private System.Windows.Forms.Label lblStokBaslik;
        private GlowStore.DonutChart donutStok;
        private System.Windows.Forms.Panel pnlDonutLegend;
        private GlowStore.RoundedPanel pnlHizliKart;
        private System.Windows.Forms.Label lblHizliBaslik;
        private System.Windows.Forms.Label lblHizliAlt;
        private GlowStore.RoundedButton btnHizliUrun;
        private GlowStore.RoundedButton btnHizliSiparis;
        private GlowStore.RoundedButton btnHizliMusteri;
        private GlowStore.RoundedButton btnHizliRapor;
    }
}
