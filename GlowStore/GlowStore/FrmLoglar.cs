using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GlowStore
{
    public partial class FrmLoglar : Form
    {
        private bool yukleniyor = true;

        public FrmLoglar()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        private void FrmLoglar_Load(object sender, EventArgs e)
        {
            TemaUygula();
            cmbIslemTuru.SelectedIndex = 0;
            yukleniyor = false;
            LoglariListele();
        }

        private void TemaUygula()
        {
            TemaHelper.FormUygula(this);
            TemaHelper.KartUygula(pnlFiltre, TemaHelper.Altin);
            TemaHelper.KartUygula(pnlListe);

            TemaHelper.EtiketBaslikUygula(lblBaslik);
            TemaHelper.EtiketAlanUygula(lblTur);
            lblAltBaslik.ForeColor = TemaHelper.IkincilMetin;
            lblKayitSayisi.ForeColor = TemaHelper.Bordo;
            lblKayitSayisi.Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);

            TemaHelper.InputUygula(cmbIslemTuru, txtAra);
            TemaHelper.ButonBirincil(btnAra);
            TemaHelper.ButonAltin(btnYenile);

            TemaHelper.TabloUygula(dgvLoglar, true);
            dgvLoglar.RowTemplate.Height = 36;
            dgvLoglar.CellFormatting += DgvLoglar_CellFormatting;
            dgvLoglar.CellPainting += DgvLoglar_CellPainting;
        }

        private void LoglariListele()
        {
            try
            {
                string tur = cmbIslemTuru.SelectedItem?.ToString();
                DataTable dt = DbHelper.ExecuteDataTable(
                    "sp_LoglariListele",
                    new SqlParameter("@IslemTuru", string.IsNullOrWhiteSpace(tur) || tur == "Tümü" ? (object)DBNull.Value : tur),
                    new SqlParameter("@AramaMetni", DbHelper.DbNullVeyaMetin(txtAra.Text))
                );

                dgvLoglar.DataSource = dt;
                lblKayitSayisi.Text = string.Format("{0} kayıt listelendi", dt.Rows.Count);
                SutunlariDuzenle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İşlem logları yüklenirken hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SutunlariDuzenle()
        {
            if (dgvLoglar.Columns.Contains("UrunID")) dgvLoglar.Columns["UrunID"].Visible = false;
            if (dgvLoglar.Columns.Contains("SatisID")) dgvLoglar.Columns["SatisID"].Visible = false;

            if (dgvLoglar.Columns.Contains("LogID"))
            {
                dgvLoglar.Columns["LogID"].HeaderText = "ID";
                dgvLoglar.Columns["LogID"].FillWeight = 8;
            }
            if (dgvLoglar.Columns.Contains("Tarih"))
            {
                dgvLoglar.Columns["Tarih"].HeaderText = "Tarih";
                dgvLoglar.Columns["Tarih"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm:ss";
                dgvLoglar.Columns["Tarih"].FillWeight = 18;
            }
            if (dgvLoglar.Columns.Contains("Kullanici"))
            {
                dgvLoglar.Columns["Kullanici"].HeaderText = "Kullanıcı";
                dgvLoglar.Columns["Kullanici"].FillWeight = 16;
            }
            if (dgvLoglar.Columns.Contains("IslemTuru"))
            {
                dgvLoglar.Columns["IslemTuru"].HeaderText = "İşlem Türü";
                dgvLoglar.Columns["IslemTuru"].FillWeight = 15;
            }
            if (dgvLoglar.Columns.Contains("TabloAdi"))
            {
                dgvLoglar.Columns["TabloAdi"].HeaderText = "Tablo";
                dgvLoglar.Columns["TabloAdi"].FillWeight = 14;
            }
            if (dgvLoglar.Columns.Contains("Aciklama"))
            {
                dgvLoglar.Columns["Aciklama"].HeaderText = "Açıklama";
                dgvLoglar.Columns["Aciklama"].FillWeight = 48;
            }
        }

        private void DgvLoglar_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || !dgvLoglar.Columns.Contains("IslemTuru")) return;

            string tur = dgvLoglar.Rows[e.RowIndex].Cells["IslemTuru"].Value?.ToString();
            if (tur == "Silme" || tur == "Kritik Stok")
            {
                e.CellStyle.BackColor = Color.FromArgb(253, 244, 245);
            }
            else if (tur == "Ekleme")
            {
                e.CellStyle.BackColor = Color.FromArgb(245, 250, 247);
            }
            else if (tur == "Satış")
            {
                e.CellStyle.BackColor = Color.FromArgb(252, 247, 239);
            }
        }

        private void DgvLoglar_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvLoglar.Columns[e.ColumnIndex].Name != "IslemTuru" || e.Value == null) return;

            string tur = e.Value.ToString();
            e.PaintBackground(e.ClipBounds, true);

            Color bg;
            Color fg;
            switch (tur)
            {
                case "Silme":
                    bg = TemaHelper.Bordo;
                    fg = TemaHelper.KartZemin;
                    break;
                case "Kritik Stok":
                    bg = TemaHelper.KritikZemin;
                    fg = TemaHelper.TehlikeBordo;
                    break;
                case "Ekleme":
                    bg = TemaHelper.BasariZemin;
                    fg = TemaHelper.BasariYesil;
                    break;
                case "Satış":
                    bg = Color.FromArgb(251, 240, 224);
                    fg = Color.FromArgb(139, 94, 32);
                    break;
                default: // Güncelleme
                    bg = Color.FromArgb(239, 229, 218);
                    fg = TemaHelper.KoyuMetin;
                    break;
            }

            Rectangle cell = e.CellBounds;
            int pillH = 22;
            int pillW = Math.Min(cell.Width - 12, 106);
            RectangleF pill = new RectangleF(
                cell.X + 8,
                cell.Y + (cell.Height - pillH) / 2f,
                pillW,
                pillH);

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (GraphicsPath path = GraphicsExtensions.CreateRoundedRect(pill, pillH / 2f))
            using (SolidBrush brush = new SolidBrush(bg))
            {
                e.Graphics.FillPath(brush, path);
            }

            using (Font badgeFont = new Font("Segoe UI Semibold", 8F, FontStyle.Bold))
            {
                TextRenderer.DrawText(e.Graphics, tur, badgeFont, Rectangle.Round(pill), fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }

            e.Handled = true;
        }

        private void cmbIslemTuru_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!yukleniyor)
            {
                LoglariListele();
            }
        }

        private void btnAra_Click(object sender, EventArgs e) => LoglariListele();

        private void txtAra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                LoglariListele();
            }
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            yukleniyor = true;
            cmbIslemTuru.SelectedIndex = 0;
            yukleniyor = false;
            LoglariListele();
        }
    }
}
