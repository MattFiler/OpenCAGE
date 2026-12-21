namespace OpenCAGE
{
    partial class LaunchGame
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
        private void InitializeComponent()
        {
            this._titleBar = new OpenCAGE.Theming.OCTitleBar();
            this.levelListFrame = new OpenCAGE.Theming.OCInputFrame();
            this.debugMenuKeyFrame = new OpenCAGE.Theming.OCInputFrame();
            this.hotReloadKeyFrame = new OpenCAGE.Theming.OCInputFrame();
            this.capFpsRateFrame = new OpenCAGE.Theming.OCInputFrame();
            this.unlockMouseKeyFrame = new OpenCAGE.Theming.OCInputFrame();
            this.possessKeyFrame = new OpenCAGE.Theming.OCInputFrame();
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LaunchGame));
            this.OpenGame = new OpenCAGE.Theming.OCButton();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.loadToLevel = new OpenCAGE.Theming.OCCheckBox();
            this.levelList = new OpenCAGE.Theming.OCComboBox();
            this.enableDebugMenu = new OpenCAGE.Theming.OCCheckBox();
            this.debugMenuKey = new OpenCAGE.Theming.OCComboBox();
            this.dontWriteSaves = new OpenCAGE.Theming.OCCheckBox();
            this.enableDebugEntities = new OpenCAGE.Theming.OCCheckBox();
            this.enableHotReload = new OpenCAGE.Theming.OCCheckBox();
            this.hotReloadKey = new OpenCAGE.Theming.OCComboBox();
            this.enableLiveLink = new OpenCAGE.Theming.OCCheckBox();
            this.enableErrorLog = new OpenCAGE.Theming.OCCheckBox();
            this.renderConstantAmbient = new OpenCAGE.Theming.OCCheckBox();
            this.disableUI = new OpenCAGE.Theming.OCCheckBox();
            this.patchCurrentGen = new OpenCAGE.Theming.OCCheckBox();
            this.allowLargerAnimMemory = new OpenCAGE.Theming.OCCheckBox();
            this.enableCapFps = new OpenCAGE.Theming.OCCheckBox();
            this.capFpsRate = new OpenCAGE.Theming.OCComboBox();
            this.enableUnlockMouse = new OpenCAGE.Theming.OCCheckBox();
            this.unlockMouseKey = new OpenCAGE.Theming.OCComboBox();
            this.enablePossess = new OpenCAGE.Theming.OCCheckBox();
            this.possessKey = new OpenCAGE.Theming.OCComboBox();
            this.debugCheckpoints = new OpenCAGE.Theming.OCCheckBox();
            this.levelSelect = new OpenCAGE.Theming.OCCheckBox();
            this.quitToMenuOnDeath = new OpenCAGE.Theming.OCCheckBox();
            this.debugLoadingScreen = new OpenCAGE.Theming.OCCheckBox();
            this.debugToolsGroup = new System.Windows.Forms.GroupBox();
            this.gameOptionsGroup = new System.Windows.Forms.GroupBox();
            this.uiTweaksGroup = new System.Windows.Forms.GroupBox();
            this.debugToolsGroup.SuspendLayout();
            this.gameOptionsGroup.SuspendLayout();
            this.uiTweaksGroup.SuspendLayout();
            this.levelListFrame.SuspendLayout();
            this.debugMenuKeyFrame.SuspendLayout();
            this.hotReloadKeyFrame.SuspendLayout();
            this.capFpsRateFrame.SuspendLayout();
            this.unlockMouseKeyFrame.SuspendLayout();
            this.possessKeyFrame.SuspendLayout();
            this.SuspendLayout();
            //
            // OpenGame
            //
            this.OpenGame.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OpenGame.Location = new System.Drawing.Point(14, 468);
            this.OpenGame.Name = "OpenGame";
            this.OpenGame.Size = new System.Drawing.Size(440, 42);
            this.OpenGame.TabIndex = 5;
            this.OpenGame.Text = "Start Alien: Isolation";
            this.toolTip1.SetToolTip(this.OpenGame, "Start the game with the options above. It loads levels as they are saved on disk: unsaved changes are offere" +
        "d a save first. The Debug Menu, Possess characters, Debug entities, Hot reload, Live Link, Cap FPS and Unlock mo" +
        "use need an ASI loader in the game folder as d3d11.dll: another mod\'s d3d11.dll there (ReShade, Special K...) i" +
        "s moved to d3d11.dll.opencage_backup while any of them is on, and put back when the game is next started from he" +
        "re with them all off.");
            this.OpenGame.UseVisualStyleBackColor = true;
            this.OpenGame.Click += new System.EventHandler(this.LaunchGame_Click);
            //
            // loadToLevel
            //
            this.loadToLevel.AutoSize = true;
            this.loadToLevel.Location = new System.Drawing.Point(14, 54);
            this.loadToLevel.Name = "loadToLevel";
            this.loadToLevel.Size = new System.Drawing.Size(110, 17);
            this.loadToLevel.TabIndex = 0;
            this.loadToLevel.Text = "Load straight into";
            this.toolTip1.SetToolTip(this.loadToLevel, "Ticked: the game boots straight into the chosen level and skips the title screen. Unticked: the game starts a" +
        "t its main menu.");
            this.loadToLevel.UseVisualStyleBackColor = true;
            this.loadToLevel.CheckedChanged += new System.EventHandler(this.loadToLevel_CheckedChanged);
            //
            // levelList
            //
            this.levelList.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.levelList.Enabled = false;
            this.levelList.FormattingEnabled = true;
            this.levelList.Name = "levelList";
            this.toolTip1.SetToolTip(this.levelList, "The level the game boots straight into.");
            this.levelList.SelectedIndexChanged += new System.EventHandler(this.levelList_SelectedIndexChanged);
            //
            // enableDebugMenu
            //
            this.enableDebugMenu.AutoSize = true;
            this.enableDebugMenu.Enabled = false;
            this.enableDebugMenu.Location = new System.Drawing.Point(12, 26);
            this.enableDebugMenu.Name = "enableDebugMenu";
            this.enableDebugMenu.Size = new System.Drawing.Size(88, 17);
            this.enableDebugMenu.TabIndex = 0;
            this.enableDebugMenu.Text = "Debug Menu";
            this.toolTip1.SetToolTip(this.enableDebugMenu, "An in-game debug menu: press the chosen key to open it. See what each character senses, thinks and is doing (i" +
        "ts behaviour tree, view cones, path, suspicion), flip the behaviour trees\' debug switches, rendering switches and" +
        " more. Cinematic Tools are part of it now, under Cinematic (their free camera, camera tracks and visuals), and s" +
        "o is the UI memory overlay (Performance > Memory). It has debug checkpoints too (Game > Tools), and loads any le" +
        "vel (Game > Game flow).");
            this.enableDebugMenu.UseVisualStyleBackColor = true;
            this.enableDebugMenu.CheckedChanged += new System.EventHandler(this.enableDebugMenu_CheckedChanged);
            //
            // debugMenuKey
            //
            this.debugMenuKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.debugMenuKey.Enabled = false;
            this.debugMenuKey.FormattingEnabled = true;
            this.debugMenuKey.Name = "debugMenuKey";
            this.toolTip1.SetToolTip(this.debugMenuKey, "The key that opens and closes the in-game debug menu.");
            this.debugMenuKey.SelectedIndexChanged += new System.EventHandler(this.debugMenuKey_SelectedIndexChanged);
            //
            // dontWriteSaves
            //
            this.dontWriteSaves.AutoSize = true;
            this.dontWriteSaves.Enabled = false;
            this.dontWriteSaves.Location = new System.Drawing.Point(28, 55);
            this.dontWriteSaves.Name = "dontWriteSaves";
            this.dontWriteSaves.Size = new System.Drawing.Size(109, 17);
            this.dontWriteSaves.TabIndex = 2;
            this.dontWriteSaves.Text = "Don\'t write saves";
            this.toolTip1.SetToolTip(this.dontWriteSaves, "The game writes nothing to your saved games while it runs (its saves, progress and settings), so testing a lev" +
        "el never changes them. Part of the Debug Menu: tick Debug Menu to use it. The Debug Menu can switch it in-game to" +
        "o.");
            this.dontWriteSaves.UseVisualStyleBackColor = true;
            this.dontWriteSaves.CheckedChanged += new System.EventHandler(this.dontWriteSaves_CheckedChanged);
            //
            // enableDebugEntities
            //
            this.enableDebugEntities.AutoSize = true;
            this.enableDebugEntities.Enabled = false;
            this.enableDebugEntities.Location = new System.Drawing.Point(238, 26);
            this.enableDebugEntities.Name = "enableDebugEntities";
            this.enableDebugEntities.Size = new System.Drawing.Size(96, 17);
            this.enableDebugEntities.TabIndex = 5;
            this.enableDebugEntities.Text = "Debug entities";
            this.toolTip1.SetToolTip(this.enableDebugEntities, "Debug script entities work in game, with or without the Debug Menu: DebugText and DebugTextStacking draw thei" +
        "r text on screen, DebugEnvironmentMarker draws its text at a place in the world and DebugPositionMarker draws axes" +
        " there, DebugGraph plots its inputs, DebugObjectMarker names its object, and DebugCaptureScreenShot saves a scree" +
        "nshot. DebugMenuToggle sets Debug Menu switches (with the Debug Menu on).");
            this.enableDebugEntities.UseVisualStyleBackColor = true;
            this.enableDebugEntities.CheckedChanged += new System.EventHandler(this.enableDebugEntities_CheckedChanged);
            //
            // enableHotReload
            //
            this.enableHotReload.AutoSize = true;
            this.enableHotReload.Enabled = false;
            this.enableHotReload.Location = new System.Drawing.Point(12, 85);
            this.enableHotReload.Name = "enableHotReload";
            this.enableHotReload.Size = new System.Drawing.Size(75, 17);
            this.enableHotReload.TabIndex = 3;
            this.enableHotReload.Text = "Hot reload";
            this.toolTip1.SetToolTip(this.enableHotReload, "Press the chosen key in-game to reload the current level.");
            this.enableHotReload.UseVisualStyleBackColor = true;
            this.enableHotReload.CheckedChanged += new System.EventHandler(this.enableHotReload_CheckedChanged);
            //
            // hotReloadKey
            //
            this.hotReloadKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.hotReloadKey.Enabled = false;
            this.hotReloadKey.FormattingEnabled = true;
            this.hotReloadKey.Name = "hotReloadKey";
            this.toolTip1.SetToolTip(this.hotReloadKey, "The key that reloads the current level.");
            this.hotReloadKey.SelectedIndexChanged += new System.EventHandler(this.hotReloadKey_SelectedIndexChanged);
            //
            // enableLiveLink
            //
            this.enableLiveLink.AutoSize = true;
            this.enableLiveLink.Enabled = false;
            this.enableLiveLink.Location = new System.Drawing.Point(238, 55);
            this.enableLiveLink.Name = "enableLiveLink";
            this.enableLiveLink.Size = new System.Drawing.Size(68, 17);
            this.enableLiveLink.TabIndex = 6;
            this.enableLiveLink.Text = "Live Link";
            this.toolTip1.SetToolTip(this.enableLiveLink, "The game serves OpenCAGE\'s Live Link (on this PC only), and OpenCAGE connects to it by itself once the game i" +
        "s up (the Live Link button, beside Launch Game): script edits reach the running level without a reload, entity " +
        "methods can be triggered from the Entity Inspector or a method pin\'s right-click menu, and the viewport\'s camer" +
        "a and the game\'s can follow each other.");
            this.enableLiveLink.UseVisualStyleBackColor = true;
            this.enableLiveLink.CheckedChanged += new System.EventHandler(this.enableLiveLink_CheckedChanged);
            //
            // enableErrorLog
            //
            this.enableErrorLog.AutoSize = true;
            this.enableErrorLog.Enabled = false;
            this.enableErrorLog.Location = new System.Drawing.Point(254, 85);
            this.enableErrorLog.Name = "enableErrorLog";
            this.enableErrorLog.Size = new System.Drawing.Size(68, 17);
            this.enableErrorLog.TabIndex = 7;
            this.enableErrorLog.Text = "Error log";
            this.toolTip1.SetToolTip(this.enableErrorLog, "The Error Log opens as the game starts and lists the level\'s script errors as the game finds them (Live Link): " +
        "double-click one to go to its entity, and flowgraph nodes with errors show a warning sign. Needs Live Link.");
            this.enableErrorLog.UseVisualStyleBackColor = true;
            this.enableErrorLog.CheckedChanged += new System.EventHandler(this.enableErrorLog_CheckedChanged);
            //
            // renderConstantAmbient
            //
            this.renderConstantAmbient.AutoSize = true;
            this.renderConstantAmbient.Location = new System.Drawing.Point(238, 26);
            this.renderConstantAmbient.Name = "renderConstantAmbient";
            this.renderConstantAmbient.Size = new System.Drawing.Size(151, 17);
            this.renderConstantAmbient.TabIndex = 6;
            this.renderConstantAmbient.Text = "Constant ambient lighting";
            this.toolTip1.SetToolTip(this.renderConstantAmbient, "The game renders in \'constant ambient\' mode: every surface evenly lit (essentially full-bright).");
            this.renderConstantAmbient.UseVisualStyleBackColor = true;
            this.renderConstantAmbient.CheckedChanged += new System.EventHandler(this.renderConstantAmbient_CheckedChanged);
            //
            // disableUI
            //
            this.disableUI.AutoSize = true;
            this.disableUI.Location = new System.Drawing.Point(238, 58);
            this.disableUI.Name = "disableUI";
            this.disableUI.Size = new System.Drawing.Size(65, 17);
            this.disableUI.TabIndex = 7;
            this.disableUI.Text = "No HUD";
            this.toolTip1.SetToolTip(this.disableUI, "The game draws no HUD. This also hides UI popups, so some actions may become impossible.");
            this.disableUI.UseVisualStyleBackColor = true;
            this.disableUI.CheckedChanged += new System.EventHandler(this.disableUI_CheckedChanged);
            //
            // patchCurrentGen
            //
            this.patchCurrentGen.AutoSize = true;
            this.patchCurrentGen.Location = new System.Drawing.Point(238, 90);
            this.patchCurrentGen.Name = "patchCurrentGen";
            this.patchCurrentGen.Size = new System.Drawing.Size(140, 17);
            this.patchCurrentGen.TabIndex = 8;
            this.patchCurrentGen.Text = "Current-gen script fixes";
            this.toolTip1.SetToolTip(this.patchCurrentGen, "Patches out the current-gen script optimisations, so functionality they leave disabled in the PC build (such a" +
        "s additional dynamic lighting) runs. On by default: edited levels need it.");
            this.patchCurrentGen.UseVisualStyleBackColor = true;
            this.patchCurrentGen.CheckedChanged += new System.EventHandler(this.patchCurrentGen_CheckedChanged);
            //
            // allowLargerAnimMemory
            //
            this.allowLargerAnimMemory.AutoSize = true;
            this.allowLargerAnimMemory.Location = new System.Drawing.Point(238, 120);
            this.allowLargerAnimMemory.Name = "allowLargerAnimMemory";
            this.allowLargerAnimMemory.Size = new System.Drawing.Size(174, 17);
            this.allowLargerAnimMemory.TabIndex = 9;
            this.allowLargerAnimMemory.Text = "Allow larger animation memory";
            this.toolTip1.SetToolTip(this.allowLargerAnimMemory, "Doubles the game's animation memory (its 21.5 MB resident animation heap and the others beside it). A character whose animation set does not fit never spawns, so custom animation sets and new animation contexts need this. An AI.exe patch: every level, from the next start.");
            this.allowLargerAnimMemory.UseVisualStyleBackColor = true;
            this.allowLargerAnimMemory.CheckedChanged += new System.EventHandler(this.allowLargerAnimMemory_CheckedChanged);
            //
            // enableCapFps
            //
            this.enableCapFps.AutoSize = true;
            this.enableCapFps.Enabled = false;
            this.enableCapFps.Location = new System.Drawing.Point(12, 26);
            this.enableCapFps.Name = "enableCapFps";
            this.enableCapFps.Size = new System.Drawing.Size(69, 17);
            this.enableCapFps.TabIndex = 0;
            this.enableCapFps.Text = "Cap FPS";
            this.toolTip1.SetToolTip(this.enableCapFps, "The game runs at most the chosen frames a second. Above 360 it runs too fast (a near-empty level with V-Sync" +
        " off, say), so this keeps it at its proper speed.");
            this.enableCapFps.UseVisualStyleBackColor = true;
            this.enableCapFps.CheckedChanged += new System.EventHandler(this.enableCapFps_CheckedChanged);
            //
            // capFpsRate
            //
            this.capFpsRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.capFpsRate.Enabled = false;
            this.capFpsRate.FormattingEnabled = true;
            this.capFpsRate.Name = "capFpsRate";
            this.toolTip1.SetToolTip(this.capFpsRate, "The most frames a second the game runs at.");
            this.capFpsRate.SelectedIndexChanged += new System.EventHandler(this.capFpsRate_SelectedIndexChanged);
            //
            // enableUnlockMouse
            //
            this.enableUnlockMouse.AutoSize = true;
            this.enableUnlockMouse.Enabled = false;
            this.enableUnlockMouse.Location = new System.Drawing.Point(12, 58);
            this.enableUnlockMouse.Name = "enableUnlockMouse";
            this.enableUnlockMouse.Size = new System.Drawing.Size(95, 17);
            this.enableUnlockMouse.TabIndex = 2;
            this.enableUnlockMouse.Text = "Unlock mouse";
            this.toolTip1.SetToolTip(this.enableUnlockMouse, "The game leaves your mouse cursor free, so you can work in OpenCAGE beside it (handy with Live Link\'s came" +
        "ra sync). To look around in-game, click the game window and press the chosen key; press it again to free the" +
        " cursor.");
            this.enableUnlockMouse.UseVisualStyleBackColor = true;
            this.enableUnlockMouse.CheckedChanged += new System.EventHandler(this.enableUnlockMouse_CheckedChanged);
            //
            // unlockMouseKey
            //
            this.unlockMouseKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.unlockMouseKey.Enabled = false;
            this.unlockMouseKey.FormattingEnabled = true;
            this.unlockMouseKey.Name = "unlockMouseKey";
            this.toolTip1.SetToolTip(this.unlockMouseKey, "The key that gives the game the mouse to look around with, and frees the cursor again.");
            this.unlockMouseKey.SelectedIndexChanged += new System.EventHandler(this.unlockMouseKey_SelectedIndexChanged);
            //
            // enablePossess
            //
            this.enablePossess.AutoSize = true;
            this.enablePossess.Enabled = false;
            this.enablePossess.Location = new System.Drawing.Point(12, 90);
            this.enablePossess.Name = "enablePossess";
            this.enablePossess.Size = new System.Drawing.Size(122, 17);
            this.enablePossess.TabIndex = 4;
            this.enablePossess.Text = "Possess characters";
            this.toolTip1.SetToolTip(this.enablePossess, "Take control of a character (the alien, an android, a human) in-game: press the chosen key to open a menu of " +
        "the characters around you and pick one. W/A/S/D move it, Shift faster, Ctrl slower, C crouches, the mouse turns the camera behind it and the wheel zooms it.");
            this.enablePossess.UseVisualStyleBackColor = true;
            this.enablePossess.CheckedChanged += new System.EventHandler(this.enablePossess_CheckedChanged);
            //
            // possessKey
            //
            this.possessKey.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.possessKey.Enabled = false;
            this.possessKey.FormattingEnabled = true;
            this.possessKey.Name = "possessKey";
            this.toolTip1.SetToolTip(this.possessKey, "The key that opens and closes the in-game menu of characters to possess.");
            this.possessKey.SelectedIndexChanged += new System.EventHandler(this.possessKey_SelectedIndexChanged);
            //
            // debugCheckpoints
            //
            this.debugCheckpoints.AutoSize = true;
            this.debugCheckpoints.Location = new System.Drawing.Point(12, 22);
            this.debugCheckpoints.Name = "debugCheckpoints";
            this.debugCheckpoints.Size = new System.Drawing.Size(196, 17);
            this.debugCheckpoints.TabIndex = 0;
            this.debugCheckpoints.Text = "Debug Checkpoints (in Pause Menu)";
            this.toolTip1.SetToolTip(this.debugCheckpoints, "Adds the level\'s debug checkpoints to the pause menu: pick one to jump to it. The Debug Menu\'s Game > Tools ta" +
        "b has them too.");
            this.debugCheckpoints.UseVisualStyleBackColor = true;
            this.debugCheckpoints.CheckedChanged += new System.EventHandler(this.debugCheckpoints_CheckedChanged);
            //
            // levelSelect
            //
            this.levelSelect.AutoSize = true;
            this.levelSelect.Location = new System.Drawing.Point(238, 22);
            this.levelSelect.Name = "levelSelect";
            this.levelSelect.Size = new System.Drawing.Size(158, 17);
            this.levelSelect.TabIndex = 1;
            this.levelSelect.Text = "Level Select (in Main Menu)";
            this.toolTip1.SetToolTip(this.levelSelect, "Adds a level selection to the main menu: pick any level, your own included, to load it. The Debug Menu\'s Game" +
        " > Game flow tab can load levels too.");
            this.levelSelect.UseVisualStyleBackColor = true;
            this.levelSelect.CheckedChanged += new System.EventHandler(this.levelSelect_CheckedChanged);
            //
            // debugLoadingScreen
            //
            this.debugLoadingScreen.AutoSize = true;
            this.debugLoadingScreen.Location = new System.Drawing.Point(12, 48);
            this.debugLoadingScreen.Name = "debugLoadingScreen";
            this.debugLoadingScreen.Size = new System.Drawing.Size(119, 17);
            this.debugLoadingScreen.TabIndex = 2;
            this.debugLoadingScreen.Text = "Quicker Loadscreen";
            this.toolTip1.SetToolTip(this.debugLoadingScreen, "OpenCAGE\'s quicker loading screen, which shows the name of the level being loaded.");
            this.debugLoadingScreen.UseVisualStyleBackColor = true;
            this.debugLoadingScreen.CheckedChanged += new System.EventHandler(this.debugLoadingScreen_CheckedChanged);
            //
            // quitToMenuOnDeath
            //
            this.quitToMenuOnDeath.AutoSize = true;
            this.quitToMenuOnDeath.Location = new System.Drawing.Point(238, 48);
            this.quitToMenuOnDeath.Name = "quitToMenuOnDeath";
            this.quitToMenuOnDeath.Size = new System.Drawing.Size(160, 17);
            this.quitToMenuOnDeath.TabIndex = 3;
            this.quitToMenuOnDeath.Text = "Quit Option On Deathscreen";
            this.toolTip1.SetToolTip(this.quitToMenuOnDeath, "Adds a Quit To Menu option to the game-over screen, so a death can go back to the main menu.");
            this.quitToMenuOnDeath.UseVisualStyleBackColor = true;
            this.quitToMenuOnDeath.CheckedChanged += new System.EventHandler(this.quitToMenuOnDeath_CheckedChanged);
            //
            // debugToolsGroup
            //
            this.debugToolsGroup.Controls.Add(this.enableDebugMenu);
            // debugMenuKeyFrame
            this.debugMenuKeyFrame.Name = "debugMenuKeyFrame";
            this.debugMenuKeyFrame.Location = new System.Drawing.Point(122, 20);
            this.debugMenuKeyFrame.Size = new System.Drawing.Size(92, 28);
            this.debugMenuKeyFrame.TabIndex = 1;
            this.debugMenuKey.Size = new System.Drawing.Size(86, 21);
            this.debugMenuKeyFrame.Controls.Add(this.debugMenuKey);
            this.debugToolsGroup.Controls.Add(this.debugMenuKeyFrame);
            this.debugToolsGroup.Controls.Add(this.dontWriteSaves);
            this.debugToolsGroup.Controls.Add(this.enableDebugEntities);
            this.debugToolsGroup.Controls.Add(this.enableHotReload);
            // hotReloadKeyFrame
            this.hotReloadKeyFrame.Name = "hotReloadKeyFrame";
            this.hotReloadKeyFrame.Location = new System.Drawing.Point(122, 79);
            this.hotReloadKeyFrame.Size = new System.Drawing.Size(92, 28);
            this.hotReloadKeyFrame.TabIndex = 4;
            this.hotReloadKey.Size = new System.Drawing.Size(86, 21);
            this.hotReloadKeyFrame.Controls.Add(this.hotReloadKey);
            this.debugToolsGroup.Controls.Add(this.hotReloadKeyFrame);
            this.debugToolsGroup.Controls.Add(this.enableLiveLink);
            this.debugToolsGroup.Controls.Add(this.enableErrorLog);
            this.debugToolsGroup.Location = new System.Drawing.Point(14, 88);
            this.debugToolsGroup.Name = "debugToolsGroup";
            this.debugToolsGroup.Size = new System.Drawing.Size(440, 118);
            this.debugToolsGroup.TabIndex = 2;
            this.debugToolsGroup.TabStop = false;
            this.debugToolsGroup.Text = "Debug tools";
            //
            // gameOptionsGroup
            //
            this.gameOptionsGroup.Controls.Add(this.renderConstantAmbient);
            this.gameOptionsGroup.Controls.Add(this.disableUI);
            this.gameOptionsGroup.Controls.Add(this.patchCurrentGen);
            this.gameOptionsGroup.Controls.Add(this.allowLargerAnimMemory);
            this.gameOptionsGroup.Controls.Add(this.enableCapFps);
            // capFpsRateFrame
            this.capFpsRateFrame.Name = "capFpsRateFrame";
            this.capFpsRateFrame.Location = new System.Drawing.Point(138, 20);
            this.capFpsRateFrame.Size = new System.Drawing.Size(84, 28);
            this.capFpsRateFrame.TabIndex = 1;
            this.capFpsRate.Size = new System.Drawing.Size(78, 21);
            this.capFpsRateFrame.Controls.Add(this.capFpsRate);
            this.gameOptionsGroup.Controls.Add(this.capFpsRateFrame);
            this.gameOptionsGroup.Controls.Add(this.enableUnlockMouse);
            // unlockMouseKeyFrame
            this.unlockMouseKeyFrame.Name = "unlockMouseKeyFrame";
            this.unlockMouseKeyFrame.Location = new System.Drawing.Point(138, 52);
            this.unlockMouseKeyFrame.Size = new System.Drawing.Size(84, 28);
            this.unlockMouseKeyFrame.TabIndex = 3;
            this.unlockMouseKey.Size = new System.Drawing.Size(78, 21);
            this.unlockMouseKeyFrame.Controls.Add(this.unlockMouseKey);
            this.gameOptionsGroup.Controls.Add(this.unlockMouseKeyFrame);
            this.gameOptionsGroup.Controls.Add(this.enablePossess);
            // possessKeyFrame
            this.possessKeyFrame.Name = "possessKeyFrame";
            this.possessKeyFrame.Location = new System.Drawing.Point(138, 84);
            this.possessKeyFrame.Size = new System.Drawing.Size(84, 28);
            this.possessKeyFrame.TabIndex = 5;
            this.possessKey.Size = new System.Drawing.Size(78, 21);
            this.possessKeyFrame.Controls.Add(this.possessKey);
            this.gameOptionsGroup.Controls.Add(this.possessKeyFrame);
            this.gameOptionsGroup.Location = new System.Drawing.Point(14, 218);
            this.gameOptionsGroup.Name = "gameOptionsGroup";
            this.gameOptionsGroup.Size = new System.Drawing.Size(440, 148);
            this.gameOptionsGroup.TabIndex = 3;
            this.gameOptionsGroup.TabStop = false;
            this.gameOptionsGroup.Text = "Game options";
            //
            // uiTweaksGroup
            //
            this.uiTweaksGroup.Controls.Add(this.debugCheckpoints);
            this.uiTweaksGroup.Controls.Add(this.levelSelect);
            this.uiTweaksGroup.Controls.Add(this.debugLoadingScreen);
            this.uiTweaksGroup.Controls.Add(this.quitToMenuOnDeath);
            this.uiTweaksGroup.Location = new System.Drawing.Point(14, 378);
            this.uiTweaksGroup.Name = "uiTweaksGroup";
            this.uiTweaksGroup.Size = new System.Drawing.Size(440, 78);
            this.uiTweaksGroup.TabIndex = 4;
            this.uiTweaksGroup.TabStop = false;
            this.uiTweaksGroup.Text = "UI tweaks";
            //
            // LaunchGame
            //
            // 
            // _titleBar
            // 
            this._titleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this._titleBar.Name = "_titleBar";
            this._titleBar.Size = new System.Drawing.Size(468, 36);
            this._titleBar.TabStop = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(468, 524);
            this.Controls.Add(this.loadToLevel);
            // levelListFrame
            this.levelListFrame.Name = "levelListFrame";
            this.levelListFrame.Location = new System.Drawing.Point(130, 48);
            this.levelListFrame.Size = new System.Drawing.Size(324, 28);
            this.levelListFrame.TabIndex = 1;
            this.levelList.Size = new System.Drawing.Size(318, 21);
            this.levelListFrame.Controls.Add(this.levelList);
            this.Controls.Add(this.levelListFrame);
            this.Controls.Add(this.debugToolsGroup);
            this.Controls.Add(this.gameOptionsGroup);
            this.Controls.Add(this.uiTweaksGroup);
            this.Controls.Add(this.OpenGame);
            this.Controls.Add(this._titleBar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.HelpButton = true;
            this.Icon = global::OpenCAGE.SharedFormIcon.Icon;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LaunchGame";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Launch Game";
            this.Load += new System.EventHandler(this.LaunchGame_LoadAnimHeap);
            this.debugToolsGroup.ResumeLayout(false);
            this.debugToolsGroup.PerformLayout();
            this.gameOptionsGroup.ResumeLayout(false);
            this.gameOptionsGroup.PerformLayout();
            this.uiTweaksGroup.ResumeLayout(false);
            this.uiTweaksGroup.PerformLayout();
            this.levelListFrame.ResumeLayout(false);
            this.levelListFrame.PerformLayout();
            this.debugMenuKeyFrame.ResumeLayout(false);
            this.debugMenuKeyFrame.PerformLayout();
            this.hotReloadKeyFrame.ResumeLayout(false);
            this.hotReloadKeyFrame.PerformLayout();
            this.capFpsRateFrame.ResumeLayout(false);
            this.capFpsRateFrame.PerformLayout();
            this.unlockMouseKeyFrame.ResumeLayout(false);
            this.unlockMouseKeyFrame.PerformLayout();
            this.possessKeyFrame.ResumeLayout(false);
            this.possessKeyFrame.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private OpenCAGE.Theming.OCTitleBar _titleBar;
        private OpenCAGE.Theming.OCInputFrame levelListFrame;
        private OpenCAGE.Theming.OCInputFrame debugMenuKeyFrame;
        private OpenCAGE.Theming.OCInputFrame hotReloadKeyFrame;
        private OpenCAGE.Theming.OCInputFrame capFpsRateFrame;
        private OpenCAGE.Theming.OCInputFrame unlockMouseKeyFrame;
        private OpenCAGE.Theming.OCInputFrame possessKeyFrame;
        private OpenCAGE.Theming.OCButton OpenGame;
        private System.Windows.Forms.ToolTip toolTip1;
        private OpenCAGE.Theming.OCCheckBox loadToLevel;
        private OpenCAGE.Theming.OCComboBox levelList;
        private System.Windows.Forms.GroupBox debugToolsGroup;
        private OpenCAGE.Theming.OCCheckBox enableDebugMenu;
        private OpenCAGE.Theming.OCComboBox debugMenuKey;
        private OpenCAGE.Theming.OCCheckBox dontWriteSaves;
        private OpenCAGE.Theming.OCCheckBox enableDebugEntities;
        private OpenCAGE.Theming.OCCheckBox enableHotReload;
        private OpenCAGE.Theming.OCComboBox hotReloadKey;
        private OpenCAGE.Theming.OCCheckBox enableLiveLink;
        private OpenCAGE.Theming.OCCheckBox enableErrorLog;
        private System.Windows.Forms.GroupBox gameOptionsGroup;
        private OpenCAGE.Theming.OCCheckBox renderConstantAmbient;
        private OpenCAGE.Theming.OCCheckBox disableUI;
        private OpenCAGE.Theming.OCCheckBox patchCurrentGen;
        private OpenCAGE.Theming.OCCheckBox allowLargerAnimMemory;
        private OpenCAGE.Theming.OCCheckBox enableCapFps;
        private OpenCAGE.Theming.OCComboBox capFpsRate;
        private OpenCAGE.Theming.OCCheckBox enableUnlockMouse;
        private OpenCAGE.Theming.OCComboBox unlockMouseKey;
        private OpenCAGE.Theming.OCCheckBox enablePossess;
        private OpenCAGE.Theming.OCComboBox possessKey;
        private System.Windows.Forms.GroupBox uiTweaksGroup;
        private OpenCAGE.Theming.OCCheckBox debugCheckpoints;
        private OpenCAGE.Theming.OCCheckBox levelSelect;
        private OpenCAGE.Theming.OCCheckBox quitToMenuOnDeath;
        private OpenCAGE.Theming.OCCheckBox debugLoadingScreen;
    }
}
