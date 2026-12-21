namespace AlienPAK
{
    partial class ModelEditor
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
            this.FileTreeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.FileTree = new System.Windows.Forms.TreeView();
            this.elementHost1 = new System.Windows.Forms.Integration.ElementHost();
            this.modelEditorControlsWPF1 = new AlienPAK.ModelEditorControlsWPF();
            this.FileTreeFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // FileTree
            //
            this.FileTree.Name = "FileTree";
            this.FileTree.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.FileTree_AfterSelect);
            //
            // elementHost1
            //
            this.elementHost1.Location = new System.Drawing.Point(507, 40);
            this.elementHost1.Name = "elementHost1";
            this.elementHost1.Size = new System.Drawing.Size(600, 676);
            this.elementHost1.TabIndex = 18;
            this.elementHost1.Text = "elementHost1";
            this.elementHost1.Child = this.modelEditorControlsWPF1;
            //
            // ModelEditor
            //
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(1111, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1111, 717);
            this.Controls.Add(this.elementHost1);
            // FileTreeFrame
            this.FileTreeFrame.Name = "FileTreeFrame";
            this.FileTreeFrame.Location = new System.Drawing.Point(1, 37);
            this.FileTreeFrame.Size = new System.Drawing.Size(500, 679);
            this.FileTreeFrame.TabIndex = 6;
            this.FileTreeFrame.Padding = new System.Windows.Forms.Padding(5);
            this.FileTree.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FileTree.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.FileTreeFrame.Controls.Add(this.FileTree);
            this.Controls.Add(this.FileTreeFrame);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "ModelEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ModelEditor";
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.FileTreeFrame.ResumeLayout(false);
            this.FileTreeFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame FileTreeFrame;

        private System.Windows.Forms.TreeView FileTree;
        private System.Windows.Forms.Integration.ElementHost elementHost1;
        private ModelEditorControlsWPF modelEditorControlsWPF1;
    }
}
