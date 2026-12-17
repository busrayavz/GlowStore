using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GlowStore
{
    public partial class FrmKategoriler : Form
    {
        private int seciliKategoriId = 0;

        public FrmKategoriler()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        private void FrmKategoriler_Load(object sender, EventArgs e)
        {
            TemaUygula();
            KategorileriListele();
        }

        private void TemaUygula()
        {
            TemaHelper.FormUygula(this);
            TemaHelper.KartUygula(pnlForm, TemaHelper.Altin);
            TemaHelper.KartUygula(pnlListe);

            TemaHelper.EtiketBaslikUygula(lblKartBaslik);
            TemaHelper.EtiketBaslikUygula(lblListeBaslik);
            TemaHelper.EtiketAlanUygula(label1, label2);
            TemaHelper.InputUygula(txtKategoriAdi, txtAciklama);

            TemaHelper.ButonBirincil(btnEkle);
            TemaHelper.ButonAltin(btnGuncelle);
            TemaHelper.ButonTehlike(btnSil);
            TemaHelper.ButonNotr(btnTemizle);
            TemaHelper.TabloUygula(dgvKategoriler, true);
        }

        private void KategorileriListele()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteDataTable("sp_Kategoriler_Listele");
                dgvKategoriler.DataSource = dt;

                if (dgvKategoriler.Columns.Contains("KategoriID"))
                {
                    dgvKategoriler.Columns["KategoriID"].HeaderText = "ID";
                    dgvKategoriler.Columns["KategoriID"].FillWeight = 16;
                }
                if (dgvKategoriler.Columns.Contains("KategoriAdi"))
                {
                    dgvKategoriler.Columns["KategoriAdi"].HeaderText = "Kategori Adı";
                    dgvKategoriler.Columns["KategoriAdi"].FillWeight = 36;
                }
                if (dgvKategoriler.Columns.Contains("Aciklama"))
                {
                    dgvKategoriler.Columns["Aciklama"].HeaderText = "Açıklama";
                    dgvKategoriler.Columns["Aciklama"].FillWeight = 64;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Kategoriler yüklenirken veritabanı hatası oluştu:\n" + DbHelper.HataMesajiniFormatla(ex),
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormuTemizle()
        {
            txtKategoriAdi.Clear();
            txtAciklama.Clear();
            seciliKategoriId = 0;
            dgvKategoriler.ClearSelection();
            txtKategoriAdi.Focus();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKategoriAdi.Text))
            {
                MessageBox.Show("Lütfen kategori adını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKategoriAdi.Focus();
                return;
            }

            try
            {
                DbHelper.ExecuteNonQuery(
                    "sp_Kategoriler_Ekle",
                    new SqlParameter("@KategoriAdi", txtKategoriAdi.Text.Trim()),
                    new SqlParameter("@Aciklama", DbHelper.DbNullVeyaMetin(txtAciklama.Text))
                );

                KategorileriListele();
                FormuTemizle();
                MessageBox.Show("Kategori başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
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
                txtKategoriAdi.Focus();
                return;
            }

            try
            {
                DbHelper.ExecuteNonQuery(
                    "sp_Kategoriler_Guncelle",
                    new SqlParameter("@KategoriID", seciliKategoriId),
                    new SqlParameter("@KategoriAdi", txtKategoriAdi.Text.Trim()),
                    new SqlParameter("@Aciklama", DbHelper.DbNullVeyaMetin(txtAciklama.Text))
                );

                KategorileriListele();
                FormuTemizle();
                MessageBox.Show("Kategori güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliKategoriId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan silinecek kategoriyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili kategoriyi silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DbHelper.ExecuteNonQuery("sp_Kategoriler_Sil", new SqlParameter("@KategoriID", seciliKategoriId));
                KategorileriListele();
                FormuTemizle();
                MessageBox.Show("Kategori silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            FormuTemizle();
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
    }
}
