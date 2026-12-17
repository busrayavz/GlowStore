namespace GlowStore
{
    partial class FrmAyarlar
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
            this.pnlSolKart = new GlowStore.RoundedPanel();
            this.btnBaglantiTest = new GlowStore.RoundedButton();
            this.lblDbOzet = new System.Windows.Forms.Label();
            this.txtBaglanti = new GlowStore.ModernTextBox();
            this.lblBaglantiBaslik = new System.Windows.Forms.Label();
            this.lblSolBaslik = new System.Windows.Forms.Label();
            this.pnlSagKart = new GlowStore.RoundedPanel();
            this.lblTemaBilgi = new System.Windows.Forms.Label();
            this.lblSagBaslik = new System.Windows.Forms.Label();
            this.pnlSolKart.SuspendLayout();
            this.pnlSagKart.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSolKart
            // 
            this.pnlSolKart.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlSolKart.Controls.Add(this.btnBaglantiTest);
            this.pnlSolKart.Controls.Add(this.lblDbOzet);
            this.pnlSolKart.Controls.Add(this.txtBaglanti);
            this.pnlSolKart.Controls.Add(this.lblBaglantiBaslik);
            this.pnlSolKart.Controls.Add(this.lblSolBaslik);
            this.pnlSolKart.Location = new System.Drawing.Point(22, 22);
            this.pnlSolKart.Name = "pnlSolKart";
            this.pnlSolKart.Size = new System.Drawing.Size(500, 640);
            this.pnlSolKart.TabIndex = 0;
            // 
            // lblSolBaslik
            // 
            this.lblSolBaslik.AutoSize = true;
            this.lblSolBaslik.Location = new System.Drawing.Point(24, 24);
            this.lblSolBaslik.Name = "lblSolBaslik";
            this.lblSolBaslik.Size = new System.Drawing.Size(210, 24);
            this.lblSolBaslik.TabIndex = 0;
            this.lblSolBaslik.Text = "Veritabanı ve Bağlantı Ayarları";
            // 
            // lblBaglantiBaslik
            // 
            this.lblBaglantiBaslik.AutoSize = true;
            this.lblBaglantiBaslik.Location = new System.Drawing.Point(24, 70);
            this.lblBaglantiBaslik.Name = "lblBaglantiBaslik";
            this.lblBaglantiBaslik.Size = new System.Drawing.Size(180, 18);
            this.lblBaglantiBaslik.TabIndex = 1;
            this.lblBaglantiBaslik.Text = "Aktif Connection String (App.config):";
            // 
            // txtBaglanti
            // 
            this.txtBaglanti.Location = new System.Drawing.Point(24, 96);
            this.txtBaglanti.Multiline = true;
            this.txtBaglanti.Name = "txtBaglanti";
            this.txtBaglanti.ReadOnly = true;
            this.txtBaglanti.Size = new System.Drawing.Size(450, 74);
            this.txtBaglanti.TabIndex = 2;
            // 
            // btnBaglantiTest
            // 
            this.btnBaglantiTest.Location = new System.Drawing.Point(24, 188);
            this.btnBaglantiTest.Name = "btnBaglantiTest";
            this.btnBaglantiTest.Size = new System.Drawing.Size(210, 40);
            this.btnBaglantiTest.TabIndex = 3;
            this.btnBaglantiTest.Text = "SQL Bağlantısını Test Et";
            this.btnBaglantiTest.Click += new System.EventHandler(this.btnBaglantiTest_Click);
            // 
            // lblDbOzet
            // 
            this.lblDbOzet.AutoSize = false;
            this.lblDbOzet.Location = new System.Drawing.Point(24, 250);
            this.lblDbOzet.Name = "lblDbOzet";
            this.lblDbOzet.Size = new System.Drawing.Size(450, 260);
            this.lblDbOzet.TabIndex = 4;
            this.lblDbOzet.Text = "Veritabanı istatistikleri yükleniyor...";
            // 
            // pnlSagKart
            // 
            this.pnlSagKart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSagKart.Controls.Add(this.lblTemaBilgi);
            this.pnlSagKart.Controls.Add(this.lblSagBaslik);
            this.pnlSagKart.Location = new System.Drawing.Point(542, 22);
            this.pnlSagKart.Name = "pnlSagKart";
            this.pnlSagKart.Size = new System.Drawing.Size(486, 640);
            this.pnlSagKart.TabIndex = 1;
            // 
            // lblSagBaslik
            // 
            this.lblSagBaslik.AutoSize = true;
            this.lblSagBaslik.Location = new System.Drawing.Point(24, 24);
            this.lblSagBaslik.Name = "lblSagBaslik";
            this.lblSagBaslik.Size = new System.Drawing.Size(180, 24);
            this.lblSagBaslik.TabIndex = 0;
            this.lblSagBaslik.Text = "Sistem ve Tasarım Bilgileri";
            // 
            // lblTemaBilgi
            // 
            this.lblTemaBilgi.AutoSize = false;
            this.lblTemaBilgi.Location = new System.Drawing.Point(24, 70);
            this.lblTemaBilgi.Name = "lblTemaBilgi";
            this.lblTemaBilgi.Size = new System.Drawing.Size(436, 480);
            this.lblTemaBilgi.TabIndex = 1;
            this.lblTemaBilgi.Text = "";
            // 
            // FrmAyarlar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1050, 692);
            this.Controls.Add(this.pnlSagKart);
            this.Controls.Add(this.pnlSolKart);
            this.Name = "FrmAyarlar";
            this.Text = "Ayarlar";
            this.Load += new System.EventHandler(this.FrmAyarlar_Load);
            this.pnlSolKart.ResumeLayout(false);
            this.pnlSolKart.PerformLayout();
            this.pnlSagKart.ResumeLayout(false);
            this.pnlSagKart.PerformLayout();
            this.ResumeLayout(false);
        }

        private GlowStore.RoundedPanel pnlSolKart;
        private System.Windows.Forms.Label lblSolBaslik;
        private System.Windows.Forms.Label lblBaglantiBaslik;
        private GlowStore.ModernTextBox txtBaglanti;
        private GlowStore.RoundedButton btnBaglantiTest;
        private System.Windows.Forms.Label lblDbOzet;
        private GlowStore.RoundedPanel pnlSagKart;
        private System.Windows.Forms.Label lblSagBaslik;
        private System.Windows.Forms.Label lblTemaBilgi;
    }
}
