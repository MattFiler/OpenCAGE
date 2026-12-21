namespace OpenCAGE
{
    partial class AddEntity_CompositeInstance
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
            this.entityNameFrame = new OpenCAGE.Theming.OCInputFrame();
            this.searchTextFrame = new OpenCAGE.Theming.OCInputFrame();
            this.compositeTreeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.compositeNameDisplayFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddEntity_CompositeInstance));
            this.createEntity = new OpenCAGE.Theming.OCButton();
            this.entityName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.searchText = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.searchButton = new OpenCAGE.Theming.OCButton();
            this.clearSearchBtn = new OpenCAGE.Theming.OCButton();
            this.compositeTree = new System.Windows.Forms.TreeView();
            this.compositeNameDisplay = new System.Windows.Forms.TextBox();
            this.addDefaultParams = new OpenCAGE.Theming.OCCheckBox();
            this.previewSplit = new System.Windows.Forms.SplitContainer();
            this.compositePreview = new OpenCAGE.Popups.UserControls.CompositePreviewPane();
            this.showPreview = new OpenCAGE.Theming.OCCheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.previewSplit)).BeginInit();
            this.previewSplit.Panel1.SuspendLayout();
            this.previewSplit.Panel2.SuspendLayout();
            this.previewSplit.SuspendLayout();
            this.entityNameFrame.SuspendLayout();
            this.searchTextFrame.SuspendLayout();
            this.compositeTreeFrame.SuspendLayout();
            this.compositeNameDisplayFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // createEntity
            // 
            this.createEntity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.createEntity.Location = new System.Drawing.Point(840, 502);
            this.createEntity.Name = "createEntity";
            this.createEntity.Size = new System.Drawing.Size(101, 23);
            this.createEntity.TabIndex = 6;
            this.createEntity.Text = "Create";
            this.createEntity.UseVisualStyleBackColor = true;
            this.createEntity.Click += new System.EventHandler(this.createEntity_Click);
            // 
            // entityName
            // 
            this.entityName.Name = "entityName";
            this.entityName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CreateEntityOnEnterKey);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 103);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(178, 18);
            this.label2.TabIndex = 12;
            this.label2.Text = "Composite to Instance";
            // 
            // searchText
            // 
            this.searchText.Name = "searchText";
            this.searchText.TextChanged += new System.EventHandler(this.searchText_TextChanged);
            this.searchText.KeyDown += new System.Windows.Forms.KeyEventHandler(this.searchText_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 18);
            this.label1.TabIndex = 147;
            this.label1.Text = "Entity Name";
            // 
            // searchButton
            // 
            this.searchButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.searchButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.searchButton.Location = new System.Drawing.Point(545, 0);
            this.searchButton.Name = "searchButton";
            this.searchButton.Size = new System.Drawing.Size(70, 23);
            this.searchButton.TabIndex = 3;
            this.searchButton.Text = "Search";
            this.searchButton.UseVisualStyleBackColor = true;
            this.searchButton.Click += new System.EventHandler(this.searchButton_Click);
            // 
            // clearSearchBtn
            // 
            this.clearSearchBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.clearSearchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearSearchBtn.Image = ((System.Drawing.Image)(resources.GetObject("clearSearchBtn.Image")));
            this.clearSearchBtn.Location = new System.Drawing.Point(617, 0);
            this.clearSearchBtn.Name = "clearSearchBtn";
            this.clearSearchBtn.Padding = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.clearSearchBtn.Size = new System.Drawing.Size(23, 23);
            this.clearSearchBtn.TabIndex = 4;
            this.clearSearchBtn.UseVisualStyleBackColor = true;
            this.clearSearchBtn.Click += new System.EventHandler(this.clearSearchBtn_Click);
            // 
            // compositeTree
            // 
            this.compositeTree.FullRowSelect = true;
            this.compositeTree.HideSelection = false;
            this.compositeTree.ImageIndex = 0;
            this.compositeTree.Name = "compositeTree";
            this.compositeTree.SelectedImageIndex = 0;
            this.compositeTree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.compositeTree_AfterSelect);
            // 
            // compositeNameDisplay
            // 
            this.compositeNameDisplay.Name = "compositeNameDisplay";
            this.compositeNameDisplay.ReadOnly = true;
            // 
            // addDefaultParams
            // 
            this.addDefaultParams.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.addDefaultParams.AutoSize = true;
            this.addDefaultParams.Location = new System.Drawing.Point(15, 506);
            this.addDefaultParams.Name = "addDefaultParams";
            this.addDefaultParams.Size = new System.Drawing.Size(138, 17);
            this.addDefaultParams.TabIndex = 15;
            this.addDefaultParams.Text = "Add Default Parameters";
            this.addDefaultParams.UseVisualStyleBackColor = true;
            // 
            // previewSplit
            // 
            this.previewSplit.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.previewSplit.Location = new System.Drawing.Point(15, 124);
            this.previewSplit.Name = "previewSplit";
            // 
            // previewSplit.Panel1
            // 
            // compositeNameDisplayFrame
            this.compositeNameDisplayFrame.Name = "compositeNameDisplayFrame";
            this.compositeNameDisplayFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.compositeNameDisplayFrame.Location = new System.Drawing.Point(0, 343);
            this.compositeNameDisplayFrame.Size = new System.Drawing.Size(640, 20);
            this.compositeNameDisplayFrame.TabIndex = 148;
            this.compositeNameDisplay.Size = new System.Drawing.Size(640, 20);
            this.compositeNameDisplay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.compositeNameDisplayFrame.Controls.Add(this.compositeNameDisplay);
            this.previewSplit.Panel1.Controls.Add(this.compositeNameDisplayFrame);
            this.previewSplit.Panel1.Controls.Add(this.clearSearchBtn);
            this.previewSplit.Panel1.Controls.Add(this.searchButton);
            // searchTextFrame
            this.searchTextFrame.Name = "searchTextFrame";
            this.searchTextFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.searchTextFrame.Location = new System.Drawing.Point(0, 1);
            this.searchTextFrame.Size = new System.Drawing.Size(543, 20);
            this.searchTextFrame.TabIndex = 2;
            this.searchText.Size = new System.Drawing.Size(543, 20);
            this.searchText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.searchTextFrame.Controls.Add(this.searchText);
            this.previewSplit.Panel1.Controls.Add(this.searchTextFrame);
            // compositeTreeFrame
            this.compositeTreeFrame.Name = "compositeTreeFrame";
            this.compositeTreeFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.compositeTreeFrame.Location = new System.Drawing.Point(0, 24);
            this.compositeTreeFrame.Size = new System.Drawing.Size(640, 320);
            this.compositeTreeFrame.TabIndex = 5;
            this.compositeTreeFrame.Padding = new System.Windows.Forms.Padding(5);
            this.compositeTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.compositeTree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.compositeTreeFrame.Controls.Add(this.compositeTree);
            this.previewSplit.Panel1.Controls.Add(this.compositeTreeFrame);
            // 
            // previewSplit.Panel2
            // 
            this.previewSplit.Panel2.Controls.Add(this.compositePreview);
            this.previewSplit.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.previewSplit.Size = new System.Drawing.Size(926, 363);
            this.previewSplit.SplitterWidth = 6;
            this.previewSplit.SplitterDistance = 640;
            this.previewSplit.Panel1MinSize = 200;
            this.previewSplit.Panel2MinSize = 146;
            this.previewSplit.TabIndex = 2;
            this.previewSplit.TabStop = false;
            // 
            // compositePreview
            // 
            this.compositePreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.compositePreview.Location = new System.Drawing.Point(0, 0);
            this.compositePreview.Name = "compositePreview";
            this.compositePreview.Size = new System.Drawing.Size(280, 363);
            this.compositePreview.TabIndex = 0;
            // 
            // showPreview
            // 
            this.showPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.showPreview.AutoSize = true;
            this.showPreview.Checked = true;
            this.showPreview.CheckState = System.Windows.Forms.CheckState.Checked;
            this.showPreview.Location = new System.Drawing.Point(165, 506);
            this.showPreview.Name = "showPreview";
            this.showPreview.Size = new System.Drawing.Size(93, 17);
            this.showPreview.TabIndex = 16;
            this.showPreview.Text = "Show Preview";
            this.showPreview.UseVisualStyleBackColor = true;
            this.showPreview.CheckedChanged += new System.EventHandler(this.showPreview_CheckedChanged);
            // 
            // AddEntity_CompositeInstance
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(953, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(953, 542);
            this.Controls.Add(this.showPreview);
            this.Controls.Add(this.previewSplit);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.addDefaultParams);
            this.Controls.Add(this.createEntity);
            // entityNameFrame
            this.entityNameFrame.Name = "entityNameFrame";
            this.entityNameFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.entityNameFrame.Location = new System.Drawing.Point(15, 68);
            this.entityNameFrame.Size = new System.Drawing.Size(926, 24);
            this.entityNameFrame.TabIndex = 1;
            this.entityName.Size = new System.Drawing.Size(926, 20);
            this.entityName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.entityNameFrame.Controls.Add(this.entityName);
            this.Controls.Add(this.entityNameFrame);
            this.Controls.Add(this.label2);
            this.Controls.Add(this._titleBar);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.Name = "AddEntity_CompositeInstance";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create Composite Instance Entity";
            this.previewSplit.Panel1.ResumeLayout(false);
            this.previewSplit.Panel1.PerformLayout();
            this.previewSplit.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.previewSplit)).EndInit();
            this.previewSplit.ResumeLayout(false);
            this.entityNameFrame.ResumeLayout(false);
            this.entityNameFrame.PerformLayout();
            this.searchTextFrame.ResumeLayout(false);
            this.searchTextFrame.PerformLayout();
            this.compositeTreeFrame.ResumeLayout(false);
            this.compositeTreeFrame.PerformLayout();
            this.compositeNameDisplayFrame.ResumeLayout(false);
            this.compositeNameDisplayFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame entityNameFrame;
        private OpenCAGE.Theming.OCInputFrame searchTextFrame;
        private OpenCAGE.Theming.OCInputFrame compositeTreeFrame;
        private OpenCAGE.Theming.OCInputFrame compositeNameDisplayFrame;
        private OpenCAGE.Theming.OCButton createEntity;
        private System.Windows.Forms.TextBox entityName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox searchText;
        private System.Windows.Forms.Label label1;
        private OpenCAGE.Theming.OCButton searchButton;
        private OpenCAGE.Theming.OCButton clearSearchBtn;
        private System.Windows.Forms.TreeView compositeTree;
        private System.Windows.Forms.TextBox compositeNameDisplay;
        private OpenCAGE.Theming.OCCheckBox addDefaultParams;
        private System.Windows.Forms.SplitContainer previewSplit;
        private OpenCAGE.Popups.UserControls.CompositePreviewPane compositePreview;
        private OpenCAGE.Theming.OCCheckBox showPreview;
    }
}
