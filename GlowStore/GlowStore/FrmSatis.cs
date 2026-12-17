using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GlowStore
{
    public partial class FrmSatis : Form
    {
        private int seciliSatisId = 0;
        private int seciliDetayId = 0;

        public FrmSatis()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        private void FrmSatis_Load(object sender, EventArgs e)
        {
            TemaUygula();
            dtpBaslangic.Value = DateTime.Today.AddMonths(-3);
            dtpBitis.Value = DateTime.Today;
            MusterileriYukle();
            UrunleriYukle();
            SatislariListele();
        }

        private void TemaUygula()
        {
            TemaHelper.FormUygula(this);
            TemaHelper.KartUygula(pnlSatisBaslik, TemaHelper.Altin);
            TemaHelper.KartUygula(pnlDetayIslem, TemaHelper.Bordo);
            TemaHelper.KartUygula(pnlSatislarListe);
            TemaHelper.KartUygula(pnlDetaylarListe);

            TemaHelper.EtiketBaslikUygula(lblSatisKartBaslik);
            TemaHelper.EtiketBaslikUygula(lblDetayBaslik);
            TemaHelper.EtiketBaslikUygula(lblSatisListeBaslik);
            TemaHelper.EtiketBaslikUygula(lblDetayListeBaslik);
            TemaHelper.EtiketAlanUygula(lblMusteri, lblTarih, lblUrun, lblAdet);

            lblAktifFis.ForeColor = TemaHelper.IkincilMetin;
            lblToplamTutar.ForeColor = TemaHelper.Bordo;

            TemaHelper.InputUygula(cmbMusteri, dtpSatisTarihi, cmbUrun, nudAdet, dtpBaslangic, dtpBitis);

            TemaHelper.ButonBirincil(btnYeniSatis);
            TemaHelper.ButonAltin(btnSatisGuncelle);
            TemaHelper.ButonTehlike(btnSatisSil);

            TemaHelper.ButonBirincil(btnKalemEkle);
            TemaHelper.ButonAltin(btnKalemGuncelle);
            TemaHelper.ButonTehlike(btnKalemSil);

            TemaHelper.ButonBirincil(btnFiltrele);
            TemaHelper.ButonNotr(btnTumu);

            TemaHelper.TabloUygula(dgvSatislar, true);
            TemaHelper.TabloUygula(dgvSatisDetaylari, true);
        }

        private void MusterileriYukle()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteDataTable("sp_Musteriler_Listele");
                dt.Columns.Add("AdSoyad", typeof(string), "Ad + ' ' + Soyad + ' (' + Telefon + ')'");
                cmbMusteri.DisplayMember = "AdSoyad";
                cmbMusteri.ValueMember = "MusteriID";
                cmbMusteri.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteriler yüklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UrunleriYukle(int? seciliUrunId = null)
        {
            try
            {
                DataTable dt = DbHelper.ExecuteDataTable("sp_Urunler_Listele");
                dt.Columns.Add("Gorunum", typeof(string));
                foreach (DataRow r in dt.Rows)
                {
                    r["Gorunum"] = string.Format("{0} — {1:N2} ₺ (Stok: {2})",
                        r["UrunAdi"], r["Fiyat"], r["StokMiktari"]);
                }

                cmbUrun.DisplayMember = "Gorunum";
                cmbUrun.ValueMember = "UrunID";
                cmbUrun.DataSource = dt;

                if (seciliUrunId.HasValue)
                {
                    cmbUrun.SelectedValue = seciliUrunId.Value;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler yüklenemedi:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SatislariListele(bool filtreli = false)
        {
            try
            {
                DataTable dt = filtreli
                    ? DbHelper.ExecuteDataTable(
                        "sp_Satislar_Filtrele",
                        new SqlParameter("@BaslangicTarihi", dtpBaslangic.Value.Date),
                        new SqlParameter("@BitisTarihi", dtpBitis.Value.Date),
                        new SqlParameter("@MusteriID", DBNull.Value))
                    : DbHelper.ExecuteDataTable("sp_Satislar_Listele");

                dgvSatislar.DataSource = dt;
                if (dgvSatislar.Columns.Contains("MusteriID")) dgvSatislar.Columns["MusteriID"].Visible = false;

                if (dgvSatislar.Columns.Contains("SatisID"))
                {
                    dgvSatislar.Columns["SatisID"].HeaderText = "Fiş #";
                    dgvSatislar.Columns["SatisID"].FillWeight = 14;
                }
                if (dgvSatislar.Columns.Contains("MusteriAdSoyad"))
                {
                    dgvSatislar.Columns["MusteriAdSoyad"].HeaderText = "Müşteri";
                    dgvSatislar.Columns["MusteriAdSoyad"].FillWeight = 36;
                }
                if (dgvSatislar.Columns.Contains("SatisTarihi"))
                {
                    dgvSatislar.Columns["SatisTarihi"].HeaderText = "Tarih";
                    dgvSatislar.Columns["SatisTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    dgvSatislar.Columns["SatisTarihi"].FillWeight = 28;
                }
                if (dgvSatislar.Columns.Contains("ToplamTutar"))
                {
                    dgvSatislar.Columns["ToplamTutar"].HeaderText = "Toplam";
                    dgvSatislar.Columns["ToplamTutar"].DefaultCellStyle.Format = "C2";
                    dgvSatislar.Columns["ToplamTutar"].FillWeight = 22;
                }

                if (seciliSatisId > 0)
                {
                    SatisSeciminiGeriYukle();
                }
                else if (dgvSatislar.Rows.Count > 0)
                {
                    SatisSatiriniSec(0);
                }
                else
                {
                    SeciliSatisiTemizle();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Siparişler yüklenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SatisSeciminiGeriYukle()
        {
            for (int i = 0; i < dgvSatislar.Rows.Count; i++)
            {
                if (Convert.ToInt32(dgvSatislar.Rows[i].Cells["SatisID"].Value) == seciliSatisId)
                {
                    dgvSatislar.Rows[i].Selected = true;
                    SatisSatiriniSec(i);
                    return;
                }
            }
            if (dgvSatislar.Rows.Count > 0) SatisSatiriniSec(0);
            else SeciliSatisiTemizle();
        }

        private void SatisSatiriniSec(int rowIndex)
        {
            DataGridViewRow satir = dgvSatislar.Rows[rowIndex];
            seciliSatisId = Convert.ToInt32(satir.Cells["SatisID"].Value);
            seciliDetayId = 0;

            cmbMusteri.SelectedValue = Convert.ToInt32(satir.Cells["MusteriID"].Value);
            dtpSatisTarihi.Value = Convert.ToDateTime(satir.Cells["SatisTarihi"].Value);
            decimal toplam = Convert.ToDecimal(satir.Cells["ToplamTutar"].Value);
            string musteriAdi = satir.Cells["MusteriAdSoyad"].Value?.ToString();

            lblAktifFis.Text = string.Format("Seçili Fiş: #{0} — {1}", seciliSatisId, musteriAdi);
            lblToplamTutar.Text = string.Format("Toplam: {0:N2} ₺", toplam);

            SatisDetaylariniListele(seciliSatisId);
        }

        private void SeciliSatisiTemizle()
        {
            seciliSatisId = 0;
            seciliDetayId = 0;
            lblAktifFis.Text = "Seçili Fiş: Henüz seçilmedi";
            lblToplamTutar.Text = "Toplam: 0,00 ₺";
            dgvSatisDetaylari.DataSource = null;
        }

        private void SatisDetaylariniListele(int satisId)
        {
            try
            {
                DataTable dt = DbHelper.ExecuteDataTable("sp_SatisDetaylari_Listele", new SqlParameter("@SatisID", satisId));
                dgvSatisDetaylari.DataSource = dt;

                if (dgvSatisDetaylari.Columns.Contains("SatisDetayID")) dgvSatisDetaylari.Columns["SatisDetayID"].Visible = false;
                if (dgvSatisDetaylari.Columns.Contains("SatisID")) dgvSatisDetaylari.Columns["SatisID"].Visible = false;
                if (dgvSatisDetaylari.Columns.Contains("UrunID")) dgvSatisDetaylari.Columns["UrunID"].Visible = false;

                if (dgvSatisDetaylari.Columns.Contains("UrunAdi"))
                {
                    dgvSatisDetaylari.Columns["UrunAdi"].HeaderText = "Ürün Adı";
                    dgvSatisDetaylari.Columns["UrunAdi"].FillWeight = 46;
                }
                if (dgvSatisDetaylari.Columns.Contains("Adet"))
                {
                    dgvSatisDetaylari.Columns["Adet"].HeaderText = "Adet";
                    dgvSatisDetaylari.Columns["Adet"].FillWeight = 14;
                }
                if (dgvSatisDetaylari.Columns.Contains("BirimFiyat"))
                {
                    dgvSatisDetaylari.Columns["BirimFiyat"].HeaderText = "Birim Fiyat";
                    dgvSatisDetaylari.Columns["BirimFiyat"].DefaultCellStyle.Format = "C2";
                    dgvSatisDetaylari.Columns["BirimFiyat"].FillWeight = 20;
                }
                if (dgvSatisDetaylari.Columns.Contains("SatirToplami"))
                {
                    dgvSatisDetaylari.Columns["SatirToplami"].HeaderText = "Satır Toplamı";
                    dgvSatisDetaylari.Columns["SatirToplami"].DefaultCellStyle.Format = "C2";
                    dgvSatisDetaylari.Columns["SatirToplami"].FillWeight = 20;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sipariş detayları yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnYeniSatis_Click(object sender, EventArgs e)
        {
            if (cmbMusteri.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir müşteri seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                object sonuc = DbHelper.ExecuteScalar(
                    "sp_Satislar_Ekle",
                    new SqlParameter("@MusteriID", Convert.ToInt32(cmbMusteri.SelectedValue)),
                    new SqlParameter("@SatisTarihi", DateTime.Now)
                );

                seciliSatisId = Convert.ToInt32(sonuc);
                SatislariListele();
                MessageBox.Show(string.Format("Yeni sipariş fişi (#{0}) oluşturuldu. Şimdi sepete ürün ekleyebilirsiniz.", seciliSatisId),
                    "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSatisGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliSatisId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan güncellenecek fişi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DbHelper.ExecuteNonQuery(
                    "sp_Satislar_Guncelle",
                    new SqlParameter("@SatisID", seciliSatisId),
                    new SqlParameter("@MusteriID", Convert.ToInt32(cmbMusteri.SelectedValue)),
                    new SqlParameter("@SatisTarihi", dtpSatisTarihi.Value)
                );

                SatislariListele();
                MessageBox.Show("Sipariş fişi güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSatisSil_Click(object sender, EventArgs e)
        {
            if (seciliSatisId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan silinecek fişi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili sipariş fişini silmek istediğinize emin misiniz?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DbHelper.ExecuteNonQuery("sp_Satislar_Sil", new SqlParameter("@SatisID", seciliSatisId));
                seciliSatisId = 0;
                SatislariListele();
                MessageBox.Show("Sipariş fişi silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Silme Engellendi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKalemEkle_Click(object sender, EventArgs e)
        {
            if (seciliSatisId == 0)
            {
                MessageBox.Show("Lütfen önce bir sipariş fişi seçin veya '+ Yeni Sipariş Fişi Başlat' butonuna basın.",
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbUrun.SelectedValue == null)
            {
                MessageBox.Show("Lütfen eklenecek ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int seciliUrun = Convert.ToInt32(cmbUrun.SelectedValue);

            try
            {
                DbHelper.ExecuteNonQuery(
                    "sp_SatisDetaylari_Ekle",
                    new SqlParameter("@SatisID", seciliSatisId),
                    new SqlParameter("@UrunID", seciliUrun),
                    new SqlParameter("@Adet", Convert.ToInt32(nudAdet.Value))
                );

                UrunleriYukle(seciliUrun);
                SatislariListele();
                nudAdet.Value = 1;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Stok / Sipariş Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKalemGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliSatisId == 0 || seciliDetayId == 0)
            {
                MessageBox.Show("Lütfen önce alt tablodan güncellenecek ürün kalemini seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int seciliUrun = Convert.ToInt32(cmbUrun.SelectedValue);

            try
            {
                DbHelper.ExecuteNonQuery(
                    "sp_SatisDetaylari_Guncelle",
                    new SqlParameter("@SatisDetayID", seciliDetayId),
                    new SqlParameter("@SatisID", seciliSatisId),
                    new SqlParameter("@UrunID", seciliUrun),
                    new SqlParameter("@Adet", Convert.ToInt32(nudAdet.Value))
                );

                UrunleriYukle(seciliUrun);
                SatislariListele();
                MessageBox.Show("Sipariş kalemi güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Stok / Güncelleme Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnKalemSil_Click(object sender, EventArgs e)
        {
            if (seciliDetayId == 0)
            {
                MessageBox.Show("Lütfen önce alt tablodan çıkarılacak ürün kalemini seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Seçili kalemi siparişten çıkarmak istediğinize emin misiniz? Stok iade edilecektir.",
                "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                DbHelper.ExecuteNonQuery("sp_SatisDetaylari_Sil", new SqlParameter("@SatisDetayID", seciliDetayId));
                seciliDetayId = 0;
                UrunleriYukle();
                SatislariListele();
                MessageBox.Show("Ürün kalemi siparişten çıkarıldı ve stok güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvSatislar_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) SatisSatiriniSec(e.RowIndex);
        }

        private void dgvSatisDetaylari_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow satir = dgvSatisDetaylari.Rows[e.RowIndex];
                seciliDetayId = Convert.ToInt32(satir.Cells["SatisDetayID"].Value);
                cmbUrun.SelectedValue = Convert.ToInt32(satir.Cells["UrunID"].Value);
                nudAdet.Value = Convert.ToDecimal(satir.Cells["Adet"].Value);
            }
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            seciliSatisId = 0;
            SatislariListele(true);
        }

        private void btnTumu_Click(object sender, EventArgs e)
        {
            seciliSatisId = 0;
            SatislariListele(false);
        }
    }
}
