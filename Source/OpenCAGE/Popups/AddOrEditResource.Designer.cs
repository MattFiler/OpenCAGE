namespace OpenCAGE
{
    partial class AddOrEditResource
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
            this.resourceTypeFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddOrEditResource));
            this.resource_panel = new System.Windows.Forms.Panel();
            this.addResource = new OpenCAGE.Theming.OCButton();
            this.deleteResource = new OpenCAGE.Theming.OCButton();
            this.resourceType = new OpenCAGE.Theming.OCComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.resourceTypeFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // resource_panel
            // 
            this.resource_panel.AutoScroll = true;
            this.resource_panel.Location = new System.Drawing.Point(12, 48);
            this.resource_panel.Name = "resource_panel";
            this.resource_panel.Size = new System.Drawing.Size(915, 538);
            this.resource_panel.TabIndex = 1;
            // 
            // addResource
            // 
            this.addResource.Location = new System.Drawing.Point(6, 45);
            this.addResource.Name = "addResource";
            this.addResource.Size = new System.Drawing.Size(148, 23);
            this.addResource.TabIndex = 4;
            this.addResource.Text = "Add New Reference";
            this.addResource.UseVisualStyleBackColor = true;
            this.addResource.Click += new System.EventHandler(this.addResource_Click);
            // 
            // deleteResource
            // 
            this.deleteResource.Location = new System.Drawing.Point(160, 45);
            this.deleteResource.Name = "deleteResource";
            this.deleteResource.Size = new System.Drawing.Size(148, 23);
            this.deleteResource.TabIndex = 5;
            this.deleteResource.Text = "Delete Existing Reference";
            this.deleteResource.UseVisualStyleBackColor = true;
            this.deleteResource.Click += new System.EventHandler(this.deleteResource_Click);
            // 
            // resourceType
            // 
            this.resourceType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.resourceType.FormattingEnabled = true;
            this.resourceType.Items.AddRange(new object[] {
            "RENDERABLE_INSTANCE",
            "COLLISION_MAPPING",
            "ANIMATED_MODEL",
            "DYNAMIC_PHYSICS_SYSTEM"});
            this.resourceType.Name = "resourceType";
            // 
            // groupBox1
            // 
            // resourceTypeFrame
            this.resourceTypeFrame.Name = "resourceTypeFrame";
            this.resourceTypeFrame.Location = new System.Drawing.Point(6, 17);
            this.resourceTypeFrame.Size = new System.Drawing.Size(302, 25);
            this.resourceTypeFrame.TabIndex = 6;
            this.resourceType.Size = new System.Drawing.Size(302, 21);
            this.resourceTypeFrame.Controls.Add(this.resourceType);
            this.groupBox1.Controls.Add(this.resourceTypeFrame);
            this.groupBox1.Controls.Add(this.addResource);
            this.groupBox1.Controls.Add(this.deleteResource);
            this.groupBox1.Location = new System.Drawing.Point(12, 592);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(315, 75);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Modify Resource References";
            // 
            // AddOrEditResource
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(936, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(936, 679);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.resource_panel);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "AddOrEditResource";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Resource Reference Editor";
            this.groupBox1.ResumeLayout(false);
            this.resourceTypeFrame.ResumeLayout(false);
            this.resourceTypeFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame resourceTypeFrame;

        private System.Windows.Forms.Panel resource_panel;
        private OpenCAGE.Theming.OCButton addResource;
        private OpenCAGE.Theming.OCButton deleteResource;
        private OpenCAGE.Theming.OCComboBox resourceType;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}
