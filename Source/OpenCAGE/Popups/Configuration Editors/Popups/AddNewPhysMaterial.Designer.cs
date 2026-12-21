namespace OpenCAGE.ConfigEditors
{
    partial class AddNewPhysMaterial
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddNewPhysMaterial));
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.button1 = new OpenCAGE.Theming.OCButton();
            this.textBox1Frame.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Name = "textBox1";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(286, 46);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(120, 23);
            this.button1.TabIndex = 1;
            this.button1.Text = "Add";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // AddNewPhysMaterial
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(420, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(420, 81);
            this.Controls.Add(this.button1);
            // textBox1Frame
            this.textBox1Frame.Name = "textBox1Frame";
            this.textBox1Frame.Location = new System.Drawing.Point(12, 46);
            this.textBox1Frame.Size = new System.Drawing.Size(268, 24);
            this.textBox1Frame.TabIndex = 0;
            this.textBox1.Size = new System.Drawing.Size(268, 20);
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1Frame.Controls.Add(this.textBox1);
            this.Controls.Add(this.textBox1Frame);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.Name = "AddNewPhysMaterial";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add New Physical Material";
            this.textBox1Frame.ResumeLayout(false);
            this.textBox1Frame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame textBox1Frame;

        private System.Windows.Forms.TextBox textBox1;
        private OpenCAGE.Theming.OCButton button1;
    }
}
