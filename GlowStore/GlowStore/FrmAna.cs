using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace GlowStore
{
    public partial class FrmAna : Form
    {
        // App.config dosyasındaki bağlantı cümlesini okuyoruz
        string baglantiCumlesi = ConfigurationManager.ConnectionStrings["GlowStoreBaglanti"].ConnectionString;

        public FrmAna()
        {
            InitializeComponent();
            this.Load += FrmAna_Load; // Form açıldığında bağlantı testi otomatik çalışsın
        }

        private void FrmAna_Load(object sender, EventArgs e)
        {
            BaglantiTestEt();
        }

        // SQL Server bağlantısını kontrol eden metot
        private void BaglantiTestEt()
        {
            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    baglanti.Open();
                    lblBaglantiDurumu.Text = "● Veritabanı Bağlı";
                    lblBaglantiDurumu.ForeColor = Color.SeaGreen;
                }
            }
            catch (Exception ex)
            {
                lblBaglantiDurumu.Text = "● Bağlantı Hatası";
                lblBaglantiDurumu.ForeColor = Color.Crimson;
                MessageBox.Show("Veritabanına bağlanılamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // İleride oluşturacağımız diğer ekranları orta panelde (pnlIcerik) açacak metot
        public void FormGetir(Form altForm, string baslik)
        {
            pnlIcerik.Controls.Clear();
            altForm.TopLevel = false;
            altForm.FormBorderStyle = FormBorderStyle.None;
            altForm.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(altForm);
            altForm.Show();

            lblSayfaBaslik.Text = baslik;
        }

        private void btnKategoriler_Click(object sender, EventArgs e)
        {
            FrmKategoriler frm = new FrmKategoriler();
            frm.ShowDialog();
        }
    }
}