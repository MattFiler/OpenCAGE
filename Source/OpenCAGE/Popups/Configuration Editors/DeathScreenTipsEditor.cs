using CATHODE;
using OpenCAGE.Popups;
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml;

namespace OpenCAGE.ConfigEditors
{
    public partial class DeathScreenTipsEditor : OCGalleryWindow
    {
        private readonly string _path = Path.Combine(Singleton.PathToAI, "DATA", "GBL_ITEM.BML");
        private int SelectedIndex => tips.SelectedIndices.Count == 0 ? -1 : tips.SelectedIndices[0];

        public DeathScreenTipsEditor()
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            EnableDocumentation("https://opencage.co.uk/docs/configs/death-screen-tips/");
            CloseOnConfigReset();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            try
            {
                var ids = new AutoCompleteStringCollection();
                ids.AddRange(Singleton.GlobalTextDBs.Values.SelectMany(db => db.Entries.Keys).Distinct().ToArray());
                stringId.AutoCompleteCustomSource = ids;
                Populate(Pool(new BML(_path).Content), 0);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }

        private static XmlElement Pool(XmlDocument doc) =>
            doc?["item_database"]?["global_gameplay_tips"] ??
                throw new InvalidDataException("Could not find global_gameplay_tips in DATA\\GBL_ITEM.BML.");

        private static XmlElement[] Entries(XmlElement pool) =>
            pool.ChildNodes.OfType<XmlElement>().Where(node => node.Name == "global_gameplay_tip").ToArray();

        private static string Preview(string id)
        {
            foreach (var db in Singleton.GlobalTextDBs.Values)
                if (db.Entries.TryGetValue(id, out string text))
                    return text;
            return "No English text found for this ID.";
        }

        private void Populate(XmlElement pool, int select)
        {
            tips.BeginUpdate();
            try
            {
                tips.Items.Clear();
                foreach (var entry in Entries(pool))
                {
                    string id = entry.GetAttribute("string_id");
                    string message = Preview(id);
                    var row = tips.Items.Add(id);
                    row.SubItems.Add(message.Replace('\n', ' ').Replace('\r', ' '));
                    row.ToolTipText = message;
                }
                heading.Text = $"Global tips ({tips.Items.Count})";
                if (tips.Items.Count > 0)
                {
                    var row = tips.Items[Math.Min(select, tips.Items.Count - 1)];
                    row.Selected = true;
                    row.Focused = true;
                }
                else stringId.Clear();
            }
            finally { tips.EndUpdate(); }
            if (SelectedIndex >= 0) tips.Items[SelectedIndex].EnsureVisible();
            FitTextColumn();
            UpdateFields();
        }

        private void tips_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (SelectedIndex >= 0)
                stringId.Text = tips.Items[SelectedIndex].Text;
            UpdateFields();
        }

        private void stringId_TextChanged(object sender, EventArgs e) => UpdateFields();

        private void UpdateFields()
        {
            string id = stringId.Text.Trim();
            int index = SelectedIndex;
            preview.Text = id.Length == 0 ? "Enter a localisation ID to preview its English text." : Preview(id);
            add.Enabled = id.Length > 0;
            replace.Enabled = add.Enabled && index >= 0 && tips.Items[index].Text != id;
            remove.Enabled = index >= 0;
        }

        private void tips_Resize(object sender, EventArgs e) => FitTextColumn();

        private void FitTextColumn()
        {
            messageColumn.Width = Math.Max(120, tips.Width - idColumn.Width - SystemInformation.VerticalScrollBarWidth - 4);
        }

        private void selectId_Click(object sender, EventArgs e)
        {
            var entries = Singleton.GlobalTextDBs.Values.SelectMany(db => db.Entries)
                .GroupBy(pair => pair.Key).Select(group => group.First()).ToList();
            using (var picker = new SelectEnumString("Death Screen Tip", stringId.Text.Trim(), entries))
            {
                picker.OnSelected += id => stringId.Text = id;
                picker.ShowDialog(this);
            }
        }

        private void change_Click(object sender, EventArgs e)
        {
            int index = SelectedIndex;
            if (sender == remove && MessageBox.Show(this, $"Remove {tips.Items[index].Text} from the global pool?",
                Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                if (Singleton.CurrentBackupState != Singleton.BackupState.NONE)
                    throw new InvalidOperationException(Singleton.BusyText + ". Try again once it finishes.");

                // Other configuration editors also write GBL_ITEM. Keep their latest changes.
                var file = new BML(_path);
                var doc = file.Content;
                var pool = Pool(doc);
                var entries = Entries(pool);
                if (!entries.Select(x => x.GetAttribute("string_id")).SequenceEqual(tips.Items.Cast<ListViewItem>().Select(x => x.Text)))
                {
                    Populate(pool, Math.Max(index, 0));
                    MessageBox.Show(this, "The global tips changed on disk. The list has been refreshed. Please retry your edit.", Text);
                    return;
                }

                if (sender == remove)
                    pool.RemoveChild(entries[index]);
                else
                {
                    string id = stringId.Text.Trim();
                    string problem = EditorUtils.UnstorableTextProblem(id, "This string ID");
                    if (problem != null) throw new InvalidDataException(problem);
                    if (sender == add)
                    {
                        var entry = doc.CreateElement("global_gameplay_tip", pool.NamespaceURI);
                        entry.SetAttribute("string_id", id);
                        pool.AppendChild(entry);
                        index = entries.Length;
                    }
                    else entries[index].SetAttribute("string_id", id);
                }

                file.Content = doc;
                if (!file.Save())
                    throw new IOException(file.LastSaveError?.Message ?? "Could not write DATA\\GBL_ITEM.BML.");
                Populate(pool, index);
                Steam.UnlockAchievement(Steam.Achievements.CONFIG_MODIFIED);
            }
            catch (Exception ex) { ConfigEditorUtils.NotifyAutoSave(false, ex.Message); }
        }
    }
}
