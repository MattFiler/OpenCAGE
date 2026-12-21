namespace OpenCAGE
{
    partial class ProgressUI
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this._animation = new System.Windows.Forms.Timer(this.components);
            this._titleBar = new OpenCAGE.Theming.OCTitleBar();
            this.progressBar1 = new OpenCAGE.Theming.OCProgressBar();
            this.SuspendLayout();
            this._animation.Interval = 33;
            this._animation.Tick += new System.EventHandler(this.Animate);
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(800, 36);
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(16, 52);
            this.progressBar1.Name = "progressBar1";
            this.progressBar1.Size = new System.Drawing.Size(768, 24);
            this.progressBar1.TabIndex = 0;
            // 
            // ProgressUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 92);
            this.ControlBox = false;
            this.Controls.Add(this.progressBar1);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProgressUI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);

        }

        #endregion

        private OpenCAGE.Theming.OCProgressBar progressBar1;
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private System.Windows.Forms.Timer _animation;
    }
}
