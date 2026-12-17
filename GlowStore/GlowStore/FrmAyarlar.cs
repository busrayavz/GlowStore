using System;
using System.Data;
using System.Windows.Forms;

namespace GlowStore
{
    public partial class FrmAyarlar : Form
    {
        private readonly FrmAna anaForm;

        public FrmAyarlar()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        public FrmAyarlar(FrmAna anaForm) : this()
        {
            this.anaForm = anaForm;
        }

        private void FrmAyarlar_Load(object sender, EventArgs e)
        {
            TemaHelper.FormUygula(this);
            TemaHelper.KartUygula(pnlSolKart);
            TemaHelper.KartUygula(pnlSagKart);
            TemaHelper.EtiketBaslikUygula(lblSolBaslik);
            TemaHelper.EtiketBaslikUygula(lblSagBaslik);
            TemaHelper.EtiketAlanUygula(lblBaglantiBaslik);
            TemaHelper.InputUygula(txtBaglanti);
            TemaHelper.ButonBirincil(btnBaglantiTest);

            txtBaglanti.Text = DbHelper.BaglantiCumlesi;
            lblDbOzet.ForeColor = TemaHelper.KoyuMetin;
            lblTemaBilgi.ForeColor = TemaHelper.KoyuMetin;

            lblTemaBilgi.Text =
                "Uygulama: GlowStore — Kozmetik Mağazası Yönetim Otomasyonu\r\n\r\n" +
                "Tasarım Dili: Old Money / Lüks Kozmetik SaaS\r\n" +
                "• Sidebar: Derin Bordo (#58111A / #4A1219)\r\n" +
                "• Ana Zemin: Açık Sıcak Şampanya (#F8F2EC)\r\n" +
                "• Kartlar: Sütlü Krem (#FFFBF7) + İnce Çerçeve (#EADFD5)\r\n" +
                "• Vurgular: Altın & Bronz (#C5A059 / #B08968)\r\n\r\n" +
                "Veri Katmanı:\r\n" +
                "• 7 İlişkili Tablo (Foreign Key Bütünlüğü)\r\n" +
                "• Tüm CRUD, Arama & Raporlarda Stored Procedure Mimarisi\r\n" +
                "• Kritik Stok Trigger (trg_Urunler_KritikStokKontrol)\r\n" +
                "• 7 Nonclustered Index ile Sorgu Performansı";

            DbIstatistikYukle();
        }

        private void DbIstatistikYukle()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteDataTable("sp_Dashboard_Ozet");
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    lblDbOzet.Text = string.Format(
                        "Canlı Veritabanı Özeti (GlowStoreDB):\r\n\r\n" +
                        "• Kategori Sayısı: {0}\r\n" +
                        "• Tedarikçi Sayısı: {1}\r\n" +
                        "• Ürün Çeşidi: {2} (Toplam Stok: {3} adet)\r\n" +
                        "• Kayıtlı Müşteri: {4}\r\n" +
                        "• Toplam Sipariş: {5}\r\n" +
                        "• Kritik Stoktaki Ürün: {6}\r\n" +
                        "• Toplam Ciro: {7:N2} ₺",
                        r["ToplamKategori"], r["ToplamTedarikci"], r["ToplamUrun"],
                        r["ToplamStokAdedi"], r["ToplamMusteri"], r["ToplamSiparis"],
                        r["KritikStokSayisi"], r["ToplamCiro"]);
                }
            }
            catch (Exception ex)
            {
                lblDbOzet.Text = "Veritabanı özeti alınamadı:\r\n" + ex.Message;
            }
        }

        private void btnBaglantiTest_Click(object sender, EventArgs e)
        {
            anaForm?.BaglantiVeBildirimKontrol();
            if (DbHelper.BaglantiTestEt(out string hata))
            {
                DbIstatistikYukle();
                MessageBox.Show("SQL Server bağlantısı başarılı!", "Bağlantı Testi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Bağlantı başarısız:\n" + hata, "Hata",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
