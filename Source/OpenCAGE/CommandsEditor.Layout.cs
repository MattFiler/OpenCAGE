using Newtonsoft.Json;
using OpenCAGE.DockPanels;
using OpenCAGE.Popups;
using OpenCAGE.Scripts;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI.Docking;

namespace OpenCAGE
{
    public partial class CommandsEditor
    {
        // The outer dock contains the persistent tools. The inner dock also contains
        // level-specific flowgraphs, so only remember the viewport in that dock.
        private sealed class WorkspaceLayout
        {
            public string Xml;
            public bool Mirrored;
            public DockState Viewer = DockState.DockTop;
            public double Portion = .35;
            public Rectangle FloatBounds;
            public double AutoHide = .25;
            public int BrowserSplit;
        }

        private bool _applyingLayout;
        private DockContent[] WorkspaceTools => new DockContent[]
        {
            _compositeDisplay, _entityInspector, _entitySearch, _compositeBrowser,
            _entityBrowser, _entityList, _renderFiltersPanel
        };

        private static T ReadLayouts<T>(string key) where T : class
        {
            try { return JsonConvert.DeserializeObject<T>(SettingsManager.GetString(key)); }
            catch (JsonException ex)
            {
                Debug.Log("UI Layout", ex.Message);
                return null;
            }
        }

        private static SortedDictionary<string, WorkspaceLayout> NamedLayouts()
        {
            var layouts = new SortedDictionary<string, WorkspaceLayout>(StringComparer.OrdinalIgnoreCase);
            var saved = ReadLayouts<Dictionary<string, WorkspaceLayout>>(Settings.SavedDockLayouts);
            if (saved != null)
                foreach (var pair in saved)
                    if (pair.Value != null) layouts[pair.Key] = pair.Value;
            return layouts;
        }

        private void layoutMenu_DropDownOpening(object sender, EventArgs e)
        {
            bool ready = !_applyingLayout && !IsLevelLoadInProgress;
            defaultLayout.Enabled = mirroredLayout.Enabled = sideBySideLayout.Enabled =
                resetUILayoutsToolStripMenuItem.Enabled = ready;
            saveLayout.Enabled = ready && _compositeBrowser?.DockPanel == dockPanel && _compositeDisplay != null;
            var layouts = NamedLayouts();
            savedLayouts.Enabled = ready && layouts.Count != 0;
            deleteLayout.Enabled = layouts.Count != 0;
            foreach (var menu in new[] { savedLayouts, deleteLayout })
                while (menu.DropDownItems.Count > 0)
                    menu.DropDownItems[0].Dispose();

            foreach (var pair in layouts)
            {
                string label = pair.Key.Replace("&", "&&");
                savedLayouts.DropDownItems.Add(label, null, (s, args) => ChooseLayout(pair.Value));
                deleteLayout.DropDownItems.Add(label, null, (s, args) =>
                {
                    if (MessageBox.Show(this, $"Delete the saved layout ‘{pair.Key}’?", "Delete Layout",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    var current = NamedLayouts();
                    current.Remove(pair.Key);
                    SettingsManager.SetString(Settings.SavedDockLayouts, JsonConvert.SerializeObject(current));
                });
            }
        }

        private void saveLayout_Click(object sender, EventArgs e)
        {
            using (var prompt = new RenameGeneric("", new RenameGeneric.RenameGenericContent
                { Title = "Save Layout As", Description = "Layout name", ButtonText = "Save" }))
            {
                prompt.Validate = name => string.IsNullOrWhiteSpace(name) || name.Trim().Length > 64
                    ? "Enter a layout name of 1 to 64 characters." : null;
                prompt.OnRenamed += name =>
                {
                    name = name.Trim();
                    var layouts = NamedLayouts();
                    if (layouts.ContainsKey(name) && MessageBox.Show(prompt, $"Replace ‘{name}’ with the current layout?",
                        "Save Layout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    layouts[name] = CaptureLayout();
                    SettingsManager.SetString(Settings.SavedDockLayouts, JsonConvert.SerializeObject(layouts));
                };
                prompt.ShowDialog(this);
            }
        }

        private void defaultLayout_Click(object sender, EventArgs e) => ChooseLayout(new WorkspaceLayout());
        private void mirroredLayout_Click(object sender, EventArgs e) => ChooseLayout(new WorkspaceLayout { Mirrored = true });
        private void sideBySideLayout_Click(object sender, EventArgs e) =>
            ChooseLayout(new WorkspaceLayout { Viewer = DockState.DockRight, Portion = .5 });

        private void ChooseLayout(WorkspaceLayout layout)
        {
            SettingsManager.SetString(Settings.CurrentDockLayout, JsonConvert.SerializeObject(layout));
            if (_compositeBrowser == null) return;
            RestoreWorkspace();
            _levelViewerPanel?.RefreshEmbeddedBounds();
        }

        private WorkspaceLayout CaptureLayout()
        {
            var layout = new WorkspaceLayout();
            using (var stream = new MemoryStream())
            {
                dockPanel.SaveAsXml(stream, new UTF8Encoding(false));
                layout.Xml = Encoding.UTF8.GetString(stream.ToArray());
            }
            layout.BrowserSplit = SettingsManager.GetInteger(Settings.CompositeBrowserSplitter);
            layout.Viewer = _compositeDisplay.ViewerPosition;
            var inner = _compositeDisplay.WorkspaceDock;
            layout.Portion = layout.Viewer == DockState.DockLeft ? inner.DockLeftPortion :
                layout.Viewer == DockState.DockRight ? inner.DockRightPortion :
                layout.Viewer == DockState.DockBottom ? inner.DockBottomPortion : inner.DockTopPortion;
            layout.AutoHide = _levelViewerPanel.AutoHidePortion;
            if (layout.Viewer == DockState.Float)
                layout.FloatBounds = _levelViewerPanel.Pane?.FloatWindow?.Bounds ?? Rectangle.Empty;
            return layout;
        }

        private void RememberWorkspace()
        {
            if (_applyingLayout || _compositeDisplay?.DockPanel != dockPanel || _compositeBrowser?.DockPanel != dockPanel)
                return;
            try { SettingsManager.SetString(Settings.CurrentDockLayout, JsonConvert.SerializeObject(CaptureLayout())); }
            catch (Exception ex) { Debug.Log("UI Layout", "Could not remember layout. " + ex); }
        }

        private void RestoreWorkspace()
        {
            var layout = ReadLayouts<WorkspaceLayout>(Settings.CurrentDockLayout);
            _applyingLayout = true;
            try
            {
                DockableLog.ReleaseDocked();
                DetachWorkspace();
                if (layout?.Xml == null)
                    ArrangeTools(layout?.Mirrored == true, layout?.Viewer == DockState.DockRight);
                else
                {
                    var tools = WorkspaceTools.ToDictionary(tool => tool.GetType().ToString());
                    using (var stream = new MemoryStream(Encoding.UTF8.GetBytes(layout.Xml)))
                        dockPanel.LoadFromXml(stream, id => tools.TryGetValue(id, out var tool) ? tool : DockableLog.RestoreReleased(id));
                    if (WorkspaceTools.Any(t => t != _renderFiltersPanel && t.Pane == null))
                        throw new InvalidDataException("Missing editor panels.");
                    foreach (FloatWindow window in dockPanel.FloatWindows)
                        if (!OnScreen(window.Bounds))
                            window.Location = PointToScreen(new Point(32, 32));
                }
                if (layout == null)
                    ApplyMainDockPortionsFromSettings();
                else
                    ApplyWorkspaceDetails(layout);
                EnsureRequiredDockLayout();
            }
            catch (Exception ex)
            {
                Debug.Log("UI Layout", "Restoring default layout. " + ex);
                DockableLog.ReleaseDocked();
                DetachWorkspace();
                ArrangeTools(false);
                ApplyWorkspaceDetails(new WorkspaceLayout());
                SettingsManager.SetString(Settings.CurrentDockLayout, "");
            }
            finally
            {
                _applyingLayout = false;
                DockableLog.RedockReleased();
            }
        }

        private static bool OnScreen(Rectangle bounds) => bounds.Width > 0 && bounds.Height > 0 &&
            Screen.AllScreens.Any(screen => screen.WorkingArea.IntersectsWith(new Rectangle(bounds.X, bounds.Y, bounds.Width, 24)));

        // Loading a composite activates its entity list. Restore the tabs the user
        // had in front after initialisation finishes, without moving keyboard focus.
        private Action CaptureActiveTabs()
        {
            var active = WorkspaceTools.Where(t => t.Pane?.ActiveContent == t && !t.IsHidden).ToArray();
            return () =>
            {
                foreach (var tool in active)
                    if (!tool.IsDisposed && tool.Pane != null && tool.Pane.DisplayingContents.Contains(tool))
                        tool.Pane.ActiveContent = tool;
            };
        }

        private void DetachWorkspace()
        {
            dockPanel.ActiveAutoHideContent = null;
            foreach (var tool in WorkspaceTools)
            {
                if (tool.DockPanel != dockPanel) continue;
                tool.Hide();
                tool.DockPanel = null;
            }
        }

        private void ArrangeTools(bool mirrored, bool sideBySide = false)
        {
            dockPanel.SuspendLayout(true);
            try
            {
                _compositeDisplay.Show(dockPanel, DockState.Document);
                _entitySearch.Show(dockPanel, sideBySide ? DockState.DockBottom :
                    mirrored ? DockState.DockRight : DockState.DockLeft);
                if (Singleton.ViewportEnabled)
                    _renderFiltersPanel.Show(_entitySearch.Pane, (IDockContent)null);
                if (sideBySide)
                    _compositeBrowser.Show(dockPanel, DockState.DockLeft);
                else
                    _compositeBrowser.Show(_entitySearch.Pane, DockAlignment.Bottom, 1 - DefaultLeftSearchPortion);
                _entityBrowser.Show(_compositeBrowser.Pane, (IDockContent)null);
                _entityList.Show(_compositeBrowser.Pane, (IDockContent)null);
                _entityInspector.Show(dockPanel, mirrored ? DockState.DockLeft : DockState.DockRight);
                dockPanel.DockLeftPortion = mirrored ? DefaultEntityInspectorPortion : DefaultSideDockPortion;
                dockPanel.DockRightPortion = mirrored ? DefaultSideDockPortion : DefaultEntityInspectorPortion;
                dockPanel.DockBottomPortion = dockPanel.DockTopPortion = _defaultSplitterDistance;
                _entitySearch.Activate();
                _compositeBrowser.Activate();
            }
            finally { dockPanel.ResumeLayout(true, true); }
        }

        private void ApplyWorkspaceDetails(WorkspaceLayout layout)
        {
            _compositeBrowser.RestoreSplitter(layout.BrowserSplit);
            var inner = _compositeDisplay.WorkspaceDock;
            switch (layout.Viewer)
            {
                case DockState.DockLeft: inner.DockLeftPortion = layout.Portion; break;
                case DockState.DockRight: inner.DockRightPortion = layout.Portion; break;
                case DockState.DockBottom: inner.DockBottomPortion = layout.Portion; break;
                case DockState.DockTop:
                    SettingsManager.SetFloat(Settings.DockSplitterLevelViewer, (float)layout.Portion);
                    inner.DockTopPortion = layout.Portion;
                    break;
            }
            _levelViewerPanel.AutoHidePortion = layout.AutoHide;
            _compositeDisplay.SetViewerPosition(layout.Viewer, OnScreen(layout.FloatBounds) ? layout.FloatBounds : Rectangle.Empty);
        }

        private void EnsureRequiredDockLayout()
        {
            if (_compositeDisplay.DockState != DockState.Document)
                _compositeDisplay.Show(dockPanel, DockState.Document);
            if (!Singleton.ViewportEnabled)
            {
                if (_renderFiltersPanel.DockPanel != null) _renderFiltersPanel.Hide();
            }
            else if (_renderFiltersPanel.Pane == null)
                _renderFiltersPanel.Show(_entitySearch.Pane, (IDockContent)null);
            else if (_renderFiltersPanel.IsHidden)
                _renderFiltersPanel.IsHidden = false;
            _compositeDisplay.EnsureInnerDockLayoutRestored();
        }
    }
}

