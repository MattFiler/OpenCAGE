namespace OpenCAGE
{
    partial class GlobalEntitySearcher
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
            this.entityVariantFrame = new OpenCAGE.Theming.OCInputFrame();
            this.entityListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.nameSearchBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.ListViewGroup listViewGroup1 = new System.Windows.Forms.ListViewGroup("Parameters", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup2 = new System.Windows.Forms.ListViewGroup("Functions", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup3 = new System.Windows.Forms.ListViewGroup("Composite Instances", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup4 = new System.Windows.Forms.ListViewGroup("Proxies", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup5 = new System.Windows.Forms.ListViewGroup("Aliases", System.Windows.Forms.HorizontalAlignment.Left);
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GlobalEntitySearcher));
            this.label = new System.Windows.Forms.Label();
            this.jumpToEntity = new OpenCAGE.Theming.OCButton();
            this.entityVariant = new OpenCAGE.Theming.OCComboBox();
            this.searchFunctionTypes = new OpenCAGE.Theming.OCButton();
            this.entityList = new System.Windows.Forms.ListView();
            this.EntityName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.EntityType = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.nameSearchBox = new System.Windows.Forms.TextBox();
            this.entityVariantFrame.SuspendLayout();
            this.entityListFrame.SuspendLayout();
            this.nameSearchBoxFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Location = new System.Drawing.Point(12, 51);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(111, 13);
            this.label.TabIndex = 148;
            this.label.Text = "Find uses of function: ";
            // 
            // jumpToEntity
            // 
            this.jumpToEntity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.jumpToEntity.Location = new System.Drawing.Point(602, 500);
            this.jumpToEntity.Name = "jumpToEntity";
            this.jumpToEntity.Size = new System.Drawing.Size(147, 23);
            this.jumpToEntity.TabIndex = 150;
            this.jumpToEntity.Text = "Jump To Selected";
            this.jumpToEntity.UseVisualStyleBackColor = true;
            this.jumpToEntity.Click += new System.EventHandler(this.jumpToEntity_Click);
            // 
            // entityVariant
            // 
            this.entityVariant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.entityVariant.FormattingEnabled = true;
            this.entityVariant.Name = "entityVariant";
            this.entityVariant.SelectedIndexChanged += new System.EventHandler(this.entityVariant_SelectedIndexChanged);
            // 
            // searchFunctionTypes
            // 
            this.searchFunctionTypes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.searchFunctionTypes.Location = new System.Drawing.Point(621, 47);
            this.searchFunctionTypes.Name = "searchFunctionTypes";
            this.searchFunctionTypes.Size = new System.Drawing.Size(128, 23);
            this.searchFunctionTypes.TabIndex = 153;
            this.searchFunctionTypes.Text = "Search Types";
            this.searchFunctionTypes.UseVisualStyleBackColor = true;
            this.searchFunctionTypes.Click += new System.EventHandler(this.searchFunctionTypes_Click);
            // 
            // entityList
            // 
            this.entityList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.EntityName,
            this.EntityType});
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
            this.entityList.MultiSelect = false;
            this.entityList.Name = "entityList";
            this.entityList.UseCompatibleStateImageBehavior = false;
            this.entityList.View = System.Windows.Forms.View.Details;
            // 
            // EntityName
            // 
            this.EntityName.Text = "Name";
            this.EntityName.Width = 279;
            // 
            // EntityType
            // 
            this.EntityType.Text = "Type";
            this.EntityType.Width = 163;
            // 
            // nameSearchBox
            // 
            this.nameSearchBox.Name = "nameSearchBox";
            this.nameSearchBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CreateEntityOnEnterKey);
            // 
            // GlobalEntitySearcher
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(761, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(761, 535);
            // nameSearchBoxFrame
            this.nameSearchBoxFrame.Name = "nameSearchBoxFrame";
            this.nameSearchBoxFrame.Location = new System.Drawing.Point(15, 48);
            this.nameSearchBoxFrame.Size = new System.Drawing.Size(600, 20);
            this.nameSearchBoxFrame.TabIndex = 178;
            this.nameSearchBox.Size = new System.Drawing.Size(600, 20);
            this.nameSearchBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.nameSearchBoxFrame.Controls.Add(this.nameSearchBox);
            this.Controls.Add(this.nameSearchBoxFrame);
            // entityListFrame
            this.entityListFrame.Name = "entityListFrame";
            this.entityListFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.entityListFrame.Location = new System.Drawing.Point(15, 76);
            this.entityListFrame.Size = new System.Drawing.Size(734, 418);
            this.entityListFrame.TabIndex = 177;
            this.entityListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.entityList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entityList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.entityListFrame.Controls.Add(this.entityList);
            this.Controls.Add(this.entityListFrame);
            this.Controls.Add(this.searchFunctionTypes);
            // entityVariantFrame
            this.entityVariantFrame.Name = "entityVariantFrame";
            this.entityVariantFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.entityVariantFrame.Location = new System.Drawing.Point(129, 48);
            this.entityVariantFrame.Size = new System.Drawing.Size(486, 21);
            this.entityVariantFrame.TabIndex = 151;
            this.entityVariant.Size = new System.Drawing.Size(486, 21);
            this.entityVariantFrame.Controls.Add(this.entityVariant);
            this.Controls.Add(this.entityVariantFrame);
            this.Controls.Add(this.jumpToEntity);
            this.Controls.Add(this.label);
            this.Controls.Add(this._titleBar);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.Name = "GlobalEntitySearcher";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Function Uses";
            this.Load += new System.EventHandler(this.GlobalEntitySearcher_Load);
            this.entityVariantFrame.ResumeLayout(false);
            this.entityVariantFrame.PerformLayout();
            this.entityListFrame.ResumeLayout(false);
            this.entityListFrame.PerformLayout();
            this.nameSearchBoxFrame.ResumeLayout(false);
            this.nameSearchBoxFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame entityVariantFrame;
        private OpenCAGE.Theming.OCInputFrame entityListFrame;
        private OpenCAGE.Theming.OCInputFrame nameSearchBoxFrame;
        private System.Windows.Forms.Label label;
        private OpenCAGE.Theming.OCButton jumpToEntity;
        private OpenCAGE.Theming.OCComboBox entityVariant;
        private OpenCAGE.Theming.OCButton searchFunctionTypes;
        private System.Windows.Forms.ListView entityList;
        private System.Windows.Forms.ColumnHeader EntityName;
        private System.Windows.Forms.ColumnHeader EntityType;
        private System.Windows.Forms.TextBox nameSearchBox;
    }
}
