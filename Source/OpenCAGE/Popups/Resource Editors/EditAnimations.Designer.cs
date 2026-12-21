namespace OpenCAGE
{
    partial class EditAnimations
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this._titleBar = new OpenCAGE.Theming.OCTitleBar();
            this.setListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.setSearchBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.clipListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.contextBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.clipSearchBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.tabKinds = new OpenCAGE.Theming.OCTabControl();
            this.tabCharacters = new System.Windows.Forms.TabPage();
            this.tabEnvironment = new System.Windows.Forms.TabPage();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.splitLists = new System.Windows.Forms.SplitContainer();
            this.setList = new System.Windows.Forms.ListView();
            this.setSearchPanel = new System.Windows.Forms.Panel();
            this.setSearchBox = new System.Windows.Forms.TextBox();
            this.setSearchLabel = new System.Windows.Forms.Label();
            this.clipList = new System.Windows.Forms.ListView();
            this.contextPanel = new System.Windows.Forms.Panel();
            this.contextLabel = new System.Windows.Forms.Label();
            this.contextBox = new OpenCAGE.Theming.OCComboBox();
            this.clipSearchLabel = new System.Windows.Forms.Label();
            this.clipSearchBox = new System.Windows.Forms.TextBox();
            this.buttonPanel = new System.Windows.Forms.Panel();
            this.summaryLabel = new System.Windows.Forms.Label();
            this.actionsRow = new System.Windows.Forms.TableLayoutPanel();
            this.clipActionsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.actionsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.previewBtn = new OpenCAGE.Theming.OCButton();
            this.metadataBtn = new OpenCAGE.Theming.OCButton();
            this.replaceBtn = new OpenCAGE.Theming.OCButton();
            this.deleteBtn = new OpenCAGE.Theming.OCButton();
            this.importBtn = new OpenCAGE.Theming.OCButton();
            this.exportBtn = new OpenCAGE.Theming.OCButton();
            this.pickBtn = new OpenCAGE.Theming.OCButton();
            this.statusStrip = new OpenCAGE.Theming.OCStatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabKinds.SuspendLayout();
            this.contentPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitLists)).BeginInit();
            this.splitLists.Panel1.SuspendLayout();
            this.splitLists.Panel2.SuspendLayout();
            this.splitLists.SuspendLayout();
            this.setSearchPanel.SuspendLayout();
            this.contextPanel.SuspendLayout();
            this.buttonPanel.SuspendLayout();
            this.actionsRow.SuspendLayout();
            this.clipActionsPanel.SuspendLayout();
            this.actionsPanel.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.setListFrame.SuspendLayout();
            this.setSearchBoxFrame.SuspendLayout();
            this.clipListFrame.SuspendLayout();
            this.contextBoxFrame.SuspendLayout();
            this.clipSearchBoxFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // tabKinds
            //
            this.tabKinds.Controls.Add(this.tabCharacters);
            this.tabKinds.Controls.Add(this.tabEnvironment);
            this.tabKinds.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabKinds.Location = new System.Drawing.Point(0, 0);
            this.tabKinds.Name = "tabKinds";
            this.tabKinds.Padding = new System.Drawing.Point(12, 4);
            this.tabKinds.SelectedIndex = 0;
            this.tabKinds.Size = new System.Drawing.Size(1000, 618);
            this.tabKinds.TabIndex = 0;
            //
            // tabCharacters
            //
            this.tabCharacters.Location = new System.Drawing.Point(4, 24);
            this.tabCharacters.Name = "tabCharacters";
            this.tabCharacters.Padding = new System.Windows.Forms.Padding(3);
            this.tabCharacters.Size = new System.Drawing.Size(992, 590);
            this.tabCharacters.TabIndex = 0;
            this.tabCharacters.Text = "Character animations";
            this.tabCharacters.UseVisualStyleBackColor = true;
            //
            // tabEnvironment
            //
            this.tabEnvironment.Location = new System.Drawing.Point(4, 24);
            this.tabEnvironment.Name = "tabEnvironment";
            this.tabEnvironment.Padding = new System.Windows.Forms.Padding(3);
            this.tabEnvironment.Size = new System.Drawing.Size(992, 590);
            this.tabEnvironment.TabIndex = 1;
            this.tabEnvironment.Text = "Environment animations";
            this.tabEnvironment.UseVisualStyleBackColor = true;
            //
            // contentPanel
            //
            this.contentPanel.Controls.Add(this.splitLists);
            this.contentPanel.Controls.Add(this.buttonPanel);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(3, 3);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(986, 584);
            this.contentPanel.TabIndex = 0;
            //
            // splitLists
            //
            this.splitLists.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitLists.Location = new System.Drawing.Point(0, 0);
            this.splitLists.Name = "splitLists";
            this.splitLists.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // setListFrame
            this.setListFrame.Name = "setListFrame";
            this.setListFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.setListFrame.Location = new System.Drawing.Point(0, 28);
            this.setListFrame.Size = new System.Drawing.Size(986, 182);
            this.setListFrame.TabIndex = 1;
            this.setListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.setList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.setList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.setListFrame.Controls.Add(this.setList);
            this.splitLists.Panel1.Controls.Add(this.setListFrame);
            this.splitLists.Panel1.Controls.Add(this.setSearchPanel);
            this.splitLists.Panel1MinSize = 90;
            // clipListFrame
            this.clipListFrame.Name = "clipListFrame";
            this.clipListFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clipListFrame.Location = new System.Drawing.Point(0, 30);
            this.clipListFrame.Size = new System.Drawing.Size(986, 296);
            this.clipListFrame.TabIndex = 3;
            this.clipListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.clipList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clipList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clipListFrame.Controls.Add(this.clipList);
            this.splitLists.Panel2.Controls.Add(this.clipListFrame);
            this.splitLists.Panel2.Controls.Add(this.contextPanel);
            this.splitLists.Panel2MinSize = 120;
            this.splitLists.Size = new System.Drawing.Size(986, 508);
            this.splitLists.SplitterDistance = 210;
            this.splitLists.TabIndex = 0;
            //
            // setList
            //
            this.setList.FullRowSelect = true;
            this.setList.HideSelection = false;
            this.setList.MultiSelect = false;
            this.setList.Name = "setList";
            this.setList.UseCompatibleStateImageBehavior = false;
            this.setList.View = System.Windows.Forms.View.Details;
            //
            // setSearchPanel
            //
            // setSearchBoxFrame
            this.setSearchBoxFrame.Name = "setSearchBoxFrame";
            this.setSearchBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right))));
            this.setSearchBoxFrame.Location = new System.Drawing.Point(40, 3);
            this.setSearchBoxFrame.Size = new System.Drawing.Size(300, 20);
            this.setSearchBoxFrame.TabIndex = 1;
            this.setSearchBox.Size = new System.Drawing.Size(300, 20);
            this.setSearchBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.setSearchBoxFrame.Controls.Add(this.setSearchBox);
            this.setSearchPanel.Controls.Add(this.setSearchBoxFrame);
            this.setSearchPanel.Controls.Add(this.setSearchLabel);
            this.setSearchPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.setSearchPanel.Location = new System.Drawing.Point(0, 0);
            this.setSearchPanel.Name = "setSearchPanel";
            this.setSearchPanel.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.setSearchPanel.Size = new System.Drawing.Size(986, 28);
            this.setSearchPanel.TabIndex = 0;
            //
            // setSearchLabel
            //
            this.setSearchLabel.AutoSize = true;
            this.setSearchLabel.Location = new System.Drawing.Point(4, 6);
            this.setSearchLabel.Name = "setSearchLabel";
            this.setSearchLabel.Size = new System.Drawing.Size(30, 13);
            this.setSearchLabel.TabIndex = 0;
            this.setSearchLabel.Text = "Find:";
            //
            // setSearchBox
            //
            this.setSearchBox.Name = "setSearchBox";
            //
            // clipList
            //
            this.clipList.FullRowSelect = true;
            this.clipList.HideSelection = false;
            this.clipList.Name = "clipList";
            this.clipList.UseCompatibleStateImageBehavior = false;
            this.clipList.View = System.Windows.Forms.View.Details;
            //
            // contextPanel
            //
            // clipSearchBoxFrame
            this.clipSearchBoxFrame.Name = "clipSearchBoxFrame";
            this.clipSearchBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right))));
            this.clipSearchBoxFrame.Location = new System.Drawing.Point(410, 2);
            this.clipSearchBoxFrame.Size = new System.Drawing.Size(570, 24);
            this.clipSearchBoxFrame.TabIndex = 3;
            this.clipSearchBox.Size = new System.Drawing.Size(570, 20);
            this.clipSearchBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clipSearchBoxFrame.Controls.Add(this.clipSearchBox);
            this.contextPanel.Controls.Add(this.clipSearchBoxFrame);
            this.contextPanel.Controls.Add(this.clipSearchLabel);
            // contextBoxFrame
            this.contextBoxFrame.Name = "contextBoxFrame";
            this.contextBoxFrame.Location = new System.Drawing.Point(56, 2);
            this.contextBoxFrame.Size = new System.Drawing.Size(300, 25);
            this.contextBoxFrame.TabIndex = 1;
            this.contextBox.Size = new System.Drawing.Size(300, 21);
            this.contextBoxFrame.Controls.Add(this.contextBox);
            this.contextPanel.Controls.Add(this.contextBoxFrame);
            this.contextPanel.Controls.Add(this.contextLabel);
            this.contextPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.contextPanel.Location = new System.Drawing.Point(0, 0);
            this.contextPanel.Name = "contextPanel";
            this.contextPanel.Padding = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.contextPanel.Size = new System.Drawing.Size(986, 30);
            this.contextPanel.TabIndex = 2;
            //
            // contextLabel
            //
            this.contextLabel.AutoSize = true;
            this.contextLabel.Location = new System.Drawing.Point(4, 8);
            this.contextLabel.Name = "contextLabel";
            this.contextLabel.Size = new System.Drawing.Size(46, 13);
            this.contextLabel.TabIndex = 0;
            this.contextLabel.Text = "Context:";
            //
            // contextBox
            //
            this.contextBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.contextBox.Enabled = false;
            this.contextBox.Name = "contextBox";
            //
            // clipSearchLabel
            //
            this.clipSearchLabel.AutoSize = true;
            this.clipSearchLabel.Location = new System.Drawing.Point(374, 8);
            this.clipSearchLabel.Name = "clipSearchLabel";
            this.clipSearchLabel.Size = new System.Drawing.Size(30, 13);
            this.clipSearchLabel.TabIndex = 2;
            this.clipSearchLabel.Text = "Find:";
            //
            // clipSearchBox
            //
            this.clipSearchBox.Name = "clipSearchBox";
            //
            // buttonPanel
            //
            this.buttonPanel.Controls.Add(this.summaryLabel);
            this.buttonPanel.Controls.Add(this.actionsRow);
            this.buttonPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.buttonPanel.Location = new System.Drawing.Point(0, 508);
            this.buttonPanel.Name = "buttonPanel";
            this.buttonPanel.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonPanel.Size = new System.Drawing.Size(986, 76);
            this.buttonPanel.TabIndex = 1;
            //
            // summaryLabel
            //
            this.summaryLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right))));
            this.summaryLabel.AutoEllipsis = true;
            this.summaryLabel.Location = new System.Drawing.Point(6, 9);
            this.summaryLabel.Name = "summaryLabel";
            this.summaryLabel.Size = new System.Drawing.Size(974, 18);
            this.summaryLabel.TabIndex = 0;
            this.summaryLabel.Text = "Choose a skeleton above.";
            //
            // actionsRow: what to do with the animations selected on the left, what to do with the set (and, in a picker,
            // the choice itself, last) on the right
            //
            this.actionsRow.ColumnCount = 2;
            this.actionsRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.actionsRow.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.actionsRow.Controls.Add(this.clipActionsPanel, 0, 0);
            this.actionsRow.Controls.Add(this.actionsPanel, 1, 0);
            this.actionsRow.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.actionsRow.Location = new System.Drawing.Point(4, 36);
            this.actionsRow.Name = "actionsRow";
            this.actionsRow.RowCount = 1;
            this.actionsRow.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.actionsRow.Size = new System.Drawing.Size(978, 36);
            this.actionsRow.TabIndex = 1;
            //
            // clipActionsPanel
            //
            this.clipActionsPanel.Controls.Add(this.previewBtn);
            this.clipActionsPanel.Controls.Add(this.metadataBtn);
            this.clipActionsPanel.Controls.Add(this.replaceBtn);
            this.clipActionsPanel.Controls.Add(this.deleteBtn);
            this.clipActionsPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clipActionsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.clipActionsPanel.Name = "clipActionsPanel";
            this.clipActionsPanel.TabIndex = 0;
            this.clipActionsPanel.WrapContents = false;
            //
            // actionsPanel
            //
            this.actionsPanel.AutoSize = true;
            this.actionsPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.actionsPanel.Controls.Add(this.pickBtn);
            this.actionsPanel.Controls.Add(this.exportBtn);
            this.actionsPanel.Controls.Add(this.importBtn);
            this.actionsPanel.Dock = System.Windows.Forms.DockStyle.Right;
            this.actionsPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.actionsPanel.Margin = new System.Windows.Forms.Padding(0);
            this.actionsPanel.Name = "actionsPanel";
            this.actionsPanel.TabIndex = 1;
            this.actionsPanel.WrapContents = false;
            //
            // previewBtn
            //
            this.previewBtn.Enabled = false;
            this.previewBtn.Name = "previewBtn";
            this.previewBtn.Size = new System.Drawing.Size(110, 26);
            this.previewBtn.TabIndex = 0;
            this.previewBtn.Text = "Preview...";
            this.previewBtn.UseVisualStyleBackColor = true;
            //
            // metadataBtn
            //
            this.metadataBtn.Enabled = false;
            this.metadataBtn.Name = "metadataBtn";
            this.metadataBtn.Size = new System.Drawing.Size(110, 26);
            this.metadataBtn.TabIndex = 1;
            this.metadataBtn.Text = "Metadata...";
            this.metadataBtn.UseVisualStyleBackColor = true;
            //
            // replaceBtn
            //
            this.replaceBtn.Enabled = false;
            this.replaceBtn.Name = "replaceBtn";
            this.replaceBtn.Size = new System.Drawing.Size(110, 26);
            this.replaceBtn.TabIndex = 2;
            this.replaceBtn.Text = "Replace...";
            this.replaceBtn.UseVisualStyleBackColor = true;
            //
            // deleteBtn
            //
            this.deleteBtn.Enabled = false;
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(90, 26);
            this.deleteBtn.TabIndex = 3;
            this.deleteBtn.Text = "Delete";
            this.deleteBtn.UseVisualStyleBackColor = true;
            //
            // importBtn
            //
            this.importBtn.Enabled = false;
            this.importBtn.Name = "importBtn";
            this.importBtn.Size = new System.Drawing.Size(128, 26);
            this.importBtn.TabIndex = 2;
            this.importBtn.Text = "Import...";
            this.importBtn.UseVisualStyleBackColor = true;
            //
            // exportBtn
            //
            this.exportBtn.Enabled = false;
            this.exportBtn.Name = "exportBtn";
            this.exportBtn.Size = new System.Drawing.Size(130, 26);
            this.exportBtn.TabIndex = 1;
            this.exportBtn.Text = "Export All...";
            this.exportBtn.UseVisualStyleBackColor = true;
            //
            // pickBtn
            //
            this.pickBtn.Enabled = false;
            this.pickBtn.Name = "pickBtn";
            this.pickBtn.Size = new System.Drawing.Size(150, 26);
            this.pickBtn.TabIndex = 0;
            this.pickBtn.Text = "Use This Animation";
            this.pickBtn.UseVisualStyleBackColor = true;
            this.pickBtn.Visible = false;
            //
            // statusStrip
            //
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 618);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(1000, 22);
            this.statusStrip.SizingGrip = false;
            this.statusStrip.TabIndex = 1;
            //
            // statusLabel
            //
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(0, 17);
            //
            // EditAnimations
            //
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(1000, 36);
            this._titleBar.TabStop = false;
            this.ClientSize = new System.Drawing.Size(1000, 676);
            this.Controls.Add(this.tabKinds);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this._titleBar);
            this.MinimumSize = new System.Drawing.Size(820, 505);
            this.Name = "EditAnimations";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Animations";
            this.tabKinds.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.splitLists.Panel1.ResumeLayout(false);
            this.splitLists.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitLists)).EndInit();
            this.splitLists.ResumeLayout(false);
            this.setSearchPanel.ResumeLayout(false);
            this.setSearchPanel.PerformLayout();
            this.contextPanel.ResumeLayout(false);
            this.contextPanel.PerformLayout();
            this.buttonPanel.ResumeLayout(false);
            this.actionsRow.ResumeLayout(false);
            this.actionsRow.PerformLayout();
            this.clipActionsPanel.ResumeLayout(false);
            this.actionsPanel.ResumeLayout(false);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.setListFrame.ResumeLayout(false);
            this.setListFrame.PerformLayout();
            this.setSearchBoxFrame.ResumeLayout(false);
            this.setSearchBoxFrame.PerformLayout();
            this.clipListFrame.ResumeLayout(false);
            this.clipListFrame.PerformLayout();
            this.contextBoxFrame.ResumeLayout(false);
            this.contextBoxFrame.PerformLayout();
            this.clipSearchBoxFrame.ResumeLayout(false);
            this.clipSearchBoxFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame setListFrame;
        private OpenCAGE.Theming.OCInputFrame setSearchBoxFrame;
        private OpenCAGE.Theming.OCInputFrame clipListFrame;
        private OpenCAGE.Theming.OCInputFrame contextBoxFrame;
        private OpenCAGE.Theming.OCInputFrame clipSearchBoxFrame;

        private OpenCAGE.Theming.OCTabControl tabKinds;
        private System.Windows.Forms.TabPage tabCharacters;
        private System.Windows.Forms.TabPage tabEnvironment;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.SplitContainer splitLists;
        private System.Windows.Forms.ListView setList;
        private System.Windows.Forms.Panel setSearchPanel;
        private System.Windows.Forms.TextBox setSearchBox;
        private System.Windows.Forms.Label setSearchLabel;
        private System.Windows.Forms.ListView clipList;
        private System.Windows.Forms.Panel contextPanel;
        private System.Windows.Forms.Label contextLabel;
        private OpenCAGE.Theming.OCComboBox contextBox;
        private System.Windows.Forms.Label clipSearchLabel;
        private System.Windows.Forms.TextBox clipSearchBox;
        private System.Windows.Forms.Panel buttonPanel;
        private System.Windows.Forms.Label summaryLabel;
        private OpenCAGE.Theming.OCButton pickBtn;
        private OpenCAGE.Theming.OCButton previewBtn;
        private OpenCAGE.Theming.OCButton exportBtn;
        private OpenCAGE.Theming.OCButton importBtn;
        private System.Windows.Forms.TableLayoutPanel actionsRow;
        private System.Windows.Forms.FlowLayoutPanel clipActionsPanel;
        private System.Windows.Forms.FlowLayoutPanel actionsPanel;
        private OpenCAGE.Theming.OCButton replaceBtn;
        private OpenCAGE.Theming.OCButton metadataBtn;
        private OpenCAGE.Theming.OCButton deleteBtn;
        private OpenCAGE.Theming.OCStatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}
