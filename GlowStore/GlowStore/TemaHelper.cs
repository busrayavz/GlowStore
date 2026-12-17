using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GlowStore
{
    /// <summary>
    /// GlowStore "Old Money / Lüks Kozmetik" görsel tema yardımcısı.
    /// </summary>
    public static class TemaHelper
    {
        // Kesin Renk Paleti
        public static readonly Color SidebarBordo = Color.FromArgb(88, 17, 26);         // #58111A
        public static readonly Color SidebarDerinBordo = Color.FromArgb(74, 18, 25);    // #4A1219
        public static readonly Color SidebarAktifBordo = Color.FromArgb(110, 38, 46);   // #6E262E
        public static readonly Color SidebarAktifKenar = Color.FromArgb(232, 213, 196); // #E8D5C4

        public static readonly Color AnaZemin = Color.FromArgb(248, 242, 236);          // #F8F2EC
        public static readonly Color KartZemin = Color.FromArgb(255, 251, 247);         // #FFFBF7
        public static readonly Color KartCerceve = Color.FromArgb(234, 223, 213);       // #EADFD5
        public static readonly Color AcikSampanya = Color.FromArgb(242, 232, 222);      // #F2E8DE
        public static readonly Color SampanyaVurgu = Color.FromArgb(232, 213, 196);     // #E8D5C4

        public static readonly Color Bordo = Color.FromArgb(88, 17, 26);                // #58111A
        public static readonly Color BordoHover = Color.FromArgb(110, 38, 46);          // #6E262E
        public static readonly Color KoyuMetin = Color.FromArgb(46, 30, 27);            // #2E1E1B
        public static readonly Color IkincilMetin = Color.FromArgb(122, 101, 96);       // #7A6560
        public static readonly Color Altin = Color.FromArgb(197, 160, 89);              // #C5A059
        public static readonly Color Bronz = Color.FromArgb(176, 137, 104);             // #B08968

        public static readonly Color TehlikeBordo = Color.FromArgb(145, 32, 46);        // #91202E
        public static readonly Color BasariYesil = Color.FromArgb(30, 107, 71);         // #1E6B47
        public static readonly Color BasariZemin = Color.FromArgb(226, 243, 234);       // #E2F3EA
        public static readonly Color KritikZemin = Color.FromArgb(252, 232, 234);       // #FCE8EA

        // Geriye dönük uyumluluk alias'ları
        public static Color ZeminKrem => AnaZemin;
        public static Color KartBeyaz => KartZemin;
        public static Color AltinBronz => Altin;
        public static Color SolukMetin => IkincilMetin;

        public static void FormUygula(Form frm)
        {
            frm.BackColor = AnaZemin;
            frm.ForeColor = KoyuMetin;
            frm.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        }

        public static void KartUygula(RoundedPanel pnl, Color? cerceve = null)
        {
            pnl.FillColor = KartZemin;
            pnl.BorderColor = cerceve ?? KartCerceve;
            pnl.BorderRadius = 14;
            pnl.BorderThickness = 1f;
        }

        public static void ButonBirincil(RoundedButton btn)
        {
            btn.FillColor = Bordo;
            btn.HoverColor = BordoHover;
            btn.GradientEndColor = Color.Empty;
            btn.ForeColor = Color.White;
            btn.BorderColor = Color.Transparent;
            btn.BorderThickness = 0f;
            btn.BorderRadius = 10;
            btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        }

        public static void ButonAltin(RoundedButton btn)
        {
            btn.FillColor = Altin;
            btn.HoverColor = Bronz;
            btn.GradientEndColor = Color.Empty;
            btn.ForeColor = Color.White;
            btn.BorderColor = Color.Transparent;
            btn.BorderThickness = 0f;
            btn.BorderRadius = 10;
            btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        }

        public static void ButonTehlike(RoundedButton btn)
        {
            btn.FillColor = TehlikeBordo;
            btn.HoverColor = Color.FromArgb(115, 22, 34);
            btn.GradientEndColor = Color.Empty;
            btn.ForeColor = Color.White;
            btn.BorderColor = Color.Transparent;
            btn.BorderThickness = 0f;
            btn.BorderRadius = 10;
            btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        }

        public static void ButonNotr(RoundedButton btn)
        {
            btn.FillColor = AcikSampanya;
            btn.HoverColor = SampanyaVurgu;
            btn.GradientEndColor = Color.Empty;
            btn.ForeColor = KoyuMetin;
            btn.BorderColor = KartCerceve;
            btn.BorderThickness = 1f;
            btn.BorderRadius = 10;
            btn.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        }

        public static void InputUygula(params Control[] kontroller)
        {
            foreach (Control ctrl in kontroller)
            {
                if (ctrl is ModernTextBox mtb)
                {
                    mtb.FillColor = Color.White;
                    mtb.BorderColor = KartCerceve;
                    mtb.FocusBorderColor = Altin;
                    continue;
                }

                ctrl.BackColor = Color.White;
                ctrl.ForeColor = KoyuMetin;
                ctrl.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

                if (ctrl is TextBox tb) tb.BorderStyle = BorderStyle.FixedSingle;
                else if (ctrl is ComboBox cb) cb.FlatStyle = FlatStyle.Flat;
            }
        }

        public static void EtiketAlanUygula(params Label[] etiketler)
        {
            foreach (Label lbl in etiketler)
            {
                lbl.ForeColor = IkincilMetin;
                lbl.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            }
        }

        public static void EtiketBaslikUygula(Label lbl)
        {
            lbl.ForeColor = Bordo;
            lbl.Font = new Font("Georgia", 11.5F, FontStyle.Bold);
        }

        public static void TabloUygula(DataGridView dgv, bool minimalist = true)
        {
            dgv.BackgroundColor = KartZemin;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 36;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 38;
            dgv.EnableHeadersVisualStyles = false;

            if (minimalist)
            {
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 237, 229);
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = IkincilMetin;
                dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(245, 237, 229);
            }
            else
            {
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Bordo;
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Bordo;
            }

            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            dgv.DefaultCellStyle.BackColor = KartZemin;
            dgv.DefaultCellStyle.ForeColor = KoyuMetin;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(240, 226, 214);
            dgv.DefaultCellStyle.SelectionForeColor = Bordo;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 248, 243);
            dgv.GridColor = KartCerceve;

            dgv.DataBindingComplete -= Dgv_DataBindingComplete;
            dgv.DataBindingComplete += Dgv_DataBindingComplete;
        }

        private static void Dgv_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (sender is DataGridView dgv)
            {
                dgv.ClearSelection();
            }
        }

        public static void DurumHapiCiz(DataGridViewCellPaintingEventArgs e, string durumMetni)
        {
            e.PaintBackground(e.ClipBounds, true);

            Color bg;
            Color fg;
            switch (durumMetni)
            {
                case "Teslim Edildi":
                    bg = Color.FromArgb(226, 243, 234);
                    fg = Color.FromArgb(30, 107, 71);
                    break;
                case "Kargoya Verildi":
                    bg = Color.FromArgb(230, 238, 248);
                    fg = Color.FromArgb(44, 82, 130);
                    break;
                default: // Hazırlanıyor
                    bg = Color.FromArgb(251, 240, 224);
                    fg = Color.FromArgb(148, 92, 26);
                    break;
            }

            Rectangle cell = e.CellBounds;
            int pillH = 22;
            int pillW = Math.Min(cell.Width - 12, 114);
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
                TextRenderer.DrawText(e.Graphics, durumMetni, badgeFont, Rectangle.Round(pill), fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            }

            e.Handled = true;
        }
    }
}
