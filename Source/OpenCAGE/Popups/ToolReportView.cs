using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace OpenCAGE.Popups
{
    public partial class ToolReportView : UserControl
    {
        public ToolReportView()
        {
            InitializeComponent();
        }

        // Preserve the complete report for copy/paste and UI automation.
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text
        {
            get => _full?.Text ?? string.Empty;
            set
            {
                JObject result = null;
                if (value?.TrimStart().StartsWith("{") == true)
                {
                    try { result = JObject.Parse(value); }
                    catch (JsonException) { } // Plain text can also start with a brace.
                }
                ShowResult(result, value);
            }
        }

        public void ShowResult(JObject result, string text)
        {
            _full.Text = text;
            _full.Select(0, 0);
            _tree.BeginUpdate();
            try
            {
                _tree.Nodes.Clear();
                if (result != null)
                {
                    foreach (var property in result.Properties().OrderBy(p => IsNotice(p.Name) ? 0 : p.Value.HasValues ? 2 : 1))
                    {
                        var node = AddNode(_tree.Nodes, Title(property.Name), property.Value);
                        if (IsNotice(property.Name)) node.Expand();
                    }
                    if (_tree.Nodes.Count > 0) _tree.TopNode = _tree.Nodes[0];
                }
            }
            finally { _tree.EndUpdate(); }
            _switch.Visible = _tree.Nodes.Count > 0;
            ShowOutline(_tree.Nodes.Count > 0);
        }

        private static bool IsNotice(string key)
        {
            return key == "warnings" || key == "errors" || key == "notes";
        }

        private static string Title(string key)
        {
            return key.Length == 0 ? key : char.ToUpperInvariant(key[0]) + key.Substring(1).Replace('_', ' ');
        }

        private static TreeNode AddNode(TreeNodeCollection nodes, string title, JToken value)
        {
            string line = title;
            if (value is JArray array) line += " (" + array.Count + ")";
            else if (value is JObject obj)
            {
                var name = obj["name"] ?? obj["path"] ?? obj["id"] ?? obj["role"] ?? obj["entity"];
                if (name is JValue) line += " — " + name;
            }
            else line += ": " + (value.Type == JTokenType.Boolean ? ((bool)value ? "Yes" : "No") : value.ToString());

            var node = nodes.Add(line.Replace("\r", "").Replace("\n", " "));
            node.ToolTipText = line;
            if (value.HasValues)
            {
                node.Tag = value;
                node.Nodes.Add(string.Empty);
            }
            return node;
        }

        // Defer large lists of scene objects until the user opens the group.
        private void TreeBeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            if (!(e.Node.Tag is JToken value)) return;
            e.Node.Tag = null;
            e.Node.Nodes.Clear();
            int index = 0;
            foreach (var item in value.Children())
            {
                if (item is JProperty property) AddNode(e.Node.Nodes, Title(property.Name), property.Value);
                else AddNode(e.Node.Nodes, (++index).ToString(), item);
            }
        }

        private void SwitchClick(object sender, EventArgs e) => ShowOutline(!_treeFrame.Visible);

        private void ShowOutline(bool outline)
        {
            _treeFrame.Visible = outline;
            _fullFrame.Visible = !outline;
            _switch.Text = outline ? "Show full report" : "Show overview";
        }
    }
}
