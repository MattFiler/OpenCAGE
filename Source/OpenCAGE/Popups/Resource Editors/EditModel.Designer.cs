namespace OpenCAGE
{
    partial class EditModel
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
            this.modelSearchTextBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.FileTreeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditModel));
            this.modelRendererHost = new System.Windows.Forms.Integration.ElementHost();
            this.editGeometryBtn = new OpenCAGE.Theming.OCButton();
            this.exportCs2Btn = new OpenCAGE.Theming.OCButton();
            this.importModelBtn = new OpenCAGE.Theming.OCButton();
            this.exportAllModelsBtn = new OpenCAGE.Theming.OCButton();
            this.modelSearchClearButton = new OpenCAGE.Theming.OCButton();
            this.modelSearchButton = new OpenCAGE.Theming.OCButton();
            this.modelSearchTextBox = new System.Windows.Forms.TextBox();
            this.FileTree = new System.Windows.Forms.TreeView();
            this.modelPreviewArea = new System.Windows.Forms.GroupBox();
            this.useMaterials = new OpenCAGE.Theming.OCCheckBox();
            this.selectModelBtn = new OpenCAGE.Theming.OCButton();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.deleteBtn = new OpenCAGE.Theming.OCButton();
            this.renderFlagsGroup = new System.Windows.Forms.GroupBox();
            this.renderFlagsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.submeshFilterGroup = new System.Windows.Forms.GroupBox();
            this.submeshFilterPanel = new System.Windows.Forms.Panel();
            this.modelPreviewArea.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.renderFlagsGroup.SuspendLayout();
            this.submeshFilterGroup.SuspendLayout();
            this.modelSearchTextBoxFrame.SuspendLayout();
            this.FileTreeFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // modelRendererHost
            // 
            this.modelRendererHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.modelRendererHost.Location = new System.Drawing.Point(3, 16);
            this.modelRendererHost.Name = "modelRendererHost";
            this.modelRendererHost.Size = new System.Drawing.Size(473, 610);
            this.modelRendererHost.TabIndex = 0;
            this.modelRendererHost.Text = "elementHost1";
            this.modelRendererHost.Child = null;
            // 
            // editGeometryBtn
            // 
            this.editGeometryBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editGeometryBtn.Location = new System.Drawing.Point(3, 3);
            this.editGeometryBtn.Name = "editGeometryBtn";
            this.editGeometryBtn.Size = new System.Drawing.Size(196, 23);
            this.editGeometryBtn.TabIndex = 2;
            this.editGeometryBtn.Text = "Edit";
            this.editGeometryBtn.UseVisualStyleBackColor = true;
            this.editGeometryBtn.Click += new System.EventHandler(this.editGeometryBtn_Click);
            // 
            // exportCs2Btn
            // 
            this.exportCs2Btn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.exportCs2Btn.Location = new System.Drawing.Point(3, 32);
            this.exportCs2Btn.Name = "exportCs2Btn";
            this.exportCs2Btn.Size = new System.Drawing.Size(196, 23);
            this.exportCs2Btn.TabIndex = 1;
            this.exportCs2Btn.Text = "Export";
            this.exportCs2Btn.UseVisualStyleBackColor = true;
            this.exportCs2Btn.Click += new System.EventHandler(this.exportCs2Btn_Click);
            // 
            // importModelBtn
            // 
            this.importModelBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.importModelBtn.Location = new System.Drawing.Point(0, 569);
            this.importModelBtn.Name = "importModelBtn";
            this.importModelBtn.Size = new System.Drawing.Size(352, 29);
            this.importModelBtn.TabIndex = 0;
            this.importModelBtn.Text = "Import New";
            this.importModelBtn.UseVisualStyleBackColor = true;
            this.importModelBtn.Click += new System.EventHandler(this.importModelBtn_Click);
            //
            // exportAllModelsBtn
            //
            this.exportAllModelsBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.exportAllModelsBtn.Location = new System.Drawing.Point(0, 602);
            this.exportAllModelsBtn.Name = "exportAllModelsBtn";
            this.exportAllModelsBtn.Size = new System.Drawing.Size(352, 29);
            this.exportAllModelsBtn.TabIndex = 1;
            this.exportAllModelsBtn.Text = "Export All";
            this.exportAllModelsBtn.UseVisualStyleBackColor = true;
            this.exportAllModelsBtn.Click += new System.EventHandler(this.exportAllModelsBtn_Click);
            //
            // modelSearchClearButton
            // 
            this.modelSearchClearButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.modelSearchClearButton.Location = new System.Drawing.Point(273, 6);
            this.modelSearchClearButton.Name = "modelSearchClearButton";
            this.modelSearchClearButton.Size = new System.Drawing.Size(76, 23);
            this.modelSearchClearButton.TabIndex = 27;
            this.modelSearchClearButton.Text = "Clear";
            this.modelSearchClearButton.UseVisualStyleBackColor = true;
            this.modelSearchClearButton.Click += new System.EventHandler(this.modelSearchClearButton_Click);
            // 
            // modelSearchButton
            // 
            this.modelSearchButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.modelSearchButton.Location = new System.Drawing.Point(197, 6);
            this.modelSearchButton.Name = "modelSearchButton";
            this.modelSearchButton.Size = new System.Drawing.Size(70, 23);
            this.modelSearchButton.TabIndex = 26;
            this.modelSearchButton.Text = "Search";
            this.modelSearchButton.UseVisualStyleBackColor = true;
            this.modelSearchButton.Click += new System.EventHandler(this.modelSearchButton_Click);
            // 
            // modelSearchTextBox
            // 
            this.modelSearchTextBox.Name = "modelSearchTextBox";
            this.modelSearchTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.modelSearchTextBox_KeyDown);
            // 
            // FileTree
            // 
            this.FileTree.FullRowSelect = true;
            this.FileTree.HideSelection = false;
            this.FileTree.Name = "FileTree";
            this.FileTree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.FileTree_AfterSelect);
            // 
            // modelPreviewArea
            // 
            this.modelPreviewArea.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.modelPreviewArea.Controls.Add(this.useMaterials);
            this.modelPreviewArea.Controls.Add(this.selectModelBtn);
            this.modelPreviewArea.Controls.Add(this.modelRendererHost);
            this.modelPreviewArea.Location = new System.Drawing.Point(3, 3);
            this.modelPreviewArea.Name = "modelPreviewArea";
            this.modelPreviewArea.Size = new System.Drawing.Size(479, 629);
            this.modelPreviewArea.TabIndex = 103;
            this.modelPreviewArea.TabStop = false;
            // 
            // useMaterials
            // 
            this.useMaterials.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.useMaterials.AutoSize = true;
            this.useMaterials.Location = new System.Drawing.Point(6, 606);
            this.useMaterials.Name = "useMaterials";
            this.useMaterials.Size = new System.Drawing.Size(111, 17);
            this.useMaterials.TabIndex = 2;
            this.useMaterials.Text = "Use Material Data";
            this.useMaterials.UseVisualStyleBackColor = true;
            this.useMaterials.CheckedChanged += new System.EventHandler(this.useMaterials_CheckedChanged);
            // 
            // selectModelBtn
            // 
            this.selectModelBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.selectModelBtn.Enabled = false;
            this.selectModelBtn.Location = new System.Drawing.Point(330, 579);
            this.selectModelBtn.Name = "selectModelBtn";
            this.selectModelBtn.Size = new System.Drawing.Size(134, 35);
            this.selectModelBtn.TabIndex = 1;
            this.selectModelBtn.Text = "Select This Model";
            this.selectModelBtn.UseVisualStyleBackColor = true;
            this.selectModelBtn.Click += new System.EventHandler(this.selectModel_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(7, 44);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.exportAllModelsBtn);
            this.splitContainer1.Panel1.Controls.Add(this.importModelBtn);
            // FileTreeFrame
            this.FileTreeFrame.Name = "FileTreeFrame";
            this.FileTreeFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.FileTreeFrame.Location = new System.Drawing.Point(0, 35);
            this.FileTreeFrame.Size = new System.Drawing.Size(352, 529);
            this.FileTreeFrame.TabIndex = 100;
            this.FileTreeFrame.Padding = new System.Windows.Forms.Padding(5);
            this.FileTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FileTree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.FileTreeFrame.Controls.Add(this.FileTree);
            this.splitContainer1.Panel1.Controls.Add(this.FileTreeFrame);
            this.splitContainer1.Panel1.Controls.Add(this.modelSearchClearButton);
            this.splitContainer1.Panel1.Controls.Add(this.modelSearchButton);
            // modelSearchTextBoxFrame
            this.modelSearchTextBoxFrame.Name = "modelSearchTextBoxFrame";
            this.modelSearchTextBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.modelSearchTextBoxFrame.Location = new System.Drawing.Point(3, 6);
            this.modelSearchTextBoxFrame.Size = new System.Drawing.Size(188, 24);
            this.modelSearchTextBoxFrame.TabIndex = 24;
            this.modelSearchTextBox.Size = new System.Drawing.Size(188, 20);
            this.modelSearchTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.modelSearchTextBoxFrame.Controls.Add(this.modelSearchTextBox);
            this.splitContainer1.Panel1.Controls.Add(this.modelSearchTextBoxFrame);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1057, 632);
            this.splitContainer1.SplitterDistance = 352;
            this.splitContainer1.TabIndex = 104;
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer2.IsSplitterFixed = true;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.modelPreviewArea);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.tableLayoutPanel2);
            this.splitContainer2.Panel2.Controls.Add(this.renderFlagsGroup);
            this.splitContainer2.Panel2.Controls.Add(this.submeshFilterGroup);
            this.splitContainer2.Size = new System.Drawing.Size(701, 632);
            this.splitContainer2.SplitterDistance = 485;
            this.splitContainer2.SplitterWidth = 5;
            this.splitContainer2.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 1;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel2.Controls.Add(this.deleteBtn, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.exportCs2Btn, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.editGeometryBtn, 0, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(0, 544);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 3;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(264, 89);
            this.tableLayoutPanel2.TabIndex = 190;
            // 
            // deleteBtn
            // 
            this.deleteBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.deleteBtn.Location = new System.Drawing.Point(3, 61);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(196, 25);
            this.deleteBtn.TabIndex = 3;
            this.deleteBtn.Text = "Delete";
            this.deleteBtn.UseVisualStyleBackColor = true;
            this.deleteBtn.Click += new System.EventHandler(this.deleteBtn_Click);
            // 
            // renderFlagsGroup
            // 
            this.renderFlagsGroup.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.renderFlagsGroup.Controls.Add(this.renderFlagsPanel);
            this.renderFlagsGroup.Location = new System.Drawing.Point(0, 346);
            this.renderFlagsGroup.Name = "renderFlagsGroup";
            this.renderFlagsGroup.Size = new System.Drawing.Size(264, 192);
            this.renderFlagsGroup.TabIndex = 191;
            this.renderFlagsGroup.TabStop = false;
            this.renderFlagsGroup.Text = "Model Render Flags";
            // 
            // renderFlagsPanel
            // 
            this.renderFlagsPanel.AutoScroll = true;
            this.renderFlagsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.renderFlagsPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.renderFlagsPanel.Location = new System.Drawing.Point(3, 16);
            this.renderFlagsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.renderFlagsPanel.Name = "renderFlagsPanel";
            this.renderFlagsPanel.Padding = new System.Windows.Forms.Padding(10, 2, 4, 2);
            this.renderFlagsPanel.Size = new System.Drawing.Size(258, 173);
            this.renderFlagsPanel.TabIndex = 0;
            this.renderFlagsPanel.WrapContents = false;
            // 
            // submeshFilterGroup
            // 
            this.submeshFilterGroup.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.submeshFilterGroup.Controls.Add(this.submeshFilterPanel);
            this.submeshFilterGroup.Location = new System.Drawing.Point(0, 0);
            this.submeshFilterGroup.Name = "submeshFilterGroup";
            this.submeshFilterGroup.Size = new System.Drawing.Size(264, 340);
            this.submeshFilterGroup.TabIndex = 0;
            this.submeshFilterGroup.TabStop = false;
            this.submeshFilterGroup.Text = "Preview Render Filter";
            // 
            // submeshFilterPanel
            // 
            this.submeshFilterPanel.AutoScroll = true;
            this.submeshFilterPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.submeshFilterPanel.Location = new System.Drawing.Point(3, 16);
            this.submeshFilterPanel.Name = "submeshFilterPanel";
            this.submeshFilterPanel.Size = new System.Drawing.Size(258, 321);
            this.submeshFilterPanel.TabIndex = 0;
            // 
            // EditModel
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(1069, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1069, 683);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this._titleBar);
            this.DoubleBuffered = true;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.Name = "EditModel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Model Editor";
            this.modelPreviewArea.ResumeLayout(false);
            this.modelPreviewArea.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.renderFlagsGroup.ResumeLayout(false);
            this.submeshFilterGroup.ResumeLayout(false);
            this.modelSearchTextBoxFrame.ResumeLayout(false);
            this.modelSearchTextBoxFrame.PerformLayout();
            this.FileTreeFrame.ResumeLayout(false);
            this.FileTreeFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame modelSearchTextBoxFrame;
        private OpenCAGE.Theming.OCInputFrame FileTreeFrame;

        private System.Windows.Forms.Integration.ElementHost modelRendererHost;
        private OpenCAGE.Theming.OCButton importModelBtn;
        private OpenCAGE.Theming.OCButton exportAllModelsBtn;
        private OpenCAGE.Theming.OCButton modelSearchClearButton;
        private OpenCAGE.Theming.OCButton modelSearchButton;
        private System.Windows.Forms.TextBox modelSearchTextBox;
        private OpenCAGE.Theming.OCButton exportCs2Btn;
        private OpenCAGE.Theming.OCButton editGeometryBtn;
        private System.Windows.Forms.TreeView FileTree;
        private System.Windows.Forms.GroupBox modelPreviewArea;
        private OpenCAGE.Theming.OCButton selectModelBtn;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private OpenCAGE.Theming.OCCheckBox useMaterials;
        private System.Windows.Forms.GroupBox submeshFilterGroup;
        private System.Windows.Forms.Panel submeshFilterPanel;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private OpenCAGE.Theming.OCButton deleteBtn;
        private System.Windows.Forms.GroupBox renderFlagsGroup;
        private System.Windows.Forms.FlowLayoutPanel renderFlagsPanel;
    }
}
