namespace OpenCAGE
{
    partial class EditMaterial
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this._titleBar = new OpenCAGE.Theming.OCTitleBar();
            this.materialListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.materialSearchTextBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.duplicateMaterialBtn = new OpenCAGE.Theming.OCButton();
            this.deleteMaterialBtn = new OpenCAGE.Theming.OCButton();
            this.newMaterialBtn = new OpenCAGE.Theming.OCButton();
            this.materialList = new System.Windows.Forms.ListView();
            this.materialSearchClearButton = new OpenCAGE.Theming.OCButton();
            this.materialSearchButton = new OpenCAGE.Theming.OCButton();
            this.materialSearchTextBox = new System.Windows.Forms.TextBox();
            this.selectMaterialBtn = new OpenCAGE.Theming.OCButton();
            this.elementHost1 = new System.Windows.Forms.Integration.ElementHost();
            this.MaterialInfoWPF1 = new MaterialInfoWPF();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.materialListFrame.SuspendLayout();
            this.materialSearchTextBoxFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.duplicateMaterialBtn);
            this.splitContainer1.Panel1.Controls.Add(this.deleteMaterialBtn);
            this.splitContainer1.Panel1.Controls.Add(this.newMaterialBtn);
            // materialListFrame
            this.materialListFrame.Name = "materialListFrame";
            this.materialListFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.materialListFrame.Location = new System.Drawing.Point(3, 35);
            this.materialListFrame.Size = new System.Drawing.Size(394, 574);
            this.materialListFrame.TabIndex = 21;
            this.materialListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.materialList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.materialListFrame.Controls.Add(this.materialList);
            this.splitContainer1.Panel1.Controls.Add(this.materialListFrame);
            this.splitContainer1.Panel1.Controls.Add(this.materialSearchClearButton);
            this.splitContainer1.Panel1.Controls.Add(this.materialSearchButton);
            // materialSearchTextBoxFrame
            this.materialSearchTextBoxFrame.Name = "materialSearchTextBoxFrame";
            this.materialSearchTextBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.materialSearchTextBoxFrame.Location = new System.Drawing.Point(3, 6);
            this.materialSearchTextBoxFrame.Size = new System.Drawing.Size(236, 24);
            this.materialSearchTextBoxFrame.TabIndex = 24;
            this.materialSearchTextBox.Size = new System.Drawing.Size(236, 20);
            this.materialSearchTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.materialSearchTextBoxFrame.Controls.Add(this.materialSearchTextBox);
            this.splitContainer1.Panel1.Controls.Add(this.materialSearchTextBoxFrame);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.selectMaterialBtn);
            this.splitContainer1.Panel2.Controls.Add(this.elementHost1);
            this.splitContainer1.Size = new System.Drawing.Size(900, 650);
            this.splitContainer1.SplitterDistance = 400;
            this.splitContainer1.TabIndex = 0;
            // 
            // duplicateMaterialBtn
            // 
            this.duplicateMaterialBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.duplicateMaterialBtn.Location = new System.Drawing.Point(136, 615);
            this.duplicateMaterialBtn.Name = "duplicateMaterialBtn";
            this.duplicateMaterialBtn.Size = new System.Drawing.Size(128, 27);
            this.duplicateMaterialBtn.TabIndex = 27;
            this.duplicateMaterialBtn.Text = "Duplicate Selected";
            this.duplicateMaterialBtn.UseVisualStyleBackColor = true;
            this.duplicateMaterialBtn.Click += new System.EventHandler(this.duplicateMaterial_Click);
            //
            // deleteMaterialBtn
            //
            this.deleteMaterialBtn.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.deleteMaterialBtn.Location = new System.Drawing.Point(269, 615);
            this.deleteMaterialBtn.Name = "deleteMaterialBtn";
            this.deleteMaterialBtn.Size = new System.Drawing.Size(128, 27);
            this.deleteMaterialBtn.TabIndex = 29;
            this.deleteMaterialBtn.Text = "Delete Selected";
            this.deleteMaterialBtn.UseVisualStyleBackColor = true;
            this.deleteMaterialBtn.Click += new System.EventHandler(this.deleteMaterial_Click);
            //
            // newMaterialBtn
            //
            this.newMaterialBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.newMaterialBtn.Location = new System.Drawing.Point(3, 615);
            this.newMaterialBtn.Name = "newMaterialBtn";
            this.newMaterialBtn.Size = new System.Drawing.Size(128, 27);
            this.newMaterialBtn.TabIndex = 28;
            this.newMaterialBtn.Text = "New Material...";
            this.newMaterialBtn.UseVisualStyleBackColor = true;
            this.newMaterialBtn.Click += new System.EventHandler(this.newMaterial_Click);
            // 
            // materialList
            // 
            this.materialList.FullRowSelect = true;
            this.materialList.HideSelection = false;
            this.materialList.LabelWrap = false;
            this.materialList.MultiSelect = false;
            this.materialList.Name = "materialList";
            this.materialList.UseCompatibleStateImageBehavior = false;
            this.materialList.View = System.Windows.Forms.View.Details;
            this.materialList.SelectedIndexChanged += new System.EventHandler(this.materialList_SelectedIndexChanged);
            // 
            // materialSearchClearButton
            // 
            this.materialSearchClearButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.materialSearchClearButton.Location = new System.Drawing.Point(321, 6);
            this.materialSearchClearButton.Name = "materialSearchClearButton";
            this.materialSearchClearButton.Size = new System.Drawing.Size(76, 23);
            this.materialSearchClearButton.TabIndex = 26;
            this.materialSearchClearButton.Text = "Clear";
            this.materialSearchClearButton.UseVisualStyleBackColor = true;
            this.materialSearchClearButton.Click += new System.EventHandler(this.materialSearchClearButton_Click);
            // 
            // materialSearchButton
            // 
            this.materialSearchButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.materialSearchButton.Location = new System.Drawing.Point(245, 6);
            this.materialSearchButton.Name = "materialSearchButton";
            this.materialSearchButton.Size = new System.Drawing.Size(70, 23);
            this.materialSearchButton.TabIndex = 25;
            this.materialSearchButton.Text = "Search";
            this.materialSearchButton.UseVisualStyleBackColor = true;
            this.materialSearchButton.Click += new System.EventHandler(this.materialSearchButton_Click);
            // 
            // materialSearchTextBox
            // 
            this.materialSearchTextBox.Name = "materialSearchTextBox";
            this.materialSearchTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.materialSearchTextBox_KeyDown);
            // 
            // selectMaterialBtn
            // 
            this.selectMaterialBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.selectMaterialBtn.Location = new System.Drawing.Point(353, 608);
            this.selectMaterialBtn.Name = "selectMaterialBtn";
            this.selectMaterialBtn.Size = new System.Drawing.Size(140, 30);
            this.selectMaterialBtn.TabIndex = 22;
            this.selectMaterialBtn.Text = "Use This Material";
            this.selectMaterialBtn.UseVisualStyleBackColor = true;
            this.selectMaterialBtn.Click += new System.EventHandler(this.selectMaterial_Click);
            // 
            // elementHost1
            // 
            this.elementHost1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.elementHost1.Location = new System.Drawing.Point(0, 0);
            this.elementHost1.Name = "elementHost1";
            this.elementHost1.Size = new System.Drawing.Size(496, 650);
            this.elementHost1.TabIndex = 20;
            this.elementHost1.Text = "elementHost1";
            this.elementHost1.Child = this.MaterialInfoWPF1;
            // 
            // EditMaterial
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(900, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 686);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this._titleBar);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MinimumSize = new System.Drawing.Size(700, 505);
            this.Name = "EditMaterial";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Material Editor";
            this.Load += new System.EventHandler(this.EditMaterial_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.materialListFrame.ResumeLayout(false);
            this.materialListFrame.PerformLayout();
            this.materialSearchTextBoxFrame.ResumeLayout(false);
            this.materialSearchTextBoxFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame materialListFrame;
        private OpenCAGE.Theming.OCInputFrame materialSearchTextBoxFrame;

        private System.Windows.Forms.SplitContainer splitContainer1;
        private OpenCAGE.Theming.OCButton duplicateMaterialBtn;
        private OpenCAGE.Theming.OCButton deleteMaterialBtn;
        private OpenCAGE.Theming.OCButton newMaterialBtn;
        private System.Windows.Forms.ListView materialList;
        private OpenCAGE.Theming.OCButton materialSearchClearButton;
        private OpenCAGE.Theming.OCButton materialSearchButton;
        private System.Windows.Forms.TextBox materialSearchTextBox;
        private System.Windows.Forms.Integration.ElementHost elementHost1;
        private MaterialInfoWPF MaterialInfoWPF1;
        private OpenCAGE.Theming.OCButton selectMaterialBtn;
    }
}
