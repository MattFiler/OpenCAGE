namespace OpenCAGE
{
    partial class SelectHierarchy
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SelectHierarchy));
            this.FollowEntityThrough = new OpenCAGE.Theming.OCButton();
            this.SelectEntity = new OpenCAGE.Theming.OCButton();
            this.compositeEntityList1 = new Popups.UserControls.CompositeEntityList();
            this.pathBreadcrumb = new OpenCAGE.UserControls.CompositePathBreadcrumb();
            this.goBackOnPath = new OpenCAGE.Theming.OCButton();
            this.browseFromRoot = new OpenCAGE.Theming.OCButton();
            this.SuspendLayout();
            // 
            // FollowEntityThrough
            // 
            this.FollowEntityThrough.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.FollowEntityThrough.Location = new System.Drawing.Point(12, 791);
            this.FollowEntityThrough.Name = "FollowEntityThrough";
            this.FollowEntityThrough.Size = new System.Drawing.Size(171, 23);
            this.FollowEntityThrough.TabIndex = 148;
            this.FollowEntityThrough.Text = "Follow Entity Through";
            this.FollowEntityThrough.UseVisualStyleBackColor = true;
            this.FollowEntityThrough.Click += new System.EventHandler(this.FollowEntityThrough_Click);
            // 
            // SelectEntity
            // 
            this.SelectEntity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.SelectEntity.Location = new System.Drawing.Point(580, 791);
            this.SelectEntity.Name = "SelectEntity";
            this.SelectEntity.Size = new System.Drawing.Size(171, 23);
            this.SelectEntity.TabIndex = 147;
            this.SelectEntity.Text = "Select Entity";
            this.SelectEntity.UseVisualStyleBackColor = true;
            this.SelectEntity.Click += new System.EventHandler(this.SelectEntity_Click);
            // 
            // compositeEntityList1
            // 
            this.compositeEntityList1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.compositeEntityList1.Location = new System.Drawing.Point(9, 46);
            this.compositeEntityList1.Name = "compositeEntityList1";
            this.compositeEntityList1.Size = new System.Drawing.Size(741, 715);
            this.compositeEntityList1.TabIndex = 149;
            // 
            // pathBreadcrumb
            // 
            this.pathBreadcrumb.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pathBreadcrumb.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pathBreadcrumb.Location = new System.Drawing.Point(78, 760);
            this.pathBreadcrumb.Name = "pathBreadcrumb";
            this.pathBreadcrumb.Size = new System.Drawing.Size(672, 20);
            this.pathBreadcrumb.TabIndex = 178;
            // 
            // goBackOnPath
            // 
            this.goBackOnPath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.goBackOnPath.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.goBackOnPath.Location = new System.Drawing.Point(12, 760);
            this.goBackOnPath.Name = "goBackOnPath";
            this.goBackOnPath.Size = new System.Drawing.Size(62, 20);
            this.goBackOnPath.TabIndex = 179;
            this.goBackOnPath.Text = "< Back";
            this.goBackOnPath.UseVisualStyleBackColor = true;
            this.goBackOnPath.Click += new System.EventHandler(this.goBackOnPath_Click);
            //
            // browseFromRoot
            //
            this.browseFromRoot.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.browseFromRoot.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.browseFromRoot.Location = new System.Drawing.Point(78, 760);
            this.browseFromRoot.Name = "browseFromRoot";
            this.browseFromRoot.Size = new System.Drawing.Size(130, 20);
            this.browseFromRoot.TabIndex = 180;
            this.browseFromRoot.Text = "Browse from level root";
            this.browseFromRoot.UseVisualStyleBackColor = true;
            this.browseFromRoot.Visible = false;
            this.browseFromRoot.Click += new System.EventHandler(this.browseFromRoot_Click);
            // 
            // SelectHierarchy
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(763, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(763, 828);
            this.Controls.Add(this.pathBreadcrumb);
            this.Controls.Add(this.goBackOnPath);
            this.Controls.Add(this.browseFromRoot);
            this.Controls.Add(this.compositeEntityList1);
            this.Controls.Add(this.FollowEntityThrough);
            this.Controls.Add(this.SelectEntity);
            this.Controls.Add(this._titleBar);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.Name = "SelectHierarchy";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Select Entity";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCButton SelectEntity;
        private OpenCAGE.Theming.OCButton FollowEntityThrough;
        private Popups.UserControls.CompositeEntityList compositeEntityList1;
        private OpenCAGE.UserControls.CompositePathBreadcrumb pathBreadcrumb;
        private OpenCAGE.Theming.OCButton goBackOnPath;
        private OpenCAGE.Theming.OCButton browseFromRoot;
    }
}
