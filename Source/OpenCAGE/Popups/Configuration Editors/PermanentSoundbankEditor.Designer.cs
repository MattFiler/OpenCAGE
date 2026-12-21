namespace OpenCAGE.ConfigEditors
{
    partial class PermanentSoundbankEditor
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
            this.permaSoundbanksFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PermanentSoundbankEditor));
            this.removeSelected = new OpenCAGE.Theming.OCButton();
            this.addNew = new OpenCAGE.Theming.OCButton();
            this.permaSoundbanks = new OpenCAGE.Theming.OCListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.permaSoundbanksFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // removeSelected
            // 
            this.removeSelected.Location = new System.Drawing.Point(450, 411);
            this.removeSelected.Name = "removeSelected";
            this.removeSelected.Size = new System.Drawing.Size(136, 33);
            this.removeSelected.TabIndex = 329;
            this.removeSelected.Text = "Remove Selected";
            this.removeSelected.UseVisualStyleBackColor = true;
            this.removeSelected.Click += new System.EventHandler(this.removeSelected_Click);
            // 
            // addNew
            // 
            this.addNew.Location = new System.Drawing.Point(308, 411);
            this.addNew.Name = "addNew";
            this.addNew.Size = new System.Drawing.Size(136, 33);
            this.addNew.TabIndex = 328;
            this.addNew.Text = "Add New";
            this.addNew.UseVisualStyleBackColor = true;
            this.addNew.Click += new System.EventHandler(this.addNew_Click);
            // 
            // permaSoundbanks
            // 
            this.permaSoundbanks.FormattingEnabled = true;
            this.permaSoundbanks.Name = "permaSoundbanks";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(170, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Permanently Loaded Soundbanks:";            // 
            // PermanentSoundbankEditor
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(598, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(598, 456);
            this.Controls.Add(this.removeSelected);
            this.Controls.Add(this.addNew);
            // permaSoundbanksFrame
            this.permaSoundbanksFrame.Name = "permaSoundbanksFrame";
            this.permaSoundbanksFrame.Location = new System.Drawing.Point(15, 63);
            this.permaSoundbanksFrame.Size = new System.Drawing.Size(571, 342);
            this.permaSoundbanksFrame.TabIndex = 1;
            this.permaSoundbanksFrame.Padding = new System.Windows.Forms.Padding(5);
            this.permaSoundbanks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.permaSoundbanks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.permaSoundbanksFrame.Controls.Add(this.permaSoundbanks);
            this.Controls.Add(this.permaSoundbanksFrame);
            this.Controls.Add(this.label1);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "PermanentSoundbankEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Permanent Soundbank Editor";
            this.permaSoundbanksFrame.ResumeLayout(false);
            this.permaSoundbanksFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame permaSoundbanksFrame;

        private System.Windows.Forms.Label label1;
        private OpenCAGE.Theming.OCListBox permaSoundbanks;
        private OpenCAGE.Theming.OCButton addNew;
        private OpenCAGE.Theming.OCButton removeSelected;
    }
}
