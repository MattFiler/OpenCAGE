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
            this._tree = new System.Windows.Forms.TreeView();
            this._full = new System.Windows.Forms.TextBox();
            this._switch = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // _tree
            //
            this._tree.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tree.HideSelection = false;
            this._tree.Name = "_tree";
            this._tree.ShowNodeToolTips = true;
            this._tree.TabIndex = 0;
            this._tree.Visible = false;
            this._tree.BeforeExpand += new System.Windows.Forms.TreeViewCancelEventHandler(this.TreeBeforeExpand);
            //
            // _full
            //
            this._full.Dock = System.Windows.Forms.DockStyle.Fill;
            this._full.Multiline = true;
            this._full.Name = "_full";
            this._full.ReadOnly = true;
            this._full.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._full.TabIndex = 1;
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
            this.Controls.Add(this._tree);
            this.Controls.Add(this._full);
            this.Controls.Add(this._switch);
            this.Name = "ToolReportView";
            this.Size = new System.Drawing.Size(480, 200);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
