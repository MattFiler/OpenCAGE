namespace OpenCAGE
{
    partial class CAGEAnimation_AddStringEvent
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
            this._titleBar = new OpenCAGE.Theming.OCTitleBar();
            this._eventNameFrame = new OpenCAGE.Theming.OCInputFrame();
            this._prompt = new System.Windows.Forms.Label();
            this._eventName = new System.Windows.Forms.TextBox();
            this._ok = new OpenCAGE.Theming.OCButton();
            this._cancel = new OpenCAGE.Theming.OCButton();
            this._eventNameFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // _prompt
            //
            this._prompt.AutoSize = true;
            this._prompt.Location = new System.Drawing.Point(12, 50);
            this._prompt.Name = "_prompt";
            this._prompt.Size = new System.Drawing.Size(93, 13);
            this._prompt.TabIndex = 0;
            this._prompt.Text = "Event name at 0s:";
            //
            // _eventName
            //
            this._eventName.Name = "_eventName";
            //
            // _ok
            //
            this._ok.Location = new System.Drawing.Point(248, 114);
            this._ok.Name = "_ok";
            this._ok.Size = new System.Drawing.Size(75, 26);
            this._ok.TabIndex = 2;
            this._ok.Text = "Add";
            this._ok.Click += new System.EventHandler(this.Ok_Click);
            //
            // _cancel
            //
            this._cancel.Location = new System.Drawing.Point(329, 114);
            this._cancel.Name = "_cancel";
            this._cancel.Size = new System.Drawing.Size(75, 26);
            this._cancel.TabIndex = 3;
            this._cancel.Text = "Cancel";
            this._cancel.Click += new System.EventHandler(this.Cancel_Click);
            //
            // CAGEAnimation_AddStringEvent
            //
            this.AcceptButton = this._ok;
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(420, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._cancel;
            this.ClientSize = new System.Drawing.Size(420, 156);
            this.Controls.Add(this._prompt);
            // _eventNameFrame
            this._eventNameFrame.Name = "_eventNameFrame";
            this._eventNameFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._eventNameFrame.Location = new System.Drawing.Point(12, 72);
            this._eventNameFrame.Size = new System.Drawing.Size(392, 24);
            this._eventNameFrame.TabIndex = 1;
            this._eventName.Size = new System.Drawing.Size(392, 20);
            this._eventName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._eventNameFrame.Controls.Add(this._eventName);
            this.Controls.Add(this._eventNameFrame);
            this.Controls.Add(this._ok);
            this.Controls.Add(this._cancel);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CAGEAnimation_AddStringEvent";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add String Event";
            this.Shown += new System.EventHandler(this.CAGEAnimation_AddStringEvent_Shown);
            this._eventNameFrame.ResumeLayout(false);
            this._eventNameFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame _eventNameFrame;

        private System.Windows.Forms.Label _prompt;
        private System.Windows.Forms.TextBox _eventName;
        private OpenCAGE.Theming.OCButton _ok;
        private OpenCAGE.Theming.OCButton _cancel;
    }
}