namespace OpenCAGE.Popups
{
    partial class GalaxyEditor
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
            this.numericUpDown1Frame = new OpenCAGE.Theming.OCInputFrame();
            this.textBoxNameFrame = new OpenCAGE.Theming.OCInputFrame();
            this.gridEntriesFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GalaxyEditor));
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.labelName = new System.Windows.Forms.Label();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.gridEntries = new System.Windows.Forms.DataGridView();
            this.btnAddEntry = new OpenCAGE.Theming.OCButton();
            this.btnRemoveEntry = new OpenCAGE.Theming.OCButton();
            this.btnSave = new OpenCAGE.Theming.OCButton();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridEntries)).BeginInit();
            this.numericUpDown1Frame.SuspendLayout();
            this.textBoxNameFrame.SuspendLayout();
            this.gridEntriesFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Maximum = new decimal(new int[] {
            16384,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(89, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Number of Stars: ";
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Location = new System.Drawing.Point(12, 45);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(38, 13);
            this.labelName.TabIndex = 0;
            this.labelName.Text = "Name:";
            // 
            // textBoxName
            // 
            this.textBoxName.Name = "textBoxName";
            // 
            // gridEntries
            // 
            this.gridEntries.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridEntries.Name = "gridEntries";
            // 
            // btnAddEntry
            // 
            this.btnAddEntry.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAddEntry.Location = new System.Drawing.Point(12, 399);
            this.btnAddEntry.Name = "btnAddEntry";
            this.btnAddEntry.Size = new System.Drawing.Size(75, 23);
            this.btnAddEntry.TabIndex = 5;
            this.btnAddEntry.Text = "Add Entry";
            this.btnAddEntry.UseVisualStyleBackColor = true;
            this.btnAddEntry.Click += new System.EventHandler(this.btnAddEntry_Click);
            // 
            // btnRemoveEntry
            // 
            this.btnRemoveEntry.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRemoveEntry.Location = new System.Drawing.Point(93, 399);
            this.btnRemoveEntry.Name = "btnRemoveEntry";
            this.btnRemoveEntry.Size = new System.Drawing.Size(85, 23);
            this.btnRemoveEntry.TabIndex = 6;
            this.btnRemoveEntry.Text = "Remove Entry";
            this.btnRemoveEntry.UseVisualStyleBackColor = true;
            this.btnRemoveEntry.Click += new System.EventHandler(this.btnRemoveEntry_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(523, 399);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(125, 23);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Generate Galaxy";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // GalaxyEditor
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(660, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(660, 434);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnRemoveEntry);
            this.Controls.Add(this.btnAddEntry);
            // gridEntriesFrame
            this.gridEntriesFrame.Name = "gridEntriesFrame";
            this.gridEntriesFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridEntriesFrame.Location = new System.Drawing.Point(12, 97);
            this.gridEntriesFrame.Size = new System.Drawing.Size(636, 296);
            this.gridEntriesFrame.TabIndex = 4;
            this.gridEntriesFrame.Padding = new System.Windows.Forms.Padding(5);
            this.gridEntries.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridEntries.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.gridEntriesFrame.Controls.Add(this.gridEntries);
            this.Controls.Add(this.gridEntriesFrame);
            this.Controls.Add(this.label1);
            // numericUpDown1Frame
            this.numericUpDown1Frame.Name = "numericUpDown1Frame";
            this.numericUpDown1Frame.Location = new System.Drawing.Point(107, 69);
            this.numericUpDown1Frame.Size = new System.Drawing.Size(120, 24);
            this.numericUpDown1Frame.TabIndex = 2;
            this.numericUpDown1.Size = new System.Drawing.Size(120, 20);
            this.numericUpDown1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.numericUpDown1Frame.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.numericUpDown1Frame);
            // textBoxNameFrame
            this.textBoxNameFrame.Name = "textBoxNameFrame";
            this.textBoxNameFrame.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxNameFrame.Location = new System.Drawing.Point(56, 40);
            this.textBoxNameFrame.Size = new System.Drawing.Size(592, 24);
            this.textBoxNameFrame.TabIndex = 1;
            this.textBoxName.Size = new System.Drawing.Size(592, 20);
            this.textBoxName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBoxNameFrame.Controls.Add(this.textBoxName);
            this.Controls.Add(this.textBoxNameFrame);
            this.Controls.Add(this.labelName);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.HelpButton = true;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(340, 280);
            this.Name = "GalaxyEditor";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Galaxy Editor";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridEntries)).EndInit();
            this.numericUpDown1Frame.ResumeLayout(false);
            this.numericUpDown1Frame.PerformLayout();
            this.textBoxNameFrame.ResumeLayout(false);
            this.textBoxNameFrame.PerformLayout();
            this.gridEntriesFrame.ResumeLayout(false);
            this.gridEntriesFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame numericUpDown1Frame;
        private OpenCAGE.Theming.OCInputFrame textBoxNameFrame;
        private OpenCAGE.Theming.OCInputFrame gridEntriesFrame;

        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gridEntries;
        private OpenCAGE.Theming.OCButton btnAddEntry;
        private OpenCAGE.Theming.OCButton btnRemoveEntry;
        private OpenCAGE.Theming.OCButton btnSave;
    }
}
