using System.Windows.Forms;

namespace OpenCAGE.Popups
{
    partial class ToolReportView
    {
        private TreeView _tree;
        private TextBox _full;
        private Button _switch;

        private void InitializeComponent()
        {
            this._treeFrame = new OpenCAGE.Theming.OCInputFrame();
            this._fullFrame = new OpenCAGE.Theming.OCInputFrame();
            this._tree = new System.Windows.Forms.TreeView();
            this._full = new System.Windows.Forms.TextBox();
            this._switch = new OpenCAGE.Theming.OCButton();
            this._treeFrame.SuspendLayout();
            this._fullFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // _tree
            //
            this._tree.HideSelection = false;
            this._tree.Name = "_tree";
            this._tree.ShowNodeToolTips = true;
            this._tree.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.TreeBeforeExpand);
            //
            // _full
            //
            this._full.Multiline = true;
            this._full.Name = "_full";
            this._full.ReadOnly = true;
            this._full.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // _switch
            //
            this._switch.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._switch.Name = "_switch";
            this._switch.Size = new System.Drawing.Size(480, 26);
            this._switch.TabIndex = 2;
            this._switch.Text = "Show full report";
            this._switch.Visible = false;
            this._switch.Click += new System.EventHandler(this.SwitchClick);
            //
            // ToolReportView
            //
            // _treeFrame
            this._treeFrame.Name = "_treeFrame";
            this._treeFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this._treeFrame.TabIndex = 0;
            this._treeFrame.Visible = false;
            this._treeFrame.Padding = new System.Windows.Forms.Padding(5);
            this._tree.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._treeFrame.Controls.Add(this._tree);
            this.Controls.Add(this._treeFrame);
            // _fullFrame
            this._fullFrame.Name = "_fullFrame";
            this._fullFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this._fullFrame.TabIndex = 1;
            this._fullFrame.Padding = new System.Windows.Forms.Padding(5);
            this._full.Dock = System.Windows.Forms.DockStyle.Fill;
            this._full.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._fullFrame.Controls.Add(this._full);
            this.Controls.Add(this._fullFrame);
            this.Controls.Add(this._switch);
            this.Name = "ToolReportView";
            this.Size = new System.Drawing.Size(480, 200);
            this._treeFrame.ResumeLayout(false);
            this._treeFrame.PerformLayout();
            this._fullFrame.ResumeLayout(false);
            this._fullFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
            private OpenCAGE.Theming.OCInputFrame _treeFrame;
        private OpenCAGE.Theming.OCInputFrame _fullFrame;
}
}
