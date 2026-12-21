namespace OpenCAGE
{
    partial class PhysicsImportSettings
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
            this._systemNameFrame = new OpenCAGE.Theming.OCInputFrame();
            this._bodyNameFrame = new OpenCAGE.Theming.OCInputFrame();
            this._massFrame = new OpenCAGE.Theming.OCInputFrame();
            this._frictionFrame = new OpenCAGE.Theming.OCInputFrame();
            this._restitutionFrame = new OpenCAGE.Theming.OCInputFrame();
            this._grid = new System.Windows.Forms.TableLayoutPanel();
            this._systemNameLabel = new System.Windows.Forms.Label();
            this._systemName = new System.Windows.Forms.TextBox();
            this._bodyNameLabel = new System.Windows.Forms.Label();
            this._bodyName = new System.Windows.Forms.TextBox();
            this._massLabel = new System.Windows.Forms.Label();
            this._mass = new System.Windows.Forms.NumericUpDown();
            this._frictionLabel = new System.Windows.Forms.Label();
            this._friction = new System.Windows.Forms.NumericUpDown();
            this._restitutionLabel = new System.Windows.Forms.Label();
            this._restitution = new System.Windows.Forms.NumericUpDown();
            this._placementLabel = new System.Windows.Forms.Label();
            this._placeAtModel = new OpenCAGE.Theming.OCCheckBox();
            this._summary = new System.Windows.Forms.Label();
            this._buttons = new System.Windows.Forms.FlowLayoutPanel();
            this._cancel = new OpenCAGE.Theming.OCButton();
            this._create = new OpenCAGE.Theming.OCButton();
            this._grid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._mass)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._friction)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._restitution)).BeginInit();
            this._buttons.SuspendLayout();
            this._systemNameFrame.SuspendLayout();
            this._bodyNameFrame.SuspendLayout();
            this._massFrame.SuspendLayout();
            this._frictionFrame.SuspendLayout();
            this._restitutionFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // _grid
            //
            this._grid.ColumnCount = 2;
            this._grid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this._grid.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this._grid.Controls.Add(this._systemNameLabel, 0, 0);
            // _systemNameFrame
            this._systemNameFrame.Name = "_systemNameFrame";
            this._systemNameFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this._systemNameFrame.Location = new System.Drawing.Point(123, 3);
            this._systemNameFrame.Size = new System.Drawing.Size(290, 20);
            this._systemNameFrame.TabIndex = 1;
            this._systemNameFrame.Padding = new System.Windows.Forms.Padding(5);
            this._systemName.Dock = System.Windows.Forms.DockStyle.Fill;
            this._systemName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._systemNameFrame.Controls.Add(this._systemName);
            this._grid.Controls.Add(this._systemNameFrame, 1, 0);
            this._grid.Controls.Add(this._bodyNameLabel, 0, 1);
            // _bodyNameFrame
            this._bodyNameFrame.Name = "_bodyNameFrame";
            this._bodyNameFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bodyNameFrame.Location = new System.Drawing.Point(123, 33);
            this._bodyNameFrame.Size = new System.Drawing.Size(290, 20);
            this._bodyNameFrame.TabIndex = 3;
            this._bodyNameFrame.Padding = new System.Windows.Forms.Padding(5);
            this._bodyName.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bodyName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._bodyNameFrame.Controls.Add(this._bodyName);
            this._grid.Controls.Add(this._bodyNameFrame, 1, 1);
            this._grid.Controls.Add(this._massLabel, 0, 2);
            // _massFrame
            this._massFrame.Name = "_massFrame";
            this._massFrame.Dock = System.Windows.Forms.DockStyle.Left;
            this._massFrame.Location = new System.Drawing.Point(123, 63);
            this._massFrame.Size = new System.Drawing.Size(110, 20);
            this._massFrame.TabIndex = 5;
            this._mass.Size = new System.Drawing.Size(110, 20);
            this._mass.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._massFrame.Controls.Add(this._mass);
            this._grid.Controls.Add(this._massFrame, 1, 2);
            this._grid.Controls.Add(this._frictionLabel, 0, 3);
            // _frictionFrame
            this._frictionFrame.Name = "_frictionFrame";
            this._frictionFrame.Dock = System.Windows.Forms.DockStyle.Left;
            this._frictionFrame.Location = new System.Drawing.Point(123, 93);
            this._frictionFrame.Size = new System.Drawing.Size(110, 20);
            this._frictionFrame.TabIndex = 7;
            this._friction.Size = new System.Drawing.Size(110, 20);
            this._friction.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._frictionFrame.Controls.Add(this._friction);
            this._grid.Controls.Add(this._frictionFrame, 1, 3);
            this._grid.Controls.Add(this._restitutionLabel, 0, 4);
            // _restitutionFrame
            this._restitutionFrame.Name = "_restitutionFrame";
            this._restitutionFrame.Dock = System.Windows.Forms.DockStyle.Left;
            this._restitutionFrame.Location = new System.Drawing.Point(123, 123);
            this._restitutionFrame.Size = new System.Drawing.Size(110, 20);
            this._restitutionFrame.TabIndex = 9;
            this._restitution.Size = new System.Drawing.Size(110, 20);
            this._restitution.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._restitutionFrame.Controls.Add(this._restitution);
            this._grid.Controls.Add(this._restitutionFrame, 1, 4);
            this._grid.Controls.Add(this._placementLabel, 0, 5);
            this._grid.Controls.Add(this._placeAtModel, 1, 5);
            this._grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this._grid.Location = new System.Drawing.Point(12, 60);
            this._grid.Name = "_grid";
            this._grid.RowCount = 6;
            this._grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._grid.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this._grid.Size = new System.Drawing.Size(416, 182);
            this._grid.TabIndex = 0;
            //
            // _systemNameLabel
            //
            this._systemNameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._systemNameLabel.Location = new System.Drawing.Point(3, 0);
            this._systemNameLabel.Name = "_systemNameLabel";
            this._systemNameLabel.Size = new System.Drawing.Size(114, 30);
            this._systemNameLabel.TabIndex = 0;
            this._systemNameLabel.Text = "System name";
            this._systemNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // _systemName
            //
            this._systemName.Name = "_systemName";
            //
            // _bodyNameLabel
            //
            this._bodyNameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._bodyNameLabel.Location = new System.Drawing.Point(3, 30);
            this._bodyNameLabel.Name = "_bodyNameLabel";
            this._bodyNameLabel.Size = new System.Drawing.Size(114, 30);
            this._bodyNameLabel.TabIndex = 2;
            this._bodyNameLabel.Text = "Body name";
            this._bodyNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // _bodyName
            //
            this._bodyName.Name = "_bodyName";
            //
            // _massLabel
            //
            this._massLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._massLabel.Location = new System.Drawing.Point(3, 60);
            this._massLabel.Name = "_massLabel";
            this._massLabel.Size = new System.Drawing.Size(114, 30);
            this._massLabel.TabIndex = 4;
            this._massLabel.Text = "Mass (kg)";
            this._massLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // _mass
            //
            this._mass.DecimalPlaces = 2;
            this._mass.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this._mass.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this._mass.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this._mass.Name = "_mass";
            this._mass.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            //
            // _frictionLabel
            //
            this._frictionLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._frictionLabel.Location = new System.Drawing.Point(3, 90);
            this._frictionLabel.Name = "_frictionLabel";
            this._frictionLabel.Size = new System.Drawing.Size(114, 30);
            this._frictionLabel.TabIndex = 6;
            this._frictionLabel.Text = "Friction";
            this._frictionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // _friction
            //
            this._friction.DecimalPlaces = 2;
            this._friction.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this._friction.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this._friction.Name = "_friction";
            this._friction.Value = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            //
            // _restitutionLabel
            //
            this._restitutionLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._restitutionLabel.Location = new System.Drawing.Point(3, 120);
            this._restitutionLabel.Name = "_restitutionLabel";
            this._restitutionLabel.Size = new System.Drawing.Size(114, 30);
            this._restitutionLabel.TabIndex = 8;
            this._restitutionLabel.Text = "Restitution";
            this._restitutionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // _restitution
            //
            this._restitution.DecimalPlaces = 2;
            this._restitution.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this._restitution.Maximum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this._restitution.Name = "_restitution";
            this._restitution.Value = new decimal(new int[] {
            4,
            0,
            0,
            65536});
            //
            // _placementLabel
            //
            this._placementLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._placementLabel.Location = new System.Drawing.Point(3, 150);
            this._placementLabel.Name = "_placementLabel";
            this._placementLabel.Size = new System.Drawing.Size(114, 30);
            this._placementLabel.TabIndex = 10;
            this._placementLabel.Text = "Placement";
            this._placementLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // _placeAtModel
            //
            this._placeAtModel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._placeAtModel.Location = new System.Drawing.Point(123, 153);
            this._placeAtModel.Name = "_placeAtModel";
            this._placeAtModel.Size = new System.Drawing.Size(290, 24);
            this._placeAtModel.TabIndex = 11;
            //
            // _summary
            //
            this._summary.Dock = System.Windows.Forms.DockStyle.Top;
            this._summary.Location = new System.Drawing.Point(12, 12);
            this._summary.Name = "_summary";
            this._summary.Size = new System.Drawing.Size(416, 48);
            this._summary.TabIndex = 1;
            //
            // _buttons
            //
            this._buttons.Controls.Add(this._cancel);
            this._buttons.Controls.Add(this._create);
            this._buttons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._buttons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this._buttons.Location = new System.Drawing.Point(12, 242);
            this._buttons.Name = "_buttons";
            this._buttons.Size = new System.Drawing.Size(416, 36);
            this._buttons.TabIndex = 2;
            //
            // _cancel
            //
            this._cancel.AutoSize = true;
            this._cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._cancel.Location = new System.Drawing.Point(338, 3);
            this._cancel.Name = "_cancel";
            this._cancel.Size = new System.Drawing.Size(75, 23);
            this._cancel.TabIndex = 0;
            this._cancel.Text = "Cancel";
            //
            // _create
            //
            this._create.AutoSize = true;
            this._create.DialogResult = System.Windows.Forms.DialogResult.OK;
            this._create.Location = new System.Drawing.Point(257, 3);
            this._create.Name = "_create";
            this._create.Size = new System.Drawing.Size(75, 23);
            this._create.TabIndex = 1;
            this._create.Text = "Create System";
            //
            // PhysicsImportSettings
            //
            this.AcceptButton = this._create;
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(440, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._cancel;
            this.ClientSize = new System.Drawing.Size(440, 326);
            this.Controls.Add(this._grid);
            this.Controls.Add(this._summary);
            this.Controls.Add(this._buttons);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PhysicsImportSettings";
            this.Padding = new System.Windows.Forms.Padding(12);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "New Physics System";
            this._grid.ResumeLayout(false);
            this._grid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._mass)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._friction)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._restitution)).EndInit();
            this._buttons.ResumeLayout(false);
            this._buttons.PerformLayout();
            this._systemNameFrame.ResumeLayout(false);
            this._systemNameFrame.PerformLayout();
            this._bodyNameFrame.ResumeLayout(false);
            this._bodyNameFrame.PerformLayout();
            this._massFrame.ResumeLayout(false);
            this._massFrame.PerformLayout();
            this._frictionFrame.ResumeLayout(false);
            this._frictionFrame.PerformLayout();
            this._restitutionFrame.ResumeLayout(false);
            this._restitutionFrame.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame _systemNameFrame;
        private OpenCAGE.Theming.OCInputFrame _bodyNameFrame;
        private OpenCAGE.Theming.OCInputFrame _massFrame;
        private OpenCAGE.Theming.OCInputFrame _frictionFrame;
        private OpenCAGE.Theming.OCInputFrame _restitutionFrame;

        private System.Windows.Forms.TableLayoutPanel _grid;
        private System.Windows.Forms.Label _systemNameLabel;
        private System.Windows.Forms.TextBox _systemName;
        private System.Windows.Forms.Label _bodyNameLabel;
        private System.Windows.Forms.TextBox _bodyName;
        private System.Windows.Forms.Label _massLabel;
        private System.Windows.Forms.NumericUpDown _mass;
        private System.Windows.Forms.Label _frictionLabel;
        private System.Windows.Forms.NumericUpDown _friction;
        private System.Windows.Forms.Label _restitutionLabel;
        private System.Windows.Forms.NumericUpDown _restitution;
        private System.Windows.Forms.Label _placementLabel;
        private OpenCAGE.Theming.OCCheckBox _placeAtModel;
        private System.Windows.Forms.Label _summary;
        private System.Windows.Forms.FlowLayoutPanel _buttons;
        private OpenCAGE.Theming.OCButton _cancel;
        private OpenCAGE.Theming.OCButton _create;
    }
}
