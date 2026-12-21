namespace OpenCAGE.ConfigEditors
{
    partial class PhysicalMaterialEditor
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
            this.materialListFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PhysicalMaterialEditor));
            this.materialList = new OpenCAGE.Theming.OCListBox();
            this.addNew = new OpenCAGE.Theming.OCButton();
            this.removeSelected = new OpenCAGE.Theming.OCButton();
            this.materialListFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // materialList
            // 
            this.materialList.FormattingEnabled = true;
            this.materialList.Name = "materialList";
            // 
            // addNew
            // 
            this.addNew.Location = new System.Drawing.Point(12, 552);
            this.addNew.Name = "addNew";
            this.addNew.Size = new System.Drawing.Size(128, 32);
            this.addNew.TabIndex = 2;
            this.addNew.Text = "Add New";
            this.addNew.UseVisualStyleBackColor = true;
            this.addNew.Click += new System.EventHandler(this.addNew_Click);
            // 
            // removeSelected
            // 
            this.removeSelected.Location = new System.Drawing.Point(146, 552);
            this.removeSelected.Name = "removeSelected";
            this.removeSelected.Size = new System.Drawing.Size(128, 32);
            this.removeSelected.TabIndex = 3;
            this.removeSelected.Text = "Remove Selected";
            this.removeSelected.UseVisualStyleBackColor = true;
            this.removeSelected.Click += new System.EventHandler(this.removeSelected_Click);            // 
            // PhysicalMaterialEditor
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(724, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(724, 594);
            this.Controls.Add(this.removeSelected);
            this.Controls.Add(this.addNew);
            // materialListFrame
            this.materialListFrame.Name = "materialListFrame";
            this.materialListFrame.Location = new System.Drawing.Point(12, 48);
            this.materialListFrame.Size = new System.Drawing.Size(698, 498);
            this.materialListFrame.TabIndex = 1;
            this.materialListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.materialList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.materialListFrame.Controls.Add(this.materialList);
            this.Controls.Add(this.materialListFrame);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "PhysicalMaterialEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Physical Materials Editor";
            this.materialListFrame.ResumeLayout(false);
            this.materialListFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame materialListFrame;
        private OpenCAGE.Theming.OCListBox materialList;
        private OpenCAGE.Theming.OCButton addNew;
        private OpenCAGE.Theming.OCButton removeSelected;
    }
}
