using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace GlowStore
{
    public partial class FrmAnaSayfa : Form
    {
        private readonly FrmAna anaForm;
        private RoundedButton[] grafikFiltreButonlari;

        private static readonly Color[] DonutRenkleri =
        {
            Color.FromArgb(88, 17, 26),    // Derin Bordo
            Color.FromArgb(148, 52, 65),   // Gül Bordo
            Color.FromArgb(197, 160, 89),  // Altın
            Color.FromArgb(176, 137, 104), // Bronz
            Color.FromArgb(216, 195, 165), // Şampanya
            Color.FromArgb(122, 101, 96)   // Vizon Kahve
        };

        public FrmAnaSayfa()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        public FrmAnaSayfa(FrmAna anaForm) : this()
        {
            this.anaForm = anaForm;
        }

        private void FrmAnaSayfa_Load(object sender, EventArgs e)
        {
            grafikFiltreButonlari = new[] { btn7G, btn30G, btn3A, btn1Y };
            TemaUygula();
            KpiVerileriniYukle();
            SatisGrafigiYukle(90, btn3A);
            CokSatanUrunleriYukle();
            SonSiparisleriYukle();
            StokDagilimiYukle();
        }

        private void TemaUygula()
        {
            TemaHelper.FormUygula(this);

            TemaHelper.KartUygula(pnlKpiSiparis);
            TemaHelper.KartUygula(pnlKpiCiro);
            TemaHelper.KartUygula(pnlKpiMusteri);
            TemaHelper.KartUygula(pnlKpiStok);
            TemaHelper.KartUygula(pnlGrafikKart);
            TemaHelper.KartUygula(pnlCokSatanKart);
            TemaHelper.KartUygula(pnlSiparislerKart);
            TemaHelper.KartUygula(pnlStokKart);

            TemaHelper.ButonBirincil(btnBannerHizli);
            TemaHelper.ButonAltin(btnBannerVitrin);

            TemaHelper.EtiketBaslikUygula(lblGrafikBaslik);
            TemaHelper.EtiketBaslikUygula(lblCokSatanBaslik);
            TemaHelper.EtiketBaslikUygula(lblSiparisBaslik);
            TemaHelper.EtiketBaslikUygula(lblStokBaslik);

            lnkTumunuGor.LinkColor = TemaHelper.Bordo;
            lnkTumunuGor.ActiveLinkColor = TemaHelper.Altin;

            Label[] kpiBasliklar = { lblKpiSiparisBaslik, lblKpiCiroBaslik, lblKpiMusteriBaslik, lblKpiStokBaslik };
            foreach (var lbl in kpiBasliklar) lbl.ForeColor = TemaHelper.IkincilMetin;

            lblKpiSiparisDeger.ForeColor = TemaHelper.KoyuMetin;
            lblKpiCiroDeger.ForeColor = TemaHelper.Bordo;
            lblKpiMusteriDeger.ForeColor = TemaHelper.KoyuMetin;
            lblKpiStokDeger.ForeColor = TemaHelper.KoyuMetin;

            lblKpiSiparisDelta.ForeColor = TemaHelper.BasariYesil;
            lblKpiCiroDelta.ForeColor = TemaHelper.BasariYesil;
            lblKpiMusteriDelta.ForeColor = TemaHelper.BasariYesil;
            lblKpiStokDelta.ForeColor = TemaHelper.Bordo;

            Label[] ikonlar = { lblKpiSiparisIkon, lblKpiCiroIkon, lblKpiMusteriIkon, lblKpiStokIkon };
            foreach (var ik in ikonlar) ik.ForeColor = TemaHelper.Altin;

            // Koyu Bordo Hızlı İşlemler Kartı butonları
            RoundedButton[] hizliBtnler = { btnHizliUrun, btnHizliSiparis, btnHizliMusteri, btnHizliRapor };
            foreach (var btn in hizliBtnler)
            {
                btn.FillColor = TemaHelper.SidebarAktifBordo;
                btn.HoverColor = Color.FromArgb(132, 49, 59);
                btn.BorderColor = Color.FromArgb(160, 232, 213, 196);
                btn.BorderThickness = 1f;
                btn.ForeColor = TemaHelper.SampanyaVurgu;
                btn.TextAlign = ContentAlignment.MiddleLeft;
                btn.Padding = new Padding(12, 0, 8, 0);
                btn.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            }

            TemaHelper.TabloUygula(dgvSonSiparisler, true);
            dgvSonSiparisler.RowTemplate.Height = 32;
            dgvSonSiparisler.CellPainting += DgvSonSiparisler_CellPainting;
        }

        private void KpiVerileriniYukle()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteDataTable("sp_Dashboard_Ozet");
                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    int siparis = Convert.ToInt32(r["ToplamSiparis"]);
                    decimal ciro = Convert.ToDecimal(r["ToplamCiro"]);
                    int musteri = Convert.ToInt32(r["ToplamMusteri"]);
                    int stokAdedi = Convert.ToInt32(r["ToplamStokAdedi"]);
                    int urunCesidi = Convert.ToInt32(r["ToplamUrun"]);
                    int kritik = Convert.ToInt32(r["KritikStokSayisi"]);

                    lblKpiSiparisDeger.Text = siparis.ToString();
                    lblKpiCiroDeger.Text = string.Format("{0:N0} ₺", ciro);
                    lblKpiMusteriDeger.Text = musteri.ToString();
                    lblKpiStokDeger.Text = stokAdedi.ToString();

                    lblKpiSiparisDelta.Text = string.Format("↗ {0} tamamlanan sipariş", siparis);
                    lblKpiCiroDelta.Text = string.Format("↗ Ort. fiş: {0:N0} ₺", siparis > 0 ? ciro / siparis : 0);
                    lblKpiMusteriDelta.Text = string.Format("↗ {0} aktif kayıtlı üye", musteri);
                    lblKpiStokDelta.Text = string.Format("● {0} çeşit / {1} kritik stok", urunCesidi, kritik);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dashboard özeti yüklenemedi:\n" + ex.Message,
                    "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void SatisGrafigiYukle(int gunSayisi, RoundedButton aktifBtn)
        {
            foreach (RoundedButton btn in grafikFiltreButonlari)
            {
                bool secili = btn == aktifBtn;
                btn.FillColor = secili ? TemaHelper.Bordo : TemaHelper.AcikSampanya;
                btn.HoverColor = secili ? TemaHelper.BordoHover : TemaHelper.SampanyaVurgu;
                btn.ForeColor = secili ? Color.White : TemaHelper.KoyuMetin;
                btn.BorderColor = secili ? TemaHelper.Bordo : TemaHelper.KartCerceve;
                btn.BorderThickness = 1f;
                btn.Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold);
            }

            try
            {
                DataTable dt = DbHelper.ExecuteDataTable(
                    "sp_Rapor_SatisGrafigi",
                    new SqlParameter("@GunSayisi", gunSayisi));

                List<ChartDataPoint> points = new List<ChartDataPoint>();
                CultureInfo tr = new CultureInfo("tr-TR");

                foreach (DataRow row in dt.Rows)
                {
                    DateTime gun = Convert.ToDateTime(row["SatisGunu"]);
                    decimal ciro = Convert.ToDecimal(row["GunlukCiro"]);
                    int adet = Convert.ToInt32(row["SiparisSayisi"]);

                    points.Add(new ChartDataPoint
                    {
                        Label = gun.ToString("dd MMM", tr),
                        Value = ciro,
                        Tooltip = string.Format("{0:dd MMMM yyyy} • {1:N2} ₺ ({2} fiş)", gun, ciro, adet)
                    });
                }

                splineSatis.SetData(points);
            }
            catch
            {
                splineSatis.SetData(null);
            }
        }

        private void CokSatanUrunleriYukle()
        {
            pnlCokSatanListe.Controls.Clear();

            try
            {
                DataTable dt = DbHelper.ExecuteDataTable("sp_Rapor_EnCokSatilanUrunler");
                int maxCount = Math.Min(5, dt.Rows.Count);
                if (maxCount == 0) return;

                decimal maxAdet = Convert.ToDecimal(dt.Rows[0]["ToplamSatilanAdet"]);
                if (maxAdet <= 0) maxAdet = 1;

                int rowH = 34;
                for (int i = 0; i < maxCount; i++)
                {
                    DataRow r = dt.Rows[i];
                    string ad = r["UrunAdi"].ToString();
                    string gorselYolu = dt.Columns.Contains("GorselYolu") && r["GorselYolu"] != DBNull.Value
                        ? r["GorselYolu"].ToString()
                        : null;
                    int adet = Convert.ToInt32(r["ToplamSatilanAdet"]);
                    int y = i * rowH;

                    Label lblSira = new Label
                    {
                        Text = (i + 1).ToString(),
                        Font = new Font("Georgia", 8.5F, FontStyle.Bold),
                        ForeColor = TemaHelper.Bordo,
                        BackColor = TemaHelper.AcikSampanya,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Size = new Size(18, 18),
                        Location = new Point(0, y + 6)
                    };

                    RoundedPictureBox picThumb = new RoundedPictureBox
                    {
                        Size = new Size(28, 28),
                        Location = new Point(22, y + 2),
                        BorderRadius = 7,
                        BorderColor = TemaHelper.KartCerceve,
                        Image = ImageHelper.OnizlemeResmiGetir(gorselYolu, 28, 28)
                    };

                    Label lblAd = new Label
                    {
                        Text = ad,
                        Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
                        ForeColor = TemaHelper.KoyuMetin,
                        AutoEllipsis = true,
                        Location = new Point(56, y + 1),
                        Size = new Size(Math.Max(90, pnlCokSatanListe.Width - 120), 17),
                        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                    };

                    Label lblAdet = new Label
                    {
                        Text = adet + " adet",
                        Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold),
                        ForeColor = TemaHelper.Bordo,
                        TextAlign = ContentAlignment.MiddleRight,
                        Location = new Point(pnlCokSatanListe.Width - 60, y + 1),
                        Size = new Size(56, 17),
                        Anchor = AnchorStyles.Top | AnchorStyles.Right
                    };

                    BurgundyProgressBar bar = new BurgundyProgressBar
                    {
                        Location = new Point(56, y + 22),
                        Size = new Size(Math.Max(90, pnlCokSatanListe.Width - 64), 6),
                        Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                        Progress = (float)(adet * 100m / maxAdet),
                        FillColor = i == 0 ? TemaHelper.Bordo : Color.FromArgb(145, 72, 82)
                    };

                    pnlCokSatanListe.Controls.Add(lblSira);
                    pnlCokSatanListe.Controls.Add(picThumb);
                    pnlCokSatanListe.Controls.Add(lblAd);
                    pnlCokSatanListe.Controls.Add(lblAdet);
                    pnlCokSatanListe.Controls.Add(bar);
                }
            }
            catch { }
        }

        private void SonSiparisleriYukle()
        {
            try
            {
                DataTable dt = DbHelper.ExecuteDataTable("sp_Satislar_Listele");
                DataTable dtOzet = new DataTable();
                dtOzet.Columns.Add("SiparisNo", typeof(string));
                dtOzet.Columns.Add("Musteri", typeof(string));
                dtOzet.Columns.Add("Tutar", typeof(decimal));
                dtOzet.Columns.Add("Durum", typeof(string));
                dtOzet.Columns.Add("Tarih", typeof(DateTime));

                int limit = Math.Min(5, dt.Rows.Count);
                for (int i = 0; i < limit; i++)
                {
                    DataRow r = dt.Rows[i];
                    string durum = i == 0 ? "Hazırlanıyor" : (i <= 2 ? "Kargoya Verildi" : "Teslim Edildi");
                    dtOzet.Rows.Add(
                        "#" + r["SatisID"],
                        r["MusteriAdSoyad"].ToString(),
                        Convert.ToDecimal(r["ToplamTutar"]),
                        durum,
                        Convert.ToDateTime(r["SatisTarihi"]));
                }

                dgvSonSiparisler.DataSource = dtOzet;

                if (dgvSonSiparisler.Columns.Contains("SiparisNo"))
                {
                    dgvSonSiparisler.Columns["SiparisNo"].HeaderText = "Fiş";
                    dgvSonSiparisler.Columns["SiparisNo"].FillWeight = 13;
                }
                if (dgvSonSiparisler.Columns.Contains("Musteri"))
                {
                    dgvSonSiparisler.Columns["Musteri"].HeaderText = "Müşteri";
                    dgvSonSiparisler.Columns["Musteri"].FillWeight = 29;
                }
                if (dgvSonSiparisler.Columns.Contains("Tutar"))
                {
                    dgvSonSiparisler.Columns["Tutar"].HeaderText = "Tutar";
                    dgvSonSiparisler.Columns["Tutar"].DefaultCellStyle.Format = "C0";
                    dgvSonSiparisler.Columns["Tutar"].FillWeight = 18;
                }
                if (dgvSonSiparisler.Columns.Contains("Durum"))
                {
                    dgvSonSiparisler.Columns["Durum"].HeaderText = "Durum";
                    dgvSonSiparisler.Columns["Durum"].FillWeight = 26;
                }
                if (dgvSonSiparisler.Columns.Contains("Tarih"))
                {
                    dgvSonSiparisler.Columns["Tarih"].HeaderText = "Tarih";
                    dgvSonSiparisler.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM";
                    dgvSonSiparisler.Columns["Tarih"].FillWeight = 14;
                }
            }
            catch { }
        }

        private void DgvSonSiparisler_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                dgvSonSiparisler.Columns[e.ColumnIndex].Name == "Durum" &&
                e.Value != null)
            {
                TemaHelper.DurumHapiCiz(e, e.Value.ToString());
            }
        }

        private void StokDagilimiYukle()
        {
            pnlDonutLegend.Controls.Clear();

            try
            {
                DataTable dt = DbHelper.ExecuteDataTable("sp_Rapor_KategoriStokDagilimi");
                List<DonutSlice> slices = new List<DonutSlice>();

                int maxLegend = Math.Min(6, dt.Rows.Count);
                decimal topPct = dt.Rows.Count > 0 ? Convert.ToDecimal(dt.Rows[0]["Yuzde"]) : 0m;
                string topCat = dt.Rows.Count > 0 ? dt.Rows[0]["KategoriAdi"].ToString() : "Stok";

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow r = dt.Rows[i];
                    Color col = DonutRenkleri[i % DonutRenkleri.Length];
                    slices.Add(new DonutSlice
                    {
                        Label = r["KategoriAdi"].ToString(),
                        Value = Convert.ToDecimal(r["ToplamStok"]),
                        Percentage = Convert.ToDecimal(r["Yuzde"]),
                        SliceColor = col
                    });

                    if (i < maxLegend)
                    {
                        int y = i * 26;
                        RoundedPanel dot = new RoundedPanel
                        {
                            Size = new Size(10, 10),
                            Location = new Point(2, y + 5),
                            BorderRadius = 5,
                            FillColor = col,
                            BorderThickness = 0
                        };

                        Label lbl = new Label
                        {
                            Text = string.Format("{0} (%{1:N1})", r["KategoriAdi"], r["Yuzde"]),
                            Font = new Font("Segoe UI", 8F),
                            ForeColor = TemaHelper.KoyuMetin,
                            AutoEllipsis = true,
                            Location = new Point(18, y + 1),
                            Size = new Size(Math.Max(90, pnlDonutLegend.Width - 20), 18),
                            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
                        };

                        pnlDonutLegend.Controls.Add(dot);
                        pnlDonutLegend.Controls.Add(lbl);
                    }
                }

                donutStok.SetData(slices, string.Format("%{0:N1}", topPct), topCat);
            }
            catch
            {
                donutStok.SetData(null, "0%", "Veri Yok");
            }
        }

        private void btn7G_Click(object sender, EventArgs e) => SatisGrafigiYukle(7, btn7G);
        private void btn30G_Click(object sender, EventArgs e) => SatisGrafigiYukle(30, btn30G);
        private void btn3A_Click(object sender, EventArgs e) => SatisGrafigiYukle(90, btn3A);
        private void btn1Y_Click(object sender, EventArgs e) => SatisGrafigiYukle(365, btn1Y);

        private void lnkTumunuGor_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            anaForm?.ModulAc("Raporlar");
        }

        private void btnHizliUrun_Click(object sender, EventArgs e) => anaForm?.ModulAc("Urunler");
        private void btnHizliSiparis_Click(object sender, EventArgs e) => anaForm?.ModulAc("Satis");
        private void btnHizliMusteri_Click(object sender, EventArgs e) => anaForm?.ModulAc("Musteriler");
        private void btnHizliRapor_Click(object sender, EventArgs e) => anaForm?.ModulAc("Raporlar");
    }
}
