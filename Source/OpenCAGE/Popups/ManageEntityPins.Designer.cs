namespace OpenCAGE.Popups
{
    partial class ManageEntityPins
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this._titleBar = new OpenCAGE.Theming.OCTitleBar();
            this.listView1Frame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageEntityPins));
            this.saveBtn = new OpenCAGE.Theming.OCButton();
            this.selectAllBtn = new OpenCAGE.Theming.OCButton();
            this.deselectAllBtn = new OpenCAGE.Theming.OCButton();
            this.listView1 = new System.Windows.Forms.ListView();
            this.pinColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.linksColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.listView1Frame.SuspendLayout();
            this.SuspendLayout();
            // 
            // saveBtn
            // 
            this.saveBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.saveBtn.Location = new System.Drawing.Point(245, 580);
            this.saveBtn.Name = "saveBtn";
            this.saveBtn.Size = new System.Drawing.Size(132, 31);
            this.saveBtn.TabIndex = 0;
            this.saveBtn.Text = "Save";
            this.saveBtn.UseVisualStyleBackColor = true;
            this.saveBtn.Click += new System.EventHandler(this.saveBtn_Click);
            // 
            // selectAllBtn
            // 
            this.selectAllBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.selectAllBtn.Location = new System.Drawing.Point(12, 580);
            this.selectAllBtn.Name = "selectAllBtn";
            this.selectAllBtn.Size = new System.Drawing.Size(78, 31);
            this.selectAllBtn.TabIndex = 1;
            this.selectAllBtn.Text = "Select All";
            this.selectAllBtn.UseVisualStyleBackColor = true;
            this.selectAllBtn.Click += new System.EventHandler(this.selectAllBtn_Click);
            // 
            // deselectAllBtn
            // 
            this.deselectAllBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.deselectAllBtn.Location = new System.Drawing.Point(96, 580);
            this.deselectAllBtn.Name = "deselectAllBtn";
            this.deselectAllBtn.Size = new System.Drawing.Size(78, 31);
            this.deselectAllBtn.TabIndex = 2;
            this.deselectAllBtn.Text = "Deselect All";
            this.deselectAllBtn.UseVisualStyleBackColor = true;
            this.deselectAllBtn.Click += new System.EventHandler(this.deselectAllBtn_Click);
            // 
            // listView1
            // 
            this.listView1.CheckBoxes = true;
            this.listView1.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.pinColumn,
            this.linksColumn});
            this.listView1.FullRowSelect = true;
            this.listView1.HideSelection = false;
            this.listView1.Name = "listView1";
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.Details;
            // 
            // pinColumn
            // 
            this.pinColumn.Text = "Pin";
            this.pinColumn.Width = 220;
            // 
            // linksColumn
            // 
            this.linksColumn.Text = "Links";
            this.linksColumn.Width = 120;
            // 
            // ManageEntityPins
            // 
            this.AcceptButton = this.saveBtn;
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
            // listView1Frame
            this.listView1Frame.Name = "listView1Frame";
            this.listView1Frame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listView1Frame.Location = new System.Drawing.Point(12, 48);
            this.listView1Frame.Size = new System.Drawing.Size(365, 526);
            this.listView1Frame.TabIndex = 2;
            this.listView1Frame.Padding = new System.Windows.Forms.Padding(5);
            this.listView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listView1Frame.Controls.Add(this.listView1);
            this.Controls.Add(this.listView1Frame);
            this.Controls.Add(this.deselectAllBtn);
            this.Controls.Add(this.selectAllBtn);
            this.Controls.Add(this.saveBtn);
            this.Controls.Add(this._titleBar);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.Name = "ManageEntityPins";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Manage Pins";
            this.listView1Frame.ResumeLayout(false);
            this.listView1Frame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame listView1Frame;

        private OpenCAGE.Theming.OCButton saveBtn;
        private OpenCAGE.Theming.OCButton selectAllBtn;
        private OpenCAGE.Theming.OCButton deselectAllBtn;
        private System.Windows.Forms.ListView listView1;
        private System.Windows.Forms.ColumnHeader pinColumn;
        private System.Windows.Forms.ColumnHeader linksColumn;
    }
}
