namespace OpenCAGE
{
    partial class SelectComposite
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
            this.FileTreeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.searchBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectComposite));
            this.selectComp = new OpenCAGE.Theming.OCButton();
            this.FileTree = new System.Windows.Forms.TreeView();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.searchButton = new OpenCAGE.Theming.OCButton();
            this.clearSearchBtn = new OpenCAGE.Theming.OCButton();
            this.previewSplit = new System.Windows.Forms.SplitContainer();
            this.compositePreview = new OpenCAGE.Popups.UserControls.CompositePreviewPane();
            this.showPreview = new OpenCAGE.Theming.OCCheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.previewSplit)).BeginInit();
            this.previewSplit.Panel1.SuspendLayout();
            this.previewSplit.Panel2.SuspendLayout();
            this.previewSplit.SuspendLayout();
            this.FileTreeFrame.SuspendLayout();
            this.searchBoxFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // selectComp
            // 
            this.selectComp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.selectComp.Location = new System.Drawing.Point(577, 669);
            this.selectComp.Name = "selectComp";
            this.selectComp.Size = new System.Drawing.Size(171, 23);
            this.selectComp.TabIndex = 2;
            this.selectComp.Text = "Select Composite";
            this.selectComp.UseVisualStyleBackColor = true;
            this.selectComp.Click += new System.EventHandler(this.SelectEntity_Click);
            // 
            // FileTree
            // 
            this.FileTree.FullRowSelect = true;
            this.FileTree.HideSelection = false;
            this.FileTree.ImageIndex = 0;
            this.FileTree.Name = "FileTree";
            this.FileTree.SelectedImageIndex = 0;
            this.FileTree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.FileTree_AfterSelect);
            // 
            // searchBox
            // 
            this.searchBox.Name = "searchBox";
            this.searchBox.TextChanged += new System.EventHandler(this.searchBox_TextChanged);
            this.searchBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.searchBox_KeyDown);
            // 
            // searchButton
            // 
            this.searchButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.searchButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.searchButton.Location = new System.Drawing.Point(355, 0);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(70, 23);
            this.searchButton.TabIndex = 1;
            this.searchButton.Text = "Search";
            this.searchButton.UseVisualStyleBackColor = true;
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            // 
            // clearSearchBtn
            // 
            this.clearSearchBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.clearSearchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearSearchBtn.Image = ((System.Drawing.Image)(resources.GetObject("clearSearchBtn.Image")));
            this.clearSearchBtn.Location = new System.Drawing.Point(427, 0);
            this.clearSearchBtn.Name = "clearSearchBtn";
            this.clearSearchBtn.Padding = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.clearSearchBtn.Size = new System.Drawing.Size(23, 23);
            this.clearSearchBtn.TabIndex = 2;
            this.clearSearchBtn.UseVisualStyleBackColor = true;
            this.clearSearchBtn.Click += new System.EventHandler(this.clearSearchBtn_Click);
            // 
            // previewSplit
            // 
            this.previewSplit.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.previewSplit.Location = new System.Drawing.Point(12, 48);
            this.previewSplit.Name = "previewSplit";
            // 
            // previewSplit.Panel1
            // 
            // searchBoxFrame
            this.searchBoxFrame.Name = "searchBoxFrame";
            this.searchBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.searchBoxFrame.Location = new System.Drawing.Point(0, 1);
            this.searchBoxFrame.Size = new System.Drawing.Size(353, 20);
            this.searchBoxFrame.TabIndex = 0;
            this.searchBox.Size = new System.Drawing.Size(353, 20);
            this.searchBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.searchBoxFrame.Controls.Add(this.searchBox);
            this.previewSplit.Panel1.Controls.Add(this.searchBoxFrame);
            this.previewSplit.Panel1.Controls.Add(this.searchButton);
            this.previewSplit.Panel1.Controls.Add(this.clearSearchBtn);
            // FileTreeFrame
            this.FileTreeFrame.Name = "FileTreeFrame";
            this.FileTreeFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FileTreeFrame.Location = new System.Drawing.Point(0, 24);
            this.FileTreeFrame.Size = new System.Drawing.Size(450, 587);
            this.FileTreeFrame.TabIndex = 3;
            this.FileTreeFrame.Padding = new System.Windows.Forms.Padding(5);
            this.FileTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FileTree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.FileTreeFrame.Controls.Add(this.FileTree);
            this.previewSplit.Panel1.Controls.Add(this.FileTreeFrame);
            // 
            // previewSplit.Panel2
            // 
            this.previewSplit.Panel2.Controls.Add(this.compositePreview);
            this.previewSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.previewSplit.Size = new System.Drawing.Size(736, 611);
            this.previewSplit.SplitterWidth = 6;
            this.previewSplit.SplitterDistance = 450;
            this.previewSplit.Panel1MinSize = 200;
            this.previewSplit.Panel2MinSize = 146;
            this.previewSplit.TabIndex = 0;
            this.previewSplit.TabStop = false;
            // 
            // compositePreview
            // 
            this.compositePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.compositePreview.Location = new System.Drawing.Point(0, 0);
            this.compositePreview.Name = "compositePreview";
            this.compositePreview.Size = new System.Drawing.Size(280, 611);
            this.compositePreview.TabIndex = 0;
            // 
            // showPreview
            // 
            this.showPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.showPreview.AutoSize = true;
            this.showPreview.Checked = true;
            this.showPreview.CheckState = System.Windows.Forms.CheckState.Checked;
            this.showPreview.Location = new System.Drawing.Point(12, 672);
            this.showPreview.Name = "showPreview";
            this.showPreview.Size = new System.Drawing.Size(93, 17);
            this.showPreview.TabIndex = 1;
            this.showPreview.Text = "Show Preview";
            this.showPreview.UseVisualStyleBackColor = true;
            this.showPreview.CheckedChanged += new System.EventHandler(this.showPreview_CheckedChanged);
            // 
            // SelectComposite
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(760, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(760, 700);
            this.Controls.Add(this.previewSplit);
            this.Controls.Add(this.showPreview);
            this.Controls.Add(this.selectComp);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(528, 305);
            this.Name = "SelectComposite";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select Composite";
            this.previewSplit.Panel1.ResumeLayout(false);
            this.previewSplit.Panel1.PerformLayout();
            this.previewSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.previewSplit)).EndInit();
            this.previewSplit.ResumeLayout(false);
            this.FileTreeFrame.ResumeLayout(false);
            this.FileTreeFrame.PerformLayout();
            this.searchBoxFrame.ResumeLayout(false);
            this.searchBoxFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame FileTreeFrame;
        private OpenCAGE.Theming.OCInputFrame searchBoxFrame;
        private OpenCAGE.Theming.OCButton selectComp;
        private System.Windows.Forms.TreeView FileTree;
        private System.Windows.Forms.TextBox searchBox;
        private OpenCAGE.Theming.OCButton searchButton;
        private OpenCAGE.Theming.OCButton clearSearchBtn;
        private System.Windows.Forms.SplitContainer previewSplit;
        private OpenCAGE.Popups.UserControls.CompositePreviewPane compositePreview;
        private OpenCAGE.Theming.OCCheckBox showPreview;
    }
}
