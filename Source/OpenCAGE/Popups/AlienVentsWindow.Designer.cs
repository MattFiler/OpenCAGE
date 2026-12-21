namespace OpenCAGE.Popups
{
    partial class AlienVentsWindow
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
            this._overviewFrame = new OpenCAGE.Theming.OCInputFrame();
            this._summaryFrame = new OpenCAGE.Theming.OCInputFrame();
            this._countFrame = new OpenCAGE.Theming.OCInputFrame();
            this._spacingFrame = new OpenCAGE.Theming.OCInputFrame();
            this._kindFrame = new OpenCAGE.Theming.OCInputFrame();
            this._networkFrame = new OpenCAGE.Theming.OCInputFrame();
            this._spotsFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            this._results = new OpenCAGE.Theming.OCTabControl();
            this._overviewPage = new System.Windows.Forms.TabPage();
            this._overview = new System.Windows.Forms.ListView();
            this._overviewColumn0 = new System.Windows.Forms.ColumnHeader();
            this._overviewColumn1 = new System.Windows.Forms.ColumnHeader();
            this._overviewColumn2 = new System.Windows.Forms.ColumnHeader();
            this._overviewColumn3 = new System.Windows.Forms.ColumnHeader();
            this._overviewColumn4 = new System.Windows.Forms.ColumnHeader();
            this._spotsPage = new System.Windows.Forms.TabPage();
            this._selectionBar = new System.Windows.Forms.Panel();
            this._all = new OpenCAGE.Theming.OCButton();
            this._none = new OpenCAGE.Theming.OCButton();
            this._selectionCount = new System.Windows.Forms.Label();
            this._summary = new System.Windows.Forms.TextBox();
            this._optionsPanel = new System.Windows.Forms.Panel();
            this._countLabel = new System.Windows.Forms.Label();
            this._count = new System.Windows.Forms.NumericUpDown();
            this._countHint = new System.Windows.Forms.Label();
            this._spacingLabel = new System.Windows.Forms.Label();
            this._spacing = new System.Windows.Forms.NumericUpDown();
            this._kindLabel = new System.Windows.Forms.Label();
            this._kind = new OpenCAGE.Theming.OCComboBox();
            this._networkLabel = new System.Windows.Forms.Label();
            this._network = new System.Windows.Forms.NumericUpDown();
            this._killtraps = new OpenCAGE.Theming.OCCheckBox();
            this._intoCaption = new System.Windows.Forms.Label();
            this._intoLabel = new System.Windows.Forms.Label();
            this._useShown = new OpenCAGE.Theming.OCButton();
            this._useRoot = new OpenCAGE.Theming.OCButton();
            this._spots = new System.Windows.Forms.ListView();
            this._colNumber = new System.Windows.Forms.ColumnHeader();
            this._colFloor = new System.Windows.Forms.ColumnHeader();
            this._colCeiling = new System.Windows.Forms.ColumnHeader();
            this._colKind = new System.Windows.Forms.ColumnHeader();
            this._colFacing = new System.Windows.Forms.ColumnHeader();
            this._colOpenAhead = new System.Windows.Forms.ColumnHeader();
            this._bottomPanel = new System.Windows.Forms.Panel();
            this._status = new System.Windows.Forms.Label();
            this._find = new OpenCAGE.Theming.OCButton();
            this._check = new OpenCAGE.Theming.OCButton();
            this._place = new OpenCAGE.Theming.OCButton();
            this._build = new OpenCAGE.Theming.OCButton();
            this._tips = new System.Windows.Forms.ToolTip(this.components);
            this._optionsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._count)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._spacing)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._network)).BeginInit();
            this._bottomPanel.SuspendLayout();
            this._overviewFrame.SuspendLayout();
            this._summaryFrame.SuspendLayout();
            this._countFrame.SuspendLayout();
            this._spacingFrame.SuspendLayout();
            this._kindFrame.SuspendLayout();
            this._networkFrame.SuspendLayout();
            this._spotsFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // _results
            //
            this._results.Name = "_results";
            this._results.Controls.Add(this._overviewPage);
            this._results.Controls.Add(this._spotsPage);
            this._results.Dock = System.Windows.Forms.DockStyle.Fill;
            this._results.SelectedIndex = 0;
            this._results.TabIndex = 2;
            this._results.SelectedIndexChanged += new System.EventHandler(this.ResultsChanged);
            //
            // _overviewPage
            //
            this._overviewPage.Name = "_overviewPage";
            // _overviewFrame
            this._overviewFrame.Name = "_overviewFrame";
            this._overviewFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this._overviewFrame.Padding = new System.Windows.Forms.Padding(5);
            this._overview.Dock = System.Windows.Forms.DockStyle.Fill;
            this._overview.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._overviewFrame.Controls.Add(this._overview);
            this._overviewPage.Controls.Add(this._overviewFrame);
            // _summaryFrame
            this._summaryFrame.Name = "_summaryFrame";
            this._summaryFrame.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._summaryFrame.Location = new System.Drawing.Point(0, 0);
            this._summaryFrame.Size = new System.Drawing.Size(844, 84);
            this._summaryFrame.TabIndex = 2;
            this._summaryFrame.Padding = new System.Windows.Forms.Padding(5);
            this._summary.Dock = System.Windows.Forms.DockStyle.Fill;
            this._summary.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._summaryFrame.Controls.Add(this._summary);
            this._overviewPage.Controls.Add(this._summaryFrame);
            this._overviewPage.Text = "Current level";
            this._overviewPage.Padding = new System.Windows.Forms.Padding(6);
            //
            // _overview
            //
            this._overview.Name = "_overview";
            this._overview.FullRowSelect = true;
            this._overview.MultiSelect = false;
            this._overview.HideSelection = false;
            this._overview.ShowItemToolTips = true;
            this._overview.View = System.Windows.Forms.View.Details;
            this._overview.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this._overviewColumn0, this._overviewColumn1, this._overviewColumn2, this._overviewColumn3, this._overviewColumn4 });
            //
            // _overviewColumn0
            //
            this._overviewColumn0.Name = "_overviewColumn0";
            this._overviewColumn0.Text = "Network";
            this._overviewColumn0.Width = 108;
            //
            // _overviewColumn1
            //
            this._overviewColumn1.Name = "_overviewColumn1";
            this._overviewColumn1.Text = "Vents";
            this._overviewColumn1.Width = 75;
            //
            // _overviewColumn2
            //
            this._overviewColumn2.Name = "_overviewColumn2";
            this._overviewColumn2.Text = "Spread";
            this._overviewColumn2.Width = 93;
            //
            // _overviewColumn3
            //
            this._overviewColumn3.Name = "_overviewColumn3";
            this._overviewColumn3.Text = "Backstage mesh";
            this._overviewColumn3.Width = 148;
            //
            // _overviewColumn4
            //
            this._overviewColumn4.Name = "_overviewColumn4";
            this._overviewColumn4.Text = "Notes";
            this._overviewColumn4.Width = 350;
            //
            // _spotsPage
            //
            this._spotsPage.Name = "_spotsPage";
            // _spotsFrame
            this._spotsFrame.Name = "_spotsFrame";
            this._spotsFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this._spotsFrame.Location = new System.Drawing.Point(0, 196);
            this._spotsFrame.Size = new System.Drawing.Size(844, 313);
            this._spotsFrame.TabIndex = 0;
            this._spotsFrame.Padding = new System.Windows.Forms.Padding(5);
            this._spots.Dock = System.Windows.Forms.DockStyle.Fill;
            this._spots.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._spotsFrame.Controls.Add(this._spots);
            this._spotsPage.Controls.Add(this._spotsFrame);
            this._spotsPage.Controls.Add(this._selectionBar);
            this._spotsPage.Text = "Proposed spots";
            this._spotsPage.Padding = new System.Windows.Forms.Padding(6);
            //
            // _selectionBar
            //
            this._selectionBar.Name = "_selectionBar";
            this._selectionBar.Controls.Add(this._all);
            this._selectionBar.Controls.Add(this._none);
            this._selectionBar.Controls.Add(this._selectionCount);
            this._selectionBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._selectionBar.Size = new System.Drawing.Size(818, 36);
            //
            // _all
            //
            this._all.Name = "_all";
            this._all.Location = new System.Drawing.Point(0, 1);
            this._all.Size = new System.Drawing.Size(88, 27);
            this._all.Text = "Select all";
            this._all.Click += new System.EventHandler(this.SelectSpots);
            //
            // _none
            //
            this._none.Name = "_none";
            this._none.Location = new System.Drawing.Point(94, 1);
            this._none.Size = new System.Drawing.Size(88, 27);
            this._none.Text = "Clear all";
            this._none.Click += new System.EventHandler(this.SelectSpots);
            //
            // _selectionCount
            //
            this._selectionCount.Name = "_selectionCount";
            this._selectionCount.Location = new System.Drawing.Point(196, 7);
            this._selectionCount.AutoSize = true;
            this._selectionCount.Text = "Use Find Spots to generate a preview.";
            //
            // _summary
            //
            this._summary.Multiline = true;
            this._summary.Name = "_summary";
            this._summary.ReadOnly = true;
            this._summary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // _optionsPanel
            //
            this._optionsPanel.Controls.Add(this._countLabel);
            // _countFrame
            this._countFrame.Name = "_countFrame";
            this._countFrame.Location = new System.Drawing.Point(110, 6);
            this._countFrame.Size = new System.Drawing.Size(60, 24);
            this._countFrame.TabIndex = 1;
            this._count.Size = new System.Drawing.Size(60, 20);
            this._count.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._countFrame.Controls.Add(this._count);
            this._optionsPanel.Controls.Add(this._countFrame);
            this._optionsPanel.Controls.Add(this._countHint);
            this._optionsPanel.Controls.Add(this._spacingLabel);
            // _spacingFrame
            this._spacingFrame.Name = "_spacingFrame";
            this._spacingFrame.Location = new System.Drawing.Point(470, 6);
            this._spacingFrame.Size = new System.Drawing.Size(60, 24);
            this._spacingFrame.TabIndex = 4;
            this._spacing.Size = new System.Drawing.Size(60, 20);
            this._spacing.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._spacingFrame.Controls.Add(this._spacing);
            this._optionsPanel.Controls.Add(this._spacingFrame);
            this._optionsPanel.Controls.Add(this._kindLabel);
            // _kindFrame
            this._kindFrame.Name = "_kindFrame";
            this._kindFrame.Location = new System.Drawing.Point(110, 36);
            this._kindFrame.Size = new System.Drawing.Size(260, 25);
            this._kindFrame.TabIndex = 6;
            this._kind.Size = new System.Drawing.Size(260, 21);
            this._kindFrame.Controls.Add(this._kind);
            this._optionsPanel.Controls.Add(this._kindFrame);
            this._optionsPanel.Controls.Add(this._networkLabel);
            // _networkFrame
            this._networkFrame.Name = "_networkFrame";
            this._networkFrame.Location = new System.Drawing.Point(470, 36);
            this._networkFrame.Size = new System.Drawing.Size(60, 24);
            this._networkFrame.TabIndex = 8;
            this._network.Size = new System.Drawing.Size(60, 20);
            this._network.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._networkFrame.Controls.Add(this._network);
            this._optionsPanel.Controls.Add(this._networkFrame);
            this._optionsPanel.Controls.Add(this._killtraps);
            this._optionsPanel.Controls.Add(this._intoCaption);
            this._optionsPanel.Controls.Add(this._intoLabel);
            this._optionsPanel.Controls.Add(this._useShown);
            this._optionsPanel.Controls.Add(this._useRoot);
            this._optionsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._optionsPanel.Location = new System.Drawing.Point(0, 0);
            this._optionsPanel.Name = "_optionsPanel";
            this._optionsPanel.Padding = new System.Windows.Forms.Padding(8, 6, 8, 0);
            this._optionsPanel.Size = new System.Drawing.Size(844, 112);
            this._optionsPanel.TabIndex = 0;
            //
            // _countLabel
            //
            this._countLabel.AutoSize = true;
            this._countLabel.Location = new System.Drawing.Point(8, 12);
            this._countLabel.Name = "_countLabel";
            this._countLabel.TabIndex = 0;
            this._countLabel.Text = "Vents to add:";
            //
            // _count
            //
            this._count.Maximum = new decimal(new int[] {
            64,
            0,
            0,
            0});
            this._count.Name = "_count";
            //
            // _countHint
            //
            this._countHint.AutoSize = true;
            this._countHint.Location = new System.Drawing.Point(176, 12);
            this._countHint.Name = "_countHint";
            this._countHint.TabIndex = 2;
            this._countHint.Text = "0 = automatic";
            //
            // _spacingLabel
            //
            this._spacingLabel.AutoSize = true;
            this._spacingLabel.Location = new System.Drawing.Point(380, 12);
            this._spacingLabel.Name = "_spacingLabel";
            this._spacingLabel.TabIndex = 3;
            this._spacingLabel.Text = "Spacing (m):";
            //
            // _spacing
            //
            this._spacing.DecimalPlaces = 1;
            this._spacing.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this._spacing.Name = "_spacing";
            this._spacing.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            //
            // _kindLabel
            //
            this._kindLabel.AutoSize = true;
            this._kindLabel.Location = new System.Drawing.Point(8, 42);
            this._kindLabel.Name = "_kindLabel";
            this._kindLabel.TabIndex = 5;
            this._kindLabel.Text = "Kind:";
            //
            // _kind
            //
            this._kind.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._kind.Name = "_kind";
            //
            // _networkLabel
            //
            this._networkLabel.AutoSize = true;
            this._networkLabel.Location = new System.Drawing.Point(380, 42);
            this._networkLabel.Name = "_networkLabel";
            this._networkLabel.TabIndex = 7;
            this._networkLabel.Text = "Network ID:";
            //
            // _network
            //
            this._network.Maximum = new decimal(new int[] {
            99,
            0,
            0,
            0});
            this._network.Name = "_network";
            //
            // _killtraps
            //
            this._killtraps.AutoSize = true;
            this._killtraps.Location = new System.Drawing.Point(546, 40);
            this._killtraps.Name = "_killtraps";
            this._killtraps.TabIndex = 9;
            this._killtraps.Text = "Enable kill traps";
            this._tips.SetToolTip(this._killtraps, "Leave the vents\' kill traps on (the game\'s default): the alien in a vent can drag a player standing under it up into it. Off sets DisableKilltrapOnReset.");
            //
            // _intoCaption
            //
            this._intoCaption.AutoSize = true;
            this._intoCaption.Location = new System.Drawing.Point(8, 74);
            this._intoCaption.Name = "_intoCaption";
            this._intoCaption.TabIndex = 10;
            this._intoCaption.Text = "Destination:";
            //
            // _intoLabel
            //
            this._intoLabel.UseMnemonic = false;
            this._intoLabel.AutoEllipsis = true;
            this._intoLabel.Location = new System.Drawing.Point(110, 74);
            this._intoLabel.Name = "_intoLabel";
            this._intoLabel.Size = new System.Drawing.Size(360, 18);
            this._intoLabel.TabIndex = 11;
            //
            // _useShown
            //
            this._useShown.AutoSize = true;
            this._useShown.Location = new System.Drawing.Point(476, 68);
            this._useShown.Name = "_useShown";
            this._useShown.TabIndex = 12;
            this._useShown.Text = "Use open composite";
            this._useShown.Click += new System.EventHandler(this._useShown_Click);
            //
            // _useRoot
            //
            this._useRoot.AutoSize = true;
            this._useRoot.Location = new System.Drawing.Point(620, 68);
            this._useRoot.Name = "_useRoot";
            this._useRoot.TabIndex = 13;
            this._useRoot.Text = "Use root";
            this._useRoot.Click += new System.EventHandler(this._useRoot_Click);
            //
            // _spots
            //
            this._spots.ShowItemToolTips = true;
            this._spots.CheckBoxes = true;
            this._spots.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this._colNumber,
            this._colFloor,
            this._colCeiling,
            this._colKind,
            this._colFacing,
            this._colOpenAhead});
            this._spots.FullRowSelect = true;
            this._spots.HideSelection = false;
            this._spots.Name = "_spots";
            this._spots.View = System.Windows.Forms.View.Details;
            this._spots.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this._spots_ItemChecked);
            //
            // _colNumber
            //
            this._colNumber.Text = "#";
            this._colNumber.Width = 40;
            //
            // _colFloor
            //
            this._colFloor.Text = "Floor (x, y, z)";
            this._colFloor.Width = 200;
            //
            // _colCeiling
            //
            this._colCeiling.Text = "Ceiling";
            this._colCeiling.Width = 70;
            //
            // _colKind
            //
            this._colKind.Text = "Kind";
            this._colKind.Width = 210;
            //
            // _colFacing
            //
            this._colFacing.Text = "Facing";
            this._colFacing.Width = 70;
            //
            // _colOpenAhead
            //
            this._colOpenAhead.Text = "Open ahead";
            this._colOpenAhead.Width = 90;
            //
            // _bottomPanel
            //
            this._bottomPanel.Controls.Add(this._status);
            this._bottomPanel.Controls.Add(this._find);
            this._bottomPanel.Controls.Add(this._check);
            this._bottomPanel.Controls.Add(this._place);
            this._bottomPanel.Controls.Add(this._build);
            this._bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._bottomPanel.Location = new System.Drawing.Point(0, 509);
            this._bottomPanel.Name = "_bottomPanel";
            this._bottomPanel.Padding = new System.Windows.Forms.Padding(8);
            this._bottomPanel.Size = new System.Drawing.Size(844, 92);
            this._bottomPanel.TabIndex = 3;
            this._bottomPanel.Resize += new System.EventHandler(this._bottomPanel_Resize);
            //
            // _status
            //
            this._status.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._status.Location = new System.Drawing.Point(8, 4);
            this._status.Name = "_status";
            this._status.Size = new System.Drawing.Size(828, 48);
            this._status.UseMnemonic = false;
            this._status.TabIndex = 0;
            this._status.Text = "Choose vent settings and a destination, then use Find Spots to preview placements on the last built navmesh.";
            //
            // _find
            //
            this._find.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._find.Location = new System.Drawing.Point(8, 58);
            this._find.Name = "_find";
            this._find.Size = new System.Drawing.Size(110, 28);
            this._find.TabIndex = 1;
            this._find.Text = "Find Spots";
            this._find.Click += new System.EventHandler(this._find_Click);
            //
            // _check
            //
            this._check.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._check.Location = new System.Drawing.Point(126, 58);
            this._check.Name = "_check";
            this._check.Size = new System.Drawing.Size(110, 28);
            this._check.TabIndex = 2;
            this._check.Text = "Check Vents";
            this._check.Click += new System.EventHandler(this._check_Click);
            //
            // _place
            //
            this._place.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._place.Enabled = false;
            this._place.Location = new System.Drawing.Point(558, 58);
            this._place.Name = "_place";
            this._place.Size = new System.Drawing.Size(150, 28);
            this._place.TabIndex = 3;
            this._place.Text = "Place Selected";
            this._place.Click += new System.EventHandler(this._place_Click);
            //
            // _build
            //
            this._build.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._build.Location = new System.Drawing.Point(716, 58);
            this._build.Name = "_build";
            this._build.Size = new System.Drawing.Size(120, 28);
            this._build.TabIndex = 4;
            this._build.Text = "Save && Build";
            this._build.Click += new System.EventHandler(this._build_Click);
            //
            // AlienVentsWindow
            //
            this.AcceptButton = this._find;
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(844, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(844, 637);
            this.Controls.Add(this._results);
            this.Controls.Add(this._optionsPanel);
            this.Controls.Add(this._bottomPanel);
            this.Controls.Add(this._titleBar);
            this.MinimumSize = new System.Drawing.Size(790, 525);
            this.Name = "AlienVentsWindow";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Alien Vents";
            this._optionsPanel.ResumeLayout(false);
            this._optionsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._count)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._spacing)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._network)).EndInit();
            this._bottomPanel.ResumeLayout(false);
            this._overviewFrame.ResumeLayout(false);
            this._overviewFrame.PerformLayout();
            this._summaryFrame.ResumeLayout(false);
            this._summaryFrame.PerformLayout();
            this._countFrame.ResumeLayout(false);
            this._countFrame.PerformLayout();
            this._spacingFrame.ResumeLayout(false);
            this._spacingFrame.PerformLayout();
            this._kindFrame.ResumeLayout(false);
            this._kindFrame.PerformLayout();
            this._networkFrame.ResumeLayout(false);
            this._networkFrame.PerformLayout();
            this._spotsFrame.ResumeLayout(false);
            this._spotsFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame _overviewFrame;
        private OpenCAGE.Theming.OCInputFrame _summaryFrame;
        private OpenCAGE.Theming.OCInputFrame _countFrame;
        private OpenCAGE.Theming.OCInputFrame _spacingFrame;
        private OpenCAGE.Theming.OCInputFrame _kindFrame;
        private OpenCAGE.Theming.OCInputFrame _networkFrame;
        private OpenCAGE.Theming.OCInputFrame _spotsFrame;

        private OpenCAGE.Theming.OCTabControl _results;
        private System.Windows.Forms.TabPage _overviewPage;
        private System.Windows.Forms.ListView _overview;
        private System.Windows.Forms.ColumnHeader _overviewColumn0;
        private System.Windows.Forms.ColumnHeader _overviewColumn1;
        private System.Windows.Forms.ColumnHeader _overviewColumn2;
        private System.Windows.Forms.ColumnHeader _overviewColumn3;
        private System.Windows.Forms.ColumnHeader _overviewColumn4;
        private System.Windows.Forms.TabPage _spotsPage;
        private System.Windows.Forms.Panel _selectionBar;
        private OpenCAGE.Theming.OCButton _all;
        private OpenCAGE.Theming.OCButton _none;
        private System.Windows.Forms.Label _selectionCount;
        private System.Windows.Forms.TextBox _summary;
        private System.Windows.Forms.Panel _optionsPanel;
        private System.Windows.Forms.Label _countLabel;
        private System.Windows.Forms.NumericUpDown _count;
        private System.Windows.Forms.Label _countHint;
        private System.Windows.Forms.Label _spacingLabel;
        private System.Windows.Forms.NumericUpDown _spacing;
        private System.Windows.Forms.Label _kindLabel;
        private OpenCAGE.Theming.OCComboBox _kind;
        private System.Windows.Forms.Label _networkLabel;
        private System.Windows.Forms.NumericUpDown _network;
        private OpenCAGE.Theming.OCCheckBox _killtraps;
        private System.Windows.Forms.Label _intoCaption;
        private System.Windows.Forms.Label _intoLabel;
        private OpenCAGE.Theming.OCButton _useShown;
        private OpenCAGE.Theming.OCButton _useRoot;
        private System.Windows.Forms.ListView _spots;
        private System.Windows.Forms.ColumnHeader _colNumber;
        private System.Windows.Forms.ColumnHeader _colFloor;
        private System.Windows.Forms.ColumnHeader _colCeiling;
        private System.Windows.Forms.ColumnHeader _colKind;
        private System.Windows.Forms.ColumnHeader _colFacing;
        private System.Windows.Forms.ColumnHeader _colOpenAhead;
        private System.Windows.Forms.Panel _bottomPanel;
        private System.Windows.Forms.Label _status;
        private OpenCAGE.Theming.OCButton _find;
        private OpenCAGE.Theming.OCButton _check;
        private OpenCAGE.Theming.OCButton _place;
        private OpenCAGE.Theming.OCButton _build;
        private System.Windows.Forms.ToolTip _tips;
    }
}
