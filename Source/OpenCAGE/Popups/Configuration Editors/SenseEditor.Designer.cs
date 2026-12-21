namespace OpenCAGE.ConfigEditors
{
    partial class SenseEditor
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
            this.charactersFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SenseEditor));
            this.tabControl1 = new OpenCAGE.Theming.OCTabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.set1Normal = new ConfigEditors.SenseSet();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.set1Heightened = new ConfigEditors.SenseSet();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.set2 = new ConfigEditors.SenseSet();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.set3 = new ConfigEditors.SenseSet();
            this.characters = new OpenCAGE.Theming.OCComboBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.charactersFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(11, 75);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(460, 419);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.set1Normal);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(452, 393);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Set 1 Normal";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // set1Normal
            // 
            this.set1Normal.Location = new System.Drawing.Point(6, 4);
            this.set1Normal.Name = "set1Normal";
            this.set1Normal.Size = new System.Drawing.Size(441, 384);
            this.set1Normal.TabIndex = 2;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.set1Heightened);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(452, 393);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Set 1 Heightened";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // set1Heightened
            // 
            this.set1Heightened.Location = new System.Drawing.Point(6, 4);
            this.set1Heightened.Name = "set1Heightened";
            this.set1Heightened.Size = new System.Drawing.Size(441, 384);
            this.set1Heightened.TabIndex = 2;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.set2);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(452, 393);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Set 2";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // set2
            // 
            this.set2.Location = new System.Drawing.Point(6, 4);
            this.set2.Name = "set2";
            this.set2.Size = new System.Drawing.Size(441, 384);
            this.set2.TabIndex = 2;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.set3);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(452, 393);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Set 3";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // set3
            // 
            this.set3.Location = new System.Drawing.Point(6, 4);
            this.set3.Name = "set3";
            this.set3.Size = new System.Drawing.Size(441, 384);
            this.set3.TabIndex = 2;
            // 
            // characters
            // 
            this.characters.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.characters.FormattingEnabled = true;
            this.characters.Name = "characters";
            this.characters.SelectedIndexChanged += new System.EventHandler(this.characters_SelectedIndexChanged);
            // 
            // SenseEditor
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(481, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(481, 502);
            // charactersFrame
            this.charactersFrame.Name = "charactersFrame";
            this.charactersFrame.Location = new System.Drawing.Point(12, 46);
            this.charactersFrame.Size = new System.Drawing.Size(456, 25);
            this.charactersFrame.TabIndex = 1;
            this.characters.Size = new System.Drawing.Size(456, 21);
            this.charactersFrame.Controls.Add(this.characters);
            this.Controls.Add(this.charactersFrame);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "SenseEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sense Editor";
            this.Load += new System.EventHandler(this.SenseEditor_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.charactersFrame.ResumeLayout(false);
            this.charactersFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame charactersFrame;

        private OpenCAGE.Theming.OCTabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private ConfigEditors.SenseSet set1Normal;
        private ConfigEditors.SenseSet set1Heightened;
        private System.Windows.Forms.TabPage tabPage3;
        private ConfigEditors.SenseSet set2;
        private System.Windows.Forms.TabPage tabPage4;
        private ConfigEditors.SenseSet set3;
        private OpenCAGE.Theming.OCComboBox characters;
    }
}
