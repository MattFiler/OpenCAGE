namespace OpenCAGE.Popups.UserControls
{
    partial class FunctionTypeList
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.functionTreeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.searchTextFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FunctionTypeList));
            this.functionTree = new System.Windows.Forms.TreeView();
            this.clearSearchBtn = new OpenCAGE.Theming.OCButton();
            this.searchText = new System.Windows.Forms.TextBox();
            this.functionTreeFrame.SuspendLayout();
            this.searchTextFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // functionTree
            // 
            this.functionTree.HideSelection = false;
            this.functionTree.ImageIndex = 0;
            this.functionTree.Name = "functionTree";
            this.functionTree.SelectedImageIndex = 0;
            this.functionTree.ShowNodeToolTips = true;
            this.functionTree.AfterCollapse += new System.Windows.Forms.TreeViewEventHandler(this.functionTree_AfterCollapse);
            this.functionTree.AfterExpand += new System.Windows.Forms.TreeViewEventHandler(this.functionTree_AfterExpand);
            this.functionTree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.functionTree_AfterSelect);
            // 
            // clearSearchBtn
            // 
            this.clearSearchBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.clearSearchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearSearchBtn.Image = ((System.Drawing.Image)(resources.GetObject("clearSearchBtn.Image")));
            this.clearSearchBtn.Location = new System.Drawing.Point(608, 2);
            this.clearSearchBtn.Name = "clearSearchBtn";
            this.clearSearchBtn.Size = new System.Drawing.Size(20, 20);
            this.clearSearchBtn.TabIndex = 182;
            this.clearSearchBtn.UseVisualStyleBackColor = true;
            this.clearSearchBtn.Click += new System.EventHandler(this.clearSearchBtn_Click);
            // 
            // searchText
            // 
            this.searchText.Name = "searchText";
            this.searchText.TextChanged += new System.EventHandler(this.searchText_TextChanged);
            // 
            // FunctionTypeList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            // functionTreeFrame
            this.functionTreeFrame.Name = "functionTreeFrame";
            this.functionTreeFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.functionTreeFrame.Location = new System.Drawing.Point(2, 26);
            this.functionTreeFrame.Size = new System.Drawing.Size(626, 252);
            this.functionTreeFrame.TabIndex = 185;
            this.functionTreeFrame.Padding = new System.Windows.Forms.Padding(5);
            this.functionTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.functionTree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.functionTreeFrame.Controls.Add(this.functionTree);
            this.Controls.Add(this.functionTreeFrame);
            this.Controls.Add(this.clearSearchBtn);
            // searchTextFrame
            this.searchTextFrame.Name = "searchTextFrame";
            this.searchTextFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.searchTextFrame.Location = new System.Drawing.Point(2, 2);
            this.searchTextFrame.Size = new System.Drawing.Size(607, 20);
            this.searchTextFrame.TabIndex = 0;
            this.searchText.Size = new System.Drawing.Size(607, 20);
            this.searchText.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.searchTextFrame.Controls.Add(this.searchText);
            this.Controls.Add(this.searchTextFrame);
            this.Name = "FunctionTypeList";
            this.Size = new System.Drawing.Size(630, 280);
            this.functionTreeFrame.ResumeLayout(false);
            this.functionTreeFrame.PerformLayout();
            this.searchTextFrame.ResumeLayout(false);
            this.searchTextFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCInputFrame functionTreeFrame;
        private OpenCAGE.Theming.OCInputFrame searchTextFrame;

        private System.Windows.Forms.TreeView functionTree;
        private OpenCAGE.Theming.OCButton clearSearchBtn;
        private System.Windows.Forms.TextBox searchText;
    }
}
