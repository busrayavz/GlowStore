using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace GlowStore
{
    public partial class FrmKategoriler : Form
    {
        public FrmKategoriler()
        {
            InitializeComponent();
        }
        private string baglantiCumlesi = @"Server=localhost;Database=GlowStoreDB;Integrated Security=True;";
        private int seciliKategoriId = 0;

        private void KategorileriListele()
        {
            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("sp_Kategoriler_Listele", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(komut);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvKategoriler.DataSource = dt;
                    dgvKategoriler.Sort(dgvKategoriler.Columns["KategoriID"], System.ComponentModel.ListSortDirection.Ascending);
                }
            }
        }
        private void TasarimiGuzellestir()
        {
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            // Metin kutuları
            TextBox[] kutular = { txtKategoriAdi, txtAciklama };
            foreach (TextBox txt in kutular)
            {
                txt.BorderStyle = BorderStyle.FixedSingle;
                txt.BackColor = Color.White;
                txt.ForeColor = Color.FromArgb(30, 30, 35);
            }

            // Ortak buton ayarları
            Button[] butonlar = { btnEkle, btnSil, btnGuncelle, btnTemizle };
            foreach (Button btn in butonlar)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
                btn.Height = 34;
            }

            // Her butona ayrı renk
            btnEkle.BackColor = Color.FromArgb(39, 174, 96);      // Yeşil
            btnGuncelle.BackColor = Color.FromArgb(41, 128, 185);  // Mavi
            btnSil.BackColor = Color.FromArgb(192, 57, 43);        // Kırmızı
            btnTemizle.BackColor = Color.FromArgb(127, 140, 141);  // Gri

            // Tablo (DataGridView) görünümü
            dgvKategoriler.BackgroundColor = Color.White;
            dgvKategoriler.BorderStyle = BorderStyle.None;
            dgvKategoriler.RowHeadersVisible = false;
            dgvKategoriler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKategoriler.MultiSelect = false;
            dgvKategoriler.ReadOnly = true;
            dgvKategoriler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKategoriler.RowTemplate.Height = 28;
            dgvKategoriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgvKategoriler.ColumnHeadersHeight = 32;
            dgvKategoriler.EnableHeadersVisualStyles = false;
            dgvKategoriler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvKategoriler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKategoriler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvKategoriler.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dgvKategoriler.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvKategoriler.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250);
            dgvKategoriler.GridColor = Color.FromArgb(225, 228, 232);
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text))
            {
                MessageBox.Show("Lütfen kategori adını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("sp_Kategoriler_Ekle", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@KategoriAdi", txtKategoriAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@Aciklama", string.IsNullOrWhiteSpace(txtAciklama.Text) ? (object)DBNull.Value : txtAciklama.Text.Trim());

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            KategorileriListele();
            txtKategoriAdi.Clear();
            txtAciklama.Clear();
            seciliKategoriId = 0;
            MessageBox.Show("Kategori eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

      
            private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliKategoriId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan güncellenecek kategoriyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text))
            {
                MessageBox.Show("Lütfen kategori adını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
            {
                using (SqlCommand komut = new SqlCommand("sp_Kategoriler_Guncelle", baglanti))
                {
                    komut.CommandType = CommandType.StoredProcedure;
                    komut.Parameters.AddWithValue("@KategoriId", seciliKategoriId);
                    komut.Parameters.AddWithValue("@KategoriAdi", txtKategoriAdi.Text.Trim());
                    komut.Parameters.AddWithValue("@Aciklama", string.IsNullOrWhiteSpace(txtAciklama.Text) ? (object)DBNull.Value : txtAciklama.Text.Trim());

                    baglanti.Open();
                    komut.ExecuteNonQuery();
                }
            }

            KategorileriListele();
            txtKategoriAdi.Clear();
            txtAciklama.Clear();
            seciliKategoriId = 0;
            MessageBox.Show("Kategori güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliKategoriId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan silinecek kategoriyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult onay = MessageBox.Show(
                "Seçili kategoriyi silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (onay != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiCumlesi))
                {
                    using (SqlCommand komut = new SqlCommand("sp_Kategoriler_Sil", baglanti))
                    {
                        komut.CommandType = CommandType.StoredProcedure;
                        komut.Parameters.AddWithValue("@KategoriID", seciliKategoriId);

                        baglanti.Open();
                        komut.ExecuteNonQuery();
                    }
                }

                KategorileriListele();
                txtKategoriAdi.Clear();
                txtAciklama.Clear();
                seciliKategoriId = 0;
                dgvKategoriler.ClearSelection();
                MessageBox.Show("Kategori silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // Foreign Key kısıtı hatası
                {
                    MessageBox.Show(
                        "Bu kategoriye bağlı ürünler bulunduğu için silinemez.",
                        "Silme Engellendi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
                else
                {
                    MessageBox.Show("Veritabanı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtKategoriAdi.Clear();
            txtAciklama.Clear();
            seciliKategoriId = 0;
            dgvKategoriler.ClearSelection();
            txtKategoriAdi.Focus();
        }
        private void dgvKategoriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
        
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvKategoriler.Rows[e.RowIndex];
                seciliKategoriId = Convert.ToInt32(satir.Cells["KategoriID"].Value);
                txtKategoriAdi.Text = satir.Cells["KategoriAdi"].Value?.ToString();
                txtAciklama.Text = satir.Cells["Aciklama"].Value?.ToString();
            }
        }
        

        private void FrmKategoriler_Load(object sender, EventArgs e)
        {
            KategorileriListele();
            TasarimiGuzellestir();
            YerlesimiDuzenle();

        }
        private void YerlesimiDuzenle()
        {
            this.ClientSize = new Size(820, 440);
            this.MinimumSize = new Size(760, 400);
            this.Padding = new Padding(14);

           
            Panel ustPanel = new Panel();
            ustPanel.Dock = DockStyle.Top;
            ustPanel.Height = 46;
            ustPanel.BackColor = Color.FromArgb(30, 41, 59);

            Label lblBaslik = new Label();
            lblBaslik.Text = "✨ Kategori Yönetimi";
            lblBaslik.ForeColor = Color.White;
            lblBaslik.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(16, 12);

            ustPanel.Controls.Add(lblBaslik);
            this.Controls.Add(ustPanel);

            
            int solX = 24;
            int kutuGenislik = 220;

            txtKategoriAdi.Location = new Point(solX, 95);
            txtKategoriAdi.Width = kutuGenislik;

            txtAciklama.Multiline = true;
            txtAciklama.Location = new Point(solX, 155);
            txtAciklama.Size = new Size(kutuGenislik, 56);

          
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label lbl && lbl != lblBaslik)
                {
                    lbl.AutoSize = true;
                    lbl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    lbl.ForeColor = Color.FromArgb(45, 52, 54);

                    if (lbl.Text.IndexOf("Ad", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        lbl.Location = new Point(txtKategoriAdi.Left, txtKategoriAdi.Top - 22);
                    }
                    else if (lbl.Text.IndexOf("Açıklama", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             lbl.Text.IndexOf("Aciklama", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        lbl.Location = new Point(txtAciklama.Left, txtAciklama.Top - 22);
                    }
                }
            }

            
            int btnGenislik = 105;
            int btnYukseklik = 36;
            int bosluk = 10;
            int btnBaslangicY = 235;

            btnEkle.SetBounds(solX, btnBaslangicY, btnGenislik, btnYukseklik);
            btnGuncelle.SetBounds(solX + btnGenislik + bosluk, btnBaslangicY, btnGenislik, btnYukseklik);
            btnSil.SetBounds(solX, btnBaslangicY + btnYukseklik + bosluk, btnGenislik, btnYukseklik);
            btnTemizle.SetBounds(solX + btnGenislik + bosluk, btnBaslangicY + btnYukseklik + bosluk, btnGenislik, btnYukseklik);

            
            int tabloX = 275;
            int tabloY = 72;
            dgvKategoriler.Location = new Point(tabloX, tabloY);
            dgvKategoriler.Size = new Size(this.ClientSize.Width - tabloX - 20, this.ClientSize.Height - tabloY - 24);
            dgvKategoriler.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        }


        private void dgvKategoriler_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
