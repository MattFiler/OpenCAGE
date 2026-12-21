using CATHODE.Scripting;
using CATHODE.Scripting.Internal;
using CATHODE.Enums;
using CathodeLib;
using OpenCAGE.Properties;
using OpenCAGE.UserControls;
using OpenCAGE;
using ST.Library.UI.NodeEditor;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using WeifenLuo.WinFormsUI.Docking;
using static OpenCAGE.SelectEnumString;
using static System.Windows.Forms.LinkLabel;

namespace OpenCAGE.DockPanels
{
    public partial class EntityInspector : DockContent
    {
        private CompositeDisplay _compositeDisplay;
        public CompositeDisplay CompositeDisplay => _compositeDisplay;

        private Entity _entity = null;
        private Composite _entityCompositePtr = null; //The composite that this entity points to, if it does.

        //Multi-selection state: when more than one entity is selected, the grid edits them all at once
        private List<Entity> _multiEntities = null;
        public bool IsMultiEditing => _multiEntities != null && _multiEntities.Count > 1;

        /// <summary>The entities being edited together, first one first. Null unless multi-editing.</summary>
        public List<Entity> MultiSelectedEntities => IsMultiEditing ? _multiEntities : null;

        //Parameter grid UI (replaces the old stacked parameter UserControls)
        private SplitContainer _paramSplit;
        private ParameterGridPanel _gridPanel;

        public bool Populated => _entity != null || IsMultiEditing;

        public LevelContent Content => _compositeDisplay?.Content;

        public Entity Entity => _entity;
        public Composite Composite => _compositeDisplay?.Composite;

        private bool _displayingLinks = true;
        public bool DisplayingLinks => _displayingLinks;

        public EntityInspector()
        {
            this.FormClosing += (s, e) => { DepopulateUI(); };
            this.FormClosed += EntityDisplay_FormClosed;
            //The dock panel disposes its contents on a level change without always closing them first
            this.Disposed += (s, e) => Unsubscribe();

            InitializeComponent();
            Theming.ThemeManager.ApplyToForm(this);

            //Restructure the parameter area: parameter grid on top, the old scrolling panel below (links only now).
            //The height is managed by LayoutParamArea so the area can reclaim the link bar's space when it's hidden.
            _paramSplit = new SplitContainer()
            {
                Orientation = Orientation.Horizontal,
                Bounds = entity_params.Bounds,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Panel1MinSize = 80,
                Panel2MinSize = 60
            };
            entityParamGroup.Controls.Remove(entity_params);
            _paramSplit.Panel2.Controls.Add(entity_params);
            entity_params.Dock = DockStyle.Fill;
            _gridPanel = new ParameterGridPanel() { Dock = DockStyle.Fill };
            _paramSplit.Panel1.Controls.Add(_gridPanel);
            entityParamGroup.Controls.Add(_paramSplit);
            try { _paramSplit.SplitterDistance = (int)(_paramSplit.Height * 0.6f); } catch { }
            _paramSplit.Panel2Collapsed = true;
            entityParamGroup.Resize += (s, e) => LayoutParamArea();

            Subscribe();
            SetupLiveLinkButtons();
            Reload();

            this.CloseButton = false;
            this.CloseButtonVisible = false;
            this.AllowEndUserDocking = false;
        }

        public void AttachCompositeDisplay(CompositeDisplay compositeDisplay)
        {
            _compositeDisplay = compositeDisplay;
        }

        /* There is one inspector per level and it is reused for every selection, so it stays wired
           to the editor-wide events for as long as it lives - a depopulate (the open composite
           deleted, undone away or replaced by an import) only clears what it shows. Unhooking there
           left renames, composite renames and animation-driver changes unheard for the rest of the
           session, as CompositeDisplay's _isSubbed guards against on its side. */
        private bool _isSubbed = false;
        private void Subscribe()
        {
            if (_isSubbed)
                return;
            Singleton.OnEntityAddPending += OnEntityAddPending;
            Singleton.OnEntityAdded += OnEntityAdded;
            Singleton.OnEntityRenamed += OnEntityRenamed;
            Singleton.OnCompositeRenamed += OnCompositeRenamed;
            AnimationModeSession.DriversChanged += OnAnimationDriversChanged;
            _isSubbed = true;
        }
        private void Unsubscribe()
        {
            if (!_isSubbed)
                return;
            Singleton.OnEntityAddPending -= OnEntityAddPending;
            Singleton.OnEntityAdded -= OnEntityAdded;
            Singleton.OnEntityRenamed -= OnEntityRenamed;
            Singleton.OnCompositeRenamed -= OnCompositeRenamed;
            AnimationModeSession.DriversChanged -= OnAnimationDriversChanged;
            _isSubbed = false;
        }

        private void OnEntityAddPending()
        {
            if (_prevTask != null && !_prevTask.IsCompleted && _prevTaskToken != null)
            {
                _prevTaskToken.Cancel();
            }
        }
        /* A CAGEAnimation gained or lost a parameter it drives: the purple rows have moved */
        private void OnAnimationDriversChanged()
        {
            if (IsDisposed || !IsHandleCreated)
                return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(RefreshParameterHighlights));
                return;
            }
            RefreshParameterHighlights();
        }

        private void OnEntityAdded(Entity e)
        {
            if (_prevTask != null && !_prevTask.IsCompleted)
            {
                StartBackgroundEntityLoader();
            }
        }

        private bool IsAffectedByEntityRename(Entity renamedEntity)
        {
            if (_entity == null || renamedEntity == null)
                return false;

            if (_entity.shortGUID == renamedEntity.shortGUID)
                return true;

            switch (_entity.variant)
            {
                case EntityVariant.ALIAS:
                    return ((AliasEntity)_entity).alias.path.Contains(renamedEntity.shortGUID);
                case EntityVariant.PROXY:
                    return ((ProxyEntity)_entity).proxy.path.Contains(renamedEntity.shortGUID);
                default:
                    return false;
            }
        }

        private bool IsAffectedByCompositeRename(Composite composite)
        {
            if (_entity == null || composite == null)
                return false;

            if (_entity.variant == EntityVariant.FUNCTION
                && ((FunctionEntity)_entity).function == composite.shortGUID)
                return true;

            switch (_entity.variant)
            {
                case EntityVariant.ALIAS:
                {
                    (Composite comp, Entity ent) = Content.Level.Commands.Utils.GetResolvedTarget(
                        Content.Level.Commands.Utils.ResolveAlias((AliasEntity)_entity, Composite));
                    return comp?.shortGUID == composite.shortGUID;
                }
                case EntityVariant.PROXY:
                {
                    (Composite comp, Entity ent) = Content.Level.Commands.Utils.GetResolvedTarget(
                        Content.Level.Commands.Utils.ResolveProxy((ProxyEntity)_entity));
                    return comp?.shortGUID == composite.shortGUID;
                }
                default:
                    return false;
            }
        }

        private void OnEntityRenamed(Entity entity, string name)
        {
            if (!Populated || !IsAffectedByEntityRename(entity))
                return;

            //Only the name displays need updating - rebuilding the whole inspector would throw away
            //the user's place in the parameter grid (renaming now happens via the 'name' parameter).
            UpdateNameDisplays();
        }

        /* Refresh the labels that show the selected entity's name */
        private void UpdateNameDisplays()
        {
            if (_entity == null || Content?.Level?.Commands?.Utils == null || Composite == null)
                return;

            switch (_entity.variant)
            {
                case EntityVariant.VARIABLE:
                    selected_entity_name.Text = ShortGuidUtils.FindString(((VariableEntity)_entity).name);
                    break;
                default:
                    selected_entity_name.Text = Content.Level.Commands.Utils.GetEntityName(Composite, _entity);
                    break;
            }

            if (_entity.variant == EntityVariant.PROXY || _entity.variant == EntityVariant.ALIAS)
            {
                List<Tuple<Composite, Entity>> resolved = Content.Level.Commands.Utils.ResolveAliasOrProxy(_entity, Composite);
                //A dead one shows its stored path, as Reload does
                hierarchyDisplay.Text = Content.Level.Commands.Utils.CouldResolve(resolved)
                    ? Content.Level.Commands.Utils.GetResolvedAsString(resolved, SettingsManager.GetBool(Settings.ShowShortGuids))
                    : DeadPathText(_entity);
                toolTip1.SetToolTip(hierarchyDisplay, hierarchyDisplay.Text);
            }

            this.Text = selected_entity_name.Text;
        }
        /* Recompute the "fed by flowgraph" parameter highlights (called live as connections change) */
        public void RefreshParameterHighlights()
        {
            if (!Populated || IsMultiEditing)
                return;
            _gridPanel?.RefreshStatuses();
        }

        /// <summary>
        /// The composite the active hierarchy starts at - the one the Level Viewer populates, and what
        /// the instance paths below are written from.
        /// </summary>
        public Composite HierarchyRootComposite => _compositeDisplay?.Path?.AllComposites.FirstOrDefault() ?? Composite;

        /// <summary>
        /// Where an entity in the open composite sits in the active hierarchy: the drill path the user
        /// walked through, with the entity on the end. This is the address that says WHICH instance of
        /// a shared composite's entity is being looked at, which is what decides its zones and what a
        /// CAGEAnimation drives on it.
        /// </summary>
        public List<uint> InstancePathFor(Entity entity)
        {
            List<uint> path = new List<uint>();
            if (_compositeDisplay?.Path != null)
            {
                foreach (Entity step in _compositeDisplay.Path.AllEntities)
                    path.Add(step.shortGUID.AsUInt32);
            }
            if (entity != null)
                path.Add(entity.shortGUID.AsUInt32);
            return path;
        }

        public void ApplyTransformFromExternal(ShortGuid paramName, cTransform transform)
        {
            if (!Populated || transform == null)
                return;

            //The grid reads values live from the entity data, so a refresh picks up the new transform
            _gridPanel?.RefreshValues();
        }

        /* An undo or redo changed a value on an entity: repaint its rows if it is on show, or rebuild
           them when the bold "modified" state may have moved too */
        public void RefreshParameterGrid(Entity entity, bool rowsChanged)
        {
            if (!Populated || _gridPanel == null || entity == null)
                return;
            bool shown = _entity == entity || (_multiEntities != null && _multiEntities.Contains(entity));
            if (!shown)
            {
                //Undo or a viewport edit may replace an ancestor's override while
                //the inspector is still showing the entity it points to.
                if (entity is AliasEntity alias && alias.alias?.path != null)
                {
                    ShortGuid target = alias.alias.GetPointedEntityID();
                    bool ShowsTarget(Entity item) => item?.shortGUID == target ||
                        (item is AliasEntity reference && reference.alias?.path != null && reference.alias.GetPointedEntityID() == target);
                    if (ShowsTarget(_entity) || _multiEntities?.Any(ShowsTarget) == true)
                        _gridPanel.RebuildProperties();
                }
                return;
            }
            if (rowsChanged)
                _gridPanel.RebuildProperties();
            else
                _gridPanel.RefreshValues();
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (OpenCAGE.Undo.UndoKeys.TryHandle(keyData))
                return true;
            if (OpenCAGE.UnityConnection.ViewerCreateModeKeys.TryHandle(keyData))
                return true;
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OnCompositeRenamed(Composite composite, string name)
        {
            if (!Populated || !IsAffectedByCompositeRename(composite))
                return;

            Reload();
        }

        /* Populate the inspector with multiple selected entities (multi-edit mode) */
        public void PopulateUI(List<Entity> entities, bool displayLinks)
        {
            if (entities == null || entities.Count == 0)
            {
                ClearSelectedEntity();
                return;
            }

            List<Entity> distinct = new List<Entity>();
            foreach (Entity entity in entities)
            {
                if (entity == null) continue;
                if (distinct.FirstOrDefault(o => o.shortGUID == entity.shortGUID) == null)
                    distinct.Add(entity);
            }
            if (distinct.Count == 0)
            {
                ClearSelectedEntity();
                return;
            }
            if (distinct.Count == 1)
            {
                PopulateUI(distinct[0], displayLinks);
                return;
            }

            if (IsDisposed || Disposing)
                return;

            if (!Visible || DockState == DockState.Hidden || DockState == DockState.Float)
            {
                if (Singleton.Editor?.DockPanel != null)
                    Show(Singleton.Editor.DockPanel, DockState.DockRight);
                else
                    Show();
            }

            //Whatever the last single selection was still being looked up is for nobody now
            _prevTaskToken?.Cancel();
            _entity = null;
            _entityCompositePtr = null;
            _multiEntities = distinct;
            EditorIcons.BindIcon(this, EditorIcon.Function);

            Subscribe();
            Reload(false);

            //Viewer-originated selection/paste must not steal Win32 focus from the embedded viewer
            Control list = Singleton.Editor?.CompositeDisplay?.EntityListPanel;
            if (!ViewerSelectionSync.IsApplyingViewerSelection
                && (list == null || !list.ContainsFocus))
                SurfaceWithoutStealingFocus();
        }

        /// <summary>The tab's icon for the entity on show. A proxy shows what it points at, so re-pointing one changes it.</summary>
        public void RefreshEntityIcon()
        {
            if (_entity == null)
                return;

            switch (_entity.variant)
            {
                case EntityVariant.VARIABLE:
                    EditorIcons.BindIcon(this, EditorIcon.Parameter);
                    break;
                case EntityVariant.FUNCTION:
                    if (Content?.Level?.Commands == null || Content.Level.Commands.GetComposite(((FunctionEntity)_entity).function) == null)
                        EditorIcons.BindIcon(this, ((FunctionEntity)_entity).function.IsFunctionType ? EditorIcons.ForFunctionType(((FunctionEntity)_entity).function.AsFunctionType) : EditorIcon.Function);
                    else
                        EditorIcons.BindIcon(this, EditorIcon.CompositeInstance);
                    break;
                case EntityVariant.PROXY:
                    //Its own icon only when it points nowhere
                    EditorIcons.BindIcon(this, EditorIcons.ForEntity(_entity, _compositeDisplay?.Composite, Content?.Level?.Commands) ?? EditorIcon.Proxy);
                    break;
                case EntityVariant.ALIAS:
                    EditorIcons.BindIcon(this, EditorIcon.Alias);
                    break;
            }
        }

        public void PopulateUI(Entity entity, bool displayLinks)
        {
            if (entity == null)
            {
                ClearSelectedEntity();
                return;
            }

            bool wasMultiEditing = IsMultiEditing;
            _multiEntities = null;
            if (!wasMultiEditing && Populated && _entity != null && _entity.shortGUID == entity.shortGUID)
                return;

            if (IsDisposed || Disposing)
                return;

            if (!Visible || DockState == DockState.Hidden || DockState == DockState.Float)
            {
                if (Singleton.Editor?.DockPanel != null)
                    Show(Singleton.Editor.DockPanel, DockState.DockRight);
                else
                    Show();
            }
            
            _entity = entity;
            _entityCompositePtr = _entity.variant == EntityVariant.FUNCTION && Content?.Level?.Commands != null
                ? Content.Level.Commands.GetComposite(((FunctionEntity)_entity).function)
                : null;

            RefreshEntityIcon();

            Subscribe();
            Reload(displayLinks);

            //Viewer-originated selection/paste must not steal Win32 focus from the embedded viewer
            Control list = Singleton.Editor?.CompositeDisplay?.EntityListPanel;
            if (!ViewerSelectionSync.IsApplyingViewerSelection
                && (list == null || !list.ContainsFocus))
                SurfaceWithoutStealingFocus();
        }

        /* Bring our tab to the front, but leave keyboard focus where the user left it: selecting an
           entity usually means they're still working in the flowgraph, and taking focus here means
           their shortcuts (Ctrl+C/Ctrl+V on nodes, delete, etc) never reach it. */
        private void SurfaceWithoutStealingFocus()
        {
            Control focused = GetFocusedControl();

            /* Focus in the viewport while the viewer is busy (the selection has usually just asked it to populate):
               activating this tab takes the focus out of the viewer's window and the restore puts it back, and each
               waits on the viewer's thread - OpenCAGE froze for the length of the populate. The tab stays as it is. */
            if (focused is EmbeddedWindowHost host && (UnityConnection.ViewerBusy.Likely || !host.IsEmbeddedWindowResponding(50)))
                return;

            this.Activate();

            if (focused == null || focused.IsDisposed || focused.ContainsFocus || !focused.CanFocus)
                return;
            focused.Focus();
        }

        [DllImport("user32.dll")]
        private static extern IntPtr GetFocus();

        private static Control GetFocusedControl()
        {
            IntPtr handle = GetFocus();
            return handle == IntPtr.Zero ? null : Control.FromChildHandle(handle);
        }

        /* Everything shown goes, but the panel stays where it is: the composite it was showing has been
           left (a deep-select into another one, the display's tab closed) and hiding the inspector here
           had the right dock collapse and re-open around every deep-select, shifting the whole layout.
           It is only ever closed with the level, by CommandsEditor. */
        public void DepopulateUI()
        {
            ClearContents();
            Reload(_displayingLinks);
        }

        public void ClearSelectedEntity()
        {
            if (_entity == null && !IsMultiEditing)
            {
                Reload(_displayingLinks);
                return;
            }

            _prevTaskToken?.Cancel();
            _entity = null;
            _entityCompositePtr = null;
            _multiEntities = null;
            Reload(_displayingLinks);
            Singleton.OnSelectionCleared?.Invoke();
        }

        private void EntityDisplay_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.FormClosed -= EntityDisplay_FormClosed;
            Unsubscribe();
            ClearContents();

        }

        /* Everything shown for the selection goes; the inspector stays wired up for the next one */
        private void ClearContents()
        {
            //Nothing to show means nothing left to look up for it
            _prevTaskToken?.Cancel();

            for (int i = 0; i < entity_params.Controls.Count; i++)
            {
                if (entity_params.Controls[i] is GUI_Link)
                {
                    GUI_Link link = (GUI_Link)entity_params.Controls[i];
                    link.GoToEntity -= _compositeDisplay.LoadEntityAndFocusNode;
                    link.OnLinkEdited -= OnLinkEdited;
                }
                entity_params.Controls[i].Dispose();
            }
            entity_params.Controls.Clear();
            _gridPanel?.ClearEntities();
            DisposeZoneMenu();

            _entity = null;
            _entityCompositePtr = null;
            _multiEntities = null;
        }

        /* Reload this display */
        public void Reload() => Reload(_displayingLinks);
        public void Reload(bool displayLinks)
        {
#if DO_ENTITY_PERF_CHECK
            //TODO: The performance here is pretty poor. I should swap to using the PropertyGrid.
            Stopwatch timer = Stopwatch.StartNew();
            Debug.Log("Entity Inspector", "** RELOAD START **");
#endif

            if (this.IsDisposed || this.Disposing || entity_params == null || entity_params.IsDisposed || entity_params.Disposing)
            {
#if DO_ENTITY_PERF_CHECK
                timer.Stop();
#endif
                return;
            }

            _displayingLinks = displayLinks;

            //UI defaults - TODO: just set this in the designer.
            this.Text = "Entity Inspector";
            entityInfoGroup.Text = "Selected Entity Info";
            entityParamGroup.Text = "Selected Entity Parameters";
            selected_entity_type_description.Text = "";
            selected_entity_name.Text = "";
            
            for (int i = entity_params.Controls.Count - 1; i >= 0; i--)
            {
                try
                {
                    Control ctrl = entity_params.Controls[i];
                    if (ctrl == null || ctrl.IsDisposed)
                        continue;

                    if (ctrl is ParameterUserControl)
                        ((ParameterUserControl)ctrl).OnDeleted -= OnDeleteParam;
                    else if (ctrl is GUI_Link)
                    {
                        GUI_Link link = (GUI_Link)ctrl;
                        link.GoToEntity -= _compositeDisplay.LoadEntityAndFocusNode;
                        link.OnLinkEdited -= OnLinkEdited;
                    }

                    ctrl.Dispose();
                }
                catch (Exception ex)
                {
                    Debug.Log("Entity Inspector", $"Error disposing control: {ex.Message}");
                }
            }
            entity_params.Controls.Clear();
            jumpToComposite.Visible = false;
            editFunction.Enabled = false;
            LabelFunctionButton();
            editEntityResources.Enabled = false;
            showOverridesAndProxies.Enabled = false;
            goToZone.Enabled = false;
            //Working out the zone runs in the background, so drop the last entity's name rather than
            //leave it sitting on the button naming a zone this entity may not be in
            goToZone.Text = "Zone";
            toolTip1.SetToolTip(goToZone, "Zone");
            hierarchyDisplay.Visible = false;
            if (_zoneSwatch != null)
                _zoneSwatch.Visible = false;

            //NOTE: These visibility options should be mirrored in EntityListContextMenu_Opening in EntityList
            //(renaming is done by editing the entity's 'name' parameter in the grid)
            //ReloadMulti puts the plural back on when there is a selection of several
            deleteEntity.Text = "Delete Entity";
            deleteEntity.Enabled = _entity != null;
            changeProxyTarget.Visible = _entity?.variant == EntityVariant.PROXY;
            RefreshLiveLinkButtons();

            //Links (and the Create Link bar) are only for composites without flowgraph support -
            //in flowgraph mode links are made by connecting pins on the graph instead
            addLinkOut.Enabled = _entity != null;
            tableLayoutPanel2.Visible = _displayingLinks;
            LayoutParamArea();

            if (_entity == null)
            {
                if (IsMultiEditing)
                {
                    ReloadMulti();
                }
                else
                {
                    _gridPanel.ClearEntities();
                    _paramSplit.Panel2Collapsed = true;
                }
#if DO_ENTITY_PERF_CHECK
                timer.Stop();
#endif
                return;
            }

            // Strip unused FLOAT 0 delay params that mirror T_STRING event pins (forward + reverse_)
            if (_entity is CAGEAnimation cageAnimForCleanup)
                CleanupCageAnimationZeroDelayStringParams(cageAnimForCleanup);

            if (Content?.Level?.Commands?.Utils == null || Composite == null)
            {
#if DO_ENTITY_PERF_CHECK
                timer.Stop();
#endif
                return;
            }

            Cursor.Current = Cursors.WaitCursor;
            StartBackgroundEntityLoader();
            List<Control> controls = new List<Control>();

            //populate info labels
            string entityVariantStr = "";
            switch (_entity.variant)
            {
                case EntityVariant.FUNCTION:
                    entityVariantStr = _entityCompositePtr != null ? "Composite Instance" : "Function";
                    break;
                case EntityVariant.VARIABLE:
                    //TODO: we should have a custom display for these. it's kinda weird to have parameters of parameters in this UI
                    entityVariantStr = "Composite Parameter";
                    break;
                case EntityVariant.PROXY:
                    entityVariantStr = "Proxy";
                    break;
                case EntityVariant.ALIAS:
                    entityVariantStr = "Alias";
                    break;
            }
            entityInfoGroup.Text = "Selected " + entityVariantStr + " Info";
            entityParamGroup.Text = "Selected " + entityVariantStr + " Parameters";

            CompositePinInfoTable.PinInfo variableInfo = null;
            string description = "";
            switch (_entity.variant)
            {
                case EntityVariant.FUNCTION:
                    selected_entity_name.Text = Content.Level.Commands.Utils.GetEntityName(Composite, _entity);

                    //Composite Instance
                    if (_entityCompositePtr != null)
                    {
                        jumpToComposite.Visible = true;
                        description = _entityCompositePtr.name;
                        //editFunction.Enabled = true;
                        //editFunction.Text = "Alias Overrides"; //TODO: show count?
                    }

                    //Instance of a composite the level doesn't have (see CommandsUtils.IsMissingCompositeInstance)
                    else if (!((FunctionEntity)_entity).function.IsFunctionType)
                    {
                        jumpToComposite.Visible = false;
                        description = "Missing composite " + ((FunctionEntity)_entity).function.ToByteString();
                        editFunction.Enabled = false;
                        editEntityResources.Enabled = false;
                    }

                    //Function Entity
                    else
                    {
                        jumpToComposite.Visible = false;

                        FunctionType function = ((FunctionEntity)_entity).function.AsFunctionType;
                        description = function.ToString();
                        editFunction.Enabled = function == FunctionType.CAGEAnimation || function == FunctionType.TriggerSequence || function == FunctionType.Character
                            || function == FunctionType.EnvironmentMap || function == FunctionType.SplinePath
                            || (function == FunctionType.ModelReference && Brushwork.BrushService.IsBrush(Content.Level, Composite, _entity));

                        bool supportsResources = EntitySupportsResources((FunctionEntity)_entity, function);
                        editEntityResources.Enabled = supportsResources && Content.Level.Models != null;
                    }
                    break;
                case EntityVariant.VARIABLE:
                    variableInfo = Content.Level.Commands.Utils.GetPinInfo(Composite, (VariableEntity)Entity);
                    if (variableInfo == null)
                        Debug.Log("Entity Inspector", "Warning: Could not get parameter pin info!");
                    description = (variableInfo != null ? ((CompositePinType)variableInfo.PinTypeGUID.AsUInt32).ToUIString() : ((VariableEntity)_entity).type.ToUIString());
                    selected_entity_name.Text = ShortGuidUtils.FindString(((VariableEntity)_entity).name);
                    break;
                case EntityVariant.PROXY:
                case EntityVariant.ALIAS:
                    hierarchyDisplay.Visible = true;
                    List<Tuple<Composite, Entity>> resolvedHierarchy = Content.Level.Commands.Utils.ResolveAliasOrProxy(_entity, Composite);
                    (Composite comp, Entity ent) = Content.Level.Commands.Utils.GetResolvedTarget(resolvedHierarchy);
                    hierarchyDisplay.Text = Content.Level.Commands.Utils.GetResolvedAsString(resolvedHierarchy, SettingsManager.GetBool(Settings.ShowShortGuids));
                    toolTip1.SetToolTip(hierarchyDisplay, hierarchyDisplay.Text);
                    jumpToComposite.Visible = true;
                    if (comp == null || ent == null)
                    {
                        //A dead proxy (see CommandsUtils.IsDeadProxy): the hierarchy box is the Type row for
                        //proxies and aliases (the description stays empty, as for a live one, or the two
                        //overlap), so it says what the proxy pointed at and as much of the path as still
                        //leads somewhere, with the whole story in its tooltip
                        selected_entity_name.Text = Content.Level.Commands.Utils.GetEntityName(Composite, _entity);
                        hierarchyDisplay.Text = DeadPathText(_entity);
                        toolTip1.SetToolTip(hierarchyDisplay, (_entity is ProxyEntity deadProxy
                            ? "Unresolvable proxy: what it points at" + (DeadProxyTargetType(deadProxy) == null ? "" : " (a " + DeadProxyTargetType(deadProxy) + ")") + " is not in this level. Change Target re-points it, keeping the links."
                            : "Unresolvable alias: what it points at is not in this composite.")
                            + "\nStored path: " + DescribeStoredPath(_entity));
                        jumpToComposite.Visible = false;
                    }
                    else
                    {
                        //Show the alias/proxy's own name, falling back to the name of the entity it points at
                        selected_entity_name.Text = Content.Level.Commands.Utils.GetEntityName(Composite, _entity);

                        //Proxies to TriggerSequences carry their own trigger data - allow editing it
                        if (_entity.variant == EntityVariant.PROXY
                            && ent is FunctionEntity proxyTargetFunction
                            && proxyTargetFunction.function.IsFunctionType
                            && proxyTargetFunction.function.AsFunctionType == FunctionType.TriggerSequence)
                        {
                            editFunction.Enabled = true;
                        }
                    }
                    break;
                default:
                    selected_entity_name.Text = Content.Level.Commands.Utils.GetEntityName(Composite, _entity);
                    break;
            }
            selected_entity_type_description.Text = description;
            this.Text = selected_entity_name.Text;
            LabelFunctionButton();
            RefreshZoneColour();

#if DO_ENTITY_PERF_CHECK
            Debug.Log("Entity Inspector", $"METADATA UPDATE COMPLETED: {timer.Elapsed.TotalMilliseconds} ms");
#endif

            int current_ui_offset = 7;
            if (_displayingLinks)
            {
                //populate linked params IN
                List<Entity> ents = Composite.GetEntities();
                foreach (Entity ent in ents)
                {
                    foreach (EntityConnector link in ent.childLinks)
                    {
                        if (link.linkedEntityID != _entity.shortGUID) continue;
                        GUI_Link parameterGUI = new GUI_Link(this);
                        parameterGUI.PopulateUI(link, false, ent.shortGUID);
                        parameterGUI.TrackInstanceInfo(Composite.shortGUID, Entity.shortGUID, link.linkedParamID);
                        parameterGUI.HighlightAsModified(false); //For now, marking all links as "modified", given that they likely won't be default vals
                        parameterGUI.GoToEntity += _compositeDisplay.LoadEntityAndFocusNode;
                        parameterGUI.OnLinkEdited += OnLinkEdited;
                        parameterGUI.Location = new Point(15, current_ui_offset);
                        parameterGUI.Width = entity_params.Width - 30;
                        parameterGUI.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
                        current_ui_offset += parameterGUI.Height + 6;
                        controls.Add(parameterGUI);
                    }
                }
            }

#if DO_ENTITY_PERF_CHECK
            Debug.Log("Entity Inspector", $"LINK IN CONTROLS COMPLETED: {timer.Elapsed.TotalMilliseconds} ms");
#endif

#if AUTO_POPULATE_PARAMS
            //make sure all defaults are applied to the entity so that we're showing everything
            //TODO: this should also factor in links in/out - if a link already exists then we shouldn't add it as a param (or it should add it and highlight it as such)
            ApplyDefaultsForInspection(_entity);
#if DO_ENTITY_PERF_CHECK
            Debug.Log("Entity Inspector", $"DEFAULTS APPLIED: {timer.Elapsed.TotalMilliseconds} ms");
#endif
#endif

            //populate parameters via the grid (visibility filtering, enum-string fixups and special
            //types are handled by EntityParameterProxy)
            _gridPanel.ShowEntities(this, new List<Entity>() { _entity }, Composite, Content, FilterPinParameters());
            _paramSplit.Panel2Collapsed = !_displayingLinks;

#if DO_ENTITY_PERF_CHECK
            Debug.Log("Entity Inspector", $"PARAMETER GRID COMPLETED: {timer.Elapsed.TotalMilliseconds} ms");
#endif

            if (_displayingLinks)
            {
                //populate linked params OUT
                for (int i = 0; i < _entity.childLinks.Count; i++)
                {
                    GUI_Link parameterGUI = new GUI_Link(this);
                    parameterGUI.PopulateUI(_entity.childLinks[i], true);
                    parameterGUI.TrackInstanceInfo(Composite.shortGUID, Entity.shortGUID, _entity.childLinks[i].thisParamID);
                    parameterGUI.HighlightAsModified(false); //For now, marking all links as "modified", given that they likely won't be default vals
                    parameterGUI.GoToEntity += _compositeDisplay.LoadEntityAndFocusNode;
                    parameterGUI.OnLinkEdited += OnLinkEdited;
                    parameterGUI.Location = new Point(15, current_ui_offset);
                    parameterGUI.Width = entity_params.Width - 30;
                    parameterGUI.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Top;
                    current_ui_offset += parameterGUI.Height + 6;
                    controls.Add(parameterGUI);
                }
            }

#if DO_ENTITY_PERF_CHECK
            Debug.Log("Entity Inspector", $"LINK OUT CONTROLS COMPLETED: {timer.Elapsed.TotalMilliseconds} ms");
#endif

            if (this.IsDisposed || this.Disposing || entity_params == null || entity_params.IsDisposed || entity_params.Disposing)
            {
                foreach (Control ctrl in controls)
                {
                    try
                    {
                        if (ctrl != null && !ctrl.IsDisposed)
                        {
                            if (ctrl is ParameterUserControl)
                                ((ParameterUserControl)ctrl).OnDeleted -= OnDeleteParam;
                            else if (ctrl is GUI_Link)
                            {
                                GUI_Link link = (GUI_Link)ctrl;
                                link.GoToEntity -= _compositeDisplay.LoadEntityAndFocusNode;
                                link.OnLinkEdited -= OnLinkEdited;
                            }
                            ctrl.Dispose();
                        }
                    }
                    catch { }
                }
#if DO_ENTITY_PERF_CHECK
                timer.Stop();
#endif
                return;
            }

            try
            {
                entity_params.SuspendLayout();
                entity_params.Controls.AddRange(controls.ToArray());
                entity_params.ResumeLayout();
            }
            catch (Exception ex)
            {
                Debug.Log("Entity Inspector", $"Error adding controls: {ex.Message}");
                foreach (Control ctrl in controls)
                {
                    try
                    {
                        if (ctrl != null && !ctrl.IsDisposed)
                        {
                            if (ctrl is ParameterUserControl)
                                ((ParameterUserControl)ctrl).OnDeleted -= OnDeleteParam;
                            else if (ctrl is GUI_Link)
                            {
                                GUI_Link link = (GUI_Link)ctrl;
                                link.GoToEntity -= _compositeDisplay.LoadEntityAndFocusNode;
                                link.OnLinkEdited -= OnLinkEdited;
                            }
                            ctrl.Dispose();
                        }
                    }
                    catch { }
                }
                throw; 
            }

#if DO_ENTITY_PERF_CHECK
            timer.Stop();
            Debug.Log("Entity Inspector", $"ADDED CONTROLS TO WINDOW: {timer.Elapsed.TotalMilliseconds} ms");
#endif

            Singleton.OnEntityReloaded?.Invoke(_entity);
            Cursor.Current = Cursors.Default;
        }

        /* Size the parameter area to the space above the Create Link bar (or the full group when it's hidden) */
        private void LayoutParamArea()
        {
            if (_paramSplit == null || _paramSplit.IsDisposed || entityParamGroup == null)
                return;

            int bottom = tableLayoutPanel2.Visible
                ? tableLayoutPanel2.Top - 6
                : entityParamGroup.ClientSize.Height - 8;
            int height = bottom - _paramSplit.Top;
            if (height < _paramSplit.Panel1MinSize)
                height = _paramSplit.Panel1MinSize;

            if (_paramSplit.Height != height)
                _paramSplit.Height = height;
        }

        /* Should pin-delay/output params be hidden from the parameter list? */
        private bool FilterPinParameters()
        {
            return CompositeDisplay.SupportsFlowgraphs;
        }

#if AUTO_POPULATE_PARAMS
        /* Apply all default parameters to the entity (once) so the grid shows everything available */
        private void ApplyDefaultsForInspection(Entity entity)
        {
            EnsureDefaultsApplied(entity, Composite, Content);
        }

        /* Static variant so the parameter grid can also apply defaults (e.g. to an alias's resolved target) */
        public static void EnsureDefaultsApplied(Entity entity, Composite composite, LevelContent content)
        {
            if (entity == null || composite == null || content?.Level?.Commands?.Utils == null)
                return;
            if (entity.variant != EntityVariant.FUNCTION && entity.variant != EntityVariant.PROXY)
                return;

            //Nothing is edited, so no edit event goes out - but what shows the entity's values (the values over its pins on
            //the flowgraph) has more to show
            int before = entity.parameters.Count;
            FillDefaults(entity, composite, content);
            if (entity.parameters.Count != before)
                Singleton.OnEntityDefaultsApplied?.Invoke(entity);
        }

        private static void FillDefaults(Entity entity, Composite composite, LevelContent content)
        {
            /* A proxy gets its own defaults only (issue 742). Everything else it carries is applied to the entity it stands for
             * when it is enabled, so filling in that entity's defaults here - which this did, the first time a proxy was
             * shown - overrode the real values: a door proxy's zonelink 0 cut the door off from its ZoneLink, and its card and
             * gate defaults undid edits made on the door. The grid shows that entity's values as inherited rows instead. */
            if (entity is ProxyEntity)
            {
                AddDefaults(entity, composite, content.Level.Commands);
                ParameterModificationTracker.SetDefaultsApplied(composite.shortGUID, entity.shortGUID);
                return;
            }

            CompositeInstanceParameters.Ensure(entity, content.Level.Commands);

            /* Input pins that take a value (LogicDelay's delay and can_suspend) are set as plain parameters
             * whenever nothing is wired into them - retail stores delay on 314 of BSP_TORRENS's 536
             * LogicDelays - so they get a row like any other default. Pins that only take a link (objects,
             * zones) come back with no default and are left out. Levels inspected by earlier builds carry
             * the applied flag without ever having had this pass, so an entity showing no input pin is
             * given the pass again; it only adds what is missing. */
            bool applied = ParameterModificationTracker.IsDefaultsApplied(composite.shortGUID, entity.shortGUID);
            if (applied && entity.parameters.Any(p => p.variant == ParameterVariant.INPUT_PIN))
                return;

            AddDefaults(entity, composite, content.Level.Commands);
            ParameterModificationTracker.SetDefaultsApplied(composite.shortGUID, entity.shortGUID);
        }

        /// <summary>
        /// What inspecting an entity fills in, without the record of having done it: its default parameters (a proxy, its
        /// own only), and a composite instance's parameters. Only adds what is missing. Create a Mod fills the same into
        /// the unmodified level, so the defaults OpenCAGE added to the user's level aren't taken for their changes.
        /// </summary>
        public static void AddDefaults(Entity entity, Composite composite, CATHODE.Commands commands)
        {
            if (entity == null || composite == null || commands?.Utils == null)
                return;

            if (entity is ProxyEntity proxy)
            {
                FunctionEntity proxyInterface = new FunctionEntity(ShortGuid.Invalid) { function = new ShortGuid((uint)FunctionType.ProxyInterface) };
                commands.Utils.AddAllDefaultParameters(proxyInterface, composite, false, ParameterVariant.STATE_PARAMETER | ParameterVariant.PARAMETER | ParameterVariant.INPUT_PIN);
                foreach (Parameter own in proxyInterface.parameters)
                {
                    if (own?.content == null || own.name == ShortGuids.delete_me || !ProxyParameters.IsOwn(own.name) || proxy.GetParameter(own.name) != null)
                        continue;
                    proxy.AddParameter(own.name, own.content, own.variant);
                }
                return;
            }
            if (entity.variant != EntityVariant.FUNCTION)
                return;

            CompositeInstanceParameters.Ensure(entity, commands);

            /* INTERNAL stays out of the mask: most INTERNAL parameters are indices the level build writes. CathodeLib adds
             * the entity's own data whatever the mask - its resource, and a SplinePath's (empty) points. A SplinePath has
             * no input pin that takes a value, so the gate above lets the pass run again, and one saved without points by
             * an earlier build gains them the first time it is shown. */
            bool hasDeleteMe = entity.GetParameter("delete_me") != null;
            Parameter resourceBefore = entity.GetParameter(ShortGuids.resource);
            ParameterData resourceContent = resourceBefore?.content;
            ParameterVariant resourceVariant = resourceBefore?.variant ?? ParameterVariant.PARAMETER;
            commands.Utils.AddAllDefaultParameters(entity, composite, false, ParameterVariant.STATE_PARAMETER | ParameterVariant.PARAMETER | ParameterVariant.INPUT_PIN);
            if (!hasDeleteMe) entity.RemoveParameter("delete_me");

            /* Looking at an entity must not change its resources. CathodeLib takes an empty 'resource' parameter for a missing
             * one and replaces it, giving the resource a new id (retail's are often name hashes: 29 RadiosityProxies on
             * BSP_LV426_PT02), so one the entity had is put back as it was. And most entities that draw or mark something keep
             * their resources on their own list with no parameter (particle, ribbon, fog, surface effect and light emitters,
             * traversal segments, sound barriers: 2,000+ on BSP_LV426_PT02); the parameter the pass gives them only repeats a
             * type that list holds, as an empty default the save then writes beside the real one, so it is taken off again. */
            if (resourceBefore != null)
            {
                resourceBefore.content = resourceContent;
                resourceBefore.variant = resourceVariant;
            }
            else if (entity is FunctionEntity function && entity.GetParameter(ShortGuids.resource)?.content is cResource added
                && added.value != null && added.value.Count != 0
                && added.value.All(o => o != null && function.resources != null && function.resources.Any(r => r != null && r.resource_type == o.resource_type)))
            {
                entity.RemoveParameter(ShortGuids.resource);
            }
        }
#endif

        /* Populate the inspector for a multi-selection: tabs per entity type, per-entity buttons disabled */
        private void ReloadMulti()
        {
            EditorIcons.BindIcon(this, EditorIcon.Function);

            int count = _multiEntities.Count;
            entityInfoGroup.Text = "Multi-Selection Info";
            entityParamGroup.Text = "Multi-Selection Parameters";

            //Deleting works on the whole selection here, as it does in the entity list, so say so
            deleteEntity.Text = "Delete Entities";
            deleteEntity.Enabled = true;
            RefreshLiveLinkButtons();

            selected_entity_name.Text = count + " entities selected";
            selected_entity_type_description.Text = SummariseMultiSelectionTypes();
            this.Text = "Entity Inspector (" + count + ")";

            if (Content?.Level?.Commands?.Utils == null || Composite == null)
                return;

            Cursor.Current = Cursors.WaitCursor;
#if AUTO_POPULATE_PARAMS
            foreach (Entity entity in _multiEntities)
                ApplyDefaultsForInspection(entity);
#endif
            _gridPanel.ShowEntities(this, _multiEntities, Composite, Content, FilterPinParameters());
            _paramSplit.Panel2Collapsed = true;
            Cursor.Current = Cursors.Default;

            //The level viewer marks all of them, the same as it does for a single selection
            Singleton.OnEntitiesReloaded?.Invoke(_multiEntities);
        }

        private string SummariseMultiSelectionTypes()
        {
            Dictionary<string, int> counts = new Dictionary<string, int>();
            List<string> order = new List<string>();
            foreach (Entity entity in _multiEntities)
            {
                string label;
                switch (entity.variant)
                {
                    case EntityVariant.FUNCTION:
                        FunctionEntity function = (FunctionEntity)entity;
                        if (function.function.IsFunctionType)
                            label = function.function.AsFunctionType.ToString();
                        else
                        {
                            Composite pointedComposite = Content?.Level?.Commands?.GetComposite(function.function);
                            label = pointedComposite != null ? pointedComposite.name : "Composite Instance";
                        }
                        break;
                    case EntityVariant.VARIABLE:
                        label = "Variable";
                        break;
                    case EntityVariant.PROXY:
                        label = "Proxy";
                        break;
                    case EntityVariant.ALIAS:
                        label = "Alias";
                        break;
                    default:
                        label = "Entity";
                        break;
                }
                if (!counts.ContainsKey(label))
                {
                    counts.Add(label, 0);
                    order.Add(label);
                }
                counts[label]++;
            }

            StringBuilder summary = new StringBuilder();
            foreach (string label in order)
            {
                if (summary.Length != 0)
                    summary.Append(", ");
                summary.Append(counts[label]).Append("x ").Append(label);
            }
            return summary.ToString();
        }

        private void OnDeleteParam(Parameter param)
        {
            int index = _entity.parameters.IndexOf(param);
            bool wasModified = Composite != null && ParameterModificationTracker.IsParameterModified(Composite.shortGUID, _entity.shortGUID, param.name);
            Singleton.OnEntityParameterModified?.Invoke(_entity, param, true);
            if (param?.content != null && param.name == ShortGuidUtils.Generate("position") && param.content.dataType == DataType.TRANSFORM)
                Singleton.OnEntityMoved?.Invoke(null, _entity);
            Singleton.OnParameterModified?.Invoke();
            _entity.parameters.Remove(param);
            if (index >= 0 && Composite != null)
                OpenCAGE.Undo.UndoStack.Current.Record(new OpenCAGE.Undo.ParameterPresenceEdit(Composite, _entity, param, index, false, wasModified, "Remove " + param.name + " from " + OpenCAGE.Undo.UndoLabels.Entity(Composite, _entity)));
            _compositeDisplay.ReloadEntity(_entity);
        }

        private void OnLinkEdited(Entity orig, Entity linked)
        {
            Singleton.OnParameterModified?.Invoke();
            _compositeDisplay.ReloadEntity(orig);
            _compositeDisplay.ReloadEntity(linked);
        }

        private CancellationTokenSource _prevTaskToken = null;
        private Task _prevTask = null;
        private void StartBackgroundEntityLoader()
        {
            if (_prevTaskToken != null)
                _prevTaskToken.Cancel();

            //Nothing shown means nothing to look up (a dead pointer resolves to null, which would
            //otherwise count as a reference to "no entity" and light References for it)
            if (_entity == null)
                return;

            _prevTaskToken = new CancellationTokenSource();

            /* The drill path has to be read here, on the UI thread: it is what the user walked through
               to get to this entity, and it decides which instance's zones the answer is about. */
            Composite startComposite = HierarchyRootComposite;
            List<uint> instancePath = ZoneLookupPathFor(_entity, ref startComposite);

            //Kept for the jump: the zones' paths are written from here, so this is where a walk to one starts
            _zoneLookupStartComposite = startComposite;

            //Taken now, on the UI thread: by the time the pool runs the lambda the selection may have moved on
            Entity entity = _entity;
            CancellationToken token = _prevTaskToken.Token;
            _prevTask = Task.Run(() => BackgroundEntityLoader(entity, this, startComposite, instancePath, token), token);
        }
        private void BackgroundEntityLoader(Entity ent, EntityInspector mainInst, Composite startComposite, List<uint> instancePath, CancellationToken ct)
        {
            bool isPointedTo = false;
            List<EditorUtils.ZoneReference> zones = null;

            /* Both lookups read the level while the UI thread may be editing it - a delete strips its
               links from every entity, a de-instance rewires them - and a list changing under a foreach
               throws. The edit is usually over by a second look; if it still fails, the buttons keep what
               they had rather than the answer dying in a task nobody observes. */
            for (int attempt = 0; ; attempt++)
            {
                try
                {
                    Parallel.For(0, 2, (i) =>
                    {
                        switch (i)
                        {
                            case 0:
                                isPointedTo = mainInst.CompositeDisplay.AnyFlowgraphsContainEntity(ent);
                                if (!isPointedTo)
                                    isPointedTo = mainInst.Content.EditorUtils.IsEntityReferencedExternally(ent, ct);
                                break;
                            case 1:
                                zones = mainInst.Content.EditorUtils.FindZonesForEntity(startComposite, instancePath, ct);
                                break;
                        }
                    });
                    break;
                }
                catch (AggregateException ex)
                {
                    if (ct.IsCancellationRequested)
                        return;
                    if (attempt == 2)
                    {
                        Debug.Log("Entity Inspector", "Reference/zone lookup gave up: " + ex.Flatten().InnerException?.Message);
                        return;
                    }
                    Thread.Sleep(100);
                }
            }
            if (ct.IsCancellationRequested)
                return;
            mainInst.ThreadedEntityUIUpdate(ent, isPointedTo, zones);
        }
        /* Which zones an entity is in is decided by where it sits - except for an alias or proxy, which draws nothing of its
           own: a zone names what it points at, never the pointer, so that is what is looked up. A proxy's path is written
           from the level root, so the lookup then starts there, wherever the hierarchy does. */
        private List<uint> ZoneLookupPathFor(Entity entity, ref Composite startComposite)
        {
            List<uint> path = InstancePathFor(entity);
            if (!(entity is AliasEntity || entity is ProxyEntity))
                return path;

            CATHODE.Commands commands = Content?.Level?.Commands;
            Composite levelRoot = commands?.EntryPoints != null && commands.EntryPoints.Length != 0 ? commands.EntryPoints[0] : null;
            if (!EntityInstancePath.TryResolvePointer(commands, Composite, path.GetRange(0, path.Count - 1), entity, out List<uint> target, out bool relative))
                return path;
            if (!relative)
            {
                if (levelRoot == null)
                    return path;
                startComposite = levelRoot;
            }
            return target;
        }

        private List<EditorUtils.ZoneReference> _zonesForSelectedEntity = null;
        private Composite _zoneLookupStartComposite = null;

        //The "which zone?" menu, kept so it can be taken away somewhere other than its own Closed handler
        private ContextMenuStrip _zoneMenu = null;
        private DateTime _zoneMenuClosedAt = DateTime.MinValue;
        public void ThreadedEntityUIUpdate(Entity ent, bool isPointedTo, List<EditorUtils.ZoneReference> zones)
        {
            //TODO: we have an issue here where this can be called after the entitydisplay object has been disposed

            try
            {
                /* The answer is for the entity that was shown when the lookup began. If the selection
                   has moved on since - cleared, or grown to several - it is nobody's: enabling
                   References for it opened a window on nothing (crash 385). */
                showOverridesAndProxies.Invoke(new Action(() =>
                {
                    if (ent == null || ent != _entity)
                        return;
                    showOverridesAndProxies.Enabled = isPointedTo;
                }));
                if (ent == null || ent != _entity)
                    return;
                _zonesForSelectedEntity = zones;

                /* Name the zone the button goes to, the way the rest of the editor names it: a zone
                   without a 'name' parameter of its own still has one in the level's name tables, and
                   reading the parameter alone left those saying nothing but "Zone". */
                string zoneText = ZoneButtonText(zones);
                string zoneTip = ZoneButtonTooltip(zones);
                goToZone.Invoke(new Action(() =>
                {
                    if (ent == null || ent != _entity)
                        return;
                    goToZone.Enabled = zones != null && zones.Count != 0;
                    goToZone.Text = zoneText;
                    //The name can outrun the button; the tooltip always has it in full
                    toolTip1.SetToolTip(goToZone, zoneTip);
                }));
            }
            catch { }
        }

        /// <summary>
        /// "Zone" on its own when the entity is in none, the zone's name when it is in one, and a count
        /// when it is in several - the names are all in the tooltip, and the button asks which.
        /// </summary>
        private static string ZoneButtonText(List<EditorUtils.ZoneReference> zones)
        {
            if (zones == null || zones.Count == 0)
                return "Zone";
            if (zones.Count > 1)
                return "Zones (" + zones.Count + ")";

            return string.IsNullOrWhiteSpace(zones[0].Name) ? "Zone" : "Zone (" + zones[0].Name + ")";
        }

        private static string ZoneButtonTooltip(List<EditorUtils.ZoneReference> zones)
        {
            if (zones == null || zones.Count == 0)
                return "Zone";
            if (zones.Count == 1)
                return ZoneButtonText(zones);

            //A composite opened on its own answers for every place it is instanced, which can be dozens of zones
            const int named = 10;
            string tip = "In " + zones.Count + " zones: " + string.Join(", ", zones.Take(named).Select(o => o.Name));
            return zones.Count > named ? tip + " and " + (zones.Count - named) + " more" : tip;
        }

        //A square in the zone's colour, beside the entity's name; made the first time there is one to show
        private Panel _zoneSwatch = null;
        private Color _zoneSwatchColour = Color.Empty;
        private const int ZoneSwatchSize = 14;

        /// <summary>
        /// Show the colour of the zone the entity goes with beside its name, while the viewport is
        /// highlighting zones: the colour it draws that zone in, and the one the entity's flowgraph nodes
        /// are ringed in, so the three can be matched at a glance.
        /// </summary>
        public void RefreshZoneColour()
        {
            if (IsDisposed)
                return;

            ZoneColours.Match match = null;
            if (_entity != null && !IsMultiEditing)
                match = ZoneColours.For(Composite, _compositeDisplay?.Path)?.Find(_entity);

            if (match == null)
            {
                if (_zoneSwatch != null)
                    _zoneSwatch.Visible = false;
                return;
            }

            if (_zoneSwatch == null)
            {
                _zoneSwatch = new Panel()
                {
                    Name = "zoneSwatch",
                    Size = new Size(ZoneSwatchSize, ZoneSwatchSize),
                    Anchor = AnchorStyles.Top | AnchorStyles.Right,
                    Visible = false,
                };
                _zoneSwatch.Paint += ZoneSwatch_Paint;
                entityInfoGroup.Controls.Add(_zoneSwatch);
            }

            _zoneSwatchColour = match.Colour;

            //On the name's row, clear of the Go button when a composite instance or pointer shows one
            int right = jumpToComposite.Visible ? jumpToComposite.Left - 6 : entityInfoGroup.ClientSize.Width - 8;
            _zoneSwatch.Location = new Point(right - ZoneSwatchSize, selected_entity_name.Top + (selected_entity_name.Height - ZoneSwatchSize) / 2);
            _zoneSwatch.Visible = true;
            _zoneSwatch.BringToFront();
            _zoneSwatch.Invalidate();
            toolTip1.SetToolTip(_zoneSwatch, match.Describe() + " - the colour the viewport draws it in");
        }

        private void ZoneSwatch_Paint(object sender, PaintEventArgs e)
        {
            Rectangle square = new Rectangle(0, 0, ZoneSwatchSize - 1, ZoneSwatchSize - 1);
            using (SolidBrush fill = new SolidBrush(_zoneSwatchColour))
                e.Graphics.FillRectangle(fill, square);
            using (Pen outline = new Pen(Theming.ThemeManager.IsDark ? Theming.ThemeColours.BorderStrong : SystemColors.ControlDarkDark))
                e.Graphics.DrawRectangle(outline, square);
        }

        private void contextMenuStrip2_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            createLinkToolStripMenuItem.Enabled = _entity != null;
            createLinkToolStripMenuItem.Visible = DisplayingLinks;
        }

        /* Add a new link out */
        AddOrEditLink _linkDialog = null;
        private void addLinkOut_Click(object sender, EventArgs e)
        {
            if (_linkDialog != null)
                _linkDialog.Close();

            _linkDialog = new AddOrEditLink(this);
            _linkDialog.Show();
            _linkDialog.OnSaved += Reload;
        }
        private void createLinkToolStripMenuItem_Click(object sender, EventArgs e)
        {
            addLinkOut_Click(null, null);
        }

        ShowCrossRefs _crossRefsDialog = null;
        private void showOverridesAndProxies_Click(object sender, EventArgs e)
        {
            if (Entity == null)
                return;
            if (_crossRefsDialog != null)
                _crossRefsDialog.Close();

            _crossRefsDialog = new ShowCrossRefs(Entity);
            _crossRefsDialog.Show();
            _crossRefsDialog.OnEntitySelected += _compositeDisplay.CompositeBrowser.LoadCompositeAndEntity;
            _crossRefsDialog.OnFlowgraphSelected += _compositeDisplay.SelectEntityOnFlowgraph;
        }

        AddOrEditResource _resourceDialog = null;
        private void editEntityResources_Click(object sender, EventArgs e)
        {
            if (_resourceDialog != null)
                _resourceDialog.Close();

            if (!(_entity is FunctionEntity functionEntity))
                return;

            FunctionType function = functionEntity.function.AsFunctionType;
            Composite composite = Composite;
            if (FunctionHasResourceParameter(function))
            {
                //The dialog edits the live parameter; the session is recorded when it closes, against
                //what was there when it opened (the parameter itself may only exist because it opened)
                Parameter existing = functionEntity.GetParameter(ShortGuids.resource);
                bool hadParameter = existing != null;
                int index = hadParameter ? functionEntity.parameters.IndexOf(existing) : functionEntity.parameters.Count;
                ParameterData beforeContent = OpenCAGE.Undo.ParameterValues.Clone(existing?.content);
                ParameterVariant beforeVariant = existing?.variant ?? ParameterVariant.INTERNAL;
                cResource resourceParam = EnsureResourceParameter(functionEntity);
                Parameter parameter = functionEntity.GetParameter(ShortGuids.resource);
                cResource opened = (cResource)OpenCAGE.Undo.ParameterValues.Clone(resourceParam);
                _resourceDialog = new AddOrEditResource(this, resourceParam, "resource");
                _resourceDialog.FormClosed += (closedSender, closedArgs) =>
                {
                    cResource closed = (cResource)OpenCAGE.Undo.ParameterValues.Clone(resourceParam);
                    bool changed = !hadParameter || opened.shortGUID != closed.shortGUID || !OpenCAGE.Undo.ResourceSessionEdit.ReferencesEqual(opened.value, closed.value);
                    if (composite == null)
                        return;
                    //Collision removed here takes its pair's ballistic half with it, in the same undo step (CollisionPairs) - unless the
                    //window closed because the level went (or the composite left it)
                    LevelContent content = Content;
                    bool live = content?.Level?.Commands != null && content.Level.Commands.Entries.Contains(composite) && composite.GetEntityByID(functionEntity.shortGUID) == functionEntity;
                    FunctionEntity half = live ? CollisionPairs.HalfLeftBehind(content.Level.Commands, composite, functionEntity) : null;
                    string label = "Edit resources of " + OpenCAGE.Undo.UndoLabels.Entity(composite, functionEntity);
                    using (OpenCAGE.Undo.UndoStack.Current.BeginGroup(label))
                    {
                        if (changed)
                            OpenCAGE.Undo.UndoStack.Current.Record(new OpenCAGE.Undo.ResourceSessionEdit(composite, functionEntity, parameter, hadParameter, index, beforeContent, beforeVariant, closed, label));
                        if (half != null)
                            CollisionPairs.RemoveHalf(composite, half, CollisionPairs.Undoable(content.Level, label));
                    }

                    //A ModelReference given another model, and no collision: offer the collision that model already has, or to make some
                    if (changed && live && function == FunctionType.ModelReference && DrawnModelOf(opened) != DrawnModelOf(closed) && DrawnModelOf(closed) != null)
                        BeginInvoke(new Action(() => Brushwork.CollisionMatch.OfferAfterModelChange(this, content.Level, composite, functionEntity)));
                };
            }
            else
            {
                List<ResourceReference> opened = OpenCAGE.Undo.ResourceSessionEdit.CloneReferences(functionEntity.resources);
                _resourceDialog = new AddOrEditResource(this);
                _resourceDialog.FormClosed += (closedSender, closedArgs) =>
                {
                    if (composite == null || OpenCAGE.Undo.ResourceSessionEdit.ReferencesEqual(opened, functionEntity.resources))
                        return;
                    OpenCAGE.Undo.UndoStack.Current.Record(new OpenCAGE.Undo.ResourceSessionEdit(composite, functionEntity, opened,
                        OpenCAGE.Undo.ResourceSessionEdit.CloneReferences(functionEntity.resources),
                        "Edit resources of " + OpenCAGE.Undo.UndoLabels.Entity(composite, functionEntity)));
                };
            }
            _resourceDialog.Show();
        }

        /* The first submesh a resource's renderable draws: which model it shows, for telling a model change from another edit */
        private static object DrawnModelOf(cResource resource)
        {
            return resource?.value?.FirstOrDefault(o => o != null && o.resource_type == ResourceType.RENDERABLE_INSTANCE)?.RenderableInstance?.FirstOrDefault(o => o?.Model != null)?.Model;
        }

        /// <summary>
        /// True when this function declares an internal <c>resource</c> parameter (CathodeEntities),
        /// uses <see cref="FunctionEntity.resources"/> (e.g. PhysicsSystem), or already has entity-level resources.
        /// </summary>
        bool EntitySupportsResources(FunctionEntity entity, FunctionType function)
        {
            // Marker-only resource types are auto-managed on load/defaults/instancing — nothing to edit.
            if (FunctionIsMarkerResourceOnly(function))
                return false;

            // ...and neither is a renderable the instancing pass derives in full from the entity's
            // own parameters.
            if (FunctionResourcesAreGenerated(function))
                return false;

            if (FunctionHasResourceParameter(function))
                return true;
            if (FunctionUsesEntityResourceList(function))
                return true;
            if (entity.resources == null)
                return false;
            for (int i = 0; i < entity.resources.Count; i++)
            {
                if (entity.resources[i] != null && !IsMarkerOnlyResourceType(entity.resources[i].resource_type))
                    return true;
            }
            return false;
        }

        bool FunctionHasResourceParameter(FunctionType function)
        {
            if (Content?.Level?.Commands?.Utils == null)
                return false;

            List<(ShortGuid, ParameterVariant, DataType)> parameters = Content.Level.Commands.Utils.GetAllParameters(function);
            for (int i = 0; i < parameters.Count; i++)
            {
                if (parameters[i].Item1 == ShortGuids.resource
                    && parameters[i].Item2 == ParameterVariant.INTERNAL
                    && parameters[i].Item3 == DataType.RESOURCE)
                    return true;
            }
            return false;
        }

        internal static bool FunctionUsesEntityResourceList(FunctionType function)
        {
            // PhysicsSystem stores DYNAMIC_PHYSICS_SYSTEM on FunctionEntity.resources (not a resource param).
            return function == FunctionType.PhysicsSystem;
        }

        /// <summary>
        /// Function types whose renderable the instancing pass builds.
        /// </summary>
        public static bool FunctionResourcesAreGenerated(FunctionType function)
        {
            switch (function)
            {
                case FunctionType.FogBox:
                case FunctionType.FogSphere:
                case FunctionType.SurfaceEffectBox:
                case FunctionType.SurfaceEffectSphere:
                case FunctionType.ParticleEmitterReference:
                case FunctionType.RibbonEmitterReference:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Function types whose only Commands resource is a marker with no editable payload.
        /// </summary>
        internal static bool FunctionIsMarkerResourceOnly(FunctionType function)
        {
            switch (function)
            {
                case FunctionType.ExclusiveMaster:
                case FunctionType.NavMeshBarrier:
                case FunctionType.TRAV_1ShotClimbUnder:
                case FunctionType.TRAV_1ShotFloorVentEntrance:
                case FunctionType.TRAV_1ShotFloorVentExit:
                case FunctionType.TRAV_1ShotLeap:
                case FunctionType.TRAV_1ShotSpline:
                case FunctionType.TRAV_1ShotVentEntrance:
                case FunctionType.TRAV_1ShotVentExit:
                case FunctionType.TRAV_ContinuousBalanceBeam:
                case FunctionType.TRAV_ContinuousCinematicSidle:
                case FunctionType.TRAV_ContinuousClimbingWall:
                case FunctionType.TRAV_ContinuousLadder:
                case FunctionType.TRAV_ContinuousLedge:
                case FunctionType.TRAV_ContinuousPipe:
                case FunctionType.TRAV_ContinuousTightGap:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Marker resource types written for Commands/RESOURCES round-trip but with no editable payload.
        /// </summary>
        internal static bool IsMarkerOnlyResourceType(ResourceType type)
        {
            switch (type)
            {
                case ResourceType.TRAVERSAL_SEGMENT:
                case ResourceType.NAV_MESH_BARRIER_RESOURCE:
                case ResourceType.EXCLUSIVE_MASTER_STATE_RESOURCE:
                    return true;
                default:
                    return false;
            }
        }

        static cResource EnsureResourceParameter(FunctionEntity entity)
        {
            Parameter param = entity.GetParameter(ShortGuids.resource);
            if (param == null)
            {
                param = new Parameter(ShortGuids.resource, new cResource(entity.shortGUID), ParameterVariant.INTERNAL);
                entity.parameters.Add(param);
            }
            else if (!(param.content is cResource))
            {
                param.content = new cResource(entity.shortGUID);
                param.variant = ParameterVariant.INTERNAL;
            }
            return (cResource)param.content;
        }

        private void goToZone_Click(object sender, EventArgs e)
        {
            List<EditorUtils.ZoneReference> zones = _zonesForSelectedEntity;
            if (zones == null || zones.Count == 0)
                return;

            if (zones.Count == 1)
            {
                GoToZone(zones[0]);
                return;
            }

            /* Clicking the button while its menu is open is how the menu is dismissed: WinForms closes
               the popup on the mouse-down, and this Click arrives on the mouse-up afterwards - so
               opening a new one here would leave the button impossible to toggle off. A click landing
               in the moment after a dismissal IS that dismissal. (The Visible check covers activating
               the button from the keyboard, which never goes through that mouse-down.) */
            if ((DateTime.UtcNow - _zoneMenuClosedAt).TotalMilliseconds < 300)
                return;
            if (_zoneMenu != null && !_zoneMenu.IsDisposed && _zoneMenu.Visible)
            {
                _zoneMenu.Close();
                return;
            }

            /* In more than one zone, so the button has nowhere single to go: offer them under it and
               let the user say which. */
            DisposeZoneMenu();
            ContextMenuStrip menu = new ContextMenuStrip();
            foreach (EditorUtils.ZoneReference zone in zones)
            {
                EditorUtils.ZoneReference target = zone;
                ToolStripMenuItem item = new ToolStripMenuItem(zone.Name);
                item.ToolTipText = "Go to this zone in " + EditorUtils.GetCompositeName(zone.Composite);
                item.Click += (s, args) => GoToZone(target);
                menu.Items.Add(item);
            }
            /* Deliberately not disposed from its own Closed handler: the close is still unwinding when
               that runs, and the next thing to touch the strip throws ObjectDisposedException. The one
               after it takes it away instead, and so does closing the inspector. */
            menu.Closed += (s, args) => _zoneMenuClosedAt = DateTime.UtcNow;
            _zoneMenu = menu;
            menu.Show(goToZone, new Point(0, goToZone.Height));
        }

        private void DisposeZoneMenu()
        {
            ContextMenuStrip menu = _zoneMenu;
            _zoneMenu = null;
            if (menu != null && !menu.IsDisposed)
                menu.Dispose();
        }

        /* The zone was found through the hierarchy the user is standing in, so that is the way to it:
           walk the same instance path rather than opening its composite on its own. Opening it bare
           lost the breadcrumb - and with it any way back up - and in a composite placed more than once
           it also stopped saying WHICH placement's zone this is, which is the whole point of working
           the zones out per instance. */
        private void GoToZone(EditorUtils.ZoneReference zone)
        {
            if (zone?.Zone == null || zone.Composite == null || _compositeDisplay == null)
                return;

            Composite start = zone.From ?? _zoneLookupStartComposite;
            if (start != null && zone.InstancePath != null)
            {
                List<uint> path = new List<uint>(zone.InstancePath) { zone.Zone.shortGUID.AsUInt32 };
                if (_compositeDisplay.ApplyViewerSelectionPath(start, path, true, StepIntoComposite))
                    return;
            }

            //The path no longer walks (something on it was deleted or rewired): show it where it is
            CompositeDisplay display = _compositeDisplay;
            if (Composite != zone.Composite)
                display = _compositeDisplay.CompositeBrowser.LoadComposite(zone.Composite);

            display?.LoadEntity(zone.Zone, true);
        }

        /// <summary>The composite a placement entity places, for walking an instance path.</summary>
        private Composite StepIntoComposite(Entity entity)
        {
            if (entity == null || entity.variant != EntityVariant.FUNCTION)
                return null;

            FunctionEntity function = (FunctionEntity)entity;
            if (function.function.IsFunctionType)
                return null;

            return Content?.Level?.Commands?.GetComposite(function.function);
        }

        /// <summary>
        /// Names the Function button after what it does for the entity shown, as it stands now: Edit Tracks for a
        /// CAGEAnimation, Edit Sequence for a TriggerSequence (or a proxy to one), or the relevant parameter editor.
        /// </summary>
        private void LabelFunctionButton()
        {
            string text = "Function", tip = null;
            if (_entity is ProxyEntity && editFunction.Enabled)
            {
                text = "Edit Sequence";
                tip = "Edit the trigger data this proxy carries for the TriggerSequence it points at";
            }
            else if (_entity is FunctionEntity function && _entityCompositePtr == null && function.function.IsFunctionType)
            {
                switch (function.function.AsFunctionType)
                {
                    case FunctionType.CAGEAnimation:
                        text = "Edit Tracks";
                        tip = "Edit this animation's tracks, keyframes and events";
                        break;
                    case FunctionType.TriggerSequence:
                        text = "Edit Sequence";
                        tip = "Edit the entities this TriggerSequence triggers, and when";
                        break;
                    case FunctionType.Character:
                        text = "Edit Character";
                        tip = "Edit this character's appearance";
                        break;
                    case FunctionType.SplinePath:
                        text = "Edit Points";
                        tip = "Edit the points along this spline";
                        break;
                    case FunctionType.EnvironmentMap:
                        _captureMode = RuntimeUtilsConnection.LiveLink.Connected;
                        editFunction.Enabled = !IsMultiEditing && !EnvironmentMapCapture.Busy;
                        text = EnvironmentMapCapture.Busy ? "Capturing..." : _captureMode ? "Capture Cubemap" : "Edit Cubemap";
                        tip = _captureMode
                            ? "Capture and assign a cubemap in the running game. Use the Texture row to pick an existing cubemap."
                            : "Choose a cubemap texture";
                        break;
                    case FunctionType.ModelReference:
                        text = "Edit Brush";
                        tip = "Resize this brush and change how its faces are textured, or its collision";
                        break;
                }
            }
            if (!editFunction.Enabled && text != "Capturing...")
                text = "Function";
            editFunction.Text = text;
            toolTip1.SetToolTip(editFunction, editFunction.Enabled ? tip : null);
        }

        private void ExplainUnavailableParameter(string name)
        {
            MessageBox.Show(this, $"The '{name}' parameter is missing or read-only. If an alias overrides it, right-click the parameter to jump to the alias.",
                editFunction.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        ShowCompositeInstanceOverrides _instanceOverridesDialog = null;
        CAGEAnimationEditor _cageAnimDialog = null;
        TriggerSequenceEditor _triggerSeqDialog = null;
        CharacterEditor _charEditorDialog = null;
        private void editFunction_Click(object sender, EventArgs e)
        {
            //Proxy to a TriggerSequence: edit the trigger data carried on the proxy itself
            if (Entity.variant == EntityVariant.PROXY)
            {
                if (_triggerSeqDialog != null)
                    _triggerSeqDialog.Close();
                _triggerSeqDialog = new TriggerSequenceEditor(this);
                _triggerSeqDialog.Show();
                return;
            }

            if (Entity.variant != EntityVariant.FUNCTION) return;
            if (_entityCompositePtr != null)
            {
                //Composite Instance
                if (_instanceOverridesDialog != null)
                    _instanceOverridesDialog.Close();
                _instanceOverridesDialog = new ShowCompositeInstanceOverrides(this);
                _instanceOverridesDialog.Show();
            }
            else
            {
                //Function Entity
                switch (((FunctionEntity)Entity).function.AsFunctionType)
                {
                    case FunctionType.CAGEAnimation:
                        Singleton.OnCAGEAnimationEditorOpened?.Invoke();
                        if (_cageAnimDialog != null)
                            _cageAnimDialog.Close();
                        _cageAnimDialog = new CAGEAnimationEditor(this);
                        _cageAnimDialog.Show();
                        //The window writes its edits back as it makes them, so there is nothing to apply
                        //here - only the inspector's own rows to bring up to date with them
                        _cageAnimDialog.FormClosed += CAGEAnimationEditor_Closed;
                        break;
                    case FunctionType.TriggerSequence:
                        if (_triggerSeqDialog != null)
                            _triggerSeqDialog.Close();
                        _triggerSeqDialog = new TriggerSequenceEditor(this);
                        _triggerSeqDialog.Show();
                        break;
                    case FunctionType.Character:
                        //TODO: I think this is only valid for entities with "custom_character_type" set - but working that out requires a complex parse of connected entities. So ignoring for now.
                        if (_charEditorDialog != null)
                            _charEditorDialog.Close();
                        _charEditorDialog = new CharacterEditor(this);
                        _charEditorDialog.Show();
                        break;
                    case FunctionType.SplinePath:
                        if (_gridPanel.EditableParameter("points") is SplineParameterDescriptor points)
                            SplinePopupEditor.Open(points);
                        else
                            ExplainUnavailableParameter("points");
                        break;
                    case FunctionType.EnvironmentMap:
                        if (_captureMode)
                            CaptureCubemapInGame();
                        else if (_gridPanel.EditableParameter("Texture") is TexturePathParameterDescriptor texture)
                            TexturePopupEditor.Open(new[] { texture });
                        else
                            ExplainUnavailableParameter("Texture");
                        break;
                    case FunctionType.ModelReference:
                        if (_brushDialog != null && !_brushDialog.IsDisposed)
                            _brushDialog.Close();
                        _brushDialog = new BrushEditor(Composite, Entity);
                        _brushDialog.Show();
                        break;
                }
            }
        }
        BrushEditor _brushDialog = null;
        private void CAGEAnimationEditor_Closed(object sender, FormClosedEventArgs e)
        {
            if (IsDisposed || !Populated)
                return;
            Reload();
        }

        private void jumpToComposite_Click(object sender, EventArgs e)
        {
            _compositeDisplay.StepIntoEntity(Entity);
        }

        private void changeProxyTarget_Click(object sender, EventArgs e)
        {
            if (Entity is ProxyEntity proxy)
                _compositeDisplay.ChangeProxyTarget(proxy);
        }

        /* What the hierarchy box shows for a dead proxy or alias: that it is dead, what it pointed at, and the stored path */
        private string DeadPathText(Entity entity)
        {
            string path = DescribeStoredPath(entity);
            if (entity is ProxyEntity proxy)
            {
                string target = DeadProxyTargetType(proxy);
                return "UNRESOLVABLE PROXY" + (target == null ? "" : " (was " + target + ")") + ": " + path;
            }
            return "UNRESOLVABLE ALIAS: " + path;
        }

        /* The function type or composite a dead proxy's target had (ProxyEntity.function); null when this
           level has no name for it - a guid tells the user nothing */
        private string DeadProxyTargetType(ProxyEntity proxy)
        {
            if (proxy.function.IsFunctionType)
                return proxy.function.AsFunctionType.ToString();
            Composite composite = Content.Level.Commands.GetComposite(proxy.function);
            return composite != null ? EditorUtils.GetCompositeName(composite) : null;
        }

        /* A proxy's or alias's stored path, hop by hop, naming what each hop reaches and marking the
           first that reaches nothing - read from the level's root for a proxy, from this composite for an
           alias, the way the resolvers do. */
        private string DescribeStoredPath(Entity entity)
        {
            ShortGuid[] path = entity is ProxyEntity proxy ? proxy.proxy?.path : (entity as AliasEntity)?.alias?.path;
            if (path == null || path.Length == 0)
                return "(no path)";

            CATHODE.Commands commands = Content.Level.Commands;
            bool showIds = SettingsManager.GetBool(Settings.ShowShortGuids);
            Composite current = entity is ProxyEntity ? commands.EntryPoints[0] : Composite;
            int first = 0;
            if (entity is ProxyEntity && path.Length > 1)
            {
                //A proxy path starts with the composite it is read from: that is a composite id, not a hop
                Composite named = commands.GetComposite(path[0]);
                if (named != null && current?.GetEntityByID(path[1]) == null)
                    current = named;
                first = 1;
            }

            StringBuilder text = new StringBuilder();
            bool any = false;
            for (int i = first; i < path.Length; i++)
            {
                if (path[i] == ShortGuid.Invalid)
                    break;
                if (i > first && path[i] == path[i - 1])
                    continue; //a doubled hop, which the resolver skips too
                if (any)
                    text.Append(" -> ");
                any = true;
                Entity hop = current?.GetEntityByID(path[i]);
                if (hop == null)
                {
                    text.Append("[" + path[i].ToByteString() + "] MISSING");
                    if (i != path.Length - 1 && path[i + 1] != ShortGuid.Invalid)
                        text.Append(" -> ...");
                    break;
                }
                if (showIds)
                    text.Append("[" + hop.shortGUID.ToByteString() + "] ");
                text.Append(commands.Utils.GetEntityName(current, hop));
                current = hop is FunctionEntity function && !function.function.IsFunctionType ? commands.GetComposite(function.function) : null;
            }
            return text.ToString();
        }

        private void deleteEntity_Click(object sender, EventArgs e)
        {
            //One question and one undo step for a multi-selection, the same as deleting from the list
            if (IsMultiEditing)
                _compositeDisplay.DeleteEntities(new List<Entity>(MultiSelectedEntities));
            else
                _compositeDisplay.DeleteEntity(Entity);
        }
        /// <summary>
        /// Remove FLOAT parameters at 0.0 that exist only as unused pin-delay slots for T_STRING
        /// event names (forward and reverse_). Non-zero delays are kept.
        /// </summary>
        private static void CleanupCageAnimationZeroDelayStringParams(CAGEAnimation anim)
        {
            if (anim?.eventTracks == null || anim.parameters == null) return;

            HashSet<ShortGuid> stringEventPins = new HashSet<ShortGuid>();
            for (int t = 0; t < anim.eventTracks.Count; t++)
            {
                CAGEAnimation.EventTrack track = anim.eventTracks[t];
                if (track?.keyframes == null) continue;
                for (int k = 0; k < track.keyframes.Count; k++)
                {
                    CAGEAnimation.EventTrack.Keyframe key = track.keyframes[k];
                    if (key.track_type != ANIM_TRACK_TYPE.T_STRING) continue;
                    stringEventPins.Add(key.forward);
                    stringEventPins.Add(key.reverse);
                }
            }
            if (stringEventPins.Count == 0) return;

            List<Parameter> toRemove = new List<Parameter>();
            for (int i = 0; i < anim.parameters.Count; i++)
            {
                Parameter param = anim.parameters[i];
                if (param == null || !stringEventPins.Contains(param.name)) continue;
                cFloat asFloat = param.content as cFloat;
                if (asFloat == null) continue;
                if (Math.Abs(asFloat.value) > 0.00001f) continue;
                toRemove.Add(param);
            }

            for (int i = 0; i < toRemove.Count; i++)
                anim.RemoveParameter(toRemove[i]);
        }
    }
}
