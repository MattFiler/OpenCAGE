namespace OpenCAGE
{
    partial class AddComposite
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
            this.textInputFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddComposite));
            this.textInput = new System.Windows.Forms.TextBox();
            this.submitBtn = new OpenCAGE.Theming.OCButton();
            this.label1 = new System.Windows.Forms.Label();
            this.textInputFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // textInput
            // 
            this.textInput.Name = "textInput";
            this.textInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OnKeyDownHandler);
            // 
            // submitBtn
            // 
            this.submitBtn.Location = new System.Drawing.Point(593, 72);
            this.submitBtn.Name = "submitBtn";
            this.submitBtn.Size = new System.Drawing.Size(101, 23);
            this.submitBtn.TabIndex = 4;
            this.submitBtn.Text = "Create";
            this.submitBtn.UseVisualStyleBackColor = true;
            this.submitBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Composite Name";
            // 
            // AddComposite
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
            // textInputFrame
            this.textInputFrame.Name = "textInputFrame";
            this.textInputFrame.Location = new System.Drawing.Point(104, 46);
            this.textInputFrame.Size = new System.Drawing.Size(589, 24);
            this.textInputFrame.TabIndex = 6;
            this.textInput.Size = new System.Drawing.Size(589, 20);
            this.textInput.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textInputFrame.Controls.Add(this.textInput);
            this.Controls.Add(this.textInputFrame);
            this.Controls.Add(this.submitBtn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "AddComposite";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Create New Composite In Folder";
            this.textInputFrame.ResumeLayout(false);
            this.textInputFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame textInputFrame;
        private OpenCAGE.Theming.OCButton submitBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textInput;
    }
}
