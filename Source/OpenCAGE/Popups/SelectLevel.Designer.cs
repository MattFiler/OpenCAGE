namespace OpenCAGE.Popups
{
    partial class SelectLevel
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
            this.env_listFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectLevel));
            this.load_commands_pak = new OpenCAGE.Theming.OCButton();
            this.env_list = new OpenCAGE.Theming.OCComboBox();
            this.env_listFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // load_commands_pak
            // 
            this.load_commands_pak.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.load_commands_pak.Location = new System.Drawing.Point(302, 48);
            this.load_commands_pak.Name = "load_commands_pak";
            this.load_commands_pak.Size = new System.Drawing.Size(86, 28);
            this.load_commands_pak.TabIndex = 174;
            this.load_commands_pak.Text = "Load";
            this.load_commands_pak.UseVisualStyleBackColor = true;
            this.load_commands_pak.Click += new System.EventHandler(this.load_commands_pak_Click);
            // 
            // env_list
            // 
            this.env_list.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.env_list.FormattingEnabled = true;
            this.env_list.Name = "env_list";
            this.env_list.SelectedIndexChanged += new System.EventHandler(this.env_list_SelectedIndexChanged);
            // 
            // SelectLevel
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(400, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 88);
            this.Controls.Add(this.load_commands_pak);
            // env_listFrame
            this.env_listFrame.Name = "env_listFrame";
            this.env_listFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.env_listFrame.Location = new System.Drawing.Point(12, 48);
            this.env_listFrame.Size = new System.Drawing.Size(284, 28);
            this.env_listFrame.TabIndex = 175;
            this.env_list.Size = new System.Drawing.Size(278, 21);
            this.env_listFrame.Controls.Add(this.env_list);
            this.Controls.Add(this.env_listFrame);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.MinimumSize = new System.Drawing.Size(400, 88);
            this.Name = "SelectLevel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select Level";
            this.TopMost = true;
            this.env_listFrame.ResumeLayout(false);
            this.env_listFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame env_listFrame;

        private OpenCAGE.Theming.OCButton load_commands_pak;
        private OpenCAGE.Theming.OCComboBox env_list;
    }
}
