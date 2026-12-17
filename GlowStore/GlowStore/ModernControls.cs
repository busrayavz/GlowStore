using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace GlowStore
{
    public static class GraphicsExtensions
    {
        public static GraphicsPath CreateRoundedRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            if (radius <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }

            float d = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));
            if (d <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }

            RectangleF arc = new RectangleF(rect.X, rect.Y, d, d);
            path.AddArc(arc, 180, 90);

            arc.X = rect.Right - d;
            path.AddArc(arc, 270, 90);

            arc.Y = rect.Bottom - d;
            path.AddArc(arc, 0, 90);

            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
    }

    public class RoundedPanel : Panel
    {
        private int borderRadius = 14;
        private Color fillColor = Color.FromArgb(255, 251, 247);
        private Color gradientEndColor = Color.Empty;
        private float gradientAngle = 45f;
        private Color borderColor = Color.FromArgb(234, 223, 213);
        private float borderThickness = 1f;

        public RoundedPanel()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            DoubleBuffered = true;
            BackColor = Color.Transparent;
        }

        [Category("Appearance")]
        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance")]
        public Color FillColor
        {
            get => fillColor;
            set { fillColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        public Color GradientEndColor
        {
            get => gradientEndColor;
            set { gradientEndColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        public float GradientAngle
        {
            get => gradientAngle;
            set { gradientAngle = value; Invalidate(); }
        }

        [Category("Appearance")]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        public float BorderThickness
        {
            get => borderThickness;
            set { borderThickness = Math.Max(0f, value); Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            if (rect.Width <= 1 || rect.Height <= 1) return;

            using (GraphicsPath path = GraphicsExtensions.CreateRoundedRect(rect, borderRadius))
            {
                if (gradientEndColor != Color.Empty && gradientEndColor != Color.Transparent)
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(rect, fillColor, gradientEndColor, gradientAngle))
                    {
                        e.Graphics.FillPath(brush, path);
                    }
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(fillColor))
                    {
                        e.Graphics.FillPath(brush, path);
                    }
                }

                if (borderThickness > 0f && borderColor != Color.Transparent)
                {
                    using (Pen pen = new Pen(borderColor, borderThickness))
                    {
                        e.Graphics.DrawPath(pen, path);
                    }
                }
            }
        }
    }

    public class RoundedButton : Button
    {
        private int borderRadius = 10;
        private Color fillColor = Color.FromArgb(88, 17, 26);
        private Color hoverColor = Color.FromArgb(110, 38, 46);
        private Color gradientEndColor = Color.Empty;
        private Color borderColor = Color.Transparent;
        private float borderThickness = 0f;
        private string iconGlyph = string.Empty;
        private bool isHovered = false;
        private bool isPressed = false;
        private bool showActiveBar = false;

        public RoundedButton()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            DoubleBuffered = true;
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Cursor = Cursors.Hand;
            UseMnemonic = false;
            Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
        }

        [Category("Appearance")]
        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance")]
        public Color FillColor
        {
            get => fillColor;
            set { fillColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        public Color HoverColor
        {
            get => hoverColor;
            set { hoverColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        public Color GradientEndColor
        {
            get => gradientEndColor;
            set { gradientEndColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        public float BorderThickness
        {
            get => borderThickness;
            set { borderThickness = Math.Max(0f, value); Invalidate(); }
        }

        [Category("Appearance")]
        public string IconGlyph
        {
            get => iconGlyph;
            set { iconGlyph = value ?? string.Empty; Invalidate(); }
        }

        [Category("Appearance")]
        public bool ShowActiveBar
        {
            get => showActiveBar;
            set { showActiveBar = value; Invalidate(); }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            isHovered = true;
            Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            isHovered = false;
            isPressed = false;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            isPressed = true;
            Invalidate();
            base.OnMouseDown(mevent);
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            isPressed = false;
            Invalidate();
            base.OnMouseUp(mevent);
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            // Paint parent background cleanly behind rounded corners
            if (Parent != null)
            {
                Color parentBg = Parent.BackColor;
                if (parentBg == Color.Transparent && Parent is RoundedPanel rp)
                {
                    parentBg = rp.FillColor;
                }
                if (parentBg != Color.Transparent)
                {
                    g.Clear(parentBg);
                }
            }

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            if (rect.Width <= 1 || rect.Height <= 1) return;

            Color bg = fillColor;
            if (!Enabled)
            {
                bg = Color.FromArgb(200, 190, 185);
            }
            else if (isPressed)
            {
                bg = ControlPaint.Dark(hoverColor, 0.08f);
            }
            else if (isHovered)
            {
                bg = hoverColor;
            }

            using (GraphicsPath path = GraphicsExtensions.CreateRoundedRect(rect, borderRadius))
            {
                if (gradientEndColor != Color.Empty && !isHovered && !isPressed)
                {
                    using (LinearGradientBrush brush = new LinearGradientBrush(rect, bg, gradientEndColor, 0f))
                    {
                        g.FillPath(brush, path);
                    }
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(bg))
                    {
                        g.FillPath(brush, path);
                    }
                }

                if (borderThickness > 0f && borderColor != Color.Transparent)
                {
                    using (Pen pen = new Pen(borderColor, borderThickness))
                    {
                        g.DrawPath(pen, path);
                    }
                }
            }

            if (showActiveBar)
            {
                RectangleF barRect = new RectangleF(4f, 8f, 3.5f, Height - 16f);
                using (GraphicsPath barPath = GraphicsExtensions.CreateRoundedRect(barRect, 2f))
                using (SolidBrush barBrush = new SolidBrush(Color.FromArgb(197, 160, 89)))
                {
                    g.FillPath(barBrush, barPath);
                }
            }

            Rectangle textRect = new Rectangle(Padding.Left, Padding.Top,
                Width - Padding.Horizontal, Height - Padding.Vertical);

            if (!string.IsNullOrEmpty(iconGlyph))
            {
                Rectangle iconRect = new Rectangle(Padding.Left + (showActiveBar ? 6 : 0), 0, 24, Height);
                TextRenderer.DrawText(g, iconGlyph, Font, iconRect, ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

                textRect.X += 26 + (showActiveBar ? 6 : 0);
                textRect.Width -= 26 + (showActiveBar ? 6 : 0);
            }

            TextFormatFlags flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
            if (TextAlign == ContentAlignment.MiddleLeft || TextAlign == ContentAlignment.TopLeft || TextAlign == ContentAlignment.BottomLeft)
            {
                flags |= TextFormatFlags.Left;
            }
            else if (TextAlign == ContentAlignment.MiddleRight)
            {
                flags |= TextFormatFlags.Right;
            }
            else
            {
                flags |= TextFormatFlags.HorizontalCenter;
            }

            TextRenderer.DrawText(g, Text, Font, textRect, Enabled ? ForeColor : Color.FromArgb(130, 120, 115), flags);
        }
    }

    public class ModernTextBox : UserControl
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, string lParam);
        private const int EM_SETCUEBANNER = 0x1501;

        private readonly TextBox innerTextBox;
        private int borderRadius = 10;
        private Color fillColor = Color.White;
        private Color borderColor = Color.FromArgb(234, 223, 213);
        private Color focusBorderColor = Color.FromArgb(197, 160, 89);
        private string placeholderText = string.Empty;
        private bool showSearchIcon = false;
        private bool isFocused = false;

        public ModernTextBox()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            Size = new Size(240, 36);
            Padding = new Padding(12, 8, 12, 7);

            innerTextBox = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = fillColor,
                ForeColor = Color.FromArgb(46, 30, 27),
                Font = new Font("Segoe UI", 9.5F),
                Dock = DockStyle.Fill
            };

            innerTextBox.Enter += (s, e) => { isFocused = true; Invalidate(); };
            innerTextBox.Leave += (s, e) => { isFocused = false; Invalidate(); };
            innerTextBox.TextChanged += (s, e) => OnTextChanged(e);
            innerTextBox.KeyDown += (s, e) => OnKeyDown(e);

            Controls.Add(innerTextBox);
        }

        [Browsable(true)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text
        {
            get => innerTextBox.Text;
            set => innerTextBox.Text = value ?? string.Empty;
        }

        [Category("Appearance")]
        public string PlaceholderText
        {
            get => placeholderText;
            set { placeholderText = value ?? string.Empty; ApplyCueBanner(); }
        }

        [Category("Appearance")]
        public bool ShowSearchIcon
        {
            get => showSearchIcon;
            set
            {
                showSearchIcon = value;
                Padding = new Padding(value ? 34 : 12, 8, 12, 7);
                Invalidate();
            }
        }

        [Category("Appearance")]
        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance")]
        public Color FillColor
        {
            get => fillColor;
            set
            {
                fillColor = value;
                innerTextBox.BackColor = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        public Color FocusBorderColor
        {
            get => focusBorderColor;
            set { focusBorderColor = value; Invalidate(); }
        }

        [Category("Behavior")]
        public bool Multiline
        {
            get => innerTextBox.Multiline;
            set
            {
                innerTextBox.Multiline = value;
                if (value)
                {
                    Padding = new Padding(12, 10, 12, 10);
                }
            }
        }

        [Category("Behavior")]
        public int MaxLength
        {
            get => innerTextBox.MaxLength;
            set => innerTextBox.MaxLength = value;
        }

        [Category("Behavior")]
        public bool ReadOnly
        {
            get => innerTextBox.ReadOnly;
            set => innerTextBox.ReadOnly = value;
        }

        public void Clear() => innerTextBox.Clear();
        public new void Focus() => innerTextBox.Focus();

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyCueBanner();
        }

        private void ApplyCueBanner()
        {
            if (innerTextBox.IsHandleCreated && !innerTextBox.Multiline)
            {
                SendMessage(innerTextBox.Handle, EM_SETCUEBANNER, (IntPtr)1, placeholderText);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            if (rect.Width <= 1 || rect.Height <= 1) return;

            using (GraphicsPath path = GraphicsExtensions.CreateRoundedRect(rect, borderRadius))
            using (SolidBrush brush = new SolidBrush(fillColor))
            using (Pen pen = new Pen(isFocused ? focusBorderColor : borderColor, isFocused ? 1.5f : 1f))
            {
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }

            if (showSearchIcon)
            {
                int cy = Height / 2;
                using (Pen iconPen = new Pen(Color.FromArgb(122, 101, 96), 1.6f))
                {
                    e.Graphics.DrawEllipse(iconPen, 12, cy - 6, 10, 10);
                    e.Graphics.DrawLine(iconPen, 20.5f, cy + 2.5f, 24.5f, cy + 6.5f);
                }
            }
        }
    }

    public class StatusBadge : Control
    {
        private Color badgeFillColor = Color.FromArgb(226, 243, 234);
        private Color badgeTextColor = Color.FromArgb(30, 107, 71);

        public StatusBadge()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            Font = new Font("Segoe UI Semibold", 8.5F, FontStyle.Bold);
            Size = new Size(105, 24);
        }

        public Color BadgeFillColor
        {
            get => badgeFillColor;
            set { badgeFillColor = value; Invalidate(); }
        }

        public Color BadgeTextColor
        {
            get => badgeTextColor;
            set { badgeTextColor = value; Invalidate(); }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            float r = rect.Height / 2f;

            using (GraphicsPath path = GraphicsExtensions.CreateRoundedRect(rect, r))
            using (SolidBrush brush = new SolidBrush(badgeFillColor))
            {
                e.Graphics.FillPath(brush, path);
            }

            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, badgeTextColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
        }
    }

    public class BurgundyProgressBar : Control
    {
        private float progress = 0f;
        private Color trackColor = Color.FromArgb(234, 223, 213);
        private Color fillColor = Color.FromArgb(88, 17, 26);

        public BurgundyProgressBar()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            Size = new Size(160, 7);
        }

        public float Progress
        {
            get => progress;
            set { progress = Math.Max(0f, Math.Min(100f, value)); Invalidate(); }
        }

        public Color TrackColor
        {
            get => trackColor;
            set { trackColor = value; Invalidate(); }
        }

        public Color FillColor
        {
            get => fillColor;
            set { fillColor = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 2 || rect.Height <= 1) return;

            float r = rect.Height / 2f;
            using (GraphicsPath trackPath = GraphicsExtensions.CreateRoundedRect(rect, r))
            using (SolidBrush trackBrush = new SolidBrush(trackColor))
            {
                e.Graphics.FillPath(trackBrush, trackPath);
            }

            float fillW = (rect.Width * progress) / 100f;
            if (fillW > 2f)
            {
                RectangleF fillRect = new RectangleF(0, 0, fillW, rect.Height);
                using (GraphicsPath fillPath = GraphicsExtensions.CreateRoundedRect(fillRect, r))
                using (SolidBrush fillBrush = new SolidBrush(fillColor))
                {
                    e.Graphics.FillPath(fillBrush, fillPath);
                }
            }
        }
    }

    public class ChartDataPoint
    {
        public string Label { get; set; }
        public decimal Value { get; set; }
        public string Tooltip { get; set; }
    }

    public class SplineAreaChart : Control
    {
        private readonly List<ChartDataPoint> points = new List<ChartDataPoint>();
        private readonly List<PointF> renderedCoords = new List<PointF>();
        private int hoveredIndex = -1;

        public SplineAreaChart()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 8.5F);
        }

        public void SetData(IEnumerable<ChartDataPoint> data)
        {
            points.Clear();
            if (data != null)
            {
                points.AddRange(data);
            }
            hoveredIndex = -1;
            Invalidate();
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            int closest = -1;
            float bestDist = 28f;
            for (int i = 0; i < renderedCoords.Count; i++)
            {
                float dx = renderedCoords[i].X - e.X;
                float dy = renderedCoords[i].Y - e.Y;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d < bestDist)
                {
                    bestDist = d;
                    closest = i;
                }
            }

            if (closest != hoveredIndex)
            {
                hoveredIndex = closest;
                Invalidate();
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            hoveredIndex = -1;
            Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            renderedCoords.Clear();

            int leftPad = 62;
            int rightPad = 18;
            int topPad = 16;
            int bottomPad = 32;

            Rectangle plot = new Rectangle(leftPad, topPad, Math.Max(10, Width - leftPad - rightPad), Math.Max(10, Height - topPad - bottomPad));
            if (plot.Width <= 20 || plot.Height <= 20) return;

            if (points.Count == 0)
            {
                TextRenderer.DrawText(g, "Seçili aralıkta satış verisi bulunamadı.", Font, ClientRectangle,
                    Color.FromArgb(122, 101, 96), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                return;
            }

            decimal maxVal = 0m;
            foreach (var p in points)
            {
                if (p.Value > maxVal) maxVal = p.Value;
            }
            if (maxVal <= 0m) maxVal = 1000m;
            maxVal = Math.Ceiling(maxVal / 500m) * 500m;

            // Gridlines and Y labels
            int steps = 4;
            using (Pen gridPen = new Pen(Color.FromArgb(234, 223, 213), 1f))
            {
                gridPen.DashStyle = DashStyle.Dash;
                for (int i = 0; i <= steps; i++)
                {
                    float y = plot.Bottom - (plot.Height * i / (float)steps);
                    g.DrawLine(gridPen, plot.Left, y, plot.Right, y);

                    decimal val = maxVal * i / steps;
                    string lbl = string.Format("{0:N0} ₺", val);
                    Rectangle lblRect = new Rectangle(0, (int)y - 10, leftPad - 8, 20);
                    TextRenderer.DrawText(g, lbl, Font, lblRect, Color.FromArgb(122, 101, 96),
                        TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
            }

            // Compute coordinates
            int count = points.Count;
            for (int i = 0; i < count; i++)
            {
                float x = count == 1
                    ? plot.Left + plot.Width / 2f
                    : plot.Left + (plot.Width * i / (float)(count - 1));
                float ratio = (float)(points[i].Value / maxVal);
                float y = plot.Bottom - (plot.Height * ratio);
                renderedCoords.Add(new PointF(x, y));
            }

            // Draw X axis labels (avoid crowding)
            int labelStep = count > 8 ? (int)Math.Ceiling(count / 6.0) : 1;
            for (int i = 0; i < count; i += labelStep)
            {
                float x = renderedCoords[i].X;
                Rectangle xRect = new Rectangle((int)x - 28, plot.Bottom + 6, 56, 20);
                TextRenderer.DrawText(g, points[i].Label, Font, xRect, Color.FromArgb(122, 101, 96),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.Top);
            }

            if (renderedCoords.Count >= 2)
            {
                PointF[] curvePts = renderedCoords.ToArray();

                using (GraphicsPath areaPath = new GraphicsPath())
                {
                    areaPath.AddCurve(curvePts, 0.35f);
                    areaPath.AddLine(curvePts[curvePts.Length - 1].X, plot.Bottom, curvePts[0].X, plot.Bottom);
                    areaPath.CloseFigure();

                    using (LinearGradientBrush areaBrush = new LinearGradientBrush(
                        new RectangleF(plot.Left, plot.Top, plot.Width, plot.Height),
                        Color.FromArgb(80, 88, 17, 26),
                        Color.FromArgb(6, 248, 242, 236),
                        90f))
                    {
                        g.FillPath(areaBrush, areaPath);
                    }
                }

                using (Pen curvePen = new Pen(Color.FromArgb(88, 17, 26), 2.5f))
                {
                    g.DrawCurve(curvePen, curvePts, 0.35f);
                }
            }

            // Points
            for (int i = 0; i < renderedCoords.Count; i++)
            {
                PointF pt = renderedCoords[i];
                bool isHot = i == hoveredIndex;
                float r = isHot ? 5.5f : 3.8f;

                using (SolidBrush dotFill = new SolidBrush(isHot ? Color.FromArgb(197, 160, 89) : Color.FromArgb(255, 251, 247)))
                using (Pen dotPen = new Pen(Color.FromArgb(88, 17, 26), 2f))
                {
                    g.FillEllipse(dotFill, pt.X - r, pt.Y - r, r * 2, r * 2);
                    g.DrawEllipse(dotPen, pt.X - r, pt.Y - r, r * 2, r * 2);
                }
            }

            // Tooltip
            if (hoveredIndex >= 0 && hoveredIndex < points.Count)
            {
                PointF pt = renderedCoords[hoveredIndex];
                string tip = string.IsNullOrEmpty(points[hoveredIndex].Tooltip)
                    ? string.Format("{0}: {1:N2} ₺", points[hoveredIndex].Label, points[hoveredIndex].Value)
                    : points[hoveredIndex].Tooltip;

                Size tipSize = TextRenderer.MeasureText(tip, Font);
                int boxW = tipSize.Width + 16;
                int boxH = 26;
                int bx = (int)Math.Max(plot.Left, Math.Min(plot.Right - boxW, pt.X - boxW / 2f));
                int by = (int)Math.Max(2, pt.Y - boxH - 10);

                RectangleF tipRect = new RectangleF(bx, by, boxW, boxH);
                using (GraphicsPath tipPath = GraphicsExtensions.CreateRoundedRect(tipRect, 7f))
                using (SolidBrush tipBg = new SolidBrush(Color.FromArgb(88, 17, 26)))
                {
                    g.FillPath(tipBg, tipPath);
                }

                TextRenderer.DrawText(g, tip, Font, Rectangle.Round(tipRect), Color.FromArgb(255, 251, 247),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }

    public class DonutSlice
    {
        public string Label { get; set; }
        public decimal Value { get; set; }
        public decimal Percentage { get; set; }
        public Color SliceColor { get; set; }
    }

    public class DonutChart : Control
    {
        private readonly List<DonutSlice> slices = new List<DonutSlice>();
        private string centerMainText = "0%";
        private string centerSubText = "Toplam";

        public DonutChart()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            DoubleBuffered = true;
            BackColor = Color.Transparent;
        }

        public void SetData(IEnumerable<DonutSlice> data, string mainText, string subText)
        {
            slices.Clear();
            if (data != null) slices.AddRange(data);
            centerMainText = mainText ?? string.Empty;
            centerSubText = subText ?? string.Empty;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int size = Math.Min(Width, Height) - 16;
            if (size <= 20) return;

            RectangleF rect = new RectangleF((Width - size) / 2f, (Height - size) / 2f, size, size);
            decimal total = 0m;
            foreach (var s in slices) total += s.Value;

            if (total <= 0m)
            {
                using (Pen emptyPen = new Pen(Color.FromArgb(234, 223, 213), 18f))
                {
                    g.DrawArc(emptyPen, rect, 0, 360);
                }
                return;
            }

            float thickness = Math.Max(14f, size * 0.19f);
            RectangleF arcRect = new RectangleF(
                rect.X + thickness / 2f,
                rect.Y + thickness / 2f,
                rect.Width - thickness,
                rect.Height - thickness);

            float startAngle = -90f;
            foreach (var s in slices)
            {
                float sweep = (float)(s.Value / total) * 360f;
                if (sweep <= 0.4f) continue;

                using (Pen slicePen = new Pen(s.SliceColor, thickness))
                {
                    slicePen.StartCap = LineCap.Flat;
                    slicePen.EndCap = LineCap.Flat;
                    g.DrawArc(slicePen, arcRect, startAngle, Math.Max(1f, sweep - 1.5f));
                }
                startAngle += sweep;
            }

            Rectangle centerRect = Rectangle.Round(new RectangleF(
                rect.X + thickness, rect.Y + thickness - 8,
                rect.Width - thickness * 2, rect.Height - thickness * 2));

            using (Font mainFont = new Font("Georgia", 13F, FontStyle.Bold))
            using (Font subFont = new Font("Segoe UI", 8F))
            {
                Rectangle topHalf = new Rectangle(centerRect.X, centerRect.Y + centerRect.Height / 2 - 18, centerRect.Width, 24);
                Rectangle botHalf = new Rectangle(centerRect.X, centerRect.Y + centerRect.Height / 2 + 4, centerRect.Width, 18);

                TextRenderer.DrawText(g, centerMainText, mainFont, topHalf, Color.FromArgb(88, 17, 26),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                TextRenderer.DrawText(g, centerSubText, subFont, botHalf, Color.FromArgb(122, 101, 96),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }

    public class RoundedPictureBox : Control
    {
        private Image image;
        private int borderRadius = 12;
        private Color borderColor = Color.FromArgb(234, 223, 213);
        private Color fillColor = Color.FromArgb(248, 242, 236);

        public RoundedPictureBox()
        {
            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw |
                ControlStyles.SupportsTransparentBackColor,
                true);
            DoubleBuffered = true;
            BackColor = Color.Transparent;
            Size = new Size(120, 120);
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image Image
        {
            get => image;
            set
            {
                if (image != null && !ReferenceEquals(image, value))
                {
                    image.Dispose();
                }
                image = value;
                Invalidate();
            }
        }

        [Category("Appearance")]
        public int BorderRadius
        {
            get => borderRadius;
            set { borderRadius = Math.Max(0, value); Invalidate(); }
        }

        [Category("Appearance")]
        public Color BorderColor
        {
            get => borderColor;
            set { borderColor = value; Invalidate(); }
        }

        [Category("Appearance")]
        public Color FillColor
        {
            get => fillColor;
            set { fillColor = value; Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            RectangleF rect = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
            if (rect.Width <= 2 || rect.Height <= 2) return;

            using (GraphicsPath path = GraphicsExtensions.CreateRoundedRect(rect, borderRadius))
            {
                using (SolidBrush bg = new SolidBrush(fillColor))
                {
                    g.FillPath(bg, path);
                }

                if (image != null)
                {
                    GraphicsState state = g.Save();
                    g.SetClip(path);

                    // Cover-fit: oranı koruyarak alanı doldur
                    float scale = Math.Max(rect.Width / image.Width, rect.Height / image.Height);
                    float drawW = image.Width * scale;
                    float drawH = image.Height * scale;
                    float drawX = rect.X + (rect.Width - drawW) / 2f;
                    float drawY = rect.Y + (rect.Height - drawH) / 2f;

                    g.DrawImage(image, drawX, drawY, drawW, drawH);
                    g.Restore(state);
                }

                using (Pen pen = new Pen(borderColor, 1.2f))
                {
                    g.DrawPath(pen, path);
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && image != null)
            {
                image.Dispose();
                image = null;
            }
            base.Dispose(disposing);
        }
    }
}
