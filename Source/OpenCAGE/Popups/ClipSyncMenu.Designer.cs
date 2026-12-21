namespace OpenCAGE.Popups
{
    partial class ClipSyncMenu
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
            this._cageBoxFrame = new OpenCAGE.Theming.OCInputFrame();
            this._offsetFrame = new OpenCAGE.Theming.OCInputFrame();
            this._notes = new System.Windows.Forms.Label();
            this.rowsTable = new System.Windows.Forms.TableLayoutPanel();
            this.cageLabel = new System.Windows.Forms.Label();
            this._cageBox = new OpenCAGE.Theming.OCComboBox();
            this.offsetLabel = new System.Windows.Forms.Label();
            this._offset = new System.Windows.Forms.NumericUpDown();
            this.introLabel = new System.Windows.Forms.Label();
            this.buttonsPanel = new System.Windows.Forms.FlowLayoutPanel();
            this._cancel = new OpenCAGE.Theming.OCButton();
            this._unsync = new OpenCAGE.Theming.OCButton();
            this._sync = new OpenCAGE.Theming.OCButton();
            this.rowsTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._offset)).BeginInit();
            this.buttonsPanel.SuspendLayout();
            this._cageBoxFrame.SuspendLayout();
            this._offsetFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // _notes
            //
            this._notes.Dock = System.Windows.Forms.DockStyle.Fill;
            this._notes.Location = new System.Drawing.Point(10, 111);
            this._notes.Name = "_notes";
            this._notes.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this._notes.Size = new System.Drawing.Size(500, 180);
            this._notes.TabIndex = 0;
            //
            // rowsTable
            //
            this.rowsTable.AutoSize = true;
            this.rowsTable.ColumnCount = 2;
            this.rowsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.rowsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.rowsTable.Controls.Add(this.cageLabel, 0, 0);
            // _cageBoxFrame
            this._cageBoxFrame.Name = "_cageBoxFrame";
            this._cageBoxFrame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this._cageBoxFrame.Location = new System.Drawing.Point(91, 3);
            this._cageBoxFrame.Size = new System.Drawing.Size(406, 21);
            this._cageBoxFrame.TabIndex = 1;
            this._cageBox.Size = new System.Drawing.Size(406, 21);
            this._cageBoxFrame.Controls.Add(this._cageBox);
            this.rowsTable.Controls.Add(this._cageBoxFrame, 1, 0);
            this.rowsTable.Controls.Add(this.offsetLabel, 0, 1);
            // _offsetFrame
            this._offsetFrame.Name = "_offsetFrame";
            this._offsetFrame.Location = new System.Drawing.Point(91, 30);
            this._offsetFrame.Size = new System.Drawing.Size(90, 20);
            this._offsetFrame.TabIndex = 3;
            this._offset.Size = new System.Drawing.Size(90, 20);
            this._offset.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._offsetFrame.Controls.Add(this._offset);
            this.rowsTable.Controls.Add(this._offsetFrame, 1, 1);
            this.rowsTable.Dock = System.Windows.Forms.DockStyle.Top;
            this.rowsTable.Location = new System.Drawing.Point(10, 58);
            this.rowsTable.Name = "rowsTable";
            this.rowsTable.RowCount = 2;
            this.rowsTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rowsTable.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.rowsTable.Size = new System.Drawing.Size(500, 53);
            this.rowsTable.TabIndex = 1;
            //
            // cageLabel
            //
            this.cageLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.cageLabel.AutoSize = true;
            this.cageLabel.Location = new System.Drawing.Point(3, 7);
            this.cageLabel.Name = "cageLabel";
            this.cageLabel.Size = new System.Drawing.Size(82, 13);
            this.cageLabel.TabIndex = 0;
            this.cageLabel.Text = "CAGEAnimation";
            //
            // _cageBox
            //
            this._cageBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cageBox.Name = "_cageBox";
            this._cageBox.SelectedIndexChanged += new System.EventHandler(this._cageBox_SelectedIndexChanged);
            //
            // offsetLabel
            //
            this.offsetLabel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.offsetLabel.AutoSize = true;
            this.offsetLabel.Location = new System.Drawing.Point(3, 33);
            this.offsetLabel.Name = "offsetLabel";
            this.offsetLabel.Size = new System.Drawing.Size(78, 13);
            this.offsetLabel.TabIndex = 2;
            this.offsetLabel.Text = "Clip starts at (s)";
            //
            // _offset
            //
            this._offset.DecimalPlaces = 3;
            this._offset.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this._offset.Maximum = new decimal(new int[] {
            36000,
            0,
            0,
            0});
            this._offset.Name = "_offset";
            this._offset.ValueChanged += new System.EventHandler(this._offset_ValueChanged);
            //
            // introLabel
            //
            this.introLabel.Dock = System.Windows.Forms.DockStyle.Top;
            this.introLabel.Location = new System.Drawing.Point(10, 10);
            this.introLabel.Name = "introLabel";
            this.introLabel.Size = new System.Drawing.Size(500, 48);
            this.introLabel.TabIndex = 2;
            //
            // buttonsPanel
            //
            this.buttonsPanel.AutoSize = true;
            this.buttonsPanel.Controls.Add(this._cancel);
            this.buttonsPanel.Controls.Add(this._unsync);
            this.buttonsPanel.Controls.Add(this._sync);
            this.buttonsPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.buttonsPanel.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.buttonsPanel.Location = new System.Drawing.Point(10, 291);
            this.buttonsPanel.Name = "buttonsPanel";
            this.buttonsPanel.Size = new System.Drawing.Size(500, 29);
            this.buttonsPanel.TabIndex = 3;
            //
            // _cancel
            //
            this._cancel.AutoSize = true;
            this._cancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this._cancel.Location = new System.Drawing.Point(407, 3);
            this._cancel.Name = "_cancel";
            this._cancel.Size = new System.Drawing.Size(90, 23);
            this._cancel.TabIndex = 0;
            this._cancel.Text = "Cancel";
            this._cancel.Click += new System.EventHandler(this._cancel_Click);
            //
            // _unsync
            //
            this._unsync.AutoSize = true;
            this._unsync.Location = new System.Drawing.Point(311, 3);
            this._unsync.Name = "_unsync";
            this._unsync.Size = new System.Drawing.Size(90, 23);
            this._unsync.TabIndex = 1;
            this._unsync.Text = "Unsync";
            this._unsync.Click += new System.EventHandler(this._unsync_Click);
            //
            // _sync
            //
            this._sync.AutoSize = true;
            this._sync.Location = new System.Drawing.Point(215, 3);
            this._sync.Name = "_sync";
            this._sync.Size = new System.Drawing.Size(90, 23);
            this._sync.TabIndex = 2;
            this._sync.Text = "Sync";
            this._sync.Click += new System.EventHandler(this._sync_Click);
            //
            // ClipSyncMenu
            //
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(520, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this._cancel;
            this.ClientSize = new System.Drawing.Size(520, 366);
            this.Controls.Add(this._notes);
            this.Controls.Add(this.rowsTable);
            this.Controls.Add(this.introLabel);
            this.Controls.Add(this.buttonsPanel);
            this.Controls.Add(this._titleBar);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(420, 305);
            this.Name = "ClipSyncMenu";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.rowsTable.ResumeLayout(false);
            this.rowsTable.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._offset)).EndInit();
            this.buttonsPanel.ResumeLayout(false);
            this.buttonsPanel.PerformLayout();
            this._cageBoxFrame.ResumeLayout(false);
            this._cageBoxFrame.PerformLayout();
            this._offsetFrame.ResumeLayout(false);
            this._offsetFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame _cageBoxFrame;
        private OpenCAGE.Theming.OCInputFrame _offsetFrame;

        private System.Windows.Forms.Label _notes;
        private System.Windows.Forms.TableLayoutPanel rowsTable;
        private System.Windows.Forms.Label cageLabel;
        private OpenCAGE.Theming.OCComboBox _cageBox;
        private System.Windows.Forms.Label offsetLabel;
        private System.Windows.Forms.NumericUpDown _offset;
        private System.Windows.Forms.Label introLabel;
        private System.Windows.Forms.FlowLayoutPanel buttonsPanel;
        private OpenCAGE.Theming.OCButton _cancel;
        private OpenCAGE.Theming.OCButton _unsync;
        private OpenCAGE.Theming.OCButton _sync;
    }
}
