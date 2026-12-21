using CathodeLib;
using OpenCAGE.ModelExport;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OpenCAGE.Popups
{
    public partial class SceneExportWindow : OCGalleryWindow
    {
        private bool _busy;
        private readonly Level _level;

        public SceneExportWindow(Level level)
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            Icon = SharedFormIcon.Icon;
            _level = level;
            Text = "Export Scene - " + level.Name;
            foreach (var format in ModelExporter.Formats)
                _format.Items.Add(format);
            _format.SelectedIndex = ModelExporter.FilterIndex(".gltf", false) - 1;
            Theming.ThemeManager.ApplyCurrent(this);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (_busy) e.Cancel = true;
        }

        private async void Export_Click(object sender, EventArgs e)
        {
            if (_busy || !(_format.SelectedItem is ModelExporter.Format format)) return;
            using (var picker = new FolderBrowserDialog { Description = "Choose a folder for the scene. A new subfolder will be created for this level." })
            {
                if (picker.ShowDialog(this) != DialogResult.OK) return;
                string destination = picker.SelectedPath;
                bool lights = _lights.Checked, collision = _collision.Checked, occluders = _occluders.Checked, volumetrics = _volumetrics.Checked, decals = _decals.Checked;
                _busy = true;
                _format.Enabled = _lights.Enabled = _collision.Enabled = _occluders.Enabled = _volumetrics.Enabled = _decals.Enabled = _export.Enabled = _cancel.Enabled = false;
                UseWaitCursor = true;
                var progress = new Progress<string>(message => { if (_busy) _status.Text = message; });
                string result;
                try
                {
                    result = await Task.Run(() => new SceneExporter(_level, format, destination).Write(lights, collision, occluders, volumetrics, decals, progress));
                }
                catch (Exception ex)
                {
                    _status.Text = "Export failed. Any files already written may be incomplete.";
                    MessageBox.Show(this, ex.GetBaseException().Message, "Export Scene", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                finally
                {
                    _busy = false;
                    UseWaitCursor = false;
                    _format.Enabled = _lights.Enabled = _collision.Enabled = _occluders.Enabled = _volumetrics.Enabled = _decals.Enabled = _export.Enabled = _cancel.Enabled = true;
                }
                MessageBox.Show(this, result, "Scene exported", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
            }
        }
    }
}
