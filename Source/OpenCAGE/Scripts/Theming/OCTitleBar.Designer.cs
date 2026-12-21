namespace OpenCAGE.Theming
{
    partial class OCTitleBar
    {
        private OCCaptionButton _help;
        private OCCaptionButton _minimize;
        private OCCaptionButton _maximize;
        private OCCaptionButton _close;

        private void InitializeComponent()
        {
            this._help = new OpenCAGE.Theming.OCCaptionButton();
            this._minimize = new OpenCAGE.Theming.OCCaptionButton();
            this._maximize = new OpenCAGE.Theming.OCCaptionButton();
            this._close = new OpenCAGE.Theming.OCCaptionButton();
            this.SuspendLayout();
            // Help
            this._help.AccessibleName = "Help";
            this._help.Dock = System.Windows.Forms.DockStyle.Right;
            this._help.Glyph = OpenCAGE.Theming.OCCaptionButton.Symbol.Help;
            this._help.Name = "_help";
            this._help.Size = new System.Drawing.Size(46, 36);
            this._help.TabStop = false;
            this._help.Visible = false;
            this._help.Click += new System.EventHandler(this.ShowHelp);
            // Minimize
            this._minimize.AccessibleName = "Minimize";
            this._minimize.Dock = System.Windows.Forms.DockStyle.Right;
            this._minimize.Glyph = OpenCAGE.Theming.OCCaptionButton.Symbol.Minimize;
            this._minimize.Name = "_minimize";
            this._minimize.Size = new System.Drawing.Size(46, 36);
            this._minimize.TabStop = false;
            this._minimize.Click += new System.EventHandler(this.Minimize);
            // Maximize
            this._maximize.AccessibleName = "Maximize";
            this._maximize.Dock = System.Windows.Forms.DockStyle.Right;
            this._maximize.Glyph = OpenCAGE.Theming.OCCaptionButton.Symbol.Maximize;
            this._maximize.Name = "_maximize";
            this._maximize.Size = new System.Drawing.Size(46, 36);
            this._maximize.TabStop = false;
            this._maximize.Click += new System.EventHandler(this.Maximize);
            // Close
            this._close.AccessibleName = "Close";
            this._close.Dock = System.Windows.Forms.DockStyle.Right;
            this._close.Glyph = OpenCAGE.Theming.OCCaptionButton.Symbol.Close;
            this._close.Name = "_close";
            this._close.Size = new System.Drawing.Size(46, 36);
            this._close.TabStop = false;
            this._close.Click += new System.EventHandler(this.CloseWindow);
            this.Controls.Add(this._help);
            this.Controls.Add(this._minimize);
            this.Controls.Add(this._maximize);
            this.Controls.Add(this._close);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Name = "OCTitleBar";
            this.Size = new System.Drawing.Size(836, 36);
            this.TabStop = false;
            this.ResumeLayout(false);
        }
    }
}
