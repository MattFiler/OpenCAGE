namespace OpenCAGE.ConfigEditors
{
    partial class RadiosityEditor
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
            this.gRadiosityAlbedoSaturationAmountFrame = new OpenCAGE.Theming.OCInputFrame();
            this.gRadiositySpecularGlossScaleFrame = new OpenCAGE.Theming.OCInputFrame();
            this.gRadiosityMultiBounceScaleFrame = new OpenCAGE.Theming.OCInputFrame();
            this.gRadiosityEmissiveSurfaceScaleFrame = new OpenCAGE.Theming.OCInputFrame();
            this.gRadiosityAlbedoOverbrightAmountFrame = new OpenCAGE.Theming.OCInputFrame();
            this.gRadiosityFirstBounceScaleFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RadiosityEditor));
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.gRadiosityAlbedoSaturationAmount = new System.Windows.Forms.NumericUpDown();
            this.gRadiositySpecularGlossScale = new System.Windows.Forms.NumericUpDown();
            this.gRadiosityMultiBounceScale = new System.Windows.Forms.NumericUpDown();
            this.gRadiosityEmissiveSurfaceScale = new System.Windows.Forms.NumericUpDown();
            this.gRadiosityAlbedoOverbrightAmount = new System.Windows.Forms.NumericUpDown();
            this.gRadiosityFirstBounceScale = new System.Windows.Forms.NumericUpDown();
            this.liveStatus = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gRadiosityAlbedoSaturationAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gRadiositySpecularGlossScale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gRadiosityMultiBounceScale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gRadiosityEmissiveSurfaceScale)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gRadiosityAlbedoOverbrightAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gRadiosityFirstBounceScale)).BeginInit();
            this.gRadiosityAlbedoSaturationAmountFrame.SuspendLayout();
            this.gRadiositySpecularGlossScaleFrame.SuspendLayout();
            this.gRadiosityMultiBounceScaleFrame.SuspendLayout();
            this.gRadiosityEmissiveSurfaceScaleFrame.SuspendLayout();
            this.gRadiosityAlbedoOverbrightAmountFrame.SuspendLayout();
            this.gRadiosityFirstBounceScaleFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 13);
            this.label2.TabIndex = 414;
            this.label2.Text = "Emissive Surface Scale";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 64);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 13);
            this.label3.TabIndex = 416;
            this.label3.Text = "First Bounce Scale";
            // 
            // label35
            // 
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(208, 25);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(99, 13);
            this.label35.TabIndex = 418;
            this.label35.Text = "Multi Bounce Scale";
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(208, 64);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(131, 13);
            this.label34.TabIndex = 420;
            this.label34.Text = "Albedo Overbright Amount";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(16, 105);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(130, 13);
            this.label4.TabIndex = 422;
            this.label4.Text = "Albedo Saturation Amount";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(208, 104);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(108, 13);
            this.label5.TabIndex = 424;
            this.label5.Text = "Specular Gloss Scale";
            // 
            // groupBox2
            // 
            // gRadiosityAlbedoSaturationAmountFrame
            this.gRadiosityAlbedoSaturationAmountFrame.Name = "gRadiosityAlbedoSaturationAmountFrame";
            this.gRadiosityAlbedoSaturationAmountFrame.Location = new System.Drawing.Point(19, 119);
            this.gRadiosityAlbedoSaturationAmountFrame.Size = new System.Drawing.Size(187, 24);
            this.gRadiosityAlbedoSaturationAmountFrame.TabIndex = 440;
            this.gRadiosityAlbedoSaturationAmount.Size = new System.Drawing.Size(187, 20);
            this.gRadiosityAlbedoSaturationAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gRadiosityAlbedoSaturationAmountFrame.Controls.Add(this.gRadiosityAlbedoSaturationAmount);
            this.groupBox2.Controls.Add(this.gRadiosityAlbedoSaturationAmountFrame);
            this.groupBox2.Controls.Add(this.label2);
            // gRadiositySpecularGlossScaleFrame
            this.gRadiositySpecularGlossScaleFrame.Name = "gRadiositySpecularGlossScaleFrame";
            this.gRadiositySpecularGlossScaleFrame.Location = new System.Drawing.Point(211, 119);
            this.gRadiositySpecularGlossScaleFrame.Size = new System.Drawing.Size(187, 24);
            this.gRadiositySpecularGlossScaleFrame.TabIndex = 439;
            this.gRadiositySpecularGlossScale.Size = new System.Drawing.Size(187, 20);
            this.gRadiositySpecularGlossScale.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gRadiositySpecularGlossScaleFrame.Controls.Add(this.gRadiositySpecularGlossScale);
            this.groupBox2.Controls.Add(this.gRadiositySpecularGlossScaleFrame);
            this.groupBox2.Controls.Add(this.label34);
            // gRadiosityMultiBounceScaleFrame
            this.gRadiosityMultiBounceScaleFrame.Name = "gRadiosityMultiBounceScaleFrame";
            this.gRadiosityMultiBounceScaleFrame.Location = new System.Drawing.Point(211, 39);
            this.gRadiosityMultiBounceScaleFrame.Size = new System.Drawing.Size(187, 24);
            this.gRadiosityMultiBounceScaleFrame.TabIndex = 438;
            this.gRadiosityMultiBounceScale.Size = new System.Drawing.Size(187, 20);
            this.gRadiosityMultiBounceScale.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gRadiosityMultiBounceScaleFrame.Controls.Add(this.gRadiosityMultiBounceScale);
            this.groupBox2.Controls.Add(this.gRadiosityMultiBounceScaleFrame);
            // gRadiosityEmissiveSurfaceScaleFrame
            this.gRadiosityEmissiveSurfaceScaleFrame.Name = "gRadiosityEmissiveSurfaceScaleFrame";
            this.gRadiosityEmissiveSurfaceScaleFrame.Location = new System.Drawing.Point(19, 39);
            this.gRadiosityEmissiveSurfaceScaleFrame.Size = new System.Drawing.Size(187, 24);
            this.gRadiosityEmissiveSurfaceScaleFrame.TabIndex = 436;
            this.gRadiosityEmissiveSurfaceScale.Size = new System.Drawing.Size(187, 20);
            this.gRadiosityEmissiveSurfaceScale.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gRadiosityEmissiveSurfaceScaleFrame.Controls.Add(this.gRadiosityEmissiveSurfaceScale);
            this.groupBox2.Controls.Add(this.gRadiosityEmissiveSurfaceScaleFrame);
            // gRadiosityAlbedoOverbrightAmountFrame
            this.gRadiosityAlbedoOverbrightAmountFrame.Name = "gRadiosityAlbedoOverbrightAmountFrame";
            this.gRadiosityAlbedoOverbrightAmountFrame.Location = new System.Drawing.Point(211, 79);
            this.gRadiosityAlbedoOverbrightAmountFrame.Size = new System.Drawing.Size(187, 24);
            this.gRadiosityAlbedoOverbrightAmountFrame.TabIndex = 437;
            this.gRadiosityAlbedoOverbrightAmount.Size = new System.Drawing.Size(187, 20);
            this.gRadiosityAlbedoOverbrightAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gRadiosityAlbedoOverbrightAmountFrame.Controls.Add(this.gRadiosityAlbedoOverbrightAmount);
            this.groupBox2.Controls.Add(this.gRadiosityAlbedoOverbrightAmountFrame);
            this.groupBox2.Controls.Add(this.label35);
            // gRadiosityFirstBounceScaleFrame
            this.gRadiosityFirstBounceScaleFrame.Name = "gRadiosityFirstBounceScaleFrame";
            this.gRadiosityFirstBounceScaleFrame.Location = new System.Drawing.Point(19, 79);
            this.gRadiosityFirstBounceScaleFrame.Size = new System.Drawing.Size(187, 24);
            this.gRadiosityFirstBounceScale.Size = new System.Drawing.Size(187, 20);
            this.gRadiosityFirstBounceScale.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gRadiosityFirstBounceScaleFrame.Controls.Add(this.gRadiosityFirstBounceScale);
            this.groupBox2.Controls.Add(this.gRadiosityFirstBounceScaleFrame);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Location = new System.Drawing.Point(12, 48);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(417, 155);
            this.groupBox2.TabIndex = 431;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Radiosity Lighting Settings";
            // 
            // gRadiosityAlbedoSaturationAmount
            // 
            this.gRadiosityAlbedoSaturationAmount.DecimalPlaces = 6;
            this.gRadiosityAlbedoSaturationAmount.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.gRadiosityAlbedoSaturationAmount.Name = "gRadiosityAlbedoSaturationAmount";
            // 
            // gRadiositySpecularGlossScale
            // 
            this.gRadiositySpecularGlossScale.DecimalPlaces = 6;
            this.gRadiositySpecularGlossScale.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.gRadiositySpecularGlossScale.Name = "gRadiositySpecularGlossScale";
            // 
            // gRadiosityMultiBounceScale
            // 
            this.gRadiosityMultiBounceScale.DecimalPlaces = 6;
            this.gRadiosityMultiBounceScale.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.gRadiosityMultiBounceScale.Name = "gRadiosityMultiBounceScale";
            // 
            // gRadiosityEmissiveSurfaceScale
            // 
            this.gRadiosityEmissiveSurfaceScale.DecimalPlaces = 6;
            this.gRadiosityEmissiveSurfaceScale.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.gRadiosityEmissiveSurfaceScale.Name = "gRadiosityEmissiveSurfaceScale";
            // 
            // gRadiosityAlbedoOverbrightAmount
            // 
            this.gRadiosityAlbedoOverbrightAmount.DecimalPlaces = 6;
            this.gRadiosityAlbedoOverbrightAmount.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.gRadiosityAlbedoOverbrightAmount.Name = "gRadiosityAlbedoOverbrightAmount";
            // 
            // gRadiosityFirstBounceScale
            // 
            this.gRadiosityFirstBounceScale.DecimalPlaces = 6;
            this.gRadiosityFirstBounceScale.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.gRadiosityFirstBounceScale.Name = "gRadiosityFirstBounceScale";
            this.gRadiosityFirstBounceScale.TabIndex = 435;            //
            // liveStatus
            //
            this.liveStatus.Location = new System.Drawing.Point(12, 206);
            this.liveStatus.Name = "liveStatus";
            this.liveStatus.Size = new System.Drawing.Size(417, 26);
            this.liveStatus.TabIndex = 436;
            //
            // RadiosityEditor
            //
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(440, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(440, 236);
            this.Controls.Add(this.liveStatus);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "RadiosityEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Radiosity Editor";
            this.Load += new System.EventHandler(this.RadiosityEditor_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gRadiosityAlbedoSaturationAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gRadiositySpecularGlossScale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gRadiosityMultiBounceScale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gRadiosityEmissiveSurfaceScale)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gRadiosityAlbedoOverbrightAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gRadiosityFirstBounceScale)).EndInit();
            this.gRadiosityAlbedoSaturationAmountFrame.ResumeLayout(false);
            this.gRadiosityAlbedoSaturationAmountFrame.PerformLayout();
            this.gRadiositySpecularGlossScaleFrame.ResumeLayout(false);
            this.gRadiositySpecularGlossScaleFrame.PerformLayout();
            this.gRadiosityMultiBounceScaleFrame.ResumeLayout(false);
            this.gRadiosityMultiBounceScaleFrame.PerformLayout();
            this.gRadiosityEmissiveSurfaceScaleFrame.ResumeLayout(false);
            this.gRadiosityEmissiveSurfaceScaleFrame.PerformLayout();
            this.gRadiosityAlbedoOverbrightAmountFrame.ResumeLayout(false);
            this.gRadiosityAlbedoOverbrightAmountFrame.PerformLayout();
            this.gRadiosityFirstBounceScaleFrame.ResumeLayout(false);
            this.gRadiosityFirstBounceScaleFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame gRadiosityAlbedoSaturationAmountFrame;
        private OpenCAGE.Theming.OCInputFrame gRadiositySpecularGlossScaleFrame;
        private OpenCAGE.Theming.OCInputFrame gRadiosityMultiBounceScaleFrame;
        private OpenCAGE.Theming.OCInputFrame gRadiosityEmissiveSurfaceScaleFrame;
        private OpenCAGE.Theming.OCInputFrame gRadiosityAlbedoOverbrightAmountFrame;
        private OpenCAGE.Theming.OCInputFrame gRadiosityFirstBounceScaleFrame;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.NumericUpDown gRadiosityFirstBounceScale;
        private System.Windows.Forms.NumericUpDown gRadiosityEmissiveSurfaceScale;
        private System.Windows.Forms.NumericUpDown gRadiosityAlbedoOverbrightAmount;
        private System.Windows.Forms.NumericUpDown gRadiosityMultiBounceScale;
        private System.Windows.Forms.NumericUpDown gRadiosityAlbedoSaturationAmount;
        private System.Windows.Forms.NumericUpDown gRadiositySpecularGlossScale;
        private System.Windows.Forms.Label liveStatus;
    }
}
