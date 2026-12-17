using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GlowStore
{
    public partial class FrmAna : Form
    {
        private Form aktifForm = null;
        private RoundedButton[] menuButonlari;

        public FrmAna()
        {
            InitializeComponent();
            DoubleBuffered = true;

            menuButonlari = new[]
            {
                btnAnaSayfa,
                btnUrunler,
                btnKategoriler,
                btnTedarikciler,
                btnSatis,
                btnStok,
                btnMusteriler,
                btnRaporlar,
                btnLoglar
            };

            pnlMenu.Paint += PnlMenu_Paint;
            pnlUst.Paint += PnlUst_Paint;
            Load += FrmAna_Load;
            FormClosed += (s, e) => Application.Exit();
        }

        private void PnlMenu_Paint(object sender, PaintEventArgs e)
        {
            Rectangle rect = new Rectangle(0, 0, pnlMenu.Width, pnlMenu.Height);
            using (LinearGradientBrush brush = new LinearGradientBrush(
                rect,
                TemaHelper.SidebarBordo,
                TemaHelper.SidebarDerinBordo,
                90f))
            {
                e.Graphics.FillRectangle(brush, rect);
            }

            // Üst marka altı ince altın çizgi + alt slogan üstü ince altın dekor
            using (Pen goldPen = new Pen(TemaHelper.Altin, 1f))
            {
                e.Graphics.DrawLine(goldPen, 22, 76, pnlMenu.Width - 22, 76);
                e.Graphics.DrawLine(goldPen, 22, pnlMenu.Height - 60, pnlMenu.Width - 22, pnlMenu.Height - 60);
            }
        }

        private void PnlUst_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(TemaHelper.KartCerceve, 1f))
            {
                e.Graphics.DrawLine(pen, 0, pnlUst.Height - 1, pnlUst.Width, pnlUst.Height - 1);
            }
        }

        private void FrmAna_Load(object sender, EventArgs e)
        {
            BaglantiVeBildirimKontrol();
            FormGetir(new FrmAnaSayfa(this), btnAnaSayfa);
        }

        public void BaglantiVeBildirimKontrol()
        {
            if (DbHelper.BaglantiTestEt(out string hata))
            {
                badgeBaglanti.Text = "● SQL Bağlı";
                badgeBaglanti.BadgeFillColor = TemaHelper.BasariZemin;
                badgeBaglanti.BadgeTextColor = TemaHelper.BasariYesil;

                try
                {
                    DataTable dt = DbHelper.ExecuteDataTable("sp_Dashboard_Ozet");
                    if (dt.Rows.Count > 0)
                    {
                        int kritik = Convert.ToInt32(dt.Rows[0]["KritikStokSayisi"]);
                        btnBildirim.Text = string.Format("🔔 {0} Uyarı", kritik);
                        btnBildirim.ForeColor = kritik > 0 ? TemaHelper.Bordo : TemaHelper.BasariYesil;
                    }
                }
                catch
                {
                    btnBildirim.Text = "🔔 Uyarılar";
                }
            }
            else
            {
                badgeBaglanti.Text = "● Bağlantı Yok";
                badgeBaglanti.BadgeFillColor = TemaHelper.KritikZemin;
                badgeBaglanti.BadgeTextColor = TemaHelper.TehlikeBordo;
                MessageBox.Show("Veritabanına bağlanılamadı:\n" + hata, "Bağlantı Hatası",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AktifButonVurgula(RoundedButton aktifButon)
        {
            foreach (RoundedButton btn in menuButonlari)
            {
                bool secili = btn == aktifButon;
                btn.FillColor = secili ? TemaHelper.SidebarAktifBordo : Color.Transparent;
                btn.HoverColor = TemaHelper.SidebarAktifBordo;
                btn.BorderColor = secili ? TemaHelper.SidebarAktifKenar : Color.Transparent;
                btn.BorderThickness = secili ? 1f : 0f;
                btn.ForeColor = secili ? Color.White : TemaHelper.SidebarAktifKenar;
                btn.ShowActiveBar = secili;
            }

            btnCikis.FillColor = Color.FromArgb(62, 12, 18);
            btnCikis.HoverColor = TemaHelper.SidebarAktifBordo;
            btnCikis.BorderColor = Color.FromArgb(140, 197, 160, 89);
            btnCikis.BorderThickness = 1f;
            btnCikis.ForeColor = TemaHelper.SidebarAktifKenar;
        }

        public void FormGetir(Form altForm, RoundedButton aktifButon = null)
        {
            if (aktifForm != null)
            {
                pnlIcerik.Controls.Remove(aktifForm);
                aktifForm.Close();
                aktifForm.Dispose();
            }

            aktifForm = altForm;
            altForm.TopLevel = false;
            altForm.FormBorderStyle = FormBorderStyle.None;
            altForm.Dock = DockStyle.Fill;
            pnlIcerik.Controls.Add(altForm);
            altForm.Show();

            if (aktifButon != null)
            {
                AktifButonVurgula(aktifButon);
            }
        }

        public void ModulAc(string modulAdi, string aramaMetni = null)
        {
            switch (modulAdi)
            {
                case "Urunler":
                    FormGetir(new FrmUrunler(aramaMetni), btnUrunler);
                    break;
                case "Kategoriler":
                    FormGetir(new FrmKategoriler(), btnKategoriler);
                    break;
                case "Tedarikciler":
                    FormGetir(new FrmTedarikciler(), btnTedarikciler);
                    break;
                case "Satis":
                    FormGetir(new FrmSatis(), btnSatis);
                    break;
                case "Stok":
                    FormGetir(new FrmStokTakibi(), btnStok);
                    break;
                case "Musteriler":
                    FormGetir(new FrmMusteriler(aramaMetni), btnMusteriler);
                    break;
                case "Raporlar":
                    FormGetir(new FrmRaporlar(), btnRaporlar);
                    break;
                case "Loglar":
                    FormGetir(new FrmLoglar(), btnLoglar);
                    break;
            }
        }

        private void txtGlobalAra_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                string aranan = txtGlobalAra.Text.Trim();
                if (string.IsNullOrEmpty(aranan)) return;

                if (int.TryParse(aranan, out _) && aranan.Length <= 5)
                {
                    ModulAc("Satis");
                    return;
                }

                // Ürünlerde ara; ürün bulunamazsa müşterilerde ara
                try
                {
                    DataTable dtUrun = DbHelper.ExecuteDataTable("sp_Urunler_Ara",
                        new System.Data.SqlClient.SqlParameter("@AramaMetni", aranan),
                        new System.Data.SqlClient.SqlParameter("@KategoriID", 0));
                    if (dtUrun.Rows.Count > 0)
                    {
                        ModulAc("Urunler", aranan);
                        return;
                    }
                }
                catch { }

                ModulAc("Musteriler", aranan);
            }
        }

        private void btnBildirim_Click(object sender, EventArgs e)
        {
            ModulAc("Stok");
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            FormGetir(new FrmAnaSayfa(this), btnAnaSayfa);
        }

        private void btnUrunler_Click(object sender, EventArgs e)
        {
            FormGetir(new FrmUrunler(), btnUrunler);
        }

        private void btnKategoriler_Click(object sender, EventArgs e)
        {
            FormGetir(new FrmKategoriler(), btnKategoriler);
        }

        private void btnTedarikciler_Click(object sender, EventArgs e)
        {
            FormGetir(new FrmTedarikciler(), btnTedarikciler);
        }

        private void btnSatis_Click(object sender, EventArgs e)
        {
            FormGetir(new FrmSatis(), btnSatis);
        }

        private void btnStok_Click(object sender, EventArgs e)
        {
            FormGetir(new FrmStokTakibi(), btnStok);
        }

        private void btnMusteriler_Click(object sender, EventArgs e)
        {
            FormGetir(new FrmMusteriler(), btnMusteriler);
        }

        private void btnRaporlar_Click(object sender, EventArgs e)
        {
            FormGetir(new FrmRaporlar(), btnRaporlar);
        }

        private void btnLoglar_Click(object sender, EventArgs e)
        {
            FormGetir(new FrmLoglar(), btnLoglar);
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("GlowStore uygulamasından çıkmak istediğinize emin misiniz?",
                "Çıkış Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}
