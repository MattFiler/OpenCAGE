using CATHODE;
using CATHODE.Scripting;
using CathodeLib.Havok;
using OpenCAGE.ModelExport;
using OpenCAGE.Popups.Base;
using OpenCAGE.Popups.UserControls;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace OpenCAGE
{
    public partial class EditPhysicsSystem : OpenCAGE.Popups.OCGalleryWindow
    {
        public Action<HavokPackfile.PhysicsSystem> OnPhysicsSystemSelected;

        private readonly List<HavokPackfile.PhysicsSystem> _allSystems = new List<HavokPackfile.PhysicsSystem>();
        private HavokPackfile.PhysicsSystem _current;
        /// <summary>False when opened as the View menu's editor: there is no parameter to hand a system back to.</summary>
        private readonly bool _selectionMode;
        private GUI_ModelViewer _modelViewer;
        private EditModel _modelPicker;
        private readonly Button _editBodyButton;
        private HavokPackfile.PhysicsSystem _shown;

        /// <summary>What the composite the PhysicsSystem entity sits in suggests for a new system (set by the host before Show).</summary>
        public PhysicsSystemImporter.HostDefaults Defaults = new PhysicsSystemImporter.HostDefaults();

        public EditPhysicsSystem(HavokPackfile.PhysicsSystem current = null, bool showSelectBtn = true)
            : base(EditorOrPicker(showSelectBtn))
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            EnableDocumentation("https://opencage.co.uk/docs/physics-editor/");
            _current = current;
            selectButton.Visible = showSelectBtn;
            _selectionMode = showSelectBtn;
            if (!showSelectBtn)
            {
                //Opened from View as an editor: nothing to pick, so the status line takes the button's room
                Text = "Physics System Editor";
                statusLabel.Width = selectButton.Right - statusLabel.Left;
            }

            //The selected body's values can be changed: a button beside its details, or a double-click on its row
            _editBodyButton = new Theming.OCButton { Text = "Edit Body...", AutoSize = true, Dock = DockStyle.Right, Enabled = false };
            _editBodyButton.Click += (s, e) => EditSelectedBody();
            Panel bodyDetail = new Panel { Dock = DockStyle.Bottom, Height = bodyDetailLabel.Height };
            splitPreview.Panel2.Controls.Remove(bodyDetailLabel);
            bodyDetailLabel.Dock = DockStyle.Fill;
            bodyDetail.Controls.Add(bodyDetailLabel);
            bodyDetail.Controls.Add(_editBodyButton);
            splitPreview.Panel2.Controls.Add(bodyDetail);
            bodyList.DoubleClick += (s, e) => EditSelectedBody();

            _modelViewer = new GUI_ModelViewer();
            modelRendererHost.Child = _modelViewer;
            // Detach before components.Dispose(); Disposed runs too late and ElementHost.Child can NRE.
            FormClosing += (s, e) => { DetachModelViewer(); _modelPicker?.Close(); };
            Disposed += (s, e) => DetachModelViewer();

            PopulateList();
            UpdatePreview(_current);
        }

        private void PopulateList()
        {
            _allSystems.Clear();
            systemList.Items.Clear();

            HavokPackfile hkx = Content?.Level?.Physics;
            if (hkx == null || !hkx.Loaded)
            {
                statusLabel.Text = "No PHYSICS.HKX loaded for this level.";
                selectButton.Enabled = false;
                return;
            }

            _allSystems.AddRange(hkx.PhysicsSystems);
            ApplyFilter();

            if (_current != null)
            {
                foreach (ListViewItem item in systemList.Items)
                {
                    if (ReferenceEquals(item.Tag, _current))
                    {
                        item.Selected = true;
                        item.EnsureVisible();
                        break;
                    }
                }
            }
        }

        private void ApplyFilter()
        {
            var filter = new EditorSearch(searchBox.Text);
            systemList.BeginUpdate();
            systemList.Items.Clear();

            foreach (HavokPackfile.PhysicsSystem system in _allSystems)
            {
                string name = system.Name ?? "";
                string idx = system.SystemIndex.ToString();
                if (!filter.IsEmpty)
                {
                    string haystack = idx + " " + name;
                    if (!filter.Matches(haystack))
                        continue;
                }

                string leaf = name;
                int slash = Math.Max(name.LastIndexOf('\\'), name.LastIndexOf('/'));
                if (slash >= 0 && slash < name.Length - 1)
                    leaf = name.Substring(slash + 1);

                systemList.Items.Add(new ListViewItem(new[] { idx, leaf, name }) { Tag = system });
            }

            systemList.EndUpdate();
            statusLabel.Text = systemList.Items.Count + " / " + _allSystems.Count + " systems";
            selectButton.Enabled = systemList.SelectedItems.Count > 0;
        }

        private void searchBox_TextChanged(object sender, EventArgs e) => ApplyFilter();

        private void systemList_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectButton.Enabled = systemList.SelectedItems.Count > 0;
            if (systemList.SelectedItems.Count == 0)
            {
                UpdatePreview(null);
                return;
            }
            UpdatePreview(systemList.SelectedItems[0].Tag as HavokPackfile.PhysicsSystem);
        }

        private void UpdatePreview(HavokPackfile.PhysicsSystem system)
        {
            if (_modelViewer == null)
                return;

            bodyList.Items.Clear();
            bodyDetailLabel.Text = "Select a rigid body for details.";
            _editBodyButton.Enabled = false;
            _shown = system;

            HavokPackfile hkx = Content?.Level?.Physics;
            if (system == null || hkx == null)
            {
                _modelViewer.ShowPreviewMesh(null);
                previewStatus.Text = "No selection";
                return;
            }

            HavokPackfile.PreviewMesh mesh = hkx.BuildPreviewMesh(system);
            _modelViewer.ShowPreviewMesh(mesh);

            List<HavokPackfile.RigidBodyInfo> bodies = hkx.GetRigidBodies(system);
            bodyList.BeginUpdate();
            foreach (HavokPackfile.RigidBodyInfo body in bodies)
            {
                string shape = ShortClassName(body.ShapeClassName);
                bodyList.Items.Add(new ListViewItem(new[]
                {
                    string.IsNullOrEmpty(body.Name) ? "(unnamed)" : body.Name,
                    shape,
                    body.MotionTypeName ?? "",
                    FormatMass(body.Mass),
                    "0x" + body.CollisionFilterInfo.ToString("X"),
                    body.ObjectRadius.ToString("0.###", CultureInfo.InvariantCulture),
                    body.LinearDamping.ToString("0.###", CultureInfo.InvariantCulture),
                })
                { Tag = body });
            }
            bodyList.EndUpdate();
            if (bodyList.Items.Count > 0)
                bodyList.Items[0].Selected = true;

            string geom = mesh.TriangleCount == 0
                ? "No preview geometry"
                : mesh.TriangleCount.ToString("N0") + " triangle" + (mesh.TriangleCount == 1 ? "" : "s")
                    + " / " + mesh.ShapeCount + " shape" + (mesh.ShapeCount == 1 ? "" : "s");
            previewStatus.Text = bodies.Count + " rigid bod" + (bodies.Count == 1 ? "y" : "ies")
                + "  ·  " + geom;
        }

        private void bodyList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (bodyList.SelectedItems.Count == 0)
            {
                bodyDetailLabel.Text = "Select a rigid body for details.";
                _editBodyButton.Enabled = false;
                return;
            }

            var body = bodyList.SelectedItems[0].Tag as HavokPackfile.RigidBodyInfo;
            if (body == null)
                return;
            _editBodyButton.Enabled = true;

            bodyDetailLabel.Text = string.Format(
                CultureInfo.InvariantCulture,
                "MassInv={0:0.####}  InertiaInv=({1:0.##}, {2:0.##}, {3:0.##})  Friction={4:0.##}  Restitution={5:0.##}  Gravity={6:0.###}  @0x{7:X}",
                body.MassInv,
                body.InertiaInvLocal.X,
                body.InertiaInvLocal.Y,
                body.InertiaInvLocal.Z,
                body.Friction,
                body.Restitution,
                body.GravityFactor,
                body.DataOffset);
        }

        /* Change the selected body's mass, surface, damping or gravity factor, in both of a PC level's physics files at
           once; it goes into them when the level is next saved, like an import */
        private void EditSelectedBody()
        {
            if (_shown == null || bodyList.SelectedItems.Count == 0 || !(bodyList.SelectedItems[0].Tag is HavokPackfile.RigidBodyInfo body))
                return;
            if (!PhysicsSystemImporter.CanChangeBodies(Content?.Level, out string why))
            {
                MessageBox.Show(this, why, "Edit rigid body", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            //Its place in the system, by where it sits in the file rather than where its row sits in the list
            int bodyIndex = Content.Level.Physics.GetRigidBodies(_shown).FindIndex(b => b.DataOffset == body.DataOffset);
            if (bodyIndex < 0)
                return;
            using (PhysicsBodyProperties dialog = new PhysicsBodyProperties(body))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                CathodeLib.Havok.RigidBodyChange change = dialog.Change;
                if (change.IsEmpty)
                    return;
                try
                {
                    PhysicsSystemImporter.SetBodyProperties(Content.Level, _shown, bodyIndex, change);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "The body could not be changed: " + ex.Message, "Edit rigid body", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            UpdatePreview(_shown);
            bodyList.SelectedItems.Clear();
            foreach (ListViewItem item in bodyList.Items)
            {
                if (item.Tag is HavokPackfile.RigidBodyInfo row && row.DataOffset == body.DataOffset)
                {
                    item.Selected = true;
                    item.EnsureVisible();
                    break;
                }
            }
            statusLabel.Text = "Body changed  ·  goes into " + (PhysicsSystemImporter.FilesWritten(Content.Level) ?? "PHYSICS.HKX") + " when the level is next saved";
            EditHistory.AssetChanged(Content.Level, CathodeLib.AssetModificationInfoTable.AssetKind.PHYSICS_SYSTEM, _shown.SystemIndex.ToString());
            Singleton.OnResourceModified?.Invoke();
        }

        private static string FormatMass(float mass)
        {
            if (float.IsPositiveInfinity(mass) || float.IsInfinity(mass))
                return "∞";
            if (mass >= 10f)
                return mass.ToString("0.#", CultureInfo.InvariantCulture);
            return mass.ToString("0.###", CultureInfo.InvariantCulture);
        }

        private static string ShortClassName(string className)
        {
            if (string.IsNullOrEmpty(className))
                return "?";
            if (className.StartsWith("hkp", StringComparison.Ordinal))
                return className.Substring(3);
            return className;
        }

        /* A new system from a model file: the same importer and post-processing as a model import, so the mesh
           lands in the game's space the way a model would. */
        private void importButton_Click(object sender, EventArgs e)
        {
            if (!CanImport(out string why))
            {
                MessageBox.Show(this, why, "Import physics mesh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using (OpenFileDialog picker = new OpenFileDialog())
            {
                picker.Filter = ModelExporter.ImportFilter(false);
                picker.FilterIndex = 1;
                picker.Title = "Import a mesh as a new physics system";
                if (picker.ShowDialog(this) != DialogResult.OK)
                    return;

                CollisionProxyImporter.MeshSource source;
                Cursor.Current = Cursors.WaitCursor;
                try
                {
                    source = CollisionProxyImporter.FromModelFile(picker.FileName);
                }
                catch (Exception ex)
                {
                    Cursor.Current = Cursors.Default;
                    MessageBox.Show(this, "Could not read the mesh: " + ex.Message, "Import physics mesh", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Cursor.Current = Cursors.Default;
                CommitImport(source);
            }
        }

        /* A new system from a model the level already holds (the picker opens on the composite's own model): its
           first LOD, every submesh, in the model's own space. */
        private void fromModelButton_Click(object sender, EventArgs e)
        {
            if (!CanImport(out string why))
            {
                MessageBox.Show(this, why, "Import physics mesh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _modelPicker?.Close();
            _modelPicker = new EditModel(Defaults?.Model, true);
            _modelPicker.CloseWith(this);
            _modelPicker.FormClosed += (s, args) => _modelPicker = null;
            _modelPicker.OnModelSelected += component =>
            {
                CollisionProxyImporter.MeshSource source;
                try
                {
                    source = CollisionProxyImporter.FromComponent(component, CollisionProxyImporter.ModelDisplayName(Content?.Level?.Models?.FindModel(component.LODs[0])?.Name));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Could not read the model: " + ex.Message, "Import physics mesh", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                BringToFront();
                CommitImport(source);
            };
            _modelPicker.Show();
        }

        private bool CanImport(out string why)
        {
            HavokPackfile hkx = Content?.Level?.Physics;
            why = null;
            if (hkx == null || !hkx.Loaded)
                why = "No PHYSICS.HKX is loaded for this level.";
            return why == null;
        }

        /* Build the hull and show it, ask for the body's settings, then write it into the level's physics files (both on
           PC, the one 64-bit tagfile on a mobile or Switch level) and list it */
        private void CommitImport(CollisionProxyImporter.MeshSource source)
        {
            ConvexBody shape;
            Cursor.Current = Cursors.WaitCursor;
            try
            {
                shape = PhysicsSystemImporter.BuildShape(source);
            }
            catch (Exception ex)
            {
                Cursor.Current = Cursors.Default;
                MessageBox.Show(this, "No physics shape could be made from " + source.Name + ": " + ex.Message, "Import physics mesh", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Cursor.Current = Cursors.Default;

            bodyList.Items.Clear();
            bodyDetailLabel.Text = "";
            _editBodyButton.Enabled = false;
            _modelViewer?.ShowPreviewMesh(PhysicsSystemImporter.ToPreviewMesh(shape));
            previewStatus.Text = shape.SurfaceVertices.Count + "-corner hull of " + source.Name + "  \u00B7  not yet a system";

            HavokPackfile.PhysicsSystem created;
            using (PhysicsImportSettings settings = new PhysicsImportSettings(shape, source.Name, Defaults))
            {
                if (settings.ShowDialog(this) != DialogResult.OK)
                {
                    UpdatePreview(systemList.SelectedItems.Count > 0 ? systemList.SelectedItems[0].Tag as HavokPackfile.PhysicsSystem : null);
                    return;
                }
                Cursor.Current = Cursors.WaitCursor;
                try
                {
                    created = PhysicsSystemImporter.Import(Content.Level, settings.SystemName, shape, settings.Body);
                }
                catch (Exception ex)
                {
                    Cursor.Current = Cursors.Default;
                    MessageBox.Show(this, "The physics system could not be created: " + ex.Message, "Import physics mesh", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    UpdatePreview(systemList.SelectedItems.Count > 0 ? systemList.SelectedItems[0].Tag as HavokPackfile.PhysicsSystem : null);
                    return;
                }
                Cursor.Current = Cursors.Default;
            }

            _current = created;
            searchBox.Text = "";
            PopulateList();
            UpdatePreview(created);
            statusLabel.Text = "System #" + created.SystemIndex + " created from " + source.Name + "  \u00B7  " + systemList.Items.Count + " / " + _allSystems.Count + " systems";
            EditHistory.AssetChanged(Content.Level, CathodeLib.AssetModificationInfoTable.AssetKind.PHYSICS_SYSTEM, created.SystemIndex.ToString());
            Singleton.OnResourceModified?.Invoke();
        }

        private void systemList_DoubleClick(object sender, EventArgs e) => SelectCurrent();
        private void selectButton_Click(object sender, EventArgs e) => SelectCurrent();

        private void SelectCurrent()
        {
            //A double-click in the editor only selects the row; it must not pick it and close the window
            if (!_selectionMode || systemList.SelectedItems.Count == 0)
                return;
            var selected = systemList.SelectedItems[0].Tag as HavokPackfile.PhysicsSystem;
            if (selected == null)
                return;
            OnPhysicsSystemSelected?.Invoke(selected);
            Close();
        }

        private void DetachModelViewer()
        {
            try
            {
                if (modelRendererHost != null && !modelRendererHost.IsDisposed)
                    modelRendererHost.Child = null;
            }
            catch
            {
                // ElementHost / Helix teardown can race while the viewport is mid-render.
            }
            _modelViewer = null;
        }
    }
}
