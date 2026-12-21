namespace OpenCAGE.ConfigEditors
{
    partial class ViewconeEditor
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
            this.viewconeSetsFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewconeEditor));
            this.label22 = new System.Windows.Forms.Label();
            this.viewconeSets = new OpenCAGE.Theming.OCComboBox();
            this.tabControl1 = new OpenCAGE.Theming.OCTabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.viewCone1 = new ViewCone();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.liveStatus = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.viewconeSetsFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(288, 577);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(0, 13);
            this.label22.TabIndex = 411;
            // 
            // viewconeSets
            // 
            this.viewconeSets.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.viewconeSets.FormattingEnabled = true;
            this.viewconeSets.Name = "viewconeSets";
            this.viewconeSets.SelectedIndexChanged += new System.EventHandler(this.viewconeSets_SelectedIndexChanged);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(12, 76);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(449, 380);
            this.tabControl1.TabIndex = 466;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.viewCone1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(441, 354);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "tabPage1";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // viewCone1
            // 
            this.viewCone1.Location = new System.Drawing.Point(0, 0);
            this.viewCone1.Name = "viewCone1";
            this.viewCone1.Size = new System.Drawing.Size(442, 354);
            this.viewCone1.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(441, 354);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "tabPage2";
            this.tabPage2.UseVisualStyleBackColor = true;            // 
            // liveStatus
            // 
            this.liveStatus.Location = new System.Drawing.Point(12, 460);
            this.liveStatus.Name = "liveStatus";
            this.liveStatus.Size = new System.Drawing.Size(446, 39);
            this.liveStatus.TabIndex = 467;
            // 
            // ViewconeEditor
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(468, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(468, 503);
            this.Controls.Add(this.liveStatus);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.label22);
            // viewconeSetsFrame
            this.viewconeSetsFrame.Name = "viewconeSetsFrame";
            this.viewconeSetsFrame.Location = new System.Drawing.Point(12, 47);
            this.viewconeSetsFrame.Size = new System.Drawing.Size(446, 25);
            this.viewconeSetsFrame.TabIndex = 409;
            this.viewconeSets.Size = new System.Drawing.Size(446, 21);
            this.viewconeSetsFrame.Controls.Add(this.viewconeSets);
            this.Controls.Add(this.viewconeSetsFrame);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "ViewconeEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Viewcone Editor";
            this.Load += new System.EventHandler(this.ViewconeEditor_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.viewconeSetsFrame.ResumeLayout(false);
            this.viewconeSetsFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame viewconeSetsFrame;
        private System.Windows.Forms.Label label22;
        private OpenCAGE.Theming.OCComboBox viewconeSets;
        private OpenCAGE.Theming.OCTabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label liveStatus;
        private ViewCone viewCone1;
    }
}
