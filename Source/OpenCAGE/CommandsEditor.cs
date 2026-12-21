using CATHODE;
using CATHODE.EXPERIMENTAL;
using CATHODE.Scripting;
using CATHODE.Scripting.Internal;
using CathodeLib;
using CathodeLib.ObjectExtensions;
using OpenCAGE.ConfigEditors;
using OpenCAGE.DockPanels;
using OpenCAGE.Popups;
using OpenCAGE.Popups.Configuration_Editors;
using OpenCAGE.Scripts;
using OpenCAGE.UserControls;
using OpenCAGE.UnityConnection;
using OpenCAGE.AnimTrees;
using DiscordRPC;
using Newtonsoft.Json;
using OpenCAGE;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Numerics;
using System.Runtime.Remoting.Contexts;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using WebSocketSharp;
using WebSocketSharp.Server;
using WeifenLuo.WinFormsUI.Docking;
using Task = System.Threading.Tasks.Task;

namespace OpenCAGE
{
    public partial class CommandsEditor : OCGalleryWindow
    {
        public DockPanel DockPanel => dockPanel;

        private CompositeBrowser _compositeBrowser = null;
        public CompositeBrowser CompositeBrowser => _compositeBrowser;

        private CompositeDisplay _compositeDisplay = null;
        public CompositeDisplay CompositeDisplay => _compositeDisplay;

        private EntityInspector _entityInspector = null;
        public EntityInspector EntityInspector => _entityInspector;

        private EntityBrowser _entityBrowser = null;
        public EntityBrowser EntityBrowser => _entityBrowser;

        private EntityList _entityList = null;
        public EntityList EntityList => _entityList;

        private LevelViewerPanel _levelViewerPanel = null;
        public LevelViewerPanel LevelViewerPanel => _levelViewerPanel;

        private EntitySearch _entitySearch = null;
        public EntitySearch EntitySearch => _entitySearch;

        private RenderFiltersPanel _renderFiltersPanel = null;
        public RenderFiltersPanel RenderFiltersPanel => _renderFiltersPanel;

        private SelectLevel _levelSelect = null;

        private DiscordRpcClient _discord;

        private Dictionary<string, ToolStripMenuItem> _levelMenuItems = new Dictionary<string, ToolStripMenuItem>();
        private readonly Dictionary<float, ToolStripMenuItem> _transformGridSnapMenuItems = new Dictionary<float, ToolStripMenuItem>();
        private readonly Dictionary<float, ToolStripMenuItem> _rotationSnapMenuItems = new Dictionary<float, ToolStripMenuItem>();
        private ToolStripMenuItem _vertexSnapMenuItem;

        private Thread _loadThread = null;
        private ProgressUI _progressUI = null;
        private bool _levelLoadInProgress;
        /// <summary>A level is being read in on the loader thread: neither open nor not open yet.</summary>
        public bool IsLevelLoadInProgress => _levelLoadInProgress;
        /// <summary>The level loader thread is still working (the progress flag can be cleared by the viewer before it is done).</summary>
        internal bool IsLevelLoaderRunning => _loadThread != null && _loadThread.IsAlive;
        private System.Windows.Forms.Timer _progressKeepOnTopTimer;
        private bool _cathodeLoadComplete;
        private bool _viewerPopulateFinished;
        private uint _viewerActivePopulateToken;
        private uint _viewerPopulateFinishedToken;
        private int _levelLoadGeneration;
        private uint _populateTokenAtLoadStart;
        private Action<LevelContent> _levelLoadedHandler;
        private const int MaxLevelPanelBuildAttempts = 100;

        private const float DefaultSideDockPortion = 0.22f;
        private const float DefaultEntityInspectorPortion = 0.18f;
        private const double DefaultLeftSearchPortion = 0.28;
        private float _defaultSplitterDistance = 0.25f;
        private int _defaultWidth;
        private int _defaultHeight;
        private FormWindowState _lastWindowState;

        private bool _settingUp = true;

        //A level given on the command line, held until the window is up (see the constructor)
        private string _startupLevel = null;


        public CommandsEditor(string level = null)
        {
            //LocalDebug.CheckAnimKFTypes();


            //LocalDebug.CheckWriteInstanced();

            InitializeComponent();
            UseTitleBar(_titleBar);
            Theming.ThemeManager.ApplyToForm(this);
            //Utilities > Check Level, under Recapture All Cubemaps
            OpenCAGE.Popups.LevelCheckWindow.AttachMenu(recaptureAllCubemapsToolStripMenuItem);
            //Utilities > Compare Levels after Check Level, and Record Edits in its own section at the end
            OpenCAGE.Popups.CompareLevelsWindow.AttachMenu(recaptureAllCubemapsToolStripMenuItem);
            //Utilities > Calculate Alien Vents, after Check Level
            OpenCAGE.Popups.AlienVentsWindow.AttachMenu(recaptureAllCubemapsToolStripMenuItem);
            //Utilities > Generate Map Assets, after Calculate Alien Vents
            OpenCAGE.Popups.MapAssetsWindow.AttachMenu(recaptureAllCubemapsToolStripMenuItem);
            //Utilities > Place AI Markup, after Generate Map Assets
            OpenCAGE.Popups.AIMarkupWindow.AttachMenu(recaptureAllCubemapsToolStripMenuItem);
            //File > Import Scene..., after Import Composites
            OpenCAGE.Popups.SceneImportWindow.AttachMenu(importCompositesMenu);
            //Options > Save/Build > Walk On Downward-Facing Floors, at the end
            NavMeshBakeOptions.AttachMenu(saveBuildToolStripMenuItem);

            Singleton.Editor = this;
            Singleton.LoadGlobals();

            //LocalDebug.GetExclusiveMasters("production/tech_comms");
            //LocalDebug.GetExclusiveMasters("production/hab_airport");

            _discord = new DiscordRpcClient("1152999067207606392");
            _discord.Initialize();
            _discord.SetPresence(new RichPresence() { Assets = new Assets() { LargeImageKey = "icon" } });

            Singleton.OnCompositeSelected += OnCompositeSelectedForDiscord;

            //Live link: script edits and method calls reach the game while it runs the level
            RuntimeUtilsConnection.LiveLink.Initialise();
            //...and the game's camera and the viewport's follow one another as the viewport's Live Link Camera menu says
            RuntimeUtilsConnection.LiveLinkCameraSync.Initialise();
            RuntimeUtilsConnection.LiveLink.Activity += ShowLiveLinkActivity;
            RuntimeUtilsConnection.LiveLink.ConnectionChanged += OnLiveLinkConnectionChanged;

#if USE_DIRTY_TRACKER
            DirtyTracker.OnChanged += OnDirtyChanged;
#endif

            dockPanel.ShowDocumentIcon = true;
            dockPanel.DocumentStyle = DocumentStyle.DockingWindow;
            dockPanel.Configure(vS2015BlueTheme1, vS2015DarkTheme1);
            Theming.ThemeManager.ApplyToDockPanel(dockPanel);
            Theming.ThemeManager.ThemeChanged += ApplyStyle;
            Disposed += (s, args) => Theming.ThemeManager.ThemeChanged -= ApplyStyle;
            ApplyStyle();

            _defaultWidth = Width;
            _defaultHeight = Height;

#if !DEBUG
            //WIP forms
            scriptReadableVariablesToolStripMenuItem.Visible = false;
#endif

            WindowState = SettingsManager.GetString(Settings.WindowState, "Normal") == "Maximized" ? FormWindowState.Maximized : FormWindowState.Normal;
            _lastWindowState = WindowState;
            Width = SettingsManager.GetInteger(Settings.WindowWidth, _defaultWidth);
            Height = SettingsManager.GetInteger(Settings.WindowHeight, _defaultHeight);
            //Never larger than the screen it opens on: a size can be saved on a bigger monitor, or in physical pixels by a
            //session that WPF had made DPI-aware before issue 676 was fixed
            Rectangle workingArea = Screen.FromRectangle(Bounds).WorkingArea;
            Width = Math.Min(Width, workingArea.Width);
            Height = Math.Min(Height, workingArea.Height);
            ApplyMainDockPortionsFromSettings();
            Resize += CommandsEditor_Resize;
            Shown += CommandsEditor_Shown;
            FormClosing += CommandsEditor_FormClosing;

            Singleton.OnEntityAdded += OnEntityAdded;
            Singleton.OnResourceModified += OnResourceModified;
            SetupUndo();
            SetupAiAssistantStatus();
            CrashLog.WatchCrashes(this);

            // Options category menus: open on hover, and stay open when toggling checkable items
            compositeViewerToolStripMenuItem.MouseHover += (sender, e) => { ((ToolStripMenuItem)sender).PerformClick(); };
            compositeViewerToolStripMenuItem.DropDown.Closing += OptionsDropDown_Closing;
            entityDisplayToolStripMenuItem.MouseHover += (sender, e) => { ((ToolStripMenuItem)sender).PerformClick(); };
            entityDisplayToolStripMenuItem.DropDown.Closing += OptionsDropDown_Closing;
            saveBuildToolStripMenuItem.MouseHover += (sender, e) => { ((ToolStripMenuItem)sender).PerformClick(); };
            saveBuildToolStripMenuItem.DropDown.Closing += OptionsDropDown_Closing;
            saveBuildToolStripMenuItem.DropDownOpening += SaveBuildOptionsDropDownOpening;
            miscToolStripMenuItem.MouseHover += (sender, e) => { ((ToolStripMenuItem)sender).PerformClick(); };
            miscToolStripMenuItem.DropDown.Closing += OptionsDropDown_Closing;
            viewportOptionsToolStripMenuItem.DropDown.Closing += OptionsDropDown_Closing;
            viewportOptionsToolStripMenuItem.DropDownOpening += ViewportOptionsDropdownOpening;
            SetupOptions();

            SettingsManager.SettingsChanged += OnSettingsChanged;

            //Populate level list
            List<string> levels = EditorUtils.GetEditableLevels();
            foreach (string name in levels)
                EnsureLevelMenuItem(name);

            //If we have been launched to a level, load that. With the viewport on it waits for the window to be shown: the
            //viewer is embedded into a panel of this window, which has no handle to take it yet - the embed used to wait out
            //its 30 seconds here, before there was any window, and then give up
            string startupLevel = level != null ? ResolveStartupLevel(level, levels) : null;
            if (level != null && startupLevel == null)
            {
                MessageBox.Show("There is no level '" + level + "' in this install to open (-level in the launch options). Choose a level to load instead.",
                    "Level not found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            if (startupLevel != null)
            {
                if (Singleton.ViewportEnabled)
                    _startupLevel = startupLevel;
                else
                    OnLevelSelected(startupLevel);
            }
            //The Select Level window, unless the launch was to open a package (its own window comes up instead, and the picker
            //drew over it) or Options > Misc > Don't Show Level Select On Startup is ticked: File > Load Level opens it then
            else if (!PackageFiles.LaunchedToOpenPackage() && !SettingsManager.GetBool(Settings.DontShowLevelSelectOnStartup))
                loadLevel_Click(null, null);
        }

        /* The level a -level launch option means, as the level list spells it: its full name in any case or slashes, or only its
           last part ('SCI_HUB') when one level ends so. Null when it is none of them - loading a name with no level behind it
           crashed the loader, at every launch until the option was taken out. */
        private static string ResolveStartupLevel(string given, List<string> levels)
        {
            string Tidy(string name) => (name ?? "").Replace('\\', '/').Trim().Trim('"').Trim('/').ToUpperInvariant();
            string wanted = Tidy(given);
            if (wanted.Length == 0)
                return null;
            string exact = levels.FirstOrDefault(o => Tidy(o) == wanted);
            if (exact != null)
                return exact;
            List<string> byLeaf = levels.Where(o => Tidy(o).EndsWith("/" + wanted, StringComparison.Ordinal)).ToList();
            return byLeaf.Count == 1 ? byLeaf[0] : null;
        }

        private void SetupOptions()
        {
            SetupHighlightModeMenu();
            SetupAntialiasingMenu();
            SetupDrawDistanceMenu();
            SetupCubemapCaptureSizeMenu();
            SetupCompositeBrowserModeMenu();
            ConfigureLevelViewerAvailability();

            //Apply every setting's effect on startup through the same single path used for local/external changes
            ApplySettingEffects(null);

            //Launch game is only supported by certain platforms due to having to patch the binary
            switch (Singleton.Platform)
            {
                case PatchManager.Platform.STEAM:
                case PatchManager.Platform.EPIC_GAMES_STORE:
                case PatchManager.Platform.GOG:
                    launchGameBtn.Enabled = true;
                    break;
                default:
                    launchGameBtn.Enabled = false;
                    break;
            }

            //The Live Link menu beside it: only there while the game is running, and only builds the runtime utils support have the live link
            StartLiveLinkMenuWatch();

            //This option is dependent on external tools, so disable if they don't exist
            if (!File.Exists(BehaviourTreeEditorPath))
                behaviourTreesToolStripMenuItem.Enabled = false;

            //Game directory management should not be visible in child processes - until the primary goes away
            manageGameDirectoriesToolStripMenuItem.Visible = Singleton.IsPrimaryInstance;
            if (!Singleton.IsPrimaryInstance)
                WatchForPrimaryInstanceHandover();

#if ENABLE_MOD_PACKAGES
            //Mod packaging lives on the toolbar next to backups
            ToolStripButton modManagerBtn = new ToolStripButton("Mod Manager") { DisplayStyle = ToolStripItemDisplayStyle.Text };
            modManagerBtn.Click += modManagerBtn_Click;
            toolStrip.Items.Insert(toolStrip.Items.IndexOf(manageBackupsBtn) + 1, modManagerBtn);
#endif
            //Menus an older OpenCAGE's Launch Game options wrote over the game's in UI.PAK go back as shipped (in what the Mod
            //Manager keeps too, so UI.PAK doesn't read as a change of the user's), and options still on are set up the new way -
            //beside the game's menus - straight away, as they'd be in place whether the game is launched from OpenCAGE or not
            if (Singleton.IsPrimaryInstance && UiMovieOverrides.PutBackOldMenus(Singleton.PathToAI) && UiMovieOverrides.All.Any(UiMovieOverrides.IsOn))
                UiMovieOverrides.Sync(Singleton.PathToAI);
            //Level UI movies an earlier launch left in come out (the game closed after OpenCAGE did), and View > Level Config is
            //added (CommandsEditor.LevelUi.cs)
            SetUpLevelUi();
            //...a level's launch settings likewise, and View > Level Config > Level Launch Settings (CommandsEditor.LevelLaunch.cs)
            SetUpLevelLaunch();
            Modding.ModServices.CaptureSmallFilesInBackground();

            versionToolStripMenuItem.Text = "Version " + ProductVersion;

            //Package files (.ocp / .omp) can be dropped anywhere on the window to open them
            PackageDropTarget.Attach(this);

            _settingUp = false;
        }

        private void ApplyStyle()
        {
            if (IsDisposed) return;
            BackColor = Theming.OCStyle.Canvas;
            toolStrip.BackColor = Theming.OCStyle.Surface;
            statusStrip.BackColor = Theming.OCStyle.Surface;
            statusText.ForeColor = Theming.OCStyle.Muted;
            if (_aiAssistantStatus != null)
            {
                _aiAssistantStatus.BackColor = Theming.ThemeManager.IsDark ? Theming.OCStyle.Fill : Theming.OCStyle.LightActiveFill;
                _aiAssistantStatus.ForeColor = Theming.ThemeManager.IsDark ? Color.White : Theming.OCStyle.Text;
            }
            dockPanel.ApplyStyle();
            _titleBar?.Invalidate(true);
            toolStrip?.Invalidate(true);
            statusStrip?.Invalidate(true);
            Invalidate(true);
        }

#if ENABLE_MOD_PACKAGES
        ModManagerForm _modManager = null;
        private void modManagerBtn_Click(object sender, EventArgs e)
        {
            if (_modManager != null)
            {
                _modManager.FormClosed -= _modManager_FormClosed;
                _modManager.Close();
            }

            _modManager = new ModManagerForm();
            _modManager.Show();
            _modManager.FormClosed += _modManager_FormClosed;
        }
        private void _modManager_FormClosed(object sender, FormClosedEventArgs e)
        {
            _modManager = null;
        }
        /// <summary>Open the Mod Manager, and import a package into its library if one is given.</summary>
        public void OpenModManager(string packagePath)
        {
            //Reuse a manager that is up: a scan or a selection in it should not be thrown away for each file
            if (_modManager == null || _modManager.IsDisposed)
                modManagerBtn_Click(this, EventArgs.Empty);
            else
                _modManager.Activate();
            if (!string.IsNullOrEmpty(packagePath))
                _modManager?.ImportPackageFile(packagePath);
        }
#endif

        private void OnEntityAdded(Entity e)
        {
            //Entities made, not ones coming back: an undo or redo puts back one that was already counted, and an alias (each
            //deep-selected entity gets one) overrides an entity that is already there
            if (e == null || e is AliasEntity || OpenCAGE.Undo.UndoStack.Current.IsApplying)
                return;
            Steam.CountTowards(Steam.Achievements.ONE_HUNDRED_ENTITIES);
        }

        private void OnResourceModified()
        {
            Steam.UnlockAchievement(Steam.Achievements.ASSETS_MODIFIED);
        }

        // Keep option toggle menus open after clicking a checkable item so ticks stay visible.
        // Still close on outside click, focus loss, Escape, etc.
        private void OptionsDropDown_Closing(object sender, ToolStripDropDownClosingEventArgs e)
        {
            if (e.CloseReason == ToolStripDropDownCloseReason.ItemClicked)
                e.Cancel = true;
        }

        private void CommandsEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            //A save still writing the level (a build pumps messages as it runs, with this window disabled - the taskbar can
            //still ask it to close), or an import or export holding the editor (EditorBusy): the editor isn't taken down
            //under it. Windows shutting down, or a crash, still close it.
            if ((_saveInProgress || EditorBusy.Active) && e.CloseReason != CloseReason.WindowsShutDown && e.CloseReason != CloseReason.TaskManagerClosing && !Program.ExitingAfterCriticalError)
            {
                e.Cancel = true;
                return;
            }

            //An AI assistant part-way through a tool call is asked about first (see CommandsEditor.Mcp.cs)
            if (!ConfirmCloseWhileAiAssistantWorks() || !TryConfirmCloseWithOptionalSave())
            {
                e.Cancel = true;
                return;
            }

            //Breakpoints set from here would stop the game with nothing left to let it go on
            RuntimeUtilsConnection.LiveLinkDebugger.DisarmOnLeave();
            _primaryInstanceTimer?.Stop();
            //A closing primary must not accept package files it can no longer open
            PackageHandover.StopServer();
            MCP.McpServer.Stop();
            SettingsManager.SettingsChanged -= OnSettingsChanged;

            // Cancel in-flight loads so a completing background thread cannot touch this form after dispose
            _levelLoadGeneration++;
            if (_levelLoadedHandler != null)
            {
                Singleton.OnLevelLoaded -= _levelLoadedHandler;
                _levelLoadedHandler = null;
            }

            KillBehaviourTreeEditor();
            HideLoadProgressUI();
            KillLevelViewer();
            SaveSplitterDistances();
        }

        private bool TryConfirmCloseWithOptionalSave()
        {
            //A crash is taking the application down (Program.HandleError): nothing to ask, and no save to offer
            if (Program.ExitingAfterCriticalError)
                return true;

            if (!SettingsManager.GetBool(Settings.PromptSaveOnClose))
                return true;

            if (_compositeBrowser?.Content?.Level == null)
                return true;

#if USE_DIRTY_TRACKER
            if (!DirtyTracker.IsDirty)
                return true;
#endif

            string levelName = _compositeBrowser.Content.Level.Name;
            //Asked as the user's own box: an AI assistant's call may still be running underneath it
            DialogResult result = MCP.McpDialogs.AskUser(
                "Save \"" + levelName + "\" before closing OpenCAGE?",
                "Save level?",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Question);

            if (result == DialogResult.Cancel)
                return false;

            if (result == DialogResult.Yes)
                SaveLevel(false, successMsg: false, allowLaunchGame: false);

            return true;
        }

        private void CommandsEditor_Shown(object sender, EventArgs e)
        {
            dockPanel?.PerformLayout();
            _compositeDisplay?.RefreshInnerDockLayoutAfterResize();

            //The entity lists show each function type's category icon, which comes from the shipped tables (flowgraphs.dat,
            //info.dat): read them now, off this thread, not when the first level load builds the entity palette
            Task.Run(() =>
            {
                try
                {
                    System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(CustomTable).TypeHandle);
                    System.Runtime.CompilerServices.RuntimeHelpers.RunClassConstructor(typeof(FlowgraphLayoutManager).TypeHandle);
                }
                catch (Exception) { } //the first real use reports it
            });

            //The level given on the command line, now there is a window to embed the viewer in. Started ahead of everything
            //below, which sees it loading just as it did when it started in the constructor (a package file waits for it).
            //Painted first: launching and embedding the viewer holds this thread for a few seconds.
            if (_startupLevel != null)
            {
                string level = _startupLevel;
                _startupLevel = null;
                Update();
                OnLevelSelected(level);
            }

            /* Harvest the shader permutation database if this install has no database yet. It only
             * widens what the material editor can offer, so it runs itself once in the background
             * rather than waiting to be asked - nothing here blocks, and a failure just leaves the
             * editor with the permutations each level already carries. */
            Modding.ShaderDatabase.EnsureBuiltInBackground(Singleton.PathToAI,
                msg => SetIdleStatus("Shader database: " + msg),
                () => SetIdleStatus(null));

            //Double-clicked package files reach the running OpenCAGE through a pipe the primary serves
            //(and a stash file it watches); one this process was launched with is opened now the window is up
            if (PrimaryInstanceLock.IsHeld)
                StartPackageHandoverServer();
            PackageFiles.OpenPending();

            _shown = true;
            ApplyAiAssistantSetting();

            //The live link may have been switched on (and tried) at startup, before this window had a handle to report to
            OnLiveLinkConnectionChanged();
            //...and the game may be running already, for the Live Link menu
            RefreshLiveLinkMenu();
        }

        /* Serve the package handover pipe (see PackageHandover): files arrive on its thread and are queued on ours */
        private void StartPackageHandoverServer()
        {
            PackageHandover.StartServer(path =>
            {
                try
                {
                    if (!IsDisposed)
                        BeginInvoke(new Action(() => PackageFiles.Open(path)));
                }
                catch { }
            });
        }

        //UI: remember width/height of editor
        private void CommandsEditor_Resize(object sender, EventArgs e)
        {
            switch (WindowState)
            {
                case FormWindowState.Normal:
                    SettingsManager.SetInteger(Settings.WindowWidth, Width);
                    SettingsManager.SetInteger(Settings.WindowHeight, Height);
                    break;
                case FormWindowState.Maximized:
                    break;
            }
            SettingsManager.SetString(Settings.WindowState, WindowState.ToString());

            // Maximize/restore often skip a full layout pass - nudge the dock panel once.
            if (WindowState != _lastWindowState && WindowState != FormWindowState.Minimized)
            {
                _lastWindowState = WindowState;
                BeginInvoke(new Action(() =>
                {
                    if (IsDisposed || Disposing || dockPanel == null || dockPanel.IsDisposed)
                        return;
                    dockPanel.PerformLayout();
                    _compositeDisplay?.RefreshInnerDockLayoutAfterResize();
                }));
            }
            else
            {
                _lastWindowState = WindowState;
            }
        }

        private static double ClampDockPortion(double portion)
        {
            return Math.Max(0.05, Math.Min(0.95, portion));
        }

        private static double LoadDockPortionSetting(float savedPortion, double defaultPortion)
        {
            if (savedPortion <= 0f)
                return defaultPortion;
            return ClampDockPortion(savedPortion);
        }

        private void ApplyMainDockPortionsFromSettings()
        {
            if (dockPanel == null)
                return;

            dockPanel.DockLeftPortion = LoadDockPortionSetting(
                SettingsManager.GetFloat(Settings.DockSplitterLeft, DefaultSideDockPortion),
                DefaultSideDockPortion);
            dockPanel.DockRightPortion = LoadDockPortionSetting(
                SettingsManager.GetFloat(Settings.DockSplitterRight, DefaultEntityInspectorPortion),
                DefaultEntityInspectorPortion);
            dockPanel.DockBottomPortion = LoadDockPortionSetting(
                SettingsManager.GetFloat(Settings.DockSplitterBottom, _defaultSplitterDistance),
                _defaultSplitterDistance);
        }

        private void SaveSplitterDistances()
        {
            if (dockPanel == null)
                return;

            try
            {
                SettingsManager.SetFloat(
                    Settings.DockSplitterLeft,
                    (float)ClampDockPortion(dockPanel.DockLeftPortion));
                SettingsManager.SetFloat(
                    Settings.DockSplitterRight,
                    (float)ClampDockPortion(dockPanel.DockRightPortion));
                SettingsManager.SetFloat(
                    Settings.DockSplitterBottom,
                    (float)ClampDockPortion(dockPanel.DockBottomPortion));

                _compositeDisplay?.SaveInnerDockLayout();
            }
            catch
            {
            }
        }
        private void OnCompositeSelectedForDiscord(Composite composite)
        {
            //The presence is never worth losing the editor over (Discord throws on a line over 128 bytes, and names can be longer)
            try
            {
                RichPresence newPresence = _discord.CurrentPresence.Copy();
                newPresence.Details = PresenceText("Level: " + (_compositeBrowser?.Content?.Level?.Name ?? "No Level"));
                newPresence.State = PresenceText("Composite: " + EditorUtils.GetCompositeName(composite));
                _discord.SetPresence(newPresence);
                _discord.UpdateStartTime();
            }
            catch { }

            if (_compositeBrowser?.Content?.Level == null)
                Steam.UpdatePresence(Steam.RichPresences.NO_PRESENCE);
            else
                Steam.UpdatePresence(Steam.RichPresences.EditingLevel, _compositeBrowser.Content.Level.Name);
        }
        /* Discord takes at most 128 bytes (UTF-8) a line: anything longer is cut short, ending in "..." */
        private static string PresenceText(string text)
        {
            if (System.Text.Encoding.UTF8.GetByteCount(text) <= 128) return text;
            while (text.Length > 0 && System.Text.Encoding.UTF8.GetByteCount(text) > 125)
                text = text.Substring(0, text.Length - 1);
            return text + "...";
        }

        private void OnDirtyChanged(bool dirty) => UpdateTitle();
        private void UpdateTitle()
        {
            //The dirty tracker clears on OnLevelLoaded, which is raised on the level loader's thread
            if (IsDisposed)
                return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(UpdateTitle)); }
                catch (ObjectDisposedException) { }
                catch (InvalidOperationException) { }
                return;
            }

            string title = "OpenCAGE";

            if (SettingsManager.GetBool(Settings.ShowGamePlatform))
            {
                switch (Singleton.Platform)
                {
                    case PatchManager.Platform.STEAM:
                        title += " - Steam";
                        break;
                    case PatchManager.Platform.EPIC_GAMES_STORE:
                        title += " - Epic Games Store";
                        break;
                    case PatchManager.Platform.GOG:
                        title += " - GOG";
                        break;
                    case PatchManager.Platform.WINDOWS_STORE:
                        title += " - Windows Store";
                        break;
                    case PatchManager.Platform.SWITCH:
                        title += " - Nintendo Switch";
                        break;
                    case PatchManager.Platform.IOS_ANDROID:
                        title += " - Mobile";
                        break;
                    case PatchManager.Platform.MAC_LINUX:
                        title += " - Mac/Linux";
                        break;
                    default:
                        title += " - Unknown Platform";
                        break;
                }
            }

            if (_compositeBrowser == null)
            {
                this.Text = title;
            }
            else
            {
                //A level in a folder of ENV (PRODUCTION, DLC...) shows the folder after its name; one directly in ENV has none to show
                string levelName = _compositeBrowser.Content.Level.Name;
                int folderEnd = levelName.LastIndexOfAny(new[] { '/', '\\' });
                this.Text = title + " - " + (folderEnd < 0 ? levelName : levelName.Substring(folderEnd + 1) + " (" + levelName.Substring(0, folderEnd) + ")");
            }

#if USE_DIRTY_TRACKER
            if (DirtyTracker.IsDirty)
                this.Text += " [UNSAVED CHANGES]";
#endif
        }

        public void LoadLevel(string level)
        {
            OnLevelSelected(level);
        }

        /// <summary>
        /// Load a level the user chose to open (the Load Level menu and picker, Create Level), first offering to save the open
        /// level when it has unsaved changes. False when they cancelled, or the save they asked for didn't happen (it said why).
        /// <see cref="LoadLevel"/> doesn't ask: a reload after the level's files changed on disk (the Mod Manager, a backup
        /// restore, an import) must not save the old copy over them, and an assistant's load_level has its own check.
        /// </summary>
        public bool LoadLevelAskingToSave(string level)
        {
            if (!ConfirmSaveBeforeLevelChange(level))
                return false;
            OnLevelSelected(level);
            return true;
        }

        /* Loading a level closes the one open, and its unsaved changes go with it: offered a save first, as Launch Game and
           the viewport offer one. True to go ahead with the load. */
        private bool ConfirmSaveBeforeLevelChange(string nextLevel)
        {
            //FRONTEND is refused by the load itself, which leaves the open level as it is
            if (nextLevel == null || EditorUtils.IsFrontend(nextLevel.ToUpper()) || _compositeBrowser?.Content?.Level == null)
                return true;
            if (!DirtyTracker.IsDirty)
                return true;

            string levelName = _compositeBrowser.Content.Level.Name;
            bool sameLevel = string.Equals(levelName.Replace('\\', '/'), nextLevel.Replace('\\', '/'), StringComparison.OrdinalIgnoreCase);
            //Asked as the user's own box: an AI assistant's call may still be running underneath it
            DialogResult answer = MCP.McpDialogs.AskUser(
                "\"" + levelName + "\" has unsaved changes. " +
                (sameLevel ? "Loading it again from disk will lose them." : "Loading " + nextLevel.ToUpper() + " closes it, and they will be lost.") +
                "\n\nSave \"" + levelName + "\" first?",
                "Save level?",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Warning);
            if (answer == DialogResult.Cancel)
                return false;
            if (answer == DialogResult.Yes)
            {
                SaveLevel(false, successMsg: false, allowLaunchGame: false);
                //Not saved after all (a backup running, or the save failed - it said why): stay on this level
                if (DirtyTracker.IsDirty)
                    return false;
            }
            return true;
        }

        /// <summary>Close the Load Level picker if it is open - before something that must not race a level load.</summary>
        public void CloseLevelPicker()
        {
            _levelSelect?.Close();
        }

        /// <summary>Open the Load Level picker (when the open level can't be shown any more, say).</summary>
        internal void ShowLevelPicker()
        {
            loadLevel_Click(null, null);
        }

        /// <summary>
        /// Load the open level again from disk, after something else changed its files (the Mod Manager). The viewport
        /// starts afresh too when <paramref name="restartViewport"/>: it keeps what every level shares (the global textures)
        /// as it first read it.
        /// </summary>
        internal void ReloadLevel(bool restartViewport)
        {
            string level = _compositeBrowser?.Content?.Level?.Name;
            if (level == null)
                return;
            CloseLevelPicker();
            if (restartViewport)
                KillLevelViewer();
            LoadLevel(level);
        }

        /// <summary>
        /// Save the open level as File > Save Level does, without the messages after. A save that fails throws (saying why)
        /// instead of showing its box, and doesn't leave its progress window up.
        /// </summary>
        internal void SaveLevelQuietly()
        {
            try
            {
                SaveLevelCore(false, false, false, throwOnFailure: true);
            }
            catch
            {
                statusText.Text = "";
                Cursor.Current = Cursors.Default;
                CloseProgressUI();
                throw;
            }
        }

        /// <summary>Start the viewport afresh if it's running, so it reads what every level shares (the global textures) again.</summary>
        internal void RestartLevelViewerIfRunning()
        {
            if (_levelViewerPanel?.IsRunning == true)
                RestartLevelViewer();
        }

        private void loadLevel_Click(object sender, EventArgs e)
        {
            if (_levelSelect == null)
            {
                _levelSelect = new SelectLevel();
                _levelSelect.Show();
                _levelSelect.FormClosed += OnLevelSelectClosed;
                _levelSelect.OnLevelSelected += level => LoadLevelAskingToSave(level);
            }
        }
        private void OnLevelSelectClosed(object sender, FormClosedEventArgs e)
        {
            _levelSelect = null;
        }
        private void createLevelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new CreateLevel().Show();
        }
        private void importCompositesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!LevelIsOpenForPorting()) return;
            new ImportComposites(false, _compositeBrowser.Content.Level.Name).Show();
        }
        private void portCompositesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!LevelIsOpenForPorting()) return;
            new ExportComposite(null).Show();
        }
        /* The same two ports, but by way of a file: for carrying composites to another install or
           another machine rather than to another level here. */
        private void exportCompositesToDiskToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!LevelIsOpenForPorting()) return;
            new ExportCompositeArchive(null).Show();
        }
        private void utilitiesMenu_DropDownOpening(object sender, EventArgs e)
        {
            //Recapturing needs a level open; while a recapture runs, the item stops it
            recaptureAllCubemapsToolStripMenuItem.Enabled = _compositeBrowser?.Content?.Level != null && (!EnvironmentMapCapture.Busy || _recapturingAll);
            recaptureAllCubemapsToolStripMenuItem.Text = _recapturingAll ? (_stopRecapture ? "Stopping After This Cubemap..." : "Stop Recapturing Cubemaps") : "Recapture All Cubemaps";
        }

        //Recapture All Cubemaps running, and asked to stop
        private bool _recapturingAll = false, _stopRecapture = false;

        /* Every environment map's cubemap captured again in the running game, one after another (see EnvironmentMapCapture):
           each one placed exactly once in the level, as a step of its own on the undo history. The editor stays usable
           meanwhile; the menu item stops it after the cubemap being captured. */
        private async void recaptureAllCubemapsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_recapturingAll)
            {
                _stopRecapture = true;
                return;
            }
            Level level = _compositeBrowser?.Content?.Level;
            if (level?.Commands == null || EnvironmentMapCapture.Busy)
                return;
            if (!RuntimeUtilsConnection.LiveLink.Connected)
            {
                MessageBox.Show("Recapturing cubemaps needs the game running this level, connected over Live Link: launch it from Launch Game with Live Link ticked, then try again.",
                    "Recapture All Cubemaps", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            RuntimeUtilsConnection.LiveLink.GameStatus status = await RuntimeUtilsConnection.LiveLink.Status();
            if (!status.IsRunning(level.Commands))
            {
                MessageBox.Show(status.Reply.Ok ? "The game isn't running " + level.Name + " - load it in the game (as saved), then try again." : "The game didn't answer: " + status.Reply.Message,
                    "Recapture All Cubemaps", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<EnvironmentMapCapture.Target> targets = EnvironmentMapCapture.LevelTargets(level.Commands, out List<EnvironmentMapCapture.Skipped> skipped);
            if (targets.Count == 0)
            {
                MessageBox.Show(level.Name + " has no environment maps placed in it to capture" + (skipped.Count != 0 ? " (" + skipped.Count + " are placed in more than one place, or not at all)" : "") + ".",
                    "Recapture All Cubemaps", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            int minutes = Math.Max(1, (int)Math.Ceiling(targets.Count * 4.5 / 60.0));
            string question = "Capture all " + targets.Count + " of " + level.Name + "'s environment map cubemaps again in the running game?\n\n"
                + "The game's camera goes to each in turn, a few seconds each (about " + minutes + " minute" + (minutes == 1 ? "" : "s") + " in all): keep the game running and unpaused meanwhile. "
                + "Each new cubemap replaces the one its environment map used, which is deleted if nothing else uses it, and each is its own step on the undo history. "
                + "Choose Recapture All Cubemaps again from the Utilities menu to stop."
                + (skipped.Count != 0 ? "\n\n" + skipped.Count + " can't be captured, as they're placed in more than one place or not at all." : "");
            if (MessageBox.Show(question, "Recapture All Cubemaps", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            _recapturingAll = true;
            _stopRecapture = false;
            ProgressUI progress = new ProgressUI();
            progress.ShowCounted("Recapturing cubemaps", targets.Count);
            List<(EnvironmentMapCapture.Target target, EnvironmentMapCapture.Outcome outcome)> results;
            try
            {
                results = await EnvironmentMapCapture.CaptureAllAsync(level, targets, new EnvironmentMapCapture.Options() { FaceSize = EnvironmentMapCapture.ConfiguredFaceSize },
                    (done, text) =>
                    {
                        progress.SetCount(done);
                        if (text != null)
                            ShowLiveLinkActivity("Live Link: (" + (done + 1) + " of " + targets.Count + ") " + text);
                    },
                    () => _stopRecapture);
            }
            finally
            {
                _recapturingAll = false;
                _stopRecapture = false;
                progress.Close();
                progress.Dispose();
            }

            //What came of it
            List<EnvironmentMapCapture.Outcome> captured = results.Where(o => o.outcome.Ok).Select(o => o.outcome).ToList();
            List<string> failed = results.Where(o => !o.outcome.Ok)
                .Select(o => level.Commands.Utils.GetEntityName(o.target.Composite, o.target.Entity) + " in " + EditorUtils.GetCompositeName(o.target.Composite) + ": " + o.outcome.Message).ToList();
            bool needsBuild = captured.Any(o => o.NeedsBuild);
            string summary = "Captured " + captured.Count + " of " + targets.Count + " cubemaps"
                + (captured.Count(o => o.PreviousDeleted) is int deleted && deleted != 0 ? ", deleting " + deleted + " old one" + (deleted == 1 ? "" : "s") + " nothing else used" : "") + ".";
            if (results.Count < targets.Count)
                summary += "\n\nStopped" + (failed.Count != 0 ? " after the last one failed" : "") + ", leaving " + (targets.Count - results.Count) + " not recaptured.";
            if (failed.Count != 0)
                summary += "\n\nNot captured:\n" + string.Join("\n", failed.Take(8)) + (failed.Count > 8 ? "\n... and " + (failed.Count - 8) + " more" : "");
            if (captured.Any(o => o.Capture?.ZonesStillStreaming == true))
                summary += "\n\nThe zones round " + captured.Count(o => o.Capture?.ZonesStillStreaming == true) + " of them were still streaming in, so parts may be missing: capture those again from their Capture buttons.";
            if (captured.Count != 0)
                summary += "\n\n" + (needsBuild ? "Use File > Save and Build Level" : "Save") + ", then load the level again in the game to see them there.";
            ShowLiveLinkActivity("Live Link: captured " + captured.Count + " of " + targets.Count + " cubemaps");
            MessageBox.Show(summary, "Recapture All Cubemaps", MessageBoxButtons.OK, failed.Count != 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            if (_entityInspector != null && !_entityInspector.IsDisposed)
                _entityInspector.Reload();
        }

        private void importCompositesFromDiskToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //No level need be open: the import window asks which level on disk to import into when none is
            string archivePath;
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Import composites from disk";
                dialog.Filter = CompositeArchive.FileFilter;
                dialog.CheckFileExists = true;
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;
                archivePath = dialog.FileName;
            }
            PackageFiles.CloseActiveImport();
            PackageFiles.Open(archivePath);
        }
        private bool LevelIsOpenForPorting()
        {
            if (_compositeBrowser?.Content?.IsLevelDataLoaded == true)
                return true;
            MessageBox.Show("Load a level first.", "No level loaded", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        private void ExportScene_Click(object sender, EventArgs e)
        {
            Level level = _compositeBrowser?.Content?.Level;
            if (level?.Commands == null || IsLevelLoadInProgress) return;
            using (var dialog = new Popups.SceneExportWindow(level))
                dialog.ShowDialog(this);
        }

        private void FileMenu_DropDownOpening(object sender, EventArgs e)
        {
            exportSceneMenu.Enabled = _compositeBrowser?.Content?.Level?.Commands != null && !IsLevelLoadInProgress;
            List<string> levels;
            try
            {
                levels = EditorUtils.GetEditableLevels();
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                // A folder may be moving. Keep the last list and retry on the next opening.
                Debug.Log("File menu", ex.Message);
                return;
            }

            if (levels.SequenceEqual(loadLevel.DropDownItems.Cast<ToolStripMenuItem>().Select(item => item.Text)))
                return;

            string current = _compositeBrowser?.Content?.Level?.Name;
            foreach (ToolStripMenuItem item in _levelMenuItems.Values)
                item.Dispose();
            _levelMenuItems.Clear();
            foreach (string name in levels)
                EnsureLevelMenuItem(name).Checked = name == current;
        }

        // A newly created level can be opened before the File menu is refreshed.
        private ToolStripMenuItem EnsureLevelMenuItem(string level)
        {
            if (_levelMenuItems.TryGetValue(level, out ToolStripMenuItem item))
                return item;

            item = new ToolStripMenuItem(level);
            item.Click += OnLevelSelected;
            loadLevel.DropDownItems.Add(item);
            _levelMenuItems.Add(level, item);
            return item;
        }
        private void OnLevelSelected(object sender, EventArgs e)
        {
            LoadLevelAskingToSave(((ToolStripMenuItem)sender).Text);
        }
        private void OnLevelSelected(string level)
        {
            if (level == null)
                return;
            level = level.ToUpper();

            //Not on top of a level still being read: closing it would pull its content out from under the loader thread
            //(a backup restore or package import asking for a reload while one runs)
            if (IsLevelLoaderRunning)
            {
                MessageBox.Show("A level is still loading. Wait for it to finish, then load " + level + " again.", "Level still loading", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            //...nor under an import or export part-way through the open level (EditorBusy)
            if (EditorBusy.Active)
            {
                MessageBox.Show("OpenCAGE is busy importing or exporting composites. Wait for it to finish, then load " + level + " again.", "Import or export running", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            //A level picker still open beside the loading level could start a second load on top of it
            CloseLevelPicker();

            //The menu level is the base every new level is built from, not something to edit
            if (EditorUtils.IsFrontend(level))
            {
                MessageBox.Show("FRONTEND is the game's menu level and cannot be edited.\nUse File -> Create Level to start a level of your own from it.", "Not an editable level", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (_compositeBrowser == null)
                    loadLevel_Click(null, null);
                return;
            }

            SettingsManager.SetString(Settings.LastSelectedLevel, level);

            bool hadPreviousLevel = _compositeBrowser != null;
            if (hadPreviousLevel)
            {
                Singleton.Editor.DockPanel.ActiveAutoHideContent = null;
                string oldLevelName = _compositeBrowser.Content?.Level?.Name;
                if (oldLevelName != null && _levelMenuItems.TryGetValue(oldLevelName, out ToolStripMenuItem oldLevelItem))
                    oldLevelItem.Checked = false;

                CloseLevelPanels();
            }

#if DEBUG
            //if (Directory.Exists(Singleton.PathToAI + "\\LatestBuiltData\\ENV"))
            //{
            //    Directory.Delete(Singleton.PathToAI + "\\DATA\\ENV\\" + level, true);
            //    CopyFilesRecursively(Singleton.PathToAI + "\\LatestBuiltData\\ENV\\" + level, Singleton.PathToAI + "\\DATA\\ENV\\" + level);
            //}
#endif

            _compositeBrowser = new CompositeBrowser(level);
            BeginLevelLoadTracking();

            _viewerActivePopulateToken = 0;
            _cathodeLoadComplete = false;
            _viewerPopulateFinished = !Singleton.ViewportEnabled;
            _populateTokenAtLoadStart = _viewerPopulateFinishedToken;

            HideLoadProgressUI();
            ShowLoadProgressLoading(_compositeBrowser.Content.Level);
            EnableButtons(false, "Loading " + _compositeBrowser.Content.Level.Name + "...");

            if (hadPreviousLevel)
            {
                GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, true);
                GC.WaitForPendingFinalizers();
            }

            PrepareLevelLoadWorkspace();
            BeginParallelLevelViewerLoad(_compositeBrowser.Content.Level.Name);

            _loadThread = new Thread(ThreadedLevelLoader);
            _loadThread.Start();

            EnsureLevelMenuItem(_compositeBrowser.Content.Level.Name).Checked = true;
            UpdateTitle();

            if (Singleton.ViewportEnabled && SettingsManager.GetBool(Settings.ResetRenderFilters))
            {
                foreach (RenderFilterDefinitions.Definition definition in RenderFilterDefinitions.All)
                {
                    RenderFilters.SetEnabled(definition.FunctionType, definition.DefaultEnabled);
                }
                UnityConnection.Send.SendRenderFilterPacket();
                _renderFiltersPanel?.RefreshFilters();
            }

            Steam.UnlockAchievement(Steam.Achievements.FIRST_LOAD);
        }

        private void ThreadedLevelLoader()
        {
            int loadGeneration = _levelLoadGeneration;
#if !CATHODE_FAIL_HARD
            try
            {
#endif
                _compositeBrowser.Content.Load();
                if (loadGeneration != _levelLoadGeneration)
                    return;

                if (_compositeBrowser.Content.Level?.Commands == null || !_compositeBrowser.Content.Level.Commands.Loaded)
                    UnityConnection.Send.NotifyLevelLoadAborted();
#if !CATHODE_FAIL_HARD
            }
            catch
            {
                if (loadGeneration != _levelLoadGeneration)
                    return;

                UnityConnection.Send.NotifyLevelLoadAborted();
                try
                {
                    this.BeginInvoke(new Action(() =>
                    {
                        if (IsDisposed || Disposing || loadGeneration != _levelLoadGeneration)
                            return;

                        EndViewerPopulateProgress(0, forceClose: true);
                        EnableButtons(true, "");
                        //TODO: warn!
                    }));
                }
                catch (ObjectDisposedException) { }
            }
#endif
        }

        private void BeginLevelLoadTracking()
        {
            if (_levelLoadedHandler != null)
            {
                Singleton.OnLevelLoaded -= _levelLoadedHandler;
                _levelLoadedHandler = null;
            }

            _levelLoadGeneration++;
            int loadGeneration = _levelLoadGeneration;

            _levelLoadedHandler = content =>
            {
                Singleton.OnLevelLoaded -= _levelLoadedHandler;
                _levelLoadedHandler = null;

                if (loadGeneration != _levelLoadGeneration)
                    return;

                ShowLevelPanelsWhenLoaded(content, loadGeneration);
            };
            Singleton.OnLevelLoaded += _levelLoadedHandler;
        }

        private void StartProgressKeepOnTop()
        {
            StopProgressKeepOnTop();

            _progressKeepOnTopTimer = new System.Windows.Forms.Timer();
            _progressKeepOnTopTimer.Interval = 200;
            _progressKeepOnTopTimer.Tick += (s, e) =>
            {
                if (_progressUI == null || _progressUI.IsDisposed)
                {
                    StopProgressKeepOnTop();
                    return;
                }

                _progressUI.KeepOnTop();
            };
            _progressKeepOnTopTimer.Start();
        }

        private void StopProgressKeepOnTop()
        {
            if (_progressKeepOnTopTimer == null)
                return;

            _progressKeepOnTopTimer.Stop();
            _progressKeepOnTopTimer.Dispose();
            _progressKeepOnTopTimer = null;
        }

        private void CloseProgressUI()
        {
            StopProgressKeepOnTop();

            if (_progressUI != null && !_progressUI.IsDisposed)
            {
                _progressUI.Close();
                _progressUI.Dispose();
                _progressUI = null;
            }
        }

        private void EnsureProgressUI()
        {
            if (IsDisposed || Disposing)
                return;

            if (_progressUI == null || _progressUI.IsDisposed)
                _progressUI = new ProgressUI();
        }

        private void ShowLoadProgressLoading(Level level)
        {
            if (level == null || IsDisposed || Disposing)
                return;

            CloseProgressUI();
            EnsureProgressUI();
            if (_progressUI == null)
                return;

            _progressUI.ShowLevelLoading(level);
            StartProgressKeepOnTop();
            _levelLoadInProgress = true;
        }

        private void ShowLoadProgressPopulating(string displayLabel)
        {
            if (IsDisposed || Disposing)
                return;

            EnsureProgressUI();
            if (_progressUI == null)
                return;

            _progressUI.ShowViewerPopulating(displayLabel);
            StartProgressKeepOnTop();
        }

        private void HideLoadProgressUI()
        {
            _levelLoadInProgress = false;
            CloseProgressUI();
        }

        private void ShowViewerPopulateMarquee(string displayLabel)
        {
            ShowLoadProgressPopulating(displayLabel);
        }

        private void FinishLevelLoadProgress()
        {
            ResetLevelLoadProgressState();
            HideLoadProgressUI();

            if (Singleton.ViewportEnabled)
                _compositeDisplay?.ShowLevelViewerPanel(activate: false);
        }

        internal void ShowViewerPopulateProgress(string levelName, uint populateToken)
        {
            if (populateToken == 0 || populateToken <= _viewerPopulateFinishedToken)
                return;

            _viewerActivePopulateToken = populateToken;

            if (_levelLoadInProgress)
                _viewerPopulateFinished = false;

            ShowViewerPopulateMarquee(levelName);
        }

        internal void EndViewerPopulateProgress(uint populateToken = 0, bool forceClose = false)
        {
            if (forceClose)
            {
                FinishLevelLoadProgress();
                return;
            }

            if (!_levelLoadInProgress)
            {
                if (!TryAcknowledgeViewerPopulateFinished(populateToken))
                    return;

                HideLoadProgressUI();

                //A populate with no level load behind it is the viewer launched for the level already open
                //(Enable Viewport) or reconnecting. The panel is hidden while it fills, as on a load, and
                //this is the point it is ready to be seen.
                if (Singleton.ViewportEnabled)
                    _compositeDisplay?.ShowLevelViewerPanel(activate: false);
                return;
            }

            if (!TryAcknowledgeViewerPopulateFinished(populateToken))
                return;

            TryCloseLevelLoadProgress();
        }

        private bool TryAcknowledgeViewerPopulateFinished(uint populateToken)
        {
            if (populateToken != 0)
            {
                if (populateToken <= _viewerPopulateFinishedToken)
                    return false;

                if (_viewerActivePopulateToken != 0 && populateToken != _viewerActivePopulateToken)
                    return false;

                _viewerPopulateFinishedToken = populateToken;
                _viewerActivePopulateToken = 0;
                _viewerPopulateFinished = true;
            }
            else
            {
                if (_viewerActivePopulateToken != 0)
                    return false;

                _viewerPopulateFinished = true;
            }

            return true;
        }

        private void ResetLevelLoadProgressState()
        {
            _cathodeLoadComplete = false;
            _viewerPopulateFinished = false;
            _viewerActivePopulateToken = 0;
        }

        /* The viewer numbers its populates from 1 for the life of its process, and that is all the tokens
           here are ever compared against. A relaunched viewer starts over, so left as they were its first
           populate read as one that had already finished: never acknowledged, and the panel hidden for the
           launch was never shown again (issue 649). Cleared when a viewer goes away and again when one is
           started, so a late packet from the old process can't leave a stale high-water mark behind. */
        private void ResetViewerPopulateTokens()
        {
            _viewerPopulateFinishedToken = 0;
            _viewerActivePopulateToken = 0;
            _populateTokenAtLoadStart = 0;
            //Its copy too: a viewer launched here numbers its populates from 1 again, whether or not the old one's close came first
            UnityConnection.ViewerPopulateSync.Reset();
        }

        /* The viewer's connection closed: it was stopped, died, or dropped the socket and will reconnect */
        internal void OnViewerDisconnected()
        {
            EndViewerPopulateProgress(0, forceClose: true);
            ResetViewerPopulateTokens();
            //A populate the viewer had running will never report finished: left set, it read as "populating" for good
            UnityConnection.ViewerPopulateSync.Reset();
            //A viewport menu still up has nothing left to act on
            UnityConnection.ViewerContextMenu.Close();
        }

        private void TryCloseLevelLoadProgress()
        {
            if (!_cathodeLoadComplete)
                return;

            if (Singleton.ViewportEnabled && !_viewerPopulateFinished)
                return;

            FinishLevelLoadProgress();
        }

        private void OnCathodeLoadComplete(string levelName, int loadGeneration)
        {
            if (IsDisposed || Disposing)
                return;

            if (loadGeneration != _levelLoadGeneration)
                return;

            _cathodeLoadComplete = true;

            if (Singleton.ViewportEnabled && !_viewerPopulateFinished)
            {
                if (_viewerPopulateFinishedToken > _populateTokenAtLoadStart)
                    _viewerPopulateFinished = true;
                else
                    ShowViewerPopulateMarquee(levelName);
            }

            TryCloseLevelLoadProgress();
        }

        private void ShowLevelPanelsWhenLoaded(LevelContent content, int loadGeneration)
        {
            if (loadGeneration != _levelLoadGeneration)
                return;

            if (IsDisposed || Disposing)
                return;

            string levelName = content.Level?.Name;
            try
            {
                if (InvokeRequired)
                    Invoke(new Action(() => OnCathodeLoadComplete(levelName, loadGeneration)));
                else
                    OnCathodeLoadComplete(levelName, loadGeneration);
            }
            catch (ObjectDisposedException)
            {
                return;
            }

            QueueBuildLevelPanelsWhenReady(content, loadGeneration, 0);
        }

        private void QueueBuildLevelPanelsWhenReady(LevelContent content, int loadGeneration, int attempt)
        {
            if (IsDisposed || Disposing)
                return;

            try
            {
                BeginInvoke(new Action(() => TryBuildLevelPanelsWhenReady(content, loadGeneration, attempt)));
            }
            catch (ObjectDisposedException) { }
        }

        private void TryBuildLevelPanelsWhenReady(LevelContent content, int loadGeneration, int attempt)
        {
            if (loadGeneration != _levelLoadGeneration)
                return;

            //Not inside the box of a question the user is being asked, such as closing mid AI assistant task (CommandsEditor.Mcp.cs)
            if (DeferWhileUserIsAsked(() => TryBuildLevelPanelsWhenReady(content, loadGeneration, attempt)))
                return;

            //Another level load replaced this browser - don't retry, the new load owns the UI now.
            if (_compositeBrowser == null || _compositeBrowser.IsDisposed)
            {
                if (attempt < MaxLevelPanelBuildAttempts)
                    QueueBuildLevelPanelsWhenReady(content, loadGeneration, attempt + 1);
                return;
            }

            LevelContent readyContent = _compositeBrowser.Content;
            if (readyContent == null || readyContent != content)
                return;

            EnsureDockPanelsCreated();
            readyContent.EnsureEditorUtils();
            if (readyContent.EditorUtils == null)
            {
                if (attempt < MaxLevelPanelBuildAttempts)
                    QueueBuildLevelPanelsWhenReady(content, loadGeneration, attempt + 1);
                return;
            }

            if (_compositeDisplay == null || _compositeDisplay.IsDisposed)
            {
                if (attempt < MaxLevelPanelBuildAttempts)
                    QueueBuildLevelPanelsWhenReady(content, loadGeneration, attempt + 1);
                return;
            }

            _compositeDisplay.AttachCompositeBrowser(_compositeBrowser);

            EnableButtons(true, "");
            _compositeBrowser.Resize += _compositeBrowser_Resize;
            _compositeBrowser.FormClosed += _compositeBrowser_FormClosed;

            EnsureRequiredDockLayout();

            UpdateCompositeBrowserDockState();

            _entityBrowser.InitializeFromLevel();
            _entityList.UpdateTitle();
            _entitySearch.InitializeFromLevel();
            //State list depends on the level's ExclusiveMaster resources
            EntityClipboard.Clear(); //static ctor may not have run yet on the first load
            UnityConnection.ViewerStateInfoMode.Clear();
            _levelViewerPanel?.RefreshStateInfoMenu(_compositeBrowser?.Content);
            _compositeBrowser.OnLevelDataReady();
            _compositeBrowser.LoadInitialComposite();
            _compositeDisplay.Show(dockPanel, DockState.Document);
            _compositeBrowser.FocusPanel();

            BeginInvoke(new Action(() =>
            {
                if (loadGeneration != _levelLoadGeneration)
                    return;

                if (_compositeBrowser == null || _compositeBrowser.IsDisposed)
                    return;

                _compositeBrowser.UpdateDockState();
                _compositeBrowser.EnsureCompositeTreePopulated();
                _compositeBrowser.FocusPanel();
            }));
        }

        private void PrepareLevelLoadWorkspace()
        {
            EnsureDockPanelsCreated();

            // Always rebuild the fixed dock structure, then restore saved splitter ratios. Laid out once, when it's all in
            // place: each panel hidden and shown again was otherwise a layout of the whole dock, a good part of a second.
            dockPanel.SuspendLayout(true);
            try
            {
                ApplyDefaultDockLayout();
            }
            finally
            {
                dockPanel.ResumeLayout(true, true);
            }

            _compositeDisplay.Show(dockPanel, DockState.Document);
            _compositeDisplay.EnsureInnerDockLayoutRestored();

            if (Singleton.ViewportEnabled)
                _compositeDisplay.EnsureLevelViewerDocked();

            if (_levelViewerPanel?.IsRunning == true)
                _compositeDisplay.HideLevelViewerPanelForLoad();
        }

        private void BeginParallelLevelViewerLoad(string levelName)
        {
            if (!Singleton.ViewportEnabled || string.IsNullOrEmpty(levelName))
                return;

            if (_compositeDisplay == null || _levelViewerPanel == null)
                return;

            if (!EnsureLevelViewerConnection())
                return;

            UnityConnection.Send.NotifyLevelLoadStarting(levelName);
            _compositeDisplay.EnsureLevelViewerDocked();

            //A viewer that lost its host window (the panel's handle was recreated by a dock/layout change) is
            //still running but invisible. It is not re-embedded mid-session, since its state may have diverged
            //from what is about to be loaded - a level load is the point at which it is safe to start again.
            if (_levelViewerPanel.IsRunning && !_levelViewerPanel.IsEmbedded)
                _levelViewerPanel.Stop();

            if (_levelViewerPanel.IsRunning)
            {
                _compositeDisplay.HideLevelViewerPanelForLoad();
                return;
            }

            ResetViewerPopulateTokens();
            _levelViewerPanel.Launch(focusAfterEmbed: false);

            if (!_levelViewerPanel.IsRunning)
                return;

            _compositeDisplay.HideLevelViewerPanelForLoad();
        }

        private void EnsureDockPanelsCreated()
        {
            if (_entityInspector == null)
            {
                _entityInspector = new EntityInspector();
                _entityInspector.FormClosing += EntityInspector_FormClosing;
                _entityInspector.Resize += _entityInspector_Resize;
            }

            if (_entityList == null)
            {
                _entityList = new EntityList();
                _entityList.FormClosing += EntityList_FormClosing;
            }

            if (_levelViewerPanel == null)
            {
                _levelViewerPanel = new LevelViewerPanel();
                _levelViewerPanel.ProcessExited += LevelViewerPanel_ProcessExited;
                EnsureLevelViewerToolbarConfigured();
            }

            if (_compositeDisplay == null)
            {
                _compositeDisplay = new CompositeDisplay(_compositeBrowser, _entityInspector, _entityList, _levelViewerPanel);
                _compositeDisplay.FormClosing += CompositeDisplay_FormClosing;

                if (Singleton.ViewportEnabled)
                    _compositeDisplay.EnsureInnerDockLayoutRestored();
            }
            else if (_compositeBrowser != null)
            {
                _compositeDisplay.AttachCompositeBrowser(_compositeBrowser);
            }

            if (_entityBrowser == null)
            {
                _entityBrowser = new EntityBrowser();
            }

            if (_entitySearch == null)
            {
                _entitySearch = new EntitySearch();
                _entitySearch.FormClosing += EntitySearch_FormClosing;
            }

            if (_renderFiltersPanel == null)
            {
                _renderFiltersPanel = new RenderFiltersPanel();
                _renderFiltersPanel.FormClosing += RenderFiltersPanel_FormClosing;
            }

            _entityInspector.AttachCompositeDisplay(_compositeDisplay);
        }

        private void ApplyDefaultDockLayout(bool resetInnerDock = true)
        {
            _compositeDisplay.Show(dockPanel, DockState.Document);
            ApplyLeftDockLayout();
            ApplyRightDockLayout();

            if (resetInnerDock)
            {
                if (SettingsManager.IsSet(Settings.DockSplitterLevelViewer))
                    _compositeDisplay?.EnsureInnerDockLayoutRestored();
                else
                    _compositeDisplay?.ApplyDefaultInnerDockLayout();
            }

            ApplyMainDockPortionsFromSettings();
        }

        private void ApplyLeftDockLayout()
        {
            EnsureDockPanelsCreated();

            //Docked logs (the Error Log, the Crash Log) are taken out while the area is laid out, and go back under the browser's tabs
            DockableLog.ReleaseDocked();
            try
            {
                HideLeftDockPanelsForRelayout();

                _entitySearch.Show(dockPanel, DockState.DockLeft);

                if (Singleton.ViewportEnabled)
                    _renderFiltersPanel.Show(_entitySearch.Pane, (IDockContent)null);

                _compositeBrowser.Show(_entitySearch.Pane, DockAlignment.Bottom, 1.0 - DefaultLeftSearchPortion);
                _entityBrowser.Show(_compositeBrowser.Pane, (IDockContent)null);
                _entityList.Show(_compositeBrowser.Pane, (IDockContent)null);
            }
            finally
            {
                DockableLog.RedockReleased();
            }

            _compositeBrowser.Activate();
        }

        private void HideLeftDockPanelsForRelayout()
        {
            DockContent[] leftPanels =
            {
                _entityList,
                _entityBrowser,
                _compositeBrowser,
                _entitySearch,
                _renderFiltersPanel,
            };

            foreach (DockContent panel in leftPanels)
            {
                if (panel != null && panel.DockState != DockState.Hidden)
                    panel.Hide();
            }
        }

        private void ApplyRightDockLayout()
        {
            EnsureDockPanelsCreated();

            HideRightDockPanelsForRelayout();

            _entityInspector.Show(dockPanel, DockState.DockRight);
        }

        private void HideRightDockPanelsForRelayout()
        {
            DockContent[] rightPanels =
            {
                _entityInspector,
            };

            foreach (DockContent panel in rightPanels)
            {
                if (panel != null && panel.DockState != DockState.Hidden)
                    panel.Hide();
            }
        }

        private void EnsureRequiredDockLayout()
        {
            EnsureDockPanelsCreated();

            if (_compositeDisplay.DockState != DockState.Document)
                _compositeDisplay.Show(dockPanel, DockState.Document);

            if (!IsRightDockLayoutValid())
                ApplyRightDockLayout();

            if (!IsLeftDockLayoutValid())
                ApplyLeftDockLayout();

            ApplyMainDockPortionsFromSettings();
            _compositeDisplay?.EnsureInnerDockLayoutRestored();
        }

        private bool IsRightDockLayoutValid()
        {
            return IsPanelDocked(_entityInspector, DockState.DockRight);
        }

        private bool IsLeftDockLayoutValid()
        {
            if (!IsPanelDocked(_entitySearch, DockState.DockLeft)
                || !IsPanelDocked(_compositeBrowser, DockState.DockLeft)
                || !IsPanelDocked(_entityBrowser, DockState.DockLeft)
                || !IsPanelDocked(_entityList, DockState.DockLeft))
            {
                return false;
            }

            if (Singleton.ViewportEnabled)
            {
                if (!IsPanelDocked(_renderFiltersPanel, DockState.DockLeft))
                    return false;

                if (_renderFiltersPanel.Pane != _entitySearch.Pane)
                    return false;
            }
            else if (_renderFiltersPanel != null && _renderFiltersPanel.DockState != DockState.Hidden)
            {
                return false;
            }

            if (_entitySearch.Pane == null || _compositeBrowser.Pane == null)
                return false;

            if (_entityBrowser.Pane != _compositeBrowser.Pane || _entityList.Pane != _compositeBrowser.Pane)
                return false;

            if (_entitySearch.Pane == _compositeBrowser.Pane)
                return false;

            NestedDockingStatus browserStatus = _compositeBrowser.Pane.NestedDockingStatus;
            return browserStatus.PreviousPane == _entitySearch.Pane
                && browserStatus.Alignment == DockAlignment.Bottom;
        }

        private static bool IsPanelDocked(DockContent panel, DockState expectedState)
        {
            return panel != null && panel.DockState == expectedState;
        }

        /// <param name="path">The path the user stepped down to the composite by, to open it there (see CompositeDisplay.PopulateUI).</param>
        public CompositeDisplay LoadComposite(Composite composite, bool newDisplay = false, CompositePath.Snapshot path = null)
        {
            if (composite == null || _compositeDisplay == null || _compositeDisplay.IsDisposed)
                return null;

            if (_compositeBrowser != null)
                _compositeDisplay.AttachCompositeBrowser(_compositeBrowser);

            _compositeBrowser?.Content?.EnsureEditorUtils();
            if (_compositeBrowser?.Content?.EditorUtils == null)
                return null;

            if (!newDisplay && path == null && _compositeDisplay.Populated && _compositeDisplay.Composite == composite)
                return _compositeDisplay;

            if (newDisplay)
                _compositeDisplay.DepopulateUI();

            _compositeDisplay.PopulateUI(composite, path);
            /* Show and Activate both give the display's focus back to the window it last had focused - the viewer's, often -
               and that waited on the viewer's thread, which the switch PopulateUI just sent has usually set populating: the
               freeze lasted the populate. A display already up and docked is left as it is then; a hidden one still has to
               be shown. */
            bool alreadyShown = _compositeDisplay.DockPanel == dockPanel && !_compositeDisplay.IsHidden && _compositeDisplay.DockState == DockState.Document;
            if (alreadyShown && UnityConnection.ViewerBusy.FocusMoveWouldWait)
                return _compositeDisplay;
            _compositeDisplay.Show(dockPanel, DockState.Document);
            if (!ViewerSelectionSync.IsApplyingViewerSelection)
                _compositeDisplay.Activate();
            return _compositeDisplay;
        }

        private void CloseLevelPanels()
        {
            bool preserveViewer = _levelViewerPanel?.IsRunning == true;
            if (preserveViewer)
                _compositeDisplay?.HideLevelViewerPanelForLoad();
            else
                KillLevelViewer();

            SaveSplitterDistances();
            _compositeBrowser?.CloseAllChildTabs();
            CloseDockPanelContents(preserveLevelViewer: preserveViewer);

            if (_compositeBrowser != null)
            {
                _compositeBrowser.Resize -= _compositeBrowser_Resize;
                _compositeBrowser.FormClosed -= _compositeBrowser_FormClosed;
                _compositeBrowser.Close();
                _compositeBrowser.Dispose();
                _compositeBrowser = null;
            }
        }

        private void CloseDockPanelContents(bool preserveLevelViewer = false)
        {
            if (preserveLevelViewer)
                PreserveLevelViewerForLayoutReset();
            else
                DestroyLevelViewerPanel();

            ForceCloseDockContent(ref _compositeDisplay, CompositeDisplay_FormClosing);
            ForceCloseDockContent(ref _entityInspector, EntityInspector_FormClosing, _entityInspector_Resize);
            ForceCloseDockContent(ref _entityList, EntityList_FormClosing);
            ForceCloseDockContent(ref _entityBrowser, null);
            ForceCloseDockContent(ref _entitySearch, EntitySearch_FormClosing);
            ForceCloseDockContent(ref _renderFiltersPanel, RenderFiltersPanel_FormClosing);
        }

        private void PreserveLevelViewerForLayoutReset()
        {
            if (_levelViewerPanel == null || !_levelViewerPanel.IsRunning)
                return;

            _compositeDisplay?.ReleaseLevelViewerForLayoutReset();
        }

        private void DestroyLevelViewerPanel()
        {
            if (_levelViewerPanel == null)
                return;

            _compositeDisplay?.DetachLevelViewerPanel();
            _levelViewerPanel.ProcessExited -= LevelViewerPanel_ProcessExited;

            try
            {
                _levelViewerPanel.Stop();
                _levelViewerPanel.Hide();
                if (_levelViewerPanel.DockHandler.DockPanel != null)
                    _levelViewerPanel.DockHandler.Close();
            }
            catch
            {
            }

            try
            {
                _levelViewerPanel.Dispose();
            }
            catch
            {
            }

            _levelViewerPanel = null;
            //The panel made in its place has a toolbar of its own, whose events are still to be wired up
            _levelViewerToolbarConfigured = false;
        }

        private void ForceCloseDockContent<T>(ref T content, FormClosingEventHandler formClosingHandler, EventHandler resizeHandler = null) where T : DockContent
        {
            if (content == null)
                return;

            T panel = content;
            content = null;

            if (formClosingHandler != null)
                panel.FormClosing -= formClosingHandler;
            if (resizeHandler != null)
                panel.Resize -= resizeHandler;

            if (panel is CompositeDisplay compositeDisplay)
                compositeDisplay.DepopulateUI();

            panel.Hide();
            if (panel.DockHandler.DockPanel != null)
                panel.DockHandler.Close();
            panel.Dispose();
        }

        private void _compositeBrowser_Resize(object sender, EventArgs e)
        {
            SaveSplitterDistances();
        }

        private void _entityInspector_Resize(object sender, EventArgs e)
        {
            SaveSplitterDistances();
        }

        private void _compositeBrowser_FormClosed(object sender, FormClosedEventArgs e)
        {
            CloseLevelPanels();
        }

        /* The panels hide on a user close and stay alive. An application exit goes through untouched (see
           CloseReasons): Application.Exit is walking Application.OpenForms as these run, and closing the
           flowgraph pages or a picker here changes that collection under it. Nothing is lost - the main
           window's own closing has saved the layout (SaveSplitterDistances) and offered the save. */
        private void CompositeDisplay_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CloseReasons.IsApplicationShutdown(e))
                return;
            e.Cancel = true;
            ((CompositeDisplay)sender).DepopulateUI();
        }

        private void EntityInspector_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CloseReasons.IsApplicationShutdown(e))
                return;
            e.Cancel = true;
            ((EntityInspector)sender).DepopulateUI();
            Singleton.OnCompositeDisplayClosing?.Invoke(_compositeDisplay);
        }

        private void EntityList_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CloseReasons.IsApplicationShutdown(e))
                return;
            e.Cancel = true;
            ((EntityList)sender).Hide();
        }

        private void EntitySearch_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CloseReasons.IsApplicationShutdown(e))
                return;
            e.Cancel = true;
            ((EntitySearch)sender).Hide();
        }

        private void RenderFiltersPanel_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (CloseReasons.IsApplicationShutdown(e))
                return;
            e.Cancel = true;
            ((RenderFiltersPanel)sender).Hide();
        }

        private void saveLevel_Click(object sender, EventArgs e)
        {
            SaveLevel(false);
        }

        private void saveAndBuildLevelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveLevel(true);
        }

        /// <summary>A save is writing the level (a build pumps messages while it does, so a second could otherwise start).</summary>
        private bool _saveInProgress = false;

        /// <summary>
        /// Save the open level, and build it too when <paramref name="doInstancing"/>. A save that fails (a file that can't be
        /// written, or the save throwing) says why in a box, and leaves the level unsaved here - still marked as changed, and
        /// <see cref="Singleton.OnSaved"/> not raised - and on disk as it was.
        /// </summary>
        public void SaveLevel(bool doInstancing, bool successMsg = true, bool allowLaunchGame = true)
        {
            SaveLevelCore(doInstancing, successMsg, allowLaunchGame, throwOnFailure: false);
        }

        /* SaveLevel; with throwOnFailure a failed save throws (an IOException saying why) instead of showing its box */
        private void SaveLevelCore(bool doInstancing, bool successMsg, bool allowLaunchGame, bool throwOnFailure)
        {
            if (_compositeBrowser == null) return;

            //Save & Build pressed again (or the viewport asking) while a build is still writing: that one is the save
            if (_saveInProgress) return;

            //...or while an import or export is part-way through the level (EditorBusy): it would be written half-done
            if (EditorBusy.Active)
            {
                if (throwOnFailure)
                    throw new IOException("OpenCAGE is busy importing or exporting composites. Save once that has finished.");
                return;
            }

            //If backup manager is working on this level, don't allow saving
            switch (Singleton.CurrentBackupState)
            {
                case Singleton.BackupState.ALL_LEVELS:
                    MessageBox.Show("Cannot save level - backup is in progress!", "Backup in progress...", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                case Singleton.BackupState.SINGLE_LEVEL:
                    if (Singleton.BackupLevel.ToLower() == _compositeBrowser.Content.Level.Name.ToLower())
                    {
                        MessageBox.Show("Cannot save level - backup is in progress!", "Backup in progress...", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    break;
                case Singleton.BackupState.APPLYING_MODS:
                    MessageBox.Show("Cannot save level - the Mod Manager is changing the game's files. Save once it's done.", "Applying mods...", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
            }

            //The user's own Save & Build (a tool's passes successMsg false) is offered the ballistic halves that collision made
            //before pairs still lacks, once a session per level - as one undo step, before the build
            if (doInstancing && successMsg && allowLaunchGame)
                CollisionPairs.OfferBeforeBuild(this, _compositeBrowser.Content);

            //Close alien down if it's open, it conflicts with our write locks! Only this install's: another install's game holds
            //none of the files a save writes
            EditorUtils.CloseAI(thisInstallOnly: true);

            Cursor.Current = Cursors.WaitCursor;
            statusText.Text = "Saving...";
            statusStrip.Update();

            string levelName = _compositeBrowser.Content.Level.Name;
            CloseProgressUI();
            EnsureProgressUI();

            if (_compositeDisplay != null)
                _compositeDisplay.SaveAllFlowgraphs();

            //Whatever changes the level from here on isn't in what is written: it must not be marked saved along with it
            int modificationsBefore = DirtyTracker.Modifications;

            /* A build pumps the message loop for minutes while a worker reads and writes the live level, so every window that
               could edit, load, restore or close the level is disabled until it is done, as Import from Disk disables the
               editor (the viewport's own edits are held by ViewerInboundDispatcher.HoldForSave). The progress window stays. */
            List<Form> disabledForSave = new List<Form>();
            if (doInstancing)
                DisableWindowsForSave(disabledForSave);

            //The instanced save pumps the message loop from here; an undo underneath it would edit
            //the level while it is being written
            OpenCAGE.Undo.UndoStack.Current.Blocked = true;
            //Composites edited since their preview was taken are captured again by the viewer while the save runs
            CompositePreviewManager.BeginSave();
            _saveInProgress = true;
            //...and so would anything the viewport asks for while the build pumps messages (see ViewerInboundDispatcher.HoldForSave) - released in the finally
            if (doInstancing)
                UnityConnection.ViewerInboundDispatcher.HoldForSave();
            Exception thrown = null;
            try
            {
                /* The first save of a level in an install keeps a pristine copy of each of its files first (for the Mod
                   Manager), hashing and compressing the whole level: a minute or more on a big one. It runs on a worker while
                   the message loop is pumped, as a build does, with the windows disabled meanwhile; the save itself finds it
                   done (and a later save finds nothing to do). */
                Task capture = Task.Run(() => Modding.ModServices.CaptureLevelBeforeSave(levelName));
                //Not Task.Wait: waiting on a task that hasn't started yet runs it right here, on this thread
                if (!SpinWait.SpinUntil(() => capture.IsCompleted, 150))
                {
                    _progressUI?.ShowTransferring("Preparing the first save of " + levelName + "...");
                    StartProgressKeepOnTop();
                    if (!doInstancing)
                        DisableWindowsForSave(disabledForSave);
                    while (!capture.IsCompleted)
                    {
                        Application.DoEvents();
                        Thread.Sleep(16);
                    }
                }
                capture.GetAwaiter().GetResult();
                _progressUI?.ShowLevelSaving(_compositeBrowser.Content.Level, doInstancing);
                StartProgressKeepOnTop();

                if (doInstancing)
                {
                    Task saveTask = Task.Run(() => _compositeBrowser.Content.Save(true));
                    while (!saveTask.IsCompleted)
                    {
                        Application.DoEvents();
                        Thread.Sleep(16);
                    }
                    saveTask.GetAwaiter().GetResult();
                }
                else
                {
                    _compositeBrowser.Content.Save(false);
                }
            }
            catch (Exception e)
            {
                //Reported below as the save failing: the level stays open with its changes, rather than going with the app
                thrown = e;
            }
            finally
            {
                _saveInProgress = false;
                OpenCAGE.Undo.UndoStack.Current.Blocked = false;
                CompositePreviewManager.EndSave();
                UnityConnection.ViewerInboundDispatcher.ReleaseAfterSave();
                EnableWindowsAfterSave(disabledForSave);
            }

            //A file that couldn't be written, or the save throwing: nothing is marked saved, and the user is told
            IReadOnlyList<CathodeFile.SaveFailure> notWritten = _compositeBrowser.Content.LastSaveFailures;
            if (thrown != null || (notWritten != null && notWritten.Count != 0))
            {
                statusText.Text = "";
                Cursor.Current = Cursors.Default;
                CloseProgressUI();
                Debug.Log("Save", "Saving " + levelName + " failed: " + (thrown != null ? thrown.ToString() : "") +
                    string.Concat((notWritten ?? new CathodeFile.SaveFailure[0]).Select(f => "\n  " + f.Path + ": " + (f.Error?.ToString() ?? f.Reason))));
                if (throwOnFailure)
                    throw new IOException(DescribeSaveFailure(thrown, notWritten, false), thrown);
                MessageBox.Show(DescribeSaveFailure(thrown, notWritten, true), "Save failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //A baker that threw was caught so one bad system could not cost the whole save, which
            //means the level kept whatever that system already had on disk. Say so: a console line
            //nobody sees is not enough when the AI then paths through geometry that has moved.
            IReadOnlyList<string> bakeWarnings = _compositeBrowser.Content.LastBakeWarnings;
            IReadOnlyList<string> warnings = _compositeBrowser.Content.LastWarnings;
            bool anyBake = bakeWarnings != null && bakeWarnings.Count != 0;
            bool anyWarn = warnings != null && warnings.Count != 0;
            if (anyBake || anyWarn)
            {
                string text = "The level saved, but not everything made it in.";
                if (anyBake)
                    text += "\n\n" + bakeWarnings.Count + " system" + (bakeWarnings.Count == 1 ? "" : "s") +
                            " could not be regenerated and kept the data already on disk:\n  " + string.Join("\n  ", bakeWarnings);
                if (anyWarn)
                    text += "\n\n" + warnings.Count + " thing" + (warnings.Count == 1 ? "" : "s") +
                            " the build could not do as asked:\n  " + string.Join("\n  ", warnings);
                MessageBox.Show(text, "Some data was not regenerated", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            //What the Level Check found in the built level (crashes, things that silently won't work), less what was dismissed:
            //shown before the game is launched below. The editor's Save & Build opens the Level Check window on it (a crash also gets
            //a message box); a save with no messages (MCP's) gets the box alone
            OpenCAGE.Popups.LevelCheckWindow.AfterBuild(this, _compositeBrowser.Content, successMsg);

#if !DEBUG
            PatchManager.PatchFileIntegrityCheck(Singleton.Platform, Singleton.PathToAI);
            PatchManager.PatchPopupMessage(Singleton.Platform, Singleton.PathToAI);
            PatchManager.UpdateLevelListInPackages(Singleton.Platform, Singleton.PathToAI);

            PatchManager.PatchNoUIFlag(Singleton.Platform, Singleton.PathToAI, SettingsManager.GetBool(Settings.HudDisabled));
            //Memory logging and the UI memory overlay are no longer launch options (the overlay is the Debug Menu's now): an
            //AI.exe an older OpenCAGE patched for them is put back, or the overlay would draw in every game
            PatchManager.PatchMemReplayLogFlag(Singleton.Platform, Singleton.PathToAI, false);
            PatchManager.PatchUIPerfFlag(Singleton.Platform, Singleton.PathToAI, false);

            if (allowLaunchGame && SettingsManager.GetBool(Settings.LaunchGameWhenSaved))
            {
                PatchManager.PatchLaunchMode(Singleton.Platform, Singleton.PathToAI, _compositeBrowser.Content.Level.Name);
                //Straight into the level past the title screen, as Launch Game's "Load straight into" does (the skip is written
                //with the level a launch starts in, never on its own)
                PatchManager.PatchSkipFrontendFlag(Singleton.Platform, Singleton.PathToAI, true);

                //The scripting helpers, Possess Characters and the Debug Menu (runtime utils ASI and its config) go in or come out as
                //the Launch Game window's settings ask, as they do when launched from there
                string runtimeUtilsProblem = LaunchGame.ApplyRuntimeUtils(out string keptAside);
                if (runtimeUtilsProblem != null)
                    MessageBox.Show(runtimeUtilsProblem, "Runtime utils error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //Another mod's d3d11.dll was just moved aside for the loader: said once, as that mod won't run in this game
                else if (keptAside != null)
                    MessageBox.Show(keptAside, "Another mod's d3d11.dll", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //...and a Cinematic Tools injector an older OpenCAGE left waiting (its game never came up) would put them in this
                //game: closed before the game starts (the save closed the game itself)
                LaunchGame.CloseGameAndOldInjector();
                //The level's own UI movies, then the UI options as their settings say, as a launch from the Launch Game window does
                LevelUiOverrides.ApplyForLaunch(Singleton.PathToAI, _compositeBrowser.Content.Level.Name, out _);
                LevelLaunch.ApplyForLaunch(Singleton.PathToAI, _compositeBrowser.Content.Level.Name, out _);

                if (Singleton.Platform == PatchManager.Platform.STEAM)
                {
                    Process.Start("steam://rungameid/214490");
                }
                else
                {
                    ProcessStartInfo alienProcess = new ProcessStartInfo();
                    alienProcess.WorkingDirectory = Singleton.PathToAI;
                    alienProcess.FileName = Singleton.PathToAI + "/AI.exe";
                    Process.Start(alienProcess);
                }
                //...which come out again once this game has closed
                LevelUiOverrides.PutBackWhenGameCloses(Singleton.PathToAI);
                LevelLaunch.PutBackWhenGameCloses(Singleton.PathToAI);
                //Crash triage watches the game until it closes, and names the cause should it crash (Scripts\CrashTriage)
                CrashTriage.CrashWatch.Launched(Singleton.PathToAI, _compositeBrowser.Content.Level.Name);
                Steam.UnlockAchievement(Steam.Achievements.LAUNCHED_GAME);
                RefreshLiveLinkMenu();
            }
#endif

            statusText.Text = "";
            Cursor.Current = Cursors.Default;
            CloseProgressUI();

            Singleton.OnSaved?.Invoke();
            //The level changed after it was written (viewport edits held during a build, applied while a box above was up):
            //those changes are not on disk, so it is still unsaved
            if (DirtyTracker.Modifications != modificationsBefore)
                DirtyTracker.MarkLevelDataModified();
            int saveCount = Steam.CountTowards(Steam.Achievements.ONE_HUNDRED_SAVES);

#if SHIP_BUILD
            if (saveCount > 10 && !SettingsManager.GetBool(Settings.DidSteamReviewPrompt))
            {
                SettingsManager.SetBool(Settings.DidSteamReviewPrompt, true);
                if (MessageBox.Show("" +
                    "Thanks for using OpenCAGE - don't forget to share your mods with the community on Discord!\n\n" +
                    "If you haven't already, please consider leaving the tools a review on Steam! It'd mean a lot!", "Thanks for using OpenCAGE!", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    Process.Start("https://store.steampowered.com/app/3367530/OpenCAGE/");
                }
            }
#endif

            if (SettingsManager.GetBool(Settings.ShowSavedMsgOpt) && successMsg)
                MessageBox.Show("Saved changes!", "Saved.", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /* For a save that pumps the message loop (and EditorBusy's jobs): every open window but the progress window disabled,
           as a modal window disables the others - a disabled window, and everything in it, takes no input and can't be closed -
           and added to the list for EnableWindowsAfterSave. Disabled in Windows only: setting Enabled would repaint every
           control in each window, seconds of the UI thread with a big level open. */
        internal void DisableWindowsForSave(List<Form> disabled)
        {
            foreach (Form form in Application.OpenForms.Cast<Form>().ToList())
            {
                if (form == null || form == _progressUI || form.IsDisposed || !form.TopLevel || !form.IsHandleCreated || form.InvokeRequired || !IsWindowEnabled(form.Handle))
                    continue;
                EnableWindow(form.Handle, false);
                disabled.Add(form);
            }
        }
        internal static void EnableWindowsAfterSave(List<Form> disabled)
        {
            foreach (Form form in disabled)
                if (!form.IsDisposed && form.IsHandleCreated)
                    EnableWindow(form.Handle, true);
            disabled.Clear();
        }
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool EnableWindow(IntPtr hWnd, bool enable);
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool IsWindowEnabled(IntPtr hWnd);

        /* What a failed save says: the files it could not write and why, or what stopped it, and that the level on disk is as
           it was. forBox: the whole message for its box; otherwise one line, for a caller that puts it in its own words. */
        private string DescribeSaveFailure(Exception thrown, IReadOnlyList<CathodeFile.SaveFailure> notWritten, bool forBox)
        {
            LevelContent content = _compositeBrowser?.Content;
            string levelName = content?.Level?.Name ?? "The level";
            string levelFolder = content?.Level?.Filepath == null ? null : content.Level.Filepath.Replace('/', '\\').TrimEnd('\\') + "\\";
            List<string> files = new List<string>();
            foreach (CathodeFile.SaveFailure failure in notWritten ?? new CathodeFile.SaveFailure[0])
            {
                string path = (failure.Path ?? "").Replace('/', '\\');
                if (levelFolder != null && path.StartsWith(levelFolder, StringComparison.OrdinalIgnoreCase))
                    path = path.Substring(levelFolder.Length);
                files.Add(path + " - " + SaveFailureReason(failure.Error, failure.Reason));
            }
            //After every file was swapped in, the save itself is on disk: only what came after it (the build's bookkeeping) failed
            bool written = content != null && content.LastSaveWritten;

            if (!forBox)
            {
                string line = files.Count != 0
                    ? files.Count + " file" + (files.Count == 1 ? "" : "s") + " could not be written: " + string.Join("; ", files.Take(3)) + (files.Count > 3 ? "; ..." : "")
                    : SaveFailureReason(thrown, thrown?.Message);
                return line + (written ? "" : " - nothing on disk was changed");
            }

            string text = written ? "\"" + levelName + "\" was written to disk, but the save did not finish." : "\"" + levelName + "\" was not saved.";
            if (files.Count != 0)
            {
                text += "\n\n" + files.Count + " file" + (files.Count == 1 ? "" : "s") + " could not be written:\n  " + string.Join("\n  ", files.Take(10)) +
                    (files.Count > 10 ? "\n  ...and " + (files.Count - 10) + " more" : "");
            }
            if (thrown != null)
                text += "\n\nThe save stopped: " + SaveFailureReason(thrown, thrown.Message) + (thrown is IOException || thrown is UnauthorizedAccessException ? "" : " (" + thrown.GetType().Name + ")") + ".";
            if (written)
                return text + "\n\nSave again to be sure it all finishes. Your changes are still here in the editor.";
            return text + "\n\nNothing on disk was changed: the level is as it was before this save." +
                "\n\nCheck the level's files aren't read-only or open in another program (the game, or a backup or sync tool), and that the drive has space, then save again. " +
                "Your changes are still here in the editor.";
        }

        /* Why a file could not be written, in plain words where the error is a common one */
        private static string SaveFailureReason(Exception error, string fallback)
        {
            const int SharingViolation = unchecked((int)0x80070020), LockViolation = unchecked((int)0x80070021);
            const int DiskFull = unchecked((int)0x80070070), HandleDiskFull = unchecked((int)0x80070027);
            if (error is UnauthorizedAccessException)
                return "it is read-only, or OpenCAGE isn't allowed to change it";
            if (error is IOException)
            {
                if (error.HResult == SharingViolation || error.HResult == LockViolation)
                    return "it is open in another program";
                if (error.HResult == DiskFull || error.HResult == HandleDiskFull)
                    return "the drive is full";
            }
            return string.IsNullOrEmpty(fallback) ? "unknown error" : fallback.TrimEnd('.');
        }

        /// <summary>A short note in the status bar, cleared after a few seconds unless something else has taken the bar.</summary>
        public void ShowStatusNote(string text) => ShowUndoStatus(text);

        /* Status text for background work nobody asked for: it may only write when the bar is idle,
         * and may only clear its own message. Otherwise a long harvest would stamp over "Saving..."
         * and then blank it, which would read as the save having finished. Null clears. */
        private string _idleStatus = null;
        private void SetIdleStatus(string text)
        {
            try
            {
                if (statusStrip == null || statusStrip.IsDisposed) return;
                Action apply = () =>
                {
                    if (statusText == null) return;
                    if (text == null)
                    {
                        if (_idleStatus != null && statusText.Text == _idleStatus)
                            statusText.Text = "";
                        _idleStatus = null;
                    }
                    else if (string.IsNullOrEmpty(statusText.Text) || statusText.Text == _idleStatus)
                    {
                        _idleStatus = text;
                        statusText.Text = text;
                    }
                    statusStrip.Update();
                };
                if (statusStrip.InvokeRequired) statusStrip.BeginInvoke(apply);
                else apply();
            }
            catch { }
        }

        public void EnableButtons(bool shouldEnable, string text)
        {
            try
            {
                //Braces matter here: without them the Refresh/Update ran on the calling thread as well, which on
                //the level loader thread was a (swallowed) cross-thread call on the toolbar every load
                if (toolStrip.InvokeRequired)
                {
                    toolStrip.Invoke(new Action(() => { toolStrip.Enabled = shouldEnable; toolStrip.Refresh(); }));
                }
                else
                {
                    toolStrip.Enabled = shouldEnable;
                    toolStrip.Refresh();
                }

                if (statusStrip.InvokeRequired)
                {
                    statusStrip.Invoke(new Action(() => { statusText.Text = text; statusStrip.Update(); }));
                }
                else
                {
                    statusText.Text = text;
                    statusStrip.Update();
                }
            }
            catch { }
        }

        private void ViewportOptionsDropdownOpening(object sender, EventArgs e)
        {
            EnsureDockPanelsCreated();
        }

        private void openLevelViewerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RestartLevelViewer();
            toolStripButton2.HideDropDown();
        }

        /// <summary>Close the viewport's process and start it again for the open level, which it reads from disk.</summary>
        internal void RestartLevelViewer()
        {
            KillLevelViewer();
            EnsureDockPanelsCreated();
            BeginParallelLevelViewerLoad(_compositeBrowser?.Content?.Level?.Name);
        }

        private void LevelViewerPanel_ProcessExited(object sender, EventArgs e)
        {
            UnityConnection.ViewerContextMenu.Close();
            _compositeDisplay?.HideLevelViewerPanel();
        }

        private void ConfigureLevelViewerAvailability()
        {
            //The Viewport menu stays, since its first item is what turns the viewport back on; the rest of it
            //and the viewer's own controls only mean something while it is running
            enableViewportToolStripMenuItem.Checked = Singleton.ViewportEnabled;
            foreach (ToolStripItem item in viewportOptionsToolStripMenuItem.DropDownItems)
            {
                if (item != enableViewportToolStripMenuItem && item != viewportOptionsToolStripSeparator)
                    item.Enabled = Singleton.ViewportEnabled;
            }
            ApplyRenderOptionGates();
            resetRenderFiltersOnLoadToolStripMenuItem.Visible = Singleton.ViewportEnabled;

            if (!Singleton.ViewportEnabled)
            {
                _renderFiltersPanel?.Hide();
                _compositeDisplay?.HideLevelViewerPanel();
                if (_entityInspector != null && dockPanel != null && dockPanel.Contents.Count > 0)
                    EnsureRequiredDockLayout();
            }
            else
            {
                EnsureLevelViewerConnection();
            }
        }

        /* Options > Viewport > Enable Viewport. Off is what -disable_viewport does (the Steam launch option
           and child instances pass it), only remembered and switchable without a restart: the viewer is
           closed on the spot, or launched for the level that is open. */
        private void enableViewportToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool enable = !Singleton.ViewportEnabled;
            if (enable && !File.Exists(Singleton.ViewportExecutablePath))
            {
                MessageBox.Show(
                    "Could not find CathodeEditorGodot.exe.\nExpected path:\n" + Singleton.ViewportExecutablePath,
                    "Viewport",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            /* The viewer reads the level from disk. Anything edited while it was off (or before it was
             * ever on) would not be in what it loads, and every edit after that would be applied on top
             * of a level that is already behind - so it either saves first or waits for the next level
             * load, which is the point the two are in step again. Either way the setting is on. */
            bool openNow = enable && ConfirmSaveBeforeOpeningViewport();
            SetViewportEnabled(enable, openNow);
        }

        /// <summary>
        /// Turn the viewport on or off, once any question about unsaved changes has been answered: turned on,
        /// it opens for the level now when <paramref name="openNow"/>, and otherwise at the next level load.
        /// </summary>
        internal void SetViewportEnabled(bool enable, bool openNow)
        {
            SettingsManager.SetBool(Settings.ViewportEnabled, enable);
            Singleton.ViewportEnabled = enable;

            if (enable)
            {
                ConfigureLevelViewerAvailability();
                EnsureDockPanelsCreated();
                if (_renderFiltersPanel != null && dockPanel != null && dockPanel.Contents.Count > 0)
                    EnsureRequiredDockLayout();
                if (openNow && _compositeBrowser?.Content?.Level != null)
                    BeginParallelLevelViewerLoad(_compositeBrowser.Content.Level.Name);
                else if (!openNow)
                    SetIdleStatus("The viewport will open when a level is next loaded.");
            }
            else
            {
                KillLevelViewer();
                ConfigureLevelViewerAvailability();
            }

            //The flowgraph and inspector show zone colours only alongside a viewport drawing them
            UnityConnection.ViewerZoneSync.SendNow();
        }

        private static bool EnsureLevelViewerConnection()
        {
            if (UnityConnection.Send.Started)
                return true;

            return UnityConnection.Send.Start();
        }

        private void highlightAliasesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.HighlightAliases);
        }

        private void highlightProxiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.HighlightProxies);
        }

        private void showCameraPositionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.ShowCameraPosition);
        }

        private void focusOnSelectedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool enabled = !SettingsManager.GetBool(Settings.FocusOnSelected);
            SettingsManager.SetBool(Settings.FocusOnSelected, enabled);
            if (!enabled)
                SettingsManager.SetBool(Settings.FixCameraToSelected, false);
            ApplySettingEffects(new[] { Settings.FocusOnSelected, Settings.FixCameraToSelected });
        }

        private void fixCameraToSelectedEntityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            bool enabled = !SettingsManager.GetBool(Settings.FixCameraToSelected);
            SettingsManager.SetBool(Settings.FixCameraToSelected, enabled);
            if (enabled)
                SettingsManager.SetBool(Settings.FocusOnSelected, true);
            ApplySettingEffects(new[] { Settings.FixCameraToSelected, Settings.FocusOnSelected });
        }

        private void renderWireframeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.RenderWireframe);
        }

        private void renderGalaxyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.RenderGalaxy);
        }

        private void renderFogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.RenderFog);
        }

        private void renderWaterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.RenderWater);
        }

        private void planarReflectionsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.PlanarReflections);
        }

        private void renderPlanetsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.RenderPlanets);
        }

        private void hideNestedScriptEntitiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.HideNestedScriptEntities);
        }

        private void showNavmeshMetadataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.ShowNavmeshMetadata);
        }

        private void showCoverMetadataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.ShowCoverMetadata);
        }

        private void hideBackstageNavmeshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.HideBackstageNavmesh);
        }

        private void metadataRangeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!int.TryParse((sender as ToolStripMenuItem)?.Tag as string, out int metres))
                return;
            SettingsManager.SetInteger(Settings.MetadataRange, metres);
            ApplySettingEffects(new[] { Settings.MetadataRange });
        }

        /* Which item stands for which mode. Held on the items themselves so the handler and the tick
           both read one thing, and a mode added later is a designer item plus a line here. */
        private void SetupHighlightModeMenu()
        {
            highlightModeGreenToolStripMenuItem.Tag = LevelViewerHighlightMode.Green;
            highlightModeWireframeToolStripMenuItem.Tag = LevelViewerHighlightMode.Wireframe;
            highlightModeWireframeTransparentToolStripMenuItem.Tag = LevelViewerHighlightMode.WireframeTransparent;
            highlightModeNoneToolStripMenuItem.Tag = LevelViewerHighlightMode.None;

            //Each mode has a viewport hotkey (issue 673) - the item that sets it is where it should read
            foreach (ToolStripItem item in highlightModeToolStripMenuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.Tag is LevelViewerHighlightMode itemMode)
                    menuItem.ShortcutKeyDisplayString = LevelViewerViewportDefinitions.GetHighlightModeShortcut(itemMode);
            }

            //Same as the rest of the Options menus: picking one shouldn't shut the menu you picked it from
            highlightModeToolStripMenuItem.DropDown.Closing += OptionsDropDown_Closing;
        }

        /* Options > Viewport > Selection Highlight Mode. One of four, so the items read as a set of choices
           rather than switches: the chosen one is ticked and clicking it again does nothing. */
        private void highlightModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!((sender as ToolStripMenuItem)?.Tag is LevelViewerHighlightMode mode))
                return;

            SettingsManager.SetInteger(Settings.LevelViewerHighlightMode, (int)mode);
            ApplySettingEffects(new[] { Settings.LevelViewerHighlightMode });
        }

        /// <summary>
        /// The viewport picked a highlight mode with its own hotkey and the setting has already been
        /// stored: move the tick to match. No settings packet goes back - the viewer is where it came from.
        /// </summary>
        internal void RefreshHighlightModeMenu() => ApplyHighlightModeSelectionFromSettings();

        private void ApplyHighlightModeSelectionFromSettings()
        {
            LevelViewerHighlightMode mode = LevelViewerViewportDefinitions.NormalizeHighlightMode(
                SettingsManager.GetInteger(Settings.LevelViewerHighlightMode));

            foreach (ToolStripItem item in highlightModeToolStripMenuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.Tag is LevelViewerHighlightMode itemMode)
                    menuItem.Checked = itemMode == mode;
            }
        }

        private void SetupAntialiasingMenu()
        {
            antialiasingOffToolStripMenuItem.Tag = LevelViewerAntialiasMode.Off;
            antialiasingFxaaToolStripMenuItem.Tag = LevelViewerAntialiasMode.Fxaa;
            antialiasingSmaaToolStripMenuItem.Tag = LevelViewerAntialiasMode.Smaa;
            antialiasingMsaa2xToolStripMenuItem.Tag = LevelViewerAntialiasMode.Msaa2x;
            antialiasingMsaa4xToolStripMenuItem.Tag = LevelViewerAntialiasMode.Msaa4x;
            antialiasingMsaa8xToolStripMenuItem.Tag = LevelViewerAntialiasMode.Msaa8x;
            antialiasingToolStripMenuItem.DropDown.Closing += OptionsDropDown_Closing;
        }

        /* Options > Viewport > Anti-aliasing. One of several, as Selection Highlight Mode is: the chosen one is ticked. */
        private void antialiasingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!((sender as ToolStripMenuItem)?.Tag is LevelViewerAntialiasMode mode))
                return;

            SettingsManager.SetInteger(Settings.LevelViewerAntialiasMode, (int)mode);
            ApplySettingEffects(new[] { Settings.LevelViewerAntialiasMode });
        }

        private void SetupDrawDistanceMenu()
        {
            drawDistanceShortToolStripMenuItem.Tag = LevelViewerDrawDistance.Short;
            drawDistanceMediumToolStripMenuItem.Tag = LevelViewerDrawDistance.Medium;
            drawDistanceLongToolStripMenuItem.Tag = LevelViewerDrawDistance.Long;
            drawDistanceVeryLongToolStripMenuItem.Tag = LevelViewerDrawDistance.VeryLong;
            drawDistanceUnlimitedToolStripMenuItem.Tag = LevelViewerDrawDistance.Unlimited;
            drawDistanceToolStripMenuItem.DropDown.Closing += OptionsDropDown_Closing;
        }

        /* Options > Viewport > Draw Distance. One of several, as Anti-aliasing is: the chosen one is ticked. */
        private void drawDistanceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!((sender as ToolStripMenuItem)?.Tag is LevelViewerDrawDistance preset))
                return;

            SettingsManager.SetInteger(Settings.LevelViewerDrawDistance, (int)preset);
            ApplySettingEffects(new[] { Settings.LevelViewerDrawDistance });
        }

        private void ApplyDrawDistanceSelectionFromSettings()
        {
            LevelViewerDrawDistance preset = LevelViewerViewportDefinitions.NormalizeDrawDistance(
                SettingsManager.GetInteger(Settings.LevelViewerDrawDistance));

            foreach (ToolStripItem item in drawDistanceToolStripMenuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.Tag is LevelViewerDrawDistance itemPreset)
                    menuItem.Checked = itemPreset == preset;
            }
        }

        private void SetupCubemapCaptureSizeMenu()
        {
            cubemapCaptureSizeReplacedToolStripMenuItem.Tag = 0;
            cubemapCaptureSize64ToolStripMenuItem.Tag = 64;
            cubemapCaptureSize128ToolStripMenuItem.Tag = 128;
            cubemapCaptureSize256ToolStripMenuItem.Tag = 256;
            cubemapCaptureSize512ToolStripMenuItem.Tag = 512;
            cubemapCaptureSizeToolStripMenuItem.DropDown.Closing += OptionsDropDown_Closing;
        }

        /* Options > Misc > Cubemap Capture Size. One of several, as Draw Distance is: the chosen one is ticked. */
        private void cubemapCaptureSizeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!((sender as ToolStripMenuItem)?.Tag is int size))
                return;

            SettingsManager.SetInteger(Settings.CubemapCaptureSize, size);
            ApplySettingEffects(new[] { Settings.CubemapCaptureSize });
        }

        private void ApplyCubemapCaptureSizeSelectionFromSettings()
        {
            int size = EnvironmentMapCapture.ConfiguredFaceSize;
            foreach (ToolStripItem item in cubemapCaptureSizeToolStripMenuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.Tag is int itemSize)
                    menuItem.Checked = itemSize == size;
            }
        }

        private void ApplyAntialiasingSelectionFromSettings()
        {
            LevelViewerAntialiasMode mode = LevelViewerViewportDefinitions.NormalizeAntialiasMode(
                SettingsManager.GetInteger(Settings.LevelViewerAntialiasMode));

            foreach (ToolStripItem item in antialiasingToolStripMenuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.Tag is LevelViewerAntialiasMode itemMode)
                    menuItem.Checked = itemMode == mode;
            }
        }

        private void resetRenderFiltersOnLoadToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.ResetRenderFilters);
        }

        private void alwaysFullyRebuildRadiosityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.AlwaysFullyRebuildRadiosity);
        }

        private void skipRadiosityRebuildToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.SkipRadiosityRebuild);
        }

        private void compactCollisionOnBuildToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.CompactCollisionOnBuild);
        }

        /* Options > Save/Build's radiosity pair. Don't Rebuild Radiosity skips the bake that Always Fully Rebuild Radiosity
           changes, so while it is on the other is greyed out and shown unticked, keeping its own setting for when the bake
           comes back (LevelContent.RadiositySettingsFromOptions lets the skip win the same way). */
        private void ApplyRadiosityOptionGates()
        {
            bool skip = SettingsManager.GetBool(Settings.SkipRadiosityRebuild);
            skipRadiosityRebuildToolStripMenuItem.Checked = skip;
            alwaysFullyRebuildRadiosityToolStripMenuItem.Enabled = !skip;
            alwaysFullyRebuildRadiosityToolStripMenuItem.Checked = !skip && SettingsManager.GetBool(Settings.AlwaysFullyRebuildRadiosity);
        }

        private void hideLiveLinkLabelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.HideLiveLinkLabel);
        }

        private void dontShowLevelSelectOnStartupToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.DontShowLevelSelectOnStartup);
        }

        /* Options > Misc > Hide Live Link Label In-Game, told to a connected game straight away (a launch writes it into the
           game's ini too, and each new connection is told it again). An older runtime utils doesn't know the request: it keeps
           its label until the next launch. */
        private static void SendLiveLinkLabelSetting()
        {
            if (RuntimeUtilsConnection.LiveLink.Connected)
                RuntimeUtilsConnection.LiveLink.SetOverlay(!SettingsManager.GetBool(Settings.HideLiveLinkLabel));
        }

        private bool _levelViewerToolbarConfigured;

        private void EnsureLevelViewerToolbarConfigured()
        {
            if (_levelViewerToolbarConfigured || _levelViewerPanel == null)
                return;

            SetupLevelViewerPanelToolbar();
            _levelViewerToolbarConfigured = true;
        }

        private void SetupLevelViewerPanelToolbar()
        {
            if (_levelViewerPanel == null)
                return;

            SetupTransformGridSnapMenu(_levelViewerPanel.PanelTransformGridSnapMenu);
            SetupRotationSnapMenu(_levelViewerPanel.PanelRotationSnapMenu);
            ApplyTransformSnapSelectionsFromSettings();

            _levelViewerPanel.SelectionModeChanged -= LevelViewerPanel_SelectionModeChanged;
            _levelViewerPanel.SelectionModeChanged += LevelViewerPanel_SelectionModeChanged;
            _levelViewerPanel.GizmoModeChanged -= LevelViewerPanel_GizmoModeChanged;
            _levelViewerPanel.GizmoModeChanged += LevelViewerPanel_GizmoModeChanged;
            _levelViewerPanel.CreateModeChanged -= LevelViewerPanel_CreateModeChanged;
            _levelViewerPanel.CreateModeChanged += LevelViewerPanel_CreateModeChanged;
            _levelViewerPanel.StateInfoChanged -= LevelViewerPanel_StateInfoChanged;
            _levelViewerPanel.StateInfoChanged += LevelViewerPanel_StateInfoChanged;
            _levelViewerPanel.ShowZonesChanged -= LevelViewerPanel_ShowZonesChanged;
            _levelViewerPanel.ShowZonesChanged += LevelViewerPanel_ShowZonesChanged;
            _levelViewerPanel.MeasureModeChanged -= LevelViewerPanel_MeasureModeChanged;
            _levelViewerPanel.MeasureModeChanged += LevelViewerPanel_MeasureModeChanged;
            _levelViewerPanel.LiveLinkCameraModeChanged -= LevelViewerPanel_LiveLinkCameraModeChanged;
            _levelViewerPanel.LiveLinkCameraModeChanged += LevelViewerPanel_LiveLinkCameraModeChanged;
            //The panel can be made after Live Link connected: Live Link Camera shows only while it is
            _levelViewerPanel.SetLiveLinkConnected(RuntimeUtilsConnection.Send.Connected);
            ApplyLevelViewerViewportModesFromSettings();
        }

        private void ApplyLevelViewerViewportModesFromSettings()
        {
            if (_levelViewerPanel == null)
                return;

            _levelViewerPanel.ApplySelectionMode(LevelViewerViewportDefinitions.NormalizeDeepSelectMode(
                SettingsManager.GetInteger(Settings.LevelViewerDeepSelectMode)));
            _levelViewerPanel.ApplyGizmoMode(LevelViewerViewportDefinitions.NormalizeGizmoMode(
                SettingsManager.GetInteger(Settings.LevelViewerGizmoMode)));
            _levelViewerPanel.ApplyCreateMode(UnityConnection.ViewerCreateMode.ActiveFunctionType);
            _levelViewerPanel.ApplyMeasureMode(UnityConnection.ViewerMeasureMode.Active);
            _levelViewerPanel.ApplyStateInfo();
            _levelViewerPanel.ApplyShowZones(SettingsManager.GetBool(Settings.ShowZones));
            _levelViewerPanel.ApplyLiveLinkCameraMode(RuntimeUtilsConnection.LiveLinkCameraSync.WantedMode);
        }

        private void LevelViewerPanel_StateInfoChanged(object sender, EventArgs e)
        {
            UnityConnection.Send.SendSettingsPacket();
        }

        private void LevelViewerPanel_ShowZonesChanged(object sender, bool enabled)
        {
            SettingsManager.SetBool(Settings.ShowZones, enabled);

            /* Table first, and only then the settings packet. Nothing is calculated while the overlay
               is off, so switching it on is what asks for one - and the zone packet carries the new
               state itself, so the viewer turns the colouring on and gets the table it should draw in
               the same step. The other way round it would spend the moment in between drawing the
               level from whatever table was left over from the last time it was on. Switching it off
               sends nothing, but drops the table the flowgraph and inspector colour by. */
            UnityConnection.ViewerZoneSync.SendNow();

            UnityConnection.Send.SendSettingsPacket();
        }

        private void LevelViewerPanel_MeasureModeChanged(object sender, bool enabled)
        {
            UnityConnection.ViewerMeasureMode.Active = enabled;

            //Measuring takes the viewport's clicks, as creation mode does: switching it on leaves creation mode
            if (enabled)
                ClearViewerCreateMode();

            UnityConnection.Send.SendSettingsPacket();
        }

        private void LevelViewerPanel_LiveLinkCameraModeChanged(object sender, int mode)
        {
            SettingsManager.SetInteger(Settings.LiveLinkCameraMode, mode);

            //Tells the viewer to stream its camera or follow the game's (or neither), and the game to follow the viewport's
            //or have its own back
            RuntimeUtilsConnection.LiveLinkCameraSync.Refresh();
        }

        private void LevelViewerPanel_SelectionModeChanged(object sender, LevelViewerDeepSelectMode mode)
        {
            //Choosing a selection mode exits entity creation mode
            ClearViewerCreateMode();

            SettingsManager.SetInteger(Settings.LevelViewerDeepSelectMode, (int)mode);
            UnityConnection.Send.SendSettingsPacket();
        }

        private void LevelViewerPanel_GizmoModeChanged(object sender, LevelViewerGizmoMode mode)
        {
            //Choosing a gizmo mode exits entity creation mode
            ClearViewerCreateMode();

            SettingsManager.SetInteger(Settings.LevelViewerGizmoMode, (int)mode);
            UnityConnection.Send.SendSettingsPacket();
        }

        /* Leave entity creation mode, in the toolbar and in our own state. False if it wasn't in
           creation mode, so a caller acting on a key can fall through to what that key otherwise
           means. Doesn't tell the viewer: callers that change other modes send one packet for the
           lot, and ExitViewerCreateMode sends it for callers that don't. */
        private bool ClearViewerCreateMode()
        {
            if (!UnityConnection.ViewerCreateMode.IsActive)
                return false;

            UnityConnection.ViewerCreateMode.ActiveFunctionType = 0;
            _levelViewerPanel?.ApplyCreateMode(0);
            return true;
        }

        /// <summary>Leave entity creation mode and tell the viewer. False if it wasn't active.</summary>
        public bool ExitViewerCreateMode()
        {
            if (!ClearViewerCreateMode())
                return false;

            UnityConnection.Send.SendSettingsPacket();
            return true;
        }

        /// <summary>Stop measuring (the toolbar's Measure) and tell the viewer. False if it wasn't on.</summary>
        public bool ExitViewerMeasureMode()
        {
            if (!UnityConnection.ViewerMeasureMode.Active)
                return false;

            UnityConnection.ViewerMeasureMode.Active = false;
            _levelViewerPanel?.ApplyMeasureMode(false);
            UnityConnection.Send.SendSettingsPacket();
            return true;
        }

        private void LevelViewerPanel_CreateModeChanged(object sender, uint functionType)
        {
            UnityConnection.ViewerCreateMode.ActiveFunctionType = functionType;

            if (functionType != 0)
            {
                //Entering creation mode disables the transform gizmo
                SettingsManager.SetInteger(Settings.LevelViewerGizmoMode, (int)LevelViewerGizmoMode.None);
                _levelViewerPanel?.ApplyGizmoMode(LevelViewerGizmoMode.None);

                //... and stops measuring: both take the viewport's clicks
                UnityConnection.ViewerMeasureMode.Active = false;
                _levelViewerPanel?.ApplyMeasureMode(false);

                //Make sure the created entities will actually be visible in the viewer
                if (!RenderFilters.IsEnabled(functionType))
                {
                    RenderFilters.SetEnabled(functionType, true);
                    UnityConnection.Send.SendRenderFilterPacket();
                    _renderFiltersPanel?.RefreshFilters();
                }
            }

            UnityConnection.Send.SendSettingsPacket();
        }

        private void ApplyTransformSnapSelectionsFromSettings()
        {
            //Normalise against the current (possibly user-edited) list: if the increment that was
            //selected has been deleted, the selection lands on its nearest neighbour, and the value is
            //written back so the setting, the tick, the caption and the viewer packet all agree.
            float grid = SnapIncrementSettings.NormalizeGrid(SettingsManager.GetFloat(Settings.TransformGridSnap));
            if (!SnapValuesEqual(grid, SettingsManager.GetFloat(Settings.TransformGridSnap)))
                SettingsManager.SetFloat(Settings.TransformGridSnap, grid);
            ApplyTransformGridSnapSelection(grid);

            float rot = SnapIncrementSettings.NormalizeRotation(SettingsManager.GetFloat(Settings.RotationSnapDegrees));
            if (!SnapValuesEqual(rot, SettingsManager.GetFloat(Settings.RotationSnapDegrees)))
                SettingsManager.SetFloat(Settings.RotationSnapDegrees, rot);
            ApplyRotationSnapSelection(rot);
        }

        //Flip a boolean setting and route its effect through the single ApplySettingEffects path
        private void ToggleBoolSetting(string key)
        {
            SettingsManager.SetBool(key, !SettingsManager.GetBool(key));
            ApplySettingEffects(new[] { key });
        }

        /// <summary>The Snap Increments popup edited a list; rebuild the menus and push the viewer packet.</summary>
        public void ApplySnapIncrementChange(string[] changedKeys)
        {
            if (changedKeys != null && changedKeys.Length != 0)
                ApplySettingEffects(changedKeys);
        }

        private void SetupTransformGridSnapMenu(ToolStripDropDownButton parent)
        {
            if (parent == null)
                return;

            parent.DropDownItems.Clear();
            _transformGridSnapMenuItems.Clear();

            foreach (float value in SnapIncrementSettings.GridValues)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(TransformSnapDefinitions.FormatGridSnapLabel(value))
                {
                    CheckOnClick = false,
                    Tag = value,
                };
                item.Click += TransformGridSnapMenuItem_Click;
                _transformGridSnapMenuItems[value] = item;
                parent.DropDownItems.Add(item);
            }

            //Vertex snap is a mode, not a distance, so it sits apart from the values as its own toggle.
            //On means it is always active; otherwise the viewport turns it on only while V is held.
            parent.DropDownItems.Add(new ToolStripSeparator());
            _vertexSnapMenuItem = new ToolStripMenuItem("Vertex")
            {
                CheckOnClick = false,
                Checked = SettingsManager.GetBool(Settings.TransformVertexSnap),
                ShortcutKeyDisplayString = "Hold V",
                ToolTipText = "Snap the drag to mesh vertices. Turn on to keep it active, or hold V in the viewport.",
            };
            _vertexSnapMenuItem.Click += VertexSnapMenuItem_Click;
            parent.DropDownItems.Add(_vertexSnapMenuItem);
        }

        private void VertexSnapMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.TransformVertexSnap);
        }

        private void SetupRotationSnapMenu(ToolStripDropDownButton parent)
        {
            if (parent == null)
                return;

            parent.DropDownItems.Clear();
            _rotationSnapMenuItems.Clear();

            foreach (float value in SnapIncrementSettings.RotationValues)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(TransformSnapDefinitions.FormatRotationSnapLabel(value))
                {
                    CheckOnClick = false,
                    Tag = value,
                };
                item.Click += RotationSnapMenuItem_Click;
                _rotationSnapMenuItems[value] = item;
                parent.DropDownItems.Add(item);
            }
        }

        private void ApplyTransformGridSnapSelection(float value)
        {
            foreach (KeyValuePair<float, ToolStripMenuItem> entry in _transformGridSnapMenuItems)
                entry.Value.Checked = SnapValuesEqual(entry.Key, value);

            bool vertex = SettingsManager.GetBool(Settings.TransformVertexSnap);
            if (_vertexSnapMenuItem != null)
                _vertexSnapMenuItem.Checked = vertex;

            if (_levelViewerPanel?.PanelTransformGridSnapMenu != null)
            {
                _levelViewerPanel.PanelTransformGridSnapMenu.Text = "Transform Snap: "
                    + TransformSnapDefinitions.FormatGridSnapLabel(value)
                    + (vertex ? " + Vertex" : "");
            }
        }

        private void ApplyRotationSnapSelection(float value)
        {
            foreach (KeyValuePair<float, ToolStripMenuItem> entry in _rotationSnapMenuItems)
                entry.Value.Checked = SnapValuesEqual(entry.Key, value);

            if (_levelViewerPanel?.PanelRotationSnapMenu != null)
            {
                _levelViewerPanel.PanelRotationSnapMenu.Text = "Rotation Snap: "
                    + TransformSnapDefinitions.FormatRotationSnapLabel(value);
            }
        }

        private static bool SnapValuesEqual(float left, float right)
        {
            return Math.Abs(left - right) < 0.0001f;
        }

        private void TransformGridSnapMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = (ToolStripMenuItem)sender;
            float value = SnapIncrementSettings.NormalizeGrid((float)item.Tag);
            ApplyTransformGridSnapSelection(value);
            SettingsManager.SetFloat(Settings.TransformGridSnap, value);
            UnityConnection.Send.SendSettingsPacket();
        }

        private void RotationSnapMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem item = (ToolStripMenuItem)sender;
            float value = SnapIncrementSettings.NormalizeRotation((float)item.Tag);
            ApplyRotationSnapSelection(value);
            SettingsManager.SetFloat(Settings.RotationSnapDegrees, value);
            UnityConnection.Send.SendSettingsPacket();
        }

        private void OnSettingsChanged(object sender, SettingsChangedEventArgs e)
        {
            if (!e.ExternalChange || e.ChangedKeys.Count == 0)
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => ApplySettingEffects(e.ChangedKeys)));
                return;
            }

            ApplySettingEffects(e.ChangedKeys);
        }

        private static readonly HashSet<string> ViewerSettingsKeys = new HashSet<string>
        {
            Settings.HighlightAliases,
            Settings.HighlightProxies,
            Settings.FocusOnSelected,
            Settings.FixCameraToSelected,
            Settings.ShowCameraPosition,
            Settings.RenderWireframe,
            Settings.RenderGalaxy,
            Settings.RenderFog,
            Settings.RenderWater,
            Settings.PlanarReflections,
            Settings.RenderPlanets,
            Settings.LevelViewerAntialiasMode,
            Settings.LevelViewerDrawDistance,
            Settings.HideNestedScriptEntities,
            Settings.ShowNavmeshMetadata,
            Settings.ShowCoverMetadata,
            Settings.HideBackstageNavmesh,
            Settings.MetadataRange,
            Settings.LevelViewerDeepSelectMode,
            Settings.LevelViewerGizmoMode,
            Settings.LevelViewerHighlightMode,
            Settings.TransformGridSnap,
            Settings.RotationSnapDegrees,
            Settings.TransformVertexSnap,
        };

        private static bool ShouldApplySetting(string key, IReadOnlyList<string> changedKeys)
        {
            return changedKeys == null || changedKeys.Count == 0 || SettingsChangedEventArgs.ContainsKey(changedKeys, key);
        }

        private void ApplyAllOptionCheckboxesFromSettings(IReadOnlyList<string> changedKeys)
        {
            if (ShouldApplySetting(Settings.RuntimeUtilsOpt, changedKeys))
                liveLinkBtn.Checked = SettingsManager.GetBool(Settings.RuntimeUtilsOpt);

            if (ShouldApplySetting(Settings.ShowShortGuids, changedKeys))
                showEntityIDs.Checked = SettingsManager.GetBool(Settings.ShowShortGuids);
            if (ShouldApplySetting(Settings.CompNameOnlyOpt, changedKeys))
                searchOnlyCompositeNames.Checked = SettingsManager.GetBool(Settings.CompNameOnlyOpt);
            if (ShouldApplySetting(Settings.ShowSavedMsgOpt, changedKeys))
                showConfirmationWhenSavingToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.ShowSavedMsgOpt);
            if (ShouldApplySetting(Settings.PromptSaveOnClose, changedKeys))
                promptToSaveOnCloseToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.PromptSaveOnClose);
            if (ShouldApplySetting(Settings.AllowAiAssistants, changedKeys))
            {
                allowAiAssistantsToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.AllowAiAssistants, true);
                if (_shown)
                    ApplyAiAssistantSetting();
            }
            if (ShouldApplySetting(Settings.ShowTexOpt, changedKeys))
                useTexturedModelViewExperimentalToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.ShowTexOpt);
            if (ShouldApplySetting(Settings.CompositeBrowserMode, changedKeys))
                ApplyCompositeBrowserModeSelectionFromSettings();
            if (ShouldApplySetting(Settings.CompositePreviewsInTrees, changedKeys))
                showCompositePreviewsInTreeViewsToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.CompositePreviewsInTrees, false);
            if (ShouldApplySetting(Settings.CompositePreviewScale, changedKeys))
                ApplyCompositePreviewScaleSelectionFromSettings();
            if (ShouldApplySetting(Settings.KeepUsesWindowOpen, changedKeys))
                keepFunctionUsesWindowOpenToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.KeepUsesWindowOpen);
            if (ShouldApplySetting(Settings.LaunchGameWhenSaved, changedKeys))
                openGameOnSaveToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.LaunchGameWhenSaved);
            if (ShouldApplySetting(Settings.ShowGamePlatform, changedKeys))
                showGamePlatformToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.ShowGamePlatform);
            if (ShouldApplySetting(Settings.PopulateAllPinsOnCreateNode, changedKeys))
                populateAllNodePinsWhenCreatedToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.PopulateAllPinsOnCreateNode);
            if (ShouldApplySetting(Settings.FocusCanvasOnNewNode, changedKeys))
                focusCanvasOnNewNodeToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.FocusCanvasOnNewNode);
            if (ShouldApplySetting(Settings.NodeIconsWhenZoomedOut, changedKeys))
                showNodeIconsWhenZoomedOutToolStripMenuItem.Checked = EditorIcons.NodeIconsWhenZoomedOut;
            if (ShouldApplySetting(Settings.DarkMode, changedKeys))
                darkModeToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.DarkMode);
            if (ShouldApplySetting(Settings.AskBeforeDeletingNode, changedKeys))
                showConfirmationWhenDeletingNodeToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.AskBeforeDeletingNode);
            if (ShouldApplySetting(Settings.DeleteEntityWithLastNode, changedKeys))
                deleteEntityWithLastNodeToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.DeleteEntityWithLastNode);

            if (ShouldApplySetting(Settings.LevelViewerHighlightMode, changedKeys))
                ApplyHighlightModeSelectionFromSettings();
            if (ShouldApplySetting(Settings.LevelViewerAntialiasMode, changedKeys))
                ApplyAntialiasingSelectionFromSettings();
            if (ShouldApplySetting(Settings.LevelViewerDrawDistance, changedKeys))
                ApplyDrawDistanceSelectionFromSettings();

            if (ShouldApplySetting(Settings.HighlightAliases, changedKeys))
                highlightAliasesToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.HighlightAliases);
            if (ShouldApplySetting(Settings.HighlightProxies, changedKeys))
                highlightProxiesToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.HighlightProxies);
            if (ShouldApplySetting(Settings.FocusOnSelected, changedKeys))
                focusOnSelectedToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.FocusOnSelected);
            if (ShouldApplySetting(Settings.FixCameraToSelected, changedKeys))
                fixCameraToSelectedEntityToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.FixCameraToSelected);
            if (ShouldApplySetting(Settings.ShowCameraPosition, changedKeys))
                showCameraPositionToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.ShowCameraPosition);
            if (ShouldApplySetting(Settings.RenderWireframe, changedKeys))
                renderWireframeToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.RenderWireframe);
            if (ShouldApplySetting(Settings.RenderGalaxy, changedKeys))
                renderGalaxyToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.RenderGalaxy);
            if (ShouldApplySetting(Settings.RenderFog, changedKeys))
                renderFogToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.RenderFog);
            if (ShouldApplySetting(Settings.RenderWater, changedKeys))
                renderWaterToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.RenderWater);
            if (ShouldApplySetting(Settings.RenderGalaxy, changedKeys) || ShouldApplySetting(Settings.RenderPlanets, changedKeys)
                || ShouldApplySetting(Settings.RenderWater, changedKeys) || ShouldApplySetting(Settings.PlanarReflections, changedKeys))
                ApplyRenderOptionGates();
            if (ShouldApplySetting(Settings.HideNestedScriptEntities, changedKeys))
                hideNestedScriptEntitiesToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.HideNestedScriptEntities);
            if (ShouldApplySetting(Settings.ShowNavmeshMetadata, changedKeys))
                showNavmeshMetadataToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.ShowNavmeshMetadata);
            if (ShouldApplySetting(Settings.ShowCoverMetadata, changedKeys))
                showCoverMetadataToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.ShowCoverMetadata);
            if (ShouldApplySetting(Settings.HideBackstageNavmesh, changedKeys))
                hideBackstageNavmeshToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.HideBackstageNavmesh);
            if (ShouldApplySetting(Settings.MetadataRange, changedKeys))
            {
                int range = LevelViewerViewportDefinitions.NormalizeMetadataRange(SettingsManager.GetInteger(Settings.MetadataRange));
                foreach (ToolStripMenuItem item in metadataRangeToolStripMenuItem.DropDownItems)
                    item.Checked = int.TryParse(item.Tag as string, out int metres) && metres == range;
            }
            if (ShouldApplySetting(Settings.ResetRenderFilters, changedKeys))
                resetRenderFiltersOnLoadToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.ResetRenderFilters);
            if (ShouldApplySetting(Settings.AlwaysFullyRebuildRadiosity, changedKeys) || ShouldApplySetting(Settings.SkipRadiosityRebuild, changedKeys))
                ApplyRadiosityOptionGates();
            if (ShouldApplySetting(Settings.CompactCollisionOnBuild, changedKeys))
                compactCollisionOnBuildToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.CompactCollisionOnBuild);
            if (ShouldApplySetting(Settings.CubemapCaptureSize, changedKeys))
                ApplyCubemapCaptureSizeSelectionFromSettings();
            if (ShouldApplySetting(Settings.HideLiveLinkLabel, changedKeys))
            {
                hideLiveLinkLabelToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.HideLiveLinkLabel);
                SendLiveLinkLabelSetting();
            }
            if (ShouldApplySetting(Settings.DontShowLevelSelectOnStartup, changedKeys))
                dontShowLevelSelectOnStartupToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.DontShowLevelSelectOnStartup);
        }

        /* Render Planets and Use Planar Reflections each hang off the option above them. Planets are drawn in the galaxy's sky,
           so with Render Galaxy off they are off too, and shown so; planar reflections are the water's, greyed while Render
           Water is off. Each keeps its own setting for when the one above comes back on (the viewer gates the same way). */
        private void ApplyRenderOptionGates()
        {
            bool galaxy = SettingsManager.GetBool(Settings.RenderGalaxy);
            bool water = SettingsManager.GetBool(Settings.RenderWater);
            renderPlanetsToolStripMenuItem.Enabled = Singleton.ViewportEnabled && galaxy;
            renderPlanetsToolStripMenuItem.Checked = galaxy && SettingsManager.GetBool(Settings.RenderPlanets);
            planarReflectionsToolStripMenuItem.Enabled = Singleton.ViewportEnabled && water;
            planarReflectionsToolStripMenuItem.Checked = SettingsManager.GetBool(Settings.PlanarReflections);
        }

        private void ApplySettingEffects(IReadOnlyList<string> changedKeys)
        {
            ApplyAllOptionCheckboxesFromSettings(changedKeys);

            bool pushViewerSettings = false;

            if (ShouldApplySetting(Settings.ShowShortGuids, changedKeys))
                ApplyShowShortGuidsDisplayRefresh();

            //Covers the settings file being edited outside the app, where nothing has switched yet
            if (ShouldApplySetting(Settings.DarkMode, changedKeys))
                Theming.ThemeManager.SetDark(SettingsManager.GetBool(Settings.DarkMode));

            //The browser lays its panel out again for the mode: list rebuilt, path row shown or hidden, panel collapsed or not
            if (ShouldApplySetting(Settings.CompositeBrowserMode, changedKeys))
                UpdateCompositeBrowserDockState();

            //Previews in the browser's tree and list, and their size; pickers open later read the settings for themselves
            if (ShouldApplySetting(Settings.CompositePreviewsInTrees, changedKeys) || ShouldApplySetting(Settings.CompositePreviewScale, changedKeys))
                _compositeBrowser?.ApplyCompositePreviewSettings();

            //The browser and any open composite picker: a search on show matches again, and the Search buttons' hover text follows
            if (ShouldApplySetting(Settings.CompNameOnlyOpt, changedKeys))
                CompositeSearchOption.RaiseChanged();

            //Open script flowgraphs and animation trees draw zoomed-out nodes as icons, or in full, at once
            if (ShouldApplySetting(Settings.NodeIconsWhenZoomedOut, changedKeys))
                EditorIcons.RaiseNodeIconsWhenZoomedOutChanged();

            if (ShouldApplySetting(Settings.RuntimeUtilsOpt, changedKeys))
                ApplyRuntimeUtilsOptFromSettings();

            //Live Link Camera changed elsewhere (the settings file): the toolbar menu, the viewer and the game follow
            if (ShouldApplySetting(Settings.LiveLinkCameraMode, changedKeys))
            {
                _levelViewerPanel?.ApplyLiveLinkCameraMode(RuntimeUtilsConnection.LiveLinkCameraSync.WantedMode);
                RuntimeUtilsConnection.LiveLinkCameraSync.Refresh();
            }

            if (ShouldApplySetting(Settings.LevelViewerDeepSelectMode, changedKeys)
                || ShouldApplySetting(Settings.LevelViewerGizmoMode, changedKeys))
                ApplyLevelViewerViewportModesFromSettings();

            //The increment lists were edited: rebuild the two menus, then re-select (which lands the
            //current value on its nearest surviving increment if the selected one was removed).
            if (ShouldApplySetting(Settings.TransformSnapIncrements, changedKeys)
                || ShouldApplySetting(Settings.RotationSnapIncrements, changedKeys))
            {
                if (_levelViewerPanel != null)
                {
                    SetupTransformGridSnapMenu(_levelViewerPanel.PanelTransformGridSnapMenu);
                    SetupRotationSnapMenu(_levelViewerPanel.PanelRotationSnapMenu);
                }
            }

            if (ShouldApplySetting(Settings.TransformGridSnap, changedKeys)
                || ShouldApplySetting(Settings.RotationSnapDegrees, changedKeys)
                || ShouldApplySetting(Settings.TransformVertexSnap, changedKeys)
                || ShouldApplySetting(Settings.TransformSnapIncrements, changedKeys)
                || ShouldApplySetting(Settings.RotationSnapIncrements, changedKeys))
                ApplyTransformSnapSelectionsFromSettings();

            if (ShouldApplySetting(Settings.BoxRenderFilters, changedKeys))
            {
                _renderFiltersPanel?.RefreshFilters();
                if (Singleton.ViewportEnabled)
                    UnityConnection.Send.SendRenderFilterPacket();
            }

            if (ShouldApplySetting(Settings.ShowGamePlatform, changedKeys))
                UpdateTitle();

            foreach (string key in ViewerSettingsKeys)
            {
                if (ShouldApplySetting(key, changedKeys))
                {
                    pushViewerSettings = true;
                    break;
                }
            }

            if (ShouldApplySetting(Settings.NumericStep, changedKeys)
                || ShouldApplySetting(Settings.NumericStepRot, changedKeys))
                NumericStepSettings.NotifyChanged();

            if (pushViewerSettings && Singleton.ViewportEnabled)
                UnityConnection.Send.SendSettingsPacket();
        }

        /* The Live Link button stays on while the game is not there yet: the game only serves the live link when it was
           launched from OpenCAGE with Enable Live Link (LaunchGame writes LiveLink=1, and switches this on), so the game is
           found when it starts. Connecting happens off the UI thread - a refused connect takes the network stack ~2 s. */
        private void ApplyRuntimeUtilsOptFromSettings()
        {
            bool wanted = LiveLinkWanted;
            if (wanted)
                TryConnectLiveLink();
            else
                Task.Run(() => RuntimeUtilsConnection.Send.Stop()); //waits out a connect attempt in progress (~2 s when refused): not on the UI thread

            liveLinkBtn.Checked = SettingsManager.GetBool(Settings.RuntimeUtilsOpt);
            UpdateLiveLinkMenu();
        }

        /* The Live Link button's setting is one for every install (the settings file sits beside OpenCAGE.exe), but only the
           builds the runtime utils support (Steam, GOG, Epic Games Store) serve the live link, and only there is there a button
           to switch it off: anywhere else it counts as off, without being written, so those installs keep it */
        private static bool LiveLinkWanted => LaunchGame.RuntimeUtilsSupports(Singleton.Platform) && SettingsManager.GetBool(Settings.RuntimeUtilsOpt);

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint access, bool inherit, int pid);
        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern bool QueryFullProcessImageName(IntPtr process, int flags, System.Text.StringBuilder name, ref int size);
        [System.Runtime.InteropServices.DllImport("kernel32.dll")]
        private static extern bool CloseHandle(IntPtr handle);

        /// <summary>
        /// Whether this install's Alien: Isolation (its AI.exe) is running. A game from another install is not - it would
        /// take the live link's one connection, or be sent this install's edits - nor is one whose path cannot be read. Goes
        /// through every process: keep it off the UI thread where it is asked often.
        /// </summary>
        internal static bool GameRunning()
        {
            string install;
            try
            {
                install = Path.GetFullPath(Singleton.PathToAI).TrimEnd('\\', '/');
            }
            catch
            {
                return false;
            }
            bool ours = false;
            foreach (Process process in Process.GetProcessesByName("AI"))
            {
                try
                {
                    //The game is 32-bit and OpenCAGE 64-bit: its path comes from the limited query, not MainModule
                    IntPtr handle = OpenProcess(0x1000 /*PROCESS_QUERY_LIMITED_INFORMATION*/, false, process.Id);
                    if (handle != IntPtr.Zero)
                    {
                        try
                        {
                            System.Text.StringBuilder name = new System.Text.StringBuilder(1024);
                            int size = name.Capacity;
                            if (QueryFullProcessImageName(handle, 0, name, ref size)
                                && string.Equals(Path.GetDirectoryName(name.ToString()).TrimEnd('\\', '/'), install, StringComparison.OrdinalIgnoreCase))
                                ours = true;
                        }
                        finally
                        {
                            CloseHandle(handle);
                        }
                    }
                }
                catch
                {
                    //Gone meanwhile, or not ours to ask about
                }
                process.Dispose();
            }
            return ours;
        }

        private bool _liveLinkConnecting = false;
        private bool _liveLinkNotListeningShown = false;
        private int _liveLinkRefusals = 0;
        private async void TryConnectLiveLink()
        {
            if (_liveLinkConnecting || RuntimeUtilsConnection.Send.Connected || !LiveLinkWanted)
                return;
            _liveLinkConnecting = true;
            bool running = false;
            bool connected;
            try
            {
                //Looking for the game goes through every process: that too off the UI thread, as this is asked every 3 s
                connected = await Task.Run(() => (running = GameRunning()) && RuntimeUtilsConnection.Send.Start());
            }
            finally
            {
                _liveLinkConnecting = false;
            }
            if (!running)
                return; //no game yet: not a refusal
            if (connected)
            {
                _liveLinkNotListeningShown = false;
                _liveLinkRefusals = 0;
            }
            else if (!_liveLinkNotListeningShown && !IsDisposed)
            {
                //A game launched with the live link opens it a moment after it starts (and Launch Game has this looking for
                //it from then): only one launched without it, or still without it after a few tries, is said to be so
                _liveLinkRefusals++;
                if (!LaunchGame.LiveLinkInstalled() || _liveLinkRefusals >= 5)
                {
                    _liveLinkNotListeningShown = true;
                    ShowLiveLinkActivity("Live Link: the game is running but not serving Live Link - restart it from OpenCAGE (Launch Game) with Live Link ticked");
                }
            }
        }

        private void connectToRuntimeUtils_Click(object sender, EventArgs e)
        {
            bool wanted = !SettingsManager.GetBool(Settings.RuntimeUtilsOpt);
            //Breakpoints set from here would stop the game with nothing left to let it go on: switched off before the connection goes
            if (!wanted)
                RuntimeUtilsConnection.LiveLinkDebugger.DisarmOnLeave();
            SettingsManager.SetBool(Settings.RuntimeUtilsOpt, wanted);
            _liveLinkNotListeningShown = false;
            _liveLinkRefusals = 0;
            ApplySettingEffects(new[] { Settings.RuntimeUtilsOpt });
            if (!wanted)
                ShowLiveLinkActivity("Live Link: off");
            else if (!RuntimeUtilsConnection.Send.Connected && !GameRunning())
                ShowLiveLinkActivity("Live Link: on - launch the game from OpenCAGE (Launch Game) with Live Link ticked, and it connects once the game is up");
            OnLiveLinkConnectionChanged();
        }

        /* The Live Link menu, beside Launch Game: there only while the game is running and serves Live Link, and only for
           the builds the runtime utils (which serve it) support. The game is looked for every couple of seconds, off the UI
           thread, and again whenever it is launched. */
        private System.Windows.Forms.Timer _liveLinkMenuWatch;
        private bool _liveLinkMenuLooking = false;
        private bool _gameServesLiveLink = false;

        private void StartLiveLinkMenuWatch()
        {
            if (!LaunchGame.RuntimeUtilsSupports(Singleton.Platform) || _liveLinkMenuWatch != null)
                return;
            _liveLinkMenuWatch = new System.Windows.Forms.Timer() { Interval = 2000 };
            _liveLinkMenuWatch.Tick += (s, e) => RefreshLiveLinkMenu();
            _liveLinkMenuWatch.Start();
        }

        /// <summary>Look for the game again, and show the Live Link menu (or not) to match. UI thread.</summary>
        private async void RefreshLiveLinkMenu()
        {
            if (_liveLinkMenuLooking || IsDisposed || !LaunchGame.RuntimeUtilsSupports(Singleton.Platform))
                return;
            _liveLinkMenuLooking = true;
            try
            {
                bool serves = false;
                await Task.Run(() => serves = GameRunning() && LaunchGame.LiveLinkInstalled());
                _gameServesLiveLink = serves;
            }
            catch (Exception ex)
            {
                Debug.Log("Live Link", "Could not look for the game: " + ex.Message);
            }
            finally
            {
                _liveLinkMenuLooking = false;
            }
            UpdateLiveLinkMenu();
        }

        /// <summary>
        /// The Live Link button as the game was last found, and as the connection is now: pressed while Connect to Game is
        /// on, its tooltip saying where that stands. UI thread.
        /// </summary>
        private void UpdateLiveLinkMenu()
        {
            if (IsDisposed)
                return;
            bool connected = RuntimeUtilsConnection.Send.Connected;
            bool wanted = SettingsManager.GetBool(Settings.RuntimeUtilsOpt);
            //A game launched without Live Link has nothing to connect to: no button for it
            liveLinkBtn.Visible = LaunchGame.RuntimeUtilsSupports(Singleton.Platform) && (_gameServesLiveLink || connected);
            liveLinkBtn.Checked = wanted;
            liveLinkBtn.ToolTipText = connected ? "Connected to the game: script edits reach it as they are made, entity methods can be triggered from the Entity Inspector or a method pin's right-click menu, and the viewport's Live Link Camera menu is there. Click to disconnect."
                : wanted ? "Waiting for the game to serve Live Link (it opens it a moment after starting). Click to stop connecting."
                : "Connect to the running game over Live Link: script edits reach it as they are made, and entity methods can be triggered from the Entity Inspector or a method pin's right-click menu.";
        }

        /// <summary>
        /// The game is about to be launched (the Launch Game window, or launch_game), serving the live link or not. Serving
        /// it, OpenCAGE connects by itself: the Live Link button is switched on, and the game found once it is up. Any thread.
        /// </summary>
        public void OnGameLaunching(bool servesLiveLink)
        {
            if (IsDisposed || !IsHandleCreated)
                return;
            if (InvokeRequired)
            {
                try
                {
                    BeginInvoke(new Action(() => OnGameLaunching(servesLiveLink)));
                }
                catch
                {
                    //Closing
                }
                return;
            }
            if (servesLiveLink)
            {
                SettingsManager.SetBool(Settings.RuntimeUtilsOpt, true);
                _liveLinkNotListeningShown = false;
                _liveLinkRefusals = 0;
                ApplySettingEffects(new[] { Settings.RuntimeUtilsOpt });
                OnLiveLinkConnectionChanged();
            }
            //A new session: the Error Log opens with Launch Game's Error log ticked, and starts afresh (emptied too, with its Clear
            //on Play on) - the game numbers its errors from the start again
            bool errorLog = servesLiveLink && LaunchGame.ErrorLogOn();
            if (errorLog || ErrorLog.IsOpen)
                RuntimeUtilsConnection.ScriptErrorLog.NewSession(SettingsManager.GetBool(Settings.ErrorLogClearOnPlay, true));
            if (errorLog)
                ErrorLog.Open();
            RefreshLiveLinkMenu();
        }

        /* Live link messages go in the status bar while it is free, and clear themselves after a while */
        private System.Windows.Forms.Timer _liveLinkStatusTimer;
        private string _liveLinkStatus = null;
        public void ShowLiveLinkActivity(string text)
        {
            if (IsDisposed)
                return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => ShowLiveLinkActivity(text)));
                return;
            }
            Debug.Log("Live Link", text);
            //Only ever replaces or clears its own message, never another's (a shader database harvest's, say)
            if (_liveLinkStatus != null && _idleStatus == _liveLinkStatus)
                SetIdleStatus(null);
            _liveLinkStatus = text;
            SetIdleStatus(text);
            if (_liveLinkStatusTimer == null)
            {
                _liveLinkStatusTimer = new System.Windows.Forms.Timer() { Interval = 8000 };
                _liveLinkStatusTimer.Tick += (s, e) =>
                {
                    _liveLinkStatusTimer.Stop();
                    if (_liveLinkStatus != null && _idleStatus == _liveLinkStatus)
                        SetIdleStatus(null);
                };
            }
            _liveLinkStatusTimer.Stop();
            _liveLinkStatusTimer.Start();
        }

        /* While the live link is switched on, a game that closes (or restarts, or has not finished starting) is
           reconnected to when it is back, rather than the option quietly doing nothing from then on */
        private System.Windows.Forms.Timer _liveLinkReconnect;
        private bool _liveLinkWasConnected = false;
        private void OnLiveLinkConnectionChanged()
        {
            if (IsDisposed || !IsHandleCreated)
                return;
            BeginInvoke(new Action(() =>
            {
                bool connected = RuntimeUtilsConnection.Send.Connected;
                bool wanted = LiveLinkWanted;
                //Every new connection starts with Live Link Camera off: the game keeps the player's camera and the viewport
                //stays where it is, until a sync is chosen for this connection
                if (connected && !_liveLinkWasConnected)
                {
                    SettingsManager.SetInteger(Settings.LiveLinkCameraMode, (int)RuntimeUtilsConnection.LiveLinkCameraSync.CameraMode.Disabled);
                    _levelViewerPanel?.ApplyLiveLinkCameraMode(RuntimeUtilsConnection.LiveLinkCameraSync.CameraMode.Disabled);
                    //The label as the option is now (it may have changed since the game was launched)
                    SendLiveLinkLabelSetting();
                }
                //Live Link Camera needs a game to follow or be followed by: shown while connected, and started or stopped with it
                _levelViewerPanel?.SetLiveLinkConnected(connected);
                RuntimeUtilsConnection.LiveLinkCameraSync.Refresh();
                //Pressed while the live link is switched on, connected or waiting for the game
                UpdateLiveLinkMenu();
                if (connected != _liveLinkWasConnected)
                {
                    ShowLiveLinkActivity(connected ? "Live Link: connected to the game" : "Live Link: the game is no longer connected" + (wanted ? " - will reconnect when it is back" : ""));
                    _liveLinkWasConnected = connected;
                }
                if (connected || !wanted)
                {
                    _liveLinkReconnect?.Stop();
                    return;
                }
                if (_liveLinkReconnect == null)
                {
                    _liveLinkReconnect = new System.Windows.Forms.Timer() { Interval = 3000 };
                    _liveLinkReconnect.Tick += (s, e) =>
                    {
                        if (RuntimeUtilsConnection.Send.Connected || !LiveLinkWanted)
                        {
                            _liveLinkReconnect.Stop();
                            return;
                        }
                        TryConnectLiveLink();
                    };
                }
                _liveLinkReconnect.Start();
            }));
        }

        private void KillLevelViewer()
        {
            if (_levelViewerPanel == null)
                return;

            _levelViewerPanel.Stop();
            _compositeDisplay?.HideLevelViewerPanel();
        }

        private void showEntityIDs_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.ShowShortGuids);
        }

        private void ApplyShowShortGuidsDisplayRefresh()
        {
            LevelContent content = _compositeBrowser?.Content;
            content?.ClearEntityListViewCache();
            content?.EditorUtils?.ClearEntityNameCache();

            _compositeDisplay?.ReloadEntityListFromComposite();
            _compositeDisplay?.RefreshPathBreadcrumb();
            _compositeDisplay?.ReloadAllEntities();
            _entitySearch?.InitializeFromLevel();
        }

        private void searchOnlyCompositeNames_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.CompNameOnlyOpt);
        }

        private void showConfirmationWhenSavingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.ShowSavedMsgOpt);
        }

        private void promptToSaveOnCloseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.PromptSaveOnClose);
        }

        private void allowAiAssistantsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.AllowAiAssistants);
        }

        /* AI assistants reach the editor over a local pipe (see MCP.McpServer), only while the option is on - whoever started
         * this OpenCAGE. While it is off, a marker tells OpenCAGE.MCP so, and it gives up at once rather than waiting. */
        private EventWaitHandle _aiAssistantsOff = null;
        private void ApplyAiAssistantSetting()
        {
            if (SettingsManager.GetBool(Settings.AllowAiAssistants, true))
            {
                _aiAssistantsOff?.Dispose();
                _aiAssistantsOff = null;
                MCP.McpServer.Start();
            }
            else
            {
                MCP.McpServer.Stop();
                if (_aiAssistantsOff == null)
                    try { _aiAssistantsOff = new EventWaitHandle(false, EventResetMode.ManualReset, @"Local\OpenCAGE_MCP_Off"); } catch { }
            }
        }

        private void useTexturedModelViewExperimentalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.ShowTexOpt);
        }

        private void SetupCompositeBrowserModeMenu()
        {
            browserModeTreeOnlyToolStripMenuItem.Tag = CompositeBrowserMode.TreeOnly;
            browserModeTreeAndBrowserToolStripMenuItem.Tag = CompositeBrowserMode.TreeAndBrowser;
            browserModeTreeAndPreviewToolStripMenuItem.Tag = CompositeBrowserMode.TreeAndPreview;

            //Same as the rest of the Options menus: picking one shouldn't shut the menu you picked it from
            compositeBrowserModeToolStripMenuItem.DropDown.Closing += OptionsDropDown_Closing;

            previewScale50ToolStripMenuItem.Tag = 50;
            previewScale75ToolStripMenuItem.Tag = 75;
            previewScale100ToolStripMenuItem.Tag = 100;
            previewScale150ToolStripMenuItem.Tag = 150;
            previewScale200ToolStripMenuItem.Tag = 200;
            compositePreviewScaleToolStripMenuItem.DropDown.Closing += OptionsDropDown_Closing;
        }

        /* Options > Composite Display > Composite Browser Mode. One of three, so the items read as a set of
           choices rather than switches: the chosen one is ticked and clicking it again does nothing. */
        private void browserModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!((sender as ToolStripMenuItem)?.Tag is CompositeBrowserMode mode))
                return;

            CompositeBrowserModes.Set(mode);
            ApplySettingEffects(new[] { Settings.CompositeBrowserMode });
        }

        private void ApplyCompositeBrowserModeSelectionFromSettings()
        {
            CompositeBrowserMode mode = CompositeBrowserModes.Current;
            foreach (ToolStripItem item in compositeBrowserModeToolStripMenuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.Tag is CompositeBrowserMode itemMode)
                    menuItem.Checked = itemMode == mode;
            }
        }

        /* Options > Composite Display > Composite Preview Scale: how big the previews are drawn, as a percentage
           of their normal size, in the browser's flat list and in the trees alike. */
        private void previewScaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!((sender as ToolStripMenuItem)?.Tag is int scale))
                return;

            SettingsManager.SetInteger(Settings.CompositePreviewScale, scale);
            ApplySettingEffects(new[] { Settings.CompositePreviewScale });
        }

        private void ApplyCompositePreviewScaleSelectionFromSettings()
        {
            int scale = CompositePreviewImages.Scale;
            foreach (ToolStripItem item in compositePreviewScaleToolStripMenuItem.DropDownItems)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.Tag is int itemScale)
                    menuItem.Checked = itemScale == scale;
            }
        }

        private void showCompositePreviewsInTreeViewsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.CompositePreviewsInTrees);
        }

        private void keepFunctionUsesWindowOpenToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.KeepUsesWindowOpen);
        }

        SetNumericStep numericStepConfig = null;
        private void setNumericStepToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (numericStepConfig != null)
            {
                numericStepConfig.Close();
            }
            numericStepConfig = new SetNumericStep();
            numericStepConfig.Show();
        }

        private void populateAllNodePinsWhenCreatedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.PopulateAllPinsOnCreateNode);
        }

        private void focusCanvasOnNewNodeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.FocusCanvasOnNewNode);
        }

        private void showNodeIconsWhenZoomedOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.NodeIconsWhenZoomedOut);
        }

        private void darkModeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //The docked panels are closed and made again in the new theme below (RebuildDockChromeForTheme), so the switch
            //itself leaves them alone: theming them first, only to close them, was the bulk of what it cost - every text box
            //and number box in them is made again to take its new border. Any of them still open after goes through it then.
            List<Control> remade = PanelsRemadeForTheme();

            //ThemeManager writes the setting itself, so this goes through it rather than ToggleBoolSetting
            Theming.ThemeManager.SetDark(!Theming.ThemeManager.IsDark, remade);
            ApplySettingEffects(new[] { Settings.DarkMode });

            //DockPanelSuite builds its panes from the theme, so the docking chrome can only change while
            //nothing is docked. Rather than making that the user's problem, rebuild the panels in place -
            //the level, the open composite and the 3D viewer all carry across.
            if (!Theming.ThemeManager.DockChromeNeedsRestart)
            {
                ThemePanelsKept(remade);
                return;
            }

            Cursor previous = Cursor;
            Cursor = Cursors.WaitCursor;
            bool rebuilt = false;
            try
            {
                rebuilt = RebuildDockChromeForTheme();
            }
            finally
            {
                Cursor = previous;
                ThemePanelsKept(remade);
            }

            if (rebuilt)
                return;

            //Only if the rebuild couldn't be done does a restart come into it
            DialogResult result = MessageBox.Show(
                "Dark mode has been applied.\n\nThe docked panel tabs and borders will finish switching when OpenCAGE restarts.\n\nRestart now?",
                "Dark Mode",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
                RestartApplication();
        }

        /* The docked panels a theme switch closes and makes again (RebuildDockChromeForTheme) while a level is open; none
           otherwise. The level viewer's panel is kept while the viewer runs. */
        private List<Control> PanelsRemadeForTheme()
        {
            List<Control> panels = new List<Control>();
            if (_compositeBrowser == null)
                return panels;

            Control[] docked = { _compositeBrowser, _compositeDisplay, _entityInspector, _entityList, _entityBrowser, _entitySearch, _renderFiltersPanel,
                _levelViewerPanel?.IsRunning == true ? null : _levelViewerPanel };
            foreach (Control panel in docked)
                if (panel != null && !panel.IsDisposed)
                    panels.Add(panel);
            return panels;
        }

        /* Those of them still open - the rebuild couldn't be done, or stopped part way - take the theme now */
        private static void ThemePanelsKept(List<Control> panels)
        {
            foreach (Control panel in panels)
                if (!panel.IsDisposed)
                    Theming.ThemeManager.ApplyCurrent(panel);
        }

        /* Application.Restart starts the new copy whether or not the exit went through - it drops the
           refusal that Application.Exit(CancelEventArgs) reports - so a Cancel at the save prompt would
           leave this OpenCAGE running, level and all, with a second one beside it. Ask first, and start
           the copy only once every window has agreed to close. The arguments go over as they came. */
        private static void RestartApplication()
        {
            CancelEventArgs exit = new CancelEventArgs();
            Application.Exit(exit);
            if (exit.Cancel)
                return;

            string arguments = string.Join(" ", Environment.GetCommandLineArgs().Skip(1).Select(Program.QuoteArgument));
            //Saves wait a moment (SettingsManager.Save): the new instance reads the file as it starts
            SettingsManager.Flush();
            Process.Start(Application.ExecutablePath, arguments);
        }



        private void resetUILayoutsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Normal;
            Width = _defaultWidth;
            Height = _defaultHeight;

            bool preserveLevelViewer = _levelViewerPanel?.IsRunning == true;

            SettingsManager.SetFloat(Settings.DockSplitterLeft, DefaultSideDockPortion);
            SettingsManager.SetFloat(Settings.DockSplitterRight, DefaultEntityInspectorPortion);
            SettingsManager.SetFloat(Settings.DockSplitterBottom, _defaultSplitterDistance);
            SettingsManager.SetFloat(Settings.DockSplitterLevelViewer, 0.35f);
            SettingsManager.SetInteger(Settings.CompositeBrowserSplitter, 0);

            Composite loadedComposite = _compositeDisplay?.Populated == true ? _compositeDisplay.Composite : null;
            //The display is closed and made again, so where the user stands in it goes across too (see RebuildDockChromeForTheme)
            CompositePath.Snapshot navigation = _compositeDisplay?.CaptureNavigationPath();
            List<Entity> selected = _compositeDisplay?.CaptureSelection();
            LevelContent loadedContent = _compositeBrowser?.Content;
            bool levelDataLoaded = loadedContent?.IsLevelDataLoaded == true;

            if (_compositeBrowser != null)
            {
                try
                {
                    _compositeBrowser.Hide();
                    CloseDockPanelContents(preserveLevelViewer);
                    EnsureDockPanelsCreated();
                    ApplyDefaultDockLayout(resetInnerDock: !preserveLevelViewer);
                    UpdateCompositeBrowserDockState();

                    if (levelDataLoaded)
                    {
                        _entityBrowser.InitializeFromLevel();
                        _entityList.UpdateTitle();
                        _entitySearch.InitializeFromLevel();
                        _renderFiltersPanel.RefreshFilters();
                    }

                    if (loadedComposite != null)
                    {
                        ReopenAfterRebuild(loadedComposite, navigation, selected);
                        _entityList.FocusPanel();
                    }
                    else if (levelDataLoaded)
                    {
                        _compositeBrowser.LoadInitialComposite();
                        _compositeBrowser.FocusPanel();
                    }

                    if (preserveLevelViewer)
                    {
                        _compositeDisplay.RepositionLevelViewerForLayoutReset();
                        BeginInvoke(new Action(() =>
                        {
                            _levelViewerPanel?.RefreshEmbeddedBounds();
                            _levelViewerPanel?.RestoreInputFocus();
                        }));
                    }
                }
                catch (Exception ex)
                {
                    Debug.Log("UI Layout", "Reset UI layouts failed: " + ex);
                    MessageBox.Show(
                        "Reset UI layouts encountered an error.\n" + ex.Message,
                        "Reset UI Layouts",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            else
            {
                dockPanel.DockLeftPortion = DefaultSideDockPortion;
                dockPanel.DockRightPortion = DefaultEntityInspectorPortion;
                dockPanel.DockBottomPortion = _defaultSplitterDistance;
            }

            _compositeBrowser?.ResetSplitter();
        }

        /// <summary>
        /// Rebuild the docked panels so the docking chrome can change theme without restarting.
        ///
        /// DockPanelSuite builds every pane, caption and splitter from the theme's factories, so it
        /// refuses to swap a theme while anything is docked. Everything docked here can be closed and
        /// recreated in place, though - which is what Reset UI Layouts already does - so the only real
        /// obstacle is the composite browser, which owns the loaded level. It hands the level over to
        /// its replacement rather than being reloaded, so nothing is read off disk and the level, the
        /// open composite and the 3D viewer all survive.
        /// </summary>
        /// <returns>False if the panels couldn't be rebuilt, in which case a restart is still needed.</returns>
        public bool RebuildDockChromeForTheme()
        {
            //Docked logs leave the panel while it is rebuilt, and dock again in the new theme after
            DockableLog.ReleaseDocked();
            try
            {
                return RebuildDockedPanelsForTheme();
            }
            finally
            {
                DockableLog.RedockReleased();
            }
        }

        private bool RebuildDockedPanelsForTheme()
        {
            if (_compositeBrowser == null)
            {
                //Nothing is docked yet, so the theme applies directly
                return Theming.ThemeManager.ApplyToDockPanel(dockPanel);
            }

            //A value still being typed into the parameter grid lives in the editing control, not in the
            //parameter, until the control loses focus. Clicking the menu does that already, but this
            //makes it certain before anything is torn down.
            try
            {
                Validate();
            }
            catch
            {
            }

            bool preserveLevelViewer = _levelViewerPanel?.IsRunning == true;
            Composite loadedComposite = _compositeDisplay?.Populated == true ? _compositeDisplay.Composite : null;
            //Reopening the composite puts the user back where they were standing, but not how they got
            //there: the display resets its path whenever a composite is opened, so without carrying the
            //breadcrumb over a theme switch strands them at the bottom of the hierarchy they drilled.
            //What they had selected goes across with it.
            CompositePath.Snapshot navigation = _compositeDisplay?.CaptureNavigationPath();
            List<Entity> selected = _compositeDisplay?.CaptureSelection();
            LevelContent content = _compositeBrowser.Content;
            bool levelDataLoaded = content?.IsLevelDataLoaded == true;
            //Reopening the composite brings the entity list's tab forward in the pane it shares with the browser: the
            //browser's tab is put back after if it was the one showing
            bool browserTabShown = _compositeBrowser.Pane != null && _compositeBrowser.Pane.ActiveContent == _compositeBrowser;

            try
            {
                //The browser keeps the level alive across the rebuild
                LevelContent retained = _compositeBrowser.DetachContent();

                CloseDockPanelContents(preserveLevelViewer);
                ForceCloseDockContent(ref _compositeBrowser, null);

                //Only now, with the panel genuinely empty, will the theme take
                if (!Theming.ThemeManager.ApplyToDockPanel(dockPanel))
                {
                    _compositeBrowser = new CompositeBrowser(retained);
                    RestoreDockLayoutAfterRebuild(loadedComposite, navigation, selected, levelDataLoaded, preserveLevelViewer);
                    if (browserTabShown) ShowCompositeBrowserTab();
                    return false;
                }

                _compositeBrowser = new CompositeBrowser(retained);
                RestoreDockLayoutAfterRebuild(loadedComposite, navigation, selected, levelDataLoaded, preserveLevelViewer);
                if (browserTabShown) ShowCompositeBrowserTab();

                //The inner panel inside the composite display is new, and picked the theme up when it
                //was built; this settles whether anything is still outstanding
                Theming.ThemeManager.RecheckDockChrome();
                return true;
            }
            catch (Exception ex)
            {
                Debug.Log("Theme", "Rebuilding the dock layout for a theme change failed: " + ex);
                return false;
            }
        }

        /* Bring the composite browser's tab forward in its pane, without failing a theme switch if the pane can't show it */
        private void ShowCompositeBrowserTab()
        {
            try
            {
                DockPane pane = _compositeBrowser?.Pane;
                if (pane != null && pane.DisplayingContents.Contains(_compositeBrowser))
                    pane.ActiveContent = _compositeBrowser;
            }
            catch (InvalidOperationException) { }
        }

        private void RestoreDockLayoutAfterRebuild(Composite loadedComposite, CompositePath.Snapshot navigation, List<Entity> selected, bool levelDataLoaded, bool preserveLevelViewer)
        {
            EnsureDockPanelsCreated();
            ApplyDefaultDockLayout(resetInnerDock: !preserveLevelViewer);
            UpdateCompositeBrowserDockState();

            if (levelDataLoaded)
            {
                _entityBrowser.InitializeFromLevel();
                _entityList.UpdateTitle();
                _entitySearch.InitializeFromLevel();
                _renderFiltersPanel.RefreshFilters();
            }

            if (loadedComposite != null)
            {
                ReopenAfterRebuild(loadedComposite, navigation, selected);
                _entityList.FocusPanel();
            }
            else if (levelDataLoaded)
            {
                _compositeBrowser.LoadInitialComposite();
                _compositeBrowser.FocusPanel();
            }

            if (preserveLevelViewer)
            {
                _compositeDisplay.RepositionLevelViewerForLayoutReset();
                BeginInvoke(new Action(() =>
                {
                    _levelViewerPanel?.RefreshEmbeddedBounds();
                    _levelViewerPanel?.RestoreInputFocus();
                }));
            }

            _compositeBrowser?.ResetSplitter();
        }

        /* Open the composite a rebuild of the panels closed, where the user stood in it. The path goes in with it rather
           than after: put back afterwards, the editor had its breadcrumb again, but the viewer - which kept its scene
           across the rebuild - had already been told of the composite alone and built that as its whole scene. The level
           is handed across, so the path and the selection are still the objects they were. */
        private void ReopenAfterRebuild(Composite composite, CompositePath.Snapshot navigation, List<Entity> selected)
        {
            LoadComposite(composite, false, navigation)?.RestoreSelection(selected);
        }

        private void UpdateCompositeBrowserDockState()
        {
            if (_compositeBrowser == null)
            {
                Singleton.Editor.DockPanel.ActiveAutoHideContent = null;
                return;
            }
            _compositeBrowser.UpdateDockState();
        }

        private void helpBtn_Click(object sender, EventArgs e)
        {
            Steam.UnlockAchievement(Steam.Achievements.DOCUMENTATION_CHECKED);
            Process.Start("https://opencage.co.uk/docs/");
        }


        private void openGameOnSaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.LaunchGameWhenSaved);
        }

        private void showGamePlatformToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.ShowGamePlatform);
        }

        private void CopyFilesRecursively(string sourcePath, string targetPath)
        {
            foreach (string dirPath in Directory.GetDirectories(sourcePath, "*", SearchOption.AllDirectories))
            {
                Directory.CreateDirectory(dirPath.Replace(sourcePath, targetPath));
            }
            foreach (string newPath in Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories))
            {
                File.Copy(newPath, newPath.Replace(sourcePath, targetPath), true);
            }
        }

        EditModel _modelEditor = null;
        private void modelsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_modelEditor != null)
            {
                _modelEditor.FormClosed -= _modelEditor_FormClosed;
                _modelEditor.Close();
            }

            _modelEditor = new EditModel(null, false);
            _modelEditor.Show();
            _modelEditor.FormClosed += _modelEditor_FormClosed;
        }
        private void _modelEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _modelEditor = null;
        }

        EditMaterial _materialEditor = null;
        private void materialsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_materialEditor != null)
            {
                _materialEditor.FormClosed -= _materialEditor_FormClosed;
                _materialEditor.Close();
            }

            _materialEditor = new EditMaterial(null, false);
            _materialEditor.Show();
            _materialEditor.FormClosed += _materialEditor_FormClosed;
        }
        private void _materialEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _materialEditor = null;
        }

        EditMaterialMapping _materialMappingEditor = null;
        private void materialMappingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_materialMappingEditor != null)
            {
                _materialMappingEditor.FormClosed -= _materialMappingEditor_FormClosed;
                _materialMappingEditor.Close();
            }

            _materialMappingEditor = new EditMaterialMapping(null, false);
            _materialMappingEditor.Show();
            _materialMappingEditor.FormClosed += _materialMappingEditor_FormClosed;
        }
        private void _materialMappingEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _materialMappingEditor = null;
        }

        EditTexture _textureEditor = null;
        private void texturesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_textureEditor != null)
            {
                _textureEditor.FormClosed -= _textureEditor_FormClosed;
                _textureEditor.Close();
            }

            _textureEditor = new EditTexture(null, false);
            _textureEditor.Show();
            _textureEditor.FormClosed += _textureEditor_FormClosed;
        }
        private void _textureEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _textureEditor = null;
        }

        GalaxyEditor _galaxyEditor = null;
        private void galaxyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_galaxyEditor != null)
            {
                _galaxyEditor.FormClosed -= _galaxyEditor_FormClosed;
                _galaxyEditor.Close();
            }

            _galaxyEditor = new GalaxyEditor();
            _galaxyEditor.Show();
            _galaxyEditor.FormClosed += _galaxyEditor_FormClosed;
        }
        private void _galaxyEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _galaxyEditor = null;
        }

        /* The sound events window that the inspector opens for a SOUND_EVENT parameter, opened to browse:
           preview, soundbanks and Replace are all there, with no parameter to write back to */
        SelectEnumString _soundEditor = null;
        private void soundEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_soundEditor != null)
            {
                _soundEditor.FormClosed -= _soundEditor_FormClosed;
                _soundEditor.Close();
                _soundEditor = null;
            }
            _soundEditor = new SelectEnumString(EnumStringType.SOUND_EVENT, "Sound Editor");
            _soundEditor.Show();
            _soundEditor.FormClosed += _soundEditor_FormClosed;
        }
        private void _soundEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _soundEditor = null;
        }

        /* The collision proxy and physics system pickers that a COLLISION_MAPPING / DYNAMIC_PHYSICS_SYSTEM resource
           opens, opened as editors: browse, preview and import, with no resource to hand a selection back to */
        EditCollisionProxy _collisionEditor = null;
        private void collisionEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_collisionEditor != null)
            {
                _collisionEditor.FormClosed -= _collisionEditor_FormClosed;
                _collisionEditor.Close();
            }

            _collisionEditor = new EditCollisionProxy(null, false);
            _collisionEditor.Show();
            _collisionEditor.FormClosed += _collisionEditor_FormClosed;
        }
        private void _collisionEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _collisionEditor = null;
        }

        EditPhysicsSystem _physicsSystemEditor = null;
        private void physicsSystemEditorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_physicsSystemEditor != null)
            {
                _physicsSystemEditor.FormClosed -= _physicsSystemEditor_FormClosed;
                _physicsSystemEditor.Close();
            }

            _physicsSystemEditor = new EditPhysicsSystem(null, false);
            _physicsSystemEditor.Show();
            _physicsSystemEditor.FormClosed += _physicsSystemEditor_FormClosed;
        }
        private void _physicsSystemEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _physicsSystemEditor = null;
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            modelsToolStripMenuItem.Enabled = _compositeBrowser?.Content?.Level != null;
            materialsToolStripMenuItem.Enabled = _compositeBrowser?.Content?.Level != null;
            materialMappingsToolStripMenuItem.Enabled = _compositeBrowser?.Content?.Level != null;
            texturesToolStripMenuItem.Enabled = _compositeBrowser?.Content?.Level != null;
            galaxyToolStripMenuItem.Enabled = _compositeBrowser?.Content?.Level != null;
            soundEditorToolStripMenuItem.Enabled = _compositeBrowser?.Content?.Level != null;
            collisionEditorToolStripMenuItem.Enabled = _compositeBrowser?.Content?.Level != null;
            physicsSystemEditorToolStripMenuItem.Enabled = _compositeBrowser?.Content?.Level != null;
        }

        private void charactersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            assetSetsToolStripMenuItem.Enabled = _compositeBrowser?.Content?.Level != null;
        }



        private void showConfirmationWhenDeletingNodeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.AskBeforeDeletingNode);
        }

        private void deleteEntityWithLastNodeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToggleBoolSetting(Settings.DeleteEntityWithLastNode);
        }

        private void SaveBuildOptionsDropDownOpening(object sender, EventArgs e)
        {
            //NOTE: We don't actually allow this to be changed (even though it could be done) because it's not much use, for now at least. Maybe some sort of conversion between compressed and uncompressed levels in future.
            writeCompressedToolStripMenuItem.Checked = _compositeBrowser?.Content?.Level?.Commands != null && _compositeBrowser.Content.Level.Commands.Compressed;
            writeCompressedToolStripMenuItem.Enabled = false;
        }

        ControlsWindow _controlsWindow = null;
        private void controlsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_controlsWindow != null)
            {
                _controlsWindow.FormClosed -= _controlsWindow_FormClosed;
                _controlsWindow.Close();
            }

            _controlsWindow = new ControlsWindow();
            _controlsWindow.Show();
            _controlsWindow.FormClosed += _controlsWindow_FormClosed;
        }
        private void _controlsWindow_FormClosed(object sender, FormClosedEventArgs e)
        {
            _controlsWindow = null;
        }

        private Popups.SnapIncrements _snapIncrementsWindow;
        private void snapIncrementsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Let the Viewport dropdown close so the dialog is not left floating over it
            viewportOptionsToolStripMenuItem.DropDown.Close();

            if (_snapIncrementsWindow != null && !_snapIncrementsWindow.IsDisposed)
            {
                _snapIncrementsWindow.Activate();
                return;
            }

            _snapIncrementsWindow = new Popups.SnapIncrements();
            _snapIncrementsWindow.FormClosed += (s, ev) => _snapIncrementsWindow = null;
            _snapIncrementsWindow.Show();
        }

        LaunchGame _launchGamePopup = null;
        private void launchGameBtn_Click(object sender, EventArgs e)
        {
            if (_launchGamePopup != null)
            {
                _launchGamePopup.FormClosed -= _launchGamePopup_FormClosed;
                _launchGamePopup.Close();
            }

            _launchGamePopup = new LaunchGame();
            _launchGamePopup.Show();
            _launchGamePopup.FormClosed += _launchGamePopup_FormClosed;
        }
        private void _launchGamePopup_FormClosed(object sender, FormClosedEventArgs e)
        {
            _launchGamePopup = null;
        }

        EditPAK2 _editUiPak = null;
        private void uIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_editUiPak != null)
            {
                _editUiPak.FormClosed -= _editUiPak_FormClosed;
                _editUiPak.Close();
            }

            _editUiPak = new EditPAK2();
            _editUiPak.Show();
            _editUiPak.LoadPAK2("UI.PAK", "UI");
            _editUiPak.FormClosed += _editUiPak_FormClosed;
        }
        private void _editUiPak_FormClosed(object sender, FormClosedEventArgs e)
        {
            _editUiPak = null;
        }

        BespokeShaderEditor _bespokeShaders = null;
        private void bespokeShadersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Brought forward if it's open: it may hold HLSL being edited
            if (_bespokeShaders != null && !_bespokeShaders.IsDisposed)
            {
                if (_bespokeShaders.WindowState == FormWindowState.Minimized)
                    _bespokeShaders.WindowState = FormWindowState.Normal;
                _bespokeShaders.Activate();
                return;
            }
            _bespokeShaders = new BespokeShaderEditor();
            _bespokeShaders.FormClosed += (s, args) => _bespokeShaders = null;
            _bespokeShaders.Show();
        }

        EditAnimations _editAnimations = null;
        private void animationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_editAnimations != null)
            {
                _editAnimations.FormClosed -= _editAnimations_FormClosed ;
                _editAnimations.Close();
            }

            _editAnimations = new EditAnimations();
            _editAnimations.Show();
            _editAnimations.FormClosed += _editAnimations_FormClosed;
        }
        private void _editAnimations_FormClosed(object sender, FormClosedEventArgs e)
        {
            _editAnimations = null;
        }

        EditBlendSets _editBlendSets = null;
        private void blendSetsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_editBlendSets != null && !_editBlendSets.IsDisposed)
            {
                _editBlendSets.BringToFront();
                return;
            }

            _editBlendSets = new EditBlendSets();
            _editBlendSets.Show();
            _editBlendSets.FormClosed += (s, args) => _editBlendSets = null;
        }

        /* The packaged editor sits beside the exe. Named in full: a path relative to the working
           directory, with a forward slash, was one ShellExecute never found (crash 394 on every
           install since the paths moved), and the working directory is not the exe's on every launch. */
        private static string BehaviourTreeEditorPath => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "legendplugin", "BehaviourTreeEditor.exe");

        Process _behaviourEditor = null;
        private void behaviourTreesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            KillBehaviourTreeEditor();

            string editorExe = BehaviourTreeEditorPath;
            if (!File.Exists(editorExe))
            {
                MessageBox.Show("The Behaviour Tree Editor was not found at:\n" + editorExe + "\n\nVerify OpenCAGE's files in Steam to restore it.", "Behaviour Tree Editor missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _behaviourEditor = Process.Start(new ProcessStartInfo
                {
                    FileName = editorExe,
                    Arguments = "-pathToAI=" + Program.QuoteArgument(Singleton.PathToAI) + (Theming.ThemeManager.IsDark ? " -darkMode=true" : ""),
                    WorkingDirectory = Path.GetDirectoryName(editorExe),
                });
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                //Blocked or quarantined rather than missing - say so instead of going down with it
                MessageBox.Show("Failed to start the Behaviour Tree Editor.\n" + ex.Message, "Behaviour Tree Editor error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Steam.UnlockAchievement(Steam.Achievements.BEHAVIOUR_TREE_TOOL_LAUNCHED);
        }

        private void KillBehaviourTreeEditor()
        {
            if (_behaviourEditor != null)
            {
                try
                {
                    _behaviourEditor?.Kill();
                    _behaviourEditor?.Close();
                }
                catch { }
            }
        }

        AnimTreeEditor animTreeEditor = null;
        private void animationTreesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (animTreeEditor != null)
            {
                animTreeEditor.FormClosed -= animTreeEditor_FormClosed;
                animTreeEditor.Close();

                //Kept open (its unsaved changes' prompt was cancelled): brought forward rather than a second editor opened beside it
                if (!animTreeEditor.IsDisposed) { animTreeEditor.FormClosed += animTreeEditor_FormClosed; animTreeEditor.Activate(); return; }
            }

            animTreeEditor = new AnimTreeEditor();
            animTreeEditor.Show();
            animTreeEditor.FormClosed += animTreeEditor_FormClosed;
        }
        private void animTreeEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            animTreeEditor = null;
        }

        /// <summary>The Animation Tree Editor, opened if it is closed (an AI assistant showing a tree there), else brought forward.</summary>
        internal AnimTreeEditor ShowAnimTreeEditor()
        {
            if (animTreeEditor == null || animTreeEditor.IsDisposed)
            {
                animTreeEditor = new AnimTreeEditor();
                animTreeEditor.Show();
                animTreeEditor.FormClosed += animTreeEditor_FormClosed;
            }
            else
            {
                if (animTreeEditor.WindowState == FormWindowState.Minimized)
                    animTreeEditor.WindowState = FormWindowState.Normal;
                animTreeEditor.Activate();
            }
            return animTreeEditor;
        }

        LevelBackupManager _levelBackups = null;
        private void manageBackupsBtn_Click(object sender, EventArgs e)
        {
            if (_levelBackups != null)
            {
                _levelBackups.FormClosed -= _levelBackups_FormClosed;
                _levelBackups.Close();
            }

            _levelBackups = new LevelBackupManager();
            _levelBackups.Show();
            _levelBackups.FormClosed += _levelBackups_FormClosed;
        }
        private void _levelBackups_FormClosed(object sender, FormClosedEventArgs e)
        {
            _levelBackups = null;
        }

        #region Config Editors
        HackingEditor _hackToolEditor = null;
        private void hackToolDifficultiesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_hackToolEditor != null)
            {
                _hackToolEditor.FormClosed -= _hackToolEditor_FormClosed;
                _hackToolEditor.Close();
            }

            _hackToolEditor = new HackingEditor();
            _hackToolEditor.Show();
            _hackToolEditor.FormClosed += _hackToolEditor_FormClosed;
        }
        private void _hackToolEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _hackToolEditor = null;
        }

        LoadMovieEditor _loadMovieEditor = null;
        private void loadscreenMoviesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_loadMovieEditor != null)
            {
                _loadMovieEditor.FormClosed -= _loadMovieEditor_FormClosed;
                _loadMovieEditor.Close();
            }

            _loadMovieEditor = new LoadMovieEditor();
            _loadMovieEditor.Show();
            _loadMovieEditor.FormClosed += _loadMovieEditor_FormClosed;
        }
        private void _loadMovieEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _loadMovieEditor = null;
        }

        BlueprintEditor _blueprintEditor = null;
        private void blueprintRecipesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_blueprintEditor != null)
            {
                _blueprintEditor.FormClosed -= _blueprintEditor_FormClosed;
                _blueprintEditor.Close();
            }

            _blueprintEditor = new BlueprintEditor();
            _blueprintEditor.Show();
            _blueprintEditor.FormClosed += _blueprintEditor_FormClosed;
        }
        private void _blueprintEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _blueprintEditor = null;
        }

        AmmoEditor _ammoEditor = null;
        private void ammoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_ammoEditor != null)
            {
                _ammoEditor.FormClosed -= _ammoEditor_FormClosed;
                _ammoEditor.Close();
            }

            _ammoEditor = new AmmoEditor();
            _ammoEditor.Show();
            _ammoEditor.FormClosed += _ammoEditor_FormClosed;
        }
        private void _ammoEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _ammoEditor = null;
        }

        RadiosityEditor _radiosityEditor = null;
        private void radiosityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_radiosityEditor != null)
            {
                _radiosityEditor.FormClosed -= _radiosityEditor_FormClosed;
                _radiosityEditor.Close();
            }

            _radiosityEditor = new RadiosityEditor();
            _radiosityEditor.Show();
            _radiosityEditor.FormClosed += _radiosityEditor_FormClosed;
        }
        private void _radiosityEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _radiosityEditor = null;
        }

        GraphicsEditor _graphicsEditor = null;
        private void graphicsSettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_graphicsEditor != null)
            {
                _graphicsEditor.FormClosed -= _graphicsEditor_FormClosed;
                _graphicsEditor.Close();
            }

            _graphicsEditor = new GraphicsEditor();
            _graphicsEditor.Show();
            _graphicsEditor.FormClosed += _graphicsEditor_FormClosed;
        }
        private void _graphicsEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _graphicsEditor = null;
        }

        GlobalConstantsEditor _globalConstEditor = null;
        private void globalConstantsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_globalConstEditor != null)
            {
                _globalConstEditor.FormClosed -= _globalConstEditor_FormClosed;
                _globalConstEditor.Close();
            }

            _globalConstEditor = new GlobalConstantsEditor();
            _globalConstEditor.Show();
            _globalConstEditor.FormClosed += _globalConstEditor_FormClosed;
        }
        private void _globalConstEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _globalConstEditor = null;
        }

        LocomotionEditor _locomotionEditor = null;
        private void locomotionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_locomotionEditor != null)
            {
                _locomotionEditor.FormClosed -= _locomotionEditor_FormClosed;
                _locomotionEditor.Close();
            }

            _locomotionEditor = new LocomotionEditor();
            _locomotionEditor.Show();
            _locomotionEditor.FormClosed += _locomotionEditor_FormClosed;
        }
        private void _locomotionEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _locomotionEditor = null;
        }

        AlienConfigEditor _alienConfigEditor = null;
        private void alienConfigsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_alienConfigEditor != null)
            {
                _alienConfigEditor.FormClosed -= _alienConfigEditor_FormClosed;
                _alienConfigEditor.Close();
            }

            _alienConfigEditor = new AlienConfigEditor();
            _alienConfigEditor.Show();
            _alienConfigEditor.FormClosed += _alienConfigEditor_FormClosed;
        }
        private void _alienConfigEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _alienConfigEditor = null;
        }

        ViewconeEditor _viewconeEditor = null;
        private void viewconesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_viewconeEditor != null)
            {
                _viewconeEditor.FormClosed -= _viewconeEditor_FormClosed;
                _viewconeEditor.Close();
            }

            _viewconeEditor = new ViewconeEditor();
            _viewconeEditor.Show();
            _viewconeEditor.FormClosed += _viewconeEditor_FormClosed;
        }
        private void _viewconeEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _viewconeEditor = null;
        }

        SenseEditor _senseEditor = null;
        private void sensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_senseEditor != null)
            {
                _senseEditor.FormClosed -= _senseEditor_FormClosed;
                _senseEditor.Close();
            }

            _senseEditor = new SenseEditor();
            _senseEditor.Show();
            _senseEditor.FormClosed += _senseEditor_FormClosed;
        }
        private void _senseEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _senseEditor = null;
        }

        AttributesEditor _attributesEditor = null;
        private void attributesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_attributesEditor != null)
            {
                _attributesEditor.FormClosed -= _attributesEditor_FormClosed;
                _attributesEditor.Close();
            }

            _attributesEditor = new AttributesEditor();
            _attributesEditor.Show();
            _attributesEditor.FormClosed += _attributesEditor_FormClosed;
        }
        private void _attributesEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _attributesEditor = null;
        }

        VoiceMappingEditor _voiceMapEditor = null;
        private void voiceMappingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_voiceMapEditor != null)
            {
                _voiceMapEditor.FormClosed -= _voiceMapEditor_FormClosed;
                _voiceMapEditor.Close();
            }

            _voiceMapEditor = new VoiceMappingEditor();
            _voiceMapEditor.Show();
            _voiceMapEditor.FormClosed += _voiceMapEditor_FormClosed;
        }
        private void _voiceMapEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _voiceMapEditor = null;
        }

        CharacterAssetEditor _charAssetEditor = null;
        private void assetSetsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_charAssetEditor != null)
            {
                _charAssetEditor.FormClosed -= _charAssetEditor_FormClosed;
                _charAssetEditor.Close();
            }

            _charAssetEditor = new CharacterAssetEditor();
            _charAssetEditor.Show();
            _charAssetEditor.FormClosed += _charAssetEditor_FormClosed;
        }
        private void _charAssetEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _charAssetEditor = null;
        }

        PhysicalMaterialEditor _physicalMatEditor = null;
        private void physicalMaterialsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_physicalMatEditor != null)
            {
                _physicalMatEditor.FormClosed -= _physicalMatEditor_FormClosed;
                _physicalMatEditor.Close();
            }

            _physicalMatEditor = new PhysicalMaterialEditor();
            _physicalMatEditor.Show();
            _physicalMatEditor.FormClosed += _physicalMatEditor_FormClosed;
        }
        private void _physicalMatEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _physicalMatEditor = null;
        }

        ScriptReadableVariableEditor _scriptVariableEditor = null;
        private void scriptReadableVariablesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_scriptVariableEditor != null)
            {
                _scriptVariableEditor.FormClosed -= _scriptVariableEditor_FormClosed;
                _scriptVariableEditor.Close();
            }

            _scriptVariableEditor = new ScriptReadableVariableEditor();
            _scriptVariableEditor.Show();
            _scriptVariableEditor.FormClosed += _scriptVariableEditor_FormClosed;
        }
        private void _scriptVariableEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _scriptVariableEditor = null;
        }

        PermanentSoundbankEditor _permaSoundbankEditor = null;
        private void permanentSoundbanksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_permaSoundbankEditor != null)
            {
                _permaSoundbankEditor.FormClosed -= _permaSoundbankEditor_FormClosed;
                _permaSoundbankEditor.Close();
            }

            _permaSoundbankEditor = new PermanentSoundbankEditor();
            _permaSoundbankEditor.Show();
            _permaSoundbankEditor.FormClosed += _permaSoundbankEditor_FormClosed;
        }
        private void _permaSoundbankEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _permaSoundbankEditor = null;
        }

        HairAndSkinShadingEditor _hairShadingEditor = null;
        private void hairShadingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_hairShadingEditor != null)
            {
                _hairShadingEditor.FormClosed -= _hairShadingEditor_FormClosed;
                _hairShadingEditor.Close();
            }

            _hairShadingEditor = new HairAndSkinShadingEditor();
            _hairShadingEditor.Show();
            _hairShadingEditor.FormClosed += _hairShadingEditor_FormClosed;
        }
        private void _hairShadingEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _hairShadingEditor = null;
        }

        InputsEditor _inputsEditor = null;
        private void inputsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_inputsEditor != null)
            {
                _inputsEditor.FormClosed -= _inputsEditor_FormClosed;
                _inputsEditor.Close();
            }

            _inputsEditor = new InputsEditor();
            _inputsEditor.Show();
            _inputsEditor.FormClosed += _inputsEditor_FormClosed;
        }
        private void _inputsEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _inputsEditor = null;
        }

        LocalisationEditor _localisationEditor = null;
        private void localisationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_localisationEditor != null)
            {
                _localisationEditor.FormClosed -= _localisationEditor_FormClosed;
                _localisationEditor.Close();
            }

            _localisationEditor = new LocalisationEditor();
            _localisationEditor.Show();
            _localisationEditor.FormClosed += _localisationEditor_FormClosed;
        }
        private void _localisationEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _localisationEditor = null;
        }

        LevelTextDBEditor _levelTextDBEditor = null;
        private void levelTextDBsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_levelTextDBEditor != null)
            {
                _levelTextDBEditor.FormClosed -= _levelTextDBEditor_FormClosed;
                _levelTextDBEditor.Close();
            }

            _levelTextDBEditor = new LevelTextDBEditor();
            _levelTextDBEditor.Show();
            _levelTextDBEditor.FormClosed += _levelTextDBEditor_FormClosed;
        }
        private void _levelTextDBEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _levelTextDBEditor = null;
        }

        FontConfigEditor _fontConfigEditor = null;
        private void fontConfigToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_fontConfigEditor != null)
            {
                _fontConfigEditor.FormClosed -= _fontConfigEditor_FormClosed;
                _fontConfigEditor.Close();
            }

            _fontConfigEditor = new FontConfigEditor();
            _fontConfigEditor.Show();
            _fontConfigEditor.FormClosed += _fontConfigEditor_FormClosed;
        }
        private void _fontConfigEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _fontConfigEditor = null;
        }

        InventoryItemEditor _inventoryItemEditor = null;
        private void inventoryItemsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_inventoryItemEditor != null)
            {
                _inventoryItemEditor.FormClosed -= _inventoryItemEditor_FormClosed;
                _inventoryItemEditor.Close();
            }

            _inventoryItemEditor = new InventoryItemEditor();
            _inventoryItemEditor.Show();
            _inventoryItemEditor.FormClosed += _inventoryItemEditor_FormClosed;
        }
        private void _inventoryItemEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _inventoryItemEditor = null;
        }

        DifficultyEditor _difficultyEditor = null;
        private void difficultyModifiersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_difficultyEditor != null)
            {
                _difficultyEditor.FormClosed -= _difficultyEditor_FormClosed;
                _difficultyEditor.Close();
            }

            _difficultyEditor = new DifficultyEditor();
            _difficultyEditor.Show();
            _difficultyEditor.FormClosed += _difficultyEditor_FormClosed;
        }
        private void _difficultyEditor_FormClosed(object sender, FormClosedEventArgs e)
        {
            _difficultyEditor = null;
        }
        #endregion

        private About _aboutWindow = null;
        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_aboutWindow != null)
            {
                _aboutWindow.FormClosed -= _aboutWindow_FormClosed;
                _aboutWindow.Close();
            }

            _aboutWindow = new About();
            _aboutWindow.Show();
            _aboutWindow.FormClosed += _aboutWindow_FormClosed;
        }
        private void _aboutWindow_FormClosed(object sender, FormClosedEventArgs e)
        {
            _aboutWindow = null;
        }

        private void documentationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Steam.UnlockAchievement(Steam.Achievements.DOCUMENTATION_CHECKED);
            Process.Start("https://opencage.co.uk/docs/");
        }

        private void changelogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("https://opencage.co.uk/docs/changelog");
        }

        private void logABugToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("https://github.com/MattFiler/OpenCAGE/issues/new");
        }

        //Made if no crash has written a log yet, so there is always a folder to open
        private void openLogsFolderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Directory.CreateDirectory(Program.LogsFolder);
            Process.Start("explorer.exe", "\"" + Program.LogsFolder + "\"");
        }

        /* Unsaved changes when the viewport is about to load the level from disk: save now and open it,
           or leave it closed until the next level load. True when it can open now. */
        private bool ConfirmSaveBeforeOpeningViewport()
        {
            if (_compositeBrowser?.Content?.Level == null)
                return true;

#if USE_DIRTY_TRACKER
            if (!DirtyTracker.IsDirty)
                return true;
#endif

            DialogResult result = MessageBox.Show(
                "\"" + _compositeBrowser.Content.Level.Name + "\" has unsaved changes.\n\n" +
                "The viewport loads the level from disk, so it can't show them until the level is saved. Save now?\n\n" +
                "Yes: save, then open the viewport.\nNo: keep the viewport closed until a level is next loaded.",
                "Save before opening the viewport?",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return false;

            SaveLevel(false, successMsg: false, allowLaunchGame: false);
#if USE_DIRTY_TRACKER
            if (DirtyTracker.IsDirty)
                return false; //the save was refused (a backup in progress): same as No
#endif
            return true;
        }

        /* A child instance outlives the primary that launched it often enough - closed first, or crashed -
           for the user to be left with no way to manage directories short of relaunching. Poll for the
           primary's lock, and take its menu over when it frees up. */
        private System.Windows.Forms.Timer _primaryInstanceTimer;
        private bool _shown;
        private void WatchForPrimaryInstanceHandover()
        {
            _primaryInstanceTimer = new System.Windows.Forms.Timer { Interval = 3000 };
            _primaryInstanceTimer.Tick += (sender, e) =>
            {
                if (!PrimaryInstanceLock.TryAcquire())
                    return;
                //Now the primary: handovers and the stash are this instance's to look after
                StartPackageHandoverServer();
                PackageFiles.OpenPending();

                _primaryInstanceTimer.Stop();
                manageGameDirectoriesToolStripMenuItem.Visible = true;
            };
            _primaryInstanceTimer.Start();
        }

        GameDirectoryManager _directoryManager = null;
        private void manageGameDirectoriesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_directoryManager != null)
            {
                _directoryManager.FormClosed -= manageGameDirectoriesToolStripMenuItem_Click;
                _directoryManager.Close();
            }

            _directoryManager = new GameDirectoryManager();
            _directoryManager.Show();
            _directoryManager.FormClosed += manageGameDirectoriesToolStripMenuItem_Click;
        }
        private void manageGameDirectoriesToolStripMenuItem_Click(object sender, FormClosedEventArgs e)
        {
            _directoryManager = null;
        }
    }
}
