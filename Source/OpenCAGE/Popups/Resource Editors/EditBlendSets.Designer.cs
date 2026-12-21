namespace OpenCAGE
{
    partial class EditBlendSets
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
            this.setTreeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.searchBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.clipListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.clipNameBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.clipDurationBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.instanceListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.instanceClipBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.instanceSpeedBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.userListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.treePanel = new System.Windows.Forms.Panel();
            this.setTree = new System.Windows.Forms.TreeView();
            this.searchPanel = new System.Windows.Forms.Panel();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.searchLabel = new System.Windows.Forms.Label();
            this.detailPanel = new System.Windows.Forms.Panel();
            this.splitDetail = new System.Windows.Forms.SplitContainer();
            this.spaceView = new OpenCAGE.Popups.UserControls.BlendSpaceView();
            this.tabs = new OpenCAGE.Theming.OCTabControl();
            this.tabClips = new System.Windows.Forms.TabPage();
            this.clipList = new System.Windows.Forms.ListView();
            this.clipEditPanel = new System.Windows.Forms.Panel();
            this.clipNameLabel = new System.Windows.Forms.Label();
            this.clipNameBox = new System.Windows.Forms.TextBox();
            this.pickClipBtn = new OpenCAGE.Theming.OCButton();
            this.clipDurationLabel = new System.Windows.Forms.Label();
            this.clipDurationBox = new System.Windows.Forms.TextBox();
            this.clipMirroredCheck = new OpenCAGE.Theming.OCCheckBox();
            this.tabInstances = new System.Windows.Forms.TabPage();
            this.instanceList = new System.Windows.Forms.ListView();
            this.instanceEditPanel = new System.Windows.Forms.Panel();
            this.instanceClipLabel = new System.Windows.Forms.Label();
            this.instanceClipBox = new OpenCAGE.Theming.OCComboBox();
            this.instanceSpeedLabel = new System.Windows.Forms.Label();
            this.instanceSpeedBox = new System.Windows.Forms.TextBox();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.userList = new System.Windows.Forms.ListView();
            this.userButtonPanel = new System.Windows.Forms.Panel();
            this.addUserBtn = new OpenCAGE.Theming.OCButton();
            this.removeUserBtn = new OpenCAGE.Theming.OCButton();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.headerLabel = new System.Windows.Forms.Label();
            this.noticeLabel = new System.Windows.Forms.Label();
            this.bottomPanel = new System.Windows.Forms.Panel();
            this.saveBtn = new OpenCAGE.Theming.OCButton();
            this.pickBtn = new OpenCAGE.Theming.OCButton();
            this.statusLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.treePanel.SuspendLayout();
            this.searchPanel.SuspendLayout();
            this.detailPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitDetail)).BeginInit();
            this.splitDetail.Panel1.SuspendLayout();
            this.splitDetail.Panel2.SuspendLayout();
            this.splitDetail.SuspendLayout();
            this.tabs.SuspendLayout();
            this.tabClips.SuspendLayout();
            this.clipEditPanel.SuspendLayout();
            this.tabInstances.SuspendLayout();
            this.instanceEditPanel.SuspendLayout();
            this.tabUsers.SuspendLayout();
            this.userButtonPanel.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.bottomPanel.SuspendLayout();
            this.setTreeFrame.SuspendLayout();
            this.searchBoxFrame.SuspendLayout();
            this.clipListFrame.SuspendLayout();
            this.clipNameBoxFrame.SuspendLayout();
            this.clipDurationBoxFrame.SuspendLayout();
            this.instanceListFrame.SuspendLayout();
            this.instanceClipBoxFrame.SuspendLayout();
            this.instanceSpeedBoxFrame.SuspendLayout();
            this.userListFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // splitMain
            //
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 0);
            this.splitMain.Name = "splitMain";
            this.splitMain.Panel1.Controls.Add(this.treePanel);
            this.splitMain.Panel1MinSize = 200;
            this.splitMain.Panel2.Controls.Add(this.detailPanel);
            this.splitMain.Panel2MinSize = 420;
            this.splitMain.Size = new System.Drawing.Size(1080, 660);
            this.splitMain.SplitterDistance = 300;
            this.splitMain.TabIndex = 0;
            //
            // treePanel
            //
            // setTreeFrame
            this.setTreeFrame.Name = "setTreeFrame";
            this.setTreeFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.setTreeFrame.Location = new System.Drawing.Point(0, 30);
            this.setTreeFrame.Size = new System.Drawing.Size(300, 630);
            this.setTreeFrame.TabIndex = 1;
            this.setTreeFrame.Padding = new System.Windows.Forms.Padding(5);
            this.setTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.setTree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.setTreeFrame.Controls.Add(this.setTree);
            this.treePanel.Controls.Add(this.setTreeFrame);
            this.treePanel.Controls.Add(this.searchPanel);
            this.treePanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treePanel.Location = new System.Drawing.Point(0, 0);
            this.treePanel.Name = "treePanel";
            this.treePanel.Size = new System.Drawing.Size(300, 660);
            this.treePanel.TabIndex = 0;
            //
            // setTree
            //
            this.setTree.HideSelection = false;
            this.setTree.Name = "setTree";
            //
            // searchPanel
            //
            // searchBoxFrame
            this.searchBoxFrame.Name = "searchBoxFrame";
            this.searchBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.searchBoxFrame.Location = new System.Drawing.Point(52, 2);
            this.searchBoxFrame.Size = new System.Drawing.Size(240, 24);
            this.searchBoxFrame.TabIndex = 1;
            this.searchBox.Size = new System.Drawing.Size(240, 20);
            this.searchBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.searchBoxFrame.Controls.Add(this.searchBox);
            this.searchPanel.Controls.Add(this.searchBoxFrame);
            this.searchPanel.Controls.Add(this.searchLabel);
            this.searchPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.searchPanel.Location = new System.Drawing.Point(0, 0);
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.Size = new System.Drawing.Size(300, 30);
            this.searchPanel.TabIndex = 0;
            //
            // searchBox
            //
            this.searchBox.Name = "searchBox";
            //
            // searchLabel
            //
            this.searchLabel.AutoSize = true;
            this.searchLabel.Location = new System.Drawing.Point(6, 7);
            this.searchLabel.Name = "searchLabel";
            this.searchLabel.Size = new System.Drawing.Size(41, 13);
            this.searchLabel.TabIndex = 0;
            this.searchLabel.Text = "Search";
            //
            // detailPanel
            //
            this.detailPanel.Controls.Add(this.splitDetail);
            this.detailPanel.Controls.Add(this.headerPanel);
            this.detailPanel.Controls.Add(this.bottomPanel);
            this.detailPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailPanel.Location = new System.Drawing.Point(0, 0);
            this.detailPanel.Name = "detailPanel";
            this.detailPanel.Size = new System.Drawing.Size(776, 660);
            this.detailPanel.TabIndex = 0;
            //
            // splitDetail
            //
            this.splitDetail.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitDetail.Location = new System.Drawing.Point(0, 56);
            this.splitDetail.Name = "splitDetail";
            this.splitDetail.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitDetail.Panel1.Controls.Add(this.spaceView);
            this.splitDetail.Panel1MinSize = 140;
            this.splitDetail.Panel2.Controls.Add(this.tabs);
            this.splitDetail.Panel2MinSize = 180;
            this.splitDetail.Size = new System.Drawing.Size(776, 566);
            this.splitDetail.SplitterDistance = 280;
            this.splitDetail.TabIndex = 1;
            //
            // spaceView
            //
            this.spaceView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.spaceView.Location = new System.Drawing.Point(0, 0);
            this.spaceView.Name = "spaceView";
            this.spaceView.Size = new System.Drawing.Size(776, 280);
            this.spaceView.TabIndex = 0;
            //
            // tabs
            //
            this.tabs.Controls.Add(this.tabClips);
            this.tabs.Controls.Add(this.tabInstances);
            this.tabs.Controls.Add(this.tabUsers);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.Location = new System.Drawing.Point(0, 0);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(776, 282);
            this.tabs.TabIndex = 0;
            //
            // tabClips
            //
            // clipListFrame
            this.clipListFrame.Name = "clipListFrame";
            this.clipListFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clipListFrame.Location = new System.Drawing.Point(3, 3);
            this.clipListFrame.Size = new System.Drawing.Size(762, 216);
            this.clipListFrame.TabIndex = 0;
            this.clipListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.clipList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.clipList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clipListFrame.Controls.Add(this.clipList);
            this.tabClips.Controls.Add(this.clipListFrame);
            this.tabClips.Controls.Add(this.clipEditPanel);
            this.tabClips.Location = new System.Drawing.Point(4, 22);
            this.tabClips.Name = "tabClips";
            this.tabClips.Padding = new System.Windows.Forms.Padding(3);
            this.tabClips.Size = new System.Drawing.Size(768, 256);
            this.tabClips.TabIndex = 0;
            this.tabClips.Text = "Clips";
            this.tabClips.UseVisualStyleBackColor = true;
            //
            // clipList
            //
            this.clipList.FullRowSelect = true;
            this.clipList.HideSelection = false;
            this.clipList.MultiSelect = false;
            this.clipList.Name = "clipList";
            this.clipList.UseCompatibleStateImageBehavior = false;
            this.clipList.View = System.Windows.Forms.View.Details;
            //
            // clipEditPanel
            //
            this.clipEditPanel.Controls.Add(this.clipNameLabel);
            // clipNameBoxFrame
            this.clipNameBoxFrame.Name = "clipNameBoxFrame";
            this.clipNameBoxFrame.Location = new System.Drawing.Point(36, 5);
            this.clipNameBoxFrame.Size = new System.Drawing.Size(300, 24);
            this.clipNameBoxFrame.TabIndex = 1;
            this.clipNameBox.Size = new System.Drawing.Size(300, 20);
            this.clipNameBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clipNameBoxFrame.Controls.Add(this.clipNameBox);
            this.clipEditPanel.Controls.Add(this.clipNameBoxFrame);
            this.clipEditPanel.Controls.Add(this.pickClipBtn);
            this.clipEditPanel.Controls.Add(this.clipDurationLabel);
            // clipDurationBoxFrame
            this.clipDurationBoxFrame.Name = "clipDurationBoxFrame";
            this.clipDurationBoxFrame.Location = new System.Drawing.Point(498, 5);
            this.clipDurationBoxFrame.Size = new System.Drawing.Size(60, 24);
            this.clipDurationBoxFrame.TabIndex = 4;
            this.clipDurationBox.Size = new System.Drawing.Size(60, 20);
            this.clipDurationBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.clipDurationBoxFrame.Controls.Add(this.clipDurationBox);
            this.clipEditPanel.Controls.Add(this.clipDurationBoxFrame);
            this.clipEditPanel.Controls.Add(this.clipMirroredCheck);
            this.clipEditPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.clipEditPanel.Location = new System.Drawing.Point(3, 219);
            this.clipEditPanel.Name = "clipEditPanel";
            this.clipEditPanel.Size = new System.Drawing.Size(762, 34);
            this.clipEditPanel.TabIndex = 1;
            //
            // clipNameLabel
            //
            this.clipNameLabel.AutoSize = true;
            this.clipNameLabel.Location = new System.Drawing.Point(4, 10);
            this.clipNameLabel.Name = "clipNameLabel";
            this.clipNameLabel.Size = new System.Drawing.Size(27, 13);
            this.clipNameLabel.TabIndex = 0;
            this.clipNameLabel.Text = "Clip";
            //
            // clipNameBox
            //
            this.clipNameBox.Name = "clipNameBox";
            //
            // pickClipBtn
            //
            this.pickClipBtn.Location = new System.Drawing.Point(342, 5);
            this.pickClipBtn.Name = "pickClipBtn";
            this.pickClipBtn.Size = new System.Drawing.Size(90, 24);
            this.pickClipBtn.TabIndex = 2;
            this.pickClipBtn.Text = "Choose...";
            this.pickClipBtn.UseVisualStyleBackColor = true;
            //
            // clipDurationLabel
            //
            this.clipDurationLabel.AutoSize = true;
            this.clipDurationLabel.Location = new System.Drawing.Point(444, 10);
            this.clipDurationLabel.Name = "clipDurationLabel";
            this.clipDurationLabel.Size = new System.Drawing.Size(50, 13);
            this.clipDurationLabel.TabIndex = 3;
            this.clipDurationLabel.Text = "Length s";
            //
            // clipDurationBox
            //
            this.clipDurationBox.Name = "clipDurationBox";
            //
            // clipMirroredCheck
            //
            this.clipMirroredCheck.AutoSize = true;
            this.clipMirroredCheck.Location = new System.Drawing.Point(572, 9);
            this.clipMirroredCheck.Name = "clipMirroredCheck";
            this.clipMirroredCheck.Size = new System.Drawing.Size(65, 17);
            this.clipMirroredCheck.TabIndex = 5;
            this.clipMirroredCheck.Text = "Mirrored";
            this.clipMirroredCheck.UseVisualStyleBackColor = true;
            //
            // tabInstances
            //
            // instanceListFrame
            this.instanceListFrame.Name = "instanceListFrame";
            this.instanceListFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.instanceListFrame.Location = new System.Drawing.Point(3, 3);
            this.instanceListFrame.Size = new System.Drawing.Size(762, 216);
            this.instanceListFrame.TabIndex = 0;
            this.instanceListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.instanceList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.instanceList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.instanceListFrame.Controls.Add(this.instanceList);
            this.tabInstances.Controls.Add(this.instanceListFrame);
            this.tabInstances.Controls.Add(this.instanceEditPanel);
            this.tabInstances.Location = new System.Drawing.Point(4, 22);
            this.tabInstances.Name = "tabInstances";
            this.tabInstances.Padding = new System.Windows.Forms.Padding(3);
            this.tabInstances.Size = new System.Drawing.Size(768, 256);
            this.tabInstances.TabIndex = 1;
            this.tabInstances.Text = "Blend points";
            this.tabInstances.UseVisualStyleBackColor = true;
            //
            // instanceList
            //
            this.instanceList.FullRowSelect = true;
            this.instanceList.HideSelection = false;
            this.instanceList.MultiSelect = false;
            this.instanceList.Name = "instanceList";
            this.instanceList.UseCompatibleStateImageBehavior = false;
            this.instanceList.View = System.Windows.Forms.View.Details;
            //
            // instanceEditPanel
            //
            this.instanceEditPanel.Controls.Add(this.instanceClipLabel);
            // instanceClipBoxFrame
            this.instanceClipBoxFrame.Name = "instanceClipBoxFrame";
            this.instanceClipBoxFrame.Location = new System.Drawing.Point(56, 4);
            this.instanceClipBoxFrame.Size = new System.Drawing.Size(340, 25);
            this.instanceClipBoxFrame.TabIndex = 1;
            this.instanceClipBox.Size = new System.Drawing.Size(340, 21);
            this.instanceClipBoxFrame.Controls.Add(this.instanceClipBox);
            this.instanceEditPanel.Controls.Add(this.instanceClipBoxFrame);
            this.instanceEditPanel.Controls.Add(this.instanceSpeedLabel);
            // instanceSpeedBoxFrame
            this.instanceSpeedBoxFrame.Name = "instanceSpeedBoxFrame";
            this.instanceSpeedBoxFrame.Location = new System.Drawing.Point(452, 5);
            this.instanceSpeedBoxFrame.Size = new System.Drawing.Size(60, 24);
            this.instanceSpeedBoxFrame.TabIndex = 3;
            this.instanceSpeedBox.Size = new System.Drawing.Size(60, 20);
            this.instanceSpeedBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.instanceSpeedBoxFrame.Controls.Add(this.instanceSpeedBox);
            this.instanceEditPanel.Controls.Add(this.instanceSpeedBoxFrame);
            this.instanceEditPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.instanceEditPanel.Location = new System.Drawing.Point(3, 219);
            this.instanceEditPanel.Name = "instanceEditPanel";
            this.instanceEditPanel.Size = new System.Drawing.Size(762, 34);
            this.instanceEditPanel.TabIndex = 1;
            //
            // instanceClipLabel
            //
            this.instanceClipLabel.AutoSize = true;
            this.instanceClipLabel.Location = new System.Drawing.Point(4, 10);
            this.instanceClipLabel.Name = "instanceClipLabel";
            this.instanceClipLabel.Size = new System.Drawing.Size(50, 13);
            this.instanceClipLabel.TabIndex = 0;
            this.instanceClipLabel.Text = "Plays";
            //
            // instanceClipBox
            //
            this.instanceClipBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.instanceClipBox.Name = "instanceClipBox";
            //
            // instanceSpeedLabel
            //
            this.instanceSpeedLabel.AutoSize = true;
            this.instanceSpeedLabel.Location = new System.Drawing.Point(410, 10);
            this.instanceSpeedLabel.Name = "instanceSpeedLabel";
            this.instanceSpeedLabel.Size = new System.Drawing.Size(38, 13);
            this.instanceSpeedLabel.TabIndex = 2;
            this.instanceSpeedLabel.Text = "Speed";
            //
            // instanceSpeedBox
            //
            this.instanceSpeedBox.Name = "instanceSpeedBox";
            //
            // tabUsers
            //
            // userListFrame
            this.userListFrame.Name = "userListFrame";
            this.userListFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.userListFrame.Location = new System.Drawing.Point(3, 3);
            this.userListFrame.Size = new System.Drawing.Size(762, 216);
            this.userListFrame.TabIndex = 0;
            this.userListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.userList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.userList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.userListFrame.Controls.Add(this.userList);
            this.tabUsers.Controls.Add(this.userListFrame);
            this.tabUsers.Controls.Add(this.userButtonPanel);
            this.tabUsers.Location = new System.Drawing.Point(4, 22);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Padding = new System.Windows.Forms.Padding(3);
            this.tabUsers.Size = new System.Drawing.Size(768, 256);
            this.tabUsers.TabIndex = 2;
            this.tabUsers.Text = "Used by";
            this.tabUsers.UseVisualStyleBackColor = true;
            //
            // userList
            //
            this.userList.FullRowSelect = true;
            this.userList.HideSelection = false;
            this.userList.Name = "userList";
            this.userList.UseCompatibleStateImageBehavior = false;
            this.userList.View = System.Windows.Forms.View.Details;
            //
            // userButtonPanel
            //
            this.userButtonPanel.Controls.Add(this.addUserBtn);
            this.userButtonPanel.Controls.Add(this.removeUserBtn);
            this.userButtonPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.userButtonPanel.Location = new System.Drawing.Point(3, 219);
            this.userButtonPanel.Name = "userButtonPanel";
            this.userButtonPanel.Size = new System.Drawing.Size(762, 34);
            this.userButtonPanel.TabIndex = 1;
            //
            // addUserBtn
            //
            this.addUserBtn.Location = new System.Drawing.Point(4, 5);
            this.addUserBtn.Name = "addUserBtn";
            this.addUserBtn.Size = new System.Drawing.Size(140, 24);
            this.addUserBtn.TabIndex = 0;
            this.addUserBtn.Text = "Give to character...";
            this.addUserBtn.UseVisualStyleBackColor = true;
            //
            // removeUserBtn
            //
            this.removeUserBtn.Location = new System.Drawing.Point(150, 5);
            this.removeUserBtn.Name = "removeUserBtn";
            this.removeUserBtn.Size = new System.Drawing.Size(90, 24);
            this.removeUserBtn.TabIndex = 1;
            this.removeUserBtn.Text = "Take away";
            this.removeUserBtn.UseVisualStyleBackColor = true;
            //
            // headerPanel
            //
            this.headerPanel.Controls.Add(this.noticeLabel);
            this.headerPanel.Controls.Add(this.headerLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(776, 56);
            this.headerPanel.TabIndex = 0;
            //
            // headerLabel
            //
            this.headerLabel.AutoSize = true;
            this.headerLabel.Location = new System.Drawing.Point(8, 8);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(0, 13);
            this.headerLabel.TabIndex = 0;
            //
            // noticeLabel
            //
            this.noticeLabel.Location = new System.Drawing.Point(8, 26);
            this.noticeLabel.Name = "noticeLabel";
            this.noticeLabel.Size = new System.Drawing.Size(760, 28);
            this.noticeLabel.TabIndex = 1;
            this.noticeLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            //
            // bottomPanel
            //
            this.bottomPanel.Controls.Add(this.statusLabel);
            this.bottomPanel.Controls.Add(this.saveBtn);
            this.bottomPanel.Controls.Add(this.pickBtn);
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomPanel.Location = new System.Drawing.Point(0, 622);
            this.bottomPanel.Name = "bottomPanel";
            this.bottomPanel.Size = new System.Drawing.Size(776, 38);
            this.bottomPanel.TabIndex = 2;
            //
            // saveBtn
            //
            this.saveBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.saveBtn.Location = new System.Drawing.Point(678, 7);
            this.saveBtn.Name = "saveBtn";
            this.saveBtn.Size = new System.Drawing.Size(90, 25);
            this.saveBtn.TabIndex = 1;
            this.saveBtn.Text = "Save";
            this.saveBtn.UseVisualStyleBackColor = true;
            //
            // pickBtn
            //
            this.pickBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.pickBtn.Location = new System.Drawing.Point(548, 7);
            this.pickBtn.Name = "pickBtn";
            this.pickBtn.Size = new System.Drawing.Size(124, 25);
            this.pickBtn.TabIndex = 2;
            this.pickBtn.Text = "Use This Blend Set";
            this.pickBtn.UseVisualStyleBackColor = true;
            this.pickBtn.Visible = false;
            //
            // statusLabel
            //
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(8, 13);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(0, 13);
            this.statusLabel.TabIndex = 0;
            //
            // EditBlendSets
            //
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(1080, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1080, 696);
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this._titleBar);
            this.MinimumSize = new System.Drawing.Size(820, 525);
            this.Name = "EditBlendSets";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Blend Sets";
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.treePanel.ResumeLayout(false);
            this.searchPanel.ResumeLayout(false);
            this.searchPanel.PerformLayout();
            this.detailPanel.ResumeLayout(false);
            this.splitDetail.Panel1.ResumeLayout(false);
            this.splitDetail.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitDetail)).EndInit();
            this.splitDetail.ResumeLayout(false);
            this.tabs.ResumeLayout(false);
            this.tabClips.ResumeLayout(false);
            this.clipEditPanel.ResumeLayout(false);
            this.clipEditPanel.PerformLayout();
            this.tabInstances.ResumeLayout(false);
            this.instanceEditPanel.ResumeLayout(false);
            this.instanceEditPanel.PerformLayout();
            this.tabUsers.ResumeLayout(false);
            this.userButtonPanel.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.bottomPanel.ResumeLayout(false);
            this.bottomPanel.PerformLayout();
            this.setTreeFrame.ResumeLayout(false);
            this.setTreeFrame.PerformLayout();
            this.searchBoxFrame.ResumeLayout(false);
            this.searchBoxFrame.PerformLayout();
            this.clipListFrame.ResumeLayout(false);
            this.clipListFrame.PerformLayout();
            this.clipNameBoxFrame.ResumeLayout(false);
            this.clipNameBoxFrame.PerformLayout();
            this.clipDurationBoxFrame.ResumeLayout(false);
            this.clipDurationBoxFrame.PerformLayout();
            this.instanceListFrame.ResumeLayout(false);
            this.instanceListFrame.PerformLayout();
            this.instanceClipBoxFrame.ResumeLayout(false);
            this.instanceClipBoxFrame.PerformLayout();
            this.instanceSpeedBoxFrame.ResumeLayout(false);
            this.instanceSpeedBoxFrame.PerformLayout();
            this.userListFrame.ResumeLayout(false);
            this.userListFrame.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame setTreeFrame;
        private OpenCAGE.Theming.OCInputFrame searchBoxFrame;
        private OpenCAGE.Theming.OCInputFrame clipListFrame;
        private OpenCAGE.Theming.OCInputFrame clipNameBoxFrame;
        private OpenCAGE.Theming.OCInputFrame clipDurationBoxFrame;
        private OpenCAGE.Theming.OCInputFrame instanceListFrame;
        private OpenCAGE.Theming.OCInputFrame instanceClipBoxFrame;
        private OpenCAGE.Theming.OCInputFrame instanceSpeedBoxFrame;
        private OpenCAGE.Theming.OCInputFrame userListFrame;

        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.Panel treePanel;
        private System.Windows.Forms.TreeView setTree;
        private System.Windows.Forms.Panel searchPanel;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.Label searchLabel;
        private System.Windows.Forms.Panel detailPanel;
        private System.Windows.Forms.SplitContainer splitDetail;
        private OpenCAGE.Popups.UserControls.BlendSpaceView spaceView;
        private OpenCAGE.Theming.OCTabControl tabs;
        private System.Windows.Forms.TabPage tabClips;
        private System.Windows.Forms.ListView clipList;
        private System.Windows.Forms.Panel clipEditPanel;
        private System.Windows.Forms.Label clipNameLabel;
        private System.Windows.Forms.TextBox clipNameBox;
        private OpenCAGE.Theming.OCButton pickClipBtn;
        private System.Windows.Forms.Label clipDurationLabel;
        private System.Windows.Forms.TextBox clipDurationBox;
        private OpenCAGE.Theming.OCCheckBox clipMirroredCheck;
        private System.Windows.Forms.TabPage tabInstances;
        private System.Windows.Forms.ListView instanceList;
        private System.Windows.Forms.Panel instanceEditPanel;
        private System.Windows.Forms.Label instanceClipLabel;
        private OpenCAGE.Theming.OCComboBox instanceClipBox;
        private System.Windows.Forms.Label instanceSpeedLabel;
        private System.Windows.Forms.TextBox instanceSpeedBox;
        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.ListView userList;
        private System.Windows.Forms.Panel userButtonPanel;
        private OpenCAGE.Theming.OCButton addUserBtn;
        private OpenCAGE.Theming.OCButton removeUserBtn;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.Label noticeLabel;
        private System.Windows.Forms.Panel bottomPanel;
        private OpenCAGE.Theming.OCButton saveBtn;
        private OpenCAGE.Theming.OCButton pickBtn;
        private System.Windows.Forms.Label statusLabel;
    }
}
