namespace OpenCAGE
{
    partial class ExportComposite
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
            this.filterBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.compositeTreeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            this.export = new OpenCAGE.Theming.OCButton();
            this.levelList = new System.Windows.Forms.CheckedListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.allLevelsButton = new OpenCAGE.Theming.OCButton();
            this.noLevelsButton = new OpenCAGE.Theming.OCButton();
            this.label2 = new System.Windows.Forms.Label();
            this.filterBox = new System.Windows.Forms.TextBox();
            this.searchButton = new OpenCAGE.Theming.OCButton();
            this.compositeTree = new System.Windows.Forms.TreeView();
            this.checkShown = new OpenCAGE.Theming.OCButton();
            this.uncheckShown = new OpenCAGE.Theming.OCButton();
            this.summaryLabel = new System.Windows.Forms.Label();
            this.overwrite = new OpenCAGE.Theming.OCCheckBox();
            this.overwriteAssets = new OpenCAGE.Theming.OCCheckBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.buildAfterPort = new OpenCAGE.Theming.OCCheckBox();
            this.filterBoxFrame.SuspendLayout();
            this.compositeTreeFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // export
            //
            this.export.Location = new System.Drawing.Point(324, 547);
            this.export.Name = "export";
            this.export.Size = new System.Drawing.Size(113, 42);
            this.export.TabIndex = 14;
            this.export.Text = "Port Now";
            this.toolTip1.SetToolTip(this.export, "Port the ticked composites to every level ticked above.");
            this.export.UseVisualStyleBackColor = true;
            this.export.Click += new System.EventHandler(this.export_Click);
            //
            // levelList
            //
            this.levelList.CheckOnClick = true;
            this.levelList.FormattingEnabled = true;
            this.levelList.IntegralHeight = false;
            this.levelList.Location = new System.Drawing.Point(15, 65);
            this.levelList.Name = "levelList";
            this.levelList.Size = new System.Drawing.Size(422, 100);
            this.levelList.TabIndex = 1;
            this.toolTip1.SetToolTip(this.levelList, "Tick the levels to port into. The level you have open isn\'t offered.");
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Port composites to levels:";
            //
            // allLevelsButton
            //
            this.allLevelsButton.Location = new System.Drawing.Point(15, 171);
            this.allLevelsButton.Name = "allLevelsButton";
            this.allLevelsButton.Size = new System.Drawing.Size(110, 23);
            this.allLevelsButton.TabIndex = 2;
            this.allLevelsButton.Text = "All levels";
            this.toolTip1.SetToolTip(this.allLevelsButton, "Tick every other level in the game. Slow: each level is loaded and saved in turn.");
            this.allLevelsButton.UseVisualStyleBackColor = true;
            //
            // noLevelsButton
            //
            this.noLevelsButton.Location = new System.Drawing.Point(131, 171);
            this.noLevelsButton.Name = "noLevelsButton";
            this.noLevelsButton.Size = new System.Drawing.Size(110, 23);
            this.noLevelsButton.TabIndex = 3;
            this.noLevelsButton.Text = "No levels";
            this.noLevelsButton.UseVisualStyleBackColor = true;
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 204);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Composites (filter):";
            //
            // filterBox
            //
            this.filterBox.Name = "filterBox";
            this.toolTip1.SetToolTip(this.filterBox, "Show only composites whose name contains this text: press Search (or Enter) to apply it, and empty the box to show them all again.");
            //
            // searchButton
            //
            this.searchButton.Location = new System.Drawing.Point(367, 219);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(70, 23);
            this.searchButton.TabIndex = 6;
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
            this.checkShown.Location = new System.Drawing.Point(15, 472);
            this.checkShown.Name = "checkShown";
            this.checkShown.Size = new System.Drawing.Size(110, 23);
            this.checkShown.TabIndex = 8;
            this.checkShown.Text = "Check all";
            this.toolTip1.SetToolTip(this.checkShown, "Tick every composite the tree is showing - after a search, just the matches.");
            this.checkShown.UseVisualStyleBackColor = true;
            this.checkShown.Click += new System.EventHandler(this.checkShown_Click);
            //
            // uncheckShown
            //
            this.uncheckShown.Location = new System.Drawing.Point(131, 472);
            this.uncheckShown.Name = "uncheckShown";
            this.uncheckShown.Size = new System.Drawing.Size(110, 23);
            this.uncheckShown.TabIndex = 9;
            this.uncheckShown.Text = "Uncheck all";
            this.toolTip1.SetToolTip(this.uncheckShown, "Untick every composite, shown by the filter or not.");
            this.uncheckShown.UseVisualStyleBackColor = true;
            this.uncheckShown.Click += new System.EventHandler(this.uncheckShown_Click);
            //
            // summaryLabel
            //
            this.summaryLabel.AutoSize = true;
            this.summaryLabel.Location = new System.Drawing.Point(12, 502);
            this.summaryLabel.Name = "summaryLabel";
            this.summaryLabel.Size = new System.Drawing.Size(85, 13);
            this.summaryLabel.TabIndex = 10;
            this.summaryLabel.Text = "Nothing selected";
            //
            // overwrite
            //
            this.overwrite.AutoSize = true;
            this.overwrite.Checked = true;
            this.overwrite.CheckState = System.Windows.Forms.CheckState.Checked;
            this.overwrite.Location = new System.Drawing.Point(15, 524);
            this.overwrite.Name = "overwrite";
            this.overwrite.Size = new System.Drawing.Size(219, 17);
            this.overwrite.TabIndex = 11;
            this.overwrite.Text = "Overwrite existing destination composites";
            this.toolTip1.SetToolTip(this.overwrite, "If checked: when composites are copied they will overwrite any by the same ID in " +
        "the destination level.");
            this.overwrite.UseVisualStyleBackColor = true;
            //
            // overwriteAssets
            //
            this.overwriteAssets.AutoSize = true;
            this.overwriteAssets.Location = new System.Drawing.Point(15, 547);
            this.overwriteAssets.Name = "overwriteAssets";
            this.overwriteAssets.Size = new System.Drawing.Size(196, 17);
            this.overwriteAssets.TabIndex = 12;
            this.overwriteAssets.Text = "Overwrite existing destination assets";
            this.toolTip1.SetToolTip(this.overwriteAssets, "If checked: models, textures, materials, and other named assets replace destinati" +
        "on entries with the same name. If unchecked, existing assets with matching names" +
        " are kept.");
            this.overwriteAssets.UseVisualStyleBackColor = true;
            //
            // buildAfterPort
            //
            this.buildAfterPort.AutoSize = true;
            this.buildAfterPort.Location = new System.Drawing.Point(15, 570);
            this.buildAfterPort.Name = "buildAfterPort";
            this.buildAfterPort.Size = new System.Drawing.Size(180, 17);
            this.buildAfterPort.TabIndex = 13;
            this.buildAfterPort.Text = "Build after port (Save and Build)";
            this.toolTip1.SetToolTip(this.buildAfterPort, "Run a full Save and Build on each destination instead of a plain save, so the ported geometry gets lighting, collision, navmesh and the rest. Slow; keep this off if you intend to build later.");
            this.buildAfterPort.UseVisualStyleBackColor = true;
            //
            // ExportComposite
            //
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(449, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(449, 601);
            this.Controls.Add(this.buildAfterPort);
            this.Controls.Add(this.overwriteAssets);
            this.Controls.Add(this.overwrite);
            this.Controls.Add(this.summaryLabel);
            this.Controls.Add(this.uncheckShown);
            this.Controls.Add(this.checkShown);
            // compositeTreeFrame
            this.compositeTreeFrame.Name = "compositeTreeFrame";
            this.compositeTreeFrame.Location = new System.Drawing.Point(15, 246);
            this.compositeTreeFrame.Size = new System.Drawing.Size(422, 220);
            this.compositeTreeFrame.TabIndex = 7;
            this.compositeTreeFrame.Padding = new System.Windows.Forms.Padding(5);
            this.compositeTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.compositeTree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.compositeTreeFrame.Controls.Add(this.compositeTree);
            this.Controls.Add(this.compositeTreeFrame);
            this.Controls.Add(this.searchButton);
            // filterBoxFrame
            this.filterBoxFrame.Name = "filterBoxFrame";
            this.filterBoxFrame.Location = new System.Drawing.Point(15, 218);
            this.filterBoxFrame.Size = new System.Drawing.Size(346, 24);
            this.filterBoxFrame.TabIndex = 5;
            this.filterBox.Size = new System.Drawing.Size(346, 20);
            this.filterBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.filterBoxFrame.Controls.Add(this.filterBox);
            this.Controls.Add(this.filterBoxFrame);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.noLevelsButton);
            this.Controls.Add(this.allLevelsButton);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.levelList);
            this.Controls.Add(this.export);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "ExportComposite";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Port Composites";
            this.filterBoxFrame.ResumeLayout(false);
            this.filterBoxFrame.PerformLayout();
            this.compositeTreeFrame.ResumeLayout(false);
            this.compositeTreeFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame filterBoxFrame;
        private OpenCAGE.Theming.OCInputFrame compositeTreeFrame;

        private OpenCAGE.Theming.OCButton export;
        private System.Windows.Forms.CheckedListBox levelList;
        private System.Windows.Forms.Label label1;
        private OpenCAGE.Theming.OCButton allLevelsButton;
        private OpenCAGE.Theming.OCButton noLevelsButton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox filterBox;
        private OpenCAGE.Theming.OCButton searchButton;
        private System.Windows.Forms.TreeView compositeTree;
        private OpenCAGE.Theming.OCButton checkShown;
        private OpenCAGE.Theming.OCButton uncheckShown;
        private System.Windows.Forms.Label summaryLabel;
        private OpenCAGE.Theming.OCCheckBox overwrite;
        private OpenCAGE.Theming.OCCheckBox overwriteAssets;
        private System.Windows.Forms.ToolTip toolTip1;
        private OpenCAGE.Theming.OCCheckBox buildAfterPort;
    }
}
