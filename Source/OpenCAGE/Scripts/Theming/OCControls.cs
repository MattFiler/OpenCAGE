using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace OpenCAGE.Theming
{
    internal static class OCStyle
    {
        public static Color Surface => ThemeManager.IsDark ? Color.FromArgb(34, 37, 44) : Color.FromArgb(246, 247, 250);
        public static Color Canvas => ThemeManager.IsDark ? Color.FromArgb(25, 27, 33) : Color.FromArgb(228, 232, 239);
        public static Color InputFill => ThemeManager.IsDark ? Canvas : Color.White;
        public static Color Text => ThemeManager.IsDark ? Color.FromArgb(235, 237, 245) : Color.FromArgb(33, 36, 48);
        public static Color Muted => ThemeManager.IsDark ? Color.FromArgb(178, 184, 201) : Color.FromArgb(83, 91, 112);
        public static Color Border => ThemeManager.IsDark ? Color.FromArgb(70, 74, 86) : Color.FromArgb(196, 202, 216);
        public static Color WindowBorder => ThemeManager.IsDark ? Blend(Border, Muted, 20) : Blend(Border, Muted, 30);
        // OpenCAGE docs/assets/css/theme.css
        public static readonly Color Violet = Color.FromArgb(0x41, 0x2b, 0x69);
        public static readonly Color Berry = Color.FromArgb(0x8e, 0x10, 0x73);
        public static Color Fill => Blend(Violet, Berry, 65);
        public static Color Accent => ThemeManager.IsDark ? Blend(Berry, Color.White, 62) : Blend(Violet, Berry, 45);
        public static Color Hover => ThemeManager.IsDark ? Blend(Surface, Berry, 38) : Color.FromArgb(220, 225, 236);
        public static Color LightActiveFill => Color.FromArgb(208, 214, 228);

        public static Color Blend(Color a, Color b, int percent)
        {
            return Color.FromArgb(a.R + (b.R - a.R) * percent / 100,
                a.G + (b.G - a.G) * percent / 100, a.B + (b.B - a.B) * percent / 100);
        }

        public static GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            int d = System.Math.Min(radius * 2, System.Math.Min(r.Width, r.Height));
            var path = new GraphicsPath();
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        public static void Box(Graphics g, Rectangle r, int radius, Color fill, Color border, bool gradient = false)
        {
            if (r.Width <= 0 || r.Height <= 0) return;
            using (var path = RoundedPath(r, radius))
            using (Brush brush = gradient ? (Brush)new LinearGradientBrush(r, Violet, Berry, 0f) : new SolidBrush(fill))
            using (var pen = new Pen(border))
            {
                var smoothing = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
                g.SmoothingMode = smoothing;
            }
        }
    }

    public class OCToolStrip : ToolStrip
    {
        internal OCToolStripRenderer EditorRenderer { get; } = new OCToolStripRenderer();

        [DefaultValue(false)]
        public bool Elevated { get; set; }

        public OCToolStrip()
        {
            if (!SystemInformation.HighContrast) Renderer = EditorRenderer;
        }
    }

    public class OCStatusStrip : StatusStrip
    {
        internal OCToolStripRenderer EditorRenderer { get; } = new OCToolStripRenderer();

        public OCStatusStrip()
        {
            SizingGrip = false;
            if (!SystemInformation.HighContrast) Renderer = EditorRenderer;
        }
    }

    internal sealed class OCToolStripRenderer : ToolStripProfessionalRenderer
    {
        private static bool Active(ToolStripItem item) =>
            item.Enabled && (item.Pressed || item is ToolStripButton button && button.Checked);

        private static Color TextColour(ToolStripItem item) =>
            !item.Enabled ? SystemColors.GrayText
            : Active(item) ? (ThemeManager.IsDark ? Color.White : OCStyle.Text)
            : item is ToolStripStatusLabel ? OCStyle.Muted
            : OCStyle.Text;

        private static void Highlight(ToolStripItemRenderEventArgs e)
        {
            var item = e.Item;
            bool active = Active(item);
            if (!item.Enabled || !(active || item.Selected)) return;
            var bounds = new Rectangle(2, 1, item.Width - 5, item.Height - 3);
            Color fill = active
                ? (ThemeManager.IsDark ? OCStyle.Fill : OCStyle.LightActiveFill)
                : OCStyle.Hover;
            Color border = ThemeManager.IsDark
                ? (item.Selected ? OCStyle.Accent : OCStyle.Fill)
                : OCStyle.WindowBorder;
            OCStyle.Box(e.Graphics, bounds, 5, fill, border);
        }

        protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e) => Highlight(e);
        protected override void OnRenderDropDownButtonBackground(ToolStripItemRenderEventArgs e) => Highlight(e);
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e) => Highlight(e);
        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e) { }

        protected override void OnRenderOverflowButtonBackground(ToolStripItemRenderEventArgs e)
        {
            Highlight(e);
            int cx = e.Item.Width / 2;
            int cy = e.Item.Height / 2;
            var points = new[] { new Point(cx - 3, cy - 1), new Point(cx + 3, cy - 1), new Point(cx, cy + 3) };
            using (var brush = new SolidBrush(TextColour(e.Item)))
                e.Graphics.FillPolygon(brush, points);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            Rectangle r = e.ImageRectangle;
            int size = System.Math.Min(16, System.Math.Min(r.Width, r.Height));
            var box = new Rectangle(r.X + (r.Width - size) / 2, r.Y + (r.Height - size) / 2, size, size);
            OCStyle.Box(e.Graphics, box, 4, OCStyle.Fill, OCStyle.Fill);
            var smoothing = e.Graphics.SmoothingMode;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(Color.White, 1.6f))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                e.Graphics.DrawLines(pen, new[]
                {
                    new PointF(box.X + size * 0.24f, box.Y + size * 0.52f),
                    new PointF(box.X + size * 0.44f, box.Y + size * 0.72f),
                    new PointF(box.X + size * 0.78f, box.Y + size * 0.30f)
                });
            }
            e.Graphics.SmoothingMode = smoothing;
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            Color bg;
            if (e.ToolStrip is ToolStripDropDown || e.ToolStrip is OCStatusStrip || (e.ToolStrip is OCToolStrip ts && ts.Elevated))
                bg = OCStyle.Surface;
            else
                bg = e.ToolStrip.Parent?.BackColor ?? OCStyle.Canvas;
            e.Graphics.Clear(bg);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (e.ToolStrip is ToolStripDropDown)
            {
                using (var pen = new Pen(OCStyle.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
                return;
            }
            if (e.ToolStrip is OCStatusStrip)
            {
                using (var pen = new Pen(OCStyle.Border))
                    e.Graphics.DrawLine(pen, 0, 0, e.ToolStrip.Width, 0);
                return;
            }
            if (e.ToolStrip is OCToolStrip ts && ts.Elevated)
            {
                using (var pen = new Pen(OCStyle.Border))
                    e.Graphics.DrawLine(pen, 0, e.ToolStrip.Height - 1, e.ToolStrip.Width, e.ToolStrip.Height - 1);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = TextColour(e.Item);
            base.OnRenderItemText(e);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = TextColour(e.Item);
            base.OnRenderArrow(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            using (var pen = new Pen(OCStyle.Border))
            {
                if (e.Vertical)
                {
                    int x = e.Item.Width / 2;
                    e.Graphics.DrawLine(pen, x, 5, x, e.Item.Height - 5);
                }
                else
                {
                    int y = e.Item.Height / 2;
                    e.Graphics.DrawLine(pen, 8, y, e.Item.Width - 8, y);
                }
            }
        }
    }

    // The native combo still owns the popup, keyboard navigation and selection.
    public class OCComboBox : ComboBox
    {
        public OCComboBox()
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            DrawMode = DrawMode.OwnerDrawFixed;
            ItemHeight = Font.Height + 3;
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnFontChanged(System.EventArgs e)
        {
            base.OnFontChanged(e);
            ItemHeight = Font.Height + 3;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count) return;
            e.DrawBackground();
            TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, e.Bounds, e.ForeColor,
                TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix |
                TextFormatFlags.EndEllipsis | TextFormatFlags.PreserveGraphicsClipping);
            e.DrawFocusRectangle();
            base.OnDrawItem(e);
        }

        protected override void OnSelectedIndexChanged(System.EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }

        protected override void OnDropDown(System.EventArgs e)
        {
            base.OnDropDown(e);
            Invalidate();
        }

        protected override void OnDropDownClosed(System.EventArgs e)
        {
            base.OnDropDownClosed(e);
            Invalidate();
        }

        protected override void OnEnabledChanged(System.EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(BackColor);
            OCInputFrame frame = Parent as OCInputFrame;
            int visibleH = frame != null ? System.Math.Min(Height, System.Math.Max(1, frame.Height - 2 - Top)) : Height;
            int inset = System.Math.Max(4, Font.Height / 2);
            int arrowWidth = System.Math.Max(20, Font.Height * 2);
            var textBounds = new Rectangle(inset, 0, System.Math.Max(0, Width - arrowWidth - inset), visibleH);
            Color text = Enabled ? ForeColor : SystemColors.GrayText;
            TextRenderer.DrawText(g, Text, Font, textBounds, text, TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);

            int x = Width - arrowWidth / 2, y = visibleH / 2;
            int half = System.Math.Max(3, Font.Height / 3);
            int offset = (DroppedDown ? -1 : 1) * half / 2;
            Color arrow = Enabled && Focused && !SystemInformation.HighContrast ? OCStyle.Accent : text;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(arrow, System.Math.Max(1.5f, Font.Height / 9f)))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                g.DrawLines(pen, new[] { new Point(x - half, y - offset), new Point(x, y + offset), new Point(x + half, y - offset) });
            }

            if (frame != null && Bottom > frame.Height - 2)
            {
                int borderY = frame.Height - 2 - Top;
                if (borderY >= 0 && borderY < Height)
                {
                    g.SmoothingMode = SmoothingMode.Default;
                    Color line = SystemInformation.HighContrast
                        ? (frame.ContainsFocus ? SystemColors.Highlight : SystemColors.WindowText)
                        : (frame.ContainsFocus ? OCStyle.Accent : OCStyle.Border);
                    using (var pen = new Pen(line))
                        g.DrawLine(pen, 0, borderY, Width - 1, borderY);
                }
            }
        }
    }

    public class OCListBox : ListBox
    {
        public OCListBox()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            ItemHeight = Font.Height + 2;
        }

        protected override void OnFontChanged(System.EventArgs e)
        {
            base.OnFontChanged(e);
            ItemHeight = Font.Height + 2;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count) return;
            // The native Explorer theme can paint an inactive selection white on white.
            bool selected = (e.State & DrawItemState.Selected) != 0;
            bool custom = ThemeManager.IsDark && !SystemInformation.HighContrast;
            Color background = selected ? (custom ? OCStyle.Fill : SystemColors.Highlight) : BackColor;
            Color foreground = selected ? (custom ? Color.White : SystemColors.HighlightText) :
                Enabled ? ForeColor : SystemColors.GrayText;
            using (var brush = new SolidBrush(background))
                e.Graphics.FillRectangle(brush, e.Bounds);
            TextRenderer.DrawText(e.Graphics, GetItemText(Items[e.Index]), Font, e.Bounds, foreground,
                TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix |
                TextFormatFlags.EndEllipsis | TextFormatFlags.PreserveGraphicsClipping);
            e.DrawFocusRectangle();
            base.OnDrawItem(e);
        }
    }

    public class OCProgressBar : ProgressBar
    {
        public OCProgressBar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            bool contrast = SystemInformation.HighContrast;
            var g = e.Graphics;
            g.Clear(Parent?.BackColor ?? OCStyle.Canvas);
            int width = Width - 1, height = Height - 1;
            Color track = contrast ? SystemColors.Window : OCStyle.Border;
            Color fill = contrast ? SystemColors.Highlight : OCStyle.Fill;
            PaintSegment(g, width, height, track);
            if (Style == ProgressBarStyle.Marquee)
            {
                // Travel back and forth so the busy indicator is always visible.
                int segment = System.Math.Max(1, width / 4);
                double phase = (uint)System.Environment.TickCount % 2200 / 2200.0;
                var state = g.Save();
                g.TranslateTransform((float)((width - segment) * (1 - System.Math.Cos(phase * 2 * System.Math.PI)) / 2), 0);
                PaintSegment(g, segment, height, fill);
                g.Restore(state);
                return;
            }
            if (Value <= Minimum || Maximum <= Minimum) return;
            int extent = (int)System.Math.Round(width * (double)(Value - Minimum) / (Maximum - Minimum));
            PaintSegment(g, System.Math.Max(1, extent), height, fill);
        }

        private static void PaintSegment(Graphics g, int width, int height, Color color)
        {
            if (width <= 0 || height <= 0) return;
            int radius = System.Math.Min(5, (System.Math.Min(width, height) - 1) / 2);
            if (radius > 0) OCStyle.Box(g, new Rectangle(0, 0, width, height), radius, color, color, color == OCStyle.Fill);
            else using (var brush = new SolidBrush(color)) g.FillRectangle(brush, 0, 0, width, height);
        }
    }

    public class OCToolStripProgressBar : ToolStripControlHost
    {
        public OCToolStripProgressBar() : base(new OCProgressBar()) { }

        [DefaultValue(0)]
        public int Value
        {
            get => ((OCProgressBar)Control).Value;
            set => ((OCProgressBar)Control).Value = value;
        }
    }

    public class OCButton : Button
    {
        [DefaultValue(false)]
        public bool Primary { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (SystemInformation.HighContrast) { base.OnPaint(e); return; }
            bool hot = Enabled && ClientRectangle.Contains(PointToClient(System.Windows.Forms.Cursor.Position));
            bool down = hot && Capture;
            Color fill = !Enabled ? OCStyle.Canvas : Primary ? OCStyle.Fill : OCStyle.Surface;
            if (hot) fill = down ? ControlPaint.Dark(fill, 0.12f) :
                Primary ? OCStyle.Berry : OCStyle.Hover;
            e.Graphics.Clear(Parent?.BackColor ?? OCStyle.Canvas);
            int radius = System.Math.Min(6, System.Math.Max(3, Height / 6));
            OCStyle.Box(e.Graphics, new Rectangle(1, 1, Width - 3, Height - 3), radius, fill,
                hot || Focused ? OCStyle.Accent : Primary && Enabled ? fill : OCStyle.Border);
            Color text = !Enabled ? SystemColors.GrayText : Primary ? Color.White : OCStyle.Text;
            if (Image != null && string.IsNullOrEmpty(Text))
            {
                int x = (Width - Image.Width) / 2, y = (Height - Image.Height) / 2;
                if (Enabled) e.Graphics.DrawImageUnscaled(Image, x, y);
                else ControlPaint.DrawImageDisabled(e.Graphics, Image, x, y, fill);
            }
            else if (Image != null)
            {
                int gap = 6;
                Size textSize = TextRenderer.MeasureText(Text, Font);
                int total = Image.Width + gap + textSize.Width;
                int x = System.Math.Max(6, (Width - total) / 2);
                int y = (Height - Image.Height) / 2;
                if (Enabled) e.Graphics.DrawImageUnscaled(Image, x, y);
                else ControlPaint.DrawImageDisabled(e.Graphics, Image, x, y, fill);
                var textRect = new Rectangle(x + Image.Width + gap, 0, System.Math.Max(0, Width - (x + Image.Width + gap) - 4), Height);
                TextRenderer.DrawText(e.Graphics, Text, Font, textRect, text,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            else
            {
                TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, text,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
            }
            if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(ClientRectangle, -5, -5), text, fill);
        }
    }

    public class OCCheckBox : CheckBox
    {
        protected override void OnMouseEnter(System.EventArgs e) { base.OnMouseEnter(e); Invalidate(); }
        protected override void OnMouseLeave(System.EventArgs e) { base.OnMouseLeave(e); Invalidate(); }
        protected override void OnEnabledChanged(System.EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (SystemInformation.HighContrast) { base.OnPaint(e); return; }
            int size = Font.Height;
            int x = Padding.Left;
            int innerHeight = System.Math.Max(size, Height - Padding.Top - Padding.Bottom);
            int y = Padding.Top + (innerHeight - size) / 2;
            bool hot = ClientRectangle.Contains(PointToClient(System.Windows.Forms.Cursor.Position));
            e.Graphics.Clear(Parent?.BackColor ?? OCStyle.Surface);
            OCStyle.Box(e.Graphics, new Rectangle(x + 1, y + 1, size - 2, size - 2), size / 5,
                Checked ? OCStyle.Fill : OCStyle.Canvas, hot || Focused ? OCStyle.Accent : Checked ? OCStyle.Fill : OCStyle.Muted);
            if (Checked)
                using (var pen = new Pen(Color.White, size / 8f))
                    e.Graphics.DrawLines(pen, new[] { new Point(x + size / 4, y + size / 2), new Point(x + size * 2 / 5, y + size * 2 / 3), new Point(x + size * 3 / 4, y + size / 3) });
            int textX = x + size + size / 2;
            var bounds = new Rectangle(textX, Padding.Top, System.Math.Max(0, Width - textX - Padding.Right), innerHeight);
            TextRenderer.DrawText(e.Graphics, Text, Font, bounds, Enabled ? OCStyle.Text : OCStyle.Muted,
                TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis);
            if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(e.Graphics, bounds);
        }
    }

    public class OCTabControl : TabControl
    {
        public OCTabControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(OCStyle.Canvas);
            for (int i = 0; i < TabCount; i++)
            {
                Rectangle r = GetTabRect(i);
                bool selected = i == SelectedIndex;
                TextRenderer.DrawText(e.Graphics, TabPages[i].Text, Font, r, selected ? OCStyle.Accent : OCStyle.Muted,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                if (selected)
                {
                    using (var brush = new SolidBrush(OCStyle.Accent))
                        e.Graphics.FillRectangle(brush, r.X + 8, r.Bottom - 3, r.Width - 16, 3);
                    if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(r, -5, -5));
                }
            }
        }
    }

    /// <summary>
    /// Applies OCStyle visuals to WinForms PropertyGrid controls (including the internal '...' dialog button,
    /// dropdown chevron button, dropdown popup holder/list, and grid palette) in both dark and light modes.
    /// </summary>
    internal static class OCPropertyGridStyler
    {
        private static readonly System.Collections.Generic.HashSet<PropertyGrid> _attached =
            new System.Collections.Generic.HashSet<PropertyGrid>();

        public static void Attach(PropertyGrid grid)
        {
            if (grid == null || grid.IsDisposed)
                return;

            ApplyPalette(grid);
            if (!_attached.Add(grid))
                return;

            Control gridView = FindGridView(grid);
            Button dialogBtn = GetInternalControl<Button>(gridView, "DialogButton");
            Button dropDownBtn = GetInternalControl<Button>(gridView, "DropDownButton");
            ListBox dropDownList = GetInternalControl<ListBox>(gridView, "DropDownListBox");
            Control dropDownHolder = GetInternalControl<Control>(gridView, "DropDownControlHolder");

            if (dialogBtn != null)
                AttachCellButton(grid, dialogBtn, isDropDown: false);
            if (dropDownBtn != null)
                AttachCellButton(grid, dropDownBtn, isDropDown: true);
            if (dropDownList != null)
                AttachDropDownList(grid, dropDownList);
            if (dropDownHolder != null)
                AttachDropDownHolder(dropDownHolder);

            System.Action onThemeChanged = () =>
            {
                if (grid.IsDisposed) return;
                ApplyPalette(grid);
                if (dropDownList != null && !dropDownList.IsDisposed)
                {
                    dropDownList.BackColor = OCStyle.Surface;
                    dropDownList.ForeColor = OCStyle.Text;
                    dropDownList.Invalidate();
                }
                if (dropDownHolder != null && !dropDownHolder.IsDisposed)
                {
                    dropDownHolder.BackColor = OCStyle.Surface;
                    if (dropDownHolder.IsHandleCreated && !SystemInformation.HighContrast)
                        ThemeNative.ApplyWindowFrame(dropDownHolder.Handle, OCStyle.Border, true);
                    dropDownHolder.Invalidate();
                }
                dialogBtn?.Invalidate();
                dropDownBtn?.Invalidate();
                grid.Invalidate(true);
            };
            ThemeManager.ThemeChanged += onThemeChanged;
            grid.Disposed += (s, e) =>
            {
                ThemeManager.ThemeChanged -= onThemeChanged;
                _attached.Remove(grid);
            };
        }

        public static void ApplyPalette(PropertyGrid grid)
        {
            if (grid == null || grid.IsDisposed || SystemInformation.HighContrast)
                return;

            bool dark = ThemeManager.IsDark;
            grid.BackColor = dark ? OCStyle.Surface : OCStyle.Canvas;
            grid.ViewBackColor = OCStyle.InputFill;
            grid.ViewForeColor = OCStyle.Text;
            grid.ViewBorderColor = OCStyle.Border;
            grid.LineColor = dark ? OCStyle.Surface : OCStyle.Canvas;
            grid.CategoryForeColor = OCStyle.Text;
            grid.CategorySplitterColor = OCStyle.Border;
            grid.HelpBackColor = OCStyle.Surface;
            grid.HelpForeColor = OCStyle.Muted;
            grid.HelpBorderColor = OCStyle.Border;
            grid.CommandsBackColor = OCStyle.Surface;
            grid.CommandsForeColor = OCStyle.Text;
            grid.CommandsBorderColor = OCStyle.Border;
            grid.DisabledItemForeColor = grid.Parent is ParameterGridPanel ? grid.ViewForeColor : OCStyle.Muted;
            grid.SelectedItemWithFocusBackColor = dark ? OCStyle.Fill : OCStyle.LightActiveFill;
            grid.SelectedItemWithFocusForeColor = dark ? Color.White : OCStyle.Text;
        }

        public static void PaintBoolGlyph(Graphics g, Rectangle bounds, bool isChecked, bool rounded)
        {
            if (bounds.Width < 3 || bounds.Height < 3)
                return;

            Color fill = isChecked ? OCStyle.Fill : OCStyle.InputFill;
            Color border = isChecked ? OCStyle.Fill : OCStyle.Muted;
            if (rounded)
            {
                OCStyle.Box(g, bounds, 3, fill, border);
            }
            else
            {
                using (var face = new SolidBrush(fill))
                    g.FillRectangle(face, bounds);
                using (var pen = new Pen(border))
                    g.DrawRectangle(pen, bounds.X, bounds.Y, bounds.Width - 1, bounds.Height - 1);
            }

            if (!isChecked)
                return;

            Rectangle inner = Rectangle.Inflate(bounds, -3, -3);
            if (inner.Width < 2 || inner.Height < 2)
                return;

            SmoothingMode prev = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var tick = new Pen(Color.White, 1.8f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
            {
                g.DrawLines(tick, new[]
                {
                    new PointF(inner.Left, inner.Top + inner.Height * 0.54f),
                    new PointF(inner.Left + inner.Width * 0.38f, inner.Bottom - 0.5f),
                    new PointF(inner.Right, inner.Top + 0.5f),
                });
            }
            g.SmoothingMode = prev;
        }

        private static Control FindGridView(PropertyGrid grid)
        {
            foreach (Control child in grid.Controls)
                if (child.GetType().Name == "PropertyGridView")
                    return child;
            return null;
        }

        private static T GetInternalControl<T>(Control gridView, string propertyName) where T : Control
        {
            if (gridView == null) return null;
            try
            {
                var prop = gridView.GetType().GetProperty(propertyName,
                    System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                return prop?.GetValue(gridView, null) as T;
            }
            catch
            {
                return null;
            }
        }

        private static void AttachCellButton(PropertyGrid grid, Button button, bool isDropDown)
        {
            var comboThemeField = button.GetType().GetField("useComboBoxTheme",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (isDropDown && comboThemeField != null && !SystemInformation.HighContrast)
                comboThemeField.SetValue(button, false);

            bool hot = false;
            bool down = false;
            button.MouseEnter += (s, e) => { hot = true; button.Invalidate(); };
            button.MouseLeave += (s, e) => { hot = false; down = false; button.Invalidate(); };
            button.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { down = true; button.Invalidate(); } };
            button.MouseUp += (s, e) => { down = false; button.Invalidate(); };
            button.Paint += (s, e) =>
            {
                if (SystemInformation.HighContrast)
                {
                    if (isDropDown && comboThemeField != null)
                        comboThemeField.SetValue(button, true);
                    return;
                }

                // DropDownButton.OnPaint runs ComboBoxRenderer.DrawDropDownButton AFTER base.OnPaint
                // whenever useComboBoxTheme is true, so keep it off right before it checks.
                if (isDropDown && comboThemeField != null)
                    comboThemeField.SetValue(button, false);

                Graphics g = e.Graphics;
                g.Clear(grid.IsDisposed ? OCStyle.InputFill : grid.ViewBackColor);

                Rectangle r = new Rectangle(1, 1, button.Width - 3, button.Height - 3);
                if (r.Width <= 0 || r.Height <= 0)
                    return;

                bool dark = ThemeManager.IsDark;
                Color fill = !button.Enabled
                    ? OCStyle.Canvas
                    : down
                        ? (dark ? OCStyle.Fill : OCStyle.LightActiveFill)
                        : hot
                            ? OCStyle.Hover
                            : (dark ? Color.FromArgb(48, 52, 64) : OCStyle.Surface);
                Color border = !button.Enabled
                    ? OCStyle.Border
                    : (hot || down)
                        ? OCStyle.Accent
                        : (dark ? Color.FromArgb(92, 98, 118) : OCStyle.Border);
                Color glyph = !button.Enabled
                    ? OCStyle.Muted
                    : (down && dark)
                        ? Color.White
                        : OCStyle.Text;

                int radius = System.Math.Min(4, System.Math.Max(2, r.Height / 4));
                OCStyle.Box(g, r, radius, fill, border);

                SmoothingMode prev = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float cx = r.X + r.Width / 2f;
                float cy = r.Y + r.Height / 2f;
                if (isDropDown)
                {
                    using (var pen = new Pen(glyph, 1.5f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
                        g.DrawLines(pen, new[] { new PointF(cx - 3.5f, cy - 1.5f), new PointF(cx, cy + 2f), new PointF(cx + 3.5f, cy - 1.5f) });
                }
                else
                {
                    float d = 2.4f;
                    float step = 4.2f;
                    using (var brush = new SolidBrush(glyph))
                    {
                        g.FillEllipse(brush, cx - step - d / 2f, cy - d / 2f, d, d);
                        g.FillEllipse(brush, cx - d / 2f, cy - d / 2f, d, d);
                        g.FillEllipse(brush, cx + step - d / 2f, cy - d / 2f, d, d);
                    }
                }
                g.SmoothingMode = prev;
            };
        }

        private static void AttachDropDownHolder(Control holder)
        {
            holder.BackColor = OCStyle.Surface;
            holder.HandleCreated += (s, e) =>
            {
                if (!SystemInformation.HighContrast && !holder.IsDisposed && holder.IsHandleCreated)
                    ThemeNative.ApplyWindowFrame(holder.Handle, OCStyle.Border, true);
            };
            holder.Paint += (s, e) =>
            {
                if (SystemInformation.HighContrast)
                    return;
                using (var pen = new Pen(OCStyle.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, holder.Width - 1, holder.Height - 1);
            };
        }

        private static void AttachDropDownList(PropertyGrid grid, ListBox listBox)
        {
            listBox.BackColor = OCStyle.Surface;
            listBox.ForeColor = OCStyle.Text;
            listBox.BorderStyle = BorderStyle.None;
            if (listBox.ItemHeight < 22)
                listBox.ItemHeight = 22;

            listBox.DrawItem += (s, e) =>
            {
                if (SystemInformation.HighContrast || e.Index < 0 || e.Index >= listBox.Items.Count)
                    return;

                bool dark = ThemeManager.IsDark;
                bool selected = (e.State & DrawItemState.Selected) != 0;
                Graphics g = e.Graphics;

                using (var bg = new SolidBrush(OCStyle.Surface))
                    g.FillRectangle(bg, e.Bounds);

                if (selected)
                {
                    Rectangle pill = Rectangle.Inflate(e.Bounds, -3, -1);
                    Color selFill = dark ? OCStyle.Fill : OCStyle.LightActiveFill;
                    OCStyle.Box(g, pill, 4, selFill, selFill);
                }

                object rawItem = listBox.Items[e.Index];
                string text = listBox.GetItemText(rawItem);
                int textX = e.Bounds.X + 8;

                PropertyDescriptor pd = grid.SelectedGridItem?.PropertyDescriptor;
                var editor = pd?.GetEditor(typeof(System.Drawing.Design.UITypeEditor)) as System.Drawing.Design.UITypeEditor;
                if (editor is ParameterStatusEditor statusEditor)
                    editor = statusEditor.InnerEditor;

                if (editor is BoolCheckboxEditor)
                {
                    bool val = rawItem is bool b ? b : string.Equals(text, "True", System.StringComparison.OrdinalIgnoreCase);
                    int boxSize = System.Math.Min(14, System.Math.Max(10, e.Bounds.Height - 6));
                    Rectangle boxRect = new Rectangle(e.Bounds.X + 7, e.Bounds.Y + (e.Bounds.Height - boxSize) / 2, boxSize, boxSize);
                    PaintBoolGlyph(g, boxRect, val, rounded: true);
                    textX = boxRect.Right + 7;
                }
                else if (editor != null && editor.GetPaintValueSupported())
                {
                    object itemValue = rawItem;
                    if (rawItem is string str && pd?.Converter != null && pd.Converter.CanConvertFrom(typeof(string)))
                    {
                        try { itemValue = pd.Converter.ConvertFromString(str); } catch { }
                    }
                    int swatchH = System.Math.Min(13, System.Math.Max(8, e.Bounds.Height - 7));
                    Rectangle swatch = new Rectangle(e.Bounds.X + 7, e.Bounds.Y + (e.Bounds.Height - swatchH) / 2, 18, swatchH);
                    try { editor.PaintValue(itemValue, g, swatch); } catch { }
                    using (var pen = new Pen(OCStyle.Border))
                        g.DrawRectangle(pen, swatch.X, swatch.Y, swatch.Width - 1, swatch.Height - 1);
                    textX = swatch.Right + 7;
                }

                Rectangle textRect = new Rectangle(textX, e.Bounds.Y, System.Math.Max(0, e.Bounds.Right - textX - 6), e.Bounds.Height);
                Color textColor = selected && dark ? Color.White : OCStyle.Text;
                TextRenderer.DrawText(g, text, e.Font ?? listBox.Font, textRect, textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            };
        }
    }
}
