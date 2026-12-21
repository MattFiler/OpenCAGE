namespace OpenCAGE.ConfigEditors
{
    partial class BlueprintEditorPopup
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
            this.RESOURCES_NEWFrame = new OpenCAGE.Theming.OCInputFrame();
            this.QUANTITY_NEWFrame = new OpenCAGE.Theming.OCInputFrame();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BlueprintEditorPopup));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.RESOURCES_NEW = new OpenCAGE.Theming.OCComboBox();
            this.labelToChange = new System.Windows.Forms.Label();
            this.label40 = new System.Windows.Forms.Label();
            this.btnSave = new OpenCAGE.Theming.OCButton();
            this.openItemDocs = new OpenCAGE.Theming.OCButton();
            this.QUANTITY_NEW = new System.Windows.Forms.NumericUpDown();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.QUANTITY_NEW)).BeginInit();
            this.RESOURCES_NEWFrame.SuspendLayout();
            this.QUANTITY_NEWFrame.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            // QUANTITY_NEWFrame
            this.QUANTITY_NEWFrame.Name = "QUANTITY_NEWFrame";
            this.QUANTITY_NEWFrame.Location = new System.Drawing.Point(230, 41);
            this.QUANTITY_NEWFrame.Size = new System.Drawing.Size(187, 20);
            this.QUANTITY_NEWFrame.TabIndex = 356;
            this.QUANTITY_NEW.Size = new System.Drawing.Size(187, 20);
            this.QUANTITY_NEW.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.QUANTITY_NEWFrame.Controls.Add(this.QUANTITY_NEW);
            this.groupBox1.Controls.Add(this.QUANTITY_NEWFrame);
            // RESOURCES_NEWFrame
            this.RESOURCES_NEWFrame.Name = "RESOURCES_NEWFrame";
            this.RESOURCES_NEWFrame.Location = new System.Drawing.Point(20, 41);
            this.RESOURCES_NEWFrame.Size = new System.Drawing.Size(187, 21);
            this.RESOURCES_NEWFrame.TabIndex = 355;
            this.RESOURCES_NEW.Size = new System.Drawing.Size(187, 21);
            this.RESOURCES_NEWFrame.Controls.Add(this.RESOURCES_NEW);
            this.groupBox1.Controls.Add(this.RESOURCES_NEWFrame);
            this.groupBox1.Controls.Add(this.labelToChange);
            this.groupBox1.Controls.Add(this.label40);
            this.groupBox1.Location = new System.Drawing.Point(12, 48);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(439, 84);
            this.groupBox1.TabIndex = 328;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "New Item Info";
            // 
            // RESOURCES_NEW
            // 
            this.RESOURCES_NEW.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.RESOURCES_NEW.FormattingEnabled = true;
            this.RESOURCES_NEW.Items.AddRange(new object[] {
            "PLACEHOLDER"});
            this.RESOURCES_NEW.Name = "RESOURCES_NEW";
            // 
            // labelToChange
            // 
            this.labelToChange.AutoSize = true;
            this.labelToChange.Location = new System.Drawing.Point(17, 26);
            this.labelToChange.Name = "labelToChange";
            this.labelToChange.Size = new System.Drawing.Size(86, 13);
            this.labelToChange.TabIndex = 237;
            this.labelToChange.Text = "PLACEHOLDER";
            // 
            // label40
            // 
            this.label40.AutoSize = true;
            this.label40.Location = new System.Drawing.Point(227, 26);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(46, 13);
            this.label40.TabIndex = 243;
            this.label40.Text = "Quantity";
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(270, 138);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(181, 30);
            this.btnSave.TabIndex = 326;
            this.btnSave.Text = "Add Item";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // openItemDocs
            // 
            this.openItemDocs.Location = new System.Drawing.Point(12, 147);
            this.openItemDocs.Name = "openItemDocs";
            this.openItemDocs.Size = new System.Drawing.Size(129, 21);
            this.openItemDocs.TabIndex = 329;
            this.openItemDocs.Text = "Item Info";
            this.openItemDocs.UseVisualStyleBackColor = true;
            this.openItemDocs.Click += new System.EventHandler(this.openItemDocs_Click);
            // 
            // QUANTITY_NEW
            // 
            this.QUANTITY_NEW.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.QUANTITY_NEW.Name = "QUANTITY_NEW";
            // 
            // BlueprintEditorPopup
            // 
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(462, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(462, 178);
            this.Controls.Add(this.openItemDocs);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.Name = "BlueprintEditorPopup";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Blueprint Recipe Editor";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.QUANTITY_NEW)).EndInit();
            this.RESOURCES_NEWFrame.ResumeLayout(false);
            this.RESOURCES_NEWFrame.PerformLayout();
            this.QUANTITY_NEWFrame.ResumeLayout(false);
            this.QUANTITY_NEWFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame RESOURCES_NEWFrame;
        private OpenCAGE.Theming.OCInputFrame QUANTITY_NEWFrame;

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label labelToChange;
        private System.Windows.Forms.Label label40;
        private OpenCAGE.Theming.OCButton btnSave;
        private OpenCAGE.Theming.OCComboBox RESOURCES_NEW;
        private OpenCAGE.Theming.OCButton openItemDocs;
        private System.Windows.Forms.NumericUpDown QUANTITY_NEW;
    }
}
