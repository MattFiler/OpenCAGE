namespace OpenCAGE
{
    partial class AddFolder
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
            this.textBox1Frame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddFolder));
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.create_param = new OpenCAGE.Theming.OCButton();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1Frame.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Name = "textBox1";
            this.textBox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OnKeyDownHandler);
            // 
            // create_param
            // 
            this.create_param.Location = new System.Drawing.Point(594, 72);
            this.create_param.Name = "create_param";
            this.create_param.Size = new System.Drawing.Size(101, 23);
            this.create_param.TabIndex = 8;
            this.create_param.Text = "Create";
            this.create_param.UseVisualStyleBackColor = true;
            this.create_param.Click += new System.EventHandler(this.create_param_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Folder Name";
            // 
            // AddFolder
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(707, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(707, 107);
            // textBox1Frame
            this.textBox1Frame.Name = "textBox1Frame";
            this.textBox1Frame.Location = new System.Drawing.Point(85, 46);
            this.textBox1Frame.Size = new System.Drawing.Size(609, 24);
            this.textBox1Frame.TabIndex = 9;
            this.textBox1.Size = new System.Drawing.Size(609, 20);
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1Frame.Controls.Add(this.textBox1);
            this.Controls.Add(this.textBox1Frame);
            this.Controls.Add(this.create_param);
            this.Controls.Add(this.label1);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "AddFolder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create Folder";
            this.textBox1Frame.ResumeLayout(false);
            this.textBox1Frame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame textBox1Frame;

        private System.Windows.Forms.TextBox textBox1;
        private OpenCAGE.Theming.OCButton create_param;
        private System.Windows.Forms.Label label1;
    }
}
