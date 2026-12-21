namespace OpenCAGE.Popups
{
    partial class AIMarkupWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.Windows.Forms.Label _typesTitle;
        private System.Windows.Forms.Label _spacingTitle;
        private System.Windows.Forms.Label _filtersTitle;
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ImageList _rowHeight;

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
        private OpenCAGE.Theming.OCInputFrame _overviewFrame;
        private OpenCAGE.Theming.OCInputFrame _comparisonFrame;
        private OpenCAGE.Theming.OCInputFrame _spotsFrame;
        private OpenCAGE.Theming.OCInputFrame _comparisonDetailsFrame;
        private OpenCAGE.Theming.OCInputFrame _summaryFrame;
        private OpenCAGE.Theming.OCInputFrame _searchSpacingFrame;
        private OpenCAGE.Theming.OCInputFrame _sweepSpacingFrame;
        private OpenCAGE.Theming.OCInputFrame _highCoverSpacingFrame;
        private OpenCAGE.Theming.OCInputFrame _lowCoverSpacingFrame;

        private void InitializeComponent()
        {
            this._titleBar = new OpenCAGE.Theming.OCTitleBar();
            this._overviewFrame = new OpenCAGE.Theming.OCInputFrame();
            this._comparisonFrame = new OpenCAGE.Theming.OCInputFrame();
            this._spotsFrame = new OpenCAGE.Theming.OCInputFrame();
            this._comparisonDetailsFrame = new OpenCAGE.Theming.OCInputFrame();
            this._summaryFrame = new OpenCAGE.Theming.OCInputFrame();
            this._searchSpacingFrame = new OpenCAGE.Theming.OCInputFrame();
            this._sweepSpacingFrame = new OpenCAGE.Theming.OCInputFrame();
            this._highCoverSpacingFrame = new OpenCAGE.Theming.OCInputFrame();
            this._lowCoverSpacingFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            this._rowHeight = new System.Windows.Forms.ImageList(this.components);
            this._rowHeight.ImageSize = new System.Drawing.Size(1, 28);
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
            this._search = new OpenCAGE.Theming.OCCheckBox();
            this._sweep = new OpenCAGE.Theming.OCCheckBox();
            this._highCover = new OpenCAGE.Theming.OCCheckBox();
            this._lowCover = new OpenCAGE.Theming.OCCheckBox();
            this._lowCoverSpacingLabel = new System.Windows.Forms.Label();
            this._lowCoverSpacing = new System.Windows.Forms.NumericUpDown();
            this._corpseTraps = new OpenCAGE.Theming.OCCheckBox();
            this._keepClear = new OpenCAGE.Theming.OCCheckBox();
            this._indoors = new OpenCAGE.Theming.OCCheckBox();
            this._intoCaption = new System.Windows.Forms.Label();
            this._intoLabel = new System.Windows.Forms.Label();
            this._useShown = new OpenCAGE.Theming.OCButton();
            this._useRoot = new OpenCAGE.Theming.OCButton();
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
            this._find = new OpenCAGE.Theming.OCButton();
            this._compare = new OpenCAGE.Theming.OCButton();
            this._place = new OpenCAGE.Theming.OCButton();
            this._typesTitle = new System.Windows.Forms.Label();
            this._spacingTitle = new System.Windows.Forms.Label();
            this._filtersTitle = new System.Windows.Forms.Label();
            this._tips = new System.Windows.Forms.ToolTip(this.components);
            this._optionsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._searchSpacing)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._sweepSpacing)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._highCoverSpacing)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._lowCoverSpacing)).BeginInit();
            this._bottomPanel.SuspendLayout();
            this._overviewFrame.SuspendLayout();
            this._comparisonFrame.SuspendLayout();
            this._spotsFrame.SuspendLayout();
            this._comparisonDetailsFrame.SuspendLayout();
            this._summaryFrame.SuspendLayout();
            this._searchSpacingFrame.SuspendLayout();
            this._sweepSpacingFrame.SuspendLayout();
            this._highCoverSpacingFrame.SuspendLayout();
            this._lowCoverSpacingFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // _results
            //
            this._results.ItemSize = new System.Drawing.Size(172, 38);
            this._results.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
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
            // _overviewFrame
            this._overviewFrame.Name = "_overviewFrame";
            this._overviewFrame.TabIndex = 0;
            this._overviewFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this._overviewFrame.Padding = new System.Windows.Forms.Padding(6);
            this._overview.Dock = System.Windows.Forms.DockStyle.Fill;
            this._overviewFrame.Controls.Add(this._overview);
            this._overviewPage.Controls.Add(this._overviewFrame);
            // _summaryFrame
            this._summaryFrame.Name = "_summaryFrame";
            this._summaryFrame.TabIndex = 2;
            this._summaryFrame.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._summaryFrame.Size = new System.Drawing.Size(844, 68);
            this._summaryFrame.Padding = new System.Windows.Forms.Padding(6);
            this._summary.Dock = System.Windows.Forms.DockStyle.Fill;
            this._summaryFrame.Controls.Add(this._summary);
            this._overviewPage.Controls.Add(this._summaryFrame);
            this._overviewPage.Text = "Current level";
            this._overviewPage.Padding = new System.Windows.Forms.Padding(6);
            //
            // _overview
            //
            this._overview.Name = "_overview";
            this._overview.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._overview.SmallImageList = this._rowHeight;
            this._overview.FullRowSelect = true;
            this._overview.Resize += new System.EventHandler(this.TableResize);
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
            this._overviewColumn1.Width = 110;
            //
            // _overviewColumn2
            //
            this._overviewColumn2.Name = "_overviewColumn2";
            this._overviewColumn2.Text = "User placed";
            this._overviewColumn2.Width = 125;
            //
            // _overviewColumn3
            //
            this._overviewColumn3.Name = "_overviewColumn3";
            this._overviewColumn3.Text = "Median spacing";
            this._overviewColumn3.Width = 148;
            //
            // _overviewColumn4
            //
            this._overviewColumn4.Name = "_overviewColumn4";
            this._overviewColumn4.Text = "Off navmesh";
            this._overviewColumn4.Width = 134;
            //
            // _spotsPage
            //
            this._spotsPage.Name = "_spotsPage";
            // _spotsFrame
            this._spotsFrame.Name = "_spotsFrame";
            this._spotsFrame.TabIndex = 0;
            this._spotsFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this._spotsFrame.Padding = new System.Windows.Forms.Padding(6);
            this._spots.Dock = System.Windows.Forms.DockStyle.Fill;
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
            // _comparisonPage
            //
            this._comparisonPage.Name = "_comparisonPage";
            // _comparisonFrame
            this._comparisonFrame.Name = "_comparisonFrame";
            this._comparisonFrame.TabIndex = 0;
            this._comparisonFrame.Dock = System.Windows.Forms.DockStyle.Fill;
            this._comparisonFrame.Padding = new System.Windows.Forms.Padding(6);
            this._comparison.Dock = System.Windows.Forms.DockStyle.Fill;
            this._comparisonFrame.Controls.Add(this._comparison);
            this._comparisonPage.Controls.Add(this._comparisonFrame);
            // _comparisonDetailsFrame
            this._comparisonDetailsFrame.Name = "_comparisonDetailsFrame";
            this._comparisonDetailsFrame.TabIndex = 0;
            this._comparisonDetailsFrame.Dock = System.Windows.Forms.DockStyle.Bottom;
            this._comparisonDetailsFrame.Size = new System.Drawing.Size(810, 76);
            this._comparisonDetailsFrame.Padding = new System.Windows.Forms.Padding(6);
            this._comparisonDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this._comparisonDetailsFrame.Controls.Add(this._comparisonDetails);
            this._comparisonPage.Controls.Add(this._comparisonDetailsFrame);
            this._comparisonPage.Text = "Comparison";
            this._comparisonPage.Padding = new System.Windows.Forms.Padding(6);
            //
            // _comparison
            //
            this._comparison.Name = "_comparison";
            this._comparison.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._comparison.SmallImageList = this._rowHeight;
            this._comparison.FullRowSelect = true;
            this._comparison.Resize += new System.EventHandler(this.TableResize);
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
            this._comparisonDetails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._comparisonDetails.Multiline = true;
            this._comparisonDetails.ReadOnly = true;
            this._comparisonDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._comparisonDetails.Text = "Compare with Level simulates spots near existing markup with avoidance off. It does not change the level or your proposed spots.";
            //
            // _summary
            //
            this._summary.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._summary.Multiline = true;
            this._summary.Name = "_summary";
            this._summary.ReadOnly = true;
            this._summary.ScrollBars = System.Windows.Forms.ScrollBars.None;
            //
            // _optionsPanel
            //
            this._optionsPanel.Controls.Add(this._searchSpacingLabel);
            // _searchSpacingFrame
            this._searchSpacingFrame.Name = "_searchSpacingFrame";
            this._searchSpacingFrame.TabIndex = 1;
            this._searchSpacingFrame.Location = new System.Drawing.Point(290, 36);
            this._searchSpacingFrame.Size = new System.Drawing.Size(78, 29);
            this._searchSpacing.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._searchSpacingFrame.Controls.Add(this._searchSpacing);
            this._optionsPanel.Controls.Add(this._searchSpacingFrame);
            this._optionsPanel.Controls.Add(this._sweepSpacingLabel);
            // _sweepSpacingFrame
            this._sweepSpacingFrame.Name = "_sweepSpacingFrame";
            this._sweepSpacingFrame.TabIndex = 3;
            this._sweepSpacingFrame.Location = new System.Drawing.Point(290, 67);
            this._sweepSpacingFrame.Size = new System.Drawing.Size(78, 29);
            this._sweepSpacing.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._sweepSpacingFrame.Controls.Add(this._sweepSpacing);
            this._optionsPanel.Controls.Add(this._sweepSpacingFrame);
            this._optionsPanel.Controls.Add(this._highCoverSpacingLabel);
            // _highCoverSpacingFrame
            this._highCoverSpacingFrame.Name = "_highCoverSpacingFrame";
            this._highCoverSpacingFrame.TabIndex = 5;
            this._highCoverSpacingFrame.Location = new System.Drawing.Point(290, 98);
            this._highCoverSpacingFrame.Size = new System.Drawing.Size(78, 29);
            this._highCoverSpacing.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._highCoverSpacingFrame.Controls.Add(this._highCoverSpacing);
            this._optionsPanel.Controls.Add(this._highCoverSpacingFrame);
            this._optionsPanel.Controls.Add(this._search);
            this._optionsPanel.Controls.Add(this._sweep);
            this._optionsPanel.Controls.Add(this._highCover);
            this._optionsPanel.Controls.Add(this._lowCover);
            this._optionsPanel.Controls.Add(this._lowCoverSpacingLabel);
            // _lowCoverSpacingFrame
            this._lowCoverSpacingFrame.Name = "_lowCoverSpacingFrame";
            this._lowCoverSpacingFrame.TabIndex = 7;
            this._lowCoverSpacingFrame.Location = new System.Drawing.Point(290, 129);
            this._lowCoverSpacingFrame.Size = new System.Drawing.Size(78, 29);
            this._lowCoverSpacing.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._lowCoverSpacingFrame.Controls.Add(this._lowCoverSpacing);
            this._optionsPanel.Controls.Add(this._lowCoverSpacingFrame);
            this._optionsPanel.Controls.Add(this._corpseTraps);
            this._optionsPanel.Controls.Add(this._keepClear);
            this._optionsPanel.Controls.Add(this._indoors);
            this._optionsPanel.Controls.Add(this._intoCaption);
            this._optionsPanel.Controls.Add(this._intoLabel);
            this._optionsPanel.Controls.Add(this._useShown);
            this._optionsPanel.Controls.Add(this._useRoot);
            this._optionsPanel.Controls.Add(this._typesTitle);
            this._typesTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._typesTitle.AutoSize = true;
            this._typesTitle.Name = "_typesTitle";
            this._typesTitle.Location = new System.Drawing.Point(18, 14);
            this._typesTitle.Text = "MARKUP TYPE";
            this._optionsPanel.Controls.Add(this._spacingTitle);
            this._spacingTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._spacingTitle.AutoSize = true;
            this._spacingTitle.Name = "_spacingTitle";
            this._spacingTitle.Location = new System.Drawing.Point(289, 14);
            this._spacingTitle.Text = "SPACING";
            this._optionsPanel.Controls.Add(this._filtersTitle);
            this._filtersTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._filtersTitle.AutoSize = true;
            this._filtersTitle.Name = "_filtersTitle";
            this._filtersTitle.Location = new System.Drawing.Point(466, 14);
            this._filtersTitle.Text = "FILTERS";
            this._optionsPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._optionsPanel.Location = new System.Drawing.Point(0, 0);
            this._optionsPanel.Name = "_optionsPanel";
            this._optionsPanel.Padding = new System.Windows.Forms.Padding(8, 6, 8, 0);
            this._optionsPanel.Size = new System.Drawing.Size(866, 202);
            this._optionsPanel.TabIndex = 0;
            //
            // _searchSpacingLabel
            //
            this._searchSpacingLabel.AutoSize = true;
            this._searchSpacingLabel.Location = new System.Drawing.Point(376, 42);
            this._searchSpacingLabel.Name = "_searchSpacingLabel";
            this._searchSpacingLabel.TabIndex = 0;
            this._searchSpacingLabel.Text = "m";
            //
            // _searchSpacing
            //
            this._searchSpacing.DecimalPlaces = 1;
            this._searchSpacing.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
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
            this._searchSpacing.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // _sweepSpacingLabel
            //
            this._sweepSpacingLabel.AutoSize = true;
            this._sweepSpacingLabel.Location = new System.Drawing.Point(376, 73);
            this._sweepSpacingLabel.Name = "_sweepSpacingLabel";
            this._sweepSpacingLabel.TabIndex = 2;
            this._sweepSpacingLabel.Text = "m";
            //
            // _sweepSpacing
            //
            this._sweepSpacing.DecimalPlaces = 1;
            this._sweepSpacing.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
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
            this._sweepSpacing.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // _highCoverSpacingLabel
            //
            this._highCoverSpacingLabel.AutoSize = true;
            this._highCoverSpacingLabel.Location = new System.Drawing.Point(376, 104);
            this._highCoverSpacingLabel.Name = "_highCoverSpacingLabel";
            this._highCoverSpacingLabel.TabIndex = 4;
            this._highCoverSpacingLabel.Text = "m";
            //
            // _highCoverSpacing
            //
            this._highCoverSpacing.DecimalPlaces = 1;
            this._highCoverSpacing.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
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
            this._highCoverSpacing.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // _search
            //
            this._search.AutoSize = false;
            this._search.Checked = true;
            this._search.CheckState = System.Windows.Forms.CheckState.Checked;
            this._search.Location = new System.Drawing.Point(18, 39);
            this._search.Size = new System.Drawing.Size(238, 24);
            this._search.Name = "_search";
            this._search.CheckedChanged += new System.EventHandler(this.MarkupTypesChanged);
            this._search.TabIndex = 0;
            this._search.Text = "Search jobs";
            this._tips.SetToolTip(this._search, "Spots an NPC that has lost its target searches at (the alien\'s systematic search).");
            //
            // _sweep
            //
            this._sweep.AutoSize = false;
            this._sweep.Checked = true;
            this._sweep.CheckState = System.Windows.Forms.CheckState.Checked;
            this._sweep.Location = new System.Drawing.Point(18, 70);
            this._sweep.Size = new System.Drawing.Size(238, 24);
            this._sweep.Name = "_sweep";
            this._sweep.CheckedChanged += new System.EventHandler(this.MarkupTypesChanged);
            this._sweep.TabIndex = 2;
            this._sweep.Text = "Area sweep jobs";
            this._tips.SetToolTip(this._sweep, "Spots an NPC sweeps over while it hunts (the alien stalking).");
            //
            // _highCover
            //
            this._highCover.AutoSize = false;
            this._highCover.Location = new System.Drawing.Point(18, 101);
            this._highCover.Size = new System.Drawing.Size(238, 24);
            this._highCover.Name = "_highCover";
            this._highCover.CheckedChanged += new System.EventHandler(this.MarkupTypesChanged);
            this._highCover.TabIndex = 4;
            this._highCover.Text = "High melee cover";
            this._tips.SetToolTip(this._highCover, "Where an android grabs the player and throws them against a wall: only levels with androids need it.");
            //
            // _lowCover
            //
            this._lowCover.AutoSize = false;
            this._lowCover.Location = new System.Drawing.Point(18, 132);
            this._lowCover.Size = new System.Drawing.Size(238, 24);
            this._lowCover.Name = "_lowCover";
            this._lowCover.CheckedChanged += new System.EventHandler(this.MarkupTypesChanged);
            this._lowCover.TabIndex = 6;
            this._lowCover.Text = "Low melee cover";
            this._tips.SetToolTip(this._lowCover, "Where an android grabs the player and throws them onto a desk, bed or counter: only levels with androids need it.");
            //
            // _lowCoverSpacingLabel
            //
            this._lowCoverSpacingLabel.AutoSize = true;
            this._lowCoverSpacingLabel.Location = new System.Drawing.Point(376, 135);
            this._lowCoverSpacingLabel.Name = "_lowCoverSpacingLabel";
            this._lowCoverSpacingLabel.TabIndex = 16;
            this._lowCoverSpacingLabel.Text = "m";
            //
            // _lowCoverSpacing
            //
            this._lowCoverSpacing.DecimalPlaces = 1;
            this._lowCoverSpacing.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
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
            this._lowCoverSpacing.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // _corpseTraps
            //
            this._corpseTraps.AutoSize = false;
            this._corpseTraps.Checked = true;
            this._corpseTraps.CheckState = System.Windows.Forms.CheckState.Checked;
            this._corpseTraps.Location = new System.Drawing.Point(18, 163);
            this._corpseTraps.Size = new System.Drawing.Size(238, 24);
            this._corpseTraps.Name = "_corpseTraps";
            this._corpseTraps.CheckedChanged += new System.EventHandler(this.MarkupTypesChanged);
            this._corpseTraps.TabIndex = 8;
            this._corpseTraps.Text = "Corpse traps for androids playing dead";
            this._tips.SetToolTip(this._corpseTraps, "Find up to three traps per android playing dead. Traps are placed in the selected destination. Avoid existing markup skips androids with traps within 2 m.");
            //
            // _keepClear
            //
            this._keepClear.AutoSize = false;
            this._keepClear.Checked = true;
            this._keepClear.CheckState = System.Windows.Forms.CheckState.Checked;
            this._keepClear.Location = new System.Drawing.Point(466, 39);
            this._keepClear.Size = new System.Drawing.Size(290, 24);
            this._keepClear.Name = "_keepClear";
            this._keepClear.CheckedChanged += new System.EventHandler(this.SearchSettingsChanged);
            this._keepClear.TabIndex = 9;
            this._keepClear.Text = "Avoid existing markup";
            this._tips.SetToolTip(this._keepClear, "Applies to Find Spots. Turning this off can create duplicate placements. Existing markup is never replaced.");
            //
            // _indoors
            //
            this._indoors.AutoSize = false;
            this._indoors.Location = new System.Drawing.Point(466, 70);
            this._indoors.Size = new System.Drawing.Size(290, 24);
            this._indoors.Name = "_indoors";
            this._indoors.CheckedChanged += new System.EventHandler(this.SearchSettingsChanged);
            this._indoors.TabIndex = 10;
            this._indoors.Text = "Indoors only";
            this._tips.SetToolTip(this._indoors, "Leave out floor with no ceiling over it in the collision: for a level whose alien or androids hunt indoors.");
            //
            // _intoCaption
            //
            this._intoCaption.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this._intoCaption.AutoSize = true;
            this._intoCaption.Location = new System.Drawing.Point(466, 101);
            this._intoCaption.Name = "_intoCaption";
            this._intoCaption.TabIndex = 11;
            this._intoCaption.Text = "DESTINATION";
            //
            // _intoLabel
            //
            this._intoLabel.UseMnemonic = false;
            this._intoLabel.AutoEllipsis = true;
            this._intoLabel.Location = new System.Drawing.Point(466, 124);
            this._intoLabel.Name = "_intoLabel";
            this._intoLabel.Size = new System.Drawing.Size(334, 21);
            this._intoLabel.TabIndex = 12;
            //
            // _useShown
            //
            this._useShown.AutoSize = false;
            this._useShown.Location = new System.Drawing.Point(465, 150);
            this._useShown.Size = new System.Drawing.Size(168, 32);
            this._useShown.Name = "_useShown";
            this._useShown.TabIndex = 11;
            this._useShown.Text = "Use open composite";
            this._useShown.Click += new System.EventHandler(this._useShown_Click);
            //
            // _useRoot
            //
            this._useRoot.AutoSize = false;
            this._useRoot.Location = new System.Drawing.Point(641, 150);
            this._useRoot.Size = new System.Drawing.Size(106, 32);
            this._useRoot.Name = "_useRoot";
            this._useRoot.TabIndex = 12;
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
            this._spots.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this._spots.SmallImageList = this._rowHeight;
            this._spots.FullRowSelect = true;
            this._spots.Resize += new System.EventHandler(this.TableResize);
            this._spots.HideSelection = false;
            this._spots.Name = "_spots";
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
            this._bottomPanel.Size = new System.Drawing.Size(866, 92);
            this._bottomPanel.TabIndex = 3;
            this._optionsPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.OptionsPaint);
            //
            // _status
            //
            this._status.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this._status.Location = new System.Drawing.Point(18, 6);
            this._status.Name = "_status";
            this._status.Size = new System.Drawing.Size(830, 38);
            this._status.UseMnemonic = false;
            this._status.TabIndex = 0;
            this._status.Text = "Find Spots previews placements on the last built navmesh. Review the spots before placing them.";
            //
            // _find
            //
            this._find.Primary = true;
            this._find.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._find.Location = new System.Drawing.Point(16, 46);
            this._find.Size = new System.Drawing.Size(132, 34);
            this._find.Name = "_find";
            this._find.TabIndex = 1;
            this._find.Text = "Find Spots";
            this._find.Click += new System.EventHandler(this._find_Click);
            //
            // _compare
            //
            this._compare.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this._compare.Location = new System.Drawing.Point(155, 46);
            this._compare.Size = new System.Drawing.Size(178, 34);
            this._compare.Name = "_compare";
            this._compare.TabIndex = 2;
            this._compare.Text = "Compare with Level";
            this._compare.Click += new System.EventHandler(this._compare_Click);
            //
            // _place
            //
            this._place.Primary = true;
            this._place.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this._place.Enabled = false;
            this._place.Location = new System.Drawing.Point(666, 46);
            this._place.Size = new System.Drawing.Size(184, 34);
            this._place.Name = "_place";
            this._place.TabIndex = 3;
            this._place.Text = "Place Selected";
            this._place.Click += new System.EventHandler(this._place_Click);
            //
            // AIMarkupWindow
            //
            this.AcceptButton = this._find;
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(866, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(866, 712);
            this.Controls.Add(this._results);
            this.Controls.Add(this._optionsPanel);
            this.Controls.Add(this._bottomPanel);
            this.Controls.Add(this._titleBar);
            this.MinimumSize = new System.Drawing.Size(842, 629);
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
            this._overviewFrame.ResumeLayout(false);
            this._overviewFrame.PerformLayout();
            this._comparisonFrame.ResumeLayout(false);
            this._comparisonFrame.PerformLayout();
            this._spotsFrame.ResumeLayout(false);
            this._spotsFrame.PerformLayout();
            this._comparisonDetailsFrame.ResumeLayout(false);
            this._comparisonDetailsFrame.PerformLayout();
            this._summaryFrame.ResumeLayout(false);
            this._summaryFrame.PerformLayout();
            this._searchSpacingFrame.ResumeLayout(false);
            this._searchSpacingFrame.PerformLayout();
            this._sweepSpacingFrame.ResumeLayout(false);
            this._sweepSpacingFrame.PerformLayout();
            this._highCoverSpacingFrame.ResumeLayout(false);
            this._highCoverSpacingFrame.PerformLayout();
            this._lowCoverSpacingFrame.ResumeLayout(false);
            this._lowCoverSpacingFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;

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
        private OpenCAGE.Theming.OCCheckBox _search;
        private OpenCAGE.Theming.OCCheckBox _sweep;
        private OpenCAGE.Theming.OCCheckBox _highCover;
        private OpenCAGE.Theming.OCCheckBox _lowCover;
        private System.Windows.Forms.Label _lowCoverSpacingLabel;
        private System.Windows.Forms.NumericUpDown _lowCoverSpacing;
        private OpenCAGE.Theming.OCCheckBox _corpseTraps;
        private System.Windows.Forms.ColumnHeader _colAndroid;
        private OpenCAGE.Theming.OCCheckBox _keepClear;
        private OpenCAGE.Theming.OCCheckBox _indoors;
        private System.Windows.Forms.Label _intoCaption;
        private System.Windows.Forms.Label _intoLabel;
        private OpenCAGE.Theming.OCButton _useShown;
        private OpenCAGE.Theming.OCButton _useRoot;
        private System.Windows.Forms.ListView _spots;
        private System.Windows.Forms.ColumnHeader _colNumber;
        private System.Windows.Forms.ColumnHeader _colKind;
        private System.Windows.Forms.ColumnHeader _colPosition;
        private System.Windows.Forms.ColumnHeader _colClearance;
        private System.Windows.Forms.ColumnHeader _colFacing;
        private System.Windows.Forms.ColumnHeader _colWall;
        private System.Windows.Forms.Panel _bottomPanel;
        private System.Windows.Forms.Label _status;
        private OpenCAGE.Theming.OCButton _find;
        private OpenCAGE.Theming.OCButton _compare;
        private OpenCAGE.Theming.OCButton _place;
        private System.Windows.Forms.ToolTip _tips;
    }
}
