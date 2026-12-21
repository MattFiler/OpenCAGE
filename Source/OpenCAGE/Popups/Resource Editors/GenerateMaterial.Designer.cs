namespace OpenCAGE
{
    partial class GenerateMaterial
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
            this.familyListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.textureListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.featureListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            this.familyLabel = new System.Windows.Forms.Label();
            this.familyList = new OpenCAGE.Theming.OCComboBox();
            this.nameLabel = new System.Windows.Forms.Label();
            this.nameBox = new OpenCAGE.Popups.UserControls.AssetNameBox();
            this.textureGroup = new System.Windows.Forms.GroupBox();
            this.textureList = new System.Windows.Forms.ListView();
            this.colRole = new System.Windows.Forms.ColumnHeader();
            this.colSampler = new System.Windows.Forms.ColumnHeader();
            this.colFormat = new System.Windows.Forms.ColumnHeader();
            this.colSource = new System.Windows.Forms.ColumnHeader();
            this.featureGroup = new System.Windows.Forms.GroupBox();
            this.featureList = new OpenCAGE.Theming.OCListBox();
            this.summaryLabel = new System.Windows.Forms.Label();
            this.alwaysNewBox = new OpenCAGE.Theming.OCCheckBox();
            this.createBtn = new OpenCAGE.Theming.OCButton();
            this.cancelBtn = new OpenCAGE.Theming.OCButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.textureGroup.SuspendLayout();
            this.featureGroup.SuspendLayout();
            this.familyListFrame.SuspendLayout();
            this.textureListFrame.SuspendLayout();
            this.featureListFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // familyLabel
            //
            this.familyLabel.AutoSize = true;
            this.familyLabel.Location = new System.Drawing.Point(12, 51);
            this.familyLabel.Name = "familyLabel";
            this.familyLabel.Size = new System.Drawing.Size(66, 13);
            this.familyLabel.TabIndex = 0;
            this.familyLabel.Text = "Shader type:";
            //
            // familyList
            //
            this.familyList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.familyList.FormattingEnabled = true;
            this.familyList.Name = "familyList";
            this.toolTip1.SetToolTip(this.familyList, "Skinned meshes are suggested CA_CHARACTER, everything else CA_ENVIRONMENT.");
            this.familyList.SelectedIndexChanged += new System.EventHandler(this.familyList_SelectedIndexChanged);
            //
            // nameLabel
            //
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new System.Drawing.Point(390, 51);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(38, 13);
            this.nameLabel.TabIndex = 2;
            this.nameLabel.Text = "Name:";
            //
            // nameBox
            //
            this.nameBox.Location = new System.Drawing.Point(434, 44);
            this.nameBox.Name = "nameBox";
            this.nameBox.Size = new System.Drawing.Size(354, 44);
            this.nameBox.TabIndex = 3;
            //
            // textureGroup
            //
            // textureListFrame
            this.textureListFrame.Name = "textureListFrame";
            this.textureListFrame.Location = new System.Drawing.Point(12, 22);
            this.textureListFrame.Size = new System.Drawing.Size(528, 216);
            this.textureListFrame.TabIndex = 0;
            this.textureListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.textureList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.textureList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textureListFrame.Controls.Add(this.textureList);
            this.textureGroup.Controls.Add(this.textureListFrame);
            this.textureGroup.Location = new System.Drawing.Point(12, 98);
            this.textureGroup.Name = "textureGroup";
            this.textureGroup.Size = new System.Drawing.Size(552, 250);
            this.textureGroup.TabIndex = 4;
            this.textureGroup.TabStop = false;
            this.textureGroup.Text = "Textures taken from the model";
            //
            // textureList
            //
            this.textureList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colRole,
            this.colSampler,
            this.colFormat,
            this.colSource});
            this.textureList.FullRowSelect = true;
            this.textureList.HideSelection = false;
            this.textureList.MultiSelect = false;
            this.textureList.Name = "textureList";
            this.textureList.UseCompatibleStateImageBehavior = false;
            this.textureList.View = System.Windows.Forms.View.Details;
            //
            // colRole
            //
            this.colRole.Text = "Map";
            this.colRole.Width = 120;
            //
            // colSampler
            //
            this.colSampler.Text = "Sampler";
            this.colSampler.Width = 150;
            //
            // colFormat
            //
            this.colFormat.Text = "Imported as";
            this.colFormat.Width = 110;
            //
            // colSource
            //
            this.colSource.Text = "From";
            this.colSource.Width = 400;
            //
            // featureGroup
            //
            // featureListFrame
            this.featureListFrame.Name = "featureListFrame";
            this.featureListFrame.Location = new System.Drawing.Point(12, 22);
            this.featureListFrame.Size = new System.Drawing.Size(188, 216);
            this.featureListFrame.TabIndex = 0;
            this.featureListFrame.Padding = new System.Windows.Forms.Padding(5);
            this.featureList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.featureList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.featureListFrame.Controls.Add(this.featureList);
            this.featureGroup.Controls.Add(this.featureListFrame);
            this.featureGroup.Location = new System.Drawing.Point(576, 98);
            this.featureGroup.Name = "featureGroup";
            this.featureGroup.Size = new System.Drawing.Size(212, 250);
            this.featureGroup.TabIndex = 5;
            this.featureGroup.TabStop = false;
            this.featureGroup.Text = "Shader features";
            //
            // featureList
            //
            this.featureList.FormattingEnabled = true;
            this.featureList.IntegralHeight = false;
            this.featureList.Name = "featureList";
            this.toolTip1.SetToolTip(this.featureList, "A feature is turned on exactly when its texture is present - that is the rule ever" +
        "y shipped material follows.");
            //
            // summaryLabel
            //
            this.summaryLabel.Location = new System.Drawing.Point(12, 354);
            this.summaryLabel.Name = "summaryLabel";
            this.summaryLabel.Size = new System.Drawing.Size(600, 56);
            this.summaryLabel.TabIndex = 6;
            //
            // alwaysNewBox
            //
            this.alwaysNewBox.AutoSize = true;
            this.alwaysNewBox.Location = new System.Drawing.Point(14, 414);
            this.alwaysNewBox.Name = "alwaysNewBox";
            this.alwaysNewBox.Size = new System.Drawing.Size(200, 17);
            this.alwaysNewBox.TabIndex = 9;
            this.alwaysNewBox.Text = "Always create a new material";
            this.alwaysNewBox.UseVisualStyleBackColor = true;
            this.toolTip1.SetToolTip(this.alwaysNewBox, "Build a material of this model\'s own even when the level already holds an identica" +
        "l one, so the two can be tuned apart later.");
            this.alwaysNewBox.CheckedChanged += new System.EventHandler(this.alwaysNewBox_CheckedChanged);
            //
            // createBtn
            //
            this.createBtn.Location = new System.Drawing.Point(628, 404);
            this.createBtn.Name = "createBtn";
            this.createBtn.Size = new System.Drawing.Size(160, 30);
            this.createBtn.TabIndex = 7;
            this.createBtn.Text = "Create Material";
            this.createBtn.UseVisualStyleBackColor = true;
            this.createBtn.Click += new System.EventHandler(this.createBtn_Click);
            //
            // cancelBtn
            //
            this.cancelBtn.Location = new System.Drawing.Point(628, 372);
            this.cancelBtn.Name = "cancelBtn";
            this.cancelBtn.Size = new System.Drawing.Size(160, 26);
            this.cancelBtn.TabIndex = 8;
            this.cancelBtn.Text = "Cancel";
            this.cancelBtn.UseVisualStyleBackColor = true;
            this.cancelBtn.Click += new System.EventHandler(this.cancelBtn_Click);
            //
            // GenerateMaterial
            //
            this.AcceptButton = this.createBtn;
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(800, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelBtn;
            this.ClientSize = new System.Drawing.Size(800, 446);
            this.Controls.Add(this.cancelBtn);
            this.Controls.Add(this.createBtn);
            this.Controls.Add(this.alwaysNewBox);
            this.Controls.Add(this.summaryLabel);
            this.Controls.Add(this.featureGroup);
            this.Controls.Add(this.textureGroup);
            this.Controls.Add(this.nameBox);
            this.Controls.Add(this.nameLabel);
            // familyListFrame
            this.familyListFrame.Name = "familyListFrame";
            this.familyListFrame.Location = new System.Drawing.Point(90, 46);
            this.familyListFrame.Size = new System.Drawing.Size(280, 25);
            this.familyListFrame.TabIndex = 1;
            this.familyList.Size = new System.Drawing.Size(280, 21);
            this.familyListFrame.Controls.Add(this.familyList);
            this.Controls.Add(this.familyListFrame);
            this.Controls.Add(this.familyLabel);
            this.Controls.Add(this._titleBar);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GenerateMaterial";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Generate Material";
            this.textureGroup.ResumeLayout(false);
            this.featureGroup.ResumeLayout(false);
            this.familyListFrame.ResumeLayout(false);
            this.familyListFrame.PerformLayout();
            this.textureListFrame.ResumeLayout(false);
            this.textureListFrame.PerformLayout();
            this.featureListFrame.ResumeLayout(false);
            this.featureListFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame familyListFrame;
        private OpenCAGE.Theming.OCInputFrame textureListFrame;
        private OpenCAGE.Theming.OCInputFrame featureListFrame;

        private System.Windows.Forms.Label familyLabel;
        private OpenCAGE.Theming.OCComboBox familyList;
        private System.Windows.Forms.Label nameLabel;
        private OpenCAGE.Popups.UserControls.AssetNameBox nameBox;
        private System.Windows.Forms.GroupBox textureGroup;
        private System.Windows.Forms.ListView textureList;
        private System.Windows.Forms.ColumnHeader colRole;
        private System.Windows.Forms.ColumnHeader colSampler;
        private System.Windows.Forms.ColumnHeader colFormat;
        private System.Windows.Forms.ColumnHeader colSource;
        private System.Windows.Forms.GroupBox featureGroup;
        private OpenCAGE.Theming.OCListBox featureList;
        private System.Windows.Forms.Label summaryLabel;
        private OpenCAGE.Theming.OCCheckBox alwaysNewBox;
        private OpenCAGE.Theming.OCButton createBtn;
        private OpenCAGE.Theming.OCButton cancelBtn;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
