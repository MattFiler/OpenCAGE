namespace OpenCAGE
{
    partial class EditPAK2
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
            this.listEntriesFrame = new OpenCAGE.Theming.OCInputFrame();
            this.searchTxtFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditPAK2));
            this.listEntries = new System.Windows.Forms.ListView();
            this.colPath = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colSize = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.panelActions = new System.Windows.Forms.Panel();
            this.btnReplace = new OpenCAGE.Theming.OCButton();
            this.btnExportAll = new OpenCAGE.Theming.OCButton();
            this.btnDelete = new OpenCAGE.Theming.OCButton();
            this.btnImport = new OpenCAGE.Theming.OCButton();
            this.btnExport = new OpenCAGE.Theming.OCButton();
            this.searchBtn = new OpenCAGE.Theming.OCButton();
            this.searchTxt = new System.Windows.Forms.TextBox();
            this.panelActions.SuspendLayout();
            this.listEntriesFrame.SuspendLayout();
            this.searchTxtFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // listEntries
            // 
            this.listEntries.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colPath,
            this.colSize});
            this.listEntries.FullRowSelect = true;
            this.listEntries.GridLines = true;
            this.listEntries.HideSelection = false;
            this.listEntries.MultiSelect = false;
            this.listEntries.Name = "listEntries";
            this.listEntries.UseCompatibleStateImageBehavior = false;
            this.listEntries.View = System.Windows.Forms.View.Details;
            this.listEntries.SelectedIndexChanged += new System.EventHandler(this.listEntries_SelectedIndexChanged);
            // 
            // colPath
            // 
            this.colPath.Text = "Path in archive";
            this.colPath.Width = 620;
            // 
            // colSize
            // 
            this.colSize.Text = "Size (bytes)";
            this.colSize.Width = 120;
            // 
            // panelActions
            // 
            this.panelActions.Controls.Add(this.btnReplace);
            this.panelActions.Controls.Add(this.btnExportAll);
            this.panelActions.Controls.Add(this.btnDelete);
            this.panelActions.Controls.Add(this.btnImport);
            this.panelActions.Controls.Add(this.btnExport);
            this.panelActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelActions.Location = new System.Drawing.Point(0, 491);
            this.panelActions.Name = "panelActions";
            this.panelActions.Padding = new System.Windows.Forms.Padding(8, 6, 8, 8);
            this.panelActions.Size = new System.Drawing.Size(884, 44);
            this.panelActions.TabIndex = 2;
            // 
            // btnReplace
            // 
            this.btnReplace.Location = new System.Drawing.Point(394, 8);
            this.btnReplace.Name = "btnReplace";
            this.btnReplace.Size = new System.Drawing.Size(123, 28);
            this.btnReplace.TabIndex = 5;
            this.btnReplace.Text = "Replace Selected";
            this.btnReplace.UseVisualStyleBackColor = true;
            this.btnReplace.Click += new System.EventHandler(this.btnReplace_Click);
            // 
            // btnExportAll
            // 
            this.btnExportAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportAll.Location = new System.Drawing.Point(753, 8);
            this.btnExportAll.Name = "btnExportAll";
            this.btnExportAll.Size = new System.Drawing.Size(120, 28);
            this.btnExportAll.TabIndex = 4;
            this.btnExportAll.Text = "Export All";
            this.btnExportAll.UseVisualStyleBackColor = true;
            this.btnExportAll.Click += new System.EventHandler(this.btnExportAll_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(265, 8);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(123, 28);
            this.btnDelete.TabIndex = 3;
            this.btnDelete.Text = "Delete Selected";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnImport
            // 
            this.btnImport.Location = new System.Drawing.Point(11, 8);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(123, 28);
            this.btnImport.TabIndex = 2;
            this.btnImport.Text = "Import New File";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(137, 8);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(123, 28);
            this.btnExport.TabIndex = 0;
            this.btnExport.Text = "Export Selected";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // searchBtn
            // 
            this.searchBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.searchBtn.Location = new System.Drawing.Point(753, 44);
            this.searchBtn.Name = "searchBtn";
            this.searchBtn.Size = new System.Drawing.Size(120, 22);
            this.searchBtn.TabIndex = 5;
            this.searchBtn.Text = "Search";
            this.searchBtn.UseVisualStyleBackColor = true;
            this.searchBtn.Click += new System.EventHandler(this.searchBtn_Click);
            // 
            // searchTxt
            // 
            this.searchTxt.Name = "searchTxt";
            this.searchTxt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SearchOnEnter);
            // 
            // EditPAK2
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(884, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 571);
            // searchTxtFrame
            this.searchTxtFrame.Name = "searchTxtFrame";
            this.searchTxtFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.searchTxtFrame.Location = new System.Drawing.Point(12, 43);
            this.searchTxtFrame.Size = new System.Drawing.Size(734, 24);
            this.searchTxtFrame.TabIndex = 6;
            this.searchTxt.Size = new System.Drawing.Size(734, 20);
            this.searchTxt.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.searchTxtFrame.Controls.Add(this.searchTxt);
            this.Controls.Add(this.searchTxtFrame);
            this.Controls.Add(this.searchBtn);
            // listEntriesFrame
            this.listEntriesFrame.Name = "listEntriesFrame";
            this.listEntriesFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listEntriesFrame.Location = new System.Drawing.Point(0, 73);
            this.listEntriesFrame.Size = new System.Drawing.Size(884, 454);
            this.listEntriesFrame.TabIndex = 1;
            this.listEntriesFrame.Padding = new System.Windows.Forms.Padding(5);
            this.listEntries.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listEntries.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listEntriesFrame.Controls.Add(this.listEntries);
            this.Controls.Add(this.listEntriesFrame);
            this.Controls.Add(this.panelActions);
            this.Controls.Add(this._titleBar);
            this.HelpButton = true;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(670, 422);
            this.Name = "EditPAK2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Edit UI";
            this.panelActions.ResumeLayout(false);
            this.listEntriesFrame.ResumeLayout(false);
            this.listEntriesFrame.PerformLayout();
            this.searchTxtFrame.ResumeLayout(false);
            this.searchTxtFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame listEntriesFrame;
        private OpenCAGE.Theming.OCInputFrame searchTxtFrame;
        private System.Windows.Forms.ListView listEntries;
        private System.Windows.Forms.ColumnHeader colPath;
        private System.Windows.Forms.ColumnHeader colSize;
        private System.Windows.Forms.Panel panelActions;
        private OpenCAGE.Theming.OCButton btnExport;
        private OpenCAGE.Theming.OCButton btnImport;
        private OpenCAGE.Theming.OCButton btnDelete;
        private OpenCAGE.Theming.OCButton btnExportAll;
        private OpenCAGE.Theming.OCButton btnReplace;
        private OpenCAGE.Theming.OCButton searchBtn;
        private System.Windows.Forms.TextBox searchTxt;
    }
}
