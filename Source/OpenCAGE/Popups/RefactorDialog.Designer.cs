namespace OpenCAGE
{
    partial class RefactorDialog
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
            this.nameInputFrame = new OpenCAGE.Theming.OCInputFrame();
            this.issuesTextFrame = new OpenCAGE.Theming.OCInputFrame();
            this.headerLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameInput = new System.Windows.Forms.TextBox();
            this.issuesLabel = new System.Windows.Forms.Label();
            this.issuesText = new System.Windows.Forms.TextBox();
            this.okButton = new OpenCAGE.Theming.OCButton();
            this.cancelButton = new OpenCAGE.Theming.OCButton();
            this.nameInputFrame.SuspendLayout();
            this.issuesTextFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // headerLabel
            // 
            this.headerLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.headerLabel.Location = new System.Drawing.Point(12, 48);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(576, 42);
            this.headerLabel.TabIndex = 0;
            this.headerLabel.Text = "What will happen";
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(12, 100);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(87, 13);
            this.nameLabel.TabIndex = 1;
            this.nameLabel.Text = "Composite Name";
            // 
            // nameInput
            // 
            this.nameInput.Name = "nameInput";
            // 
            // issuesLabel
            // 
            this.issuesLabel.AutoSize = true;
            this.issuesLabel.Location = new System.Drawing.Point(12, 130);
            this.issuesLabel.Name = "issuesLabel";
            this.issuesLabel.Size = new System.Drawing.Size(107, 13);
            this.issuesLabel.TabIndex = 3;
            this.issuesLabel.Text = "Before you go ahead";
            // 
            // issuesText
            // 
            this.issuesText.Multiline = true;
            this.issuesText.Name = "issuesText";
            this.issuesText.ReadOnly = true;
            this.issuesText.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.issuesText.TabStop = false;
            // 
            // okButton
            // 
            this.okButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.okButton.Location = new System.Drawing.Point(406, 361);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(88, 23);
            this.okButton.TabIndex = 5;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.okButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelButton.Location = new System.Drawing.Point(500, 361);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(88, 23);
            this.cancelButton.TabIndex = 6;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // RefactorDialog
            // 
            this.AcceptButton = this.okButton;
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(600, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(600, 396);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.okButton);
            // issuesTextFrame
            this.issuesTextFrame.Name = "issuesTextFrame";
            this.issuesTextFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.issuesTextFrame.Location = new System.Drawing.Point(12, 148);
            this.issuesTextFrame.Size = new System.Drawing.Size(576, 202);
            this.issuesTextFrame.TabIndex = 4;
            this.issuesTextFrame.Padding = new System.Windows.Forms.Padding(5);
            this.issuesText.Dock = System.Windows.Forms.DockStyle.Fill;
            this.issuesText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.issuesTextFrame.Controls.Add(this.issuesText);
            this.Controls.Add(this.issuesTextFrame);
            this.Controls.Add(this.issuesLabel);
            // nameInputFrame
            this.nameInputFrame.Name = "nameInputFrame";
            this.nameInputFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nameInputFrame.Location = new System.Drawing.Point(110, 95);
            this.nameInputFrame.Size = new System.Drawing.Size(478, 24);
            this.nameInputFrame.TabIndex = 2;
            this.nameInput.Size = new System.Drawing.Size(478, 20);
            this.nameInput.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.nameInputFrame.Controls.Add(this.nameInput);
            this.Controls.Add(this.nameInputFrame);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.headerLabel);
            this.Controls.Add(this._titleBar);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(460, 285);
            this.Name = "RefactorDialog";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Refactor";
            this.nameInputFrame.ResumeLayout(false);
            this.nameInputFrame.PerformLayout();
            this.issuesTextFrame.ResumeLayout(false);
            this.issuesTextFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame nameInputFrame;
        private OpenCAGE.Theming.OCInputFrame issuesTextFrame;

        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameInput;
        private System.Windows.Forms.Label issuesLabel;
        private System.Windows.Forms.TextBox issuesText;
        private OpenCAGE.Theming.OCButton okButton;
        private OpenCAGE.Theming.OCButton cancelButton;
    }
}
