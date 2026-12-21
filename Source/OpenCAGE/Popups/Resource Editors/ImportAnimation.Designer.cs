namespace OpenCAGE
{
    partial class ImportAnimation
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this._titleBar = new OpenCAGE.Theming.OCTitleBar();
            this.nameBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.pathBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.rigBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.rootBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.rateBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.summaryBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.fromLabel = new System.Windows.Forms.Label();
            this.fileLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.pathLabel = new System.Windows.Forms.Label();
            this.pathBox = new System.Windows.Forms.TextBox();
            this.rigLabel = new System.Windows.Forms.Label();
            this.rigBox = new OpenCAGE.Theming.OCComboBox();
            this.rootLabel = new System.Windows.Forms.Label();
            this.rootBox = new OpenCAGE.Theming.OCComboBox();
            this.rateLabel = new System.Windows.Forms.Label();
            this.rateBox = new OpenCAGE.Theming.OCComboBox();
            this.additiveCheck = new OpenCAGE.Theming.OCCheckBox();
            this.summaryBox = new System.Windows.Forms.TextBox();
            this.previewBtn = new OpenCAGE.Theming.OCButton();
            this.importBtn = new OpenCAGE.Theming.OCButton();
            this.cancelBtn = new OpenCAGE.Theming.OCButton();
            this.nameBoxFrame.SuspendLayout();
            this.pathBoxFrame.SuspendLayout();
            this.rigBoxFrame.SuspendLayout();
            this.rootBoxFrame.SuspendLayout();
            this.rateBoxFrame.SuspendLayout();
            this.summaryBoxFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // fromLabel
            //
            this.fromLabel.AutoSize = true;
            this.fromLabel.Location = new System.Drawing.Point(12, 51);
            this.fromLabel.Name = "fromLabel";
            this.fromLabel.Size = new System.Drawing.Size(30, 13);
            this.fromLabel.Text = "From";
            //
            // fileLabel
            //
            this.fileLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.fileLabel.AutoEllipsis = true;
            this.fileLabel.Location = new System.Drawing.Point(120, 51);
            this.fileLabel.Name = "fileLabel";
            this.fileLabel.Size = new System.Drawing.Size(432, 15);
            this.fileLabel.Text = "-";
            //
            // nameLabel
            //
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(12, 82);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(75, 13);
            this.nameLabel.Text = "Play it by";
            //
            // nameBox
            //
            this.nameBox.Name = "nameBox";
            //
            // pathLabel
            //
            this.pathLabel.AutoSize = true;
            this.pathLabel.Location = new System.Drawing.Point(12, 111);
            this.pathLabel.Name = "pathLabel";
            this.pathLabel.Size = new System.Drawing.Size(56, 13);
            this.pathLabel.Text = "Stored as";
            //
            // pathBox
            //
            this.pathBox.Name = "pathBox";
            //
            // rigLabel
            //
            this.rigLabel.AutoSize = true;
            this.rigLabel.Location = new System.Drawing.Point(12, 142);
            this.rigLabel.Name = "rigLabel";
            this.rigLabel.Size = new System.Drawing.Size(24, 13);
            this.rigLabel.Text = "Rig";
            //
            // rigBox
            //
            this.rigBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.rigBox.Name = "rigBox";
            //
            // rootLabel
            //
            this.rootLabel.AutoSize = true;
            this.rootLabel.Location = new System.Drawing.Point(12, 173);
            this.rootLabel.Name = "rootLabel";
            this.rootLabel.Size = new System.Drawing.Size(57, 13);
            this.rootLabel.Text = "Root bone";
            //
            // rootBox
            //
            this.rootBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.rootBox.Name = "rootBox";
            //
            // rateLabel
            //
            this.rateLabel.AutoSize = true;
            this.rateLabel.Location = new System.Drawing.Point(12, 204);
            this.rateLabel.Name = "rateLabel";
            this.rateLabel.Size = new System.Drawing.Size(60, 13);
            this.rateLabel.Text = "Frame rate";
            //
            // rateBox
            //
            this.rateBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.rateBox.Name = "rateBox";
            //
            // additiveCheck
            //
            this.additiveCheck.AutoSize = true;
            this.additiveCheck.Location = new System.Drawing.Point(340, 202);
            this.additiveCheck.Name = "additiveCheck";
            this.additiveCheck.Size = new System.Drawing.Size(180, 17);
            this.additiveCheck.TabIndex = 5;
            this.additiveCheck.Text = "Layer over what is already playing";
            this.additiveCheck.UseVisualStyleBackColor = true;
            //
            // summaryBox
            //
            this.summaryBox.Multiline = true;
            this.summaryBox.Name = "summaryBox";
            this.summaryBox.ReadOnly = true;
            this.summaryBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.summaryBox.TabStop = false;
            //
            // previewBtn
            //
            this.previewBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.previewBtn.Location = new System.Drawing.Point(15, 442);
            this.previewBtn.Name = "previewBtn";
            this.previewBtn.Size = new System.Drawing.Size(130, 28);
            this.previewBtn.TabIndex = 7;
            this.previewBtn.Text = "Preview...";
            this.previewBtn.UseVisualStyleBackColor = true;
            //
            // importBtn
            //
            this.importBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.importBtn.Location = new System.Drawing.Point(422, 442);
            this.importBtn.Name = "importBtn";
            this.importBtn.Size = new System.Drawing.Size(130, 28);
            this.importBtn.TabIndex = 9;
            this.importBtn.Text = "Import";
            this.importBtn.UseVisualStyleBackColor = true;
            //
            // cancelBtn
            //
            this.cancelBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelBtn.Location = new System.Drawing.Point(312, 442);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Size = new System.Drawing.Size(100, 28);
            this.cancelBtn.TabIndex = 8;
            this.cancelBtn.Text = "Cancel";
            this.cancelBtn.UseVisualStyleBackColor = true;
            //
            // ImportAnimation
            //
            this.AcceptButton = this.importBtn;
            this.CancelButton = this.cancelBtn;
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(567, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(567, 483);
            this.Controls.Add(this.fromLabel);
            this.Controls.Add(this.fileLabel);
            this.Controls.Add(this.nameLabel);
            // nameBoxFrame
            this.nameBoxFrame.Name = "nameBoxFrame";
            this.nameBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.nameBoxFrame.Location = new System.Drawing.Point(120, 77);
            this.nameBoxFrame.Size = new System.Drawing.Size(432, 24);
            this.nameBoxFrame.TabIndex = 0;
            this.nameBox.Size = new System.Drawing.Size(432, 20);
            this.nameBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.nameBoxFrame.Controls.Add(this.nameBox);
            this.Controls.Add(this.nameBoxFrame);
            this.Controls.Add(this.pathLabel);
            // pathBoxFrame
            this.pathBoxFrame.Name = "pathBoxFrame";
            this.pathBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.pathBoxFrame.Location = new System.Drawing.Point(120, 106);
            this.pathBoxFrame.Size = new System.Drawing.Size(432, 24);
            this.pathBoxFrame.TabIndex = 1;
            this.pathBox.Size = new System.Drawing.Size(432, 20);
            this.pathBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.pathBoxFrame.Controls.Add(this.pathBox);
            this.Controls.Add(this.pathBoxFrame);
            this.Controls.Add(this.rigLabel);
            // rigBoxFrame
            this.rigBoxFrame.Name = "rigBoxFrame";
            this.rigBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.rigBoxFrame.Location = new System.Drawing.Point(120, 136);
            this.rigBoxFrame.Size = new System.Drawing.Size(432, 25);
            this.rigBoxFrame.TabIndex = 2;
            this.rigBox.Size = new System.Drawing.Size(432, 21);
            this.rigBoxFrame.Controls.Add(this.rigBox);
            this.Controls.Add(this.rigBoxFrame);
            this.Controls.Add(this.rootLabel);
            // rootBoxFrame
            this.rootBoxFrame.Name = "rootBoxFrame";
            this.rootBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.rootBoxFrame.Location = new System.Drawing.Point(120, 167);
            this.rootBoxFrame.Size = new System.Drawing.Size(432, 25);
            this.rootBoxFrame.TabIndex = 3;
            this.rootBox.Size = new System.Drawing.Size(432, 21);
            this.rootBoxFrame.Controls.Add(this.rootBox);
            this.Controls.Add(this.rootBoxFrame);
            this.Controls.Add(this.rateLabel);
            // rateBoxFrame
            this.rateBoxFrame.Name = "rateBoxFrame";
            this.rateBoxFrame.Location = new System.Drawing.Point(120, 198);
            this.rateBoxFrame.Size = new System.Drawing.Size(200, 25);
            this.rateBoxFrame.TabIndex = 4;
            this.rateBox.Size = new System.Drawing.Size(200, 21);
            this.rateBoxFrame.Controls.Add(this.rateBox);
            this.Controls.Add(this.rateBoxFrame);
            this.Controls.Add(this.additiveCheck);
            // summaryBoxFrame
            this.summaryBoxFrame.Name = "summaryBoxFrame";
            this.summaryBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.summaryBoxFrame.Location = new System.Drawing.Point(15, 260);
            this.summaryBoxFrame.Size = new System.Drawing.Size(537, 170);
            this.summaryBoxFrame.TabIndex = 6;
            this.summaryBoxFrame.Padding = new System.Windows.Forms.Padding(5);
            this.summaryBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.summaryBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.summaryBoxFrame.Controls.Add(this.summaryBox);
            this.Controls.Add(this.summaryBoxFrame);
            this.Controls.Add(this.previewBtn);
            this.Controls.Add(this.cancelBtn);
            this.Controls.Add(this.importBtn);
            this.Controls.Add(this._titleBar);
            this.MinimumSize = new System.Drawing.Size(500, 405);
            this.Name = "ImportAnimation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Import animation";
            this.nameBoxFrame.ResumeLayout(false);
            this.nameBoxFrame.PerformLayout();
            this.pathBoxFrame.ResumeLayout(false);
            this.pathBoxFrame.PerformLayout();
            this.rigBoxFrame.ResumeLayout(false);
            this.rigBoxFrame.PerformLayout();
            this.rootBoxFrame.ResumeLayout(false);
            this.rootBoxFrame.PerformLayout();
            this.rateBoxFrame.ResumeLayout(false);
            this.rateBoxFrame.PerformLayout();
            this.summaryBoxFrame.ResumeLayout(false);
            this.summaryBoxFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label fromLabel;
        private System.Windows.Forms.Label fileLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.Label pathLabel;
        private System.Windows.Forms.TextBox pathBox;
        private System.Windows.Forms.Label rigLabel;
        private OpenCAGE.Theming.OCComboBox rigBox;
        private System.Windows.Forms.Label rootLabel;
        private OpenCAGE.Theming.OCComboBox rootBox;
        private System.Windows.Forms.Label rateLabel;
        private OpenCAGE.Theming.OCComboBox rateBox;
        private OpenCAGE.Theming.OCCheckBox additiveCheck;
        private System.Windows.Forms.TextBox summaryBox;
        private OpenCAGE.Theming.OCButton previewBtn;
        private OpenCAGE.Theming.OCButton importBtn;
        private OpenCAGE.Theming.OCButton cancelBtn;
            private OpenCAGE.Theming.OCInputFrame nameBoxFrame;
        private OpenCAGE.Theming.OCInputFrame pathBoxFrame;
        private OpenCAGE.Theming.OCInputFrame rigBoxFrame;
        private OpenCAGE.Theming.OCInputFrame rootBoxFrame;
        private OpenCAGE.Theming.OCInputFrame rateBoxFrame;
        private OpenCAGE.Theming.OCInputFrame summaryBoxFrame;
        private OpenCAGE.Theming.OCTitleBar _titleBar;
}
}
