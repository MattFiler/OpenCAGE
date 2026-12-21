namespace AlienPAK
{
    partial class ModelImportPreview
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
            this.hierarchyTreeFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModelImportPreview));
            this.hierarchyTree = new System.Windows.Forms.TreeView();
            this.previewHost = new System.Windows.Forms.Integration.ElementHost();
            this.modelImportPreviewWPF1 = new AlienPAK.ModelImportPreviewWPF();
            this.importBtn = new OpenCAGE.Theming.OCButton();
            this.cancelBtn = new OpenCAGE.Theming.OCButton();
            this.pickMaterialBtn = new OpenCAGE.Theming.OCButton();
            this.generateMaterialBtn = new OpenCAGE.Theming.OCButton();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.statusLabel = new System.Windows.Forms.Label();
            this.panelButtons.SuspendLayout();
            this.hierarchyTreeFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // statusLabel
            //
            this.statusLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.statusLabel.Location = new System.Drawing.Point(0, 0);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            this.statusLabel.Size = new System.Drawing.Size(800, 38);
            this.statusLabel.TabIndex = 3;
            // 
            // hierarchyTree
            // 
            this.hierarchyTree.Name = "hierarchyTree";
            // 
            // previewHost
            // 
            this.previewHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.previewHost.Location = new System.Drawing.Point(320, 0);
            this.previewHost.Name = "previewHost";
            this.previewHost.Size = new System.Drawing.Size(480, 450);
            this.previewHost.TabIndex = 1;
            this.previewHost.Child = this.modelImportPreviewWPF1;
            // 
            // importBtn
            // 
            this.importBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.importBtn.Location = new System.Drawing.Point(538, 5);
            this.importBtn.Name = "importBtn";
            this.importBtn.Size = new System.Drawing.Size(120, 28);
            this.importBtn.TabIndex = 0;
            this.importBtn.Text = "Import";
            this.importBtn.UseVisualStyleBackColor = true;
            // 
            // cancelBtn
            // 
            this.cancelBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelBtn.Location = new System.Drawing.Point(668, 5);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Size = new System.Drawing.Size(120, 28);
            this.cancelBtn.TabIndex = 1;
            this.cancelBtn.Text = "Cancel";
            this.cancelBtn.UseVisualStyleBackColor = true;
            // 
            // pickMaterialBtn
            // 
            this.pickMaterialBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.pickMaterialBtn.Location = new System.Drawing.Point(12, 5);
            this.pickMaterialBtn.Name = "pickMaterialBtn";
            this.pickMaterialBtn.Size = new System.Drawing.Size(190, 28);
            this.pickMaterialBtn.TabIndex = 2;
            this.pickMaterialBtn.Text = "Pick material for selected";
            this.pickMaterialBtn.UseVisualStyleBackColor = true;
            //
            // generateMaterialBtn
            //
            this.generateMaterialBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.generateMaterialBtn.Location = new System.Drawing.Point(208, 5);
            this.generateMaterialBtn.Name = "generateMaterialBtn";
            this.generateMaterialBtn.Size = new System.Drawing.Size(230, 28);
            this.generateMaterialBtn.TabIndex = 3;
            this.generateMaterialBtn.Text = "Edit generated material...";
            this.generateMaterialBtn.UseVisualStyleBackColor = true;
            //
            // panelButtons
            //
            this.panelButtons.Controls.Add(this.pickMaterialBtn);
            this.panelButtons.Controls.Add(this.generateMaterialBtn);
            this.panelButtons.Controls.Add(this.importBtn);
            this.panelButtons.Controls.Add(this.cancelBtn);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(0, 450);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(800, 45);
            this.panelButtons.TabIndex = 2;
            // 
            // ModelImportPreview
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(800, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 531);
            this.Controls.Add(this.previewHost);
            // hierarchyTreeFrame
            this.hierarchyTreeFrame.Name = "hierarchyTreeFrame";
            this.hierarchyTreeFrame.Dock = System.Windows.Forms.DockStyle.Left;
            this.hierarchyTreeFrame.Location = new System.Drawing.Point(0, 0);
            this.hierarchyTreeFrame.Size = new System.Drawing.Size(320, 450);
            this.hierarchyTreeFrame.TabIndex = 0;
            this.hierarchyTreeFrame.Padding = new System.Windows.Forms.Padding(5);
            this.hierarchyTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hierarchyTree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.hierarchyTreeFrame.Controls.Add(this.hierarchyTree);
            this.Controls.Add(this.hierarchyTreeFrame);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MinimumSize = new System.Drawing.Size(600, 405);
            this.Name = "ModelImportPreview";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Model import preview";
            this.panelButtons.ResumeLayout(false);
            this.hierarchyTreeFrame.ResumeLayout(false);
            this.hierarchyTreeFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame hierarchyTreeFrame;

        private System.Windows.Forms.TreeView hierarchyTree;
        private System.Windows.Forms.Integration.ElementHost previewHost;
        private OpenCAGE.Theming.OCButton importBtn;
        private OpenCAGE.Theming.OCButton cancelBtn;
        private OpenCAGE.Theming.OCButton pickMaterialBtn;
        private OpenCAGE.Theming.OCButton generateMaterialBtn;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Label statusLabel;
        private ModelImportPreviewWPF modelImportPreviewWPF1;
    }
}
