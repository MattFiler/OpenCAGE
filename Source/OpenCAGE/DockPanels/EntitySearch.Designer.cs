namespace OpenCAGE.DockPanels
{
    partial class EntitySearch
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Unsubscribe();
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private OpenCAGE.Theming.OCInputFrame modeComboFrame;
        private OpenCAGE.Theming.OCInputFrame nameSearchBoxFrame;
        private OpenCAGE.Theming.OCInputFrame functionTypeComboFrame;
        private OpenCAGE.Theming.OCInputFrame compositeNameBoxFrame;
        private OpenCAGE.Theming.OCInputFrame entityListFrame;

        private void InitializeComponent()
        {
            this.modeComboFrame = new OpenCAGE.Theming.OCInputFrame();
            this.nameSearchBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.functionTypeComboFrame = new OpenCAGE.Theming.OCInputFrame();
            this.compositeNameBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.entityListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager entityListResources = new System.ComponentModel.ComponentResourceManager(typeof(OpenCAGE.Popups.UserControls.CompositeEntityList));
            this.searchHeaderPanel = new System.Windows.Forms.Panel();
            this.modeCombo = new OpenCAGE.Theming.OCComboBox();
            this.scopeLabel = new System.Windows.Forms.Label();
            this.scopeSettingsBtn = new OpenCAGE.Theming.OCButton();
            this.nameSearchBox = new System.Windows.Forms.TextBox();
            this.clearSearchBtn = new OpenCAGE.Theming.OCButton();
            this.functionTypeCombo = new OpenCAGE.Theming.OCComboBox();
            this.browseFunctionButton = new OpenCAGE.Theming.OCButton();
            this.compositeNameBox = new System.Windows.Forms.TextBox();
            this.browseCompositeButton = new OpenCAGE.Theming.OCButton();
            this.entityList = new System.Windows.Forms.ListView();
            this.entityNameColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.entityTypeColumn = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.searchHeaderPanel.SuspendLayout();
            this.modeComboFrame.SuspendLayout();
            this.nameSearchBoxFrame.SuspendLayout();
            this.functionTypeComboFrame.SuspendLayout();
            this.compositeNameBoxFrame.SuspendLayout();
            this.entityListFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // searchHeaderPanel
            // 
            // modeComboFrame
            this.modeComboFrame.Name = "modeComboFrame";
            this.modeComboFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.modeComboFrame.Location = new System.Drawing.Point(0, 2);
            this.modeComboFrame.Size = new System.Drawing.Size(333, 28);
            this.modeComboFrame.TabIndex = 0;
            this.modeComboFrame.Controls.Add(this.modeCombo);
            this.searchHeaderPanel.Controls.Add(this.modeComboFrame);
            this.searchHeaderPanel.Controls.Add(this.scopeLabel);
            this.searchHeaderPanel.Controls.Add(this.scopeSettingsBtn);
            // nameSearchBoxFrame
            this.nameSearchBoxFrame.Name = "nameSearchBoxFrame";
            this.nameSearchBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.nameSearchBoxFrame.Location = new System.Drawing.Point(0, 34);
            this.nameSearchBoxFrame.Size = new System.Drawing.Size(333, 28);
            this.nameSearchBoxFrame.TabIndex = 2;
            this.nameSearchBoxFrame.Controls.Add(this.nameSearchBox);
            this.searchHeaderPanel.Controls.Add(this.nameSearchBoxFrame);
            this.searchHeaderPanel.Controls.Add(this.clearSearchBtn);
            // functionTypeComboFrame
            this.functionTypeComboFrame.Name = "functionTypeComboFrame";
            this.functionTypeComboFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.functionTypeComboFrame.Location = new System.Drawing.Point(0, 34);
            this.functionTypeComboFrame.Size = new System.Drawing.Size(333, 28);
            this.functionTypeComboFrame.TabIndex = 4;
            this.functionTypeComboFrame.Visible = false;
            this.functionTypeComboFrame.Controls.Add(this.functionTypeCombo);
            this.searchHeaderPanel.Controls.Add(this.functionTypeComboFrame);
            this.searchHeaderPanel.Controls.Add(this.browseFunctionButton);
            // compositeNameBoxFrame
            this.compositeNameBoxFrame.Name = "compositeNameBoxFrame";
            this.compositeNameBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.compositeNameBoxFrame.Location = new System.Drawing.Point(0, 34);
            this.compositeNameBoxFrame.Size = new System.Drawing.Size(333, 28);
            this.compositeNameBoxFrame.TabIndex = 6;
            this.compositeNameBoxFrame.Visible = false;
            this.compositeNameBoxFrame.Controls.Add(this.compositeNameBox);
            this.searchHeaderPanel.Controls.Add(this.compositeNameBoxFrame);
            this.searchHeaderPanel.Controls.Add(this.browseCompositeButton);
            this.searchHeaderPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.searchHeaderPanel.Name = "searchHeaderPanel";
            this.searchHeaderPanel.Size = new System.Drawing.Size(365, 86);
            this.searchHeaderPanel.TabIndex = 0;
            // 
            // modeCombo
            // 
            this.modeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.modeCombo.FormattingEnabled = true;
            this.modeCombo.Name = "modeCombo";
            // 
            // scopeSettingsBtn
            // 
            this.scopeLabel.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.scopeLabel.AutoEllipsis = true;
            this.scopeLabel.Location = new System.Drawing.Point(0, 64);
            this.scopeLabel.Name = "scopeLabel";
            this.scopeLabel.Size = new System.Drawing.Size(365, 20);
            this.scopeLabel.Text = "Search scope";
            this.scopeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.scopeSettingsBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.scopeSettingsBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.scopeSettingsBtn.Location = new System.Drawing.Point(337, 2);
            this.scopeSettingsBtn.Name = "scopeSettingsBtn";
            this.scopeSettingsBtn.Size = new System.Drawing.Size(28, 28);
            this.scopeSettingsBtn.TabIndex = 1;
            this.scopeSettingsBtn.UseVisualStyleBackColor = true;
            // 
            // nameSearchBox
            // 
            this.nameSearchBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.nameSearchBox.Name = "nameSearchBox";
            // 
            // clearSearchBtn
            // 
            this.clearSearchBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.clearSearchBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clearSearchBtn.Image = ((System.Drawing.Image)(entityListResources.GetObject("clearSearchBtn.Image")));
            this.clearSearchBtn.Location = new System.Drawing.Point(337, 34);
            this.clearSearchBtn.Name = "clearSearchBtn";
            this.clearSearchBtn.Size = new System.Drawing.Size(28, 28);
            this.clearSearchBtn.TabIndex = 3;
            this.clearSearchBtn.UseVisualStyleBackColor = true;
            this.clearSearchBtn.Visible = false;
            // 
            // functionTypeCombo
            // 
            this.functionTypeCombo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.functionTypeCombo.FormattingEnabled = true;
            this.functionTypeCombo.Name = "functionTypeCombo";
            // 
            // browseFunctionButton
            // 
            this.browseFunctionButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.browseFunctionButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.browseFunctionButton.Location = new System.Drawing.Point(337, 34);
            this.browseFunctionButton.Name = "browseFunctionButton";
            this.browseFunctionButton.Size = new System.Drawing.Size(28, 28);
            this.browseFunctionButton.TabIndex = 5;
            this.browseFunctionButton.UseVisualStyleBackColor = true;
            this.browseFunctionButton.Visible = false;
            // 
            // compositeNameBox
            // 
            this.compositeNameBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.compositeNameBox.Name = "compositeNameBox";
            this.compositeNameBox.ReadOnly = true;
            // 
            // browseCompositeButton
            // 
            this.browseCompositeButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.browseCompositeButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.browseCompositeButton.Location = new System.Drawing.Point(337, 34);
            this.browseCompositeButton.Name = "browseCompositeButton";
            this.browseCompositeButton.Size = new System.Drawing.Size(28, 28);
            this.browseCompositeButton.TabIndex = 7;
            this.browseCompositeButton.UseVisualStyleBackColor = true;
            this.browseCompositeButton.Visible = false;
            // 
            // entityList
            // 
            this.entityList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.entityNameColumn,
            this.entityTypeColumn});
            this.entityList.FullRowSelect = true;
            this.entityList.HideSelection = false;
            this.entityList.MultiSelect = false;
            this.entityList.Name = "entityList";
            this.entityList.UseCompatibleStateImageBehavior = false;
            this.entityList.View = System.Windows.Forms.View.Details;
            // 
            // entityNameColumn
            // 
            this.entityNameColumn.Text = "Name";
            this.entityNameColumn.Width = 180;
            // 
            // entityTypeColumn
            // 
            this.entityTypeColumn.Text = "Type";
            this.entityTypeColumn.Width = 120;
            // 
            // EntitySearch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(381, 292);
            this.CloseButtonVisible = false;
            // entityListFrame
            this.entityListFrame.Name = "entityListFrame";
            this.entityListFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entityListFrame.TabIndex = 1;
            this.entityListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.entityList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entityList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.entityListFrame.Controls.Add(this.entityList);
            this.Controls.Add(this.entityListFrame);
            this.Controls.Add(this.searchHeaderPanel);
            this.Padding = new System.Windows.Forms.Padding(8);
            this.DockAreas = WeifenLuo.WinFormsUI.Docking.DockAreas.Float | WeifenLuo.WinFormsUI.Docking.DockAreas.DockLeft | WeifenLuo.WinFormsUI.Docking.DockAreas.DockRight | WeifenLuo.WinFormsUI.Docking.DockAreas.DockTop | WeifenLuo.WinFormsUI.Docking.DockAreas.DockBottom;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.Name = "EntitySearch";
            this.ShowHint = WeifenLuo.WinFormsUI.Docking.DockState.DockLeft;
            this.Text = "Search";
            this.searchHeaderPanel.ResumeLayout(false);
            this.searchHeaderPanel.PerformLayout();
            this.modeComboFrame.ResumeLayout(false);
            this.modeComboFrame.PerformLayout();
            this.nameSearchBoxFrame.ResumeLayout(false);
            this.nameSearchBoxFrame.PerformLayout();
            this.functionTypeComboFrame.ResumeLayout(false);
            this.functionTypeComboFrame.PerformLayout();
            this.compositeNameBoxFrame.ResumeLayout(false);
            this.compositeNameBoxFrame.PerformLayout();
            this.entityListFrame.ResumeLayout(false);
            this.entityListFrame.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel searchHeaderPanel;
        private OpenCAGE.Theming.OCComboBox modeCombo;
        private System.Windows.Forms.Label scopeLabel;
        private OpenCAGE.Theming.OCButton scopeSettingsBtn;
        private System.Windows.Forms.TextBox nameSearchBox;
        private OpenCAGE.Theming.OCButton clearSearchBtn;
        private OpenCAGE.Theming.OCComboBox functionTypeCombo;
        private OpenCAGE.Theming.OCButton browseFunctionButton;
        private System.Windows.Forms.TextBox compositeNameBox;
        private OpenCAGE.Theming.OCButton browseCompositeButton;
        private System.Windows.Forms.ListView entityList;
        private System.Windows.Forms.ColumnHeader entityNameColumn;
        private System.Windows.Forms.ColumnHeader entityTypeColumn;
    }
}
