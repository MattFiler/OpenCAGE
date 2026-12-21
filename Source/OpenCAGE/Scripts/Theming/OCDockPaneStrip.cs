using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI.Docking;

namespace OpenCAGE.Theming
{
    internal sealed class OCDockPaneStripFactory : DockPanelExtender.IDockPaneStripFactory
    {
        public DockPaneStripBase CreateDockPaneStrip(DockPane pane) => new OCDockPaneStrip(pane);
    }

    [ToolboxItem(false)]
    internal sealed class OCDockPaneStrip : DockPaneStripBase
    {
        private sealed class TabItem : Tab
        {
            public TabItem(IDockContent content) : base(content) { }
            public int TabX { get; set; }
            public int TabWidth { get; set; }
            public int MaxWidth { get; set; }
            public bool Flag { get; set; }
        }

        [ToolboxItem(false)]
        private sealed class StripButton : InertButtonBase
        {
            private readonly Bitmap _hovered, _normal, _pressed;

            public StripButton(Bitmap hovered, Bitmap normal, Bitmap pressed)
            {
                _hovered = hovered;
                _normal = normal;
                _pressed = pressed;
            }

            public override Bitmap Image => _normal;
            public override Bitmap HoverImage => _hovered;
            public override Bitmap PressImage => _pressed;
        }

        private const int TabCornerRadius = 7;
        private const int TabOuterGap = 3;
        private const int DocumentBaselineHeight = 2;
        private const int DocumentTabMaxWidth = 220;
        private const int DocumentIconSize = 16;
        private const int DocumentIconGapLeft = 10;
        private const int DocumentIconGapRight = 5;
        private const int DocumentTextPadLeft = 12;
        private const int DocumentTextPadRight = 10;
        private const int DocumentCloseSize = 16;
        private const int DocumentCloseGapRight = 8;
        private const int DocumentCloseGapLeft = 4;
        private const int DocumentButtonGapTop = 4;
        private const int DocumentButtonGapBottom = 4;
        private const int DocumentButtonGapRight = 4;
        private const int ToolWindowTextPad = 12;
        private const int SelectMenuMargin = 5;

        private readonly IContainer _components;
        private readonly ToolTip _toolTip;
        private readonly ContextMenuStrip _selectMenu;
        private StripButton _buttonOverflow;
        private StripButton _buttonWindowList;
        private Font _font;
        private Font _boldFont;
        private int _startDisplayingTab;
        private int _endDisplayingTab;
        private int _firstDisplayingTab;
        private bool _documentTabsOverflow;
        private Rectangle _activeClose;
        private bool _isMouseDown;
        private bool _suspendDrag;

        public OCDockPaneStrip(DockPane pane) : base(pane)
        {
            SetStyle(ControlStyles.ResizeRedraw
                | ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer, true);

            SuspendLayout();
            _components = new Container();
            _toolTip = new ToolTip(_components);
            _selectMenu = new ContextMenuStrip(_components);
            if (!SystemInformation.HighContrast)
                _selectMenu.Renderer = new OCToolStripRenderer();
            else
                pane.DockPanel.Theme.ApplyTo(_selectMenu);
            ResumeLayout();
        }

        protected override Tab CreateTab(IDockContent content) => new TabItem(content);

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _components.Dispose();
                if (_boldFont != null)
                {
                    _boldFont.Dispose();
                    _boldFont = null;
                }
            }
            base.Dispose(disposing);
        }

        private Font TextFont => DockPane.DockPanel.Theme.Skin.DockPaneStripSkin.TextFont;

        private Font BoldFont
        {
            get
            {
                if (IsDisposed) return null;
                if (_boldFont == null || _font != TextFont)
                {
                    _boldFont?.Dispose();
                    _font = TextFont;
                    _boldFont = new Font(TextFont, FontStyle.Bold);
                }
                return _boldFont;
            }
        }

        private bool IsDocumentOnTop =>
            DockPane.DockPanel.DocumentTabStripLocation != DocumentTabStripLocation.Bottom;

        private StripButton ButtonOverflow
        {
            get
            {
                if (_buttonOverflow == null)
                {
                    var images = DockPane.DockPanel.Theme.ImageService;
                    _buttonOverflow = new StripButton(
                        images.DockPaneHover_OptionOverflow,
                        images.DockPane_OptionOverflow,
                        images.DockPanePress_OptionOverflow);
                    _buttonOverflow.Click += WindowList_Click;
                    Controls.Add(_buttonOverflow);
                }
                return _buttonOverflow;
            }
        }

        private StripButton ButtonWindowList
        {
            get
            {
                if (_buttonWindowList == null)
                {
                    var images = DockPane.DockPanel.Theme.ImageService;
                    _buttonWindowList = new StripButton(
                        images.DockPaneHover_List,
                        images.DockPane_List,
                        images.DockPanePress_List);
                    _buttonWindowList.Click += WindowList_Click;
                    Controls.Add(_buttonWindowList);
                }
                return _buttonWindowList;
            }
        }

        private Rectangle TabStripRectangle => ClientRectangle;

        private Rectangle TabsAreaRectangle
        {
            get
            {
                Rectangle rect = TabStripRectangle;
                if (Appearance == DockPane.AppearanceStyle.ToolWindow)
                    return rect;

                int rightReserve = DocumentButtonGapRight + Math.Max(ButtonOverflow.Width, ButtonWindowList.Width) + 2;
                return new Rectangle(rect.X, rect.Y, Math.Max(0, rect.Width - rightReserve), rect.Height);
            }
        }

        private Rectangle TabsSlotRectangle
        {
            get
            {
                Rectangle area = TabsAreaRectangle;
                int margin = TabCornerRadius;
                return new Rectangle(area.X + margin, area.Y, Math.Max(0, area.Width - margin * 2), area.Height);
            }
        }

        private bool DocumentTabsOverflow
        {
            set
            {
                if (_documentTabsOverflow == value) return;
                _documentTabsOverflow = value;
                SetInertButtons();
            }
        }

        private TextFormatFlags TabTextFormat
        {
            get
            {
                TextFormatFlags flags = TextFormatFlags.EndEllipsis
                    | TextFormatFlags.SingleLine
                    | TextFormatFlags.VerticalCenter
                    | TextFormatFlags.NoPrefix;
                if (Appearance == DockPane.AppearanceStyle.ToolWindow)
                    flags |= TextFormatFlags.HorizontalCenter;
                if (RightToLeft == RightToLeft.Yes)
                    flags |= TextFormatFlags.RightToLeft;
                return flags;
            }
        }

        protected override int MeasureHeight()
        {
            if (Appearance == DockPane.AppearanceStyle.ToolWindow)
            {
                if (DockPane.IsAutoHide || Tabs.Count <= 1)
                    return 0;
                return Math.Max(TextFont.Height + 10, 26);
            }

            return Math.Max(
                TextFont.Height + TabOuterGap + DocumentBaselineHeight + 8,
                Math.Max(ButtonOverflow.Height + DocumentButtonGapTop + DocumentButtonGapBottom, 28));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (DockPane?.DockPanel?.Theme == null)
                return;

            CalculateTabs();
            if (Appearance == DockPane.AppearanceStyle.Document && DockPane.ActiveContent != null)
            {
                if (EnsureDocumentTabVisible(DockPane.ActiveContent, false))
                    CalculateTabs();
            }

            DrawTabStrip(e.Graphics);
        }

        protected override void OnRefreshChanges()
        {
            SetInertButtons();
            Invalidate();
        }

        private void CalculateTabs()
        {
            if (Appearance == DockPane.AppearanceStyle.ToolWindow)
                CalculateTabs_ToolWindow();
            else
                CalculateTabs_Document();
        }

        private void CalculateTabs_ToolWindow()
        {
            if (Tabs.Count <= 1 || DockPane.IsAutoHide)
                return;

            Rectangle slot = TabsSlotRectangle;
            int countTabs = Tabs.Count;
            foreach (TabItem tab in Tabs)
            {
                tab.MaxWidth = GetMaxTabWidth_ToolWindow(Tabs.IndexOf(tab));
                tab.Flag = false;
            }

            int totalWidth = Math.Max(0, slot.Width);
            int totalAllocated = 0;
            int averageWidth = totalWidth / countTabs;
            int remaining = countTabs;

            for (bool anyWithin = true; anyWithin && remaining > 0;)
            {
                anyWithin = false;
                foreach (TabItem tab in Tabs)
                {
                    if (tab.Flag) continue;
                    if (tab.MaxWidth <= averageWidth)
                    {
                        tab.Flag = true;
                        tab.TabWidth = tab.MaxWidth;
                        totalAllocated += tab.TabWidth;
                        anyWithin = true;
                        remaining--;
                    }
                }
                if (remaining != 0)
                    averageWidth = (totalWidth - totalAllocated) / remaining;
            }

            if (remaining > 0)
            {
                int roundUp = (totalWidth - totalAllocated) - (averageWidth * remaining);
                foreach (TabItem tab in Tabs)
                {
                    if (tab.Flag) continue;
                    tab.Flag = true;
                    tab.TabWidth = roundUp-- > 0 ? averageWidth + 1 : averageWidth;
                }
            }

            int x = slot.X;
            foreach (TabItem tab in Tabs)
            {
                tab.TabX = x;
                x += tab.TabWidth;
            }
        }

        private bool CalculateDocumentTab(Rectangle slot, ref int x, int index)
        {
            bool overflow = false;
            var tab = (TabItem)Tabs[index];
            tab.MaxWidth = GetMaxTabWidth_Document(index);
            int width = Math.Min(tab.MaxWidth, DocumentTabMaxWidth);

            if (x + width <= slot.Right || index == _startDisplayingTab)
            {
                tab.TabX = x;
                tab.TabWidth = Math.Min(width, Math.Max(0, slot.Right - x));
                _endDisplayingTab = index;
            }
            else
            {
                tab.TabX = 0;
                tab.TabWidth = 0;
                overflow = true;
            }
            x += width;
            return overflow;
        }

        private void CalculateTabs_Document()
        {
            if (_startDisplayingTab >= Tabs.Count)
                _startDisplayingTab = 0;

            Rectangle slot = TabsSlotRectangle;
            int x = slot.X;
            bool overflow = false;

            if (_startDisplayingTab > 0)
            {
                int tempX = x;
                ((TabItem)Tabs[_startDisplayingTab]).MaxWidth = GetMaxTabWidth_Document(_startDisplayingTab);

                for (int i = _startDisplayingTab; i >= 0; i--)
                    CalculateDocumentTab(slot, ref tempX, i);

                _firstDisplayingTab = _endDisplayingTab;
                tempX = x;

                for (int i = _endDisplayingTab; i < Tabs.Count; i++)
                    overflow = CalculateDocumentTab(slot, ref tempX, i);

                if (_firstDisplayingTab != 0)
                    overflow = true;
            }
            else
            {
                for (int i = _startDisplayingTab; i < Tabs.Count; i++)
                    overflow = CalculateDocumentTab(slot, ref x, i);
                for (int i = 0; i < _startDisplayingTab; i++)
                    overflow = CalculateDocumentTab(slot, ref x, i);

                _firstDisplayingTab = _startDisplayingTab;
            }

            if (!overflow)
            {
                _startDisplayingTab = 0;
                _firstDisplayingTab = 0;
                x = slot.X;
                foreach (TabItem tab in Tabs)
                {
                    tab.TabX = x;
                    x += tab.TabWidth;
                }
            }

            DocumentTabsOverflow = overflow;
        }

        protected override void EnsureTabVisible(IDockContent content)
        {
            if (Appearance != DockPane.AppearanceStyle.Document || !Tabs.Contains(content))
                return;

            CalculateTabs();
            EnsureDocumentTabVisible(content, true);
        }

        private bool EnsureDocumentTabVisible(IDockContent content, bool repaint)
        {
            int index = Tabs.IndexOf(content);
            if (index == -1) return false;

            var tab = (TabItem)Tabs[index];
            if (tab.TabWidth != 0) return false;

            _startDisplayingTab = index;
            if (repaint) Invalidate();
            return true;
        }

        private int GetMaxTabWidth_ToolWindow(int index)
        {
            IDockContent content = Tabs[index].Content;
            Size size = TextRenderer.MeasureText(content.DockHandler.TabText, TextFont, Size.Empty, TextFormatFlags.NoPrefix);
            return size.Width + ToolWindowTextPad * 2;
        }

        private int GetMaxTabWidth_Document(int index)
        {
            IDockContent content = Tabs[index].Content;
            Size size = TextRenderer.MeasureText(content.DockHandler.TabText, BoldFont ?? TextFont,
                new Size(DocumentTabMaxWidth, MeasureHeight()), TabTextFormat);

            int width = size.Width;
            if (DockPane.DockPanel.ShowDocumentIcon && content.DockHandler.Icon != null)
                width += DocumentIconGapLeft + DocumentIconSize + DocumentIconGapRight;
            else
                width += DocumentTextPadLeft;

            if (content.DockHandler.CloseButtonVisible)
                width += DocumentCloseGapLeft + DocumentCloseSize + DocumentCloseGapRight;
            else
                width += DocumentTextPadRight;

            return Math.Max(width, TabCornerRadius * 4);
        }

        private Rectangle GetTabRectangle(int index)
        {
            Rectangle strip = TabStripRectangle;
            var tab = (TabItem)Tabs[index];
            if (Appearance == DockPane.AppearanceStyle.ToolWindow)
            {
                return new Rectangle(tab.TabX, strip.Top, tab.TabWidth, Math.Max(0, strip.Height - TabOuterGap));
            }

            if (IsDocumentOnTop)
            {
                return new Rectangle(tab.TabX, strip.Top + TabOuterGap, tab.TabWidth,
                    Math.Max(0, strip.Height - TabOuterGap - DocumentBaselineHeight));
            }
            else
            {
                return new Rectangle(tab.TabX, strip.Top + DocumentBaselineHeight, tab.TabWidth,
                    Math.Max(0, strip.Height - TabOuterGap - DocumentBaselineHeight));
            }
        }

        /// <summary>
        /// Builds a Chrome-style tab path with convex rounded outer corners and concave flared feet
        /// that merge into the content edge. When <paramref name="closed"/> is false, the baseline
        /// segment is omitted so an outer hairline border can be stroked cleanly.
        /// </summary>
        private static GraphicsPath CreateChromeTabPath(RectangleF body, float radius, bool onTop, bool closed)
        {
            var path = new GraphicsPath();
            if (body.Width < 2f || body.Height < 2f)
                return path;

            float r = Math.Max(2f, Math.Min(radius, Math.Min(body.Height * 0.48f, body.Width * 0.35f)));
            float d = r * 2f;
            float x1 = body.Left;
            float x2 = body.Right;
            float top = body.Top;
            float bottom = body.Bottom;

            if (onTop)
            {
                // Bottom-left concave flare -> top-left convex -> top-right convex -> bottom-right concave flare
                path.AddArc(x1 - d, bottom - d, d, d, 90f, -90f);
                path.AddArc(x1, top, d, d, 180f, 90f);
                path.AddArc(x2 - d, top, d, d, 270f, 90f);
                path.AddArc(x2, bottom - d, d, d, 180f, -90f);
            }
            else
            {
                // Top-left concave flare -> bottom-left convex -> bottom-right convex -> top-right concave flare
                path.AddArc(x1 - d, top, d, d, 270f, 90f);
                path.AddArc(x1, bottom - d, d, d, 180f, -90f);
                path.AddArc(x2 - d, bottom - d, d, d, 90f, -90f);
                path.AddArc(x2, top, d, d, 180f, 90f);
            }

            if (closed)
                path.CloseFigure();
            return path;
        }

        private void DrawTabStrip(Graphics g)
        {
            Rectangle strip = TabStripRectangle;
            Color stripBack = DockPane.DockPanel.Theme.ColorPalette.MainWindowActive.Background;
            using (var brush = new SolidBrush(stripBack))
                g.FillRectangle(brush, strip);

            if (Appearance == DockPane.AppearanceStyle.Document)
                DrawTabStrip_Document(g);
            else
                DrawTabStrip_ToolWindow(g);
        }

        private void DrawTabStrip_Document(Graphics g)
        {
            int count = Tabs.Count;
            if (count == 0) return;

            Rectangle strip = TabStripRectangle;
            Rectangle tabsArea = TabsAreaRectangle;
            bool onTop = IsDocumentOnTop;

            TabItem activeTab = null;
            int activeIndex = -1;
            int hoveredIndex = -1;

            for (int i = 0; i < count; i++)
            {
                var tab = (TabItem)Tabs[i];
                tab.Rectangle = GetTabRectangle(i);
                if (tab.Content == DockPane.ActiveContent)
                {
                    activeTab = tab;
                    activeIndex = i;
                }
                if (tab.Content == DockPane.MouseOverTab)
                    hoveredIndex = i;
            }

            var prevClip = g.Clip;
            g.SetClip(DrawHelper.RtlTransform(this, tabsArea));

            // 1. Inactive tabs + subtle dividers between adjacent idle tabs
            for (int i = 0; i < count; i++)
            {
                if (i == activeIndex) continue;
                var tab = (TabItem)Tabs[i];
                if (tab.TabWidth <= 0) continue;

                DrawTab_Document(g, tab, isActive: false, onTop: onTop);

                bool nextIsHighlighted = (i + 1 == activeIndex) || (i + 1 == hoveredIndex);
                bool thisIsHovered = (i == hoveredIndex);
                if (i + 1 < count && !thisIsHovered && !nextIsHighlighted && ((TabItem)Tabs[i + 1]).TabWidth > 0)
                {
                    DrawTabSeparator(g, tab.Rectangle.Value);
                }
            }

            // 2. Full-width baseline bar that the active Chrome tab flares seamlessly merge into
            g.SetClip(strip);
            Color baselineColor = activeTab != null && DockPane.IsActiveDocumentPane
                ? DockPane.DockPanel.Theme.ColorPalette.TabSelectedActive.Background
                : DockPane.DockPanel.Theme.ColorPalette.TabSelectedInactive.Background;

            Rectangle baselineRect = onTop
                ? new Rectangle(strip.Left, strip.Bottom - DocumentBaselineHeight, strip.Width, DocumentBaselineHeight)
                : new Rectangle(strip.Left, strip.Top, strip.Width, DocumentBaselineHeight);

            using (var barBrush = new SolidBrush(baselineColor))
                g.FillRectangle(barBrush, baselineRect);

            if (!DockPane.IsActiveDocumentPane || !ThemeManager.IsDark)
            {
                Color borderColor = DockPane.DockPanel.Theme.ColorPalette.ToolWindowBorder;
                int borderY = onTop ? strip.Bottom - DocumentBaselineHeight : strip.Top + DocumentBaselineHeight - 1;
                using (var pen = new Pen(borderColor))
                    g.DrawLine(pen, strip.Left, borderY, strip.Right, borderY);
            }

            // 3. Active tab drawn last on top so its concave flares overlap smoothly
            g.SetClip(DrawHelper.RtlTransform(this, tabsArea));
            if (activeTab != null && activeTab.TabWidth > 0)
            {
                DrawTab_Document(g, activeTab, isActive: true, onTop: onTop);
            }

            g.Clip = prevClip;
        }

        private void DrawTabStrip_ToolWindow(Graphics g)
        {
            if (Tabs.Count <= 1) return;

            Rectangle strip = TabStripRectangle;
            Color borderColor = DockPane.DockPanel.Theme.ColorPalette.ToolWindowBorder;

            using (var pen = new Pen(borderColor))
                g.DrawLine(pen, strip.Left, strip.Top, strip.Right, strip.Top);

            TabItem activeTab = null;
            int activeIndex = -1;
            int hoveredIndex = -1;

            for (int i = 0; i < Tabs.Count; i++)
            {
                var tab = (TabItem)Tabs[i];
                tab.Rectangle = GetTabRectangle(i);
                if (tab.Content == DockPane.ActiveContent)
                {
                    activeTab = tab;
                    activeIndex = i;
                }
                if (tab.Content == DockPane.MouseOverTab)
                    hoveredIndex = i;
            }

            for (int i = 0; i < Tabs.Count; i++)
            {
                if (i == activeIndex) continue;
                var tab = (TabItem)Tabs[i];
                if (tab.TabWidth <= 0) continue;

                DrawTab_ToolWindow(g, tab, isActive: false);

                bool nextIsHighlighted = (i + 1 == activeIndex) || (i + 1 == hoveredIndex);
                bool thisIsHovered = (i == hoveredIndex);
                if (i + 1 < Tabs.Count && !thisIsHovered && !nextIsHighlighted)
                {
                    DrawTabSeparator(g, tab.Rectangle.Value);
                }
            }

            if (activeTab != null && activeTab.TabWidth > 0)
                DrawTab_ToolWindow(g, activeTab, isActive: true);
        }

        private void DrawTabSeparator(Graphics g, Rectangle tabRect)
        {
            Rectangle rtl = DrawHelper.RtlTransform(this, tabRect);
            int x = RightToLeft == RightToLeft.Yes ? rtl.Left : rtl.Right;
            int pad = Math.Max(4, rtl.Height / 4);
            Color sep = DockPane.DockPanel.Theme.ColorPalette.ToolWindowSeparator;
            using (var pen = new Pen(sep))
                g.DrawLine(pen, x, rtl.Top + pad, x, rtl.Bottom - pad);
        }

        private void DrawTab_ToolWindow(Graphics g, TabItem tab, bool isActive)
        {
            Rectangle rect = DrawHelper.RtlTransform(this, tab.Rectangle.Value);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            var palette = DockPane.DockPanel.Theme.ColorPalette;
            Color borderColor = palette.ToolWindowBorder;
            bool isHovered = !isActive && tab.Content == DockPane.MouseOverTab;

            Color fillColor;
            Color textColor;
            if (isActive)
            {
                if (DockPane.IsActivePane)
                {
                    fillColor = palette.ToolWindowTabSelectedActive.Background;
                    textColor = palette.ToolWindowTabSelectedActive.Text;
                }
                else
                {
                    fillColor = palette.ToolWindowTabSelectedInactive.Background;
                    textColor = palette.ToolWindowTabSelectedInactive.Text;
                }
            }
            else if (isHovered)
            {
                fillColor = palette.ToolWindowTabUnselectedHovered.Background;
                textColor = palette.ToolWindowTabUnselectedHovered.Text;
            }
            else
            {
                fillColor = Color.Transparent;
                textColor = palette.ToolWindowTabUnselected.Text;
            }

            if (isActive || isHovered)
            {
                var prevSmooth = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Extend 1px above top for active tab so it seamlessly covers the horizontal top border
                RectangleF fillBody = isActive
                    ? new RectangleF(rect.X, rect.Y - 0.5f, rect.Width, rect.Height + 0.5f)
                    : new RectangleF(rect.X, rect.Y + 1f, rect.Width, Math.Max(1f, rect.Height - 1f));

                using (var fillPath = CreateChromeTabPath(fillBody, TabCornerRadius, onTop: false, closed: true))
                using (var brush = new SolidBrush(fillColor))
                    g.FillPath(brush, fillPath);

                if (isActive)
                {
                    var strokeBody = new RectangleF(rect.X, rect.Y, rect.Width, rect.Height - 0.5f);
                    using (var strokePath = CreateChromeTabPath(strokeBody, TabCornerRadius, onTop: false, closed: false))
                    using (var pen = new Pen(borderColor, 1f))
                        g.DrawPath(pen, strokePath);
                }

                g.SmoothingMode = prevSmooth;
            }

            Rectangle textRect = new Rectangle(rect.X + 6, rect.Y, Math.Max(0, rect.Width - 12), rect.Height);
            TextRenderer.DrawText(g, tab.Content.DockHandler.TabText, TextFont, textRect, textColor, TabTextFormat);
        }

        private void DrawTab_Document(Graphics g, TabItem tab, bool isActive, bool onTop)
        {
            Rectangle rect = DrawHelper.RtlTransform(this, tab.Rectangle.Value);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            var palette = DockPane.DockPanel.Theme.ColorPalette;
            bool isHovered = !isActive && tab.Content == DockPane.MouseOverTab;

            Color fillColor;
            Color textColor;
            bool showClose = tab.Content.DockHandler.CloseButtonVisible && (isActive || isHovered);

            if (isActive)
            {
                if (DockPane.IsActiveDocumentPane)
                {
                    fillColor = palette.TabSelectedActive.Background;
                    textColor = palette.TabSelectedActive.Text;
                }
                else
                {
                    fillColor = palette.TabSelectedInactive.Background;
                    textColor = palette.TabSelectedInactive.Text;
                }
            }
            else if (isHovered)
            {
                fillColor = palette.TabUnselectedHovered.Background;
                textColor = palette.TabUnselectedHovered.Text;
            }
            else
            {
                fillColor = Color.Transparent;
                textColor = palette.TabUnselected.Text;
            }

            if (isActive || isHovered)
            {
                var prevSmooth = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                // Overlap 1px into the baseline bar when active so there is never an anti-aliased seam
                RectangleF body = isActive
                    ? (onTop
                        ? new RectangleF(rect.X, rect.Y, rect.Width, rect.Height + 1f)
                        : new RectangleF(rect.X, rect.Y - 1f, rect.Width, rect.Height + 1f))
                    : new RectangleF(rect.X, rect.Y, rect.Width, rect.Height);

                using (var fillPath = CreateChromeTabPath(body, TabCornerRadius, onTop: onTop, closed: true))
                using (var brush = new SolidBrush(fillColor))
                    g.FillPath(brush, fillPath);

                if (isActive && (!DockPane.IsActiveDocumentPane || !ThemeManager.IsDark))
                {
                    RectangleF strokeBody = onTop
                        ? new RectangleF(rect.X, rect.Y + 0.5f, rect.Width, rect.Height - 0.5f)
                        : new RectangleF(rect.X, rect.Y, rect.Width, rect.Height - 0.5f);
                    using (var strokePath = CreateChromeTabPath(strokeBody, TabCornerRadius, onTop: onTop, closed: false))
                    using (var pen = new Pen(palette.ToolWindowBorder, 1f))
                        g.DrawPath(pen, strokePath);
                }

                g.SmoothingMode = prevSmooth;
            }

            int contentLeft = rect.X;
            int contentRight = rect.Right;

            bool drawIcon = DockPane.DockPanel.ShowDocumentIcon && tab.Content.DockHandler.Icon != null;
            if (drawIcon)
            {
                Rectangle iconRect = new Rectangle(
                    rect.X + DocumentIconGapLeft,
                    rect.Y + (rect.Height - DocumentIconSize) / 2,
                    DocumentIconSize,
                    DocumentIconSize);
                if (rect.Contains(iconRect))
                    g.DrawIcon(tab.Content.DockHandler.Icon, iconRect);
                contentLeft = iconRect.Right + DocumentIconGapRight;
            }
            else
            {
                contentLeft += DocumentTextPadLeft;
            }

            Rectangle closeRect = GetCloseButtonRect(tab);
            if (tab.Content.DockHandler.CloseButtonVisible && !closeRect.IsEmpty)
            {
                contentRight = Math.Max(contentLeft, closeRect.Left - DocumentCloseGapLeft);
                if (showClose)
                    DrawCloseButton(g, closeRect, textColor, isActive && DockPane.IsActiveDocumentPane && ThemeManager.IsDark);
            }
            else
            {
                contentRight -= DocumentTextPadRight;
            }

            Rectangle textRect = new Rectangle(contentLeft, rect.Y, Math.Max(0, contentRight - contentLeft), rect.Height);
            TextRenderer.DrawText(g, tab.Content.DockHandler.TabText, TextFont, textRect, textColor, TabTextFormat);
        }

        private void DrawCloseButton(Graphics g, Rectangle rect, Color glyphColor, bool onAccent)
        {
            bool hovered = rect == _activeClose;
            var prevSmooth = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (hovered)
            {
                Color pill = onAccent
                    ? Color.FromArgb(_isMouseDown ? 90 : 55, Color.White)
                    : Color.FromArgb(_isMouseDown ? 55 : 30, OCStyle.Text);
                using (var brush = new SolidBrush(pill))
                    g.FillEllipse(brush, rect);
            }

            float r = Math.Max(3f, rect.Height * 0.22f);
            float cx = rect.X + rect.Width / 2f;
            float cy = rect.Y + rect.Height / 2f;
            using (var pen = new Pen(glyphColor, 1.4f))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;
                g.DrawLine(pen, cx - r, cy - r, cx + r, cy + r);
                g.DrawLine(pen, cx - r, cy + r, cx + r, cy - r);
            }

            g.SmoothingMode = prevSmooth;
        }

        private Rectangle GetCloseButtonRect(TabItem tab)
        {
            if (Appearance != DockPane.AppearanceStyle.Document || !tab.Content.DockHandler.CloseButtonVisible)
                return Rectangle.Empty;

            Rectangle rect = DrawHelper.RtlTransform(this, tab.Rectangle.Value);
            if (rect.Width < DocumentCloseSize + DocumentCloseGapRight + 8)
                return Rectangle.Empty;

            return new Rectangle(
                rect.Right - DocumentCloseSize - DocumentCloseGapRight,
                rect.Y + (rect.Height - DocumentCloseSize) / 2,
                DocumentCloseSize,
                DocumentCloseSize);
        }

        public override GraphicsPath GetOutline(int index)
        {
            if (Appearance == DockPane.AppearanceStyle.Document)
                return GetOutline_Document(index);
            return GetOutline_ToolWindow(index);
        }

        private GraphicsPath GetOutline_Document(int index)
        {
            Rectangle rectTab = GetTabRectangle(index);
            rectTab.Intersect(TabsAreaRectangle);
            rectTab = RectangleToScreen(DrawHelper.RtlTransform(this, rectTab));
            Rectangle rectPaneClient = DockPane.RectangleToScreen(DockPane.ClientRectangle);

            bool onTop = IsDocumentOnTop;
            var path = CreateChromeTabPath(rectTab, TabCornerRadius, onTop: onTop, closed: false);
            if (onTop)
            {
                path.AddLine(rectTab.Right, rectTab.Bottom, rectPaneClient.Right, rectTab.Bottom);
                path.AddLine(rectPaneClient.Right, rectTab.Bottom, rectPaneClient.Right, rectPaneClient.Bottom);
                path.AddLine(rectPaneClient.Right, rectPaneClient.Bottom, rectPaneClient.Left, rectPaneClient.Bottom);
                path.AddLine(rectPaneClient.Left, rectPaneClient.Bottom, rectPaneClient.Left, rectTab.Bottom);
            }
            else
            {
                path.AddLine(rectTab.Right, rectTab.Top, rectPaneClient.Right, rectTab.Top);
                path.AddLine(rectPaneClient.Right, rectTab.Top, rectPaneClient.Right, rectPaneClient.Top);
                path.AddLine(rectPaneClient.Right, rectPaneClient.Top, rectPaneClient.Left, rectPaneClient.Top);
                path.AddLine(rectPaneClient.Left, rectPaneClient.Top, rectPaneClient.Left, rectTab.Top);
            }
            path.CloseFigure();
            return path;
        }

        private GraphicsPath GetOutline_ToolWindow(int index)
        {
            Rectangle rectTab = GetTabRectangle(index);
            rectTab.Intersect(TabsAreaRectangle);
            rectTab = RectangleToScreen(DrawHelper.RtlTransform(this, rectTab));
            Rectangle rectPaneClient = DockPane.RectangleToScreen(DockPane.ClientRectangle);

            var path = CreateChromeTabPath(rectTab, TabCornerRadius, onTop: false, closed: false);
            path.AddLine(rectTab.Right, rectTab.Top, rectPaneClient.Right, rectTab.Top);
            path.AddLine(rectPaneClient.Right, rectTab.Top, rectPaneClient.Right, rectPaneClient.Top);
            path.AddLine(rectPaneClient.Right, rectPaneClient.Top, rectPaneClient.Left, rectPaneClient.Top);
            path.AddLine(rectPaneClient.Left, rectPaneClient.Top, rectPaneClient.Left, rectTab.Top);
            path.CloseFigure();
            return path;
        }

        protected override int HitTest(Point point)
        {
            if (!TabsAreaRectangle.Contains(point))
                return -1;

            // Test the active tab first because its concave flares overlap neighbors
            int activeIndex = -1;
            for (int i = 0; i < Tabs.Count; i++)
            {
                if (Tabs[i].Content == DockPane.ActiveContent)
                {
                    activeIndex = i;
                    if (HitTestTab(i, point))
                        return i;
                    break;
                }
            }

            for (int i = 0; i < Tabs.Count; i++)
            {
                if (i == activeIndex) continue;
                if (HitTestTab(i, point))
                    return i;
            }

            return -1;
        }

        private bool HitTestTab(int index, Point point)
        {
            var tab = (TabItem)Tabs[index];
            if (tab.TabWidth <= 0) return false;

            Rectangle rect = DrawHelper.RtlTransform(this, GetTabRectangle(index));
            bool onTop = Appearance == DockPane.AppearanceStyle.Document && IsDocumentOnTop;
            using (var path = CreateChromeTabPath(rect, TabCornerRadius, onTop: onTop, closed: true))
                return path.IsVisible(point);
        }

        protected override Rectangle GetTabBounds(Tab tab)
        {
            int index = Tabs.IndexOf(tab);
            if (index < 0) return Rectangle.Empty;
            return DrawHelper.RtlTransform(this, GetTabRectangle(index));
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            _suspendDrag = ActiveCloseHitTest(e.Location);
            if (!_isMouseDown)
            {
                _isMouseDown = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (_isMouseDown)
            {
                _isMouseDown = false;
                Invalidate();
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (!_suspendDrag)
                base.OnMouseMove(e);

            Point mousePos = PointToClient(MousePosition);
            int index = HitTest(mousePos);
            string toolTip = string.Empty;

            bool tabUpdate;
            bool buttonUpdate;
            if (index != -1)
            {
                var tab = (TabItem)Tabs[index];
                tabUpdate = SetMouseOverTab(tab.Content == DockPane.ActiveContent ? null : tab.Content);

                if (!string.IsNullOrEmpty(tab.Content.DockHandler.ToolTipText))
                    toolTip = tab.Content.DockHandler.ToolTipText;
                else if (tab.MaxWidth > tab.TabWidth)
                    toolTip = tab.Content.DockHandler.TabText;

                Rectangle closeRect = GetCloseButtonRect(tab);
                buttonUpdate = SetActiveClose(closeRect.Contains(mousePos) ? closeRect : Rectangle.Empty);
            }
            else
            {
                tabUpdate = SetMouseOverTab(null);
                buttonUpdate = SetActiveClose(Rectangle.Empty);
            }

            if (tabUpdate || buttonUpdate)
                Invalidate();

            if (_toolTip.GetToolTip(this) != toolTip)
            {
                _toolTip.Active = false;
                _toolTip.SetToolTip(this, toolTip);
                _toolTip.Active = true;
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left || Appearance != DockPane.AppearanceStyle.Document)
                return;

            int indexHit = HitTest();
            if (indexHit > -1)
            {
                Point mousePos = PointToClient(MousePosition);
                if (GetCloseButtonRect((TabItem)Tabs[indexHit]).Contains(mousePos) && ActiveCloseHitTest(mousePos))
                    TryCloseTab(indexHit);
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            bool tabUpdate = SetMouseOverTab(null);
            bool buttonUpdate = SetActiveClose(Rectangle.Empty);
            if (tabUpdate || buttonUpdate)
                Invalidate();

            base.OnMouseLeave(e);
        }

        protected override bool MouseDownActivateTest(MouseEventArgs e)
        {
            bool result = base.MouseDownActivateTest(e);
            if (result && e.Button == MouseButtons.Left && Appearance == DockPane.AppearanceStyle.Document)
                result = !ActiveCloseHitTest(e.Location);
            return result;
        }

        private bool ActiveCloseHitTest(Point ptMouse) => !_activeClose.IsEmpty && _activeClose.Contains(ptMouse);

        private bool SetActiveClose(Rectangle rect)
        {
            if (_activeClose == rect) return false;
            _activeClose = rect;
            return true;
        }

        private bool SetMouseOverTab(IDockContent content)
        {
            if (DockPane.MouseOverTab == content) return false;
            DockPane.MouseOverTab = content;
            return true;
        }

        private void SetInertButtons()
        {
            if (Appearance == DockPane.AppearanceStyle.ToolWindow)
            {
                if (_buttonOverflow != null) _buttonOverflow.Left = -_buttonOverflow.Width;
                if (_buttonWindowList != null) _buttonWindowList.Left = -_buttonWindowList.Width;
            }
            else
            {
                ButtonOverflow.Visible = _documentTabsOverflow;
                ButtonOverflow.RefreshChanges();
                ButtonWindowList.Visible = !_documentTabsOverflow;
                ButtonWindowList.RefreshChanges();
            }
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            if (Appearance == DockPane.AppearanceStyle.Document)
            {
                LayoutButtons();
                OnRefreshChanges();
            }
            base.OnLayout(levent);
        }

        private void LayoutButtons()
        {
            Rectangle strip = TabStripRectangle;
            int buttonWidth = ButtonOverflow.Image.Width;
            int buttonHeight = ButtonOverflow.Image.Height;
            int maxHeight = Math.Max(1, strip.Height - DocumentButtonGapTop - DocumentButtonGapBottom);
            if (buttonHeight > maxHeight)
            {
                buttonWidth = Math.Max(1, buttonWidth * maxHeight / buttonHeight);
                buttonHeight = maxHeight;
            }

            Size buttonSize = new Size(buttonWidth, buttonHeight);
            int x = strip.Right - DocumentButtonGapRight - buttonWidth;
            int y = strip.Top + (strip.Height - buttonHeight) / 2;
            Rectangle bounds = DrawHelper.RtlTransform(this, new Rectangle(new Point(x, y), buttonSize));
            ButtonOverflow.Bounds = bounds;
            ButtonWindowList.Bounds = bounds;
        }

        private void WindowList_Click(object sender, EventArgs e)
        {
            _selectMenu.Items.Clear();
            foreach (TabItem tab in Tabs)
            {
                IDockContent content = tab.Content;
                Image icon = content.DockHandler.Icon?.ToBitmap();
                ToolStripItem item = _selectMenu.Items.Add(content.DockHandler.TabText, icon);
                item.Tag = content;
                item.Click += (s, args) =>
                {
                    if (s is ToolStripMenuItem menuItem && menuItem.Tag is IDockContent target)
                        DockPane.ActiveContent = target;
                };
            }

            var workingArea = Screen.GetWorkingArea(ButtonWindowList.PointToScreen(new Point(ButtonWindowList.Width / 2, ButtonWindowList.Height / 2)));
            var menu = new Rectangle(ButtonWindowList.PointToScreen(new Point(0, ButtonWindowList.Location.Y + ButtonWindowList.Height)), _selectMenu.Size);
            var menuMargined = new Rectangle(menu.X - SelectMenuMargin, menu.Y - SelectMenuMargin, menu.Width + SelectMenuMargin, menu.Height + SelectMenuMargin);
            if (workingArea.Contains(menuMargined))
            {
                _selectMenu.Show(menu.Location);
            }
            else
            {
                var newPoint = menu.Location;
                newPoint.X = DrawHelper.Balance(_selectMenu.Width, SelectMenuMargin, newPoint.X, workingArea.Left, workingArea.Right);
                newPoint.Y = DrawHelper.Balance(_selectMenu.Size.Height, SelectMenuMargin, newPoint.Y, workingArea.Top, workingArea.Bottom);
                var button = ButtonWindowList.PointToScreen(new Point(0, ButtonWindowList.Height));
                if (newPoint.Y < button.Y)
                {
                    newPoint.Y = button.Y - ButtonWindowList.Height;
                    _selectMenu.Show(newPoint, ToolStripDropDownDirection.AboveRight);
                }
                else
                {
                    _selectMenu.Show(newPoint);
                }
            }
        }

        protected override void OnRightToLeftChanged(EventArgs e)
        {
            base.OnRightToLeftChanged(e);
            PerformLayout();
        }
    }
}
