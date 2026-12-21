namespace OpenCAGE.ConfigEditors
{
    partial class GraphicsEditorPopup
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
            this.textBox2Frame = new OpenCAGE.Theming.OCInputFrame();
            this.textBox3Frame = new OpenCAGE.Theming.OCInputFrame();
            this.textBox1Frame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GraphicsEditorPopup));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.TitleTwo = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.TitleThree = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.TitleOne = new System.Windows.Forms.Label();
            this.btnSave = new OpenCAGE.Theming.OCButton();
            this.groupBox1.SuspendLayout();
            this.textBox2Frame.SuspendLayout();
            this.textBox3Frame.SuspendLayout();
            this.textBox1Frame.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            // textBox2Frame
            this.textBox2Frame.Name = "textBox2Frame";
            this.textBox2Frame.Location = new System.Drawing.Point(14, 83);
            this.textBox2Frame.Size = new System.Drawing.Size(187, 24);
            this.textBox2Frame.TabIndex = 250;
            this.textBox2.Size = new System.Drawing.Size(187, 20);
            this.textBox2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox2Frame.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.textBox2Frame);
            this.groupBox1.Controls.Add(this.TitleTwo);
            // textBox3Frame
            this.textBox3Frame.Name = "textBox3Frame";
            this.textBox3Frame.Location = new System.Drawing.Point(230, 83);
            this.textBox3Frame.Size = new System.Drawing.Size(187, 24);
            this.textBox3Frame.TabIndex = 248;
            this.textBox3.Size = new System.Drawing.Size(187, 20);
            this.textBox3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox3Frame.Controls.Add(this.textBox3);
            this.groupBox1.Controls.Add(this.textBox3Frame);
            this.groupBox1.Controls.Add(this.TitleThree);
            // textBox1Frame
            this.textBox1Frame.Name = "textBox1Frame";
            this.textBox1Frame.Location = new System.Drawing.Point(14, 40);
            this.textBox1Frame.Size = new System.Drawing.Size(403, 24);
            this.textBox1Frame.TabIndex = 246;
            this.textBox1.Size = new System.Drawing.Size(403, 20);
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1Frame.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.textBox1Frame);
            this.groupBox1.Controls.Add(this.TitleOne);
            this.groupBox1.Location = new System.Drawing.Point(12, 48);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(439, 120);
            this.groupBox1.TabIndex = 332;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "New Item Info";
            // 
            // textBox2
            // 
            this.textBox2.Name = "textBox2";
            // 
            // TitleTwo
            // 
            this.TitleTwo.AutoSize = true;
            this.TitleTwo.Location = new System.Drawing.Point(11, 69);
            this.TitleTwo.Name = "TitleTwo";
            this.TitleTwo.Size = new System.Drawing.Size(128, 13);
            this.TitleTwo.TabIndex = 249;
            this.TitleTwo.Text = "PLACEHOLDER TITLE 2";
            // 
            // textBox3
            // 
            this.textBox3.Name = "textBox3";
            // 
            // TitleThree
            // 
            this.TitleThree.AutoSize = true;
            this.TitleThree.Location = new System.Drawing.Point(227, 69);
            this.TitleThree.Name = "TitleThree";
            this.TitleThree.Size = new System.Drawing.Size(128, 13);
            this.TitleThree.TabIndex = 247;
            this.TitleThree.Text = "PLACEHOLDER TITLE 3";
            // 
            // textBox1
            // 
            this.textBox1.Name = "textBox1";
            // 
            // TitleOne
            // 
            this.TitleOne.AutoSize = true;
            this.TitleOne.Location = new System.Drawing.Point(11, 26);
            this.TitleOne.Name = "TitleOne";
            this.TitleOne.Size = new System.Drawing.Size(128, 13);
            this.TitleOne.TabIndex = 245;
            this.TitleOne.Text = "PLACEHOLDER TITLE 1";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(270, 174);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(181, 30);
            this.btnSave.TabIndex = 330;
            this.btnSave.Text = "Add Item";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // GraphicsEditorPopup
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(464, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(464, 216);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "GraphicsEditorPopup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Graphics Setting Editor";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.textBox2Frame.ResumeLayout(false);
            this.textBox2Frame.PerformLayout();
            this.textBox3Frame.ResumeLayout(false);
            this.textBox3Frame.PerformLayout();
            this.textBox1Frame.ResumeLayout(false);
            this.textBox1Frame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame textBox2Frame;
        private OpenCAGE.Theming.OCInputFrame textBox3Frame;
        private OpenCAGE.Theming.OCInputFrame textBox1Frame;
        private System.Windows.Forms.GroupBox groupBox1;
        private OpenCAGE.Theming.OCButton btnSave;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label TitleOne;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label TitleTwo;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label TitleThree;
    }
}
