namespace OpenCAGE.Popups
{
    partial class SelectDestinationPin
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
            this.listView1Frame = new OpenCAGE.Theming.OCInputFrame();
            this.findBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("a pin");
            System.Windows.Forms.ListViewItem listViewItem2 = new System.Windows.Forms.ListViewItem("another pin");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectDestinationPin));
            this.button1 = new OpenCAGE.Theming.OCButton();
            this.listView1 = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.findLabel = new System.Windows.Forms.Label();
            this.findBox = new System.Windows.Forms.TextBox();
            this.listView1Frame.SuspendLayout();
            this.findBoxFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.button1.Location = new System.Drawing.Point(245, 580);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(132, 31);
            this.button1.TabIndex = 3;
            this.button1.Text = "Connect";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // listView1
            // 
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1});
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1,
            listViewItem2});
            this.listView1.MultiSelect = false;
            this.listView1.Name = "listView1";
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            this.listView1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listView1_KeyDown);
            this.listView1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listView1_MouseDoubleClick);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Pin";
            this.columnHeader1.Width = 314;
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
            // SelectDestinationPin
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
            // listView1Frame
            this.listView1Frame.Name = "listView1Frame";
            this.listView1Frame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listView1Frame.Location = new System.Drawing.Point(12, 74);
            this.listView1Frame.Size = new System.Drawing.Size(365, 500);
            this.listView1Frame.TabIndex = 2;
            this.listView1Frame.Padding = new System.Windows.Forms.Padding(5);
            this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listView1Frame.Controls.Add(this.listView1);
            this.Controls.Add(this.listView1Frame);
            this.Controls.Add(this.button1);
            this.Controls.Add(this._titleBar);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.Name = "SelectDestinationPin";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select Destination Pin";
            this.listView1Frame.ResumeLayout(false);
            this.listView1Frame.PerformLayout();
            this.findBoxFrame.ResumeLayout(false);
            this.findBoxFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame listView1Frame;
        private OpenCAGE.Theming.OCInputFrame findBoxFrame;

        private OpenCAGE.Theming.OCButton button1;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.Label findLabel;
        private System.Windows.Forms.TextBox findBox;
    }
}
