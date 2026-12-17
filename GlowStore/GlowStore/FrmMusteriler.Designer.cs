namespace GlowStore
{
    partial class FrmMusteriler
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
            this.txtEposta = new GlowStore.ModernTextBox();
            this.lblEposta = new System.Windows.Forms.Label();
            this.txtTelefon = new GlowStore.ModernTextBox();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.txtSoyad = new GlowStore.ModernTextBox();
            this.lblSoyad = new System.Windows.Forms.Label();
            this.txtAd = new GlowStore.ModernTextBox();
            this.lblAd = new System.Windows.Forms.Label();
            this.lblKartBaslik = new System.Windows.Forms.Label();
            this.pnlListe = new GlowStore.RoundedPanel();
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            this.pnlArama = new System.Windows.Forms.Panel();
            this.btnTumunuGoster = new GlowStore.RoundedButton();
            this.btnAra = new GlowStore.RoundedButton();
            this.txtAra = new GlowStore.ModernTextBox();
            this.lblListeBaslik = new System.Windows.Forms.Label();
            this.pnlForm.SuspendLayout();
            this.pnlListe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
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
            this.pnlForm.Controls.Add(this.txtEposta);
            this.pnlForm.Controls.Add(this.lblEposta);
            this.pnlForm.Controls.Add(this.txtTelefon);
            this.pnlForm.Controls.Add(this.lblTelefon);
            this.pnlForm.Controls.Add(this.txtSoyad);
            this.pnlForm.Controls.Add(this.lblSoyad);
            this.pnlForm.Controls.Add(this.txtAd);
            this.pnlForm.Controls.Add(this.lblAd);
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
            this.lblKartBaslik.Location = new System.Drawing.Point(20, 18);
            this.lblKartBaslik.Name = "lblKartBaslik";
            this.lblKartBaslik.Size = new System.Drawing.Size(135, 22);
            this.lblKartBaslik.TabIndex = 0;
            this.lblKartBaslik.Text = "Müşteri Bilgileri";
            // 
            // lblAd
            // 
            this.lblAd.AutoSize = true;
            this.lblAd.BackColor = System.Drawing.Color.Transparent;
            this.lblAd.Location = new System.Drawing.Point(20, 56);
            this.lblAd.Name = "lblAd";
            this.lblAd.Size = new System.Drawing.Size(30, 17);
            this.lblAd.TabIndex = 1;
            this.lblAd.Text = "Ad:";
            // 
            // txtAd
            // 
            this.txtAd.Location = new System.Drawing.Point(20, 76);
            this.txtAd.MaxLength = 50;
            this.txtAd.Name = "txtAd";
            this.txtAd.PlaceholderText = "Ad...";
            this.txtAd.Size = new System.Drawing.Size(276, 34);
            this.txtAd.TabIndex = 2;
            // 
            // lblSoyad
            // 
            this.lblSoyad.AutoSize = true;
            this.lblSoyad.BackColor = System.Drawing.Color.Transparent;
            this.lblSoyad.Location = new System.Drawing.Point(20, 122);
            this.lblSoyad.Name = "lblSoyad";
            this.lblSoyad.Size = new System.Drawing.Size(52, 17);
            this.lblSoyad.TabIndex = 3;
            this.lblSoyad.Text = "Soyad:";
            // 
            // txtSoyad
            // 
            this.txtSoyad.Location = new System.Drawing.Point(20, 142);
            this.txtSoyad.MaxLength = 50;
            this.txtSoyad.Name = "txtSoyad";
            this.txtSoyad.PlaceholderText = "Soyad...";
            this.txtSoyad.Size = new System.Drawing.Size(276, 34);
            this.txtSoyad.TabIndex = 4;
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.BackColor = System.Drawing.Color.Transparent;
            this.lblTelefon.Location = new System.Drawing.Point(20, 188);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(60, 17);
            this.lblTelefon.TabIndex = 5;
            this.lblTelefon.Text = "Telefon:";
            // 
            // txtTelefon
            // 
            this.txtTelefon.Location = new System.Drawing.Point(20, 208);
            this.txtTelefon.MaxLength = 15;
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.PlaceholderText = "05XX...";
            this.txtTelefon.Size = new System.Drawing.Size(276, 34);
            this.txtTelefon.TabIndex = 6;
            // 
            // lblEposta
            // 
            this.lblEposta.AutoSize = true;
            this.lblEposta.BackColor = System.Drawing.Color.Transparent;
            this.lblEposta.Location = new System.Drawing.Point(20, 254);
            this.lblEposta.Name = "lblEposta";
            this.lblEposta.Size = new System.Drawing.Size(60, 17);
            this.lblEposta.TabIndex = 7;
            this.lblEposta.Text = "E-posta:";
            // 
            // txtEposta
            // 
            this.txtEposta.Location = new System.Drawing.Point(20, 274);
            this.txtEposta.MaxLength = 100;
            this.txtEposta.Name = "txtEposta";
            this.txtEposta.PlaceholderText = "ornek@mail.com";
            this.txtEposta.Size = new System.Drawing.Size(276, 34);
            this.txtEposta.TabIndex = 8;
            // 
            // btnEkle
            // 
            this.btnEkle.Location = new System.Drawing.Point(20, 328);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(132, 38);
            this.btnEkle.TabIndex = 9;
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.Location = new System.Drawing.Point(164, 328);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(132, 38);
            this.btnGuncelle.TabIndex = 10;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // btnSil
            // 
            this.btnSil.Location = new System.Drawing.Point(20, 378);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(132, 38);
            this.btnSil.TabIndex = 11;
            this.btnSil.Text = "Sil";
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // btnTemizle
            // 
            this.btnTemizle.Location = new System.Drawing.Point(164, 378);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(132, 38);
            this.btnTemizle.TabIndex = 12;
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);
            // 
            // pnlListe
            // 
            this.pnlListe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlListe.Controls.Add(this.dgvMusteriler);
            this.pnlListe.Controls.Add(this.pnlArama);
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
            this.lblListeBaslik.Size = new System.Drawing.Size(640, 28);
            this.lblListeBaslik.TabIndex = 0;
            this.lblListeBaslik.Text = "Kayıtlı Müşteriler";
            // 
            // pnlArama
            // 
            this.pnlArama.BackColor = System.Drawing.Color.Transparent;
            this.pnlArama.Controls.Add(this.btnTumunuGoster);
            this.pnlArama.Controls.Add(this.btnAra);
            this.pnlArama.Controls.Add(this.txtAra);
            this.pnlArama.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlArama.Location = new System.Drawing.Point(18, 46);
            this.pnlArama.Name = "pnlArama";
            this.pnlArama.Size = new System.Drawing.Size(640, 50);
            this.pnlArama.TabIndex = 1;
            // 
            // txtAra
            // 
            this.txtAra.Location = new System.Drawing.Point(0, 7);
            this.txtAra.Name = "txtAra";
            this.txtAra.PlaceholderText = "Ad, soyad, telefon veya e-posta ara...";
            this.txtAra.ShowSearchIcon = true;
            this.txtAra.Size = new System.Drawing.Size(420, 34);
            this.txtAra.TabIndex = 0;
            // 
            // btnAra
            // 
            this.btnAra.Location = new System.Drawing.Point(432, 7);
            this.btnAra.Name = "btnAra";
            this.btnAra.Size = new System.Drawing.Size(96, 34);
            this.btnAra.TabIndex = 1;
            this.btnAra.Text = "Ara";
            this.btnAra.Click += new System.EventHandler(this.btnAra_Click);
            // 
            // btnTumunuGoster
            // 
            this.btnTumunuGoster.Location = new System.Drawing.Point(536, 7);
            this.btnTumunuGoster.Name = "btnTumunuGoster";
            this.btnTumunuGoster.Size = new System.Drawing.Size(96, 34);
            this.btnTumunuGoster.TabIndex = 2;
            this.btnTumunuGoster.Text = "Tümü";
            this.btnTumunuGoster.Click += new System.EventHandler(this.btnTumunuGoster_Click);
            // 
            // dgvMusteriler
            // 
            this.dgvMusteriler.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMusteriler.Location = new System.Drawing.Point(18, 96);
            this.dgvMusteriler.Name = "dgvMusteriler";
            this.dgvMusteriler.Size = new System.Drawing.Size(640, 540);
            this.dgvMusteriler.TabIndex = 2;
            this.dgvMusteriler.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMusteriler_CellClick);
            // 
            // FrmMusteriler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1050, 692);
            this.Controls.Add(this.pnlListe);
            this.Controls.Add(this.pnlForm);
            this.Name = "FrmMusteriler";
            this.Text = "Müşteri Yönetimi";
            this.Load += new System.EventHandler(this.FrmMusteriler_Load);
            this.pnlForm.ResumeLayout(false);
            this.pnlForm.PerformLayout();
            this.pnlListe.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).EndInit();
            this.pnlArama.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private GlowStore.RoundedPanel pnlForm;
        private System.Windows.Forms.Label lblKartBaslik;
        private System.Windows.Forms.Label lblAd;
        private GlowStore.ModernTextBox txtAd;
        private System.Windows.Forms.Label lblSoyad;
        private GlowStore.ModernTextBox txtSoyad;
        private System.Windows.Forms.Label lblTelefon;
        private GlowStore.ModernTextBox txtTelefon;
        private System.Windows.Forms.Label lblEposta;
        private GlowStore.ModernTextBox txtEposta;
        private GlowStore.RoundedButton btnEkle;
        private GlowStore.RoundedButton btnGuncelle;
        private GlowStore.RoundedButton btnSil;
        private GlowStore.RoundedButton btnTemizle;
        private GlowStore.RoundedPanel pnlListe;
        private System.Windows.Forms.Label lblListeBaslik;
        private System.Windows.Forms.Panel pnlArama;
        private GlowStore.ModernTextBox txtAra;
        private GlowStore.RoundedButton btnAra;
        private GlowStore.RoundedButton btnTumunuGoster;
        private System.Windows.Forms.DataGridView dgvMusteriler;
    }
}
