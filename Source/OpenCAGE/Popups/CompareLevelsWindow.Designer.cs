namespace OpenCAGE.Popups
{
    partial class CompareLevelsWindow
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
            this._beforeFrame = new OpenCAGE.Theming.OCInputFrame();
            this._afterFrame = new OpenCAGE.Theming.OCInputFrame();
            this._treeFrame = new OpenCAGE.Theming.OCInputFrame();
            this._detailsFrame = new OpenCAGE.Theming.OCInputFrame();
            this._topPanel = new System.Windows.Forms.Panel();
            this._beforeLabel = new System.Windows.Forms.Label();
            this._before = new OpenCAGE.Theming.OCComboBox();
            this._afterLabel = new System.Windows.Forms.Label();
            this._after = new OpenCAGE.Theming.OCComboBox();
            this._categories = new System.Windows.Forms.CheckedListBox();
            this._compare = new OpenCAGE.Theming.OCButton();
            this._split = new System.Windows.Forms.SplitContainer();
            this._tree = new System.Windows.Forms.TreeView();
            this._details = new System.Windows.Forms.TextBox();
            this._buttonsPanel = new System.Windows.Forms.Panel();
            this._copy = new OpenCAGE.Theming.OCButton();
            this._save = new OpenCAGE.Theming.OCButton();
            this._goTo = new OpenCAGE.Theming.OCButton();
            this._status = new System.Windows.Forms.Label();
            this._topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._split)).BeginInit();
            this._split.Panel1.SuspendLayout();
            this._split.Panel2.SuspendLayout();
            this._split.SuspendLayout();
            this._buttonsPanel.SuspendLayout();
            this._beforeFrame.SuspendLayout();
            this._afterFrame.SuspendLayout();
            this._treeFrame.SuspendLayout();
            this._detailsFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // _topPanel
            //
            this._topPanel.Controls.Add(this._beforeLabel);
            // _beforeFrame
            this._beforeFrame.Name = "_beforeFrame";
            this._beforeFrame.Location = new System.Drawing.Point(64, 7);
            this._beforeFrame.Size = new System.Drawing.Size(430, 25);
            this._beforeFrame.TabIndex = 1;
            this._before.Size = new System.Drawing.Size(430, 21);
            this._beforeFrame.Controls.Add(this._before);
            this._topPanel.Controls.Add(this._beforeFrame);
            this._topPanel.Controls.Add(this._afterLabel);
            // _afterFrame
            this._afterFrame.Name = "_afterFrame";
            this._afterFrame.Location = new System.Drawing.Point(64, 37);
            this._afterFrame.Size = new System.Drawing.Size(430, 25);
            this._afterFrame.TabIndex = 3;
            this._after.Size = new System.Drawing.Size(430, 21);
            this._afterFrame.Controls.Add(this._after);
            this._topPanel.Controls.Add(this._afterFrame);
            this._topPanel.Controls.Add(this._categories);
            this._topPanel.Controls.Add(this._compare);
            this._topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._topPanel.Location = new System.Drawing.Point(0, 0);
            this._topPanel.Name = "_topPanel";
            this._topPanel.Padding = new System.Windows.Forms.Padding(8);
            this._topPanel.Size = new System.Drawing.Size(1084, 104);
            this._topPanel.TabIndex = 1;
            //
            // _beforeLabel
            //
            this._beforeLabel.AutoSize = true;
            this._beforeLabel.Location = new System.Drawing.Point(8, 13);
            this._beforeLabel.Name = "_beforeLabel";
            this._beforeLabel.TabIndex = 0;
            this._beforeLabel.Text = "Before:";
            //
            // _before
            //
            this._before.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._before.Name = "_before";
            this._before.SelectedIndexChanged += new System.EventHandler(this.SideChanged);
            //
            // _afterLabel
            //
            this._afterLabel.AutoSize = true;
            this._afterLabel.Location = new System.Drawing.Point(8, 43);
            this._afterLabel.Name = "_afterLabel";
            this._afterLabel.TabIndex = 2;
            this._afterLabel.Text = "After:";
            //
            // _after
            //
            this._after.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._after.Name = "_after";
            this._after.SelectedIndexChanged += new System.EventHandler(this.SideChanged);
            //
            // _categories
            //
            this._categories.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._categories.CheckOnClick = true;
            this._categories.ColumnWidth = 125;
            this._categories.Location = new System.Drawing.Point(510, 8);
            this._categories.MultiColumn = true;
            this._categories.Name = "_categories";
            this._categories.Size = new System.Drawing.Size(1264, 88);
            this._categories.TabIndex = 4;
            //
            // _compare
            //
            this._compare.AutoSize = true;
            this._compare.Location = new System.Drawing.Point(64, 70);
            this._compare.Name = "_compare";
            this._compare.TabIndex = 5;
            this._compare.Text = "Compare";
            this._compare.Click += new System.EventHandler(this._compare_Click);
            //
            // _split
            //
            this._split.Dock = System.Windows.Forms.DockStyle.Fill;
            this._split.Location = new System.Drawing.Point(0, 104);
            this._split.Name = "_split";
            this._split.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // _split.Panel1
            //
            // _treeFrame
            this._treeFrame.Name = "_treeFrame";
            this._treeFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this._treeFrame.Location = new System.Drawing.Point(0, 0);
            this._treeFrame.Size = new System.Drawing.Size(1084, 394);
            this._treeFrame.TabIndex = 0;
            this._treeFrame.Padding = new System.Windows.Forms.Padding(5);
            this._tree.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._treeFrame.Controls.Add(this._tree);
            this._split.Panel1.Controls.Add(this._treeFrame);
            //
            // _split.Panel2
            //
            // _detailsFrame
            this._detailsFrame.Name = "_detailsFrame";
            this._detailsFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this._detailsFrame.Location = new System.Drawing.Point(8, 4);
            this._detailsFrame.Size = new System.Drawing.Size(1068, 113);
            this._detailsFrame.TabIndex = 0;
            this._detailsFrame.Padding = new System.Windows.Forms.Padding(5);
            this._details.Dock = System.Windows.Forms.DockStyle.Fill;
            this._details.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._detailsFrame.Controls.Add(this._details);
            this._split.Panel2.Controls.Add(this._detailsFrame);
            this._split.Panel2.Controls.Add(this._buttonsPanel);
            this._split.Panel2.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this._split.Size = new System.Drawing.Size(1084, 500);
            this._split.SplitterDistance = 355;
            this._split.TabIndex = 0;
            //
            // _tree
            //
            this._tree.HideSelection = false;
            this._tree.Name = "_tree";
            this._tree.ShowNodeToolTips = true;
            this._tree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this._tree_AfterSelect);
            this._tree.NodeMouseDoubleClick += new System.Windows.Forms.TreeNodeMouseClickEventHandler(this._tree_NodeMouseDoubleClick);
            //
            // _details
            //
            this._details.Font = new System.Drawing.Font("Courier New", 9F);
            this._details.Multiline = true;
            this._details.Name = "_details";
            this._details.ReadOnly = true;
            this._details.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this._details.WordWrap = false;
            //
            // _buttonsPanel
            //
            this._buttonsPanel.Controls.Add(this._copy);
            this._buttonsPanel.Controls.Add(this._save);
            this._buttonsPanel.Controls.Add(this._goTo);
            this._buttonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._buttonsPanel.Location = new System.Drawing.Point(8, 117);
            this._buttonsPanel.Name = "_buttonsPanel";
            this._buttonsPanel.Padding = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this._buttonsPanel.Size = new System.Drawing.Size(1068, 36);
            this._buttonsPanel.TabIndex = 1;
            //
            // _copy
            //
            this._copy.AutoSize = true;
            this._copy.Enabled = false;
            this._copy.Location = new System.Drawing.Point(0, 6);
            this._copy.Name = "_copy";
            this._copy.TabIndex = 0;
            this._copy.Text = "Copy Report";
            this._copy.Click += new System.EventHandler(this._copy_Click);
            //
            // _save
            //
            this._save.AutoSize = true;
            this._save.Enabled = false;
            this._save.Location = new System.Drawing.Point(110, 6);
            this._save.Name = "_save";
            this._save.TabIndex = 1;
            this._save.Text = "Save Report...";
            this._save.Click += new System.EventHandler(this._save_Click);
            //
            // _goTo
            //
            this._goTo.AutoSize = true;
            this._goTo.Enabled = false;
            this._goTo.Location = new System.Drawing.Point(230, 6);
            this._goTo.Name = "_goTo";
            this._goTo.TabIndex = 2;
            this._goTo.Text = "Go To";
            this._goTo.Click += new System.EventHandler(this._goTo_Click);
            //
            // _status
            //
            this._status.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._status.Location = new System.Drawing.Point(0, 659);
            this._status.Name = "_status";
            this._status.Padding = new System.Windows.Forms.Padding(8, 4, 8, 0);
            this._status.Size = new System.Drawing.Size(1084, 22);
            this._status.TabIndex = 2;
            this._status.Text = "Choose two copies of the same level, then click Compare. Large levels may take a moment to load.";
            //
            // CompareLevelsWindow
            //
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(1084, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1084, 717);
            this.Controls.Add(this._split);
            this.Controls.Add(this._topPanel);
            this.Controls.Add(this._status);
            this.Controls.Add(this._titleBar);
            this.MinimumSize = new System.Drawing.Size(760, 485);
            this.Name = "CompareLevelsWindow";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Compare Levels";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CompareLevelsWindow_FormClosed);
            this._topPanel.ResumeLayout(false);
            this._topPanel.PerformLayout();
            this._split.Panel1.ResumeLayout(false);
            this._split.Panel2.ResumeLayout(false);
            this._split.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._split)).EndInit();
            this._split.ResumeLayout(false);
            this._buttonsPanel.ResumeLayout(false);
            this._buttonsPanel.PerformLayout();
            this._beforeFrame.ResumeLayout(false);
            this._beforeFrame.PerformLayout();
            this._afterFrame.ResumeLayout(false);
            this._afterFrame.PerformLayout();
            this._treeFrame.ResumeLayout(false);
            this._treeFrame.PerformLayout();
            this._detailsFrame.ResumeLayout(false);
            this._detailsFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame _beforeFrame;
        private OpenCAGE.Theming.OCInputFrame _afterFrame;
        private OpenCAGE.Theming.OCInputFrame _treeFrame;
        private OpenCAGE.Theming.OCInputFrame _detailsFrame;

        private System.Windows.Forms.Panel _topPanel;
        private System.Windows.Forms.Label _beforeLabel;
        private OpenCAGE.Theming.OCComboBox _before;
        private System.Windows.Forms.Label _afterLabel;
        private OpenCAGE.Theming.OCComboBox _after;
        private System.Windows.Forms.CheckedListBox _categories;
        private OpenCAGE.Theming.OCButton _compare;
        private System.Windows.Forms.SplitContainer _split;
        private System.Windows.Forms.TreeView _tree;
        private System.Windows.Forms.TextBox _details;
        private System.Windows.Forms.Panel _buttonsPanel;
        private OpenCAGE.Theming.OCButton _copy;
        private OpenCAGE.Theming.OCButton _save;
        private OpenCAGE.Theming.OCButton _goTo;
        private System.Windows.Forms.Label _status;
    }
}
