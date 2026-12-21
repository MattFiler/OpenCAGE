namespace OpenCAGE
{
    partial class ShowCrossRefs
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
            this.entityListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.flowgraphListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.ListViewGroup listViewGroup1 = new System.Windows.Forms.ListViewGroup("Parameters", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup2 = new System.Windows.Forms.ListViewGroup("Functions", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup3 = new System.Windows.Forms.ListViewGroup("Composite Instances", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup4 = new System.Windows.Forms.ListViewGroup("Proxies", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup5 = new System.Windows.Forms.ListViewGroup("Aliases", System.Windows.Forms.HorizontalAlignment.Left);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ShowCrossRefs));
            this.label = new System.Windows.Forms.Label();
            this.jumpToEntity = new OpenCAGE.Theming.OCButton();
            this.showLinkedProxies = new OpenCAGE.Theming.OCButton();
            this.showLinkedOverrides = new OpenCAGE.Theming.OCButton();
            this.showLinkedTriggerSequences = new OpenCAGE.Theming.OCButton();
            this.showLinkedCageAnimations = new OpenCAGE.Theming.OCButton();
            this.entityList = new System.Windows.Forms.ListView();
            this.EntityName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.EntityType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.showFlowgraphs = new OpenCAGE.Theming.OCButton();
            this.scopeLabel = new System.Windows.Forms.Label();
            this.scopeSettingsBtn = new OpenCAGE.Theming.OCButton();
            this.flowgraphList = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.referenceContextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.jumpToToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.autoAddToTriggerSequenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.removeReferenceToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.referenceContextMenu.SuspendLayout();
            this.entityListFrame.SuspendLayout();
            this.flowgraphListFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Location = new System.Drawing.Point(129, 47);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(139, 13);
            this.label.TabIndex = 148;
            this.label.Text = "Nodes created for this entity";
            // 
            // jumpToEntity
            // 
            this.jumpToEntity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.jumpToEntity.Location = new System.Drawing.Point(724, 452);
            this.jumpToEntity.Name = "jumpToEntity";
            this.jumpToEntity.Size = new System.Drawing.Size(147, 23);
            this.jumpToEntity.TabIndex = 150;
            this.jumpToEntity.Text = "Jump To Selected";
            this.jumpToEntity.UseVisualStyleBackColor = true;
            this.jumpToEntity.Click += new System.EventHandler(this.jumpToEntity_Click);
            // 
            // showLinkedProxies
            // 
            this.showLinkedProxies.Location = new System.Drawing.Point(12, 112);
            this.showLinkedProxies.Name = "showLinkedProxies";
            this.showLinkedProxies.Size = new System.Drawing.Size(114, 41);
            this.showLinkedProxies.TabIndex = 151;
            this.showLinkedProxies.Text = "Proxies";
            this.showLinkedProxies.UseVisualStyleBackColor = true;
            this.showLinkedProxies.Click += new System.EventHandler(this.showLinkedProxies_Click);
            // 
            // showLinkedOverrides
            // 
            this.showLinkedOverrides.Location = new System.Drawing.Point(12, 159);
            this.showLinkedOverrides.Name = "showLinkedOverrides";
            this.showLinkedOverrides.Size = new System.Drawing.Size(114, 41);
            this.showLinkedOverrides.TabIndex = 152;
            this.showLinkedOverrides.Text = "Aliases";
            this.showLinkedOverrides.UseVisualStyleBackColor = true;
            this.showLinkedOverrides.Click += new System.EventHandler(this.showLinkedOverrides_Click);
            // 
            // showLinkedTriggerSequences
            // 
            this.showLinkedTriggerSequences.Location = new System.Drawing.Point(12, 206);
            this.showLinkedTriggerSequences.Name = "showLinkedTriggerSequences";
            this.showLinkedTriggerSequences.Size = new System.Drawing.Size(114, 41);
            this.showLinkedTriggerSequences.TabIndex = 153;
            this.showLinkedTriggerSequences.Text = "TriggerSequences";
            this.showLinkedTriggerSequences.UseVisualStyleBackColor = true;
            this.showLinkedTriggerSequences.Click += new System.EventHandler(this.showLinkedTriggerSequences_Click);
            // 
            // showLinkedCageAnimations
            // 
            this.showLinkedCageAnimations.Location = new System.Drawing.Point(12, 253);
            this.showLinkedCageAnimations.Name = "showLinkedCageAnimations";
            this.showLinkedCageAnimations.Size = new System.Drawing.Size(114, 41);
            this.showLinkedCageAnimations.TabIndex = 154;
            this.showLinkedCageAnimations.Text = "CAGEAnimations";
            this.showLinkedCageAnimations.UseVisualStyleBackColor = true;
            this.showLinkedCageAnimations.Click += new System.EventHandler(this.showLinkedCageAnimations_Click);
            // 
            // entityList
            // 
            this.entityList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.EntityName,
            this.EntityType});
            this.entityList.ContextMenuStrip = this.referenceContextMenu;
            this.entityList.FullRowSelect = true;
            listViewGroup1.Header = "Parameters";
            listViewGroup1.Name = "Variables";
            listViewGroup2.Header = "Functions";
            listViewGroup2.Name = "Functions";
            listViewGroup3.Header = "Composite Instances";
            listViewGroup3.Name = "Composites";
            listViewGroup4.Header = "Proxies";
            listViewGroup4.Name = "Proxies";
            listViewGroup5.Header = "Aliases";
            listViewGroup5.Name = "Aliases";
            this.entityList.Groups.AddRange(new System.Windows.Forms.ListViewGroup[] {
            listViewGroup1,
            listViewGroup2,
            listViewGroup3,
            listViewGroup4,
            listViewGroup5});
            this.entityList.HideSelection = false;
            this.entityList.LabelWrap = false;
            this.entityList.Name = "entityList";
            this.entityList.UseCompatibleStateImageBehavior = false;
            this.entityList.View = System.Windows.Forms.View.Details;
            // 
            // EntityName
            // 
            this.EntityName.Text = "Name";
            this.EntityName.Width = 509;
            // 
            // EntityType
            // 
            this.EntityType.Text = "Type";
            this.EntityType.Width = 163;
            // 
            // showFlowgraphs
            // 
            this.showFlowgraphs.Location = new System.Drawing.Point(12, 65);
            this.showFlowgraphs.Name = "showFlowgraphs";
            this.showFlowgraphs.Size = new System.Drawing.Size(114, 41);
            this.showFlowgraphs.TabIndex = 179;
            this.showFlowgraphs.Text = "Flowgraphs";
            this.showFlowgraphs.UseVisualStyleBackColor = true;
            this.showFlowgraphs.Click += new System.EventHandler(this.showFlowgraphs_Click);
            // 
            // scopeSettingsBtn
            // 
            this.scopeLabel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.scopeLabel.AutoEllipsis = true;
            this.scopeLabel.Location = new System.Drawing.Point(46, 452);
            this.scopeLabel.Name = "scopeLabel";
            this.scopeLabel.Size = new System.Drawing.Size(290, 25);
            this.scopeLabel.Text = "Search scope";
            this.scopeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.scopeSettingsBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.scopeSettingsBtn.Location = new System.Drawing.Point(12, 452);
            this.scopeSettingsBtn.Name = "scopeSettingsBtn";
            this.scopeSettingsBtn.Size = new System.Drawing.Size(28, 25);
            this.scopeSettingsBtn.TabIndex = 182;
            this.scopeSettingsBtn.UseVisualStyleBackColor = true;
            // 
            // flowgraphList
            // 
            this.flowgraphList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.flowgraphList.ContextMenuStrip = this.referenceContextMenu;
            this.flowgraphList.FullRowSelect = true;
            this.flowgraphList.GridLines = true;
            this.flowgraphList.HideSelection = false;
            this.flowgraphList.LabelWrap = false;
            this.flowgraphList.Name = "flowgraphList";
            this.flowgraphList.ShowGroups = false;
            this.flowgraphList.UseCompatibleStateImageBehavior = false;
            this.flowgraphList.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Flowgraph Name";
            this.columnHeader1.Width = 417;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Number Of Nodes";
            this.columnHeader2.Width = 170;
            // 
            // referenceContextMenu
            // 
            this.referenceContextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.jumpToToolStripMenuItem,
            this.autoAddToTriggerSequenceToolStripMenuItem,
            this.toolStripSeparator1,
            this.removeReferenceToolStripMenuItem});
            this.referenceContextMenu.Name = "referenceContextMenu";
            this.referenceContextMenu.Size = new System.Drawing.Size(181, 76);
            this.referenceContextMenu.Opening += new System.ComponentModel.CancelEventHandler(this.referenceContextMenu_Opening);
            // 
            // jumpToToolStripMenuItem
            // 
            this.jumpToToolStripMenuItem.Name = "jumpToToolStripMenuItem";
            this.jumpToToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.jumpToToolStripMenuItem.Text = "Jump To";
            this.jumpToToolStripMenuItem.Click += new System.EventHandler(this.jumpToToolStripMenuItem_Click);
            //
            // autoAddToTriggerSequenceToolStripMenuItem
            //
            this.autoAddToTriggerSequenceToolStripMenuItem.Name = "autoAddToTriggerSequenceToolStripMenuItem";
            this.autoAddToTriggerSequenceToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.autoAddToTriggerSequenceToolStripMenuItem.Text = "Auto-add New Entities To TriggerSequence";
            this.autoAddToTriggerSequenceToolStripMenuItem.Click += new System.EventHandler(this.autoAddToTriggerSequenceToolStripMenuItem_Click);
            //
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // removeReferenceToolStripMenuItem
            // 
            this.removeReferenceToolStripMenuItem.Name = "removeReferenceToolStripMenuItem";
            this.removeReferenceToolStripMenuItem.ShortcutKeyDisplayString = "Del";
            this.removeReferenceToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.removeReferenceToolStripMenuItem.Text = "Remove";
            this.removeReferenceToolStripMenuItem.Click += new System.EventHandler(this.removeReferenceToolStripMenuItem_Click);
            // 
            // ShowCrossRefs
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(882, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(882, 484);
            // flowgraphListFrame
            this.flowgraphListFrame.Name = "flowgraphListFrame";
            this.flowgraphListFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowgraphListFrame.Location = new System.Drawing.Point(132, 65);
            this.flowgraphListFrame.Size = new System.Drawing.Size(738, 381);
            this.flowgraphListFrame.TabIndex = 180;
            this.flowgraphListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.flowgraphList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowgraphList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.flowgraphListFrame.Controls.Add(this.flowgraphList);
            this.Controls.Add(this.flowgraphListFrame);
            this.Controls.Add(this.scopeLabel);
            this.Controls.Add(this.scopeSettingsBtn);
            this.Controls.Add(this.showFlowgraphs);
            // entityListFrame
            this.entityListFrame.Name = "entityListFrame";
            this.entityListFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.entityListFrame.Location = new System.Drawing.Point(132, 65);
            this.entityListFrame.Size = new System.Drawing.Size(738, 381);
            this.entityListFrame.TabIndex = 178;
            this.entityListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.entityList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entityList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.entityListFrame.Controls.Add(this.entityList);
            this.Controls.Add(this.entityListFrame);
            this.Controls.Add(this.showLinkedCageAnimations);
            this.Controls.Add(this.showLinkedTriggerSequences);
            this.Controls.Add(this.showLinkedOverrides);
            this.Controls.Add(this.showLinkedProxies);
            this.Controls.Add(this.jumpToEntity);
            this.Controls.Add(this.label);
            this.Controls.Add(this._titleBar);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.Name = "ShowCrossRefs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Entity References";
            this.referenceContextMenu.ResumeLayout(false);
            this.entityListFrame.ResumeLayout(false);
            this.entityListFrame.PerformLayout();
            this.flowgraphListFrame.ResumeLayout(false);
            this.flowgraphListFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame entityListFrame;
        private OpenCAGE.Theming.OCInputFrame flowgraphListFrame;
        private System.Windows.Forms.Label label;
        private OpenCAGE.Theming.OCButton jumpToEntity;
        private OpenCAGE.Theming.OCButton showLinkedProxies;
        private OpenCAGE.Theming.OCButton showLinkedOverrides;
        private OpenCAGE.Theming.OCButton showLinkedTriggerSequences;
        private OpenCAGE.Theming.OCButton showLinkedCageAnimations;
        private System.Windows.Forms.ListView entityList;
        private System.Windows.Forms.ColumnHeader EntityName;
        private System.Windows.Forms.ColumnHeader EntityType;
        private OpenCAGE.Theming.OCButton showFlowgraphs;
        private System.Windows.Forms.Label scopeLabel;
        private OpenCAGE.Theming.OCButton scopeSettingsBtn;
        private System.Windows.Forms.ListView flowgraphList;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ContextMenuStrip referenceContextMenu;
        private System.Windows.Forms.ToolStripMenuItem jumpToToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem autoAddToTriggerSequenceToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem removeReferenceToolStripMenuItem;
    }
}
