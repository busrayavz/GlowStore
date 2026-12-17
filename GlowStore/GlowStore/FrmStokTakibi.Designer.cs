namespace GlowStore
{
    partial class FrmStokTakibi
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
            this.pnlStokIslem = new GlowStore.RoundedPanel();
            this.btnYenile = new GlowStore.RoundedButton();
            this.btnStokGuncelle = new GlowStore.RoundedButton();
            this.nudKritikSeviye = new System.Windows.Forms.NumericUpDown();
            this.lblKritikSeviye = new System.Windows.Forms.Label();
            this.nudEklenecekAdet = new System.Windows.Forms.NumericUpDown();
            this.lblEklenecek = new System.Windows.Forms.Label();
            this.cmbUrun = new System.Windows.Forms.ComboBox();
            this.lblUrun = new System.Windows.Forms.Label();
            this.lblIslemBaslik = new System.Windows.Forms.Label();
            this.pnlTabKart = new GlowStore.RoundedPanel();
            this.tabStok = new System.Windows.Forms.TabControl();
            this.tabKritikUrunler = new System.Windows.Forms.TabPage();
            this.dgvKritikUrunler = new System.Windows.Forms.DataGridView();
            this.tabTumStoklar = new System.Windows.Forms.TabPage();
            this.dgvTumStoklar = new System.Windows.Forms.DataGridView();
            this.tabTriggerLog = new System.Windows.Forms.TabPage();
            this.dgvTriggerLog = new System.Windows.Forms.DataGridView();
            this.lblTriggerBilgi = new System.Windows.Forms.Label();
            this.pnlStokIslem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKritikSeviye)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEklenecekAdet)).BeginInit();
            this.pnlTabKart.SuspendLayout();
            this.tabStok.SuspendLayout();
            this.tabKritikUrunler.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKritikUrunler)).BeginInit();
            this.tabTumStoklar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumStoklar)).BeginInit();
            this.tabTriggerLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTriggerLog)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlStokIslem
            // 
            this.pnlStokIslem.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlStokIslem.Controls.Add(this.btnYenile);
            this.pnlStokIslem.Controls.Add(this.btnStokGuncelle);
            this.pnlStokIslem.Controls.Add(this.nudKritikSeviye);
            this.pnlStokIslem.Controls.Add(this.lblKritikSeviye);
            this.pnlStokIslem.Controls.Add(this.nudEklenecekAdet);
            this.pnlStokIslem.Controls.Add(this.lblEklenecek);
            this.pnlStokIslem.Controls.Add(this.cmbUrun);
            this.pnlStokIslem.Controls.Add(this.lblUrun);
            this.pnlStokIslem.Controls.Add(this.lblIslemBaslik);
            this.pnlStokIslem.Location = new System.Drawing.Point(20, 18);
            this.pnlStokIslem.Name = "pnlStokIslem";
            this.pnlStokIslem.Size = new System.Drawing.Size(1010, 124);
            this.pnlStokIslem.TabIndex = 0;
            // 
            // lblIslemBaslik
            // 
            this.lblIslemBaslik.AutoSize = true;
            this.lblIslemBaslik.BackColor = System.Drawing.Color.Transparent;
            this.lblIslemBaslik.Location = new System.Drawing.Point(18, 16);
            this.lblIslemBaslik.Name = "lblIslemBaslik";
            this.lblIslemBaslik.Size = new System.Drawing.Size(210, 22);
            this.lblIslemBaslik.TabIndex = 0;
            this.lblIslemBaslik.Text = "Hızlı Stok Girişi ve Seviye Güncelleme";
            // 
            // lblUrun
            // 
            this.lblUrun.AutoSize = true;
            this.lblUrun.BackColor = System.Drawing.Color.Transparent;
            this.lblUrun.Location = new System.Drawing.Point(18, 50);
            this.lblUrun.Name = "lblUrun";
            this.lblUrun.Size = new System.Drawing.Size(45, 17);
            this.lblUrun.TabIndex = 1;
            this.lblUrun.Text = "Ürün:";
            // 
            // cmbUrun
            // 
            this.cmbUrun.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrun.FormattingEnabled = true;
            this.cmbUrun.Location = new System.Drawing.Point(18, 72);
            this.cmbUrun.Name = "cmbUrun";
            this.cmbUrun.Size = new System.Drawing.Size(390, 24);
            this.cmbUrun.TabIndex = 2;
            this.cmbUrun.SelectedIndexChanged += new System.EventHandler(this.cmbUrun_SelectedIndexChanged);
            // 
            // lblEklenecek
            // 
            this.lblEklenecek.AutoSize = true;
            this.lblEklenecek.BackColor = System.Drawing.Color.Transparent;
            this.lblEklenecek.Location = new System.Drawing.Point(426, 50);
            this.lblEklenecek.Name = "lblEklenecek";
            this.lblEklenecek.Size = new System.Drawing.Size(130, 17);
            this.lblEklenecek.TabIndex = 3;
            this.lblEklenecek.Text = "Eklenecek / Düşülecek:";
            // 
            // nudEklenecekAdet
            // 
            this.nudEklenecekAdet.Location = new System.Drawing.Point(426, 72);
            this.nudEklenecekAdet.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudEklenecekAdet.Minimum = new decimal(new int[] { 10000, 0, 0, -2147483648 });
            this.nudEklenecekAdet.Name = "nudEklenecekAdet";
            this.nudEklenecekAdet.Size = new System.Drawing.Size(136, 24);
            this.nudEklenecekAdet.TabIndex = 4;
            this.nudEklenecekAdet.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblKritikSeviye
            // 
            this.lblKritikSeviye.AutoSize = true;
            this.lblKritikSeviye.BackColor = System.Drawing.Color.Transparent;
            this.lblKritikSeviye.Location = new System.Drawing.Point(580, 50);
            this.lblKritikSeviye.Name = "lblKritikSeviye";
            this.lblKritikSeviye.Size = new System.Drawing.Size(110, 17);
            this.lblKritikSeviye.TabIndex = 5;
            this.lblKritikSeviye.Text = "Kritik Seviye:";
            // 
            // nudKritikSeviye
            // 
            this.nudKritikSeviye.Location = new System.Drawing.Point(580, 72);
            this.nudKritikSeviye.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudKritikSeviye.Name = "nudKritikSeviye";
            this.nudKritikSeviye.Size = new System.Drawing.Size(118, 24);
            this.nudKritikSeviye.TabIndex = 6;
            this.nudKritikSeviye.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // btnStokGuncelle
            // 
            this.btnStokGuncelle.Location = new System.Drawing.Point(718, 64);
            this.btnStokGuncelle.Name = "btnStokGuncelle";
            this.btnStokGuncelle.Size = new System.Drawing.Size(172, 38);
            this.btnStokGuncelle.TabIndex = 7;
            this.btnStokGuncelle.Text = "Stok Güncelle";
            this.btnStokGuncelle.Click += new System.EventHandler(this.btnStokGuncelle_Click);
            // 
            // btnYenile
            // 
            this.btnYenile.Location = new System.Drawing.Point(900, 64);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(92, 38);
            this.btnYenile.TabIndex = 8;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // pnlTabKart
            // 
            this.pnlTabKart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlTabKart.Controls.Add(this.tabStok);
            this.pnlTabKart.Location = new System.Drawing.Point(20, 156);
            this.pnlTabKart.Name = "pnlTabKart";
            this.pnlTabKart.Padding = new System.Windows.Forms.Padding(14);
            this.pnlTabKart.Size = new System.Drawing.Size(1010, 516);
            this.pnlTabKart.TabIndex = 1;
            // 
            // tabStok
            // 
            this.tabStok.Controls.Add(this.tabKritikUrunler);
            this.tabStok.Controls.Add(this.tabTumStoklar);
            this.tabStok.Controls.Add(this.tabTriggerLog);
            this.tabStok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabStok.Location = new System.Drawing.Point(14, 14);
            this.tabStok.Name = "tabStok";
            this.tabStok.SelectedIndex = 0;
            this.tabStok.Size = new System.Drawing.Size(982, 488);
            this.tabStok.TabIndex = 0;
            // 
            // tabKritikUrunler
            // 
            this.tabKritikUrunler.Controls.Add(this.dgvKritikUrunler);
            this.tabKritikUrunler.Location = new System.Drawing.Point(4, 25);
            this.tabKritikUrunler.Name = "tabKritikUrunler";
            this.tabKritikUrunler.Padding = new System.Windows.Forms.Padding(10);
            this.tabKritikUrunler.Size = new System.Drawing.Size(974, 459);
            this.tabKritikUrunler.TabIndex = 0;
            this.tabKritikUrunler.Text = "Kritik Stoktaki Ürünler";
            // 
            // dgvKritikUrunler
            // 
            this.dgvKritikUrunler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvKritikUrunler.Location = new System.Drawing.Point(10, 10);
            this.dgvKritikUrunler.Name = "dgvKritikUrunler";
            this.dgvKritikUrunler.Size = new System.Drawing.Size(954, 439);
            this.dgvKritikUrunler.TabIndex = 0;
            this.dgvKritikUrunler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStok_CellClick);
            // 
            // tabTumStoklar
            // 
            this.tabTumStoklar.Controls.Add(this.dgvTumStoklar);
            this.tabTumStoklar.Location = new System.Drawing.Point(4, 25);
            this.tabTumStoklar.Name = "tabTumStoklar";
            this.tabTumStoklar.Padding = new System.Windows.Forms.Padding(10);
            this.tabTumStoklar.Size = new System.Drawing.Size(974, 459);
            this.tabTumStoklar.TabIndex = 1;
            this.tabTumStoklar.Text = "Tüm Ürün Stokları";
            // 
            // dgvTumStoklar
            // 
            this.dgvTumStoklar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTumStoklar.Location = new System.Drawing.Point(10, 10);
            this.dgvTumStoklar.Name = "dgvTumStoklar";
            this.dgvTumStoklar.Size = new System.Drawing.Size(954, 439);
            this.dgvTumStoklar.TabIndex = 0;
            this.dgvTumStoklar.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStok_CellClick);
            // 
            // tabTriggerLog
            // 
            this.tabTriggerLog.Controls.Add(this.dgvTriggerLog);
            this.tabTriggerLog.Controls.Add(this.lblTriggerBilgi);
            this.tabTriggerLog.Location = new System.Drawing.Point(4, 25);
            this.tabTriggerLog.Name = "tabTriggerLog";
            this.tabTriggerLog.Padding = new System.Windows.Forms.Padding(10);
            this.tabTriggerLog.Size = new System.Drawing.Size(974, 459);
            this.tabTriggerLog.TabIndex = 2;
            this.tabTriggerLog.Text = "Kritik Stok Uyarı Logları (Trigger)";
            // 
            // lblTriggerBilgi
            // 
            this.lblTriggerBilgi.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTriggerBilgi.Location = new System.Drawing.Point(10, 10);
            this.lblTriggerBilgi.Name = "lblTriggerBilgi";
            this.lblTriggerBilgi.Size = new System.Drawing.Size(954, 28);
            this.lblTriggerBilgi.TabIndex = 0;
            this.lblTriggerBilgi.Text = "Bu kayıtlar trg_Urunler_KritikStokKontrol tetikleyicisi tarafından otomatik olarak oluşturulur.";
            // 
            // dgvTriggerLog
            // 
            this.dgvTriggerLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvTriggerLog.Location = new System.Drawing.Point(10, 38);
            this.dgvTriggerLog.Name = "dgvTriggerLog";
            this.dgvTriggerLog.Size = new System.Drawing.Size(954, 411);
            this.dgvTriggerLog.TabIndex = 1;
            // 
            // FrmStokTakibi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1050, 692);
            this.Controls.Add(this.pnlTabKart);
            this.Controls.Add(this.pnlStokIslem);
            this.Name = "FrmStokTakibi";
            this.Text = "Stok Yönetimi";
            this.Load += new System.EventHandler(this.FrmStokTakibi_Load);
            this.pnlStokIslem.ResumeLayout(false);
            this.pnlStokIslem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudKritikSeviye)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEklenecekAdet)).EndInit();
            this.pnlTabKart.ResumeLayout(false);
            this.tabStok.ResumeLayout(false);
            this.tabKritikUrunler.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvKritikUrunler)).EndInit();
            this.tabTumStoklar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTumStoklar)).EndInit();
            this.tabTriggerLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTriggerLog)).EndInit();
            this.ResumeLayout(false);
        }

        private GlowStore.RoundedPanel pnlStokIslem;
        private System.Windows.Forms.Label lblIslemBaslik;
        private System.Windows.Forms.Label lblUrun;
        private System.Windows.Forms.ComboBox cmbUrun;
        private System.Windows.Forms.Label lblEklenecek;
        private System.Windows.Forms.NumericUpDown nudEklenecekAdet;
        private System.Windows.Forms.Label lblKritikSeviye;
        private System.Windows.Forms.NumericUpDown nudKritikSeviye;
        private GlowStore.RoundedButton btnStokGuncelle;
        private GlowStore.RoundedButton btnYenile;
        private GlowStore.RoundedPanel pnlTabKart;
        private System.Windows.Forms.TabControl tabStok;
        private System.Windows.Forms.TabPage tabKritikUrunler;
        private System.Windows.Forms.DataGridView dgvKritikUrunler;
        private System.Windows.Forms.TabPage tabTumStoklar;
        private System.Windows.Forms.DataGridView dgvTumStoklar;
        private System.Windows.Forms.TabPage tabTriggerLog;
        private System.Windows.Forms.Label lblTriggerBilgi;
        private System.Windows.Forms.DataGridView dgvTriggerLog;
    }
}
