using OpenCAGE.Popups.Base;
using OpenCAGE.Theming;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace OpenCAGE.Popups
{
    // Keep the native frame and system menu. Only reclaim the caption for the branded title bar.
    public class OCGalleryWindow : BaseWindow
    {
        private const int WS_CAPTION = 0x00C00000, WS_BORDER = 0x00800000, WS_THICKFRAME = 0x00040000;
        private const int WM_NCCALCSIZE = 0x83, WM_NCHITTEST = 0x84, WM_NCACTIVATE = 0x86;
        private const int HTCLIENT = 1, HTCAPTION = 2, HTTOP = 12, HTTOPLEFT = 13, HTTOPRIGHT = 14;

        private bool _dwmFramed;
        private bool _themeHooked;
        private Size? _requestedClientSize;
        private OCTitleBar _bar;

        public OCGalleryWindow() : base() { }

        public OCGalleryWindow(WindowClosesOn config) : base(config) { }

        internal bool IsSizable =>
            FormBorderStyle == FormBorderStyle.Sizable ||
            FormBorderStyle == FormBorderStyle.SizableToolWindow;

        private static Size GetSizingInset()
        {
            Size inset = ThemeNative.GetMaximizedFrameInset();
            // WS_CAPTION includes WS_BORDER. Without it the native sizing frame
            // is one system border narrower on each side and along the bottom.
            return ThemeNative.SupportsWindowCorners ? inset : inset - SystemInformation.BorderSize;
        }

        protected override void SetClientSizeCore(int x, int y)
        {
            if (DesignMode)
            {
                base.SetClientSizeCore(x, y);
                return;
            }

            _requestedClientSize = new Size(x, y);
            if (!IsSizable)
            {
                SetBoundsCore(Left, Top, x, y, BoundsSpecified.Size);
                UpdateBounds(Left, Top, x, y, x, y);
                return;
            }

            Size inset = GetSizingInset();
            int w = x + inset.Width * 2;
            int h = y + inset.Height;
            SetBoundsCore(Left, Top, w, h, BoundsSpecified.Size);
            UpdateBounds(Left, Top, w, h, x, y);
        }

        protected override Size SizeFromClientSize(Size clientSize)
        {
            if (DesignMode)
                return base.SizeFromClientSize(clientSize);

            if (!IsSizable)
                return clientSize;

            Size inset = GetSizingInset();
            return new Size(clientSize.Width + inset.Width * 2, clientSize.Height + inset.Height);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (DesignMode) return;
            _dwmFramed = ThemeManager.ApplyFrameToForm(this);
            if (IsSizable)
                ThemeNative.NotifyFrameChanged(Handle);
            else if (_requestedClientSize.HasValue && Size != _requestedClientSize.Value)
                SetClientSizeCore(_requestedClientSize.Value.Width, _requestedClientSize.Value.Height);
            UpdateFallbackRegion();
            SyncTitleBarButtons();
            if (!_themeHooked)
            {
                _themeHooked = true;
                ThemeManager.ThemeChanged += OnOCThemeChanged;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _themeHooked)
            {
                _themeHooked = false;
                ThemeManager.ThemeChanged -= OnOCThemeChanged;
            }
            base.Dispose(disposing);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;
            SyncTitleBarButtons();
            ApplyOCChromeStyle();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (DesignMode) return;
            SyncTitleBarButtons();
            ApplyOCChromeStyle();
        }

        protected void UseTitleBar(OCTitleBar bar)
        {
            _bar = bar;
            SyncTitleBarButtons();
            if (_bar != null)
                _bar.Text = Text;
        }

        internal void SyncTitleBarButtons()
        {
            if (_bar == null || _bar.IsDisposed) return;
            bool allowClose = ControlBox && (CreateParams.ClassStyle & 0x200) == 0;
            _bar.SetWindowButtons(MinimizeBox, MaximizeBox, allowClose, HelpButton);
        }

        internal void TriggerHelpButton()
        {
            RaiseHelpButtonClicked();
        }

        private void OnOCThemeChanged()
        {
            if (IsDisposed || Disposing) return;
            ApplyOCChromeStyle();
        }

        protected virtual void ApplyOCChromeStyle()
        {
            if (DesignMode || IsDisposed) return;
            if (!SystemInformation.HighContrast)
                BackColor = OCStyle.Canvas;
            RefreshOCDescendants(this);
            Invalidate(true);
        }

        private static void RefreshOCDescendants(Control root)
        {
            bool hc = SystemInformation.HighContrast;
            for (int i = 0; i < root.Controls.Count; i++)
            {
                Control c = root.Controls[i];
                if (c == null || c.IsDisposed) continue;

                if (c is OCInputFrame frame)
                {
                    frame.RefreshStyle();
                    continue;
                }

                if (c is OCTabControl tabs)
                {
                    ThemePainters.DetachTabControl(tabs);
                    if (!hc)
                    {
                        tabs.BackColor = OCStyle.Canvas;
                        foreach (TabPage page in tabs.TabPages)
                            page.BackColor = OCStyle.Canvas;
                    }
                }
                else if (c is DataGridView grid && !hc)
                {
                    grid.DefaultCellStyle.SelectionBackColor = OCStyle.Fill;
                    grid.DefaultCellStyle.SelectionForeColor = Color.White;
                }
                else if (c is OCToolStrip ts && !hc)
                {
                    ts.Renderer = ts.EditorRenderer;
                    foreach (ToolStripItem item in ts.Items)
                        if (item is ToolStripDropDownItem dd)
                            dd.DropDown.Renderer = ts.EditorRenderer;
                }
                else if (c is OCStatusStrip ss && !hc)
                {
                    ss.Renderer = ss.EditorRenderer;
                }

                if (c.HasChildren)
                    RefreshOCDescendants(c);
            }
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            if (_bar == null) return;
            _bar.Text = Text;
            // ProgressUI also reports work that blocks the UI thread; also covers any WM_SETTEXT caption repaint.
            if (_bar.IsHandleCreated && _bar.Visible) _bar.Refresh();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdateFallbackRegion();
            _bar?.Invalidate(true);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (DesignMode || IsSizable || _dwmFramed || WindowState == FormWindowState.Maximized || SystemInformation.HighContrast)
                return;
            if (ClientSize.Width < 2 || ClientSize.Height < 2)
                return;

            var bounds = new Rectangle(0, 0, ClientSize.Width - 1, ClientSize.Height - 1);
            using (var path = OCStyle.RoundedPath(bounds, 8))
            using (var pen = new Pen(OCStyle.WindowBorder, 1f))
            {
                var prev = e.Graphics.SmoothingMode;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.DrawPath(pen, path);
                e.Graphics.SmoothingMode = prev;
            }
        }

        private void UpdateFallbackRegion()
        {
            if (DesignMode || !IsHandleCreated)
                return;

            var old = Region;
            // A region uses window coordinates. On resizable forms the client area
            // excludes the native sizing frame, so clipping to it crops the right and
            // bottom edges and disables DWM's invisible resize borders on Windows 10.
            if (IsSizable || _dwmFramed || WindowState == FormWindowState.Maximized || ClientSize.Width < 2 || ClientSize.Height < 2)
            {
                if (old != null)
                {
                    Region = null;
                    old.Dispose();
                }
                return;
            }

            using (var path = OCStyle.RoundedPath(ClientRectangle, 8))
                Region = new Region(path);
            old?.Dispose();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                if (!DesignMode && !ThemeNative.SupportsWindowCorners)
                {
                    // On Windows 10 a custom region can expose the classic caption over
                    // our title bar. Keep the sizing frame and system menu, but no caption.
                    const int WS_EX_DLGMODALFRAME = 0x00000001, WS_EX_CONTEXTHELP = 0x00000400;
                    cp.Style &= ~WS_CAPTION;
                    cp.ExStyle &= ~(WS_EX_DLGMODALFRAME | WS_EX_CONTEXTHELP);
                }
                else if (!DesignMode && (cp.Style & WS_THICKFRAME) == 0)
                {
                    // Non-sizable dialogs strip WS_CAPTION while keeping WS_BORDER so DWM draws the 1px rounded border.
                    // Sizable windows keep WS_CAPTION so Windows 11 DWM handles Aero Snap, Snap Layouts, maximized
                    // work-area bounds, and automatic square-when-snapped corners natively.
                    cp.Style = (cp.Style & ~WS_CAPTION) | WS_BORDER;
                }
                return cp;
            }
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_GETMINMAXINFO = 0x0024;
            if (m.Msg == WM_GETMINMAXINFO && m.LParam != IntPtr.Zero && !DesignMode &&
                !ThemeNative.SupportsWindowCorners && TopLevel && IsSizable && MaximizedBounds.IsEmpty)
            {
                // Without WS_CAPTION Windows 10 can maximise across the taskbar.
                // Preserve WinForms' tracking limits and adjust only the maximised frame.
                base.WndProc(ref m);
                Screen screen = Screen.FromHandle(m.HWnd);
                Rectangle frame = screen.WorkingArea;
                frame.Offset(-screen.Bounds.X, -screen.Bounds.Y);
                frame.Inflate(GetSizingInset());

                // MINMAXINFO.ptMaxSize and ptMaxPosition (relative to the monitor).
                Marshal.WriteInt32(m.LParam, 8, frame.Width);
                Marshal.WriteInt32(m.LParam, 12, frame.Height);
                Marshal.WriteInt32(m.LParam, 16, frame.X);
                Marshal.WriteInt32(m.LParam, 20, frame.Y);
                m.Result = IntPtr.Zero;
                return;
            }

            if (m.Msg == WM_NCCALCSIZE && !DesignMode)
            {
                if (IsSizable)
                {
                    if (m.LParam != IntPtr.Zero)
                    {
                        // Let DefWindowProc compute the native left/right/bottom DWM sizing frame and keep
                        // DWMWA_EXTENDED_FRAME_BOUNDS aligned for Aero Snap; only reclaim the top caption.
                        int origTop = Marshal.ReadInt32(m.LParam, 4);
                        base.WndProc(ref m);
                        int topInset = ThemeNative.IsZoomed(Handle) ? GetSizingInset().Height : 0;
                        Marshal.WriteInt32(m.LParam, 4, origTop + topInset);
                        return;
                    }
                }
                else if (WindowState == FormWindowState.Normal)
                {
                    m.Result = IntPtr.Zero;
                    return;
                }
            }

            if (m.Msg == WM_NCACTIVATE && !DesignMode)
            {
                // Passing lParam = -1 updates activation state without letting DefWindowProc paint a classic GDI caption/border.
                m.LParam = new IntPtr(-1);
                base.WndProc(ref m);
                return;
            }

            base.WndProc(ref m);
            if (m.Msg != WM_NCHITTEST || _bar == null || DesignMode) return;
            if (m.Result != (IntPtr)HTCLIENT) return;

            Point p = PointToClient(new Point(unchecked((int)m.LParam.ToInt64())));
            if (IsSizable && !ThemeNative.IsZoomed(Handle) && p.Y < 5)
            {
                m.Result = (IntPtr)(p.X < 8 ? HTTOPLEFT : p.X >= ClientSize.Width - 8 ? HTTOPRIGHT : HTTOP);
                return;
            }
            if (_bar.Bounds.Contains(p))
                m.Result = (IntPtr)(p.X < _bar.Left + _bar.ButtonStart ? HTCAPTION : HTCLIENT);
        }
    }
}
