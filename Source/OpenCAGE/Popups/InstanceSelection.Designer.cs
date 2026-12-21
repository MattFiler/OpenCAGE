namespace OpenCAGE
{
    partial class InstanceSelection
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
            this.instancesFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InstanceSelection));
            this.addInstance = new OpenCAGE.Theming.OCButton();
            this.instances = new OpenCAGE.Theming.OCComboBox();
            this.instancesFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // addInstance
            // 
            this.addInstance.Location = new System.Drawing.Point(764, 47);
            this.addInstance.Name = "addInstance";
            this.addInstance.Size = new System.Drawing.Size(88, 23);
            this.addInstance.TabIndex = 22;
            this.addInstance.Text = "Add";
            this.addInstance.UseVisualStyleBackColor = true;
            this.addInstance.Click += new System.EventHandler(this.addCharacter_Click);
            // 
            // instances
            // 
            this.instances.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.instances.FormattingEnabled = true;
            this.instances.Name = "instances";
            // 
            // InstanceSelection
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(864, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(864, 81);
            this.Controls.Add(this.addInstance);
            // instancesFrame
            this.instancesFrame.Name = "instancesFrame";
            this.instancesFrame.Location = new System.Drawing.Point(12, 46);
            this.instancesFrame.Size = new System.Drawing.Size(746, 25);
            this.instancesFrame.TabIndex = 21;
            this.instances.Size = new System.Drawing.Size(746, 21);
            this.instancesFrame.Controls.Add(this.instances);
            this.Controls.Add(this.instancesFrame);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "InstanceSelection";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add New Instance Reference";
            this.instancesFrame.ResumeLayout(false);
            this.instancesFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame instancesFrame;

        private OpenCAGE.Theming.OCButton addInstance;
        private OpenCAGE.Theming.OCComboBox instances;
    }
}
