namespace OpenCAGE
{
    partial class ExportCompositeArchive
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
            this.nameBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.descriptionBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.filterBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.compositeTreeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            this.export = new OpenCAGE.Theming.OCButton();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameBox = new System.Windows.Forms.TextBox();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.descriptionBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.filterBox = new System.Windows.Forms.TextBox();
            this.searchButton = new OpenCAGE.Theming.OCButton();
            this.compositeTree = new System.Windows.Forms.TreeView();
            this.checkShown = new OpenCAGE.Theming.OCButton();
            this.uncheckShown = new OpenCAGE.Theming.OCButton();
            this.summaryLabel = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.nameBoxFrame.SuspendLayout();
            this.descriptionBoxFrame.SuspendLayout();
            this.filterBoxFrame.SuspendLayout();
            this.compositeTreeFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // export
            //
            this.export.Location = new System.Drawing.Point(324, 464);
            this.export.Name = "export";
            this.export.Size = new System.Drawing.Size(113, 42);
            this.export.TabIndex = 12;
            this.export.Text = "Export to Disk...";
            this.toolTip1.SetToolTip(this.export, "Write the ticked composites, with the models, materials, textures, collision, physics and animations they use, to an .ocp package.");
            this.export.UseVisualStyleBackColor = true;
            this.export.Click += new System.EventHandler(this.export_Click);
            //
            // nameLabel
            //
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(12, 49);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(38, 13);
            this.nameLabel.TabIndex = 0;
            this.nameLabel.Text = "Name:";
            //
            // nameBox
            //
            this.nameBox.Name = "nameBox";
            this.toolTip1.SetToolTip(this.nameBox, "What the package is called - shown to whoever imports it. Left blank, the file name is used.");
            //
            // descriptionLabel
            //
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(12, 91);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(63, 13);
            this.descriptionLabel.TabIndex = 4;
            this.descriptionLabel.Text = "Description:";
            //
            // descriptionBox
            //
            this.descriptionBox.AcceptsReturn = true;
            this.descriptionBox.Multiline = true;
            this.descriptionBox.Name = "descriptionBox";
            this.descriptionBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.toolTip1.SetToolTip(this.descriptionBox, "What is in the package and how to use it - shown when it is imported.");
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 163);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(105, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Composites (filter):";
            //
            // filterBox
            //
            this.filterBox.Name = "filterBox";
            this.toolTip1.SetToolTip(this.filterBox, "Show only composites whose name contains this text: press Search (or Enter) to apply it, and empty the box to show them all again.");
            //
            // searchButton
            //
            this.searchButton.Location = new System.Drawing.Point(367, 178);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(70, 23);
            this.searchButton.TabIndex = 8;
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
            this.checkShown.Location = new System.Drawing.Point(15, 411);
            this.checkShown.Name = "checkShown";
            this.checkShown.Size = new System.Drawing.Size(110, 23);
            this.checkShown.TabIndex = 10;
            this.checkShown.Text = "Check all";
            this.toolTip1.SetToolTip(this.checkShown, "Tick every composite the tree is showing - after a search, just the matches.");
            this.checkShown.UseVisualStyleBackColor = true;
            this.checkShown.Click += new System.EventHandler(this.checkShown_Click);
            //
            // uncheckShown
            //
            this.uncheckShown.Location = new System.Drawing.Point(131, 411);
            this.uncheckShown.Name = "uncheckShown";
            this.uncheckShown.Size = new System.Drawing.Size(110, 23);
            this.uncheckShown.TabIndex = 11;
            this.uncheckShown.Text = "Uncheck all";
            this.toolTip1.SetToolTip(this.uncheckShown, "Untick every composite, shown by the filter or not.");
            this.uncheckShown.UseVisualStyleBackColor = true;
            this.uncheckShown.Click += new System.EventHandler(this.uncheckShown_Click);
            //
            // summaryLabel
            //
            this.summaryLabel.AutoSize = true;
            this.summaryLabel.Location = new System.Drawing.Point(12, 442);
            this.summaryLabel.Name = "summaryLabel";
            this.summaryLabel.Size = new System.Drawing.Size(85, 13);
            this.summaryLabel.TabIndex = 13;
            this.summaryLabel.Text = "Nothing selected";
            //
            // ExportCompositeArchive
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
            this.ClientSize = new System.Drawing.Size(449, 518);
            this.Controls.Add(this.summaryLabel);
            this.Controls.Add(this.uncheckShown);
            this.Controls.Add(this.checkShown);
            // compositeTreeFrame
            this.compositeTreeFrame.Name = "compositeTreeFrame";
            this.compositeTreeFrame.Location = new System.Drawing.Point(15, 205);
            this.compositeTreeFrame.Size = new System.Drawing.Size(422, 200);
            this.compositeTreeFrame.TabIndex = 9;
            this.compositeTreeFrame.Padding = new System.Windows.Forms.Padding(5);
            this.compositeTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.compositeTree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.compositeTreeFrame.Controls.Add(this.compositeTree);
            this.Controls.Add(this.compositeTreeFrame);
            this.Controls.Add(this.searchButton);
            // filterBoxFrame
            this.filterBoxFrame.Name = "filterBoxFrame";
            this.filterBoxFrame.Location = new System.Drawing.Point(15, 177);
            this.filterBoxFrame.Size = new System.Drawing.Size(346, 24);
            this.filterBoxFrame.TabIndex = 7;
            this.filterBox.Size = new System.Drawing.Size(346, 20);
            this.filterBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.filterBoxFrame.Controls.Add(this.filterBox);
            this.Controls.Add(this.filterBoxFrame);
            this.Controls.Add(this.label2);
            // descriptionBoxFrame
            this.descriptionBoxFrame.Name = "descriptionBoxFrame";
            this.descriptionBoxFrame.Location = new System.Drawing.Point(15, 107);
            this.descriptionBoxFrame.Size = new System.Drawing.Size(422, 46);
            this.descriptionBoxFrame.TabIndex = 5;
            this.descriptionBoxFrame.Padding = new System.Windows.Forms.Padding(5);
            this.descriptionBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.descriptionBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.descriptionBoxFrame.Controls.Add(this.descriptionBox);
            this.Controls.Add(this.descriptionBoxFrame);
            this.Controls.Add(this.descriptionLabel);
            // nameBoxFrame
            this.nameBoxFrame.Name = "nameBoxFrame";
            this.nameBoxFrame.Location = new System.Drawing.Point(15, 63);
            this.nameBoxFrame.Size = new System.Drawing.Size(422, 24);
            this.nameBoxFrame.TabIndex = 1;
            this.nameBox.Size = new System.Drawing.Size(422, 20);
            this.nameBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.nameBoxFrame.Controls.Add(this.nameBox);
            this.Controls.Add(this.nameBoxFrame);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.export);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "ExportCompositeArchive";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Export Composites to Disk";
            this.nameBoxFrame.ResumeLayout(false);
            this.nameBoxFrame.PerformLayout();
            this.descriptionBoxFrame.ResumeLayout(false);
            this.descriptionBoxFrame.PerformLayout();
            this.filterBoxFrame.ResumeLayout(false);
            this.filterBoxFrame.PerformLayout();
            this.compositeTreeFrame.ResumeLayout(false);
            this.compositeTreeFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame nameBoxFrame;
        private OpenCAGE.Theming.OCInputFrame descriptionBoxFrame;
        private OpenCAGE.Theming.OCInputFrame filterBoxFrame;
        private OpenCAGE.Theming.OCInputFrame compositeTreeFrame;

        private OpenCAGE.Theming.OCButton export;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.TextBox nameBox;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.TextBox descriptionBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox filterBox;
        private OpenCAGE.Theming.OCButton searchButton;
        private System.Windows.Forms.TreeView compositeTree;
        private OpenCAGE.Theming.OCButton checkShown;
        private OpenCAGE.Theming.OCButton uncheckShown;
        private System.Windows.Forms.Label summaryLabel;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
