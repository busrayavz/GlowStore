using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GlowStore
{
    public partial class FrmStokTakibi : Form
    {
        private DataTable urunTablosu;

        public FrmStokTakibi()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        private void FrmStokTakibi_Load(object sender, EventArgs e)
        {
            TemaUygula();
            VerileriYukle();
        }

        private void TemaUygula()
        {
            TemaHelper.FormUygula(this);
            TemaHelper.KartUygula(pnlStokIslem, TemaHelper.Altin);
            TemaHelper.KartUygula(pnlTabKart);

            tabKritikUrunler.BackColor = TemaHelper.KartZemin;
            tabTumStoklar.BackColor = TemaHelper.KartZemin;
            tabTriggerLog.BackColor = TemaHelper.KartZemin;

            TemaHelper.EtiketBaslikUygula(lblIslemBaslik);
            TemaHelper.EtiketAlanUygula(lblUrun, lblEklenecek, lblKritikSeviye);
            lblTriggerBilgi.ForeColor = TemaHelper.IkincilMetin;

            TemaHelper.InputUygula(cmbUrun, nudEklenecekAdet, nudKritikSeviye);
            TemaHelper.ButonBirincil(btnStokGuncelle);
            TemaHelper.ButonNotr(btnYenile);

            TemaHelper.TabloUygula(dgvKritikUrunler, true);
            TemaHelper.TabloUygula(dgvTumStoklar, true);
            TemaHelper.TabloUygula(dgvTriggerLog, true);

            dgvKritikUrunler.DefaultCellStyle.BackColor = TemaHelper.KritikZemin;
            dgvKritikUrunler.DefaultCellStyle.ForeColor = TemaHelper.Bordo;
            dgvKritikUrunler.AlternatingRowsDefaultCellStyle.BackColor = TemaHelper.KritikZemin;
            dgvTumStoklar.CellFormatting += DgvTumStoklar_CellFormatting;
        }

        private void DgvTumStoklar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvTumStoklar.Columns.Contains("StokMiktari") && dgvTumStoklar.Columns.Contains("KritikStokSeviyesi"))
            {
                object stokVal = dgvTumStoklar.Rows[e.RowIndex].Cells["StokMiktari"].Value;
                object kritikVal = dgvTumStoklar.Rows[e.RowIndex].Cells["KritikStokSeviyesi"].Value;
                if (stokVal != null && kritikVal != null &&
                    stokVal != DBNull.Value && kritikVal != DBNull.Value &&
                    Convert.ToInt32(stokVal) <= Convert.ToInt32(kritikVal))
                {
                    e.CellStyle.BackColor = TemaHelper.KritikZemin;
                    e.CellStyle.ForeColor = TemaHelper.Bordo;
                }
            }
        }

        private void VerileriYukle(int? seciliUrunId = null)
        {
            try
            {
                urunTablosu = DbHelper.ExecuteDataTable("sp_Urunler_Listele");
                urunTablosu.Columns.Add("StokGorunum", typeof(string));
                foreach (DataRow row in urunTablosu.Rows)
                {
                    row["StokGorunum"] = string.Format("{0} (Mevcut: {1} | Kritik: {2})",
                        row["UrunAdi"], row["StokMiktari"], row["KritikStokSeviyesi"]);
                }

                cmbUrun.DisplayMember = "StokGorunum";
                cmbUrun.ValueMember = "UrunID";
                cmbUrun.DataSource = urunTablosu;

                if (seciliUrunId.HasValue)
                {
                    cmbUrun.SelectedValue = seciliUrunId.Value;
                }

                dgvKritikUrunler.DataSource = DbHelper.ExecuteDataTable("sp_Rapor_KritikStoktakiUrunler");
                KritikTabloDuzenle(dgvKritikUrunler);

                dgvTumStoklar.DataSource = urunTablosu.Copy();
                TumStokTabloDuzenle();

                dgvTriggerLog.DataSource = DbHelper.ExecuteDataTable("sp_KritikStokLog_Listele");
                LogTabloDuzenle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Stok bilgileri yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KritikTabloDuzenle(DataGridView dgv)
        {
            if (dgv.Columns.Contains("UrunID")) dgv.Columns["UrunID"].FillWeight = 10;
            if (dgv.Columns.Contains("Barkod")) dgv.Columns["Barkod"].FillWeight = 20;
            if (dgv.Columns.Contains("UrunAdi"))
            {
                dgv.Columns["UrunAdi"].HeaderText = "Ürün Adı";
                dgv.Columns["UrunAdi"].FillWeight = 36;
            }
            if (dgv.Columns.Contains("KategoriAdi"))
            {
                dgv.Columns["KategoriAdi"].HeaderText = "Kategori";
                dgv.Columns["KategoriAdi"].FillWeight = 20;
            }
            if (dgv.Columns.Contains("TedarikciAdi"))
            {
                dgv.Columns["TedarikciAdi"].HeaderText = "Tedarikçi";
                dgv.Columns["TedarikciAdi"].FillWeight = 22;
            }
            if (dgv.Columns.Contains("StokMiktari"))
            {
                dgv.Columns["StokMiktari"].HeaderText = "Mevcut Stok";
                dgv.Columns["StokMiktari"].FillWeight = 14;
            }
            if (dgv.Columns.Contains("KritikStokSeviyesi"))
            {
                dgv.Columns["KritikStokSeviyesi"].HeaderText = "Kritik Seviye";
                dgv.Columns["KritikStokSeviyesi"].FillWeight = 14;
            }
        }

        private void TumStokTabloDuzenle()
        {
            if (dgvTumStoklar.Columns.Contains("KategoriID")) dgvTumStoklar.Columns["KategoriID"].Visible = false;
            if (dgvTumStoklar.Columns.Contains("TedarikciID")) dgvTumStoklar.Columns["TedarikciID"].Visible = false;
            if (dgvTumStoklar.Columns.Contains("StokGorunum")) dgvTumStoklar.Columns["StokGorunum"].Visible = false;
            if (dgvTumStoklar.Columns.Contains("Fiyat"))
            {
                dgvTumStoklar.Columns["Fiyat"].HeaderText = "Fiyat";
                dgvTumStoklar.Columns["Fiyat"].DefaultCellStyle.Format = "C2";
            }
            KritikTabloDuzenle(dgvTumStoklar);
        }

        private void LogTabloDuzenle()
        {
            if (dgvTriggerLog.Columns.Contains("LogID"))
            {
                dgvTriggerLog.Columns["LogID"].HeaderText = "Log ID";
                dgvTriggerLog.Columns["LogID"].FillWeight = 12;
            }
            if (dgvTriggerLog.Columns.Contains("UrunID"))
            {
                dgvTriggerLog.Columns["UrunID"].HeaderText = "Ürün ID";
                dgvTriggerLog.Columns["UrunID"].FillWeight = 12;
            }
            if (dgvTriggerLog.Columns.Contains("UrunAdi"))
            {
                dgvTriggerLog.Columns["UrunAdi"].HeaderText = "Ürün Adı";
                dgvTriggerLog.Columns["UrunAdi"].FillWeight = 38;
            }
            if (dgvTriggerLog.Columns.Contains("MevcutStok"))
            {
                dgvTriggerLog.Columns["MevcutStok"].HeaderText = "Düşülen Stok";
                dgvTriggerLog.Columns["MevcutStok"].FillWeight = 16;
            }
            if (dgvTriggerLog.Columns.Contains("KritikSeviye"))
            {
                dgvTriggerLog.Columns["KritikSeviye"].HeaderText = "Kritik Seviye";
                dgvTriggerLog.Columns["KritikSeviye"].FillWeight = 16;
            }
            if (dgvTriggerLog.Columns.Contains("UyariTarihi"))
            {
                dgvTriggerLog.Columns["UyariTarihi"].HeaderText = "Uyarı Tarihi";
                dgvTriggerLog.Columns["UyariTarihi"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm:ss";
                dgvTriggerLog.Columns["UyariTarihi"].FillWeight = 26;
            }
        }

        private void cmbUrun_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbUrun.SelectedItem is DataRowView drv)
            {
                nudKritikSeviye.Value = Convert.ToDecimal(drv["KritikStokSeviyesi"]);
            }
        }

        private void dgvStok_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && sender is DataGridView dgv)
            {
                int urunId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["UrunID"].Value);
                cmbUrun.SelectedValue = urunId;
            }
        }

        private void btnStokGuncelle_Click(object sender, EventArgs e)
        {
            if (cmbUrun.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir ürün seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int urunId = Convert.ToInt32(cmbUrun.SelectedValue);

            try
            {
                DbHelper.ExecuteNonQuery(
                    "sp_Urunler_StokGuncelle",
                    new SqlParameter("@UrunID", urunId),
                    new SqlParameter("@EklenecekAdet", Convert.ToInt32(nudEklenecekAdet.Value)),
                    new SqlParameter("@YeniKritikSeviye", Convert.ToInt32(nudKritikSeviye.Value))
                );

                VerileriYukle(urunId);
                MessageBox.Show("Stok ve kritik seviye güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Stok Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnYenile_Click(object sender, EventArgs e) => VerileriYukle();
    }
}
