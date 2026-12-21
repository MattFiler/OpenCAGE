using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OpenCAGE.Theming
{
    public partial class OCTitleBar : UserControl
    {
        public OCTitleBar()
        {
            InitializeComponent();
            DoubleBuffered = true;
            ResizeRedraw = true;
        }

        internal int ButtonStart =>
            _help.Visible ? _help.Left :
            _minimize.Visible ? _minimize.Left :
            _maximize.Visible ? _maximize.Left :
            _close.Visible ? _close.Left : Width;

        internal void SetWindowButtons(bool minimize, bool maximize, bool close, bool help = false)
        {
            _close.Visible = close;
            _minimize.Visible = minimize;
            _maximize.Visible = maximize;
            _help.Visible = close && help && !minimize && !maximize;
            Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            // Pass the background to the form for native dragging, double-click and right-click.
            if (m.Msg == 0x84 && !DesignMode) { m.Result = (IntPtr)(-1); return; }
            base.WndProc(ref m);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 2 || Height < 2) return;
            Graphics g = e.Graphics;
            bool dark = ThemeManager.IsDark;
            Color ink = OCCaptionButton.Ink;
            g.Clear(ink);
            if (!SystemInformation.HighContrast)
            {
                // CSS linear-gradient(45deg, #412b69, #8e1073), painted softly in light mode and richly in dark mode.
                int span = Math.Max(1, ButtonStart);
                float band = Height * 1.25f;
                float offset = Height * 1.12f;
                Color stripeStart = dark ? OCStyle.Violet : OCStyle.Blend(ink, OCStyle.Violet, 14);
                Color stripeEnd = dark ? OCStyle.Berry : OCStyle.Blend(ink, OCStyle.Berry, 15);
                using (var stripes = new GraphicsPath())
                using (var gradient = new LinearGradientBrush(new Rectangle(0, 0, span, Height),
                    stripeStart, stripeEnd, 315f))
                {
                    for (float x = -offset; x < span; x += band * 2)
                        stripes.AddPolygon(new[] { new PointF(x, Height), new PointF(x + offset, 0),
                            new PointF(x + offset + band, 0), new PointF(x + band, Height) });
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.FillPath(gradient, stripes);
                }
                using (var shade = new LinearGradientBrush(new Rectangle(0, 0, span, Height), ink, ink, 0f))
                {
                    shade.InterpolationColors = new ColorBlend
                    {
                        Colors = new[] { ink, Color.FromArgb(220, ink), Color.FromArgb(0, ink), Color.FromArgb(0, ink), ink },
                        Positions = new[] { 0f, 0.23f, 0.50f, 0.84f, 1f }
                    };
                    g.FillRectangle(shade, 0, 0, span, Height);
                }
                if (!dark)
                {
                    using (var pen = new Pen(OCStyle.Border))
                        g.DrawLine(pen, 0, Height - 1, Width, Height - 1);
                }
            }
            var icon = FindForm()?.Icon;
            int size = Height / 2;
            if (icon != null) g.DrawIcon(icon, new Rectangle(Height / 3, (Height - size) / 2, size, size));
            Color titleColor = SystemInformation.HighContrast ? SystemColors.HighlightText
                : dark ? Color.White : OCStyle.Text;
            TextRenderer.DrawText(g, Text, Font, new Rectangle(Height, 0, Math.Max(0, ButtonStart - Height), Height),
                titleColor,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        private void ShowHelp(object sender, EventArgs e) => (FindForm() as Popups.OCGalleryWindow)?.TriggerHelpButton();
        private void Minimize(object sender, EventArgs e) => FindForm().WindowState = FormWindowState.Minimized;
        private void Maximize(object sender, EventArgs e)
        {
            Form form = FindForm();
            form.WindowState = form.WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
            _maximize.AccessibleName = form.WindowState == FormWindowState.Maximized ? "Restore" : "Maximize";
        }
        private void CloseWindow(object sender, EventArgs e) => FindForm().Close();
    }

    public class OCCaptionButton : Button
    {
        internal static Color Ink => SystemInformation.HighContrast ? SystemColors.Highlight
            : ThemeManager.IsDark ? Color.FromArgb(20, 16, 29) : Color.FromArgb(221, 225, 236);
        public enum Symbol { Minimize, Maximize, Close, Help }
        public Symbol Glyph { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            bool dark = ThemeManager.IsDark;
            bool hover = ClientRectangle.Contains(PointToClient(System.Windows.Forms.Cursor.Position));
            Graphics g = e.Graphics;
            Color bg = hover
                ? (Glyph == Symbol.Close ? Color.FromArgb(196, 43, 56) : dark ? OCStyle.Violet : Color.FromArgb(203, 209, 224))
                : Ink;
            g.Clear(bg);
            if (!dark && !SystemInformation.HighContrast && !hover)
            {
                using (var pen = new Pen(OCStyle.Border))
                    g.DrawLine(pen, 0, Height - 1, Width, Height - 1);
            }
            Color fg = SystemInformation.HighContrast ? SystemColors.HighlightText
                : (dark || (hover && Glyph == Symbol.Close)) ? Color.White : OCStyle.Text;
            if (Glyph == Symbol.Help)
            {
                TextRenderer.DrawText(g, "?", Font, ClientRectangle, fg,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                return;
            }
            int r = Math.Max(4, Height / 7), x = Width / 2 - r, y = Height / 2 - r;
            using (var pen = new Pen(fg, Math.Max(1f, Height / 35f)))
            {
                if (Glyph == Symbol.Close)
                {
                    g.DrawLine(pen, x, y, x + r * 2, y + r * 2);
                    g.DrawLine(pen, x, y + r * 2, x + r * 2, y);
                }
                else if (Glyph == Symbol.Minimize) g.DrawLine(pen, x, y + r, x + r * 2, y + r);
                else if (FindForm()?.WindowState == FormWindowState.Maximized)
                {
                    g.DrawRectangle(pen, x + 2, y, r * 2 - 2, r * 2 - 2);
                    using (var fill = new SolidBrush(bg))
                        g.FillRectangle(fill, x, y + 2, r * 2 - 2, r * 2 - 2);
                    g.DrawRectangle(pen, x, y + 2, r * 2 - 2, r * 2 - 2);
                }
                else g.DrawRectangle(pen, x, y, r * 2, r * 2);
            }
        }
    }
}
