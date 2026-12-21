namespace OpenCAGE.ConfigEditors
{
    partial class LevelTextDBEditor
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
            this.levelListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            this.levelLabel = new System.Windows.Forms.Label();
            this.levelList = new OpenCAGE.Theming.OCListBox();
            this.sharedGroup = new System.Windows.Forms.GroupBox();
            this.sharedDbList = new System.Windows.Forms.CheckedListBox();
            this.editSharedDb = new OpenCAGE.Theming.OCButton();
            this.addStandardDbs = new OpenCAGE.Theming.OCButton();
            this.copyLevelDbs = new OpenCAGE.Theming.OCButton();
            this.missingLabel = new System.Windows.Forms.Label();
            this.localGroup = new System.Windows.Forms.GroupBox();
            this.localDbList = new System.Windows.Forms.CheckedListBox();
            this.newLocalDb = new OpenCAGE.Theming.OCButton();
            this.editLocalDb = new OpenCAGE.Theming.OCButton();
            this.localHint = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.sharedGroup.SuspendLayout();
            this.localGroup.SuspendLayout();
            this.levelListFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // levelLabel
            //
            this.levelLabel.AutoSize = true;
            this.levelLabel.Location = new System.Drawing.Point(12, 45);
            this.levelLabel.Name = "levelLabel";
            this.levelLabel.Size = new System.Drawing.Size(36, 13);
            this.levelLabel.TabIndex = 0;
            this.levelLabel.Text = "Level:";
            //
            // levelList
            //
            this.levelList.FormattingEnabled = true;
            this.levelList.IntegralHeight = false;
            this.levelList.Name = "levelList";
            this.toolTip1.SetToolTip(this.levelList, "The config keys a level by its folder name, so two levels with the same folder na" +
        "me would share an entry.");
            this.levelList.SelectedIndexChanged += new System.EventHandler(this.levelList_SelectedIndexChanged);
            //
            // sharedGroup
            //
            this.sharedGroup.Controls.Add(this.sharedDbList);
            this.sharedGroup.Controls.Add(this.addStandardDbs);
            this.sharedGroup.Controls.Add(this.copyLevelDbs);
            this.sharedGroup.Controls.Add(this.editSharedDb);
            this.sharedGroup.Controls.Add(this.missingLabel);
            this.sharedGroup.Location = new System.Drawing.Point(270, 48);
            this.sharedGroup.Name = "sharedGroup";
            this.sharedGroup.Size = new System.Drawing.Size(380, 516);
            this.sharedGroup.TabIndex = 2;
            this.sharedGroup.TabStop = false;
            this.sharedGroup.Text = "Shared databases (DATA/TEXT)";
            //
            // sharedDbList
            //
            this.sharedDbList.CheckOnClick = true;
            this.sharedDbList.FormattingEnabled = true;
            this.sharedDbList.IntegralHeight = false;
            this.sharedDbList.Location = new System.Drawing.Point(12, 22);
            this.sharedDbList.Name = "sharedDbList";
            this.sharedDbList.Size = new System.Drawing.Size(356, 380);
            this.sharedDbList.TabIndex = 0;
            this.toolTip1.SetToolTip(this.sharedDbList, "Databases this level loads out of DATA/TEXT, written to DATA/LEVEL_TEXT_DATABASES" +
        ".XML.");
            this.sharedDbList.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.sharedDbList_ItemCheck);
            //
            // addStandardDbs
            //
            this.addStandardDbs.Location = new System.Drawing.Point(12, 410);
            this.addStandardDbs.Name = "addStandardDbs";
            this.addStandardDbs.Size = new System.Drawing.Size(150, 26);
            this.addStandardDbs.TabIndex = 1;
            this.addStandardDbs.Text = "Add Standard Set";
            this.addStandardDbs.UseVisualStyleBackColor = true;
            this.toolTip1.SetToolTip(this.addStandardDbs, "Tick the subtitle, conversation and bark databases every playable level loads: SS1-3, CV0-6 and G0000-G0003.");
            this.addStandardDbs.Click += new System.EventHandler(this.addStandardDbs_Click);
            //
            // copyLevelDbs
            //
            this.copyLevelDbs.Location = new System.Drawing.Point(168, 410);
            this.copyLevelDbs.Name = "copyLevelDbs";
            this.copyLevelDbs.Size = new System.Drawing.Size(150, 26);
            this.copyLevelDbs.TabIndex = 2;
            this.copyLevelDbs.Text = "Copy From Level...";
            this.copyLevelDbs.UseVisualStyleBackColor = true;
            this.toolTip1.SetToolTip(this.copyLevelDbs, "Tick what this level needs to show another level's strings: the standard set and that level's mission databases in DATA/TEXT. Databases already ticked stay ticked.");
            this.copyLevelDbs.Click += new System.EventHandler(this.copyLevelDbs_Click);
            //
            // editSharedDb
            //
            this.editSharedDb.Location = new System.Drawing.Point(12, 440);
            this.editSharedDb.Name = "editSharedDb";
            this.editSharedDb.Size = new System.Drawing.Size(220, 26);
            this.editSharedDb.TabIndex = 3;
            this.editSharedDb.Text = "Edit Selected Database Contents";
            this.editSharedDb.UseVisualStyleBackColor = true;
            this.toolTip1.SetToolTip(this.editSharedDb, "Open the localisation editor on the selected database, in every language.");
            this.editSharedDb.Click += new System.EventHandler(this.editSharedDb_Click);
            //
            // missingLabel
            //
            this.missingLabel.Location = new System.Drawing.Point(12, 470);
            this.missingLabel.Name = "missingLabel";
            this.missingLabel.Size = new System.Drawing.Size(356, 44);
            this.missingLabel.TabIndex = 4;
            //
            // localGroup
            //
            this.localGroup.Controls.Add(this.localDbList);
            this.localGroup.Controls.Add(this.newLocalDb);
            this.localGroup.Controls.Add(this.editLocalDb);
            this.localGroup.Controls.Add(this.localHint);
            this.localGroup.Location = new System.Drawing.Point(660, 48);
            this.localGroup.Name = "localGroup";
            this.localGroup.Size = new System.Drawing.Size(380, 516);
            this.localGroup.TabIndex = 3;
            this.localGroup.TabStop = false;
            this.localGroup.Text = "Databases inside the level";
            //
            // localDbList
            //
            this.localDbList.CheckOnClick = true;
            this.localDbList.FormattingEnabled = true;
            this.localDbList.IntegralHeight = false;
            this.localDbList.Location = new System.Drawing.Point(12, 22);
            this.localDbList.Name = "localDbList";
            this.localDbList.Size = new System.Drawing.Size(356, 410);
            this.localDbList.TabIndex = 0;
            this.toolTip1.SetToolTip(this.localDbList, "Databases shipped in the level\'s own TEXT folder, written to its TEXT/TEXT_DB_LIS" +
        "T.TXT. These add to the shared ones rather than replacing them.");
            this.localDbList.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.localDbList_ItemCheck);
            //
            // newLocalDb
            //
            this.newLocalDb.Location = new System.Drawing.Point(12, 440);
            this.newLocalDb.Name = "newLocalDb";
            this.newLocalDb.Size = new System.Drawing.Size(130, 26);
            this.newLocalDb.TabIndex = 1;
            this.newLocalDb.Text = "New Database...";
            this.newLocalDb.UseVisualStyleBackColor = true;
            this.toolTip1.SetToolTip(this.newLocalDb, "Create an empty database inside this level, in every language, and list it.");
            this.newLocalDb.Click += new System.EventHandler(this.newLocalDb_Click);
            //
            // editLocalDb
            //
            this.editLocalDb.Location = new System.Drawing.Point(148, 440);
            this.editLocalDb.Name = "editLocalDb";
            this.editLocalDb.Size = new System.Drawing.Size(220, 26);
            this.editLocalDb.TabIndex = 2;
            this.editLocalDb.Text = "Edit Selected Database Contents";
            this.editLocalDb.UseVisualStyleBackColor = true;
            this.toolTip1.SetToolTip(this.editLocalDb, "Open the localisation editor on the selected database, in every language.");
            this.editLocalDb.Click += new System.EventHandler(this.editLocalDb_Click);
            //
            // localHint
            //
            this.localHint.Location = new System.Drawing.Point(12, 470);
            this.localHint.Name = "localHint";
            this.localHint.Size = new System.Drawing.Size(356, 44);
            this.localHint.TabIndex = 3;
            //
            // LevelTextDBEditor
            //
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(1054, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1054, 577);
            this.Controls.Add(this.localGroup);
            this.Controls.Add(this.sharedGroup);
            // levelListFrame
            this.levelListFrame.Name = "levelListFrame";
            this.levelListFrame.Location = new System.Drawing.Point(15, 64);
            this.levelListFrame.Size = new System.Drawing.Size(240, 500);
            this.levelListFrame.TabIndex = 1;
            this.levelListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.levelList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.levelList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.levelListFrame.Controls.Add(this.levelList);
            this.Controls.Add(this.levelListFrame);
            this.Controls.Add(this.levelLabel);
            this.Controls.Add(this._titleBar);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "LevelTextDBEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Level Text Database Editor";
            this.sharedGroup.ResumeLayout(false);
            this.localGroup.ResumeLayout(false);
            this.levelListFrame.ResumeLayout(false);
            this.levelListFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame levelListFrame;

        private System.Windows.Forms.Label levelLabel;
        private OpenCAGE.Theming.OCListBox levelList;
        private System.Windows.Forms.GroupBox sharedGroup;
        private System.Windows.Forms.CheckedListBox sharedDbList;
        private OpenCAGE.Theming.OCButton editSharedDb;
        private OpenCAGE.Theming.OCButton addStandardDbs;
        private OpenCAGE.Theming.OCButton copyLevelDbs;
        private System.Windows.Forms.Label missingLabel;
        private System.Windows.Forms.GroupBox localGroup;
        private System.Windows.Forms.CheckedListBox localDbList;
        private OpenCAGE.Theming.OCButton newLocalDb;
        private OpenCAGE.Theming.OCButton editLocalDb;
        private System.Windows.Forms.Label localHint;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
