using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace GlowStore
{
    public partial class FrmUrunler : Form
    {
        private int seciliUrunId = 0;
        private int seciliKategoriFiltreId = 0;
        private string seciliGorselYolu = null;
        private string bekleyenKaynakDosyaYolu = null;
        private bool vitrinModu = true;
        private readonly string baslangicArama;
        private readonly List<RoundedButton> kategoriButonlari = new List<RoundedButton>();
        private readonly Dictionary<int, RoundedPanel> vitrinKartlari = new Dictionary<int, RoundedPanel>();
        private DataTable sonUrunTablosu;

        public FrmUrunler(string baslangicArama = null)
        {
            InitializeComponent();
            DoubleBuffered = true;
            typeof(FlowLayoutPanel).InvokeMember(
                "DoubleBuffered",
                BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                null,
                flpVitrin,
                new object[] { true });

            this.baslangicArama = baslangicArama;
        }

        private void FrmUrunler_Load(object sender, EventArgs e)
        {
            TemaUygula();
            GorselOnizlemeGuncelle(null);
            KombolariVeKategoriBariniYukle();
            GorunumModuAyarla(true);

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
            lblGorselAdi.ForeColor = TemaHelper.IkincilMetin;
            lblUrunSayisi.ForeColor = TemaHelper.Bordo;
            lblUrunSayisi.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);

            TemaHelper.InputUygula(txtBarkod, txtUrunAdi, cmbKategori, cmbTedarikci, nudFiyat, nudStok, nudKritik, txtAra);

            TemaHelper.ButonAltin(btnGorselSec);
            TemaHelper.ButonNotr(btnGorselTemizle);
            TemaHelper.ButonBirincil(btnEkle);
            TemaHelper.ButonAltin(btnGuncelle);
            TemaHelper.ButonTehlike(btnSil);
            TemaHelper.ButonNotr(btnTemizle);
            TemaHelper.ButonBirincil(btnAra);
            TemaHelper.ButonNotr(btnTumunuGoster);

            TemaHelper.TabloUygula(dgvUrunler, true);
            dgvUrunler.RowTemplate.Height = 46;
            dgvUrunler.CellFormatting += DgvUrunler_CellFormatting;
            dgvUrunler.CellPainting += DgvUrunler_CellPainting;
        }

        private void GorunumModuAyarla(bool vitrin)
        {
            vitrinModu = vitrin;
            flpVitrin.Visible = vitrin;
            dgvUrunler.Visible = !vitrin;

            if (vitrin)
            {
                TemaHelper.ButonBirincil(btnVitrinGorunum);
                TemaHelper.ButonNotr(btnTabloGorunum);
                flpVitrin.BringToFront();
            }
            else
            {
                TemaHelper.ButonNotr(btnVitrinGorunum);
                TemaHelper.ButonBirincil(btnTabloGorunum);
                dgvUrunler.BringToFront();
            }
        }

        private void DgvUrunler_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvUrunler.Columns[e.ColumnIndex].Name == "Onizleme" &&
                dgvUrunler.Columns.Contains("GorselYolu"))
            {
                string yol = dgvUrunler.Rows[e.RowIndex].Cells["GorselYolu"].Value?.ToString();
                e.Value = ImageHelper.KucukResimGetir(yol, 38);
                e.FormattingApplied = true;
                return;
            }

            if (dgvUrunler.Columns[e.ColumnIndex].Name == "StokDurumu" &&
                dgvUrunler.Columns.Contains("StokMiktari") &&
                dgvUrunler.Columns.Contains("KritikStokSeviyesi"))
            {
                int stok = Convert.ToInt32(dgvUrunler.Rows[e.RowIndex].Cells["StokMiktari"].Value);
                int kritik = Convert.ToInt32(dgvUrunler.Rows[e.RowIndex].Cells["KritikStokSeviyesi"].Value);
                e.Value = stok <= kritik ? "Kritik Stok" : "Stokta";
                e.FormattingApplied = true;
                return;
            }

            if (dgvUrunler.Columns.Contains("StokMiktari") && dgvUrunler.Columns.Contains("KritikStokSeviyesi"))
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

        private void DgvUrunler_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 &&
                dgvUrunler.Columns[e.ColumnIndex].Name == "StokDurumu" &&
                dgvUrunler.Columns.Contains("StokMiktari") &&
                dgvUrunler.Columns.Contains("KritikStokSeviyesi"))
            {
                int stok = Convert.ToInt32(dgvUrunler.Rows[e.RowIndex].Cells["StokMiktari"].Value);
                int kritik = Convert.ToInt32(dgvUrunler.Rows[e.RowIndex].Cells["KritikStokSeviyesi"].Value);
                bool kritikMi = stok <= kritik;

                e.PaintBackground(e.ClipBounds, true);
                Rectangle cell = e.CellBounds;
                int pillH = 22;
                int pillW = Math.Min(cell.Width - 10, 92);
                RectangleF pill = new RectangleF(cell.X + (cell.Width - pillW) / 2f, cell.Y + (cell.Height - pillH) / 2f, pillW, pillH);

                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var path = GraphicsExtensions.CreateRoundedRect(pill, pillH / 2f))
                using (var brush = new SolidBrush(kritikMi ? TemaHelper.Bordo : TemaHelper.BasariZemin))
                {
                    e.Graphics.FillPath(brush, path);
                }

                using (Font f = new Font("Segoe UI Semibold", 7.8F, FontStyle.Bold))
                {
                    TextRenderer.DrawText(e.Graphics, kritikMi ? "Kritik Stok" : "Stokta", f,
                        Rectangle.Round(pill), kritikMi ? TemaHelper.KartZemin : TemaHelper.BasariYesil,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                }
                e.Handled = true;
            }
        }

        private void KombolariVeKategoriBariniYukle()
        {
            try
            {
                DataTable dtKat = DbHelper.ExecuteDataTable("sp_Kategoriler_Listele");
                cmbKategori.DisplayMember = "KategoriAdi";
                cmbKategori.ValueMember = "KategoriID";
                cmbKategori.DataSource = dtKat;

                KategoriBariniOlustur(dtKat);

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

        private void KategoriBariniOlustur(DataTable dtKat)
        {
            flpKategoriBar.Controls.Clear();
            kategoriButonlari.Clear();

            KategoriButonuEkle(0, "Tümü");
            foreach (DataRow row in dtKat.Rows)
            {
                KategoriButonuEkle(Convert.ToInt32(row["KategoriID"]), row["KategoriAdi"].ToString());
            }
            KategoriBarVurgula(0);
        }

        private void KategoriButonuEkle(int kategoriId, string ad)
        {
            Size textSize = TextRenderer.MeasureText(ad, new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold));
            RoundedButton btn = new RoundedButton
            {
                Text = ad,
                Tag = kategoriId,
                BorderRadius = 14,
                Size = new Size(Math.Max(68, textSize.Width + 24), 29),
                Margin = new Padding(0, 0, 8, 6),
                Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold)
            };
            btn.Click += KategoriBarButon_Click;

            kategoriButonlari.Add(btn);
            flpKategoriBar.Controls.Add(btn);
        }

        private void KategoriBarButon_Click(object sender, EventArgs e)
        {
            if (sender is RoundedButton btn && btn.Tag is int katId)
            {
                seciliKategoriFiltreId = katId;
                KategoriBarVurgula(katId);
                UrunleriListele(txtAra.Text, katId);
            }
        }

        private void KategoriBarVurgula(int aktifKategoriId)
        {
            foreach (RoundedButton btn in kategoriButonlari)
            {
                bool secili = btn.Tag is int id && id == aktifKategoriId;
                btn.FillColor = secili ? TemaHelper.Bordo : TemaHelper.AcikSampanya;
                btn.HoverColor = secili ? TemaHelper.BordoHover : TemaHelper.SampanyaVurgu;
                btn.ForeColor = secili ? Color.White : TemaHelper.KoyuMetin;
                btn.BorderColor = secili ? TemaHelper.Altin : TemaHelper.KartCerceve;
                btn.BorderThickness = 1f;
            }
        }

        private void UrunleriListele(string aramaMetni = null, int? kategoriId = null)
        {
            int hedefKat = kategoriId ?? seciliKategoriFiltreId;
            try
            {
                DataTable dt = string.IsNullOrWhiteSpace(aramaMetni) && hedefKat == 0
                    ? DbHelper.ExecuteDataTable("sp_Urunler_Listele")
                    : DbHelper.ExecuteDataTable(
                        "sp_Urunler_Ara",
                        new SqlParameter("@AramaMetni", DbHelper.DbNullVeyaMetin(aramaMetni)),
                        new SqlParameter("@KategoriID", hedefKat));

                sonUrunTablosu = dt;
                lblUrunSayisi.Text = string.Format("{0} ürün listelendi", dt.Rows.Count);

                dgvUrunler.DataSource = dt;
                SutunlariDuzenle();
                VitrinKartlariniOlustur(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ürünler yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void VitrinKartlariniOlustur(DataTable dt)
        {
            flpVitrin.SuspendLayout();
            foreach (Control c in flpVitrin.Controls)
            {
                c.Dispose();
            }
            flpVitrin.Controls.Clear();
            vitrinKartlari.Clear();

            if (dt == null || dt.Rows.Count == 0)
            {
                Label lblBos = new Label
                {
                    Text = "Bu kategoride veya arama kriterinde ürün bulunamadı.",
                    Font = new Font("Georgia", 11F, FontStyle.Italic),
                    ForeColor = TemaHelper.IkincilMetin,
                    AutoSize = true,
                    Margin = new Padding(20)
                };
                flpVitrin.Controls.Add(lblBos);
                flpVitrin.ResumeLayout();
                return;
            }

            foreach (DataRow row in dt.Rows)
            {
                int urunId = Convert.ToInt32(row["UrunID"]);
                string ad = row["UrunAdi"].ToString();
                string kat = row["KategoriAdi"].ToString();
                decimal fiyat = Convert.ToDecimal(row["Fiyat"]);
                int stok = Convert.ToInt32(row["StokMiktari"]);
                int kritik = Convert.ToInt32(row["KritikStokSeviyesi"]);
                string gorsel = dt.Columns.Contains("GorselYolu") && row["GorselYolu"] != DBNull.Value
                    ? row["GorselYolu"].ToString()
                    : null;

                bool kritikMi = stok <= kritik;
                bool seciliMi = urunId == seciliUrunId;

                RoundedPanel kart = new RoundedPanel
                {
                    Size = new Size(192, 260),
                    Margin = new Padding(0, 0, 12, 12),
                    BorderRadius = 14,
                    FillColor = TemaHelper.KartZemin,
                    BorderColor = seciliMi ? TemaHelper.Altin : (kritikMi ? Color.FromArgb(190, 88, 17, 26) : TemaHelper.KartCerceve),
                    BorderThickness = seciliMi ? 2f : 1f,
                    Cursor = Cursors.Hand,
                    Tag = urunId
                };

                RoundedPictureBox pic = new RoundedPictureBox
                {
                    Location = new Point(12, 12),
                    Size = new Size(168, 130),
                    BorderRadius = 10,
                    BorderColor = TemaHelper.KartCerceve,
                    Image = ImageHelper.OnizlemeResmiGetir(gorsel, 180, 140),
                    Cursor = Cursors.Hand
                };

                Label lblKat = new Label
                {
                    Text = kat.ToUpperInvariant(),
                    Font = new Font("Segoe UI Semibold", 7.3F, FontStyle.Bold),
                    ForeColor = TemaHelper.IkincilMetin,
                    Location = new Point(12, 148),
                    Size = new Size(92, 16),
                    AutoEllipsis = true,
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand
                };

                if (kritikMi)
                {
                    StatusBadge badgeKritik = new StatusBadge
                    {
                        Text = "Kritik Stok",
                        BadgeFillColor = TemaHelper.Bordo,
                        BadgeTextColor = TemaHelper.KartZemin,
                        Font = new Font("Segoe UI Semibold", 7F, FontStyle.Bold),
                        Location = new Point(106, 146),
                        Size = new Size(74, 19),
                        Cursor = Cursors.Hand
                    };
                    badgeKritik.Click += (s, ev) => VitrinKartiSec(urunId);
                    kart.Controls.Add(badgeKritik);
                }

                Label lblAd = new Label
                {
                    Text = ad,
                    Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold),
                    ForeColor = TemaHelper.KoyuMetin,
                    Location = new Point(12, 168),
                    Size = new Size(168, 42),
                    AutoEllipsis = true,
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand
                };

                Label lblFiyat = new Label
                {
                    Text = string.Format("{0:N2} ₺", fiyat),
                    Font = new Font("Georgia", 11F, FontStyle.Bold),
                    ForeColor = TemaHelper.Bordo,
                    Location = new Point(12, 222),
                    Size = new Size(102, 24),
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand
                };

                Label lblStokKart = new Label
                {
                    Text = string.Format("Stok: {0}", stok),
                    Font = new Font("Segoe UI Semibold", 8F, FontStyle.Bold),
                    ForeColor = kritikMi ? TemaHelper.Bordo : TemaHelper.IkincilMetin,
                    TextAlign = ContentAlignment.MiddleRight,
                    Location = new Point(114, 224),
                    Size = new Size(66, 20),
                    BackColor = Color.Transparent,
                    Cursor = Cursors.Hand
                };

                EventHandler clickHandler = (s, ev) => VitrinKartiSec(urunId);
                kart.Click += clickHandler;
                pic.Click += clickHandler;
                lblKat.Click += clickHandler;
                lblAd.Click += clickHandler;
                lblFiyat.Click += clickHandler;
                lblStokKart.Click += clickHandler;

                kart.Controls.Add(pic);
                kart.Controls.Add(lblKat);
                kart.Controls.Add(lblAd);
                kart.Controls.Add(lblFiyat);
                kart.Controls.Add(lblStokKart);

                vitrinKartlari[urunId] = kart;
                flpVitrin.Controls.Add(kart);
            }

            flpVitrin.ResumeLayout();
        }

        private void VitrinKartiSec(int urunId)
        {
            if (sonUrunTablosu == null) return;

            foreach (DataRow row in sonUrunTablosu.Rows)
            {
                if (Convert.ToInt32(row["UrunID"]) == urunId)
                {
                    UrunSatiriniFormaYukle(row);
                    break;
                }
            }

            foreach (var kvp in vitrinKartlari)
            {
                bool secili = kvp.Key == urunId;
                kvp.Value.BorderColor = secili ? TemaHelper.Altin : TemaHelper.KartCerceve;
                kvp.Value.BorderThickness = secili ? 2f : 1f;
            }
        }

        private void UrunSatiriniFormaYukle(DataRow row)
        {
            seciliUrunId = Convert.ToInt32(row["UrunID"]);
            txtBarkod.Text = row["Barkod"]?.ToString();
            txtUrunAdi.Text = row["UrunAdi"]?.ToString();
            cmbKategori.SelectedValue = Convert.ToInt32(row["KategoriID"]);
            cmbTedarikci.SelectedValue = Convert.ToInt32(row["TedarikciID"]);
            nudFiyat.Value = Convert.ToDecimal(row["Fiyat"]);
            nudStok.Value = Convert.ToInt32(row["StokMiktari"]);
            nudKritik.Value = Convert.ToInt32(row["KritikStokSeviyesi"]);

            bekleyenKaynakDosyaYolu = null;
            seciliGorselYolu = row.Table.Columns.Contains("GorselYolu") && row["GorselYolu"] != DBNull.Value
                ? row["GorselYolu"]?.ToString()
                : null;
            GorselOnizlemeGuncelle(seciliGorselYolu);
        }

        private void SutunlariDuzenle()
        {
            if (!dgvUrunler.Columns.Contains("Onizleme"))
            {
                DataGridViewImageColumn imgCol = new DataGridViewImageColumn
                {
                    Name = "Onizleme",
                    HeaderText = "Görsel",
                    ImageLayout = DataGridViewImageCellLayout.Zoom,
                    Width = 54,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    ReadOnly = true
                };
                dgvUrunler.Columns.Insert(0, imgCol);
            }
            else
            {
                dgvUrunler.Columns["Onizleme"].DisplayIndex = 0;
            }

            if (!dgvUrunler.Columns.Contains("StokDurumu"))
            {
                DataGridViewTextBoxColumn durumCol = new DataGridViewTextBoxColumn
                {
                    Name = "StokDurumu",
                    HeaderText = "Durum",
                    ReadOnly = true,
                    FillWeight = 16
                };
                dgvUrunler.Columns.Add(durumCol);
            }

            if (dgvUrunler.Columns.Contains("KategoriID")) dgvUrunler.Columns["KategoriID"].Visible = false;
            if (dgvUrunler.Columns.Contains("TedarikciID")) dgvUrunler.Columns["TedarikciID"].Visible = false;
            if (dgvUrunler.Columns.Contains("GorselYolu")) dgvUrunler.Columns["GorselYolu"].Visible = false;

            if (dgvUrunler.Columns.Contains("UrunID"))
            {
                dgvUrunler.Columns["UrunID"].HeaderText = "ID";
                dgvUrunler.Columns["UrunID"].FillWeight = 8;
            }
            if (dgvUrunler.Columns.Contains("Barkod"))
            {
                dgvUrunler.Columns["Barkod"].HeaderText = "Barkod";
                dgvUrunler.Columns["Barkod"].FillWeight = 18;
            }
            if (dgvUrunler.Columns.Contains("UrunAdi"))
            {
                dgvUrunler.Columns["UrunAdi"].HeaderText = "Ürün Adı";
                dgvUrunler.Columns["UrunAdi"].FillWeight = 32;
            }
            if (dgvUrunler.Columns.Contains("KategoriAdi"))
            {
                dgvUrunler.Columns["KategoriAdi"].HeaderText = "Kategori";
                dgvUrunler.Columns["KategoriAdi"].FillWeight = 17;
            }
            if (dgvUrunler.Columns.Contains("TedarikciAdi"))
            {
                dgvUrunler.Columns["TedarikciAdi"].HeaderText = "Tedarikçi";
                dgvUrunler.Columns["TedarikciAdi"].FillWeight = 18;
            }
            if (dgvUrunler.Columns.Contains("Fiyat"))
            {
                dgvUrunler.Columns["Fiyat"].HeaderText = "Fiyat";
                dgvUrunler.Columns["Fiyat"].DefaultCellStyle.Format = "C2";
                dgvUrunler.Columns["Fiyat"].FillWeight = 13;
            }
            if (dgvUrunler.Columns.Contains("StokMiktari"))
            {
                dgvUrunler.Columns["StokMiktari"].HeaderText = "Stok";
                dgvUrunler.Columns["StokMiktari"].FillWeight = 8;
            }
            if (dgvUrunler.Columns.Contains("KritikStokSeviyesi"))
            {
                dgvUrunler.Columns["KritikStokSeviyesi"].Visible = false;
            }
        }

        private void GorselOnizlemeGuncelle(string yolVeyaDosya)
        {
            picUrunGorsel.Image = ImageHelper.OnizlemeResmiGetir(yolVeyaDosya, 140, 140);
            lblGorselAdi.Text = string.IsNullOrWhiteSpace(yolVeyaDosya)
                ? "Varsayılan kozmetik görseli"
                : Path.GetFileName(yolVeyaDosya);
        }

        private void FormuTemizle()
        {
            seciliUrunId = 0;
            seciliGorselYolu = null;
            bekleyenKaynakDosyaYolu = null;
            GorselOnizlemeGuncelle(null);

            txtBarkod.Clear();
            txtUrunAdi.Clear();
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            if (cmbTedarikci.Items.Count > 0) cmbTedarikci.SelectedIndex = 0;
            nudFiyat.Value = 0;
            nudStok.Value = 0;
            nudKritik.Value = 10;
            dgvUrunler.ClearSelection();

            foreach (var kvp in vitrinKartlari)
            {
                kvp.Value.BorderColor = TemaHelper.KartCerceve;
                kvp.Value.BorderThickness = 1f;
            }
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

        private string KaydedilecekGorselAdiHazirla()
        {
            if (!string.IsNullOrWhiteSpace(bekleyenKaynakDosyaYolu))
            {
                return ImageHelper.YeniGorselKaydet(bekleyenKaynakDosyaYolu);
            }
            return seciliGorselYolu;
        }

        private void btnGorselSec_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Ürün Görseli Seç";
                ofd.Filter = "Görsel Dosyaları (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    bekleyenKaynakDosyaYolu = ofd.FileName;
                    GorselOnizlemeGuncelle(bekleyenKaynakDosyaYolu);
                }
            }
        }

        private void btnGorselTemizle_Click(object sender, EventArgs e)
        {
            seciliGorselYolu = null;
            bekleyenKaynakDosyaYolu = null;
            GorselOnizlemeGuncelle(null);
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (!GirdileriDogrula()) return;

            try
            {
                string kayitliGorsel = KaydedilecekGorselAdiHazirla();

                DbHelper.ExecuteNonQuery(
                    "sp_Urunler_Ekle",
                    new SqlParameter("@Barkod", txtBarkod.Text.Trim()),
                    new SqlParameter("@UrunAdi", txtUrunAdi.Text.Trim()),
                    new SqlParameter("@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue)),
                    new SqlParameter("@TedarikciID", Convert.ToInt32(cmbTedarikci.SelectedValue)),
                    new SqlParameter("@Fiyat", nudFiyat.Value),
                    new SqlParameter("@StokMiktari", Convert.ToInt32(nudStok.Value)),
                    new SqlParameter("@KritikStokSeviyesi", Convert.ToInt32(nudKritik.Value)),
                    new SqlParameter("@GorselYolu", DbHelper.DbNullVeyaMetin(kayitliGorsel))
                );

                UrunleriListele(txtAra.Text, seciliKategoriFiltreId);
                FormuTemizle();
                MessageBox.Show("Ürün başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görsel kaydedilirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (seciliUrunId == 0)
            {
                MessageBox.Show("Lütfen önce vitrinden veya tablodan güncellenecek ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!GirdileriDogrula()) return;

            try
            {
                string kayitliGorsel = KaydedilecekGorselAdiHazirla();

                DbHelper.ExecuteNonQuery(
                    "sp_Urunler_Guncelle",
                    new SqlParameter("@UrunID", seciliUrunId),
                    new SqlParameter("@Barkod", txtBarkod.Text.Trim()),
                    new SqlParameter("@UrunAdi", txtUrunAdi.Text.Trim()),
                    new SqlParameter("@KategoriID", Convert.ToInt32(cmbKategori.SelectedValue)),
                    new SqlParameter("@TedarikciID", Convert.ToInt32(cmbTedarikci.SelectedValue)),
                    new SqlParameter("@Fiyat", nudFiyat.Value),
                    new SqlParameter("@StokMiktari", Convert.ToInt32(nudStok.Value)),
                    new SqlParameter("@KritikStokSeviyesi", Convert.ToInt32(nudKritik.Value)),
                    new SqlParameter("@GorselYolu", DbHelper.DbNullVeyaMetin(kayitliGorsel))
                );

                UrunleriListele(txtAra.Text, seciliKategoriFiltreId);
                FormuTemizle();
                MessageBox.Show("Ürün güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                MessageBox.Show(DbHelper.HataMesajiniFormatla(ex), "Veritabanı Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Görsel güncellenirken hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliUrunId == 0)
            {
                MessageBox.Show("Lütfen önce silinecek ürünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                UrunleriListele(txtAra.Text, seciliKategoriFiltreId);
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
            UrunleriListele(txtAra.Text, seciliKategoriFiltreId);
        }

        private void txtAra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                UrunleriListele(txtAra.Text, seciliKategoriFiltreId);
            }
        }

        private void btnTumunuGoster_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            seciliKategoriFiltreId = 0;
            KategoriBarVurgula(0);
            UrunleriListele(null, 0);
        }

        private void btnVitrinGorunum_Click(object sender, EventArgs e) => GorunumModuAyarla(true);
        private void btnTabloGorunum_Click(object sender, EventArgs e) => GorunumModuAyarla(false);

        private void dgvUrunler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvUrunler.Rows[e.RowIndex].DataBoundItem is DataRowView drv)
            {
                UrunSatiriniFormaYukle(drv.Row);
            }
        }
    }
}
