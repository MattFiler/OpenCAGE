namespace OpenCAGE
{
    partial class ImportComposites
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
            this.levelListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.filterBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.compositeTreeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.levelList = new OpenCAGE.Theming.OCListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.filterBox = new System.Windows.Forms.TextBox();
            this.searchButton = new OpenCAGE.Theming.OCButton();
            this.compositeTree = new System.Windows.Forms.TreeView();
            this.checkShown = new OpenCAGE.Theming.OCButton();
            this.uncheckShown = new OpenCAGE.Theming.OCButton();
            this.overwriteComposites = new OpenCAGE.Theming.OCCheckBox();
            this.overwriteAssets = new OpenCAGE.Theming.OCCheckBox();
            this.openAfterImport = new OpenCAGE.Theming.OCCheckBox();
            this.summaryLabel = new System.Windows.Forms.Label();
            this.importButton = new OpenCAGE.Theming.OCButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.previewLabel = new System.Windows.Forms.Label();
            this.compositePreview = new OpenCAGE.Popups.UserControls.CompositePreviewPane();
            this.levelListFrame.SuspendLayout();
            this.filterBoxFrame.SuspendLayout();
            this.compositeTreeFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Level:";
            //
            // levelList
            //
            this.levelList.FormattingEnabled = true;
            this.levelList.HorizontalScrollbar = true;
            this.levelList.IntegralHeight = false;
            this.levelList.Name = "levelList";
            this.levelList.SelectedIndexChanged += new System.EventHandler(this.levelList_SelectedIndexChanged);
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(244, 48);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 13);
            this.label2.TabIndex = 2;
            this.label2.Text = "Composites (filter):";
            //
            // filterBox
            //
            this.filterBox.Name = "filterBox";
            this.toolTip1.SetToolTip(this.filterBox, "Show only composites whose name contains this text: press Search (or Enter) to apply it, and empty the box to show them all again.");
            //
            // searchButton
            //
            this.searchButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.searchButton.Location = new System.Drawing.Point(634, 63);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(70, 23);
            this.searchButton.TabIndex = 4;
            this.searchButton.Text = "Search";
            this.toolTip1.SetToolTip(this.searchButton, "Show only the composites whose name contains the text in the box.");
            this.searchButton.UseVisualStyleBackColor = true;
            //
            // compositeTree
            //
            this.compositeTree.CheckBoxes = true;
            this.compositeTree.HideSelection = false;
            this.compositeTree.Name = "compositeTree";
            //
            // checkShown
            //
            this.checkShown.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.checkShown.Location = new System.Drawing.Point(247, 416);
            this.checkShown.Name = "checkShown";
            this.checkShown.Size = new System.Drawing.Size(120, 23);
            this.checkShown.TabIndex = 6;
            this.checkShown.Text = "Check all";
            this.toolTip1.SetToolTip(this.checkShown, "Tick every composite the tree is showing - after a search, just the matches.");
            this.checkShown.UseVisualStyleBackColor = true;
            this.checkShown.Click += new System.EventHandler(this.checkShown_Click);
            //
            // uncheckShown
            //
            this.uncheckShown.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.uncheckShown.Location = new System.Drawing.Point(373, 416);
            this.uncheckShown.Name = "uncheckShown";
            this.uncheckShown.Size = new System.Drawing.Size(120, 23);
            this.uncheckShown.TabIndex = 7;
            this.uncheckShown.Text = "Uncheck all";
            this.toolTip1.SetToolTip(this.uncheckShown, "Untick every composite, shown by the filter or not.");
            this.uncheckShown.UseVisualStyleBackColor = true;
            this.uncheckShown.Click += new System.EventHandler(this.uncheckShown_Click);
            //
            // overwriteComposites
            //
            this.overwriteComposites.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.overwriteComposites.AutoSize = true;
            this.overwriteComposites.Location = new System.Drawing.Point(15, 448);
            this.overwriteComposites.Name = "overwriteComposites";
            this.overwriteComposites.Size = new System.Drawing.Size(200, 17);
            this.overwriteComposites.TabIndex = 8;
            this.overwriteComposites.Text = "Overwrite composites already here";
            this.toolTip1.SetToolTip(this.overwriteComposites, "If checked: a composite this level already holds under the same ID is replaced by the imported copy. If unchecked, the existing one is kept.");
            this.overwriteComposites.UseVisualStyleBackColor = true;
            //
            // overwriteAssets
            //
            this.overwriteAssets.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.overwriteAssets.AutoSize = true;
            this.overwriteAssets.Location = new System.Drawing.Point(247, 448);
            this.overwriteAssets.Name = "overwriteAssets";
            this.overwriteAssets.Size = new System.Drawing.Size(196, 17);
            this.overwriteAssets.TabIndex = 9;
            this.overwriteAssets.Text = "Overwrite existing assets";
            this.toolTip1.SetToolTip(this.overwriteAssets, "If checked: models, textures, materials, and other named assets replace entries with the same name. If unchecked, existing assets with matching names are kept.");
            this.overwriteAssets.UseVisualStyleBackColor = true;
            //
            // openAfterImport
            //
            this.openAfterImport.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.openAfterImport.AutoSize = true;
            this.openAfterImport.Location = new System.Drawing.Point(15, 471);
            this.openAfterImport.Name = "openAfterImport";
            this.openAfterImport.Size = new System.Drawing.Size(196, 17);
            this.openAfterImport.TabIndex = 10;
            this.openAfterImport.Text = "Open composite after import";
            this.toolTip1.SetToolTip(this.openAfterImport, "If checked, the first imported composite will be opened in a new tab automatically.");
            this.openAfterImport.UseVisualStyleBackColor = true;
            this.openAfterImport.Checked = false;
            //
            // summaryLabel
            //
            this.summaryLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.summaryLabel.AutoSize = true;
            this.summaryLabel.Location = new System.Drawing.Point(244, 474);
            this.summaryLabel.Name = "summaryLabel";
            this.summaryLabel.Size = new System.Drawing.Size(85, 13);
            this.summaryLabel.TabIndex = 11;
            this.summaryLabel.Text = "Nothing selected";
            //
            // importButton
            //
            this.importButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.importButton.Location = new System.Drawing.Point(872, 446);
            this.importButton.Name = "importButton";
            this.importButton.Size = new System.Drawing.Size(116, 42);
            this.importButton.TabIndex = 12;
            this.importButton.Text = "Import";
            this.importButton.UseVisualStyleBackColor = true;
            this.importButton.Click += new System.EventHandler(this.importButton_Click);
            //
            // previewLabel
            //
            this.previewLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.previewLabel.AutoSize = true;
            this.previewLabel.Location = new System.Drawing.Point(713, 48);
            this.previewLabel.Name = "previewLabel";
            this.previewLabel.Size = new System.Drawing.Size(48, 13);
            this.previewLabel.TabIndex = 13;
            this.previewLabel.Text = "Preview:";
            //
            // compositePreview
            //
            this.compositePreview.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.compositePreview.Location = new System.Drawing.Point(716, 64);
            this.compositePreview.Name = "compositePreview";
            this.compositePreview.Size = new System.Drawing.Size(272, 375);
            this.compositePreview.TabIndex = 14;
            this.compositePreview.TabStop = false;
            //
            // ImportComposites
            //
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(1000, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 500);
            this.Controls.Add(this.compositePreview);
            this.Controls.Add(this.previewLabel);
            this.Controls.Add(this.importButton);
            this.Controls.Add(this.summaryLabel);
            this.Controls.Add(this.openAfterImport);
            this.Controls.Add(this.overwriteAssets);
            this.Controls.Add(this.overwriteComposites);
            this.Controls.Add(this.uncheckShown);
            this.Controls.Add(this.checkShown);
            // compositeTreeFrame
            this.compositeTreeFrame.Name = "compositeTreeFrame";
            this.compositeTreeFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.compositeTreeFrame.Location = new System.Drawing.Point(247, 90);
            this.compositeTreeFrame.Size = new System.Drawing.Size(457, 320);
            this.compositeTreeFrame.TabIndex = 5;
            this.compositeTreeFrame.Padding = new System.Windows.Forms.Padding(5);
            this.compositeTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.compositeTree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.compositeTreeFrame.Controls.Add(this.compositeTree);
            this.Controls.Add(this.compositeTreeFrame);
            this.Controls.Add(this.searchButton);
            // filterBoxFrame
            this.filterBoxFrame.Name = "filterBoxFrame";
            this.filterBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.filterBoxFrame.Location = new System.Drawing.Point(247, 62);
            this.filterBoxFrame.Size = new System.Drawing.Size(381, 24);
            this.filterBoxFrame.TabIndex = 3;
            this.filterBox.Size = new System.Drawing.Size(381, 20);
            this.filterBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.filterBoxFrame.Controls.Add(this.filterBox);
            this.Controls.Add(this.filterBoxFrame);
            this.Controls.Add(this.label2);
            // levelListFrame
            this.levelListFrame.Name = "levelListFrame";
            this.levelListFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.levelListFrame.Location = new System.Drawing.Point(15, 64);
            this.levelListFrame.Size = new System.Drawing.Size(217, 375);
            this.levelListFrame.TabIndex = 1;
            this.levelListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.levelList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.levelList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.levelListFrame.Controls.Add(this.levelList);
            this.Controls.Add(this.levelListFrame);
            this.Controls.Add(this.label1);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(816, 445);
            this.Name = "ImportComposites";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Import Composites";
            this.levelListFrame.ResumeLayout(false);
            this.levelListFrame.PerformLayout();
            this.filterBoxFrame.ResumeLayout(false);
            this.filterBoxFrame.PerformLayout();
            this.compositeTreeFrame.ResumeLayout(false);
            this.compositeTreeFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame levelListFrame;
        private OpenCAGE.Theming.OCInputFrame filterBoxFrame;
        private OpenCAGE.Theming.OCInputFrame compositeTreeFrame;

        private System.Windows.Forms.Label label1;
        private OpenCAGE.Theming.OCListBox levelList;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox filterBox;
        private OpenCAGE.Theming.OCButton searchButton;
        private System.Windows.Forms.TreeView compositeTree;
        private OpenCAGE.Theming.OCButton checkShown;
        private OpenCAGE.Theming.OCButton uncheckShown;
        private OpenCAGE.Theming.OCCheckBox overwriteComposites;
        private OpenCAGE.Theming.OCCheckBox overwriteAssets;
        private OpenCAGE.Theming.OCCheckBox openAfterImport;
        private System.Windows.Forms.Label summaryLabel;
        private OpenCAGE.Theming.OCButton importButton;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Label previewLabel;
        private OpenCAGE.Popups.UserControls.CompositePreviewPane compositePreview;
    }
}
