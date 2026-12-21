namespace OpenCAGE.Popups
{
    partial class ShowConnectedLinks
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
            this.linkListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.findBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.goToButton = new OpenCAGE.Theming.OCButton();
            this.linkList = new System.Windows.Forms.ListView();
            this.pinColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.orderColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.nodeColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.linkedPinColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.findLabel = new System.Windows.Forms.Label();
            this.findBox = new System.Windows.Forms.TextBox();
            this.countLabel = new System.Windows.Forms.Label();
            this.moveUpButton = new OpenCAGE.Theming.OCButton();
            this.moveDownButton = new OpenCAGE.Theming.OCButton();
            this.linkListFrame.SuspendLayout();
            this.findBoxFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // goToButton
            //
            this.goToButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.goToButton.Location = new System.Drawing.Point(245, 580);
            this.goToButton.Name = "goToButton";
            this.goToButton.Size = new System.Drawing.Size(132, 31);
            this.goToButton.TabIndex = 4;
            this.goToButton.Text = "Go To";
            this.goToButton.UseVisualStyleBackColor = true;
            this.goToButton.Click += new System.EventHandler(this.goToButton_Click);
            //
            // linkList
            //
            this.linkList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.pinColumn,
            this.orderColumn,
            this.nodeColumn,
            this.linkedPinColumn});
            this.linkList.FullRowSelect = true;
            this.linkList.HideSelection = false;
            this.linkList.MultiSelect = false;
            this.linkList.Name = "linkList";
            this.linkList.ShowItemToolTips = true;
            this.linkList.UseCompatibleStateImageBehavior = false;
            this.linkList.View = System.Windows.Forms.View.Details;
            this.linkList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.linkList_KeyDown);
            this.linkList.SelectedIndexChanged += new System.EventHandler(this.linkList_SelectedIndexChanged);
            this.linkList.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.linkList_MouseDoubleClick);
            //
            // pinColumn
            //
            this.pinColumn.Text = "Pin";
            this.pinColumn.Width = 90;
            //
            // orderColumn
            //
            this.orderColumn.Text = "Order";
            this.orderColumn.Width = 40;
            //
            // nodeColumn
            //
            this.nodeColumn.Text = "Linked Node";
            this.nodeColumn.Width = 135;
            //
            // linkedPinColumn
            //
            this.linkedPinColumn.Text = "Linked Pin";
            this.linkedPinColumn.Width = 80;
            //
            // findLabel
            //
            this.findLabel.AutoSize = true;
            this.findLabel.Location = new System.Drawing.Point(12, 51);
            this.findLabel.Name = "findLabel";
            this.findLabel.Size = new System.Drawing.Size(30, 13);
            this.findLabel.TabIndex = 0;
            this.findLabel.Text = "Find:";
            //
            // findBox
            //
            this.findBox.Name = "findBox";
            this.findBox.TextChanged += new System.EventHandler(this.findBox_TextChanged);
            this.findBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.findBox_KeyDown);
            //
            // countLabel
            //
            this.countLabel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.countLabel.AutoEllipsis = true;
            this.countLabel.Location = new System.Drawing.Point(12, 580);
            this.countLabel.Name = "countLabel";
            this.countLabel.Size = new System.Drawing.Size(227, 31);
            this.countLabel.TabIndex = 3;
            this.countLabel.Text = "0 links.";
            this.countLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // moveUpButton
            //
            this.moveUpButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.moveUpButton.Enabled = false;
            this.moveUpButton.Location = new System.Drawing.Point(12, 547);
            this.moveUpButton.Name = "moveUpButton";
            this.moveUpButton.Size = new System.Drawing.Size(90, 27);
            this.moveUpButton.TabIndex = 5;
            this.moveUpButton.Text = "Move Up";
            this.moveUpButton.UseVisualStyleBackColor = true;
            this.moveUpButton.Click += new System.EventHandler(this.moveUpButton_Click);
            //
            // moveDownButton
            //
            this.moveDownButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.moveDownButton.Enabled = false;
            this.moveDownButton.Location = new System.Drawing.Point(108, 547);
            this.moveDownButton.Name = "moveDownButton";
            this.moveDownButton.Size = new System.Drawing.Size(90, 27);
            this.moveDownButton.TabIndex = 6;
            this.moveDownButton.Text = "Move Down";
            this.moveDownButton.UseVisualStyleBackColor = true;
            this.moveDownButton.Click += new System.EventHandler(this.moveDownButton_Click);
            //
            // ShowConnectedLinks
            //
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(389, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(389, 623);
            this.Controls.Add(this.moveDownButton);
            this.Controls.Add(this.moveUpButton);
            this.Controls.Add(this.countLabel);
            // findBoxFrame
            this.findBoxFrame.Name = "findBoxFrame";
            this.findBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.findBoxFrame.Location = new System.Drawing.Point(48, 46);
            this.findBoxFrame.Size = new System.Drawing.Size(329, 24);
            this.findBoxFrame.TabIndex = 1;
            this.findBox.Size = new System.Drawing.Size(329, 20);
            this.findBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.findBoxFrame.Controls.Add(this.findBox);
            this.Controls.Add(this.findBoxFrame);
            this.Controls.Add(this.findLabel);
            // linkListFrame
            this.linkListFrame.Name = "linkListFrame";
            this.linkListFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.linkListFrame.Location = new System.Drawing.Point(12, 74);
            this.linkListFrame.Size = new System.Drawing.Size(365, 467);
            this.linkListFrame.TabIndex = 2;
            this.linkListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.linkList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.linkList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.linkListFrame.Controls.Add(this.linkList);
            this.Controls.Add(this.linkListFrame);
            this.Controls.Add(this.goToButton);
            this.Controls.Add(this._titleBar);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.Name = "ShowConnectedLinks";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Connected Links";
            this.linkListFrame.ResumeLayout(false);
            this.linkListFrame.PerformLayout();
            this.findBoxFrame.ResumeLayout(false);
            this.findBoxFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame linkListFrame;
        private OpenCAGE.Theming.OCInputFrame findBoxFrame;

        private OpenCAGE.Theming.OCButton goToButton;
        private System.Windows.Forms.ListView linkList;
        private System.Windows.Forms.ColumnHeader pinColumn;
        private System.Windows.Forms.ColumnHeader orderColumn;
        private System.Windows.Forms.ColumnHeader nodeColumn;
        private System.Windows.Forms.ColumnHeader linkedPinColumn;
        private System.Windows.Forms.Label findLabel;
        private System.Windows.Forms.TextBox findBox;
        private System.Windows.Forms.Label countLabel;
        private OpenCAGE.Theming.OCButton moveUpButton;
        private OpenCAGE.Theming.OCButton moveDownButton;
    }
}
