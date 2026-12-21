namespace OpenCAGE.Popups
{
    partial class ControlsWindow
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
            this.FlowgraphControlsFrame = new OpenCAGE.Theming.OCInputFrame();
            this.ModelViewerControlsFrame = new OpenCAGE.Theming.OCInputFrame();
            this.LevelViewerControlsFrame = new OpenCAGE.Theming.OCInputFrame();
            this.EntityListControlsFrame = new OpenCAGE.Theming.OCInputFrame();
            this.BehaviourTreeControlsFrame = new OpenCAGE.Theming.OCInputFrame();
            this.CAGEAnimationControlsFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ControlsWindow));
            this.tabControl1 = new OpenCAGE.Theming.OCTabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.FlowgraphControls = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.ModelViewerControls = new System.Windows.Forms.ListView();
            this.Action = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Binding = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.LevelViewerControls = new System.Windows.Forms.ListView();
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.EntityListControls = new System.Windows.Forms.ListView();
            this.columnHeader5 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader6 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.BehaviourTreeControls = new System.Windows.Forms.ListView();
            this.columnHeader7 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader8 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.CAGEAnimationControls = new System.Windows.Forms.ListView();
            this.columnHeader9 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader10 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.remainOnTop = new OpenCAGE.Theming.OCCheckBox();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.tabPage4.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.FlowgraphControlsFrame.SuspendLayout();
            this.ModelViewerControlsFrame.SuspendLayout();
            this.LevelViewerControlsFrame.SuspendLayout();
            this.EntityListControlsFrame.SuspendLayout();
            this.BehaviourTreeControlsFrame.SuspendLayout();
            this.CAGEAnimationControlsFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage6);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(580, 300);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            // FlowgraphControlsFrame
            this.FlowgraphControlsFrame.Name = "FlowgraphControlsFrame";
            this.FlowgraphControlsFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FlowgraphControlsFrame.Location = new System.Drawing.Point(3, 3);
            this.FlowgraphControlsFrame.Size = new System.Drawing.Size(566, 268);
            this.FlowgraphControlsFrame.TabIndex = 178;
            this.FlowgraphControlsFrame.Padding = new System.Windows.Forms.Padding(5);
            this.FlowgraphControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.FlowgraphControls.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.FlowgraphControlsFrame.Controls.Add(this.FlowgraphControls);
            this.tabPage1.Controls.Add(this.FlowgraphControlsFrame);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(572, 274);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Flowgraph Controls";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // FlowgraphControls
            // 
            this.FlowgraphControls.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.FlowgraphControls.FullRowSelect = true;
            this.FlowgraphControls.HideSelection = false;
            this.FlowgraphControls.LabelWrap = false;
            this.FlowgraphControls.MultiSelect = false;
            this.FlowgraphControls.Name = "FlowgraphControls";
            this.FlowgraphControls.UseCompatibleStateImageBehavior = false;
            this.FlowgraphControls.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Action";
            this.columnHeader1.Width = 220;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Binding";
            this.columnHeader2.Width = 240;
            // 
            // tabPage2
            // 
            // ModelViewerControlsFrame
            this.ModelViewerControlsFrame.Name = "ModelViewerControlsFrame";
            this.ModelViewerControlsFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ModelViewerControlsFrame.Location = new System.Drawing.Point(3, 3);
            this.ModelViewerControlsFrame.Size = new System.Drawing.Size(566, 268);
            this.ModelViewerControlsFrame.TabIndex = 177;
            this.ModelViewerControlsFrame.Padding = new System.Windows.Forms.Padding(5);
            this.ModelViewerControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ModelViewerControls.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ModelViewerControlsFrame.Controls.Add(this.ModelViewerControls);
            this.tabPage2.Controls.Add(this.ModelViewerControlsFrame);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(572, 274);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Model Viewer Controls";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // ModelViewerControls
            // 
            this.ModelViewerControls.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Action,
            this.Binding});
            this.ModelViewerControls.FullRowSelect = true;
            this.ModelViewerControls.HideSelection = false;
            this.ModelViewerControls.LabelWrap = false;
            this.ModelViewerControls.MultiSelect = false;
            this.ModelViewerControls.Name = "ModelViewerControls";
            this.ModelViewerControls.UseCompatibleStateImageBehavior = false;
            this.ModelViewerControls.View = System.Windows.Forms.View.Details;
            // 
            // Action
            // 
            this.Action.Text = "Action";
            this.Action.Width = 220;
            // 
            // Binding
            // 
            this.Binding.Text = "Binding";
            this.Binding.Width = 240;
            // 
            // tabPage3
            // 
            // LevelViewerControlsFrame
            this.LevelViewerControlsFrame.Name = "LevelViewerControlsFrame";
            this.LevelViewerControlsFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LevelViewerControlsFrame.Location = new System.Drawing.Point(0, 0);
            this.LevelViewerControlsFrame.Size = new System.Drawing.Size(572, 274);
            this.LevelViewerControlsFrame.TabIndex = 178;
            this.LevelViewerControlsFrame.Padding = new System.Windows.Forms.Padding(5);
            this.LevelViewerControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.LevelViewerControls.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.LevelViewerControlsFrame.Controls.Add(this.LevelViewerControls);
            this.tabPage3.Controls.Add(this.LevelViewerControlsFrame);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(572, 274);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Viewport Controls";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // LevelViewerControls
            // 
            this.LevelViewerControls.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader3,
            this.columnHeader4});
            this.LevelViewerControls.FullRowSelect = true;
            this.LevelViewerControls.HideSelection = false;
            this.LevelViewerControls.LabelWrap = false;
            this.LevelViewerControls.MultiSelect = false;
            this.LevelViewerControls.Name = "LevelViewerControls";
            this.LevelViewerControls.UseCompatibleStateImageBehavior = false;
            this.LevelViewerControls.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Action";
            this.columnHeader3.Width = 220;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Binding";
            this.columnHeader4.Width = 330;
            // 
            // tabPage4
            // 
            // EntityListControlsFrame
            this.EntityListControlsFrame.Name = "EntityListControlsFrame";
            this.EntityListControlsFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EntityListControlsFrame.Location = new System.Drawing.Point(0, 0);
            this.EntityListControlsFrame.Size = new System.Drawing.Size(572, 274);
            this.EntityListControlsFrame.TabIndex = 179;
            this.EntityListControlsFrame.Padding = new System.Windows.Forms.Padding(5);
            this.EntityListControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.EntityListControls.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.EntityListControlsFrame.Controls.Add(this.EntityListControls);
            this.tabPage4.Controls.Add(this.EntityListControlsFrame);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(572, 274);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Entity List Controls";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // EntityListControls
            // 
            this.EntityListControls.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader5,
            this.columnHeader6});
            this.EntityListControls.FullRowSelect = true;
            this.EntityListControls.HideSelection = false;
            this.EntityListControls.LabelWrap = false;
            this.EntityListControls.MultiSelect = false;
            this.EntityListControls.Name = "EntityListControls";
            this.EntityListControls.UseCompatibleStateImageBehavior = false;
            this.EntityListControls.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader5
            // 
            this.columnHeader5.Text = "Action";
            this.columnHeader5.Width = 220;
            // 
            // columnHeader6
            // 
            this.columnHeader6.Text = "Binding";
            this.columnHeader6.Width = 240;
            // 
            // tabPage5
            // 
            // BehaviourTreeControlsFrame
            this.BehaviourTreeControlsFrame.Name = "BehaviourTreeControlsFrame";
            this.BehaviourTreeControlsFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BehaviourTreeControlsFrame.Location = new System.Drawing.Point(0, 0);
            this.BehaviourTreeControlsFrame.Size = new System.Drawing.Size(572, 274);
            this.BehaviourTreeControlsFrame.TabIndex = 180;
            this.BehaviourTreeControlsFrame.Padding = new System.Windows.Forms.Padding(5);
            this.BehaviourTreeControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BehaviourTreeControls.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.BehaviourTreeControlsFrame.Controls.Add(this.BehaviourTreeControls);
            this.tabPage5.Controls.Add(this.BehaviourTreeControlsFrame);
            this.tabPage5.Location = new System.Drawing.Point(4, 22);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(572, 274);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Behaviour Tree Controls";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // BehaviourTreeControls
            // 
            this.BehaviourTreeControls.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader7,
            this.columnHeader8});
            this.BehaviourTreeControls.FullRowSelect = true;
            this.BehaviourTreeControls.HideSelection = false;
            this.BehaviourTreeControls.LabelWrap = false;
            this.BehaviourTreeControls.MultiSelect = false;
            this.BehaviourTreeControls.Name = "BehaviourTreeControls";
            this.BehaviourTreeControls.UseCompatibleStateImageBehavior = false;
            this.BehaviourTreeControls.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader7
            // 
            this.columnHeader7.Text = "Action";
            this.columnHeader7.Width = 280;
            // 
            // columnHeader8
            // 
            this.columnHeader8.Text = "Binding";
            this.columnHeader8.Width = 200;
            // 
            // tabPage6
            // 
            // CAGEAnimationControlsFrame
            this.CAGEAnimationControlsFrame.Name = "CAGEAnimationControlsFrame";
            this.CAGEAnimationControlsFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CAGEAnimationControlsFrame.Location = new System.Drawing.Point(0, 0);
            this.CAGEAnimationControlsFrame.Size = new System.Drawing.Size(572, 274);
            this.CAGEAnimationControlsFrame.TabIndex = 181;
            this.CAGEAnimationControlsFrame.Padding = new System.Windows.Forms.Padding(5);
            this.CAGEAnimationControls.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CAGEAnimationControls.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.CAGEAnimationControlsFrame.Controls.Add(this.CAGEAnimationControls);
            this.tabPage6.Controls.Add(this.CAGEAnimationControlsFrame);
            this.tabPage6.Location = new System.Drawing.Point(4, 22);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Size = new System.Drawing.Size(572, 274);
            this.tabPage6.TabIndex = 5;
            this.tabPage6.Text = "CAGEAnimation Controls";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // CAGEAnimationControls
            // 
            this.CAGEAnimationControls.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader9,
            this.columnHeader10});
            this.CAGEAnimationControls.FullRowSelect = true;
            this.CAGEAnimationControls.HideSelection = false;
            this.CAGEAnimationControls.LabelWrap = false;
            this.CAGEAnimationControls.MultiSelect = false;
            this.CAGEAnimationControls.Name = "CAGEAnimationControls";
            this.CAGEAnimationControls.UseCompatibleStateImageBehavior = false;
            this.CAGEAnimationControls.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader9
            // 
            this.columnHeader9.Text = "Action";
            this.columnHeader9.Width = 220;
            // 
            // columnHeader10
            // 
            this.columnHeader10.Text = "Binding";
            this.columnHeader10.Width = 240;
            // 
            // remainOnTop
            // 
            this.remainOnTop.AutoSize = false;
            this.remainOnTop.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.remainOnTop.Location = new System.Drawing.Point(0, 333);
            this.remainOnTop.Name = "remainOnTop";
            this.remainOnTop.Padding = new System.Windows.Forms.Padding(10, 6, 10, 8);
            this.remainOnTop.Size = new System.Drawing.Size(580, 32);
            this.remainOnTop.TabIndex = 1;
            this.remainOnTop.Text = "Remain on top";
            this.remainOnTop.UseVisualStyleBackColor = true;
            // 
            // ControlsWindow
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(580, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(580, 365);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.remainOnTop);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "ControlsWindow";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "OpenCAGE Commands Editor Controls";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage4.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            this.tabPage6.ResumeLayout(false);
            this.FlowgraphControlsFrame.ResumeLayout(false);
            this.FlowgraphControlsFrame.PerformLayout();
            this.ModelViewerControlsFrame.ResumeLayout(false);
            this.ModelViewerControlsFrame.PerformLayout();
            this.LevelViewerControlsFrame.ResumeLayout(false);
            this.LevelViewerControlsFrame.PerformLayout();
            this.EntityListControlsFrame.ResumeLayout(false);
            this.EntityListControlsFrame.PerformLayout();
            this.BehaviourTreeControlsFrame.ResumeLayout(false);
            this.BehaviourTreeControlsFrame.PerformLayout();
            this.CAGEAnimationControlsFrame.ResumeLayout(false);
            this.CAGEAnimationControlsFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame FlowgraphControlsFrame;
        private OpenCAGE.Theming.OCInputFrame ModelViewerControlsFrame;
        private OpenCAGE.Theming.OCInputFrame LevelViewerControlsFrame;
        private OpenCAGE.Theming.OCInputFrame EntityListControlsFrame;
        private OpenCAGE.Theming.OCInputFrame BehaviourTreeControlsFrame;
        private OpenCAGE.Theming.OCInputFrame CAGEAnimationControlsFrame;

        private OpenCAGE.Theming.OCTabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.ListView FlowgraphControls;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ListView ModelViewerControls;
        private System.Windows.Forms.ColumnHeader Action;
        private System.Windows.Forms.ColumnHeader Binding;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.ListView LevelViewerControls;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.ListView EntityListControls;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.ColumnHeader columnHeader6;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.ListView BehaviourTreeControls;
        private System.Windows.Forms.ColumnHeader columnHeader7;
        private System.Windows.Forms.ColumnHeader columnHeader8;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.ListView CAGEAnimationControls;
        private System.Windows.Forms.ColumnHeader columnHeader9;
        private System.Windows.Forms.ColumnHeader columnHeader10;
        private OpenCAGE.Theming.OCCheckBox remainOnTop;
    }
}
