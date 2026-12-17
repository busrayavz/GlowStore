using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GlowStore
{
    public partial class FrmTedarikciler : Form
    {
        private int seciliTedarikciId = 0;

        public FrmTedarikciler()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        private void FrmTedarikciler_Load(object sender, EventArgs e)
        {
            TemaUygula();
            TedarikcileriListele();
        }

        private void TemaUygula()
        {
            TemaHelper.FormUygula(this);
            TemaHelper.KartUygula(pnlForm, TemaHelper.Altin);
            TemaHelper.KartUygula(pnlListe);

            TemaHelper.EtiketBaslikUygula(lblKartBaslik);
            TemaHelper.EtiketBaslikUygula(lblListeBaslik);
            TemaHelper.EtiketAlanUygula(lblTedarikciAdi, lblTelefon, lblEposta, lblAdres);
            TemaHelper.InputUygula(txtTedarikciAdi, txtTelefon, txtEposta, txtAdres, txtAra);

            TemaHelper.ButonBirincil(btnEkle);
            TemaHelper.ButonAltin(btnGuncelle);
            TemaHelper.ButonTehlike(btnSil);
            TemaHelper.ButonNotr(btnTemizle);
            TemaHelper.ButonBirincil(btnAra);
            TemaHelper.ButonNotr(btnTumunuGoster);
            TemaHelper.TabloUygula(dgvTedarikciler, true);
        }

        private void TedarikcileriListele(string arama = null)
        {
            try
            {
                DataTable dt = string.IsNullOrWhiteSpace(arama)
                    ? DbHelper.ExecuteDataTable("sp_Tedarikciler_Listele")
                    : DbHelper.ExecuteDataTable("sp_Tedarikciler_Ara", new SqlParameter("@AramaMetni", arama.Trim()));

                dgvTedarikciler.DataSource = dt;

                if (dgvTedarikciler.Columns.Contains("TedarikciID"))
                {
                    dgvTedarikciler.Columns["TedarikciID"].HeaderText = "ID";
                    dgvTedarikciler.Columns["TedarikciID"].FillWeight = 12;
                }
                if (dgvTedarikciler.Columns.Contains("TedarikciAdi"))
                {
                    dgvTedarikciler.Columns["TedarikciAdi"].HeaderText = "Tedarikçi Adı";
                    dgvTedarikciler.Columns["TedarikciAdi"].FillWeight = 32;
                }
                if (dgvTedarikciler.Columns.Contains("Telefon"))
                {
                    dgvTedarikciler.Columns["Telefon"].HeaderText = "Telefon";
                    dgvTedarikciler.Columns["Telefon"].FillWeight = 22;
                }
                if (dgvTedarikciler.Columns.Contains("Eposta"))
                {
                    dgvTedarikciler.Columns["Eposta"].HeaderText = "E-posta";
                    dgvTedarikciler.Columns["Eposta"].FillWeight = 28;
                }
                if (dgvTedarikciler.Columns.Contains("Adres"))
                {
                    dgvTedarikciler.Columns["Adres"].HeaderText = "Adres";
                    dgvTedarikciler.Columns["Adres"].FillWeight = 30;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tedarikçiler yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormuTemizle()
        {
            seciliTedarikciId = 0;
            txtTedarikciAdi.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtAdres.Clear();
            dgvTedarikciler.ClearSelection();
            txtTedarikciAdi.Focus();
        }

        private bool GirdileriDogrula()
        {
            if (string.IsNullOrWhiteSpace(txtTedarikciAdi.Text))
            {
                MessageBox.Show("Lütfen tedarikçi adını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTedarikciAdi.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtTelefon.Text))
            {
                MessageBox.Show("Lütfen telefon numarasını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefon.Focus();
                return false;
            }
            return true;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!GirdileriDogrula()) return;

            try
            {
                DbHelper.ExecuteNonQuery(
                    "sp_Tedarikciler_Ekle",
                    new SqlParameter("@TedarikciAdi", txtTedarikciAdi.Text.Trim()),
                    new SqlParameter("@Telefon", txtTelefon.Text.Trim()),
                    new SqlParameter("@Eposta", DbHelper.DbNullVeyaMetin(txtEposta.Text)),
                    new SqlParameter("@Adres", DbHelper.DbNullVeyaMetin(txtAdres.Text))
                );

                TedarikcileriListele();
                FormuTemizle();
                MessageBox.Show("Tedarikçi eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliTedarikciId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan güncellenecek tedarikçiyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!GirdileriDogrula()) return;

            try
            {
                DbHelper.ExecuteNonQuery(
                    "sp_Tedarikciler_Guncelle",
                    new SqlParameter("@TedarikciID", seciliTedarikciId),
                    new SqlParameter("@TedarikciAdi", txtTedarikciAdi.Text.Trim()),
                    new SqlParameter("@Telefon", txtTelefon.Text.Trim()),
                    new SqlParameter("@Eposta", DbHelper.DbNullVeyaMetin(txtEposta.Text)),
                    new SqlParameter("@Adres", DbHelper.DbNullVeyaMetin(txtAdres.Text))
                );

                TedarikcileriListele();
                FormuTemizle();
                MessageBox.Show("Tedarikçi güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliTedarikciId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan silinecek tedarikçiyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili tedarikçiyi silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DbHelper.ExecuteNonQuery("sp_Tedarikciler_Sil", new SqlParameter("@TedarikciID", seciliTedarikciId));
                TedarikcileriListele();
                FormuTemizle();
                MessageBox.Show("Tedarikçi silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e) => FormuTemizle();
        private void btnAra_Click(object sender, EventArgs e) => TedarikcileriListele(txtAra.Text);

        private void btnTumunuGoster_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            TedarikcileriListele();
        }

        private void dgvTedarikciler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvTedarikciler.Rows[e.RowIndex];
                seciliTedarikciId = Convert.ToInt32(satir.Cells["TedarikciID"].Value);
                txtTedarikciAdi.Text = satir.Cells["TedarikciAdi"].Value?.ToString();
                txtTelefon.Text = satir.Cells["Telefon"].Value?.ToString();
                txtEposta.Text = satir.Cells["Eposta"].Value?.ToString();
                txtAdres.Text = satir.Cells["Adres"].Value?.ToString();
            }
        }
    }
}
