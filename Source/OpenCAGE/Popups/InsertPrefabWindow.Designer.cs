namespace OpenCAGE.Prefabs
{
    partial class InsertPrefabWindow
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
            this._treeFrame = new OpenCAGE.Theming.OCInputFrame();
            this._aboutFrame = new OpenCAGE.Theming.OCInputFrame();
            this._nameFrame = new OpenCAGE.Theming.OCInputFrame();
            this._characterFrame = new OpenCAGE.Theming.OCInputFrame();
            this._boxXFrame = new OpenCAGE.Theming.OCInputFrame();
            this._boxYFrame = new OpenCAGE.Theming.OCInputFrame();
            this._boxZFrame = new OpenCAGE.Theming.OCInputFrame();
            this._split = new System.Windows.Forms.SplitContainer();
            this._tree = new System.Windows.Forms.TreeView();
            this._rightPanel = new System.Windows.Forms.Panel();
            this._about = new System.Windows.Forms.TextBox();
            this._optionsPanel = new System.Windows.Forms.Panel();
            this._nameLabel = new System.Windows.Forms.Label();
            this._name = new System.Windows.Forms.TextBox();
            this._characterLabel = new System.Windows.Forms.Label();
            this._character = new OpenCAGE.Theming.OCComboBox();
            this._boxLabel = new System.Windows.Forms.Label();
            this._boxX = new System.Windows.Forms.NumericUpDown();
            this._boxY = new System.Windows.Forms.NumericUpDown();
            this._boxZ = new System.Windows.Forms.NumericUpDown();
            this._status = new System.Windows.Forms.Label();
            this._insert = new OpenCAGE.Theming.OCButton();
            this._folder = new OpenCAGE.Theming.OCButton();
            this._title = new System.Windows.Forms.Label();
            this._footer = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this._split)).BeginInit();
            this._split.Panel1.SuspendLayout();
            this._split.Panel2.SuspendLayout();
            this._split.SuspendLayout();
            this._rightPanel.SuspendLayout();
            this._optionsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._boxX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._boxY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._boxZ)).BeginInit();
            this._treeFrame.SuspendLayout();
            this._aboutFrame.SuspendLayout();
            this._nameFrame.SuspendLayout();
            this._characterFrame.SuspendLayout();
            this._boxXFrame.SuspendLayout();
            this._boxYFrame.SuspendLayout();
            this._boxZFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // _split
            //
            this._split.Dock = System.Windows.Forms.DockStyle.Fill;
            this._split.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this._split.Location = new System.Drawing.Point(0, 0);
            this._split.Name = "_split";
            //
            // _split.Panel1
            //
            // _treeFrame
            this._treeFrame.Name = "_treeFrame";
            this._treeFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this._treeFrame.Location = new System.Drawing.Point(8, 8);
            this._treeFrame.Size = new System.Drawing.Size(222, 483);
            this._treeFrame.TabIndex = 0;
            this._treeFrame.Padding = new System.Windows.Forms.Padding(5);
            this._tree.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._treeFrame.Controls.Add(this._tree);
            this._split.Panel1.Controls.Add(this._treeFrame);
            this._split.Panel1.Padding = new System.Windows.Forms.Padding(8, 8, 0, 8);
            //
            // _split.Panel2
            //
            this._split.Panel2.Controls.Add(this._rightPanel);
            this._split.Size = new System.Drawing.Size(884, 499);
            this._split.SplitterDistance = 230;
            this._split.TabIndex = 0;
            //
            // _tree
            //
            this._tree.FullRowSelect = true;
            this._tree.HideSelection = false;
            this._tree.Name = "_tree";
            this._tree.ShowLines = false;
            this._tree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this._tree_AfterSelect);
            this._tree.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this._tree_NodeMouseDoubleClick);
            //
            // _rightPanel
            //
            // _aboutFrame
            this._aboutFrame.Name = "_aboutFrame";
            this._aboutFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this._aboutFrame.Location = new System.Drawing.Point(8, 34);
            this._aboutFrame.Size = new System.Drawing.Size(634, 307);
            this._aboutFrame.TabIndex = 0;
            this._aboutFrame.Padding = new System.Windows.Forms.Padding(5);
            this._about.Dock = System.Windows.Forms.DockStyle.Fill;
            this._about.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._aboutFrame.Controls.Add(this._about);
            this._rightPanel.Controls.Add(this._aboutFrame);
            this._rightPanel.Controls.Add(this._optionsPanel);
            this._rightPanel.Controls.Add(this._title);
            this._rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._rightPanel.Location = new System.Drawing.Point(0, 0);
            this._rightPanel.Name = "_rightPanel";
            this._rightPanel.Padding = new System.Windows.Forms.Padding(8);
            this._rightPanel.Size = new System.Drawing.Size(650, 499);
            this._rightPanel.TabIndex = 0;
            //
            // _about
            //
            this._about.Multiline = true;
            this._about.Name = "_about";
            this._about.ReadOnly = true;
            this._about.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // _optionsPanel
            //
            this._optionsPanel.Controls.Add(this._nameLabel);
            // _nameFrame
            this._nameFrame.Name = "_nameFrame";
            this._nameFrame.Location = new System.Drawing.Point(110, 6);
            this._nameFrame.Size = new System.Drawing.Size(300, 24);
            this._nameFrame.TabIndex = 1;
            this._name.Size = new System.Drawing.Size(300, 20);
            this._name.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._nameFrame.Controls.Add(this._name);
            this._optionsPanel.Controls.Add(this._nameFrame);
            this._optionsPanel.Controls.Add(this._characterLabel);
            // _characterFrame
            this._characterFrame.Name = "_characterFrame";
            this._characterFrame.Location = new System.Drawing.Point(110, 37);
            this._characterFrame.Size = new System.Drawing.Size(420, 21);
            this._characterFrame.TabIndex = 3;
            this._character.Size = new System.Drawing.Size(420, 21);
            this._characterFrame.Controls.Add(this._character);
            this._optionsPanel.Controls.Add(this._characterFrame);
            this._optionsPanel.Controls.Add(this._boxLabel);
            // _boxXFrame
            this._boxXFrame.Name = "_boxXFrame";
            this._boxXFrame.Location = new System.Drawing.Point(110, 37);
            this._boxXFrame.Size = new System.Drawing.Size(72, 20);
            this._boxXFrame.TabIndex = 5;
            this._boxX.Size = new System.Drawing.Size(72, 20);
            this._boxX.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._boxXFrame.Controls.Add(this._boxX);
            this._optionsPanel.Controls.Add(this._boxXFrame);
            // _boxYFrame
            this._boxYFrame.Name = "_boxYFrame";
            this._boxYFrame.Location = new System.Drawing.Point(190, 37);
            this._boxYFrame.Size = new System.Drawing.Size(72, 20);
            this._boxYFrame.TabIndex = 6;
            this._boxY.Size = new System.Drawing.Size(72, 20);
            this._boxY.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._boxYFrame.Controls.Add(this._boxY);
            this._optionsPanel.Controls.Add(this._boxYFrame);
            // _boxZFrame
            this._boxZFrame.Name = "_boxZFrame";
            this._boxZFrame.Location = new System.Drawing.Point(270, 37);
            this._boxZFrame.Size = new System.Drawing.Size(72, 20);
            this._boxZFrame.TabIndex = 7;
            this._boxZ.Size = new System.Drawing.Size(72, 20);
            this._boxZ.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._boxZFrame.Controls.Add(this._boxZ);
            this._optionsPanel.Controls.Add(this._boxZFrame);
            this._optionsPanel.Controls.Add(this._status);
            this._optionsPanel.Controls.Add(this._insert);
            this._optionsPanel.Controls.Add(this._folder);
            this._optionsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._optionsPanel.Location = new System.Drawing.Point(8, 341);
            this._optionsPanel.Name = "_optionsPanel";
            this._optionsPanel.Size = new System.Drawing.Size(634, 150);
            this._optionsPanel.TabIndex = 1;
            this._optionsPanel.Resize += new System.EventHandler(this._optionsPanel_Resize);
            //
            // _nameLabel
            //
            this._nameLabel.AutoSize = true;
            this._nameLabel.Location = new System.Drawing.Point(0, 12);
            this._nameLabel.Name = "_nameLabel";
            this._nameLabel.TabIndex = 0;
            this._nameLabel.Text = "Name:";
            //
            // _name
            //
            this._name.Name = "_name";
            //
            // _characterLabel
            //
            this._characterLabel.AutoSize = true;
            this._characterLabel.Location = new System.Drawing.Point(0, 41);
            this._characterLabel.Name = "_characterLabel";
            this._characterLabel.TabIndex = 2;
            this._characterLabel.Text = "Character:";
            //
            // _character
            //
            this._character.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._character.Name = "_character";
            //
            // _boxLabel
            //
            this._boxLabel.AutoSize = true;
            this._boxLabel.Location = new System.Drawing.Point(0, 41);
            this._boxLabel.Name = "_boxLabel";
            this._boxLabel.TabIndex = 4;
            this._boxLabel.Text = "Box half size (m):";
            //
            // _boxX
            //
            this._boxX.DecimalPlaces = 2;
            this._boxX.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this._boxX.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this._boxX.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this._boxX.Name = "_boxX";
            this._boxX.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // _boxY
            //
            this._boxY.DecimalPlaces = 2;
            this._boxY.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this._boxY.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this._boxY.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this._boxY.Name = "_boxY";
            this._boxY.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // _boxZ
            //
            this._boxZ.DecimalPlaces = 2;
            this._boxZ.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this._boxZ.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this._boxZ.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this._boxZ.Name = "_boxZ";
            this._boxZ.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // _status
            //
            this._status.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._status.Location = new System.Drawing.Point(0, 70);
            this._status.Name = "_status";
            this._status.Size = new System.Drawing.Size(634, 40);
            this._status.TabIndex = 8;
            //
            // _insert
            //
            this._insert.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._insert.Location = new System.Drawing.Point(534, 120);
            this._insert.Name = "_insert";
            this._insert.Size = new System.Drawing.Size(100, 28);
            this._insert.TabIndex = 9;
            this._insert.Text = "Insert";
            this._insert.Click += new System.EventHandler(this._insert_Click);
            //
            // _folder
            //
            this._folder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._folder.AutoSize = true;
            this._folder.Location = new System.Drawing.Point(0, 120);
            this._folder.Name = "_folder";
            this._folder.Size = new System.Drawing.Size(75, 28);
            this._folder.TabIndex = 10;
            this._folder.Text = "Open Prefab Folder";
            this._folder.Click += new System.EventHandler(this._folder_Click);
            //
            // _title
            //
            this._title.Dock = System.Windows.Forms.DockStyle.Top;
            this._title.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this._title.Location = new System.Drawing.Point(8, 8);
            this._title.Name = "_title";
            this._title.Size = new System.Drawing.Size(634, 26);
            this._title.TabIndex = 2;
            //
            // _footer
            //
            this._footer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._footer.Location = new System.Drawing.Point(0, 499);
            this._footer.Name = "_footer";
            this._footer.Padding = new System.Windows.Forms.Padding(8, 4, 8, 0);
            this._footer.Size = new System.Drawing.Size(884, 22);
            this._footer.TabIndex = 1;
            this._footer.Text = "To add your own prefabs, use File > Export Composites > To Disk and save the package in the Prefabs folder.";
            //
            // InsertPrefabWindow
            //
            this.AcceptButton = this._insert;
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(884, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 557);
            this.Controls.Add(this._split);
            this.Controls.Add(this._footer);
            this.Controls.Add(this._titleBar);
            this.MinimumSize = new System.Drawing.Size(700, 445);
            this.Name = "InsertPrefabWindow";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Insert Prefab";
            this._split.Panel1.ResumeLayout(false);
            this._split.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._split)).EndInit();
            this._split.ResumeLayout(false);
            this._rightPanel.ResumeLayout(false);
            this._rightPanel.PerformLayout();
            this._optionsPanel.ResumeLayout(false);
            this._optionsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._boxX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._boxY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._boxZ)).EndInit();
            this._treeFrame.ResumeLayout(false);
            this._treeFrame.PerformLayout();
            this._aboutFrame.ResumeLayout(false);
            this._aboutFrame.PerformLayout();
            this._nameFrame.ResumeLayout(false);
            this._nameFrame.PerformLayout();
            this._characterFrame.ResumeLayout(false);
            this._characterFrame.PerformLayout();
            this._boxXFrame.ResumeLayout(false);
            this._boxXFrame.PerformLayout();
            this._boxYFrame.ResumeLayout(false);
            this._boxYFrame.PerformLayout();
            this._boxZFrame.ResumeLayout(false);
            this._boxZFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame _treeFrame;
        private OpenCAGE.Theming.OCInputFrame _aboutFrame;
        private OpenCAGE.Theming.OCInputFrame _nameFrame;
        private OpenCAGE.Theming.OCInputFrame _characterFrame;
        private OpenCAGE.Theming.OCInputFrame _boxXFrame;
        private OpenCAGE.Theming.OCInputFrame _boxYFrame;
        private OpenCAGE.Theming.OCInputFrame _boxZFrame;

        private System.Windows.Forms.SplitContainer _split;
        private System.Windows.Forms.TreeView _tree;
        private System.Windows.Forms.Panel _rightPanel;
        private System.Windows.Forms.TextBox _about;
        private System.Windows.Forms.Panel _optionsPanel;
        private System.Windows.Forms.Label _nameLabel;
        private System.Windows.Forms.TextBox _name;
        private System.Windows.Forms.Label _characterLabel;
        private OpenCAGE.Theming.OCComboBox _character;
        private System.Windows.Forms.Label _boxLabel;
        private System.Windows.Forms.NumericUpDown _boxX;
        private System.Windows.Forms.NumericUpDown _boxY;
        private System.Windows.Forms.NumericUpDown _boxZ;
        private System.Windows.Forms.Label _status;
        private OpenCAGE.Theming.OCButton _insert;
        private OpenCAGE.Theming.OCButton _folder;
        private System.Windows.Forms.Label _title;
        private System.Windows.Forms.Label _footer;
    }
}
