using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;

namespace GlowStore
{
    /// <summary>
    /// Ürün görselleri, önbellekli thumbnail üretimi ve varsayılan lüks kozmetik placeholder yardımcısı.
    /// </summary>
    public static class ImageHelper
    {
        private static readonly Dictionary<string, Image> thumbnailCache = new Dictionary<string, Image>();

        public static string CiktiProductImagesKlasoru =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages");

        public static string KaynakProductImagesKlasoruBul()
        {
            DirectoryInfo dir = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            for (int i = 0; i < 6 && dir != null; i++)
            {
                string aday = Path.Combine(dir.FullName, "ProductImages");
                if (Directory.Exists(aday) && !string.Equals(aday, CiktiProductImagesKlasoru, StringComparison.OrdinalIgnoreCase))
                {
                    return aday;
                }
                dir = dir.Parent;
            }
            return null;
        }

        public static string GorselTamYolu(string gorselYolu)
        {
            if (string.IsNullOrWhiteSpace(gorselYolu))
                return null;

            string temiz = gorselYolu.Trim();
            if (Path.IsPathRooted(temiz) && File.Exists(temiz))
                return temiz;

            string dosyaAdi = Path.GetFileName(temiz);
            string ciktiYolu = Path.Combine(CiktiProductImagesKlasoru, dosyaAdi);
            if (File.Exists(ciktiYolu))
                return ciktiYolu;

            string kaynakKlasor = KaynakProductImagesKlasoruBul();
            if (kaynakKlasor != null)
            {
                string kaynakYolu = Path.Combine(kaynakKlasor, dosyaAdi);
                if (File.Exists(kaynakYolu))
                    return kaynakYolu;
            }

            return null;
        }

        public static Image OnizlemeResmiGetir(string gorselYolu, int genislik = 180, int yukseklik = 180)
        {
            string tamYol = GorselTamYolu(gorselYolu);
            if (tamYol != null)
            {
                try
                {
                    using (FileStream fs = new FileStream(tamYol, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (Image src = Image.FromStream(fs, false, false))
                    {
                        return OlcekleCoverBitmap(src, genislik, yukseklik, 0);
                    }
                }
                catch { }
            }

            return VarsayilanPlaceholderOlustur(genislik, yukseklik, 0);
        }

        public static Image KucukResimGetir(string gorselYolu, int boyut = 40)
        {
            string anahtar = (string.IsNullOrWhiteSpace(gorselYolu) ? "__PLACEHOLDER__" : gorselYolu.Trim()) + "_" + boyut;
            if (thumbnailCache.TryGetValue(anahtar, out Image cached))
            {
                return cached;
            }

            Image sonuc = null;
            string tamYol = GorselTamYolu(gorselYolu);
            if (tamYol != null)
            {
                try
                {
                    using (FileStream fs = new FileStream(tamYol, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (Image src = Image.FromStream(fs, false, false))
                    {
                        sonuc = OlcekleCoverBitmap(src, boyut, boyut, 8);
                    }
                }
                catch { }
            }

            if (sonuc == null)
            {
                sonuc = VarsayilanPlaceholderOlustur(boyut, boyut, 8);
            }

            thumbnailCache[anahtar] = sonuc;
            return sonuc;
        }

        public static string YeniGorselKaydet(string kaynakDosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(kaynakDosyaYolu) || !File.Exists(kaynakDosyaYolu))
                throw new FileNotFoundException("Seçilen görsel dosyası bulunamadı.");

            string uzanti = Path.GetExtension(kaynakDosyaYolu);
            if (string.IsNullOrWhiteSpace(uzanti)) uzanti = ".jpeg";

            string yeniDosyaAdi = "urun_" + DateTime.Now.ToString("yyyyMMdd_HHmmssfff") + uzanti.ToLowerInvariant();

            if (!Directory.Exists(CiktiProductImagesKlasoru))
            {
                Directory.CreateDirectory(CiktiProductImagesKlasoru);
            }

            string hedefCikti = Path.Combine(CiktiProductImagesKlasoru, yeniDosyaAdi);
            File.Copy(kaynakDosyaYolu, hedefCikti, true);

            string kaynakKlasor = KaynakProductImagesKlasoruBul();
            if (!string.IsNullOrEmpty(kaynakKlasor))
            {
                if (!Directory.Exists(kaynakKlasor))
                {
                    Directory.CreateDirectory(kaynakKlasor);
                }
                File.Copy(kaynakDosyaYolu, Path.Combine(kaynakKlasor, yeniDosyaAdi), true);
            }

            return yeniDosyaAdi;
        }

        private static Bitmap OlcekleCoverBitmap(Image kaynak, int hedefGenislik, int hedefYukseklik, int radius)
        {
            Bitmap bmp = new Bitmap(hedefGenislik, hedefYukseklik);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.Clear(TemaHelper.KartZemin);

                RectangleF rect = new RectangleF(0, 0, hedefGenislik, hedefYukseklik);
                if (radius > 0)
                {
                    using (GraphicsPath path = GraphicsExtensions.CreateRoundedRect(rect, radius))
                    {
                        g.SetClip(path);
                    }
                }

                float scale = Math.Max((float)hedefGenislik / kaynak.Width, (float)hedefYukseklik / kaynak.Height);
                float drawW = kaynak.Width * scale;
                float drawH = kaynak.Height * scale;
                float drawX = (hedefGenislik - drawW) / 2f;
                float drawY = (hedefYukseklik - drawH) / 2f;

                g.DrawImage(kaynak, drawX, drawY, drawW, drawH);

                if (radius > 0)
                {
                    g.ResetClip();
                    using (GraphicsPath borderPath = GraphicsExtensions.CreateRoundedRect(
                        new RectangleF(0.5f, 0.5f, hedefGenislik - 1.5f, hedefYukseklik - 1.5f), radius))
                    using (Pen pen = new Pen(TemaHelper.KartCerceve, 1f))
                    {
                        g.DrawPath(pen, borderPath);
                    }
                }
            }

            return bmp;
        }

        public static Bitmap VarsayilanPlaceholderOlustur(int genislik, int yukseklik, int radius = 8)
        {
            Bitmap bmp = new Bitmap(genislik, yukseklik);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                RectangleF rect = new RectangleF(0.5f, 0.5f, genislik - 1.5f, yukseklik - 1.5f);
                using (GraphicsPath path = GraphicsExtensions.CreateRoundedRect(rect, radius))
                using (LinearGradientBrush bg = new LinearGradientBrush(
                    rect,
                    Color.FromArgb(248, 242, 236),
                    Color.FromArgb(237, 224, 210),
                    45f))
                using (Pen borderPen = new Pen(TemaHelper.KartCerceve, 1f))
                {
                    g.FillPath(bg, path);
                    g.DrawPath(borderPen, path);
                }

                // Minimalist parfüm/serum şişesi ikonu (Altın & Bordo)
                float cx = genislik / 2f;
                float cy = yukseklik / 2f;
                float s = Math.Min(genislik, yukseklik) / 40f;

                RectangleF govde = new RectangleF(cx - 8f * s, cy - 4f * s, 16f * s, 15f * s);
                RectangleF boyun = new RectangleF(cx - 3.2f * s, cy - 8.5f * s, 6.4f * s, 4.5f * s);
                RectangleF kapak = new RectangleF(cx - 4.5f * s, cy - 13f * s, 9f * s, 4.5f * s);

                using (GraphicsPath govdePath = GraphicsExtensions.CreateRoundedRect(govde, 3f * s))
                using (SolidBrush kapakBrush = new SolidBrush(TemaHelper.Altin))
                using (SolidBrush govdeBrush = new SolidBrush(Color.FromArgb(28, 88, 17, 26)))
                using (Pen bordoPen = new Pen(TemaHelper.Bordo, Math.Max(1.2f, 1.4f * s)))
                {
                    g.FillPath(govdeBrush, govdePath);
                    g.DrawPath(bordoPen, govdePath);
                    g.FillRectangle(kapakBrush, kapak);
                    g.DrawRectangle(bordoPen, boyun.X, boyun.Y, boyun.Width, boyun.Height);
                }
            }

            return bmp;
        }
    }
}
