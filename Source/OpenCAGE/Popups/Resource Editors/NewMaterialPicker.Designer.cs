namespace OpenCAGE
{
    partial class NewMaterialPicker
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
            this._familyFrame = new OpenCAGE.Theming.OCInputFrame();
            this._nameFrame = new OpenCAGE.Theming.OCInputFrame();
            this._familyLabel = new System.Windows.Forms.Label();
            this._family = new OpenCAGE.Theming.OCComboBox();
            this._detail = new System.Windows.Forms.Label();
            this._nameLabel = new System.Windows.Forms.Label();
            this._name = new System.Windows.Forms.TextBox();
            this._note = new System.Windows.Forms.Label();
            this._ok = new OpenCAGE.Theming.OCButton();
            this._cancel = new OpenCAGE.Theming.OCButton();
            this._familyFrame.SuspendLayout();
            this._nameFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // _familyLabel
            //
            this._familyLabel.Location = new System.Drawing.Point(12, 48);
            this._familyLabel.Name = "_familyLabel";
            this._familyLabel.Size = new System.Drawing.Size(436, 18);
            this._familyLabel.TabIndex = 0;
            this._familyLabel.Text = "Shader type";
            //
            // _family
            //
            this._family.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._family.Name = "_family";
            this._family.SelectedIndexChanged += new System.EventHandler(this._family_SelectedIndexChanged);
            //
            // _detail
            //
            this._detail.ForeColor = System.Drawing.SystemColors.GrayText;
            this._detail.Location = new System.Drawing.Point(12, 94);
            this._detail.Name = "_detail";
            this._detail.Size = new System.Drawing.Size(436, 48);
            this._detail.TabIndex = 2;
            //
            // _nameLabel
            //
            this._nameLabel.Location = new System.Drawing.Point(12, 148);
            this._nameLabel.Name = "_nameLabel";
            this._nameLabel.Size = new System.Drawing.Size(436, 18);
            this._nameLabel.TabIndex = 3;
            this._nameLabel.Text = "Material name";
            //
            // _name
            //
            this._name.Name = "_name";
            this._name.Text = "new material";
            this._name.TextChanged += new System.EventHandler(this._name_TextChanged);
            //
            // _note
            //
            this._note.ForeColor = System.Drawing.SystemColors.GrayText;
            this._note.Location = new System.Drawing.Point(12, 194);
            this._note.Name = "_note";
            this._note.Size = new System.Drawing.Size(436, 18);
            this._note.TabIndex = 5;
            this._note.Text = "The material starts with no textures. Pick its features and samplers once it opens.";
            //
            // _ok
            //
            this._ok.DialogResult = System.Windows.Forms.DialogResult.OK;
            this._ok.Location = new System.Drawing.Point(292, 220);
            this._ok.Name = "_ok";
            this._ok.Size = new System.Drawing.Size(75, 26);
            this._ok.TabIndex = 6;
            this._ok.Text = "Create";
            //
            // _cancel
            //
            this._cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._cancel.Location = new System.Drawing.Point(373, 220);
            this._cancel.Name = "_cancel";
            this._cancel.Size = new System.Drawing.Size(75, 26);
            this._cancel.TabIndex = 7;
            this._cancel.Text = "Cancel";
            //
            // NewMaterialPicker
            //
            this.AcceptButton = this._ok;
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(460, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._cancel;
            this.ClientSize = new System.Drawing.Size(460, 258);
            this.Controls.Add(this._familyLabel);
            // _familyFrame
            this._familyFrame.Name = "_familyFrame";
            this._familyFrame.Location = new System.Drawing.Point(12, 68);
            this._familyFrame.Size = new System.Drawing.Size(436, 21);
            this._familyFrame.TabIndex = 1;
            this._family.Size = new System.Drawing.Size(436, 21);
            this._familyFrame.Controls.Add(this._family);
            this.Controls.Add(this._familyFrame);
            this.Controls.Add(this._detail);
            this.Controls.Add(this._nameLabel);
            // _nameFrame
            this._nameFrame.Name = "_nameFrame";
            this._nameFrame.Location = new System.Drawing.Point(12, 167);
            this._nameFrame.Size = new System.Drawing.Size(436, 26);
            this._nameFrame.TabIndex = 4;
            this._name.Size = new System.Drawing.Size(436, 23);
            this._name.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._nameFrame.Controls.Add(this._name);
            this.Controls.Add(this._nameFrame);
            this.Controls.Add(this._note);
            this.Controls.Add(this._ok);
            this.Controls.Add(this._cancel);
            this.Controls.Add(this._titleBar);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "NewMaterialPicker";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "New material";
            this._familyFrame.ResumeLayout(false);
            this._familyFrame.PerformLayout();
            this._nameFrame.ResumeLayout(false);
            this._nameFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame _familyFrame;
        private OpenCAGE.Theming.OCInputFrame _nameFrame;

        private System.Windows.Forms.Label _familyLabel;
        private OpenCAGE.Theming.OCComboBox _family;
        private System.Windows.Forms.Label _detail;
        private System.Windows.Forms.Label _nameLabel;
        private System.Windows.Forms.TextBox _name;
        private System.Windows.Forms.Label _note;
        private OpenCAGE.Theming.OCButton _ok;
        private OpenCAGE.Theming.OCButton _cancel;
    }
}
