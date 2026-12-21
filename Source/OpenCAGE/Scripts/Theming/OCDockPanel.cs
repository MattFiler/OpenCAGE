using System;
using System.Drawing;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI.Docking;
using WeifenLuo.WinFormsUI.ThemeVS2012;

namespace OpenCAGE.Theming
{
    public class OCDockPanel : DockPanel
    {
        private static readonly OCDockPaneStripFactory StripFactory = new OCDockPaneStripFactory();
        private ThemeBase _light, _dark;
        internal ThemeBase EditorTheme => ThemeManager.IsDark ? _dark : _light;

        public OCDockPanel()
        {
            ContentAdded += (sender, args) =>
            {
                if (!(args.Content is DockContent content)) return;
                content.ParentChanged -= UpdatePane;
                content.ParentChanged += UpdatePane;
                UpdatePane(content, EventArgs.Empty);
            };
        }

        // The designer owns these themes. Never recolour the shared theme used by other editors.
        internal void Configure(ThemeBase light, ThemeBase dark)
        {
            // Use our light dock theme so ImageService bakes clean light-slate caption icons (no VS blue/yellow squares).
            _light = light is VS2015BlueTheme || light is VS2015LightTheme ? new OCLightDockTheme() : light;
            _dark = dark;
            if (_light != null)
            {
                _light.Extender.DockPaneStripFactory = StripFactory;
                _light.ColorPalette.MainWindowActive.Background = OCStyle.Canvas;
            }
            if (_dark != null)
            {
                _dark.Extender.DockPaneStripFactory = StripFactory;
                _dark.ColorPalette.MainWindowActive.Background = OCStyle.Canvas;
            }
            Theme = EditorTheme;
            ApplyStyle();
        }

        // Re-docking can create a different pane. Clip the caption and body as a unit,
        // leaving the splitter (owned by the dock window) outside the clipped region.
        private static void UpdatePane(object sender, EventArgs e)
        {
            if (!(((Control)sender).Parent is DockPane pane) || pane.IsDisposed) return;
            pane.SizeChanged -= RoundPane;
            pane.SizeChanged += RoundPane;
            RoundPane(pane, EventArgs.Empty);
        }

        private static void RoundPane(object sender, EventArgs e)
        {
            var pane = (DockPane)sender;
            if (pane.ClientSize.Width < 2 || pane.ClientSize.Height < 2) return;
            var old = pane.Region;
            using (var path = OCStyle.RoundedPath(pane.ClientRectangle, 8))
                pane.Region = new Region(path);
            old?.Dispose();
        }

        internal void ApplyStyle()
        {
            bool dark = ThemeManager.IsDark;
            var palette = Theme.ColorPalette;
            BackColor = DockBackColor = OCStyle.Canvas;
            palette.MainWindowActive.Background = OCStyle.Canvas;
            palette.AutoHideStripDefault.Background = OCStyle.Canvas;
            palette.AutoHideStripHovered.Background = OCStyle.Hover;
            palette.ToolWindowBorder = palette.ToolWindowSeparator = OCStyle.Border;

            if (dark)
            {
                palette.ToolWindowCaptionActive.Background = palette.TabSelectedActive.Background = OCStyle.Fill;
                palette.ToolWindowCaptionActive.Text = palette.ToolWindowCaptionActive.Button = Color.White;
                palette.ToolWindowCaptionActive.Grip = OCStyle.Accent;
                palette.TabSelectedActive.Text = Color.White;
                palette.ToolWindowCaptionInactive.Background = palette.TabSelectedInactive.Background = OCStyle.Surface;
                palette.ToolWindowCaptionInactive.Text = palette.TabSelectedInactive.Text = OCStyle.Text;
                palette.ToolWindowCaptionInactive.Button = OCStyle.Muted;
                palette.ToolWindowCaptionInactive.Grip = OCStyle.Border;
                palette.ToolWindowTabSelectedActive.Background = OCStyle.Surface;
                palette.ToolWindowTabSelectedActive.Text = OCStyle.Accent;
            }
            else
            {
                // Light mode: neutral slate headers and elevated Chrome-style light tabs rather than heavy purple fills.
                palette.ToolWindowCaptionActive.Background = Color.FromArgb(212, 218, 231);
                palette.ToolWindowCaptionActive.Text = palette.ToolWindowCaptionActive.Button = OCStyle.Text;
                palette.ToolWindowCaptionActive.Grip = OCStyle.Border;
                palette.ToolWindowCaptionInactive.Background = Color.FromArgb(234, 238, 245);
                palette.ToolWindowCaptionInactive.Text = OCStyle.Muted;
                palette.ToolWindowCaptionInactive.Button = OCStyle.Muted;
                palette.ToolWindowCaptionInactive.Grip = OCStyle.Border;
                palette.TabSelectedActive.Background = OCStyle.Surface;
                palette.TabSelectedActive.Text = OCStyle.Text;
                palette.TabSelectedInactive.Background = Color.FromArgb(236, 239, 246);
                palette.TabSelectedInactive.Text = OCStyle.Muted;
                palette.ToolWindowTabSelectedActive.Background = OCStyle.Surface;
                palette.ToolWindowTabSelectedActive.Text = OCStyle.Text;
            }

            palette.TabUnselected.Background = OCStyle.Canvas;
            palette.TabUnselected.Text = OCStyle.Muted;
            palette.TabUnselectedHovered.Background = OCStyle.Hover;
            palette.TabUnselectedHovered.Text = OCStyle.Text;
            palette.ToolWindowTabUnselected.Background = OCStyle.Canvas;
            palette.ToolWindowTabUnselected.Text = OCStyle.Muted;
            palette.ToolWindowTabUnselectedHovered.Background = OCStyle.Hover;
            palette.ToolWindowTabUnselectedHovered.Text = OCStyle.Text;
            palette.ToolWindowTabSelectedInactive.Background = OCStyle.Surface;
            palette.ToolWindowTabSelectedInactive.Text = OCStyle.Muted;

            foreach (DockWindow dw in DockWindows)
                dw.BackColor = OCStyle.Canvas;

            foreach (Control child in Controls)
                if (child is AutoHideStripBase || child is DockWindow)
                    child.BackColor = OCStyle.Canvas;

            foreach (DockPane pane in Panes)
            {
                pane.SizeChanged -= RoundPane;
                pane.SizeChanged += RoundPane;
                RoundPane(pane, EventArgs.Empty);
            }
            Invalidate(true);
        }

        private sealed class OCLightDockTheme : VS2015LightTheme
        {
            public OCLightDockTheme()
            {
                Color canvas = Color.FromArgb(228, 232, 239);
                Color surface = Color.FromArgb(246, 247, 250);
                Color text = Color.FromArgb(33, 36, 48);
                Color muted = Color.FromArgb(83, 91, 112);
                Color border = Color.FromArgb(196, 202, 216);
                Color activeCap = Color.FromArgb(212, 218, 231);
                Color inactiveCap = Color.FromArgb(234, 238, 245);
                Color hover = Color.FromArgb(220, 225, 236);

                var p = ColorPalette;
                p.MainWindowActive.Background = canvas;
                p.AutoHideStripDefault.Background = canvas;
                p.AutoHideStripHovered.Background = hover;
                p.ToolWindowBorder = p.ToolWindowSeparator = border;
                p.ToolWindowCaptionActive.Background = activeCap;
                p.ToolWindowCaptionActive.Text = p.ToolWindowCaptionActive.Button = text;
                p.ToolWindowCaptionActive.Grip = border;
                p.ToolWindowCaptionButtonActiveHovered.Background = Color.FromArgb(194, 201, 218);
                p.ToolWindowCaptionButtonActiveHovered.Border = border;
                p.ToolWindowCaptionButtonActiveHovered.Glyph = text;
                p.ToolWindowCaptionInactive.Background = inactiveCap;
                p.ToolWindowCaptionInactive.Text = p.ToolWindowCaptionInactive.Button = muted;
                p.ToolWindowCaptionInactive.Grip = border;
                p.ToolWindowCaptionButtonInactiveHovered.Background = hover;
                p.ToolWindowCaptionButtonInactiveHovered.Border = border;
                p.ToolWindowCaptionButtonInactiveHovered.Glyph = text;
                p.TabSelectedActive.Background = surface;
                p.TabSelectedActive.Text = text;
                p.TabSelectedInactive.Background = Color.FromArgb(236, 239, 246);
                p.TabSelectedInactive.Text = muted;
                p.TabUnselected.Background = canvas;
                p.TabUnselected.Text = muted;
                p.TabUnselectedHovered.Background = hover;
                p.TabUnselectedHovered.Text = text;
                p.TabButtonSelectedActiveHovered.Background = hover;
                p.TabButtonSelectedActiveHovered.Border = border;
                p.TabButtonSelectedActiveHovered.Glyph = text;
                p.ToolWindowTabUnselected.Background = canvas;
                p.ToolWindowTabUnselected.Text = muted;
                p.ToolWindowTabUnselectedHovered.Background = hover;
                p.ToolWindowTabUnselectedHovered.Text = text;
                p.ToolWindowTabSelectedActive.Background = surface;
                p.ToolWindowTabSelectedActive.Text = text;
                p.ToolWindowTabSelectedInactive.Background = surface;
                p.ToolWindowTabSelectedInactive.Text = muted;

                ImageService = new ImageService(this);
            }
        }
    }
}
