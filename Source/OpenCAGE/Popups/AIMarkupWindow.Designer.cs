namespace OpenCAGE.Popups
{
    partial class AIMarkupWindow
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
            this.components = new System.ComponentModel.Container();
            this._results = new System.Windows.Forms.TabControl();
            this._overviewPage = new System.Windows.Forms.TabPage();
            this._overview = new System.Windows.Forms.ListView();
            this._overviewColumn0 = new System.Windows.Forms.ColumnHeader();
            this._overviewColumn1 = new System.Windows.Forms.ColumnHeader();
            this._overviewColumn2 = new System.Windows.Forms.ColumnHeader();
            this._overviewColumn3 = new System.Windows.Forms.ColumnHeader();
            this._overviewColumn4 = new System.Windows.Forms.ColumnHeader();
            this._spotsPage = new System.Windows.Forms.TabPage();
            this._selectionBar = new System.Windows.Forms.Panel();
            this._all = new System.Windows.Forms.Button();
            this._none = new System.Windows.Forms.Button();
            this._selectionCount = new System.Windows.Forms.Label();
            this._comparisonPage = new System.Windows.Forms.TabPage();
            this._comparison = new System.Windows.Forms.ListView();
            this._comparisonColumn0 = new System.Windows.Forms.ColumnHeader();
            this._comparisonColumn1 = new System.Windows.Forms.ColumnHeader();
            this._comparisonColumn2 = new System.Windows.Forms.ColumnHeader();
            this._comparisonColumn3 = new System.Windows.Forms.ColumnHeader();
            this._comparisonColumn4 = new System.Windows.Forms.ColumnHeader();
            this._comparisonColumn5 = new System.Windows.Forms.ColumnHeader();
            this._comparisonColumn6 = new System.Windows.Forms.ColumnHeader();
            this._comparisonDetails = new System.Windows.Forms.TextBox();
            this._summary = new System.Windows.Forms.TextBox();
            this._optionsPanel = new System.Windows.Forms.Panel();
            this._searchSpacingLabel = new System.Windows.Forms.Label();
            this._searchSpacing = new System.Windows.Forms.NumericUpDown();
            this._sweepSpacingLabel = new System.Windows.Forms.Label();
            this._sweepSpacing = new System.Windows.Forms.NumericUpDown();
            this._highCoverSpacingLabel = new System.Windows.Forms.Label();
            this._highCoverSpacing = new System.Windows.Forms.NumericUpDown();
            this._search = new System.Windows.Forms.CheckBox();
            this._sweep = new System.Windows.Forms.CheckBox();
            this._highCover = new System.Windows.Forms.CheckBox();
            this._lowCover = new System.Windows.Forms.CheckBox();
            this._lowCoverSpacingLabel = new System.Windows.Forms.Label();
            this._lowCoverSpacing = new System.Windows.Forms.NumericUpDown();
            this._corpseTraps = new System.Windows.Forms.CheckBox();
            this._keepClear = new System.Windows.Forms.CheckBox();
            this._indoors = new System.Windows.Forms.CheckBox();
            this._intoCaption = new System.Windows.Forms.Label();
            this._intoLabel = new System.Windows.Forms.Label();
            this._useShown = new System.Windows.Forms.Button();
            this._useRoot = new System.Windows.Forms.Button();
            this._spots = new System.Windows.Forms.ListView();
            this._colNumber = new System.Windows.Forms.ColumnHeader();
            this._colKind = new System.Windows.Forms.ColumnHeader();
            this._colPosition = new System.Windows.Forms.ColumnHeader();
            this._colClearance = new System.Windows.Forms.ColumnHeader();
            this._colFacing = new System.Windows.Forms.ColumnHeader();
            this._colWall = new System.Windows.Forms.ColumnHeader();
            this._colAndroid = new System.Windows.Forms.ColumnHeader();
            this._bottomPanel = new System.Windows.Forms.Panel();
            this._status = new System.Windows.Forms.Label();
            this._find = new System.Windows.Forms.Button();
            this._compare = new System.Windows.Forms.Button();
            this._place = new System.Windows.Forms.Button();
            this._tips = new System.Windows.Forms.ToolTip(this.components);
            this._optionsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._searchSpacing)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._sweepSpacing)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._highCoverSpacing)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._lowCoverSpacing)).BeginInit();
            this._bottomPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // _results
            //
            this._results.Name = "_results";
            this._results.Controls.Add(this._overviewPage);
            this._results.Controls.Add(this._spotsPage);
            this._results.Controls.Add(this._comparisonPage);
            this._results.Dock = System.Windows.Forms.DockStyle.Fill;
            this._results.SelectedIndex = 0;
            this._results.TabIndex = 2;
            this._results.SelectedIndexChanged += new System.EventHandler(this.ResultsChanged);
            //
            // _overviewPage
            //
            this._overviewPage.Name = "_overviewPage";
            this._overviewPage.Controls.Add(this._overview);
            this._overviewPage.Controls.Add(this._summary);
            this._overviewPage.Text = "Current level";
            this._overviewPage.Padding = new System.Windows.Forms.Padding(6);
            //
            // _overview
            //
            this._overview.Name = "_overview";
            this._overview.Dock = System.Windows.Forms.DockStyle.Fill;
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
            this._overviewColumn0.Text = "Markup type";
            this._overviewColumn0.Width = 195;
            //
            // _overviewColumn1
            //
            this._overviewColumn1.Name = "_overviewColumn1";
            this._overviewColumn1.Text = "In level";
            this._overviewColumn1.Width = 90;
            //
            // _overviewColumn2
            //
            this._overviewColumn2.Name = "_overviewColumn2";
            this._overviewColumn2.Text = "User placed";
            this._overviewColumn2.Width = 105;
            //
            // _overviewColumn3
            //
            this._overviewColumn3.Name = "_overviewColumn3";
            this._overviewColumn3.Text = "Median spacing";
            this._overviewColumn3.Width = 132;
            //
            // _overviewColumn4
            //
            this._overviewColumn4.Name = "_overviewColumn4";
            this._overviewColumn4.Text = "Off navmesh";
            this._overviewColumn4.Width = 120;
            //
            // _spotsPage
            //
            this._spotsPage.Name = "_spotsPage";
            this._spotsPage.Controls.Add(this._spots);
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
            // _comparisonPage
            //
            this._comparisonPage.Name = "_comparisonPage";
            this._comparisonPage.Controls.Add(this._comparison);
            this._comparisonPage.Controls.Add(this._comparisonDetails);
            this._comparisonPage.Text = "Comparison";
            this._comparisonPage.Padding = new System.Windows.Forms.Padding(6);
            //
            // _comparison
            //
            this._comparison.Name = "_comparison";
            this._comparison.Dock = System.Windows.Forms.DockStyle.Fill;
            this._comparison.FullRowSelect = true;
            this._comparison.MultiSelect = false;
            this._comparison.HideSelection = false;
            this._comparison.ShowItemToolTips = true;
            this._comparison.View = System.Windows.Forms.View.Details;
            this._comparison.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { this._comparisonColumn0, this._comparisonColumn1, this._comparisonColumn2, this._comparisonColumn3, this._comparisonColumn4, this._comparisonColumn5, this._comparisonColumn6 });
            this._comparison.SelectedIndexChanged += new System.EventHandler(this.ComparisonChanged);
            //
            // _comparisonColumn0
            //
            this._comparisonColumn0.Name = "_comparisonColumn0";
            this._comparisonColumn0.Text = "Markup type";
            this._comparisonColumn0.Width = 150;
            //
            // _comparisonColumn1
            //
            this._comparisonColumn1.Name = "_comparisonColumn1";
            this._comparisonColumn1.Text = "In level";
            this._comparisonColumn1.Width = 74;
            //
            // _comparisonColumn2
            //
            this._comparisonColumn2.Name = "_comparisonColumn2";
            this._comparisonColumn2.Text = "Simulated";
            this._comparisonColumn2.Width = 82;
            //
            // _comparisonColumn3
            //
            this._comparisonColumn3.Name = "_comparisonColumn3";
            this._comparisonColumn3.Text = "Match radius";
            this._comparisonColumn3.Width = 100;
            //
            // _comparisonColumn4
            //
            this._comparisonColumn4.Name = "_comparisonColumn4";
            this._comparisonColumn4.Text = "Level matched";
            this._comparisonColumn4.Width = 115;
            //
            // _comparisonColumn5
            //
            this._comparisonColumn5.Name = "_comparisonColumn5";
            this._comparisonColumn5.Text = "Spots matched";
            this._comparisonColumn5.Width = 115;
            //
            // _comparisonColumn6
            //
            this._comparisonColumn6.Name = "_comparisonColumn6";
            this._comparisonColumn6.Text = "F1 score";
            this._comparisonColumn6.Width = 80;
            //
            // _comparisonDetails
            //
            this._comparisonDetails.Name = "_comparisonDetails";
            this._comparisonDetails.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._comparisonDetails.Multiline = true;
            this._comparisonDetails.ReadOnly = true;
            this._comparisonDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._comparisonDetails.Size = new System.Drawing.Size(810, 82);
            this._comparisonDetails.Text = "Compare with Level simulates spots near existing markup with avoidance off. It does not change the level or your proposed spots.";
            //
            // _summary
            //
            this._summary.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._summary.Location = new System.Drawing.Point(0, 0);
            this._summary.Multiline = true;
            this._summary.Name = "_summary";
            this._summary.ReadOnly = true;
            this._summary.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._summary.Size = new System.Drawing.Size(844, 84);
            this._summary.TabIndex = 2;
            //
            // _optionsPanel
            //
            this._optionsPanel.Controls.Add(this._searchSpacingLabel);
            this._optionsPanel.Controls.Add(this._searchSpacing);
            this._optionsPanel.Controls.Add(this._sweepSpacingLabel);
            this._optionsPanel.Controls.Add(this._sweepSpacing);
            this._optionsPanel.Controls.Add(this._highCoverSpacingLabel);
            this._optionsPanel.Controls.Add(this._highCoverSpacing);
            this._optionsPanel.Controls.Add(this._search);
            this._optionsPanel.Controls.Add(this._sweep);
            this._optionsPanel.Controls.Add(this._highCover);
            this._optionsPanel.Controls.Add(this._lowCover);
            this._optionsPanel.Controls.Add(this._lowCoverSpacingLabel);
            this._optionsPanel.Controls.Add(this._lowCoverSpacing);
            this._optionsPanel.Controls.Add(this._corpseTraps);
            this._optionsPanel.Controls.Add(this._keepClear);
            this._optionsPanel.Controls.Add(this._indoors);
            this._optionsPanel.Controls.Add(this._intoCaption);
            this._optionsPanel.Controls.Add(this._intoLabel);
            this._optionsPanel.Controls.Add(this._useShown);
            this._optionsPanel.Controls.Add(this._useRoot);
            this._optionsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._optionsPanel.Location = new System.Drawing.Point(0, 0);
            this._optionsPanel.Name = "_optionsPanel";
            this._optionsPanel.Padding = new System.Windows.Forms.Padding(8, 6, 8, 0);
            this._optionsPanel.Size = new System.Drawing.Size(844, 198);
            this._optionsPanel.TabIndex = 0;
            //
            // _searchSpacingLabel
            //
            this._searchSpacingLabel.AutoSize = true;
            this._searchSpacingLabel.Location = new System.Drawing.Point(244, 12);
            this._searchSpacingLabel.Name = "_searchSpacingLabel";
            this._searchSpacingLabel.TabIndex = 0;
            this._searchSpacingLabel.Text = "Spacing (m):";
            //
            // _searchSpacing
            //
            this._searchSpacing.DecimalPlaces = 1;
            this._searchSpacing.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this._searchSpacing.Location = new System.Drawing.Point(330, 8);
            this._searchSpacing.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this._searchSpacing.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this._searchSpacing.Name = "_searchSpacing";
            this._searchSpacing.ValueChanged += new System.EventHandler(this.SearchSettingsChanged);
            this._searchSpacing.Size = new System.Drawing.Size(60, 20);
            this._searchSpacing.TabIndex = 1;
            this._searchSpacing.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // _sweepSpacingLabel
            //
            this._sweepSpacingLabel.AutoSize = true;
            this._sweepSpacingLabel.Location = new System.Drawing.Point(244, 40);
            this._sweepSpacingLabel.Name = "_sweepSpacingLabel";
            this._sweepSpacingLabel.TabIndex = 2;
            this._sweepSpacingLabel.Text = "Spacing (m):";
            //
            // _sweepSpacing
            //
            this._sweepSpacing.DecimalPlaces = 1;
            this._sweepSpacing.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this._sweepSpacing.Location = new System.Drawing.Point(330, 36);
            this._sweepSpacing.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this._sweepSpacing.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this._sweepSpacing.Name = "_sweepSpacing";
            this._sweepSpacing.ValueChanged += new System.EventHandler(this.SearchSettingsChanged);
            this._sweepSpacing.Size = new System.Drawing.Size(60, 20);
            this._sweepSpacing.TabIndex = 3;
            this._sweepSpacing.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // _highCoverSpacingLabel
            //
            this._highCoverSpacingLabel.AutoSize = true;
            this._highCoverSpacingLabel.Location = new System.Drawing.Point(244, 68);
            this._highCoverSpacingLabel.Name = "_highCoverSpacingLabel";
            this._highCoverSpacingLabel.TabIndex = 4;
            this._highCoverSpacingLabel.Text = "Spacing (m):";
            //
            // _highCoverSpacing
            //
            this._highCoverSpacing.DecimalPlaces = 1;
            this._highCoverSpacing.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this._highCoverSpacing.Location = new System.Drawing.Point(330, 64);
            this._highCoverSpacing.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this._highCoverSpacing.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this._highCoverSpacing.Name = "_highCoverSpacing";
            this._highCoverSpacing.ValueChanged += new System.EventHandler(this.SearchSettingsChanged);
            this._highCoverSpacing.Size = new System.Drawing.Size(60, 20);
            this._highCoverSpacing.TabIndex = 5;
            this._highCoverSpacing.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // _search
            //
            this._search.AutoSize = true;
            this._search.Checked = true;
            this._search.CheckState = System.Windows.Forms.CheckState.Checked;
            this._search.Location = new System.Drawing.Point(8, 10);
            this._search.Name = "_search";
            this._search.CheckedChanged += new System.EventHandler(this.MarkupTypesChanged);
            this._search.TabIndex = 6;
            this._search.Text = "Search jobs";
            this._tips.SetToolTip(this._search, "Spots an NPC that has lost its target searches at (the alien\'s systematic search).");
            //
            // _sweep
            //
            this._sweep.AutoSize = true;
            this._sweep.Checked = true;
            this._sweep.CheckState = System.Windows.Forms.CheckState.Checked;
            this._sweep.Location = new System.Drawing.Point(8, 38);
            this._sweep.Name = "_sweep";
            this._sweep.CheckedChanged += new System.EventHandler(this.MarkupTypesChanged);
            this._sweep.TabIndex = 7;
            this._sweep.Text = "Area sweep jobs";
            this._tips.SetToolTip(this._sweep, "Spots an NPC sweeps over while it hunts (the alien stalking).");
            //
            // _highCover
            //
            this._highCover.AutoSize = true;
            this._highCover.Location = new System.Drawing.Point(8, 66);
            this._highCover.Name = "_highCover";
            this._highCover.CheckedChanged += new System.EventHandler(this.MarkupTypesChanged);
            this._highCover.TabIndex = 8;
            this._highCover.Text = "Melee cover (high)";
            this._tips.SetToolTip(this._highCover, "Where an android grabs the player and throws them against a wall: only levels with androids need it.");
            //
            // _lowCover
            //
            this._lowCover.AutoSize = true;
            this._lowCover.Location = new System.Drawing.Point(8, 94);
            this._lowCover.Name = "_lowCover";
            this._lowCover.CheckedChanged += new System.EventHandler(this.MarkupTypesChanged);
            this._lowCover.TabIndex = 15;
            this._lowCover.Text = "Melee cover (low)";
            this._tips.SetToolTip(this._lowCover, "Where an android grabs the player and throws them onto a desk, bed or counter: only levels with androids need it.");
            //
            // _lowCoverSpacingLabel
            //
            this._lowCoverSpacingLabel.AutoSize = true;
            this._lowCoverSpacingLabel.Location = new System.Drawing.Point(244, 96);
            this._lowCoverSpacingLabel.Name = "_lowCoverSpacingLabel";
            this._lowCoverSpacingLabel.TabIndex = 16;
            this._lowCoverSpacingLabel.Text = "Spacing (m):";
            //
            // _lowCoverSpacing
            //
            this._lowCoverSpacing.DecimalPlaces = 1;
            this._lowCoverSpacing.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this._lowCoverSpacing.Location = new System.Drawing.Point(330, 92);
            this._lowCoverSpacing.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this._lowCoverSpacing.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this._lowCoverSpacing.Name = "_lowCoverSpacing";
            this._lowCoverSpacing.ValueChanged += new System.EventHandler(this.SearchSettingsChanged);
            this._lowCoverSpacing.Size = new System.Drawing.Size(60, 20);
            this._lowCoverSpacing.TabIndex = 17;
            this._lowCoverSpacing.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // _corpseTraps
            //
            this._corpseTraps.AutoSize = true;
            this._corpseTraps.Checked = true;
            this._corpseTraps.CheckState = System.Windows.Forms.CheckState.Checked;
            this._corpseTraps.Location = new System.Drawing.Point(8, 122);
            this._corpseTraps.Name = "_corpseTraps";
            this._corpseTraps.CheckedChanged += new System.EventHandler(this.MarkupTypesChanged);
            this._corpseTraps.TabIndex = 18;
            this._corpseTraps.Text = "Corpse traps for androids playing dead";
            this._tips.SetToolTip(this._corpseTraps, "Find up to three traps per android playing dead. Traps are placed in the selected destination. Avoid existing markup skips androids with traps within 2 m.");
            //
            // _keepClear
            //
            this._keepClear.AutoSize = true;
            this._keepClear.Checked = true;
            this._keepClear.CheckState = System.Windows.Forms.CheckState.Checked;
            this._keepClear.Location = new System.Drawing.Point(450, 10);
            this._keepClear.Name = "_keepClear";
            this._keepClear.CheckedChanged += new System.EventHandler(this.SearchSettingsChanged);
            this._keepClear.TabIndex = 9;
            this._keepClear.Text = "Avoid existing markup";
            this._tips.SetToolTip(this._keepClear, "Applies to Find Spots. Turning this off can create duplicate placements. Existing markup is never replaced.");
            //
            // _indoors
            //
            this._indoors.AutoSize = true;
            this._indoors.Location = new System.Drawing.Point(450, 38);
            this._indoors.Name = "_indoors";
            this._indoors.CheckedChanged += new System.EventHandler(this.SearchSettingsChanged);
            this._indoors.TabIndex = 10;
            this._indoors.Text = "Indoors only";
            this._tips.SetToolTip(this._indoors, "Leave out floor with no ceiling over it in the collision: for a level whose alien or androids hunt indoors.");
            //
            // _intoCaption
            //
            this._intoCaption.AutoSize = true;
            this._intoCaption.Location = new System.Drawing.Point(8, 160);
            this._intoCaption.Name = "_intoCaption";
            this._intoCaption.TabIndex = 11;
            this._intoCaption.Text = "Destination:";
            //
            // _intoLabel
            //
            this._intoLabel.UseMnemonic = false;
            this._intoLabel.AutoEllipsis = true;
            this._intoLabel.Location = new System.Drawing.Point(110, 160);
            this._intoLabel.Name = "_intoLabel";
            this._intoLabel.Size = new System.Drawing.Size(360, 18);
            this._intoLabel.TabIndex = 12;
            //
            // _useShown
            //
            this._useShown.AutoSize = true;
            this._useShown.Location = new System.Drawing.Point(476, 154);
            this._useShown.Name = "_useShown";
            this._useShown.TabIndex = 13;
            this._useShown.Text = "Use open composite";
            this._useShown.Click += new System.EventHandler(this._useShown_Click);
            //
            // _useRoot
            //
            this._useRoot.AutoSize = true;
            this._useRoot.Location = new System.Drawing.Point(620, 154);
            this._useRoot.Name = "_useRoot";
            this._useRoot.TabIndex = 14;
            this._useRoot.Text = "Use root";
            this._useRoot.Click += new System.EventHandler(this._useRoot_Click);
            //
            // _spots
            //
            this._spots.ShowItemToolTips = true;
            this._spots.CheckBoxes = true;
            this._spots.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this._colNumber,
            this._colKind,
            this._colPosition,
            this._colClearance,
            this._colFacing,
            this._colWall,
            this._colAndroid});
            this._spots.Dock = System.Windows.Forms.DockStyle.Fill;
            this._spots.FullRowSelect = true;
            this._spots.HideSelection = false;
            this._spots.Location = new System.Drawing.Point(0, 282);
            this._spots.Name = "_spots";
            this._spots.Size = new System.Drawing.Size(844, 283);
            this._spots.TabIndex = 0;
            this._spots.View = System.Windows.Forms.View.Details;
            this._spots.ItemChecked += new System.Windows.Forms.ItemCheckedEventHandler(this._spots_ItemChecked);
            //
            // _colNumber
            //
            this._colNumber.Text = "#";
            this._colNumber.Width = 50;
            //
            // _colKind
            //
            this._colKind.Text = "Kind";
            this._colKind.Width = 130;
            //
            // _colPosition
            //
            this._colPosition.Text = "Position (x, y, z)";
            this._colPosition.Width = 174;
            //
            // _colClearance
            //
            this._colClearance.Text = "Clearance";
            this._colClearance.Width = 80;
            //
            // _colFacing
            //
            this._colFacing.Text = "Facing";
            this._colFacing.Width = 70;
            //
            // _colWall
            //
            this._colWall.Text = "Wall / surface";
            this._colWall.Width = 132;
            //
            // _colAndroid
            //
            this._colAndroid.Text = "Android";
            this._colAndroid.Width = 148;
            //
            // _bottomPanel
            //
            this._bottomPanel.Controls.Add(this._status);
            this._bottomPanel.Controls.Add(this._find);
            this._bottomPanel.Controls.Add(this._compare);
            this._bottomPanel.Controls.Add(this._place);
            this._bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._bottomPanel.Location = new System.Drawing.Point(0, 565);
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
            this._status.Text = "Choose markup types and a destination, then use Find Spots to preview placements on the last built navmesh.";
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
            // _compare
            //
            this._compare.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._compare.Location = new System.Drawing.Point(126, 58);
            this._compare.Name = "_compare";
            this._compare.Size = new System.Drawing.Size(190, 28);
            this._compare.TabIndex = 2;
            this._compare.Text = "Compare with Level";
            this._compare.Click += new System.EventHandler(this._compare_Click);
            //
            // _place
            //
            this._place.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._place.Enabled = false;
            this._place.Location = new System.Drawing.Point(676, 58);
            this._place.Name = "_place";
            this._place.Size = new System.Drawing.Size(160, 28);
            this._place.TabIndex = 3;
            this._place.Text = "Place Selected";
            this._place.Click += new System.EventHandler(this._place_Click);
            //
            // AIMarkupWindow
            //
            this.AcceptButton = this._find;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(844, 657);
            this.Controls.Add(this._results);
            this.Controls.Add(this._optionsPanel);
            this.Controls.Add(this._bottomPanel);
            this.MinimumSize = new System.Drawing.Size(790, 576);
            this.Name = "AIMarkupWindow";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AI Markup";
            this._optionsPanel.ResumeLayout(false);
            this._optionsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this._searchSpacing)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._sweepSpacing)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._highCoverSpacing)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._lowCoverSpacing)).EndInit();
            this._bottomPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl _results;
        private System.Windows.Forms.TabPage _overviewPage;
        private System.Windows.Forms.ListView _overview;
        private System.Windows.Forms.ColumnHeader _overviewColumn0;
        private System.Windows.Forms.ColumnHeader _overviewColumn1;
        private System.Windows.Forms.ColumnHeader _overviewColumn2;
        private System.Windows.Forms.ColumnHeader _overviewColumn3;
        private System.Windows.Forms.ColumnHeader _overviewColumn4;
        private System.Windows.Forms.TabPage _spotsPage;
        private System.Windows.Forms.Panel _selectionBar;
        private System.Windows.Forms.Button _all;
        private System.Windows.Forms.Button _none;
        private System.Windows.Forms.Label _selectionCount;
        private System.Windows.Forms.TabPage _comparisonPage;
        private System.Windows.Forms.ListView _comparison;
        private System.Windows.Forms.ColumnHeader _comparisonColumn0;
        private System.Windows.Forms.ColumnHeader _comparisonColumn1;
        private System.Windows.Forms.ColumnHeader _comparisonColumn2;
        private System.Windows.Forms.ColumnHeader _comparisonColumn3;
        private System.Windows.Forms.ColumnHeader _comparisonColumn4;
        private System.Windows.Forms.ColumnHeader _comparisonColumn5;
        private System.Windows.Forms.ColumnHeader _comparisonColumn6;
        private System.Windows.Forms.TextBox _comparisonDetails;
        private System.Windows.Forms.TextBox _summary;
        private System.Windows.Forms.Panel _optionsPanel;
        private System.Windows.Forms.Label _searchSpacingLabel;
        private System.Windows.Forms.NumericUpDown _searchSpacing;
        private System.Windows.Forms.Label _sweepSpacingLabel;
        private System.Windows.Forms.NumericUpDown _sweepSpacing;
        private System.Windows.Forms.Label _highCoverSpacingLabel;
        private System.Windows.Forms.NumericUpDown _highCoverSpacing;
        private System.Windows.Forms.CheckBox _search;
        private System.Windows.Forms.CheckBox _sweep;
        private System.Windows.Forms.CheckBox _highCover;
        private System.Windows.Forms.CheckBox _lowCover;
        private System.Windows.Forms.Label _lowCoverSpacingLabel;
        private System.Windows.Forms.NumericUpDown _lowCoverSpacing;
        private System.Windows.Forms.CheckBox _corpseTraps;
        private System.Windows.Forms.ColumnHeader _colAndroid;
        private System.Windows.Forms.CheckBox _keepClear;
        private System.Windows.Forms.CheckBox _indoors;
        private System.Windows.Forms.Label _intoCaption;
        private System.Windows.Forms.Label _intoLabel;
        private System.Windows.Forms.Button _useShown;
        private System.Windows.Forms.Button _useRoot;
        private System.Windows.Forms.ListView _spots;
        private System.Windows.Forms.ColumnHeader _colNumber;
        private System.Windows.Forms.ColumnHeader _colKind;
        private System.Windows.Forms.ColumnHeader _colPosition;
        private System.Windows.Forms.ColumnHeader _colClearance;
        private System.Windows.Forms.ColumnHeader _colFacing;
        private System.Windows.Forms.ColumnHeader _colWall;
        private System.Windows.Forms.Panel _bottomPanel;
        private System.Windows.Forms.Label _status;
        private System.Windows.Forms.Button _find;
        private System.Windows.Forms.Button _compare;
        private System.Windows.Forms.Button _place;
        private System.Windows.Forms.ToolTip _tips;
    }
}
