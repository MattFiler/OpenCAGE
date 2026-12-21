namespace OpenCAGE
{
    partial class AddEntity_Variable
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
            this.variableNameFrame = new OpenCAGE.Theming.OCInputFrame();
            this.variableTypeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.variableEnumTypeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.variableEnumStringTypeFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddEntity_Variable));
            this.createVariable = new OpenCAGE.Theming.OCButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.variableName = new System.Windows.Forms.TextBox();
            this.variableType = new OpenCAGE.Theming.OCComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.variableEnumType = new OpenCAGE.Theming.OCComboBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.variableEnumStringType = new OpenCAGE.Theming.OCComboBox();
            this.variableNameFrame.SuspendLayout();
            this.variableTypeFrame.SuspendLayout();
            this.variableEnumTypeFrame.SuspendLayout();
            this.variableEnumStringTypeFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // createVariable
            // 
            this.createVariable.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.createVariable.Location = new System.Drawing.Point(619, 132);
            this.createVariable.Name = "createVariable";
            this.createVariable.Size = new System.Drawing.Size(101, 23);
            this.createVariable.TabIndex = 5;
            this.createVariable.Text = "Create";
            this.createVariable.UseVisualStyleBackColor = true;
            this.createVariable.Click += new System.EventHandler(this.createEntity);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 77);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Type";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Name";
            // 
            // variableName
            // 
            this.variableName.Name = "variableName";
            this.variableName.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OnKeyDownHandler);
            // 
            // variableType
            // 
            this.variableType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.variableType.FormattingEnabled = true;
            this.variableType.Name = "variableType";
            this.variableType.SelectedIndexChanged += new System.EventHandler(this.entityVariant_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 185;
            this.label3.Text = "Enum";
            // 
            // variableEnumType
            // 
            this.variableEnumType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.variableEnumType.FormattingEnabled = true;
            this.variableEnumType.Items.AddRange(new object[] {
            "IN",
            "OUT"});
            this.variableEnumType.Name = "variableEnumType";
            this.toolTip1.SetToolTip(this.variableEnumType, "If creating an input/output enum type, you\'ll also need to select the type of enu" +
        "m.");
            this.variableEnumType.SelectedIndexChanged += new System.EventHandler(this.variableEnumType_SelectedIndexChanged);
            // 
            // variableEnumStringType
            // 
            this.variableEnumStringType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.variableEnumStringType.FormattingEnabled = true;
            this.variableEnumStringType.Items.AddRange(new object[] {
            "IN",
            "OUT"});
            this.variableEnumStringType.Name = "variableEnumStringType";
            this.toolTip1.SetToolTip(this.variableEnumStringType, "If creating an input/output enum string type, you\'ll also need to select the type" +
        ".");
            this.variableEnumStringType.SelectedIndexChanged += new System.EventHandler(this.variableEnumStringType_SelectedIndexChanged);
            // 
            // AddEntity_Variable
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(733, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(733, 167);
            // variableEnumStringTypeFrame
            this.variableEnumStringTypeFrame.Name = "variableEnumStringTypeFrame";
            this.variableEnumStringTypeFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.variableEnumStringTypeFrame.Location = new System.Drawing.Point(55, 101);
            this.variableEnumStringTypeFrame.Size = new System.Drawing.Size(665, 21);
            this.variableEnumStringTypeFrame.TabIndex = 186;
            this.variableEnumStringType.Size = new System.Drawing.Size(665, 21);
            this.variableEnumStringTypeFrame.Controls.Add(this.variableEnumStringType);
            this.Controls.Add(this.variableEnumStringTypeFrame);
            this.Controls.Add(this.label3);
            // variableEnumTypeFrame
            this.variableEnumTypeFrame.Name = "variableEnumTypeFrame";
            this.variableEnumTypeFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.variableEnumTypeFrame.Location = new System.Drawing.Point(55, 101);
            this.variableEnumTypeFrame.Size = new System.Drawing.Size(665, 21);
            this.variableEnumTypeFrame.TabIndex = 3;
            this.variableEnumType.Size = new System.Drawing.Size(665, 21);
            this.variableEnumTypeFrame.Controls.Add(this.variableEnumType);
            this.Controls.Add(this.variableEnumTypeFrame);
            this.Controls.Add(this.createVariable);
            // variableNameFrame
            this.variableNameFrame.Name = "variableNameFrame";
            this.variableNameFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.variableNameFrame.Location = new System.Drawing.Point(55, 46);
            this.variableNameFrame.Size = new System.Drawing.Size(665, 24);
            this.variableNameFrame.TabIndex = 1;
            this.variableName.Size = new System.Drawing.Size(665, 20);
            this.variableName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.variableNameFrame.Controls.Add(this.variableName);
            this.Controls.Add(this.variableNameFrame);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            // variableTypeFrame
            this.variableTypeFrame.Name = "variableTypeFrame";
            this.variableTypeFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.variableTypeFrame.Location = new System.Drawing.Point(55, 72);
            this.variableTypeFrame.Size = new System.Drawing.Size(665, 25);
            this.variableTypeFrame.TabIndex = 2;
            this.variableType.Size = new System.Drawing.Size(665, 21);
            this.variableTypeFrame.Controls.Add(this.variableType);
            this.Controls.Add(this.variableTypeFrame);
            this.Controls.Add(this._titleBar);
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(1000, 175);
            this.MinimumSize = new System.Drawing.Size(400, 146);
            this.Name = "AddEntity_Variable";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create Composite Parameter";
            this.variableNameFrame.ResumeLayout(false);
            this.variableNameFrame.PerformLayout();
            this.variableTypeFrame.ResumeLayout(false);
            this.variableTypeFrame.PerformLayout();
            this.variableEnumTypeFrame.ResumeLayout(false);
            this.variableEnumTypeFrame.PerformLayout();
            this.variableEnumStringTypeFrame.ResumeLayout(false);
            this.variableEnumStringTypeFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame variableNameFrame;
        private OpenCAGE.Theming.OCInputFrame variableTypeFrame;
        private OpenCAGE.Theming.OCInputFrame variableEnumTypeFrame;
        private OpenCAGE.Theming.OCInputFrame variableEnumStringTypeFrame;
        private OpenCAGE.Theming.OCComboBox variableType;
        private OpenCAGE.Theming.OCButton createVariable;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox variableName;
        private System.Windows.Forms.Label label3;
        private OpenCAGE.Theming.OCComboBox variableEnumType;
        private System.Windows.Forms.ToolTip toolTip1;
        private OpenCAGE.Theming.OCComboBox variableEnumStringType;
    }
}
