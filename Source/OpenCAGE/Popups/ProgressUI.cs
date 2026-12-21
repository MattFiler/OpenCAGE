using CathodeLib;
using OpenCAGE.Popups;
using OpenCAGE.Theming;
using Microsoft.WindowsAPICodePack.Taskbar;
using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace OpenCAGE
{
    public partial class ProgressUI : OCGalleryWindow
    {
        private int _counter = 0;
        private Level _level;
        private bool _instancingMarquee;

        public ProgressUI() : base()
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            ThemeManager.ApplyCurrent(this);
            BackColor = OCStyle.Canvas;

            progressBar1.Maximum = 100;
            progressBar1.Refresh();

            FormClosing += ProgressUI_FormClosing;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // The branded caption is inside the client area. Remove WinForms' native frame allowance.
            var size = new Size(progressBar1.Right + progressBar1.Left, progressBar1.Bottom + progressBar1.Left);
            SetBounds(Left + (Width - size.Width) / 2, Top + (Height - size.Height) / 2, size.Width, size.Height);
        }

        /* Never the active window: it reports, it is not worked in. Closing an active window gives
           focus back to the window that had it - the embedded viewer, after a click in the viewport -
           and giving the viewer focus means waiting on its thread, which after an import or a reload
           is busy for seconds. A window that never took focus has nothing to give back. */
        protected override bool ShowWithoutActivation => true;
        protected override bool ActivateOnShown => false;

        /// <summary>Questions the user has open (MCP.McpDialogs.AskUser, UI thread): on top, this window would cover them.</summary>
        public static int QuestionsOpen;

        /// <summary>
        /// Put the window back on top without making it the active window. BringToFront on a top-level
        /// window activates it, which is what this window must never be (see above). While the user is
        /// being asked something, it goes to the back instead, until the next call after the answer.
        /// </summary>
        public void KeepOnTop()
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
                return;
            SetWindowPos(Handle, QuestionsOpen > 0 ? HWND_BOTTOM : HWND_TOPMOST, 0, 0, 0, 0, SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE);
        }

        private static readonly IntPtr HWND_TOPMOST = new IntPtr(-1), HWND_BOTTOM = new IntPtr(1);
        private const uint SWP_NOSIZE = 0x0001, SWP_NOMOVE = 0x0002, SWP_NOACTIVATE = 0x0010;
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint flags);

        private void ProgressUI_FormClosing(object sender, FormClosingEventArgs e)
        {
            SetEditorTaskbarProgress(TaskbarProgressBarState.NoProgress);

            FormClosing -= ProgressUI_FormClosing;

            _animation.Stop();
            _instancingMarquee = false;

            if (_level != null)
            {
                _level.OnLoadTick -= UpdateProgressBar;
                _level.OnSaveTick -= UpdateProgressBar;
                _level = null;
            }
        }

        private void SetEditorTaskbarProgress(TaskbarProgressBarState state)
        {
            try
            {
                Form editor = Singleton.Editor;
                if (editor == null || editor.IsDisposed || editor.Disposing || !editor.IsHandleCreated)
                    return;

                TaskbarManager.Instance.SetProgressState(state, editor.Handle);
            }
            catch (ObjectDisposedException) { }
        }

        public void ShowLevelLoading(Level level) => ShowLevel(level, true);
        public void ShowLevelSaving(Level level, bool withInstancing = false) => ShowLevel(level, false, withInstancing);

        private void ShowLevel(Level level, bool loading, bool withInstancing = false)
        {
            _level = level;
            _counter = 0;
            _instancingMarquee = !loading && withInstancing;

            if (_level == null)
            {
                Close();
                return;
            }

            SetEditorTaskbarProgress(TaskbarProgressBarState.Indeterminate);

            if (_instancingMarquee)
            {
                Text = "Instancing " + level.Name + "...";
                SetMarquee(true);
            }
            else
            {
                Text = (loading ? "Loading " : "Saving ") + level.Name + "...";
                SetMarquee(false);
                progressBar1.Value = 0;
            }
            progressBar1.Refresh();

            if (loading)
                _level.OnLoadTick += UpdateProgressBar;
            else
                _level.OnSaveTick += UpdateProgressBar;

            PresentOnTop();
        }

        public void ShowTransferring(string titlebar)
        {
            Text = titlebar;

            TaskbarManager.Instance.SetProgressState(TaskbarProgressBarState.Indeterminate, Handle);

            SetMarquee(true);
            progressBar1.Refresh();

            PresentOnTop();
        }

        public void ShowViewerPopulating(string displayLabel)
        {
            if (_level != null)
            {
                _level.OnLoadTick -= UpdateProgressBar;
                _level.OnSaveTick -= UpdateProgressBar;
                _level = null;
            }

            string label = string.IsNullOrWhiteSpace(displayLabel) ? "level" : displayLabel;
            Text = "Populating " + label + " in viewport...";

            SetEditorTaskbarProgress(TaskbarProgressBarState.Indeterminate);

            SetMarquee(true);
            progressBar1.Refresh();

            PresentOnTop();
        }

        private string _countedTitle;
        private int _countedTotal = 1;
        private int _countedDone = -1;

        /// <summary>
        /// A bar for a job counted in items, like an Export All, which <see cref="SetCount"/> moves along
        /// as they are done.
        /// </summary>
        public void ShowCounted(string titlebar, int total)
        {
            _countedTitle = titlebar;
            _countedTotal = Math.Max(1, total);
            _countedDone = -1;

            SetMarquee(false);
            SetCount(0);

            PresentOnTop();
        }

        /// <summary>How many of the items given to <see cref="ShowCounted"/> are done. UI thread only.</summary>
        public void SetCount(int done)
        {
            if (IsDisposed || Disposing)
                return;

            done = Math.Max(0, Math.Min(done, _countedTotal));
            if (done == _countedDone)
                return;
            _countedDone = done;

            Text = _countedTitle + ": " + done.ToString("N0") + " of " + _countedTotal.ToString("N0");
            DrawValue((int)((long)done * progressBar1.Maximum / _countedTotal));
            SetEditorTaskbarValue(done, _countedTotal);
        }

        private string _stagedTitle;
        private int _stagedValue = -1;

        /// <summary>
        /// A bar for a job done on the UI thread (writing ANIMATION.PAK, say), which <see cref="SetProgress"/> moves along.
        /// Shown over <paramref name="near"/>, the window doing the job (the editor when null), and painted straight away:
        /// the UI thread is busy with the job until it's done, so nothing else paints it.
        /// </summary>
        public void ShowStaged(string titlebar, Form near = null)
        {
            _stagedTitle = titlebar;
            _stagedValue = -1;
            Text = titlebar;

            SetMarquee(false);
            progressBar1.Value = 0;

            PresentOnTop(near);
            SetProgress(0);
            Refresh();
        }

        /// <summary>How far through the job it is (0 to 1), and what it's doing now (null keeps what it said). UI thread only.</summary>
        public void SetProgress(double fraction, string titlebar = null)
        {
            if (IsDisposed || Disposing)
                return;

            if (titlebar != null && titlebar != _stagedTitle)
            {
                _stagedTitle = titlebar;
                Text = titlebar;
            }
            int value = (int)Math.Round(Math.Max(0.0, Math.Min(1.0, fraction)) * progressBar1.Maximum);
            if (value == _stagedValue)
                return;
            _stagedValue = value;
            DrawValue(value);
            SetEditorTaskbarValue(value, progressBar1.Maximum);
        }

        private void SetMarquee(bool running)
        {
            _animation.Enabled = running;
            progressBar1.Style = running ? ProgressBarStyle.Marquee : ProgressBarStyle.Continuous;
        }

        private void Animate(object sender, EventArgs e) => progressBar1.Invalidate();

        private void DrawValue(int value)
        {
            progressBar1.Value = value;
            progressBar1.Refresh();
        }

        private void SetEditorTaskbarValue(int done, int total)
        {
            try
            {
                Form editor = Singleton.Editor;
                if (editor != null && !editor.IsDisposed && !editor.Disposing && editor.IsHandleCreated)
                    TaskbarManager.Instance.SetProgressValue(done, total, editor.Handle);
            }
            catch (ObjectDisposedException) { }
        }

        private void PresentOnTop(Form near = null)
        {
            if (IsDisposed || Disposing)
                return;

            //Over the window holding the one doing the job (a docked window's bounds are in its holder's terms)
            Form holder = near?.TopLevelControl as Form;
            Form editor = holder != null && !holder.IsDisposed && holder.Visible ? holder : Singleton.Editor;
            if (editor != null && !editor.IsDisposed)
            {
                StartPosition = FormStartPosition.Manual;
                Rectangle bounds = editor.Bounds;
                Location = new Point(
                    bounds.Left + Math.Max(0, (bounds.Width - Width) / 2),
                    bounds.Top + Math.Max(0, (bounds.Height - Height) / 2));
            }
            else
            {
                StartPosition = FormStartPosition.CenterScreen;
            }

            /* Not Form.TopMost: WinForms re-applies that inside CreateHandle with a SetWindowPos that
               activates the window, so the first Show would make this the active window after all.
               Shown without activation, then raised with SetWindowPos and SWP_NOACTIVATE. */
            ShowInTaskbar = false;
            Show();
            KeepOnTop();

            /* Paint it now. The caller usually goes straight on to blocking work on this thread, so the
               queued WM_PAINTs would not be handled until it finished - and an unpainted progress bar is
               its class's white background, which in dark mode sat there as a white bar the whole time. */
            Update();
        }

        public void DoRefresh()
        {
            progressBar1.Refresh();
        }

        private void UpdateProgressBar()
        {
            int currentCount = Interlocked.Increment(ref _counter);
            int progress = Math.Min(100, (currentCount * 100) / Level.NumberOfTicks);
            if (progressBar1.InvokeRequired)
            {
                if (!IsDisposed && !Disposing)
                    progressBar1.BeginInvoke(new Action(() => ApplySaveOrLoadProgress(progress)));
            }
            else
            {
                ApplySaveOrLoadProgress(progress);
            }
        }

        private void ApplySaveOrLoadProgress(int progress)
        {
            if (IsDisposed || Disposing || progressBar1 == null)
                return;

            if (_instancingMarquee)
            {
                _instancingMarquee = false;
                Text = "Saving " + _level.Name + "...";
                SetMarquee(false);
                progressBar1.Value = 0;
            }

            progressBar1.Value = progress;
            progressBar1.Refresh();
        }
    }
}
