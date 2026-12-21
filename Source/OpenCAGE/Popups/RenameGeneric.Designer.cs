namespace OpenCAGE
{
    partial class RenameGeneric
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
            this.entity_nameFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RenameGeneric));
            this.entity_name = new System.Windows.Forms.TextBox();
            this.save_entity_name = new OpenCAGE.Theming.OCButton();
            this.label1 = new System.Windows.Forms.Label();
            this.entity_nameFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // entity_name
            // 
            this.entity_name.Name = "entity_name";
            // 
            // save_entity_name
            // 
            this.save_entity_name.Location = new System.Drawing.Point(599, 88);
            this.save_entity_name.Name = "save_entity_name";
            this.save_entity_name.Size = new System.Drawing.Size(147, 23);
            this.save_entity_name.TabIndex = 4;
            this.save_entity_name.Text = "Save";
            this.save_entity_name.UseVisualStyleBackColor = true;
            this.save_entity_name.Click += new System.EventHandler(this.save_entity_name_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Composite Name";
            // 
            // RenameGeneric
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(758, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(758, 123);
            // entity_nameFrame
            this.entity_nameFrame.Name = "entity_nameFrame";
            this.entity_nameFrame.Location = new System.Drawing.Point(14, 62);
            this.entity_nameFrame.Size = new System.Drawing.Size(731, 24);
            this.entity_nameFrame.TabIndex = 0;
            this.entity_name.Size = new System.Drawing.Size(731, 20);
            this.entity_name.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.entity_nameFrame.Controls.Add(this.entity_name);
            this.Controls.Add(this.entity_nameFrame);
            this.Controls.Add(this.save_entity_name);
            this.Controls.Add(this.label1);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "RenameGeneric";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rename Composite";
            this.entity_nameFrame.ResumeLayout(false);
            this.entity_nameFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame entity_nameFrame;
        private System.Windows.Forms.TextBox entity_name;
        private OpenCAGE.Theming.OCButton save_entity_name;
        private System.Windows.Forms.Label label1;
    }
}
