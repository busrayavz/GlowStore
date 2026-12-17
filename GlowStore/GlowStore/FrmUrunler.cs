using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GlowStore
{
    public partial class FrmUrunler : Form
    {
        private int seciliUrunId = 0;
        private readonly string baslangicArama;

        public FrmUrunler(string baslangicArama = null)
        {
            InitializeComponent();
            DoubleBuffered = true;
            this.baslangicArama = baslangicArama;
        }

        private void FrmUrunler_Load(object sender, EventArgs e)
        {
            TemaUygula();
            KombolariYukle();

            if (!string.IsNullOrWhiteSpace(baslangicArama))
            {
                txtAra.Text = baslangicArama;
                UrunleriListele(baslangicArama, 0);
            }
            else
            {
                UrunleriListele();
            }
        }

        private void TemaUygula()
        {
            TemaHelper.FormUygula(this);
            TemaHelper.KartUygula(pnlForm, TemaHelper.Altin);
            TemaHelper.KartUygula(pnlListe);

            TemaHelper.EtiketBaslikUygula(lblKartBaslik);
            TemaHelper.EtiketBaslikUygula(lblListeBaslik);
            TemaHelper.EtiketAlanUygula(lblBarkod, lblUrunAdi, lblKategori, lblTedarikci, lblFiyat, lblStok, lblKritik);
            TemaHelper.InputUygula(txtBarkod, txtUrunAdi, cmbKategori, cmbTedarikci, nudFiyat, nudStok, nudKritik, txtAra, cmbKategoriFiltre);

            TemaHelper.ButonBirincil(btnEkle);
            TemaHelper.ButonAltin(btnGuncelle);
            TemaHelper.ButonTehlike(btnSil);
            TemaHelper.ButonNotr(btnTemizle);
            TemaHelper.ButonBirincil(btnAra);
            TemaHelper.ButonNotr(btnTumunuGoster);
            TemaHelper.TabloUygula(dgvUrunler, true);
            dgvUrunler.CellFormatting += DgvUrunler_CellFormatting;
        }

        private void DgvUrunler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUrunler.Columns.Contains("StokMiktari") && dgvUrunler.Columns.Contains("KritikStokSeviyesi"))
            {
                object stokVal = dgvUrunler.Rows[e.RowIndex].Cells["StokMiktari"].Value;
                object kritikVal = dgvUrunler.Rows[e.RowIndex].Cells["KritikStokSeviyesi"].Value;
                if (stokVal != null && kritikVal != null &&
                    stokVal != DBNull.Value && kritikVal != DBNull.Value &&
                    Convert.ToInt32(stokVal) <= Convert.ToInt32(kritikVal))
                {
                    e.CellStyle.BackColor = TemaHelper.KritikZemin;
                    e.CellStyle.ForeColor = TemaHelper.Bordo;
                }
            }
        }

        private void KombolariYukle()
        {
            try
            {
                DataTable dtKat = DbHelper.ExecuteDataTable("sp_Kategoriler_Listele");
                cmbKategori.DisplayMember = "KategoriAdi";
                cmbKategori.ValueMember = "KategoriID";
                cmbKategori.DataSource = dtKat;

                DataTable dtKatFiltre = dtKat.Copy();
                DataRow tumuRow = dtKatFiltre.NewRow();
                tumuRow["KategoriID"] = 0;
                tumuRow["KategoriAdi"] = "Tüm Kategoriler";
                dtKatFiltre.Rows.InsertAt(tumuRow, 0);
                cmbKategoriFiltre.DisplayMember = "KategoriAdi";
                cmbKategoriFiltre.ValueMember = "KategoriID";
                cmbKategoriFiltre.DataSource = dtKatFiltre;
                cmbKategoriFiltre.SelectedIndex = 0;

                DataTable dtTed = DbHelper.ExecuteDataTable("sp_Tedarikciler_Listele");
                cmbTedarikci.DisplayMember = "TedarikciAdi";
                cmbTedarikci.ValueMember = "TedarikciID";
                cmbTedarikci.DataSource = dtTed;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kategori/Tedarikçi listesi yüklenemedi:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UrunleriListele(string aramaMetni = null, int? kategoriId = null)
        {
            try
            {
                DataTable dt = string.IsNullOrWhiteSpace(aramaMetni) && (!kategoriId.HasValue || kategoriId.Value == 0)
                    ? DbHelper.ExecuteDataTable("sp_Urunler_Listele")
                    : DbHelper.ExecuteDataTable(
                        "sp_Urunler_Ara",
                        new SqlParameter("@AramaMetni", DbHelper.DbNullVeyaMetin(aramaMetni)),
                        new SqlParameter("@KategoriID", kategoriId ?? 0));

                dgvUrunler.DataSource = dt;
                SutunlariDuzenle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SutunlariDuzenle()
        {
            if (dgvUrunler.Columns.Contains("KategoriID")) dgvUrunler.Columns["KategoriID"].Visible = false;
            if (dgvUrunler.Columns.Contains("TedarikciID")) dgvUrunler.Columns["TedarikciID"].Visible = false;

            if (dgvUrunler.Columns.Contains("UrunID"))
            {
                dgvUrunler.Columns["UrunID"].HeaderText = "ID";
                dgvUrunler.Columns["UrunID"].FillWeight = 9;
            }
            if (dgvUrunler.Columns.Contains("Barkod"))
            {
                dgvUrunler.Columns["Barkod"].HeaderText = "Barkod";
                dgvUrunler.Columns["Barkod"].FillWeight = 22;
            }
            if (dgvUrunler.Columns.Contains("UrunAdi"))
            {
                dgvUrunler.Columns["UrunAdi"].HeaderText = "Ürün Adı";
                dgvUrunler.Columns["UrunAdi"].FillWeight = 36;
            }
            if (dgvUrunler.Columns.Contains("KategoriAdi"))
            {
                dgvUrunler.Columns["KategoriAdi"].HeaderText = "Kategori";
                dgvUrunler.Columns["KategoriAdi"].FillWeight = 20;
            }
            if (dgvUrunler.Columns.Contains("TedarikciAdi"))
            {
                dgvUrunler.Columns["TedarikciAdi"].HeaderText = "Tedarikçi";
                dgvUrunler.Columns["TedarikciAdi"].FillWeight = 22;
            }
            if (dgvUrunler.Columns.Contains("Fiyat"))
            {
                dgvUrunler.Columns["Fiyat"].HeaderText = "Fiyat";
                dgvUrunler.Columns["Fiyat"].DefaultCellStyle.Format = "C2";
                dgvUrunler.Columns["Fiyat"].FillWeight = 15;
            }
            if (dgvUrunler.Columns.Contains("StokMiktari"))
            {
                dgvUrunler.Columns["StokMiktari"].HeaderText = "Stok";
                dgvUrunler.Columns["StokMiktari"].FillWeight = 10;
            }
            if (dgvUrunler.Columns.Contains("KritikStokSeviyesi"))
            {
                dgvUrunler.Columns["KritikStokSeviyesi"].HeaderText = "Kritik";
                dgvUrunler.Columns["KritikStokSeviyesi"].FillWeight = 10;
            }
        }

        private void FormuTemizle()
        {
            seciliUrunId = 0;
            txtBarkod.Clear();
            txtUrunAdi.Clear();
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            if (cmbTedarikci.Items.Count > 0) cmbTedarikci.SelectedIndex = 0;
            nudFiyat.Value = 0;
            nudStok.Value = 0;
            nudKritik.Value = 10;
            dgvUrunler.ClearSelection();
            txtBarkod.Focus();
        }

        private bool GirdileriDogrula()
        {
            if (string.IsNullOrWhiteSpace(txtBarkod.Text))
            {
                MessageBox.Show("Lütfen ürün barkodunu girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBarkod.Focus();
                return false;
            }
            if (string.IsNullOrWhiteSpace(txtUrunAdi.Text))
            {
                MessageBox.Show("Lütfen ürün adını girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUrunAdi.Focus();
                return false;
            }
            if (cmbKategori.SelectedValue == null || cmbTedarikci.SelectedValue == null)
            {
                MessageBox.Show("Lütfen kategori ve tedarikçi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    "sp_Urunler_Ekle",
                    new SqlParameter("@Barkod", txtBarkod.Text.Trim()),
                    new SqlParameter("@UrunAdi", txtUrunAdi.Text.Trim()),
                    new SqlParameter("@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue)),
                    new SqlParameter("@TedarikciID", Convert.ToInt32(cmbTedarikci.SelectedValue)),
                    new SqlParameter("@Fiyat", nudFiyat.Value),
                    new SqlParameter("@StokMiktari", Convert.ToInt32(nudStok.Value)),
                    new SqlParameter("@KritikStokSeviyesi", Convert.ToInt32(nudKritik.Value))
                );

                UrunleriListele();
                FormuTemizle();
                MessageBox.Show("Ürün başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliUrunId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan güncellenecek ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!GirdileriDogrula()) return;

            try
            {
                DbHelper.ExecuteNonQuery(
                    "sp_Urunler_Guncelle",
                    new SqlParameter("@UrunID", seciliUrunId),
                    new SqlParameter("@Barkod", txtBarkod.Text.Trim()),
                    new SqlParameter("@UrunAdi", txtUrunAdi.Text.Trim()),
                    new SqlParameter("@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue)),
                    new SqlParameter("@TedarikciID", Convert.ToInt32(cmbTedarikci.SelectedValue)),
                    new SqlParameter("@Fiyat", nudFiyat.Value),
                    new SqlParameter("@StokMiktari", Convert.ToInt32(nudStok.Value)),
                    new SqlParameter("@KritikStokSeviyesi", Convert.ToInt32(nudKritik.Value))
                );

                UrunleriListele();
                FormuTemizle();
                MessageBox.Show("Ürün güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliUrunId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan silinecek ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili ürünü silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DbHelper.ExecuteNonQuery("sp_Urunler_Sil", new SqlParameter("@UrunID", seciliUrunId));
                UrunleriListele();
                FormuTemizle();
                MessageBox.Show("Ürün silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e) => FormuTemizle();

        private void btnAra_Click(object sender, EventArgs e)
        {
            int katId = cmbKategoriFiltre.SelectedValue != null ? Convert.ToInt32(cmbKategoriFiltre.SelectedValue) : 0;
            UrunleriListele(txtAra.Text, katId);
        }

        private void btnTumunuGoster_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            if (cmbKategoriFiltre.Items.Count > 0) cmbKategoriFiltre.SelectedIndex = 0;
            UrunleriListele();
        }

        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvUrunler.Rows[e.RowIndex];
                seciliUrunId = Convert.ToInt32(satir.Cells["UrunID"].Value);
                txtBarkod.Text = satir.Cells["Barkod"].Value?.ToString();
                txtUrunAdi.Text = satir.Cells["UrunAdi"].Value?.ToString();
                cmbKategori.SelectedValue = Convert.ToInt32(satir.Cells["KategoriID"].Value);
                cmbTedarikci.SelectedValue = Convert.ToInt32(satir.Cells["TedarikciID"].Value);
                nudFiyat.Value = Convert.ToDecimal(satir.Cells["Fiyat"].Value);
                nudStok.Value = Convert.ToInt32(satir.Cells["StokMiktari"].Value);
                nudKritik.Value = Convert.ToInt32(satir.Cells["KritikStokSeviyesi"].Value);
            }
        }
    }
}
