namespace OpenCAGE
{
    partial class LevelBackupManager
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
            this.backupNameFrame = new OpenCAGE.Theming.OCInputFrame();
            this.backupListFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LevelBackupManager));
            this.deleteSelectedBackups = new OpenCAGE.Theming.OCButton();
            this.removeSelectedBackup = new OpenCAGE.Theming.OCButton();
            this.levelList = new OpenCAGE.Theming.OCComboBox();
            this.backupName = new System.Windows.Forms.TextBox();
            this.saveBackup = new OpenCAGE.Theming.OCButton();
            this.backupLabel = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.backupList = new System.Windows.Forms.ListView();
            this.backupNames = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.backupDates = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.backupContents = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.backupAllNow = new OpenCAGE.Theming.OCButton();
            this.revertConfigs = new OpenCAGE.Theming.OCButton();
            this.backupProgress = new OpenCAGE.Theming.OCProgressBar();
            this.components = new System.ComponentModel.Container();
            this.backupFolder = new OpenCAGE.Theming.OCButton();
            this.folderMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.currentFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.chooseFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.resetFolder = new System.Windows.Forms.ToolStripMenuItem();
            this.folderPicker = new System.Windows.Forms.FolderBrowserDialog();
            this.folderMenu.SuspendLayout();
            this.levelListFrame.SuspendLayout();
            this.backupNameFrame.SuspendLayout();
            this.backupListFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // backupFolder
            //
            this.backupFolder.AccessibleName = "Backup directory";
            this.backupFolder.Location = new System.Drawing.Point(360, 60);
            this.backupFolder.Name = "backupFolder";
            this.backupFolder.Size = new System.Drawing.Size(23, 23);
            this.backupFolder.TabIndex = 14;
            this.backupFolder.UseVisualStyleBackColor = true;
            this.backupFolder.Click += new System.EventHandler(this.backupFolder_Click);
            //
            // folderMenu
            //
            this.folderMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.currentFolder,
            this.chooseFolder,
            this.resetFolder});
            this.folderMenu.Name = "folderMenu";
            //
            // currentFolder
            //
            this.currentFolder.Enabled = false;
            this.currentFolder.Name = "currentFolder";
            this.currentFolder.Text = "Current folder";
            //
            // chooseFolder
            //
            this.chooseFolder.Name = "chooseFolder";
            this.chooseFolder.Text = "Choose backup folder for this install...";
            this.chooseFolder.Click += new System.EventHandler(this.chooseFolder_Click);
            //
            // resetFolder
            //
            this.resetFolder.Name = "resetFolder";
            this.resetFolder.Text = "Use default folder";
            this.resetFolder.Click += new System.EventHandler(this.resetFolder_Click);
            //
            // folderPicker
            //
            this.folderPicker.Description = "Choose a dedicated backup folder for this install. Existing backups stay in their original folder.";
            // 
            // deleteSelectedBackups
            // 
            this.deleteSelectedBackups.Location = new System.Drawing.Point(710, 518);
            this.deleteSelectedBackups.Name = "deleteSelectedBackups";
            this.deleteSelectedBackups.Size = new System.Drawing.Size(180, 23);
            this.deleteSelectedBackups.TabIndex = 1;
            this.deleteSelectedBackups.Text = "Delete Checked Backups";
            this.deleteSelectedBackups.UseVisualStyleBackColor = true;
            this.deleteSelectedBackups.Click += new System.EventHandler(this.deleteSelectedBackups_Click);
            // 
            // removeSelectedBackup
            // 
            this.removeSelectedBackup.Location = new System.Drawing.Point(524, 518);
            this.removeSelectedBackup.Name = "removeSelectedBackup";
            this.removeSelectedBackup.Size = new System.Drawing.Size(180, 23);
            this.removeSelectedBackup.TabIndex = 2;
            this.removeSelectedBackup.Text = "Restore Selected Backup";
            this.removeSelectedBackup.UseVisualStyleBackColor = true;
            this.removeSelectedBackup.Click += new System.EventHandler(this.restoreSelectedBackup);
            // 
            // levelList
            // 
            this.levelList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.levelList.FormattingEnabled = true;
            this.levelList.Name = "levelList";
            this.levelList.SelectedIndexChanged += new System.EventHandler(this.levelList_SelectedIndexChanged);
            // 
            // backupName
            // 
            this.backupName.Name = "backupName";
            // 
            // saveBackup
            // 
            this.saveBackup.Location = new System.Drawing.Point(780, 59);
            this.saveBackup.Name = "saveBackup";
            this.saveBackup.Size = new System.Drawing.Size(111, 23);
            this.saveBackup.TabIndex = 7;
            this.saveBackup.Text = "Backup Level Now";
            this.saveBackup.UseVisualStyleBackColor = true;
            this.saveBackup.Click += new System.EventHandler(this.saveBackup_Click);
            // 
            // backupLabel
            // 
            this.backupLabel.AutoSize = true;
            this.backupLabel.Location = new System.Drawing.Point(502, 45);
            this.backupLabel.Name = "backupLabel";
            this.backupLabel.Size = new System.Drawing.Size(78, 13);
            this.backupLabel.TabIndex = 8;
            this.backupLabel.Text = "Create Backup";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "Level";
            // 
            // backupList
            // 
            this.backupList.CheckBoxes = true;
            this.backupList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.backupNames,
            this.backupDates,
            this.backupContents});
            this.backupList.FullRowSelect = true;
            this.backupList.GridLines = true;
            this.backupList.HideSelection = false;
            this.backupList.Name = "backupList";
            this.backupList.ShowItemToolTips = true;
            this.backupList.UseCompatibleStateImageBehavior = false;
            this.backupList.View = System.Windows.Forms.View.Details;
            // 
            // backupNames
            // 
            this.backupNames.Text = "Name";
            this.backupNames.Width = 472;
            // 
            // backupDates
            // 
            this.backupDates.Text = "Date";
            this.backupDates.Width = 190;
            // 
            // backupContents
            // 
            this.backupContents.Text = "Details";
            this.backupContents.Width = 211;
            // 
            // backupAllNow
            // 
            this.backupAllNow.Location = new System.Drawing.Point(12, 518);
            this.backupAllNow.Name = "backupAllNow";
            this.backupAllNow.Size = new System.Drawing.Size(180, 23);
            this.backupAllNow.TabIndex = 11;
            this.backupAllNow.Text = "Backup All Levels Now";
            this.backupAllNow.UseVisualStyleBackColor = true;
            this.backupAllNow.Click += new System.EventHandler(this.backupAllNow_Click);
            // 
            // revertConfigs
            // 
            this.revertConfigs.Location = new System.Drawing.Point(198, 518);
            this.revertConfigs.Name = "revertConfigs";
            this.revertConfigs.Size = new System.Drawing.Size(180, 23);
            this.revertConfigs.TabIndex = 12;
            this.revertConfigs.Text = "Revert Configs";
            this.revertConfigs.UseVisualStyleBackColor = true;
            this.revertConfigs.Click += new System.EventHandler(this.revertConfigs_Click);
            // 
            // backupProgress
            // 
            this.backupProgress.Location = new System.Drawing.Point(12, 496);
            this.backupProgress.MarqueeAnimationSpeed = 30;
            this.backupProgress.Name = "backupProgress";
            this.backupProgress.Size = new System.Drawing.Size(878, 16);
            this.backupProgress.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.backupProgress.TabIndex = 13;
            this.backupProgress.Visible = false;
            // 
            // LevelBackupManager
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(903, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(903, 550);
            this.Controls.Add(this.backupFolder);
            this.Controls.Add(this.backupProgress);
            this.Controls.Add(this.revertConfigs);
            this.Controls.Add(this.backupAllNow);
            // backupListFrame
            this.backupListFrame.Name = "backupListFrame";
            this.backupListFrame.Location = new System.Drawing.Point(12, 88);
            this.backupListFrame.Size = new System.Drawing.Size(878, 404);
            this.backupListFrame.TabIndex = 10;
            this.backupListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.backupList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.backupList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.backupListFrame.Controls.Add(this.backupList);
            this.Controls.Add(this.backupListFrame);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.backupLabel);
            this.Controls.Add(this.saveBackup);
            // backupNameFrame
            this.backupNameFrame.Name = "backupNameFrame";
            this.backupNameFrame.Location = new System.Drawing.Point(505, 59);
            this.backupNameFrame.Size = new System.Drawing.Size(269, 24);
            this.backupNameFrame.TabIndex = 6;
            this.backupName.Size = new System.Drawing.Size(269, 20);
            this.backupName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.backupNameFrame.Controls.Add(this.backupName);
            this.Controls.Add(this.backupNameFrame);
            // levelListFrame
            this.levelListFrame.Name = "levelListFrame";
            this.levelListFrame.Location = new System.Drawing.Point(12, 59);
            this.levelListFrame.Size = new System.Drawing.Size(342, 25);
            this.levelListFrame.TabIndex = 5;
            this.levelList.Size = new System.Drawing.Size(342, 21);
            this.levelListFrame.Controls.Add(this.levelList);
            this.Controls.Add(this.levelListFrame);
            this.Controls.Add(this.removeSelectedBackup);
            this.Controls.Add(this.deleteSelectedBackups);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "LevelBackupManager";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Backup Manager";
            this.folderMenu.ResumeLayout(false);
            this.levelListFrame.ResumeLayout(false);
            this.levelListFrame.PerformLayout();
            this.backupNameFrame.ResumeLayout(false);
            this.backupNameFrame.PerformLayout();
            this.backupListFrame.ResumeLayout(false);
            this.backupListFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame levelListFrame;
        private OpenCAGE.Theming.OCInputFrame backupNameFrame;
        private OpenCAGE.Theming.OCInputFrame backupListFrame;
        private OpenCAGE.Theming.OCButton backupFolder;
        private System.Windows.Forms.ContextMenuStrip folderMenu;
        private System.Windows.Forms.ToolStripMenuItem currentFolder;
        private System.Windows.Forms.ToolStripMenuItem chooseFolder;
        private System.Windows.Forms.ToolStripMenuItem resetFolder;
        private System.Windows.Forms.FolderBrowserDialog folderPicker;
        private OpenCAGE.Theming.OCButton deleteSelectedBackups;
        private OpenCAGE.Theming.OCButton removeSelectedBackup;
        private OpenCAGE.Theming.OCComboBox levelList;
        private System.Windows.Forms.TextBox backupName;
        private OpenCAGE.Theming.OCButton saveBackup;
        private System.Windows.Forms.Label backupLabel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListView backupList;
        private System.Windows.Forms.ColumnHeader backupNames;
        private System.Windows.Forms.ColumnHeader backupDates;
        private OpenCAGE.Theming.OCButton backupAllNow;
        private System.Windows.Forms.ColumnHeader backupContents;
        private OpenCAGE.Theming.OCButton revertConfigs;
        private OpenCAGE.Theming.OCProgressBar backupProgress;
    }
}

