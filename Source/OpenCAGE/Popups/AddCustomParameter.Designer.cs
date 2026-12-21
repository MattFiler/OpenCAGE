namespace OpenCAGE
{
    partial class AddCustomParameter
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
            this.param_datatypeFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddCustomParameter));
            this.param_name = new System.Windows.Forms.ComboBox();
            this.create_param = new OpenCAGE.Theming.OCButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.param_datatype = new OpenCAGE.Theming.OCComboBox();
            this.param_datatypeFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // param_name
            // 
            this.param_name.Location = new System.Drawing.Point(86, 48);
            this.param_name.Name = "param_name";
            this.param_name.Size = new System.Drawing.Size(641, 21);
            this.param_name.TabIndex = 5;
            this.param_name.SelectedIndexChanged += new System.EventHandler(this.param_name_SelectedIndexChanged);
            this.param_name.TextChanged += new System.EventHandler(this.param_name_TextChanged);
            // 
            // create_param
            // 
            this.create_param.Location = new System.Drawing.Point(626, 102);
            this.create_param.Name = "create_param";
            this.create_param.Size = new System.Drawing.Size(101, 23);
            this.create_param.TabIndex = 4;
            this.create_param.Text = "Create";
            this.create_param.UseVisualStyleBackColor = true;
            this.create_param.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(23, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Data Type";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Param Name";
            // 
            // param_datatype
            // 
            this.param_datatype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.param_datatype.FormattingEnabled = true;
            this.param_datatype.Items.AddRange(new object[] {
            "STRING",
            "FLOAT",
            "INTEGER",
            "BOOL",
            "VECTOR",
            "TRANSFORM",
            "ENUM",
            "SPLINE",
            "RESOURCE"});
            this.param_datatype.Name = "param_datatype";
            // 
            // AddCustomParameter
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(737, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(737, 135);
            this.Controls.Add(this.param_name);
            this.Controls.Add(this.create_param);
            this.Controls.Add(this.label2);
            // param_datatypeFrame
            this.param_datatypeFrame.Name = "param_datatypeFrame";
            this.param_datatypeFrame.Location = new System.Drawing.Point(86, 73);
            this.param_datatypeFrame.Size = new System.Drawing.Size(641, 25);
            this.param_datatypeFrame.TabIndex = 0;
            this.param_datatype.Size = new System.Drawing.Size(641, 21);
            this.param_datatypeFrame.Controls.Add(this.param_datatype);
            this.Controls.Add(this.param_datatypeFrame);
            this.Controls.Add(this.label1);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "AddCustomParameter";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "New Parameter";
            this.param_datatypeFrame.ResumeLayout(false);
            this.param_datatypeFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame param_datatypeFrame;
        private OpenCAGE.Theming.OCButton create_param;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private OpenCAGE.Theming.OCComboBox param_datatype;
        private System.Windows.Forms.ComboBox param_name;
    }
}
