namespace OpenCAGE
{
    partial class TextureStreamingWindow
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
            this._edgeFrame = new OpenCAGE.Theming.OCInputFrame();
            this._summary = new System.Windows.Forms.Label();
            this.keepLabel = new System.Windows.Forms.Label();
            this._edge = new OpenCAGE.Theming.OCComboBox();
            this.pxLabel = new System.Windows.Forms.Label();
            this._keepCost = new System.Windows.Forms.Label();
            this._keep = new OpenCAGE.Theming.OCButton();
            this._merge = new OpenCAGE.Theming.OCButton();
            this.closeBtn = new OpenCAGE.Theming.OCButton();
            this._edgeFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // _summary
            //
            this._summary.Location = new System.Drawing.Point(12, 48);
            this._summary.Name = "_summary";
            this._summary.Size = new System.Drawing.Size(536, 170);
            this._summary.TabIndex = 0;
            //
            // keepLabel
            //
            this.keepLabel.AutoSize = true;
            this.keepLabel.Location = new System.Drawing.Point(12, 232);
            this.keepLabel.Name = "keepLabel";
            this.keepLabel.Size = new System.Drawing.Size(108, 15);
            this.keepLabel.TabIndex = 1;
            this.keepLabel.Text = "Keep textures up to";
            //
            // _edge
            //
            this._edge.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._edge.Name = "_edge";
            //
            // pxLabel
            //
            this.pxLabel.AutoSize = true;
            this.pxLabel.Location = new System.Drawing.Point(206, 232);
            this.pxLabel.Name = "pxLabel";
            this.pxLabel.Size = new System.Drawing.Size(58, 15);
            this.pxLabel.TabIndex = 3;
            this.pxLabel.Text = "px loaded";
            //
            // _keepCost
            //
            this._keepCost.Location = new System.Drawing.Point(12, 256);
            this._keepCost.Name = "_keepCost";
            this._keepCost.Size = new System.Drawing.Size(400, 34);
            this._keepCost.TabIndex = 4;
            //
            // _keep
            //
            this._keep.Location = new System.Drawing.Point(428, 227);
            this._keep.Name = "_keep";
            this._keep.Size = new System.Drawing.Size(120, 24);
            this._keep.TabIndex = 5;
            this._keep.Text = "Keep Loaded";
            this._keep.UseVisualStyleBackColor = true;
            this._keep.Click += new System.EventHandler(this.Keep_Click);
            //
            // _merge
            //
            this._merge.Location = new System.Drawing.Point(12, 298);
            this._merge.Name = "_merge";
            this._merge.Size = new System.Drawing.Size(536, 24);
            this._merge.TabIndex = 6;
            this._merge.UseVisualStyleBackColor = true;
            this._merge.Click += new System.EventHandler(this.Merge_Click);
            //
            // closeBtn
            //
            this.closeBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.closeBtn.Location = new System.Drawing.Point(473, 332);
            this.closeBtn.Name = "closeBtn";
            this.closeBtn.Size = new System.Drawing.Size(75, 23);
            this.closeBtn.TabIndex = 7;
            this.closeBtn.Text = "Close";
            this.closeBtn.UseVisualStyleBackColor = true;
            //
            // TextureStreamingWindow
            //
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(560, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.closeBtn;
            this.ClientSize = new System.Drawing.Size(560, 366);
            this.Controls.Add(this._summary);
            this.Controls.Add(this.keepLabel);
            // _edgeFrame
            this._edgeFrame.Name = "_edgeFrame";
            this._edgeFrame.Location = new System.Drawing.Point(130, 226);
            this._edgeFrame.Size = new System.Drawing.Size(70, 25);
            this._edgeFrame.TabIndex = 2;
            this._edge.Size = new System.Drawing.Size(70, 21);
            this._edgeFrame.Controls.Add(this._edge);
            this.Controls.Add(this._edgeFrame);
            this.Controls.Add(this.pxLabel);
            this.Controls.Add(this._keepCost);
            this.Controls.Add(this._keep);
            this.Controls.Add(this._merge);
            this.Controls.Add(this.closeBtn);
            this.Controls.Add(this._titleBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TextureStreamingWindow";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Texture Streaming";
            this.Shown += new System.EventHandler(this.TextureStreamingWindow_Shown);
            this._edgeFrame.ResumeLayout(false);
            this._edgeFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame _edgeFrame;

        private System.Windows.Forms.Label _summary;
        private System.Windows.Forms.Label keepLabel;
        private OpenCAGE.Theming.OCComboBox _edge;
        private System.Windows.Forms.Label pxLabel;
        private System.Windows.Forms.Label _keepCost;
        private OpenCAGE.Theming.OCButton _keep;
        private OpenCAGE.Theming.OCButton _merge;
        private OpenCAGE.Theming.OCButton closeBtn;
    }
}
