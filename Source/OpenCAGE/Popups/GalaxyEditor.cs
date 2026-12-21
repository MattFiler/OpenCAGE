using CATHODE;
using CATHODE.Scripting;
using OpenCAGE.Popups.Base;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Windows.Forms;
using AssetKind = CathodeLib.AssetModificationInfoTable.AssetKind;

namespace OpenCAGE.Popups
{
    public partial class GalaxyEditor : OCGalleryWindow
    {
        public GalaxyEditor() : base(WindowClosesOn.COMMANDS_RELOAD)
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            OpenCAGE.Popups.Base.BaseWindow.EnableDocumentation(this, "https://opencage.co.uk/docs/galaxy-editor/");
            SetupGridColumns();

            gridEntries.CellBeginEdit += GridEntries_CellBeginEdit;
            gridEntries.CellEndEdit += GridEntries_CellEndEdit;
            gridEntries.CellValidating += GridEntries_CellValidating;
            this.FormClosing += GalaxyEditor_FormClosing;

            AddSkyButton();
            LoadFromDefinition();
        }

        /* "Sky and Outdoor Lighting..." beside Generate Galaxy: the level's sky dome and outdoor sun / fill / bounce (SkyAndSunWindow) */
        private void AddSkyButton()
        {
            Button sky = new Theming.OCButton()
            {
                Text = "Sky and Outdoor Lighting...",
                Anchor = btnSave.Anchor,
                UseVisualStyleBackColor = true,
            };
            sky.Size = new Size(Math.Max(btnSave.Width, sky.PreferredSize.Width + 12), btnSave.Height);
            sky.Location = new Point(btnSave.Left - sky.Width - 6, btnSave.Top);
            Controls.Add(sky);
            sky.Click += (s, e) => SkyAndSunWindow.Open();
            ToolTip tip = new ToolTip();
            tip.SetToolTip(sky, "Give the level a sky dome from a panorama picture, and light an outdoor area with a sun, sky fill and bounce");
            Disposed += (s, e) => tip.Dispose();
            Theming.ThemeManager.ApplyCurrent(sky);
        }

        private void GalaxyEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            gridEntries.CellBeginEdit -= GridEntries_CellBeginEdit;
            gridEntries.CellEndEdit -= GridEntries_CellEndEdit;
            gridEntries.CellValidating -= GridEntries_CellValidating;
            this.FormClosing -= GalaxyEditor_FormClosing;
        }

        //What the cell said when editing it began: an edit that leaves it saying the same changed nothing
        private string _cellBeforeEdit;
        private void GridEntries_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            _cellBeforeEdit = e.RowIndex < 0 || e.ColumnIndex < 0 ? null : gridEntries.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();
        }

        private void SetupGridColumns()
        {
            gridEntries.AllowUserToAddRows = false;
            gridEntries.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridEntries.MultiSelect = false;
            gridEntries.RowHeadersVisible = true;
            gridEntries.Columns.Clear();
            gridEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "Frequency", HeaderText = "Frequency", Width = 70 });
            gridEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "MinSize", HeaderText = "Min Size", Width = 70 });
            gridEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaxSize", HeaderText = "Max Size", Width = 70 });
            gridEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "MinIntensity", HeaderText = "Min Intensity", Width = 85 });
            gridEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "MaxIntensity", HeaderText = "Max Intensity", Width = 85 });
            gridEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "R", HeaderText = "R (0-1)", Width = 55 });
            gridEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "G", HeaderText = "G (0-1)", Width = 55 });
            gridEntries.Columns.Add(new DataGridViewTextBoxColumn { Name = "B", HeaderText = "B (0-1)", Width = 55 });
        }

        private void LoadFromDefinition()
        {
            textBoxName.Text = Content.Level.GalaxyDefinition?.Name ?? "";
            numericUpDown1.Value = Content.Level.GalaxyDefinition != null ? Math.Min((decimal)Content.Level.GalaxyDefinition.StarCount, numericUpDown1.Maximum) : 0;

            gridEntries.Rows.Clear();
            if (Content.Level.GalaxyDefinition?.Entries == null) return;
            foreach (var entry in Content.Level.GalaxyDefinition.Entries)
            {
                gridEntries.Rows.Add(
                    entry.Frequency.ToString("G4"),
                    entry.MinSize.ToString("G4"),
                    entry.MaxSize.ToString("G4"),
                    entry.MinIntensity.ToString("G4"),
                    entry.MaxIntensity.ToString("G4"),
                    entry.Colour.X.ToString("G4"),
                    entry.Colour.Y.ToString("G4"),
                    entry.Colour.Z.ToString("G4"));
            }
        }

        private void GridEntries_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string col = gridEntries.Columns[e.ColumnIndex].Name;
            string raw = e.FormattedValue?.ToString()?.Trim();
            if (string.IsNullOrEmpty(raw))
            {
                e.Cancel = true;
                gridEntries.Rows[e.RowIndex].ErrorText = "Value is required.";
                return;
            }
            if (!float.TryParse(raw, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float value))
            {
                e.Cancel = true;
                gridEntries.Rows[e.RowIndex].ErrorText = "Must be a number.";
                return;
            }
            if (float.IsNaN(value) || float.IsInfinity(value))
            {
                e.Cancel = true;
                gridEntries.Rows[e.RowIndex].ErrorText = "Value must be finite.";
                return;
            }
            string rangeError = GetRangeError(col, value);
            if (rangeError != null)
            {
                e.Cancel = true;
                gridEntries.Rows[e.RowIndex].ErrorText = rangeError;
                return;
            }
            gridEntries.Rows[e.RowIndex].ErrorText = null;
        }

        private static string GetRangeError(string columnName, float value)
        {
            switch (columnName)
            {
                case "Frequency":
                    if (value < 0f || value > 10000f) return "Frequency must be between 0 and 10000.";
                    break;
                case "MinSize":
                case "MaxSize":
                    if (value < 0f || value > 10f) return "Size must be between 0 and 10 (radians).";
                    break;
                case "MinIntensity":
                case "MaxIntensity":
                    if (value < 0f || value > 1f) return "Intensity must be between 0 and 1.";
                    break;
                case "R":
                case "G":
                case "B":
                    if (value < 0f || value > 1f) return "Colour component must be between 0 and 1.";
                    break;
            }
            return null;
        }

        private void GridEntries_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (Content.Level.GalaxyDefinition?.Entries == null || e.RowIndex < 0 || e.RowIndex >= Content.Level.GalaxyDefinition.Entries.Count) return;
            gridEntries.Rows[e.RowIndex].ErrorText = null;
            //Read back from the cells as they're shown (rounded): only when one was changed, or the rest would lose their precision
            if (e.ColumnIndex >= 0 && gridEntries.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() == _cellBeforeEdit)
                return;
            if (SyncRowToEntry(e.RowIndex))
                EditHistory.AssetChanged(Content.Level, AssetKind.GALAXY, CathodeLib.LevelMerger.StandaloneData[6]);
        }

        //True if the entry changed
        private bool SyncRowToEntry(int rowIndex)
        {
            if (Content.Level.GalaxyDefinition.Entries == null || rowIndex < 0 || rowIndex >= Content.Level.GalaxyDefinition.Entries.Count || rowIndex >= gridEntries.Rows.Count) return false;
            var row = gridEntries.Rows[rowIndex];
            var entry = Content.Level.GalaxyDefinition.Entries[rowIndex];
            float parse(string col, float def)
            {
                return float.TryParse(row.Cells[col].Value?.ToString(), out float f) ? f : def;
            }
            var before = (entry.Frequency, entry.MinSize, entry.MaxSize, entry.MinIntensity, entry.MaxIntensity, entry.Colour);
            entry.Frequency = parse("Frequency", 1f);
            entry.MinSize = parse("MinSize", 0f);
            entry.MaxSize = parse("MaxSize", 0.001f);
            entry.MinIntensity = parse("MinIntensity", 0.5f);
            entry.MaxIntensity = parse("MaxIntensity", 1f);
            entry.Colour = new Vector3(
                parse("R", 1f),
                parse("G", 1f),
                parse("B", 1f));
            return before != (entry.Frequency, entry.MinSize, entry.MaxSize, entry.MinIntensity, entry.MaxIntensity, entry.Colour);
        }

        private void btnAddEntry_Click(object sender, EventArgs e)
        {
            if (Content.Level.GalaxyDefinition.Entries == null) return;
            var template = new GalaxyDefinition.StarTemplate
            {
                Frequency = 1f,
                MinSize = 0f,
                MaxSize = 0.001f,
                MinIntensity = 0.5f,
                MaxIntensity = 1f,
                Colour = new Vector3(1f, 1f, 1f)
            };
            Content.Level.GalaxyDefinition.Entries.Add(template);
            EditHistory.AssetChanged(Content.Level, AssetKind.GALAXY, CathodeLib.LevelMerger.StandaloneData[6]);
            gridEntries.Rows.Add(
                template.Frequency.ToString("G4"),
                template.MinSize.ToString("G4"),
                template.MaxSize.ToString("G4"),
                template.MinIntensity.ToString("G4"),
                template.MaxIntensity.ToString("G4"),
                template.Colour.X.ToString("G4"),
                template.Colour.Y.ToString("G4"),
                template.Colour.Z.ToString("G4"));
        }

        private void btnRemoveEntry_Click(object sender, EventArgs e)
        {
            if (Content.Level.GalaxyDefinition.Entries == null) return;
            int idx = gridEntries.SelectedCells.Count > 0 ? gridEntries.SelectedCells[0].RowIndex : -1;
            if (idx < 0 || idx >= Content.Level.GalaxyDefinition.Entries.Count) return;
            Content.Level.GalaxyDefinition.Entries.RemoveAt(idx);
            EditHistory.AssetChanged(Content.Level, AssetKind.GALAXY, CathodeLib.LevelMerger.StandaloneData[6]);
            gridEntries.Rows.RemoveAt(idx);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < gridEntries.Rows.Count && i < Content.Level.GalaxyDefinition.Entries.Count; i++)
                SyncRowToEntry(i);

            Content.Level.GalaxyDefinition.Name = textBoxName.Text ?? "";
            Content.Level.GalaxyDefinition.StarCount = (int)numericUpDown1.Value;
            //Regenerating replaces the items even when it fails
            EditHistory.AssetChanged(Content.Level, AssetKind.GALAXY, CathodeLib.LevelMerger.StandaloneData[6]);
            EditHistory.AssetChanged(Content.Level, AssetKind.GALAXY, CathodeLib.LevelMerger.StandaloneData[5]);

            if (Content.Level.GalaxyItems.Generate(Content.Level.GalaxyDefinition))
            {
                //The viewport draws the galaxy as its sky; send it the new one rather than wait for a save
                UnityConnection.ViewerResourceSync.ScheduleSync();
                Steam.UnlockAchievement(Steam.Achievements.GALAXY_MODIFIED);
                MessageBox.Show("Successfully regenerated galaxy!", "Galaxy Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
