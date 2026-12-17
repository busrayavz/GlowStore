using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GlowStore
{
    public partial class FrmMusteriler : Form
    {
        private int seciliMusteriId = 0;
        private readonly string baslangicArama;

        public FrmMusteriler(string baslangicArama = null)
        {
            InitializeComponent();
            DoubleBuffered = true;
            this.baslangicArama = baslangicArama;
        }

        private void FrmMusteriler_Load(object sender, EventArgs e)
        {
            TemaUygula();
            if (!string.IsNullOrWhiteSpace(baslangicArama))
            {
                txtAra.Text = baslangicArama;
                MusterileriListele(baslangicArama);
            }
            else
            {
                MusterileriListele();
            }
        }

        private void TemaUygula()
        {
            TemaHelper.FormUygula(this);
            TemaHelper.KartUygula(pnlForm, TemaHelper.Altin);
            TemaHelper.KartUygula(pnlListe);

            TemaHelper.EtiketBaslikUygula(lblKartBaslik);
            TemaHelper.EtiketBaslikUygula(lblListeBaslik);
            TemaHelper.EtiketAlanUygula(lblAd, lblSoyad, lblTelefon, lblEposta);
            TemaHelper.InputUygula(txtAd, txtSoyad, txtTelefon, txtEposta, txtAra);

            TemaHelper.ButonBirincil(btnEkle);
            TemaHelper.ButonAltin(btnGuncelle);
            TemaHelper.ButonTehlike(btnSil);
            TemaHelper.ButonNotr(btnTemizle);
            TemaHelper.ButonBirincil(btnAra);
            TemaHelper.ButonNotr(btnTumunuGoster);
            TemaHelper.TabloUygula(dgvMusteriler, true);
        }

        private void MusterileriListele(string arama = null)
        {
            try
            {
                DataTable dt = string.IsNullOrWhiteSpace(arama)
                    ? DbHelper.ExecuteDataTable("sp_Musteriler_Listele")
                    : DbHelper.ExecuteDataTable("sp_Musteriler_Ara", new SqlParameter("@AramaMetni", arama.Trim()));

                dgvMusteriler.DataSource = dt;

                if (dgvMusteriler.Columns.Contains("MusteriID"))
                {
                    dgvMusteriler.Columns["MusteriID"].HeaderText = "ID";
                    dgvMusteriler.Columns["MusteriID"].FillWeight = 10;
                }
                if (dgvMusteriler.Columns.Contains("Ad"))
                {
                    dgvMusteriler.Columns["Ad"].HeaderText = "Ad";
                    dgvMusteriler.Columns["Ad"].FillWeight = 20;
                }
                if (dgvMusteriler.Columns.Contains("Soyad"))
                {
                    dgvMusteriler.Columns["Soyad"].HeaderText = "Soyad";
                    dgvMusteriler.Columns["Soyad"].FillWeight = 20;
                }
                if (dgvMusteriler.Columns.Contains("Telefon"))
                {
                    dgvMusteriler.Columns["Telefon"].HeaderText = "Telefon";
                    dgvMusteriler.Columns["Telefon"].FillWeight = 24;
                }
                if (dgvMusteriler.Columns.Contains("Eposta"))
                {
                    dgvMusteriler.Columns["Eposta"].HeaderText = "E-posta";
                    dgvMusteriler.Columns["Eposta"].FillWeight = 32;
                }
                if (dgvMusteriler.Columns.Contains("KayitTarihi"))
                {
                    dgvMusteriler.Columns["KayitTarihi"].HeaderText = "Kayıt Tarihi";
                    dgvMusteriler.Columns["KayitTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    dgvMusteriler.Columns["KayitTarihi"].FillWeight = 26;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteriler yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormuTemizle()
        {
            seciliMusteriId = 0;
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            dgvMusteriler.ClearSelection();
            txtAd.Focus();
        }

        private bool GirdileriDogrula()
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text))
            {
                MessageBox.Show("Lütfen müşteri adını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAd.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Lütfen müşteri soyadını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSoyad.Focus();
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
                    "sp_Musteriler_Ekle",
                    new SqlParameter("@Ad", txtAd.Text.Trim()),
                    new SqlParameter("@Soyad", txtSoyad.Text.Trim()),
                    new SqlParameter("@Telefon", txtTelefon.Text.Trim()),
                    new SqlParameter("@Eposta", DbHelper.DbNullVeyaMetin(txtEposta.Text))
                );

                MusterileriListele();
                FormuTemizle();
                MessageBox.Show("Müşteri eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan güncellenecek müşteriyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!GirdileriDogrula()) return;

            try
            {
                DbHelper.ExecuteNonQuery(
                    "sp_Musteriler_Guncelle",
                    new SqlParameter("@MusteriID", seciliMusteriId),
                    new SqlParameter("@Ad", txtAd.Text.Trim()),
                    new SqlParameter("@Soyad", txtSoyad.Text.Trim()),
                    new SqlParameter("@Telefon", txtTelefon.Text.Trim()),
                    new SqlParameter("@Eposta", DbHelper.DbNullVeyaMetin(txtEposta.Text))
                );

                MusterileriListele();
                FormuTemizle();
                MessageBox.Show("Müşteri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliMusteriId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan silinecek müşteriyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili müşteriyi silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DbHelper.ExecuteNonQuery("sp_Musteriler_Sil", new SqlParameter("@MusteriID", seciliMusteriId));
                MusterileriListele();
                FormuTemizle();
                MessageBox.Show("Müşteri silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e) => FormuTemizle();
        private void btnAra_Click(object sender, EventArgs e) => MusterileriListele(txtAra.Text);

        private void btnTumunuGoster_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            MusterileriListele();
        }

        private void dgvMusteriler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvMusteriler.Rows[e.RowIndex];
                seciliMusteriId = Convert.ToInt32(satir.Cells["MusteriID"].Value);
                txtAd.Text = satir.Cells["Ad"].Value?.ToString();
                txtSoyad.Text = satir.Cells["Soyad"].Value?.ToString();
                txtTelefon.Text = satir.Cells["Telefon"].Value?.ToString();
                txtEposta.Text = satir.Cells["Eposta"].Value?.ToString();
            }
        }
    }
}
