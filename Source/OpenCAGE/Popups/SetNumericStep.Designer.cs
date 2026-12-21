namespace OpenCAGE.Popups
{
    partial class SetNumericStep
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
            this.posStepFrame = new OpenCAGE.Theming.OCInputFrame();
            this.rotStepFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SetNumericStep));
            this.posStep = new System.Windows.Forms.NumericUpDown();
            this.rotStep = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.posStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.rotStep)).BeginInit();
            this.posStepFrame.SuspendLayout();
            this.rotStepFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // posStep
            // 
            this.posStep.DecimalPlaces = 6;
            this.posStep.Name = "posStep";
            this.posStep.ValueChanged += new System.EventHandler(this.posStep_ValueChanged);
            // 
            // rotStep
            // 
            this.rotStep.DecimalPlaces = 6;
            this.rotStep.Name = "rotStep";
            this.rotStep.ValueChanged += new System.EventHandler(this.rotStep_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(14, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Numeric Step (Position): ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Numeric Step (Rotation): ";
            // 
            // SetNumericStep
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(277, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(277, 106);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            // rotStepFrame
            this.rotStepFrame.Name = "rotStepFrame";
            this.rotStepFrame.Location = new System.Drawing.Point(143, 72);
            this.rotStepFrame.Size = new System.Drawing.Size(120, 24);
            this.rotStepFrame.TabIndex = 1;
            this.rotStep.Size = new System.Drawing.Size(120, 20);
            this.rotStep.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.rotStepFrame.Controls.Add(this.rotStep);
            this.Controls.Add(this.rotStepFrame);
            // posStepFrame
            this.posStepFrame.Name = "posStepFrame";
            this.posStepFrame.Location = new System.Drawing.Point(143, 46);
            this.posStepFrame.Size = new System.Drawing.Size(120, 24);
            this.posStepFrame.TabIndex = 0;
            this.posStep.Size = new System.Drawing.Size(120, 20);
            this.posStep.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.posStepFrame.Controls.Add(this.posStep);
            this.Controls.Add(this.posStepFrame);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "SetNumericStep";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Set Numeric Step";
            ((System.ComponentModel.ISupportInitialize)(this.posStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.rotStep)).EndInit();
            this.posStepFrame.ResumeLayout(false);
            this.posStepFrame.PerformLayout();
            this.rotStepFrame.ResumeLayout(false);
            this.rotStepFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame posStepFrame;
        private OpenCAGE.Theming.OCInputFrame rotStepFrame;

        private System.Windows.Forms.NumericUpDown posStep;
        private System.Windows.Forms.NumericUpDown rotStep;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}
