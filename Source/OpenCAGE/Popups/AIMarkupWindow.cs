using CATHODE;
using CATHODE.Scripting;
using CathodeLib;
using OpenCAGE.MCP;
using OpenCAGE.Theming;
using OpenCAGE.Popups.Base;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace OpenCAGE.Popups
{
    /// <summary>
    /// Utilities > Place AI Markup: finds spots on the navmesh for retail's search and area sweep jobs, melee cover and corpse traps (<see cref="AIMarkup.Propose"/>),
    /// places the ticked ones as one undo step, and compares the tool with a level's own markup. Importing the composites is not undoable.
    /// </summary>
    internal partial class AIMarkupWindow : OCGalleryWindow
    {
        private static AIMarkupWindow _open;

        private Composite _into;

        public AIMarkupWindow() : base(WindowClosesOn.COMMANDS_RELOAD)
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            Icon = SharedFormIcon.Icon;
            StayAboveEditor = true;
            BaseWindow.EnableDocumentation(this, "https://opencage.co.uk/docs/ai-markup/");

            _searchSpacing.Value = (decimal)AIMarkup.SearchJob.Spacing;
            _sweepSpacing.Value = (decimal)AIMarkup.AreaSweepJob.Spacing;
            _highCoverSpacing.Value = (decimal)AIMarkup.HighCover.Spacing;
            _lowCoverSpacing.Value = (decimal)AIMarkup.LowCover.Spacing;

            _status.TextChanged += (s, e) => _tips.SetToolTip(_status, _status.Text);
            Theming.ThemeManager.ApplyCurrent(this);
            MarkupTypesChanged(this, EventArgs.Empty);
            SetInto(null);
            Summarise();
            UpdateButtons();
        }

        private bool HasMarkupType => _search.Checked || _sweep.Checked || _highCover.Checked || _lowCover.Checked;

        private void MarkupTypesChanged(object sender, EventArgs e)
        {
            SetSpacing(_searchSpacing, _searchSpacingLabel, _search.Checked);
            SetSpacing(_sweepSpacing, _sweepSpacingLabel, _sweep.Checked);
            SetSpacing(_highCoverSpacing, _highCoverSpacingLabel, _highCover.Checked);
            SetSpacing(_lowCoverSpacing, _lowCoverSpacingLabel, _lowCover.Checked);
            _find.Enabled = _compare.Enabled = HasMarkupType || _corpseTraps.Checked;
            _useRoot.Enabled = _useShown.Enabled = _find.Enabled;
            SearchSettingsChanged(sender, e);
        }

        private static void SetSpacing(NumericUpDown spacing, Label label, bool enabled)
        {
            spacing.Enabled = enabled;
            label.ForeColor = enabled ? OCStyle.Muted : SystemColors.GrayText;
        }

        private bool _previewOutdated;
        private bool _hasComparison;

        private void SearchSettingsChanged(object sender, EventArgs e)
        {
            if (sender != _keepClear && _hasComparison)
            {
                _hasComparison = false;
                _comparison.Items.Clear();
                _comparisonDetails.Text = "Settings changed. Run Compare with Level again.";
            }
            _emptyMessage = "Use Find Spots to search.";
            if (_spots.Items.Count > 0)
            {
                _previewOutdated = true;
                _status.Text = "Search settings changed. Run Find Spots again before placing markup.";
            }
            UpdateButtons();
        }

        private static string KindName(MarkupKind kind)
        {
            if (kind == AIMarkup.SearchJob) return "Search jobs";
            if (kind == AIMarkup.AreaSweepJob) return "Area sweeps";
            if (kind == AIMarkup.HighCover) return "High cover";
            if (kind == AIMarkup.LowCover) return "Low cover";
            return "Corpse traps";
        }

        private static string Metres(double value) => double.IsNaN(value) ? "—" : $"{value:0.##} m";

        private void ComparisonChanged(object sender, EventArgs e)
        {
            if (_comparison.SelectedItems.Count == 0) return;
            MarkupComparison row = (MarkupComparison)_comparison.SelectedItems[0].Tag;
            string scope = row.Kind == AIMarkup.CorpseTrap
                ? $"Androids playing dead: {row.Androids}" + (double.IsNaN(row.MeanNearest) ? "" : $"    Average distance: {row.MeanNearest:0.##} m")
                : $"Area: {row.Area:0} m²    Median spacing: {Metres(row.LevelSpacing)} in level, {Metres(row.OurSpacing)} simulated" +
                  (row.Faces ? "" : $"    Clearance: {Metres(row.LevelClearance)} in level, {Metres(row.OurClearance)} simulated");
            _comparisonDetails.Text = scope + Environment.NewLine +
                $"A match is within {row.Within:0.##} m" + (row.Faces ? " and faces the same way" : "") +
                $". Random placement would match {row.Chance:0%} of existing spots." + Environment.NewLine +
                "F1 combines the percentage of existing spots matched with the percentage of proposed spots matched.";
        }

        private void _useShown_Click(object sender, EventArgs e)
        {
            Composite shown = Singleton.Editor?.CompositeDisplay?.Composite;
            if (shown != null) SetInto(shown);
        }

        private void _useRoot_Click(object sender, EventArgs e) => SetInto(null);
        private void _find_Click(object sender, EventArgs e) => FindSpots();
        private void _compare_Click(object sender, EventArgs e) => CompareWithLevel();
        private void _place_Click(object sender, EventArgs e) => PlaceTicked();
        private void _spots_ItemChecked(object sender, ItemCheckedEventArgs e) => UpdateButtons();

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ThemeManager.ThemeChanged += ApplyStyle;
            Disposed += (s, args) => ThemeManager.ThemeChanged -= ApplyStyle;
            ApplyStyle();
        }

        private void ApplyStyle()
        {
            ThemePainters.DetachTabControl(_results);
            _rowHeight.ImageSize = new Size(1, Math.Min(256, Font.Height + Font.Height * 3 / 4));
            BackColor = _bottomPanel.BackColor = _selectionBar.BackColor = OCStyle.Canvas;
            _optionsPanel.BackColor = OCStyle.Surface;
            foreach (TabPage page in _results.TabPages) page.BackColor = OCStyle.Canvas;
            foreach (Control c in _optionsPanel.Controls)
                if (c is Label || c is CheckBox)
                {
                    c.BackColor = OCStyle.Surface;
                    c.ForeColor = c == _intoLabel ? OCStyle.Text : OCStyle.Muted;
                }
            SetSpacing(_searchSpacing, _searchSpacingLabel, _search.Checked);
            SetSpacing(_sweepSpacing, _sweepSpacingLabel, _sweep.Checked);
            SetSpacing(_highCoverSpacing, _highCoverSpacingLabel, _highCover.Checked);
            SetSpacing(_lowCoverSpacing, _lowCoverSpacingLabel, _lowCover.Checked);
            _status.BackColor = _selectionCount.BackColor = OCStyle.Canvas;
            _status.ForeColor = _selectionCount.ForeColor = OCStyle.Muted;
            foreach (Control container in new Control[] { _optionsPanel, _overviewPage, _comparisonPage, _spotsPage })
                foreach (Control child in container.Controls)
                    if (child is OCInputFrame frame) frame.RefreshStyle();
            Invalidate(true);
        }

        private void TableResize(object sender, EventArgs e)
        {
            var list = (ListView)sender;
            if (list.Columns.Count == 0 || list.ClientSize.Width <= 0) return;
            // Give surplus width to the description, preserving the numeric columns.
            int flexible = list == _spots ? list.Columns.Count - 1 : 0;
            int available = list.ClientSize.Width - 2;
            for (int i = 0; i < list.Columns.Count; i++)
                if (i != flexible) available -= list.Columns[i].Width;
            list.Columns[flexible].Width = Math.Max(9 * Font.Height, available);
        }

        private void OptionsPaint(object sender, PaintEventArgs e)
        {
            int x = (_spacingTitle.Left + _searchSpacing.Width + _filtersTitle.Left) / 2;
            using (var pen = new Pen(OCStyle.Border))
                e.Graphics.DrawLine(pen, x, _typesTitle.Top, x, _corpseTraps.Bottom);
        }

        #region Opening it
        /// <summary>The window (one at a time), shown beside the editor.</summary>
        public static AIMarkupWindow Open()
        {
            if (Singleton.Editor?.CompositeBrowser?.Content?.Level?.Commands == null)
                return null;
            if (_open != null && !_open.IsDisposed)
            {
                _open.Summarise();
                _open.Activate();
                return _open;
            }
            _open = new AIMarkupWindow();
            _open.FormClosed += (s, e) => { if (_open == s) _open = null; };
            if (Singleton.Editor != null) _open.Show(Singleton.Editor); else _open.Show();
            return _open;
        }

        /// <summary>Utilities > Place AI Markup, after the Generate Map Assets item (or the nearest level tool before it, or <paramref name="after"/>).</summary>
        public static void AttachMenu(ToolStripMenuItem after)
        {
            ToolStrip owner = after?.Owner;
            if (owner == null) return;
            ToolStripDropDownItem menu = after.OwnerItem as ToolStripDropDownItem;
            ToolStripMenuItem item = new ToolStripMenuItem("Place AI Markup") { Name = "aiMarkupToolStripMenuItem", ToolTipText = "Give NPCs spots to search at and sweep over, and androids walls and desks to throw the player against: place retail's search jobs, area sweep jobs, melee cover and corpse traps over the navmesh" };
            item.Click += (s, e) => Open();
            int at = owner.Items.IndexOf(after) + 1;
            ToolStripItem anchor = new[] { "mapAssetsToolStripMenuItem", "alienVentsToolStripMenuItem", "levelCheckToolStripMenuItem" }
                .Select(n => owner.Items.Cast<ToolStripItem>().FirstOrDefault(o => o.Name == n)).FirstOrDefault(o => o != null);
            if (anchor != null) at = owner.Items.IndexOf(anchor) + 1;
            owner.Items.Insert(at, item);
            if (menu != null)
                menu.DropDownOpening += (s, e) => item.Enabled = Singleton.Editor?.CompositeBrowser?.Content?.Level?.Commands != null;
        }
        #endregion

        private LevelContent Content => Singleton.Editor?.CompositeBrowser?.Content;

        private void SetInto(Composite composite)
        {
            Commands commands = Content?.Level?.Commands;
            _into = composite == null || commands == null || composite == commands.EntryPoints[0] ? null : composite;
            _intoLabel.Text = _into == null ? "Root (" + (commands?.EntryPoints[0]?.name ?? "?") + ")" : _into.name;
        }

        private MarkupOptions Options()
        {
            MarkupOptions options = new MarkupOptions()
            {
                Search = _search.Checked,
                Sweep = _sweep.Checked,
                HighCover = _highCover.Checked,
                LowCover = _lowCover.Checked,
                CorpseTraps = _corpseTraps.Checked,
                KeepClearOfExisting = _keepClear.Checked,
                IgnoreExistingCorpseTraps = !_keepClear.Checked,
                IndoorsOnly = _indoors.Checked,
                Into = _into,
            };
            options.Spacing[AIMarkup.SearchJob.Key] = (float)_searchSpacing.Value;
            options.Spacing[AIMarkup.AreaSweepJob.Key] = (float)_sweepSpacing.Value;
            options.Spacing[AIMarkup.HighCover.Key] = (float)_highCoverSpacing.Value;
            options.Spacing[AIMarkup.LowCover.Key] = (float)_lowCoverSpacing.Value;
            return options;
        }

        /// <summary>What the level has of each kind.</summary>
        public void Summarise()
        {
            _overview.Items.Clear();
            _summaryFrame.Visible = true;
            Level level = Content?.Level;
            if (level?.Commands == null) { _summary.Text = "No level is open."; return; }
            List<string> lines = new List<string>();
            try
            {
                List<PlacedMarkup> markup = AIMarkup.Survey(level.Commands);
                List<MarkupStanding> standing = AIMarkup.OnNavmesh(level, markup);
                foreach (MarkupKind kind in AIMarkup.Kinds)
                {
                    List<PlacedMarkup> mine = markup.Where(o => o.Kind == kind).ToList();
                    int off = standing.Count(o => o.Markup.Kind == kind && o.OnNavmesh == false);
                    string spacing = mine.Count > 1
                        ? Metres(AIMarkup.MedianSpacing(mine.Select(o => o.Position).ToList())) : "—";
                    _overview.Items.Add(new ListViewItem(new[] { KindName(kind), mine.Count.ToString(),
                        mine.Count(o => o.User).ToString(), spacing, standing.Count == 0 ? "—" : off.ToString() })
                        { ToolTipText = kind.NamePrefix });
                }
                List<AIMarkup.PlacedAndroid> dead = AIMarkup.Androids(level.Commands, markup).Where(o => o.PlaysDead).ToList();
                if (dead.Count != 0)
                {
                    int missing = dead.Count(o => o.Traps == 0);
                    lines.Add(missing == 0 ? $"All {dead.Count} androids playing dead have corpse traps."
                        : $"{missing} of {dead.Count} androids playing dead need corpse traps. " +
                            string.Join(", ", dead.Where(o => o.Traps == 0).Take(4).Select(o => o.Name)) + (missing > 4 ? "…" : ""));
                }
                if (standing.Count == 0 && markup.Count != 0)
                    lines.Add("The level has no navmesh yet: Save & Build with the navmesh baker before finding spots.");
                if (BuildTracker.NeedsBuild)
                    lines.Add("The navmesh predates your changes. Use Save & Build to update it.");
            }
            catch (Exception e)
            {
                lines.Add("Could not read the level's markup: " + e.Message);
            }
            _summary.Text = string.Join(Environment.NewLine, lines);
            _summaryFrame.Visible = lines.Count != 0;
            _summary.ScrollBars = _summary.GetLineFromCharIndex(_summary.TextLength) >= _summary.Height / _summary.Font.Height
                ? ScrollBars.Vertical : ScrollBars.None;
        }

        private void FindSpots()
        {
            LevelContent content = Content;
            if (content?.Level == null) return;
            Cursor = Cursors.WaitCursor;
            _status.Text = "Looking for spots (reading the navmesh" + (_highCover.Checked || _lowCover.Checked || _corpseTraps.Checked ? " and the collision" : "") + ")...";
            _status.Refresh();
            try
            {
                MarkupProposal proposal = AIMarkup.Propose(AIMarkup.EditorCall(), content, Options());
                _previewOutdated = false;
                _emptyMessage = proposal.AllDeadAndroidsHaveTraps && proposal.Spots.Count == 0
                    ? "All androids playing dead already have traps. Untick 'Avoid existing markup' and run Find Spots again."
                    : "No spots found. Try changing the search options.";
                _changingSpots = true;
                _spots.BeginUpdate();
                try
                {
                    _spots.Items.Clear();
                    int n = 1;
                    foreach (MarkupSpot spot in proposal.Spots)
                    {
                        bool melee = spot.Kind == AIMarkup.HighCover || spot.Kind == AIMarkup.LowCover || spot.Kind == AIMarkup.CorpseTrap;
                        bool faces = spot.Kind == AIMarkup.HighCover || spot.Kind == AIMarkup.LowCover;
                        ListViewItem item = new ListViewItem(new[]
                        {
                            (n++).ToString(), KindName(spot.Kind), McpRegion.Format(spot.Position), spot.Clearance.ToString("0.00", CultureInfo.InvariantCulture) + " m",
                            melee ? spot.Yaw.ToString("0", CultureInfo.InvariantCulture) + "°" : "",
                            faces ? spot.Wall.ToString("0.00", CultureInfo.InvariantCulture) + " m" + (spot.Kind == AIMarkup.LowCover ? " (top " + spot.Top.ToString("0.00", CultureInfo.InvariantCulture) + " m up)" : "") : "",
                            spot.Guards ?? "",
                        }) { Tag = spot, Checked = true };
                        _spots.Items.Add(item);
                    }
                }
                finally
                {
                    _spots.EndUpdate();
                    _changingSpots = false;
                }
                _results.SelectedTab = _spotsPage;
                _status.Text = string.Join(", ", AIMarkup.Kinds.Where(o => proposal.Spots.Any(s => s.Kind == o)).Select(o => proposal.Spots.Count(s => s.Kind == o) + " " + KindName(o))) +
                    (proposal.Spots.Count == 0 ? "No spots" : "") + " over " + Math.Round(proposal.Area) + " m² of floor." + (proposal.Notes.Count != 0 ? " " + string.Join(" ", proposal.Notes) : "");
            }
            catch (Exception e)
            {
                _previewOutdated = _spots.Items.Count > 0;
                _emptyMessage = "Search failed. Check the status below.";
                _status.Text = "Could not find spots: " + e.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
                UpdateButtons();
            }
        }

        private void CompareWithLevel()
        {
            LevelContent content = Content;
            if (content?.Level == null) return;
            Cursor = Cursors.WaitCursor;
            _status.Text = "Simulating spots near existing markup...";
            _status.Refresh();
            try
            {
                List<MarkupComparison> results = AIMarkup.Compare(AIMarkup.EditorCall(), content, Options());
                _comparison.Items.Clear();
                foreach (MarkupComparison row in results)
                    _comparison.Items.Add(new ListViewItem(new[] { KindName(row.Kind), row.Level.ToString(), row.Ours.ToString(),
                        $"{row.Within:0.##} m", row.Recall.ToString("0%"), row.Precision.ToString("0%"), row.F1.ToString("0%") })
                        { Tag = row, ToolTipText = row.Summary() });
                _hasComparison = true;
                _results.SelectedTab = _comparisonPage;
                _comparisonDetails.Text = results.Count == 0 ? "No existing markup matches the selected types." : "";
                if (results.Count > 0)
                    _comparison.Items[0].Selected = true;
                _status.Text = "Comparison simulates spots near existing markup with avoidance off. It leaves the Proposed spots list unchanged.";
            }
            catch (Exception e)
            {
                _hasComparison = false;
                _comparison.Items.Clear();
                _comparisonDetails.Text = "Comparison failed. Run Compare with Level again.";
                _status.Text = "Could not compare: " + e.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private string _emptyMessage = "Use Find Spots to search.";
        private bool _changingSpots;

        private void ResultsChanged(object sender, EventArgs e) => UpdateButtons();

        private void SelectSpots(object sender, EventArgs e)
        {
            _changingSpots = true;
            _spots.BeginUpdate();
            try
            {
                foreach (ListViewItem item in _spots.Items)
                    item.Checked = sender == _all;
            }
            finally
            {
                _spots.EndUpdate();
                _changingSpots = false;
                UpdateButtons();
            }
        }

        private void UpdateButtons()
        {
            if (_changingSpots) return;
            int count = _spots.CheckedItems.Count;
            int total = _spots.Items.Count;
            _all.Enabled = count < total;
            _none.Enabled = count > 0;
            _selectionCount.Text = _previewOutdated ? "Previous results. Run Find Spots again." : total == 0 ? _emptyMessage : $"{count} of {total} selected";
            _spotsPage.Text = total == 0 ? "Proposed spots" : $"Proposed spots ({total})";
            _place.Enabled = !_previewOutdated && count > 0 && _results.SelectedTab == _spotsPage;
            _place.Text = count == 0 ? "Place Selected" : $"Place Selected ({count})";
        }

        private void PlaceTicked()
        {
            if (!_place.Enabled) return;
            LevelContent content = Content;
            if (content?.Level == null) return;
            List<MarkupSpot> spots = _spots.CheckedItems.Cast<ListViewItem>().Select(o => o.Tag as MarkupSpot).Where(o => o != null).ToList();
            if (spots.Count == 0) return;
            List<MarkupKind> missing = AIMarkup.Missing(content.Level.Commands, spots.Select(o => o.Kind));
            if (missing.Count != 0 && MessageBox.Show(this, "The level does not have " + string.Join(", ", missing.Select(o => o.Path)) + " yet. It is brought in from " +
                (AIMarkup.SourceFor() ?? "(no level of this install)") + " first, as Import Composites From Level does: that cannot be undone (the markup itself can).\n\nGo ahead?",
                "AI Markup", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            Cursor = Cursors.WaitCursor;
            try
            {
                MarkupPlaced placed = AIMarkup.Place(content, spots, Options(), "", show: true);
                _hasComparison = false;
                _comparison.Items.Clear();
                _comparisonDetails.Text = "Markup placed. Run Compare with Level again.";
                _emptyMessage = "All proposed spots placed.";
                foreach (ListViewItem item in _spots.CheckedItems.Cast<ListViewItem>().ToList()) _spots.Items.Remove(item);
                _status.Text = "Placed " + placed.Names.Count + " in " + EditorUtils.GetCompositeName(placed.Into) + " (Undo takes them out). " + string.Join(" ", placed.Notes);
                Summarise();
            }
            catch (Exception e)
            {
                _status.Text = "Not placed: " + e.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
                UpdateButtons();
            }
        }
    }
}
