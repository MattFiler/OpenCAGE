namespace AlienPAK
{
    partial class SkeletonPicker
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this._titleBar = new OpenCAGE.Theming.OCTitleBar();
            this.searchBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.skeletonListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.statusLabel = new System.Windows.Forms.Label();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.searchPanel = new System.Windows.Forms.Panel();
            this.searchLabel = new System.Windows.Forms.Label();
            this.skeletonList = new System.Windows.Forms.ListView();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.okBtn = new OpenCAGE.Theming.OCButton();
            this.noneBtn = new OpenCAGE.Theming.OCButton();
            this.cancelBtn = new OpenCAGE.Theming.OCButton();
            this.searchPanel.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.searchBoxFrame.SuspendLayout();
            this.skeletonListFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // statusLabel
            //
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.statusLabel.Location = new System.Drawing.Point(0, 0);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.statusLabel.Size = new System.Drawing.Size(520, 52);
            this.statusLabel.TabIndex = 0;
            this.statusLabel.Text = "Scoring skeletons against this model...";
            //
            // searchPanel
            //
            // searchBoxFrame
            this.searchBoxFrame.Name = "searchBoxFrame";
            this.searchBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right))));
            this.searchBoxFrame.Location = new System.Drawing.Point(56, 3);
            this.searchBoxFrame.Size = new System.Drawing.Size(456, 20);
            this.searchBoxFrame.TabIndex = 1;
            this.searchBox.Size = new System.Drawing.Size(456, 20);
            this.searchBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.searchBoxFrame.Controls.Add(this.searchBox);
            this.searchPanel.Controls.Add(this.searchBoxFrame);
            this.searchPanel.Controls.Add(this.searchLabel);
            this.searchPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.searchPanel.Location = new System.Drawing.Point(0, 52);
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.Padding = new System.Windows.Forms.Padding(8, 0, 8, 6);
            this.searchPanel.Size = new System.Drawing.Size(520, 30);
            this.searchPanel.TabIndex = 1;
            //
            // searchLabel
            //
            this.searchLabel.AutoSize = true;
            this.searchLabel.Location = new System.Drawing.Point(8, 6);
            this.searchLabel.Name = "searchLabel";
            this.searchLabel.Size = new System.Drawing.Size(41, 13);
            this.searchLabel.TabIndex = 0;
            this.searchLabel.Text = "Search:";
            //
            // searchBox
            //
            this.searchBox.Name = "searchBox";
            //
            // skeletonList
            //
            this.skeletonList.FullRowSelect = true;
            this.skeletonList.HideSelection = false;
            this.skeletonList.MultiSelect = false;
            this.skeletonList.Name = "skeletonList";
            this.skeletonList.UseCompatibleStateImageBehavior = false;
            this.skeletonList.View = System.Windows.Forms.View.Details;
            //
            // panelButtons
            //
            this.panelButtons.Controls.Add(this.okBtn);
            this.panelButtons.Controls.Add(this.noneBtn);
            this.panelButtons.Controls.Add(this.cancelBtn);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 398);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(520, 42);
            this.panelButtons.TabIndex = 3;
            //
            // okBtn
            //
            this.okBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.okBtn.Location = new System.Drawing.Point(348, 8);
            this.okBtn.Name = "okBtn";
            this.okBtn.Size = new System.Drawing.Size(80, 25);
            this.okBtn.TabIndex = 0;
            this.okBtn.Text = "Export";
            this.okBtn.UseVisualStyleBackColor = true;
            //
            // noneBtn
            //
            this.noneBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.noneBtn.Location = new System.Drawing.Point(8, 8);
            this.noneBtn.Name = "noneBtn";
            this.noneBtn.Size = new System.Drawing.Size(130, 25);
            this.noneBtn.TabIndex = 1;
            this.noneBtn.Text = "Export without one";
            this.noneBtn.UseVisualStyleBackColor = true;
            //
            // cancelBtn
            //
            this.cancelBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelBtn.Location = new System.Drawing.Point(434, 8);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Size = new System.Drawing.Size(80, 25);
            this.cancelBtn.TabIndex = 2;
            this.cancelBtn.Text = "Cancel";
            this.cancelBtn.UseVisualStyleBackColor = true;
            //
            // SkeletonPicker
            //
            this.AcceptButton = this.okBtn;
            this.CancelButton = this.cancelBtn;
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(520, 36);
            this._titleBar.TabStop = false;
            this.ClientSize = new System.Drawing.Size(520, 476);
            // skeletonListFrame
            this.skeletonListFrame.Name = "skeletonListFrame";
            this.skeletonListFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.skeletonListFrame.Location = new System.Drawing.Point(0, 82);
            this.skeletonListFrame.Size = new System.Drawing.Size(520, 316);
            this.skeletonListFrame.TabIndex = 2;
            this.skeletonListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.skeletonList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.skeletonList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.skeletonListFrame.Controls.Add(this.skeletonList);
            this.Controls.Add(this.skeletonListFrame);
            this.Controls.Add(this.searchPanel);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this._titleBar);
            this.MinimizeBox = false;
            this.MaximizeBox = false;
            this.Name = "SkeletonPicker";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Choose a skeleton";
            this.searchPanel.ResumeLayout(false);
            this.searchPanel.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.searchBoxFrame.ResumeLayout(false);
            this.searchBoxFrame.PerformLayout();
            this.skeletonListFrame.ResumeLayout(false);
            this.skeletonListFrame.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame searchBoxFrame;
        private OpenCAGE.Theming.OCInputFrame skeletonListFrame;

        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Panel searchPanel;
        private System.Windows.Forms.Label searchLabel;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.ListView skeletonList;
        private System.Windows.Forms.Panel panelButtons;
        private OpenCAGE.Theming.OCButton okBtn;
        private OpenCAGE.Theming.OCButton noneBtn;
        private OpenCAGE.Theming.OCButton cancelBtn;
    }
}
