using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace GlowStore
{
    public partial class FrmRaporlar : Form
    {
        private RoundedButton[] raporButonlari;

        public FrmRaporlar()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        private void FrmRaporlar_Load(object sender, EventArgs e)
        {
            raporButonlari = new[]
            {
                btnEnPahaliUrun,
                btnEnCokAlanMusteri,
                btnEnCokSatilan,
                btnKategoriSatis,
                btnKritikStok,
                btnTarihAraligi,
                btnHicSatilmayan,
                btnTedarikciOzet
            };

            dtpBaslangic.Value = DateTime.Today.AddMonths(-6);
            dtpBitis.Value = DateTime.Today;

            TemaUygula();
            btnEnPahaliUrun_Click(btnEnPahaliUrun, EventArgs.Empty);
        }

        private void TemaUygula()
        {
            TemaHelper.FormUygula(this);
            TemaHelper.KartUygula(pnlSol, TemaHelper.Altin);
            TemaHelper.KartUygula(pnlSag);

            TemaHelper.EtiketBaslikUygula(lblRaporMenuBaslik);
            TemaHelper.EtiketBaslikUygula(lblRaporBaslik);
            lblRaporAciklama.ForeColor = TemaHelper.IkincilMetin;
            lblKayitSayisi.ForeColor = TemaHelper.Bordo;
            lblKayitSayisi.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold);

            TemaHelper.InputUygula(dtpBaslangic, dtpBitis);
            TemaHelper.ButonBirincil(btnTarihGetir);
            TemaHelper.ButonAltin(btnCsvAktar);
            TemaHelper.TabloUygula(dgvRapor, true);
        }

        private void AktifRaporButonu(RoundedButton aktif, bool tarihFiltresiGoster)
        {
            foreach (RoundedButton btn in raporButonlari)
            {
                if (btn == aktif)
                {
                    TemaHelper.ButonBirincil(btn);
                    btn.ShowActiveBar = true;
                }
                else
                {
                    TemaHelper.ButonNotr(btn);
                    btn.ShowActiveBar = false;
                }
            }

            dtpBaslangic.Visible = tarihFiltresiGoster;
            lblTire.Visible = tarihFiltresiGoster;
            dtpBitis.Visible = tarihFiltresiGoster;
            btnTarihGetir.Visible = tarihFiltresiGoster;
        }

        private void RaporCalistir(string spAdi, string baslik, string aciklama, RoundedButton kaynakButon,
            bool tarihFiltresi = false, params SqlParameter[] parametreler)
        {
            AktifRaporButonu(kaynakButon, tarihFiltresi);
            lblRaporBaslik.Text = baslik;
            lblRaporAciklama.Text = aciklama;

            try
            {
                DataTable dt = DbHelper.ExecuteDataTable(spAdi, parametreler);
                dgvRapor.DataSource = dt;
                lblKayitSayisi.Text = string.Format("{0} kayıt listelendi", dt.Rows.Count);
                SutunFormatla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Rapor çalıştırılırken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SutunFormatla()
        {
            string[] paraSutunlari = { "Fiyat", "ToplamHarcama", "ToplamCiro", "GunlukCiro", "ToplamStokDegeri" };
            foreach (string col in paraSutunlari)
            {
                if (dgvRapor.Columns.Contains(col))
                {
                    dgvRapor.Columns[col].DefaultCellStyle.Format = "C2";
                }
            }

            if (dgvRapor.Columns.Contains("SatisGunu"))
            {
                dgvRapor.Columns["SatisGunu"].DefaultCellStyle.Format = "dd.MM.yyyy";
            }
        }

        private void btnEnPahaliUrun_Click(object sender, EventArgs e)
        {
            RaporCalistir(
                "sp_Rapor_EnPahaliUrun",
                "En Pahalı Ürün",
                "Birim fiyatı en yüksek olan kozmetik ürününü listeler.",
                btnEnPahaliUrun);
        }

        private void btnEnCokAlanMusteri_Click(object sender, EventArgs e)
        {
            RaporCalistir(
                "sp_Rapor_EnCokUrunAlanMusteri",
                "En Çok Ürün Alan Müşteriler",
                "Toplam satın alınan ürün adedi ve harcamaya göre ilk 5 müşteriyi listeler.",
                btnEnCokAlanMusteri);
        }

        private void btnEnCokSatilan_Click(object sender, EventArgs e)
        {
            RaporCalistir(
                "sp_Rapor_EnCokSatilanUrunler",
                "En Çok Satılan Ürünler",
                "Satış adedi en yüksek ilk 10 ürünü ve toplam cirolarını gösterir.",
                btnEnCokSatilan);
        }

        private void btnKategoriSatis_Click(object sender, EventArgs e)
        {
            RaporCalistir(
                "sp_Rapor_KategoriBazliSatislar",
                "Kategori Bazlı Satış Özeti",
                "Kategorilere göre toplam satılan ürün adedini ve ciro dağılımını gösterir.",
                btnKategoriSatis);
        }

        private void btnKritikStok_Click(object sender, EventArgs e)
        {
            RaporCalistir(
                "sp_Rapor_KritikStoktakiUrunler",
                "Kritik Stoktaki Ürünler",
                "Stok miktarı kritik stok seviyesinin altında veya eşit olan ürünleri listeler.",
                btnKritikStok);
        }

        private void btnTarihAraligi_Click(object sender, EventArgs e) => TarihAraligiRaporuGetir();
        private void btnTarihGetir_Click(object sender, EventArgs e) => TarihAraligiRaporuGetir();

        private void TarihAraligiRaporuGetir()
        {
            RaporCalistir(
                "sp_Rapor_TarihAraligiSatislar",
                "Tarih Aralıklı Satış Analizi",
                "Seçili tarih aralığındaki günlük satış sayısı, ürün adedi ve ciro özeti.",
                btnTarihAraligi,
                true,
                new SqlParameter("@BaslangicTarihi", dtpBaslangic.Value.Date),
                new SqlParameter("@BitisTarihi", dtpBitis.Value.Date));
        }

        private void btnHicSatilmayan_Click(object sender, EventArgs e)
        {
            RaporCalistir(
                "sp_Rapor_HicSatilmayanUrunler",
                "Hiç Satılmayan Ürünler",
                "Henüz satış kaydı bulunmayan ürünleri listeler (LEFT JOIN analizi).",
                btnHicSatilmayan);
        }

        private void btnTedarikciOzet_Click(object sender, EventArgs e)
        {
            RaporCalistir(
                "sp_Rapor_TedarikciBazliOzet",
                "Tedarikçi Bazlı Stok Özeti",
                "Tedarikçilere göre ürün çeşidi sayısı, toplam stok adedi ve stok değerini gösterir.",
                btnTedarikciOzet);
        }

        private void btnCsvAktar_Click(object sender, EventArgs e)
        {
            if (dgvRapor.Rows.Count == 0)
            {
                MessageBox.Show("Dışa aktarılacak rapor verisi bulunmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV Dosyası (*.csv)|*.csv";
                sfd.FileName = "GlowStore_Rapor_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv";

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < dgvRapor.Columns.Count; i++)
                {
                    sb.Append(dgvRapor.Columns[i].HeaderText);
                    if (i < dgvRapor.Columns.Count - 1) sb.Append(";");
                }
                sb.AppendLine();

                foreach (DataGridViewRow row in dgvRapor.Rows)
                {
                    for (int i = 0; i < dgvRapor.Columns.Count; i++)
                    {
                        string val = row.Cells[i].Value?.ToString().Replace(";", ",") ?? string.Empty;
                        sb.Append(val);
                        if (i < dgvRapor.Columns.Count - 1) sb.Append(";");
                    }
                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Rapor CSV olarak kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
