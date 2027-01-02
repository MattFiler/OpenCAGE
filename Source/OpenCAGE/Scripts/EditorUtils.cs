using CATHODE;
using CATHODE.Scripting;
using CATHODE.Scripting.Internal;
using CathodeLib;
using OpenCAGE.DockPanels;
using OpenCAGE;
using Steamworks;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using System.Xml;

namespace OpenCAGE
{
    //Wrappers around CathodeLib utils, and some utils for formatting strings
    public class EditorUtils
    {
        private LevelContent Content;
        public EditorUtils(LevelContent content)
        {
            Content = content;
        }

        /* Some additional composite info for rich display in editor */
        public enum CompositeType
        {
            IS_GENERIC_COMPOSITE,
            IS_ROOT,
            IS_PAUSE_MENU,
            IS_GLOBAL,
            IS_DISPLAY_MODEL,
        }
        public CompositeType GetCompositeType(Composite composite)
        {
            return GetCompositeType(composite.name);
        }
        public CompositeType GetCompositeType(string composite)
        {
            if (string.IsNullOrEmpty(composite))
                return CompositeType.IS_GENERIC_COMPOSITE;

            string c = composite.Replace('/', '\\');
            IList<Composite> entryPoints = Content?.Level?.Commands?.EntryPoints;
            if (entryPoints != null)
            {
                if (MatchesEntryPoint(entryPoints, 0, c)) return CompositeType.IS_ROOT;
                if (MatchesEntryPoint(entryPoints, 1, c)) return CompositeType.IS_PAUSE_MENU;
                if (MatchesEntryPoint(entryPoints, 2, c)) return CompositeType.IS_GLOBAL;
            }

            if (c.Length > ("DisplayModel:").Length && c.Substring(0, ("DisplayModel:").Length) == "DisplayModel:") return CompositeType.IS_DISPLAY_MODEL;
            return CompositeType.IS_GENERIC_COMPOSITE;
        }

        private static bool MatchesEntryPoint(IList<Composite> entryPoints, int index, string compositePath)
        {
            if (entryPoints == null || index < 0 || index >= entryPoints.Count)
                return false;

            string name = entryPoints[index]?.name;
            return name != null && name.Replace('/', '\\') == compositePath;
        }

        /* Generate all composite instance information for Commands */
        private Dictionary<ShortGuid, List<Tuple<ShortGuid, ShortGuid[]>>> _compositeInstancePaths = new Dictionary<ShortGuid, List<Tuple<ShortGuid, ShortGuid[]>>>();
        private CancellationTokenSource _prevTaskToken = null;
        public void GenerateCompositeInstances(Commands commands, bool runOnThread = true)
        {
            if (_prevTaskToken != null)
                _prevTaskToken.Cancel();

            _compositeInstancePaths.Clear();

            _prevTaskToken = new CancellationTokenSource();

            Composite root = commands?.EntryPoints != null && commands.EntryPoints.Length != 0 ? commands.EntryPoints[0] : null;
            if (root == null)
                return;

            //if (runOnThread)
            //    Task.Run(() => GenerateCompositeInstancesRecursive(commands, root, new List<ShortGuid>(), _prevTaskToken.Token), _prevTaskToken.Token);
            //else
                GenerateCompositeInstancesRecursive(commands, root, new List<ShortGuid>(), _prevTaskToken.Token);
        }
        private void GenerateCompositeInstancesRecursive(Commands commands, Composite composite, List<ShortGuid> hierarchy, CancellationToken ct)
        {
            if (ct.IsCancellationRequested) return;

            if (!_compositeInstancePaths.ContainsKey(composite.shortGUID))
                _compositeInstancePaths.Add(composite.shortGUID, new List<Tuple<ShortGuid, ShortGuid[]>>());

            _compositeInstancePaths[composite.shortGUID].Add(new Tuple<ShortGuid, ShortGuid[]>(hierarchy.GenerateCompositeInstanceID(false), hierarchy.ToArray()));

            foreach (var function in composite.functions_dictionary.Values)
            {
                if (function.function.IsFunctionType) continue;

                if (ct.IsCancellationRequested) break;

                List<ShortGuid> newHierarchy = new List<ShortGuid>(hierarchy.ConvertAll(x => x));
                newHierarchy.Add(function.shortGUID);

                Composite newComposite = commands.GetComposite(function.function);
                if (newComposite != null) GenerateCompositeInstancesRecursive(commands, newComposite, newHierarchy, ct);
            }
        }

        /* Get all possible instance IDs for a given composite */
        public ShortGuid[] GetInstanceIDsForComposite(Composite composite)
        {
            if (!_compositeInstancePaths.ContainsKey(composite.shortGUID))
                return new ShortGuid[0];

            List<Tuple<ShortGuid, ShortGuid[]>> hierarchies = _compositeInstancePaths[composite.shortGUID];
            ShortGuid[] instanceIDs = new ShortGuid[hierarchies.Count];
            for (int i = 0; i < hierarchies.Count; i++)
                instanceIDs[i] = hierarchies[i].Item1;
            return instanceIDs;
        }

        /* Get all possible instance IDs for a given composite */
        public EntityPath[] GetHierarchiesForComposite(Composite composite)
        {
            if (!_compositeInstancePaths.ContainsKey(composite.shortGUID))
                return new EntityPath[0];

            List<Tuple<ShortGuid, ShortGuid[]>> hierarchies = _compositeInstancePaths[composite.shortGUID];
            EntityPath[] paths = new EntityPath[hierarchies.Count];
            for (int i = 0; i < hierarchies.Count; i++)
                paths[i] = new EntityPath(hierarchies[i].Item2);
            return paths;
        }

        /* Get all possible hierarchies for a given entity */
        public List<EntityPath> GetHierarchiesForEntity(Composite composite, Entity entity)
        {
            List<EntityPath> formattedHierarchies = new List<EntityPath>();
            if (_compositeInstancePaths.ContainsKey(composite.shortGUID))
            {
                List<Tuple<ShortGuid, ShortGuid[]>> hierarchies = _compositeInstancePaths[composite.shortGUID];
                for (int i = 0; i < hierarchies.Count; i++)
                {
                    //TODO: reduce the need for this fiddling
                    List<ShortGuid> hierarchy = hierarchies[i].Item2.ToList();
                    if (hierarchy.Count != 0 && hierarchy[hierarchy.Count - 1] == ShortGuid.Invalid)
                        hierarchy.RemoveAt(hierarchy.Count - 1); 
                    hierarchy.Add(entity.shortGUID);
                    formattedHierarchies.Add(new EntityPath(hierarchy.ToArray()));
                }
            }
            return formattedHierarchies;
        }

        /* Get a composite (& instance path) from a given composite instance ID */
        public (Composite, EntityPath) GetCompositeFromInstanceID(Commands commands, ShortGuid instanceID)
        {
            if (instanceID == ShortGuid.InstanceGuid)
                return (commands.EntryPoints[0], new EntityPath());

            (Composite compositeResult, EntityPath entityPathResult) = (null, null);
            object lockObject = new object();
            bool found = false;

            ParallelOptions parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = Environment.ProcessorCount };
            CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
            Parallel.ForEach(_compositeInstancePaths, parallelOptions, (compositeInstancePaths, state) =>
            {
                if (found) return;

                foreach (Tuple<ShortGuid, ShortGuid[]> path in compositeInstancePaths.Value)
                {
                    if (path.Item2.Length == 0 || (path.Item2.Length == 1 && path.Item2[0] == ShortGuid.Invalid))
                        continue;

                    if (path.Item1 == instanceID)
                    {
                        lock (lockObject)
                        {
                            if (!found)
                            {
                                compositeResult = commands.GetComposite(compositeInstancePaths.Key);
                                entityPathResult = new EntityPath(path.Item2);
                                found = true;

                                cancellationTokenSource.Cancel();
                                state.Stop();
                            }
                        }
                    }
                }
            });
            return (compositeResult, entityPathResult);
        }

        [Obsolete("This function is safe to use but not performant. It's intended for test code only.")]
        public (Composite, EntityPath, Entity) GetZoneFromInstanceID(Commands commands, ShortGuid instanceID)
        {
            if (instanceID == new ShortGuid("01-00-00-00"))
            {
                //global zone
                return (null, new EntityPath(new ShortGuid[1] { new ShortGuid("01-00-00-00") }), null);
            }
            if (instanceID == new ShortGuid("00-00-00-00"))
            {
                //global zone
                return (null, new EntityPath(new ShortGuid[1] { new ShortGuid("00-00-00-00") }), null);
            }

            for (int i = 0; i < commands.Entries.Count; i++)
            {
                foreach (var function in commands.Entries[i].functions_dictionary.Values)
                {
                    if (function.function != FunctionType.Zone)
                        continue;

                    List<EntityPath> zonePaths = GetHierarchiesForEntity(commands.Entries[i], function);
                    for (int p = 0; p < zonePaths.Count; p++)
                    {
                        if (zonePaths[p].GenerateZoneID() == instanceID)
                        {
                            return (commands.Entries[i], zonePaths[p], function);
                        }
                    }
                }
            }
            return (null, null, null);
        }

        /* Get the hierarchy for a commands entity reference (used to link legacy resource/mvr stuff) */
        public EntityPath GetHierarchyFromHandle(EntityHandle reference)
        {
            EntityPath toReturn = null;
            object lockObj = new object(); 

            Parallel.ForEach(_compositeInstancePaths, (pair, state) =>
            {
                foreach (var instance in pair.Value)
                {
                    if (instance.Item1 == reference.composite_instance_id)
                    {
                        lock (lockObj)
                        {
                            if (toReturn == null)
                            {
                                toReturn = new EntityPath(instance.Item2);
                                toReturn.AddNextStep(reference.entity_id);
                            }
                        }

                        state.Stop(); 
                        break;
                    }
                }

                if (toReturn != null)
                    state.Stop(); 
            });

            return toReturn;
        }


        /* Utility: generate nice entity name to display in UI */
        public string GenerateEntityName(Entity entity, Composite composite, bool regenCache = false)
        {
            if (Content.Level.Commands == null)
                return entity.shortGUID.ToByteString();

            //The cache is built on a worker while a level loads (GenerateEntityNameCache): it is only used once complete, and
            //always under its lock - until then names are worked out as they are asked for
            lock (_entityNameLock)
            {
                if (hasFinishedCachingEntityNames)
                {
                    if (!cachedEntityName.TryGetValue(composite.shortGUID, out Dictionary<ShortGuid, string> names))
                        cachedEntityName.Add(composite.shortGUID, names = new Dictionary<ShortGuid, string>());

                    if (regenCache)
                        names[entity.shortGUID] = GenerateEntityNameInternal(entity, composite);

                    if (names.TryGetValue(entity.shortGUID, out string name))
                        return name;
                }
            }

            return GenerateEntityNameInternal(entity, composite);
        }
        public string GenerateEntityNameWithoutID(Entity entity, Composite composite, bool regenCache = false)
        {
            return GenerateEntityName(entity, composite, regenCache).Substring(14);
        }
        private string GenerateEntityNameInternal(Entity entity, Composite composite)
        {
            string desc = "";
            switch (entity.variant)
            {
                case EntityVariant.VARIABLE:
                    desc = "[" + ((VariableEntity)entity).type.ToUIString() + "] " + ShortGuidUtils.FindString(((VariableEntity)entity).name);
                    break;
                case EntityVariant.FUNCTION:
                    Composite funcComposite = Content.Level.Commands.GetComposite(((FunctionEntity)entity).function);
                    if (funcComposite != null)
                        desc = Content.Level.Commands.Utils.GetEntityName(composite, entity) + " (" + funcComposite.name + ")";
                    else
                        desc = Content.Level.Commands.Utils.GetEntityName(composite, entity) + " (" + ((FunctionType)((FunctionEntity)entity).function.AsUInt32).ToString() + ")";
                    break;
                case EntityVariant.ALIAS:
                    desc = "[ALIAS] " + Content.Level.Commands.Utils.GetResolvedAsString(Content.Level.Commands.Utils.ResolveAlias((AliasEntity)entity, composite), SettingsManager.GetBool(Settings.ShowShortGuids));
                    break;
                case EntityVariant.PROXY:
                    desc = "[PROXY] " + Content.Level.Commands.Utils.GetEntityName(composite, entity) + " (" + DescribeProxyTarget(Content.Level.Commands, (ProxyEntity)entity) + ")";
                    break;
            }
            bool showID = SettingsManager.GetBool(Settings.ShowShortGuids);
            return (showID ? "[" + entity.shortGUID.ToByteString() + "] " : "") + desc;
        }

        /// <summary>
        /// Where a proxy leads, for a caption or a list row: the resolved path, or for a dead proxy (see
        /// CommandsUtils.IsDeadProxy) the type it pointed at, marked as dead.
        /// </summary>
        public static string DescribeProxyTarget(Commands commands, ProxyEntity proxy)
        {
            if (commands?.Utils == null || proxy == null)
                return "";
            List<Tuple<Composite, Entity>> resolved = commands.Utils.ResolveProxy(proxy);
            if (commands.Utils.CouldResolve(resolved))
                return commands.Utils.GetResolvedAsString(resolved, SettingsManager.GetBool(Settings.ShowShortGuids));

            //What it pointed at, when this level has a name for it - a guid tells the user nothing
            string target = null;
            if (proxy.function.IsFunctionType)
                target = proxy.function.AsFunctionType.ToString();
            else
            {
                Composite composite = commands.GetComposite(proxy.function);
                if (composite != null)
                    target = GetCompositeName(composite);
            }
            return "UNRESOLVABLE" + (target == null ? "" : " - was " + target);
        }

        /* Generate a cache of entity names */
        private readonly object _entityNameLock = new object();
        private bool hasFinishedCachingEntityNames = false;
        private Dictionary<ShortGuid, Dictionary<ShortGuid, string>> cachedEntityName = new Dictionary<ShortGuid, Dictionary<ShortGuid, string>>();
        public void GenerateEntityNameCache(CommandsEditor mainInst)
        {
            Commands commands = Content?.Level?.Commands;
            if (commands == null) return;
            lock (_entityNameLock)
            {
                hasFinishedCachingEntityNames = false;
                cachedEntityName = new Dictionary<ShortGuid, Dictionary<ShortGuid, string>>();
            }
            mainInst?.EnableButtons(false, "Generating caches...");

            //Built aside and swapped in whole, as the UI thread asks for names meanwhile. Given up if the level is closed part
            //way through (another level loaded quickly): its names are of no use then, and the new level builds its own
            Dictionary<ShortGuid, Dictionary<ShortGuid, string>> built = new Dictionary<ShortGuid, Dictionary<ShortGuid, string>>();
            try
            {
                for (int i = 0; i < commands.Entries.Count; i++)
                {
                    if (!ReferenceEquals(Content?.Level?.Commands, commands))
                        return;
                    Composite comp = commands.Entries[i];
                    if (!built.TryGetValue(comp.shortGUID, out Dictionary<ShortGuid, string> names))
                        built.Add(comp.shortGUID, names = new Dictionary<ShortGuid, string>());
                    List<Entity> ents = comp.GetEntities();
                    for (int x = 0; x < ents.Count; x++)
                        if (!names.ContainsKey(ents[x].shortGUID))
                            names.Add(ents[x].shortGUID, GenerateEntityNameInternal(ents[x], comp));
                }
            }
            catch (NullReferenceException) when (!ReferenceEquals(Content?.Level?.Commands, commands))
            {
                return;
            }

            lock (_entityNameLock)
            {
                cachedEntityName = built;
                hasFinishedCachingEntityNames = true;
            }
            mainInst?.EnableButtons(true, "");
        }

        public void ClearEntityNameCache()
        {
            lock (_entityNameLock)
            {
                cachedEntityName = new Dictionary<ShortGuid, Dictionary<ShortGuid, string>>();
                hasFinishedCachingEntityNames = false;
            }
        }

        /* Utility: generate a list of suggested parameters for an entity */
        public List<string> GenerateParameterListAsString(Entity entity, Composite composite)
        {
            List<string> items = new List<string>();
            if (entity == null) return items;
            List<(ShortGuid, ParameterVariant, DataType)> parameters = Content.Level.Commands.Utils.GetAllParameters(entity, composite);
            foreach ((ShortGuid, ParameterVariant, DataType) parameter in parameters)
            {
                if (EntityParameterVisibility.IsHiddenFromEditor(entity, parameter.Item1))
                    continue;
                items.Add(parameter.Item1.ToString());
                if (parameter.Item2 == ParameterVariant.METHOD_PIN)
                {
                    ShortGuid relay = Content.Level.Commands.Utils.GetRelay(parameter.Item1);
                    if (relay != ShortGuid.Invalid)
                        items.Add(relay.ToString());
                }
            }
            items.Sort();
            return items;
        }
        public List<ListViewItem> GenerateParameterListAsListViewItem(Entity entity, Composite composite)
        {
            List<ListViewItem> items = new List<ListViewItem>();
            if (entity == null) return items;
            List<(ShortGuid, ParameterVariant, DataType)> parameters = Content.Level.Commands.Utils.GetAllParameters(entity, composite);
            foreach ((ShortGuid, ParameterVariant,DataType) parameter in parameters)
            {
                if (EntityParameterVisibility.IsHiddenFromEditor(entity, parameter.Item1))
                    continue;
                items.Add(ParameterDefinitionToListViewItem(parameter.Item1, parameter.Item3, parameter.Item2));
            }
            return items;
        }
        private ListViewItem ParameterDefinitionToListViewItem(ShortGuid name, DataType datatype = DataType.FLOAT, ParameterVariant usage = ParameterVariant.PARAMETER)
        {
            ListViewItem item = new ListViewItem(name.ToString());
            item.SubItems.Add(datatype.ToString());
            item.SubItems.Add(usage.ToString());
            item.Tag = new ParameterListViewItemTag() { ShortGUID = name, Usage = usage };
            return item;
        }
        public struct ParameterListViewItemTag
        {
            public ParameterVariant Usage;
            public ShortGuid ShortGUID;
        }

        /* Utility: force a string to be numeric */
        public static string ForceStringNumeric(string str, bool allowDots = false)
        {
            string editedText = "";
            bool hasIncludedDot = false;
            bool hasIncludedMinus = false;
            for (int i = 0; i < str.Length; i++)
            {
                if (Char.IsNumber(str[i]) || (str[i] == '.' && allowDots) || (str[i] == '-'))
                {
                    if (str[i] == '-' && hasIncludedMinus) continue;
                    if (str[i] == '-' && i != 0) continue;
                    if (str[i] == '-') hasIncludedMinus = true;
                    if (str[i] == '.' && hasIncludedDot) continue;
                    if (str[i] == '.') hasIncludedDot = true;
                    editedText += str[i];
                }
            }
            if (editedText == "") editedText = "0";
            if (editedText == "-") editedText = "-0";
            if (editedText == ".") editedText = "0";
            return editedText;
        }

        /// <summary>
        /// Why text can't be saved into a level as it is, or null if it can. A level stores its script text (entity
        /// names, string values, composite paths) as Windows-1252: accented letters, curly quotes, dashes and the pound
        /// and euro signs fit, but any other character (emoji, CJK, arrows and most symbols) would be saved as '?', and a
        /// NUL would end the text there. The message lists each such character; <paramref name="what"/> starts it, e.g.
        /// "This name". The naming dialogs, the inspector and the AI assistant tools all refuse text by this one rule.
        /// </summary>
        public static string UnstorableTextProblem(string text, string what)
        {
            if (string.IsNullOrEmpty(text))
                return null;
            if (text.IndexOf('\0') != -1)
                return what + " contains a NUL character, which the game can't store: it would cut the text short when the level is saved.";
            List<string> unstorable = CathodeLib.Utilities.GetNonWindows1252Characters(text);
            if (unstorable.Count == 0)
                return null;
            //Each as the character and its code point; half of a surrogate pair on its own only by its code point
            string list = string.Join(", ", unstorable.Take(8).Select(o => o.Length == 1 && char.IsSurrogate(o[0])
                ? "U+" + ((int)o[0]).ToString("X4")
                : "'" + o + "' (U+" + (o.Length == 2 ? char.ConvertToUtf32(o[0], o[1]) : o[0]).ToString("X4") + ")"));
            if (unstorable.Count > 8)
                list += " and " + (unstorable.Count - 8) + " more";
            return unstorable.Count == 1
                ? what + " has a character the game can't store: " + list + ". It would be saved as '?'. Use letters (accented ones are fine), numbers and common punctuation instead."
                : what + " has characters the game can't store: " + list + ". They would be saved as '?'. Use letters (accented ones are fine), numbers and common punctuation instead.";
        }

        /// <summary>
        /// The menu level. The game boots into it, and every new level is built from the shared data it
        /// carries, but it is not something to edit: it is kept out of every level picker except the
        /// launcher's, which offers it as "do not load straight into a level".
        /// </summary>
        public const string FrontendLevel = "PRODUCTION/FRONTEND";

        public static bool IsFrontend(string level)
        {
            if (level == null) return false;
            return string.Equals(level.Replace('\\', '/').Trim('/'), FrontendLevel, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// The levels the editor will open, port between, back up and build from: everything under
        /// DATA/ENV except FRONTEND.
        /// </summary>
        public static List<string> GetEditableLevels()
        {
            return Level.GetLevels(Singleton.PathToAI).Where(o => !IsFrontend(o)).ToList();
        }

        /* Populates a combobox with available (editable) levels and selects the appropriate one - you should update OPT_LoadToMap on selected change */
        public static void PopulateLevelDropdown(ComboBox dropdown)
        {
            string toSelect = Singleton.Editor?.CompositeBrowser?.Content?.Level?.Name;
            if (toSelect == null) toSelect = SettingsManager.GetString(Settings.LastSelectedLevel);

            dropdown.BeginUpdate();
            dropdown.Items.Clear();

            List<string> levels = GetEditableLevels();
            if (levels.Count == 0)
            {
                dropdown.EndUpdate();
                System.Windows.Forms.MessageBox.Show(
                    "No levels were found under DATA/ENV in the configured Alien: Isolation install.\n\nPath:\n" + Singleton.PathToAI +
                    "\n\nUse Options → Manage Game Directories to point OpenCAGE at a valid install.",
                    "No levels found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            dropdown.Items.AddRange(levels.ToArray());
            dropdown.SelectedItem = toSelect?.ToUpper();
            if (dropdown.SelectedIndex == -1)
                dropdown.SelectedIndex = 0;
            dropdown.EndUpdate();
        }

        // AddFolder stores a trailing separator. Check it before splitting the path,
        // since dropping empty segments makes a folder look like a composite.
        internal static bool IsCompositeFolder(string name) =>
            !string.IsNullOrEmpty(name) && (name.EndsWith("\\", StringComparison.Ordinal) || name.EndsWith("/", StringComparison.Ordinal));

        internal static string[] CompositePathParts(string name) =>
            (name ?? "").Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);

        /* Utility: get composite name */
        public static string GetCompositeName(Composite comp)
        {
            if (comp == null)
                return "";
            string[] cont = comp.name.Replace('\\', '/').Split('/');
            return cont[cont.Length - 1];
        }

        /* Utility: close the game down. thisInstallOnly leaves alone an AI.exe that another install (or anything else
           called AI) runs, and the additional processes too unless they run from this install's game folder or from beside
           this OpenCAGE (where it keeps the tools it starts). Returns what was closed ("AI.exe (path)", or the name). */
        public static List<string> CloseAI(List<string> additionalProcesses = null, bool thisInstallOnly = false)
        {
            List<string> closed = new List<string>();
            List<KeyValuePair<Process, string>> allProcesses = new List<KeyValuePair<Process, string>>();
            foreach (Process game in Process.GetProcessesByName("AI"))
            {
                string image = ProcessImagePath(game);
                if (thisInstallOnly && !IsThisInstall(image))
                {
                    game.Dispose();
                    continue;
                }
                allProcesses.Add(new KeyValuePair<Process, string>(game, "AI.exe" + (image != null ? " (" + image + ")" : "")));
            }
            if (additionalProcesses != null)
            {
                foreach (string additionalProcess in additionalProcesses)
                {
                    foreach (Process process in Process.GetProcessesByName(additionalProcess))
                    {
                        if (thisInstallOnly && !OwnProcess(ProcessImagePath(process)))
                        {
                            process.Dispose();
                            continue;
                        }
                        allProcesses.Add(new KeyValuePair<Process, string>(process, additionalProcess));
                    }
                }
            }
            for (int x = 0; x < allProcesses.Count; x++)
            {
                try
                {
                    allProcesses[x].Key?.Kill();
                    allProcesses[x].Key?.WaitForExit();
                    if (!closed.Contains(allProcesses[x].Value))
                        closed.Add(allProcesses[x].Value);
                }
                catch { }
                allProcesses[x].Key?.Dispose();
            }
            return closed;

            //Whether a process's file is under this install's game folder or this OpenCAGE's own (a path that can't be read is
            //neither). The path has junctions, symlinks and subst drives resolved, which the configured folders need not: each
            //folder above the file is compared by name, then as the same folder under another name.
            bool OwnProcess(string image)
            {
                if (string.IsNullOrEmpty(image)) return false;
                try
                {
                    List<string> roots = new List<string>();
                    foreach (string own in new string[] { Singleton.PathToAI, AppDomain.CurrentDomain.BaseDirectory })
                        if (!string.IsNullOrEmpty(own)) roots.Add(Path.GetFullPath(own).TrimEnd('\\', '/'));
                    for (string folder = Path.GetDirectoryName(Path.GetFullPath(image)); !string.IsNullOrEmpty(folder); folder = Path.GetDirectoryName(folder))
                    {
                        foreach (string root in roots)
                            if (string.Equals(folder.TrimEnd('\\', '/'), root, StringComparison.OrdinalIgnoreCase) || SameFile(folder, root))
                                return true;
                    }
                }
                catch { }
                return false;
            }
        }

        /* Utility: the paths of the running AI.exe processes - this install's game (thisInstall), or those of any other
           install or program called AI (!thisInstall). A process whose path cannot be read counts as another's. */
        public static List<string> GameProcesses(bool thisInstall = true)
        {
            List<string> found = new List<string>();
            foreach (Process process in Process.GetProcessesByName("AI"))
            {
                //A game that has exited stays listed while anything still holds it open (its launcher, Windows Error Reporting)
                bool exited = false;
                try { exited = process.HasExited; } catch { }
                string image = exited ? null : ProcessImagePath(process);
                if (!exited && IsThisInstall(image) == thisInstall)
                    found.Add(image ?? "AI.exe (pid " + process.Id + ")");
                process.Dispose();
            }
            return found;
        }

        /* Utility: whether this install's game (AI.exe in Singleton.PathToAI) is running */
        public static bool ThisInstallsGameRunning() => GameProcesses(true).Count != 0;

        /* Utility: this install's running AI.exe processes themselves, for a caller that watches them (it disposes them) */
        public static List<Process> ThisInstallsGameProcesses()
        {
            List<Process> found = new List<Process>();
            foreach (Process process in Process.GetProcessesByName("AI"))
            {
                if (IsThisInstall(ProcessImagePath(process)))
                    found.Add(process);
                else
                    process.Dispose();
            }
            return found;
        }

        private static bool IsThisInstall(string image)
        {
            if (string.IsNullOrEmpty(image)) return false;
            try
            {
                string install = Path.GetFullPath(Singleton.PathToAI).TrimEnd('\\', '/');
                if (string.Equals(Path.GetDirectoryName(image).TrimEnd('\\', '/'), install, StringComparison.OrdinalIgnoreCase))
                    return true;
                //A process's image path is its file as the kernel opened it - junctions, symlinks and subst drives resolved - which
                //the configured path need not be: the same file under either name is this install's game
                return SameFile(Path.Combine(install, "AI.exe"), image);
            }
            catch
            {
                return false;
            }
        }

        /* Whether two paths name one file: the same volume and file index, whatever links lie between */
        private static bool SameFile(string first, string second)
        {
            if (!FileIdentity(first, out uint volume, out ulong index))
                return false;
            return FileIdentity(second, out uint otherVolume, out ulong otherIndex) && volume == otherVolume && index == otherIndex;
        }

        private static bool FileIdentity(string path, out uint volume, out ulong index)
        {
            volume = 0;
            index = 0;
            //No access asked for: a running exe can still be opened to read its identity
            using (Microsoft.Win32.SafeHandles.SafeFileHandle file = CreateFile(path, 0, 0x7 /*FILE_SHARE_READ|WRITE|DELETE*/, IntPtr.Zero, 3 /*OPEN_EXISTING*/, 0x02000000 /*FILE_FLAG_BACKUP_SEMANTICS*/, IntPtr.Zero))
            {
                if (file.IsInvalid || !GetFileInformationByHandle(file, out FileInformation information))
                    return false;
                volume = information.VolumeSerialNumber;
                index = ((ulong)information.FileIndexHigh << 32) | information.FileIndexLow;
                return true;
            }
        }

        /* Utility: a process's executable path. The game is 32-bit and OpenCAGE 64-bit, so MainModule throws: the
           limited query works across both. Null when it cannot be read (gone, or not ours to ask about). */
        public static string ProcessImagePath(Process process)
        {
            try
            {
                IntPtr handle = OpenProcess(0x1000 /*PROCESS_QUERY_LIMITED_INFORMATION*/, false, process.Id);
                if (handle == IntPtr.Zero) return null;
                try
                {
                    System.Text.StringBuilder name = new System.Text.StringBuilder(1024);
                    int size = name.Capacity;
                    return QueryFullProcessImageName(handle, 0, name, ref size) ? name.ToString() : null;
                }
                finally
                {
                    CloseHandle(handle);
                }
            }
            catch
            {
                return null;
            }
        }

        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(int access, bool inheritHandle, int processId);
        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern bool QueryFullProcessImageName(IntPtr process, int flags, System.Text.StringBuilder name, ref int size);
        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr handle);
        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true, CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
        private static extern Microsoft.Win32.SafeHandles.SafeFileHandle CreateFile(string name, uint access, uint share, IntPtr security, uint disposition, uint flags, IntPtr template);
        [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetFileInformationByHandle(Microsoft.Win32.SafeHandles.SafeFileHandle file, out FileInformation information);

        //BY_HANDLE_FILE_INFORMATION (each FILETIME as its two halves)
        [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
        private struct FileInformation
        {
            public uint FileAttributes;
            public uint CreationTimeLow, CreationTimeHigh;
            public uint LastAccessTimeLow, LastAccessTimeHigh;
            public uint LastWriteTimeLow, LastWriteTimeHigh;
            public uint VolumeSerialNumber;
            public uint FileSizeHigh;
            public uint FileSizeLow;
            public uint NumberOfLinks;
            public uint FileIndexHigh;
            public uint FileIndexLow;
        }

        /* Utility: get the imagve index for an entity */
        public static int GetImageIndexForEntity(Entity ent, Composite comp)
        {
            switch (ent.variant)
            {
                case EntityVariant.FUNCTION:
                    if (((FunctionEntity)ent).function.IsFunctionType)
                        return 1;
                    return 2;
                case EntityVariant.ALIAS:
                    return 4;
                case EntityVariant.PROXY:
                    return 3;
                case EntityVariant.VARIABLE:
                    CompositePinInfoTable.PinInfo pinInfo = Singleton.Editor.CompositeDisplay.Content.Level.Commands.Utils.GetPinInfo(comp, (VariableEntity)ent);
                    if (pinInfo != null)
                        return GetImageIndexForCompositePinType((CompositePinType)pinInfo.PinTypeGUID.AsUInt32);
                    return 0;
            }
            return -1;
        }

        /* Utility: get the image/group index for an composite method */
        public static int GetImageIndexForCompositePinType(CompositePinType pinType)
        {
            switch (pinType)
            {
                case CompositePinType.CompositeInputAnimationInfoVariablePin:
                case CompositePinType.CompositeInputBoolVariablePin:
                case CompositePinType.CompositeInputDirectionVariablePin:
                case CompositePinType.CompositeInputFloatVariablePin:
                case CompositePinType.CompositeInputIntVariablePin:
                case CompositePinType.CompositeInputObjectVariablePin:
                case CompositePinType.CompositeInputPositionVariablePin:
                case CompositePinType.CompositeInputStringVariablePin:
                case CompositePinType.CompositeInputVariablePin:
                case CompositePinType.CompositeInputZoneLinkPtrVariablePin:
                case CompositePinType.CompositeInputZonePtrVariablePin:
                case CompositePinType.CompositeInputEnumVariablePin:
                case CompositePinType.CompositeInputEnumStringVariablePin:
                    return 8;
                case CompositePinType.CompositeMethodPin:
                    return 6;
                case CompositePinType.CompositeOutputAnimationInfoVariablePin:
                case CompositePinType.CompositeOutputBoolVariablePin:
                case CompositePinType.CompositeOutputDirectionVariablePin:
                case CompositePinType.CompositeOutputFloatVariablePin:
                case CompositePinType.CompositeOutputIntVariablePin:
                case CompositePinType.CompositeOutputObjectVariablePin:
                case CompositePinType.CompositeOutputPositionVariablePin:
                case CompositePinType.CompositeOutputStringVariablePin:
                case CompositePinType.CompositeOutputVariablePin:
                case CompositePinType.CompositeOutputZoneLinkPtrVariablePin:
                case CompositePinType.CompositeOutputZonePtrVariablePin:
                case CompositePinType.CompositeOutputEnumVariablePin:
                case CompositePinType.CompositeOutputEnumStringVariablePin:
                    return 9;
                case CompositePinType.CompositeTargetPin:
                    return 7;
                case CompositePinType.CompositeReferencePin:
                    return 5;
            }
            return -1;
        }

        public static (int, int) GetIndexesForListViewItem(Entity entity, Composite composite, Commands commands)
        {
            //Keep these indexes in sync with ListViewGroup 
            int imageIndex = 0;
            int groupIndex = 0;
            switch (entity.variant)
            {
                case EntityVariant.VARIABLE:
                    CompositePinInfoTable.PinInfo pinInfo = commands.Utils.GetPinInfo(composite, (VariableEntity)entity);
                    if (pinInfo != null)
                        imageIndex = GetImageIndexForCompositePinType((CompositePinType)pinInfo.PinTypeGUID.AsUInt32);
                    else
                        imageIndex = 0;
                    groupIndex = 0;
                    break;
                case EntityVariant.FUNCTION:
                    if (!((FunctionEntity)entity).function.IsFunctionType)
                    {
                        groupIndex = 2;
                        imageIndex = 2;
                    }
                    else
                    {
                        //Its category's icon (the braces when it has none): the group is still the functions'
                        groupIndex = 1;
                        imageIndex = EditorIcons.EntityIndex(((FunctionEntity)entity).function.AsFunctionType);
                    }
                    break;
                case EntityVariant.PROXY:
                    //What it points at, so it reads as what it does (the proxy's own icon when it points nowhere); still listed with the proxies
                    groupIndex = 3;
                    EditorIcon? target = EditorIcons.ForEntity(entity, composite, commands);
                    int targetIndex = target == null ? -1 : EditorIcons.EntityIndex(target.Value);
                    imageIndex = targetIndex < 0 ? 3 : targetIndex;
                    break;
                case EntityVariant.ALIAS:
                    groupIndex = 4;
                    imageIndex = 4;
                    break;
            }
            return (imageIndex, groupIndex);
        }

        /* Utility: work out if any proxies/overrides reference the currently selected entity */
        /* Runs for every selection (the inspector's References button). The pointers used to be checked with
           Parallel.ForEach nested four deep - composites, then each composite's proxies/aliases/sequences/animations,
           then their entries: every level parks its pool thread waiting on the one below, so on a big level (thousands
           of composites) each click made the pool inject dozens of threads (the viewport stress run saw OpenCAGE pass
           500), and a match or a newer selection only stopped the innermost loop - the outer one still started the
           inner loops for every composite. Now one bounded parallel loop over the composites, each checked in order,
           stopping at the first match or when the selection moves on. */
        public bool IsEntityReferencedExternally(Entity entity, CancellationToken ct)
        {
            Commands commands = Content.Level.Commands;
            int found = 0;
            try
            {
                ParallelOptions options = new ParallelOptions { CancellationToken = ct, MaxDegreeOfParallelism = Environment.ProcessorCount };
                Parallel.ForEach(commands.Entries, options, (comp, state) =>
                {
                    if (Volatile.Read(ref found) != 0)
                    {
                        state.Stop();
                        return;
                    }
                    if (CompositePointsAt(commands, comp, entity, ct))
                    {
                        Interlocked.Exchange(ref found, 1);
                        state.Stop();
                    }
                });
            }
            catch (OperationCanceledException)
            {
                //The selection moved on: nobody is waiting for this answer
            }
            return found != 0;
        }

        private static bool CompositePointsAt(Commands commands, Composite comp, Entity entity, CancellationToken ct)
        {
            foreach (ProxyEntity prox in comp.proxies)
                if (commands.Utils.GetResolvedTarget(commands.Utils.ResolveProxy(prox)).Item2 == entity)
                    return true;
            if (ct.IsCancellationRequested)
                return false;
            foreach (AliasEntity alias in comp.aliases)
                if (commands.Utils.GetResolvedTarget(commands.Utils.ResolveAlias(alias, comp)).Item2 == entity)
                    return true;
            if (ct.IsCancellationRequested)
                return false;
            foreach (FunctionEntity trigEnt in comp.GetFunctionEntitiesOfType(FunctionType.TriggerSequence))
                foreach (var trigger in ((TriggerSequence)trigEnt).sequence)
                    if (commands.Utils.GetResolvedTarget(commands.Utils.ResolveEntityPath(trigger.connectedEntity.path, comp)).Item2 == entity)
                        return true;
            if (ct.IsCancellationRequested)
                return false;
            foreach (FunctionEntity animEnt in comp.GetFunctionEntitiesOfType(FunctionType.CAGEAnimation))
                foreach (var connection in ((CAGEAnimation)animEnt).connections)
                    if (commands.Utils.GetResolvedTarget(commands.Utils.ResolveEntityPath(connection.connectedEntity.path, comp)).Item2 == entity)
                        return true;
            return false;
        }


        /// <summary>A zone an entity is in, and how to get to it.</summary>
        public class ZoneReference
        {
            public Composite Composite;
            public FunctionEntity Zone;
            public string Name;

            /// <summary>
            /// The entity ids stepped through from <see cref="From"/> to reach the zone. The zone was found
            /// through a hierarchy, so this is how to go to it through that same hierarchy rather than by
            /// opening its composite on its own.
            /// </summary>
            public List<uint> InstancePath = new List<uint>();

            /// <summary>
            /// Where <see cref="InstancePath"/> starts: the composite the lookup started at, or the level root
            /// for a zone found above it.
            /// </summary>
            public Composite From;
        }

        /// <summary>
        /// The zones an entity is in, as seen from the hierarchy the user is standing in.
        /// </summary>
        /// <remarks>
        /// A hierarchy starting anywhere but the level root (a composite opened from the browser or a
        /// search) cannot see the zones above where it starts, and a level's sections are zoned from
        /// above. So the start's placements under the level root are looked at as well: every zone that
        /// claims the entity in any of them, as the viewport draws it from the root.
        /// </remarks>
        /// <param name="startComposite">The composite the drill path starts at - what the user opened.</param>
        /// <param name="instancePath">
        /// The entity ids stepped through from <paramref name="startComposite"/>, ending with the entity
        /// itself.
        /// </param>
        public List<ZoneReference> FindZonesForEntity(Composite startComposite, List<uint> instancePath, CancellationToken ct)
        {
            List<ZoneReference> found = new List<ZoneReference>();
            Commands commands = Content?.Level?.Commands;
            if (startComposite == null || instancePath == null || instancePath.Count == 0 || commands == null)
                return found;

            //The same zone entity reached down two different instance paths is two zones to the
            //build, but one place to go and one name to show
            HashSet<ulong> seen = new HashSet<ulong>();

            List<UnityConnection.SyncedZone> zones = ZoneMembership.CalculateFrom(commands, startComposite);
            if (ct.IsCancellationRequested)
                return found;
            AddZonesClaiming(commands, zones, startComposite, new List<List<uint>>() { instancePath }, found, seen, ct);

            Composite root = commands.EntryPoints != null && commands.EntryPoints.Length != 0 ? commands.EntryPoints[0] : null;
            if (root == null || root == startComposite || ct.IsCancellationRequested)
                return found;

            List<List<uint>> placed = PlacementsUnder(commands, root, startComposite, instancePath, ct);
            if (placed.Count == 0 || ct.IsCancellationRequested)
                return found;
            AddZonesClaiming(commands, ZoneMembership.CalculateFrom(commands, root), root, placed, found, seen, ct);
            return found;
        }

        /// <summary>
        /// Add the zones of <paramref name="zones"/> (worked out from <paramref name="from"/>) that claim any
        /// of <paramref name="paths"/>, in the table's order. A zone claims a path when one of its roots is
        /// the path or holds it.
        /// </summary>
        private static void AddZonesClaiming(Commands commands, List<UnityConnection.SyncedZone> zones, Composite from, List<List<uint>> paths,
            List<ZoneReference> found, HashSet<ulong> seen, CancellationToken ct)
        {
            //Roots by their path, so each path's prefixes are looked up rather than compared with every root
            Dictionary<string, List<UnityConnection.SyncedZone>> byRoot = new Dictionary<string, List<UnityConnection.SyncedZone>>();
            foreach (UnityConnection.SyncedZone zone in zones)
            {
                foreach (List<uint> root in zone.roots)
                {
                    if (root == null || root.Count == 0)
                        continue;
                    string rootKey = string.Join(",", root);
                    if (!byRoot.TryGetValue(rootKey, out List<UnityConnection.SyncedZone> named))
                        byRoot[rootKey] = named = new List<UnityConnection.SyncedZone>();
                    named.Add(zone);
                }
            }

            HashSet<UnityConnection.SyncedZone> claiming = new HashSet<UnityConnection.SyncedZone>();
            System.Text.StringBuilder key = new System.Text.StringBuilder();
            foreach (List<uint> path in paths)
            {
                if (ct.IsCancellationRequested)
                    return;
                key.Clear();
                for (int i = 0; i < path.Count; i++)
                {
                    if (i != 0)
                        key.Append(',');
                    key.Append(path[i]);
                    if (byRoot.TryGetValue(key.ToString(), out List<UnityConnection.SyncedZone> named))
                        claiming.UnionWith(named);
                }
            }

            foreach (UnityConnection.SyncedZone zone in zones)
            {
                if (!claiming.Contains(zone) || !seen.Add(((ulong)zone.zone_composite << 32) | zone.zone_entity))
                    continue;

                Composite composite = commands.GetComposite(new ShortGuid(zone.zone_composite));
                FunctionEntity entity = composite?.GetEntityByID(new ShortGuid(zone.zone_entity)) as FunctionEntity;
                if (entity == null)
                    continue;

                found.Add(new ZoneReference()
                {
                    Composite = composite,
                    Zone = entity,
                    Name = string.IsNullOrWhiteSpace(zone.name)
                        ? commands.Utils.GetEntityName(composite, entity)
                        : zone.name,
                    InstancePath = new List<uint>(zone.zone_path),
                    From = from,
                });
            }
        }

        /// <summary>
        /// Every place <paramref name="composite"/> is instanced under <paramref name="root"/>, as the entity
        /// ids stepped through from there, each with <paramref name="tail"/> on the end.
        /// </summary>
        private static List<List<uint>> PlacementsUnder(Commands commands, Composite root, Composite composite, List<uint> tail, CancellationToken ct)
        {
            //Only what can instance its way down to the composite is worth walking
            Dictionary<ShortGuid, List<ShortGuid>> instancedBy = new Dictionary<ShortGuid, List<ShortGuid>>();
            foreach (Composite parent in commands.Entries)
            {
                foreach (FunctionEntity function in parent.functions)
                {
                    if (function.function.IsFunctionType)
                        continue;
                    if (!instancedBy.TryGetValue(function.function, out List<ShortGuid> parents))
                        instancedBy[function.function] = parents = new List<ShortGuid>();
                    if (!parents.Contains(parent.shortGUID))
                        parents.Add(parent.shortGUID);
                }
            }
            HashSet<ShortGuid> reaching = new HashSet<ShortGuid>() { composite.shortGUID };
            Queue<ShortGuid> pending = new Queue<ShortGuid>(reaching);
            while (pending.Count != 0)
            {
                if (!instancedBy.TryGetValue(pending.Dequeue(), out List<ShortGuid> parents))
                    continue;
                foreach (ShortGuid parent in parents)
                {
                    if (reaching.Add(parent))
                        pending.Enqueue(parent);
                }
            }

            List<List<uint>> placed = new List<List<uint>>();
            if (reaching.Contains(root.shortGUID))
                WalkToPlacements(commands, root, composite, reaching, new List<uint>(), new HashSet<ShortGuid>(), tail, placed, ct);
            return placed;
        }

        private static void WalkToPlacements(Commands commands, Composite current, Composite composite, HashSet<ShortGuid> reaching,
            List<uint> path, HashSet<ShortGuid> onStack, List<uint> tail, List<List<uint>> placed, CancellationToken ct)
        {
            //A composite that (however indirectly) instances itself would otherwise walk forever
            if (ct.IsCancellationRequested || !onStack.Add(current.shortGUID))
                return;

            foreach (FunctionEntity function in current.functions)
            {
                if (function.function.IsFunctionType || !reaching.Contains(function.function))
                    continue;
                Composite nested = commands.GetComposite(function.function);
                if (nested == null)
                    continue;

                path.Add(function.shortGUID.AsUInt32);
                if (nested == composite)
                {
                    List<uint> full = new List<uint>(path.Count + tail.Count);
                    full.AddRange(path);
                    full.AddRange(tail);
                    placed.Add(full);
                }
                else
                {
                    WalkToPlacements(commands, nested, composite, reaching, path, onStack, tail, placed, ct);
                }
                path.RemoveAt(path.Count - 1);
            }

            onStack.Remove(current.shortGUID);
        }

        [Obsolete("This function is safe to use but not performant. It's intended for test code only.")]
        public string GetAllZonesForEntity(Entity entity)
        {
            ShortGuid compositesGUID = ShortGuidUtils.Generate("composites");
            string toReturn = "";
            List<ShortGuid> foundIDs = new List<ShortGuid>();
            foreach (Composite comp in Content.Level.Commands.Entries)
            {
                List<FunctionEntity> triggerSequences = comp.functions_dictionary.Values.Where(o => o.function == FunctionType.TriggerSequence).ToList();
                foreach (FunctionEntity trigEnt in triggerSequences)
                {
                    TriggerSequence trig = (TriggerSequence)trigEnt;
                    foreach (TriggerSequence.SequenceEntry trigger in trig.sequence)
                    {
                        if (Content.Level.Commands.Utils.GetResolvedTarget(Content.Level.Commands.Utils.ResolveEntityPath(trigger.connectedEntity.path, comp)).Item2 == entity)
                        {
                            List<FunctionEntity> zones = comp.functions_dictionary.Values.Where(o => o.function == FunctionType.Zone).ToList();
                            foreach (FunctionEntity z in zones)
                            {
                                foreach (EntityConnector link in z.childLinks)
                                {
                                    if (link.thisParamID == compositesGUID && link.linkedEntityID == trig.shortGUID)
                                    {
                                        if (foundIDs.Contains(z.shortGUID))
                                            continue;

                                        Parameter p = z.GetParameter("name");
                                        string name = "";
                                        if (p != null && p.content.dataType == DataType.STRING)
                                            name = ((cString)p.content).value;

                                        foundIDs.Add(z.shortGUID);
                                        toReturn += "\n[Found zone entity '" + z.shortGUID.ToByteString() + "' (" + name + ") in composite '" + comp.name + "']\n";
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return toReturn;
        }
    }

    //Various extensions
    public static class EditorExtensions
    {
        /* Try and localise a string */
        public static string TryLocalise(this string str)
        {
            //Check English level-specific strings first, if a level is loaded
            LevelContent content = Singleton.Editor?.CompositeBrowser?.Content;
            if (content != null
                && content.IsLevelDataLoaded
                && content.Level.Strings != null
                && content.Level.Strings.TryGetValue("ENGLISH", out Dictionary<string, TextDB> englishStrings))
            {
                foreach (KeyValuePair<string, TextDB> entry in englishStrings)
                    if (entry.Value.Entries.TryGetValue(str, out string localised))
                        return localised;
            }

            //Check English global strings
            foreach (KeyValuePair<string, TextDB> entry in Singleton.GlobalTextDBs)
                if (entry.Value.Entries.TryGetValue(str, out string localised))
                    return localised;

            return str;
        }
    }

    //Enum UI string converter
    public static class EnumUI
    {
        static Dictionary<CompositePinType, string> _compositePinType = new Dictionary<CompositePinType, string>();
        static Dictionary<DataType, string> _dataType = new Dictionary<DataType, string>();

        static EnumUI()
        {
            _compositePinType.Add(CompositePinType.CompositeMethodPin, "Method");
            _compositePinType.Add(CompositePinType.CompositeTargetPin, "Target");
            _compositePinType.Add(CompositePinType.CompositeReferencePin, "Reference");
            _compositePinType.Add(CompositePinType.CompositeOutputVariablePin, "Output Untyped");
            _compositePinType.Add(CompositePinType.CompositeOutputStringVariablePin, "Output String");
            _compositePinType.Add(CompositePinType.CompositeOutputBoolVariablePin, "Output Bool");
            _compositePinType.Add(CompositePinType.CompositeOutputFloatVariablePin, "Output Float");
            _compositePinType.Add(CompositePinType.CompositeOutputIntVariablePin, "Output Integer");
            _compositePinType.Add(CompositePinType.CompositeOutputPositionVariablePin, "Output Transform");
            _compositePinType.Add(CompositePinType.CompositeOutputDirectionVariablePin, "Output Vector");
            _compositePinType.Add(CompositePinType.CompositeOutputEnumVariablePin, "Output Enum");
            _compositePinType.Add(CompositePinType.CompositeOutputEnumStringVariablePin, "Output Enum String");
            _compositePinType.Add(CompositePinType.CompositeOutputObjectVariablePin, "Output Object");
            _compositePinType.Add(CompositePinType.CompositeOutputAnimationInfoVariablePin, "Output Animation Info");
            _compositePinType.Add(CompositePinType.CompositeOutputZoneLinkPtrVariablePin, "Output Zone Link Ptr");
            _compositePinType.Add(CompositePinType.CompositeOutputZonePtrVariablePin, "Output Zone Ptr");
            _compositePinType.Add(CompositePinType.CompositeInputVariablePin, "Input Untyped");
            _compositePinType.Add(CompositePinType.CompositeInputStringVariablePin, "Input String");
            _compositePinType.Add(CompositePinType.CompositeInputBoolVariablePin, "Input Bool");
            _compositePinType.Add(CompositePinType.CompositeInputFloatVariablePin, "Input Float");
            _compositePinType.Add(CompositePinType.CompositeInputIntVariablePin, "Input Integer");
            _compositePinType.Add(CompositePinType.CompositeInputPositionVariablePin, "Input Transform");
            _compositePinType.Add(CompositePinType.CompositeInputDirectionVariablePin, "Input Vector");
            _compositePinType.Add(CompositePinType.CompositeInputEnumVariablePin, "Input Enum");
            _compositePinType.Add(CompositePinType.CompositeInputEnumStringVariablePin, "Input Enum String");
            _compositePinType.Add(CompositePinType.CompositeInputObjectVariablePin, "Input Object");
            _compositePinType.Add(CompositePinType.CompositeInputAnimationInfoVariablePin, "Input Animation Info");
            _compositePinType.Add(CompositePinType.CompositeInputZoneLinkPtrVariablePin, "Input Zone Link Ptr");
            _compositePinType.Add(CompositePinType.CompositeInputZonePtrVariablePin, "Input Zone Ptr");

            _dataType.Add(DataType.BOOL, "Bool");
            _dataType.Add(DataType.INTEGER, "Integer");
            _dataType.Add(DataType.FLOAT, "Float");
            _dataType.Add(DataType.STRING, "String");
            _dataType.Add(DataType.FILEPATH, "Filepath");
            _dataType.Add(DataType.SPLINE, "Spline");
            _dataType.Add(DataType.VECTOR, "Vector");
            _dataType.Add(DataType.TRANSFORM, "Transform");
            _dataType.Add(DataType.ENUM, "Enum");
            _dataType.Add(DataType.ENUM_STRING, "Enum String");
            _dataType.Add(DataType.RESOURCE, "Resource");
            _dataType.Add(DataType.OBJECT, "Object");
            _dataType.Add(DataType.ZONE, "Zone");
            _dataType.Add(DataType.ZONE_LINK, "Zone Link");
            _dataType.Add(DataType.RESOURCE_ID, "Resource ID");
            _dataType.Add(DataType.REFERENCE_FRAME, "Reference Frame");
            _dataType.Add(DataType.ANIMATION_INFO, "Animation Info");
            _dataType.Add(DataType.COLOUR, "Colour");
            _dataType.Add(DataType.NONE, "None");
        }

        public static string ToUIString(this CompositePinType type)
        {
            return _compositePinType[type];
        }
        public static CompositePinType ToCompositePinType(this string str)
        {
            return _compositePinType.FirstOrDefault(o => o.Value == str).Key;
        }

        public static DataType GetDataType(this CompositePinType pinType)
        {
            switch (pinType)
            {
                case CompositePinType.CompositeInputBoolVariablePin:
                case CompositePinType.CompositeOutputBoolVariablePin:
                    return DataType.BOOL;
                case CompositePinType.CompositeInputDirectionVariablePin:
                case CompositePinType.CompositeOutputDirectionVariablePin:
                    return DataType.VECTOR;
                case CompositePinType.CompositeInputEnumVariablePin:
                case CompositePinType.CompositeOutputEnumVariablePin:
                    return DataType.ENUM;
                case CompositePinType.CompositeInputEnumStringVariablePin:
                case CompositePinType.CompositeOutputEnumStringVariablePin:
                    return DataType.STRING;
                case CompositePinType.CompositeInputFloatVariablePin:
                case CompositePinType.CompositeOutputFloatVariablePin:
                    return DataType.FLOAT;
                case CompositePinType.CompositeInputIntVariablePin:
                case CompositePinType.CompositeOutputIntVariablePin:
                    return DataType.INTEGER;
                case CompositePinType.CompositeInputPositionVariablePin:
                case CompositePinType.CompositeOutputPositionVariablePin:
                    return DataType.TRANSFORM;
                case CompositePinType.CompositeInputStringVariablePin:
                case CompositePinType.CompositeOutputStringVariablePin:
                    return DataType.STRING;
                //Pins that only take links, typed as the game's own levels type them (a FLOAT here gave them a FLOAT value)
                case CompositePinType.CompositeInputObjectVariablePin:
                case CompositePinType.CompositeOutputObjectVariablePin:
                    return DataType.OBJECT;
                case CompositePinType.CompositeInputZonePtrVariablePin:
                case CompositePinType.CompositeOutputZonePtrVariablePin:
                    return DataType.ZONE;
                case CompositePinType.CompositeInputZoneLinkPtrVariablePin:
                case CompositePinType.CompositeOutputZoneLinkPtrVariablePin:
                    return DataType.ZONE_LINK;
                case CompositePinType.CompositeInputAnimationInfoVariablePin:
                case CompositePinType.CompositeOutputAnimationInfoVariablePin:
                    return DataType.ANIMATION_INFO;
                default:
                    return DataType.FLOAT;
            }
        }

        //Whether a new variable for this pin gets a value of its own: method, target and reference pins only take links, and the game's
        //levels give theirs none (a target pin given the FLOAT default here did not relay its trigger out of the instance in game)
        public static bool HoldsValue(this CompositePinType pinType)
        {
            switch (pinType)
            {
                case CompositePinType.CompositeMethodPin:
                case CompositePinType.CompositeTargetPin:
                case CompositePinType.CompositeReferencePin:
                    return false;
            }
            return true;
        }

        public static string ToUIString(this DataType type)
        {
            return _dataType[type];
        }
        public static DataType ToDataType(this string str)
        {
            return _dataType.FirstOrDefault(o => o.Value == str).Key;
        }
    }

    public static class EnumExtensions
    {
        public static IEnumerable<TEnum> GetValuesInDeclarationOrder<TEnum>() where TEnum : Enum
        {
            Type enumType = typeof(TEnum);
            FieldInfo[] fields = enumType.GetFields(BindingFlags.Public | BindingFlags.Static);
            return fields.OrderBy(f => f.MetadataToken).Select(f => (TEnum)f.GetValue(null));
        }

        public static IEnumerable<string> GetNamesInDeclarationOrder<TEnum>() where TEnum : Enum
        {
            Type enumType = typeof(TEnum);
            FieldInfo[] fields = enumType.GetFields(BindingFlags.Public | BindingFlags.Static);
            return fields.OrderBy(f => f.MetadataToken).Select(f => f.Name);
        }
    }

    public static class Steam
    {
        public static bool Initialised = false;

        public enum Achievements
        {
            FIRST_LOAD, // User has loaded a level for the first time
            FIRST_SAVE, // User has performed their first save of a level
            ONE_HUNDRED_SAVES, // User has saved 100 times
            CREATE_A_NEW_ENTITY, // User has created a new entity for the first time
            ONE_HUNDRED_ENTITIES, // User has created 100 new entities
            LAUNCHED_GAME, // User has launched in to the game
            BACKUP_CREATED, // User has made their first backup
            DOCUMENTATION_CHECKED, // User has visited the documentation
            CONFIG_MODIFIED, // User has modified a config file
            BEHAVIOUR_TREE_TOOL_LAUNCHED, // User has launched the behaviour tree tool
            ASSETS_MODIFIED, // User has modified some assets
            GALAXY_MODIFIED, // User has modified the galaxy config
            NEW_LEVEL_CREATED, // User has created a new level
            MOD_INSTALLED, // User has installed a mod through the Mod Manager
            MOD_CREATED, // User has exported a mod of their own
            LIVE_LINK_CONNECTED, // User has connected Live Link to a running game
            CREATE_A_NEW_COMPOSITE, // User has created a new composite for the first time
            ONE_HUNDRED_COMPOSITES, // User has created 100 new composites
            TEN_MODS_INSTALLED, // User has installed 10 mods through the Mod Manager
            TEN_MODS_CREATED, // User has exported 10 mods of their own
            TEN_LEVELS_CREATED, // User has created 10 new levels
        }

        //The achievements for doing something a number of times: the achievement for doing it once, the setting the count is kept in, and how many it takes
        private static readonly Dictionary<Achievements, (Achievements first, string setting, int target)> _counted = new Dictionary<Achievements, (Achievements, string, int)>()
        {
            { Achievements.ONE_HUNDRED_SAVES, (Achievements.FIRST_SAVE, Settings.SaveCounter, 100) },
            { Achievements.ONE_HUNDRED_ENTITIES, (Achievements.CREATE_A_NEW_ENTITY, Settings.EntityCounter, 100) },
            { Achievements.ONE_HUNDRED_COMPOSITES, (Achievements.CREATE_A_NEW_COMPOSITE, Settings.CompositeCounter, 100) },
            { Achievements.TEN_MODS_INSTALLED, (Achievements.MOD_INSTALLED, Settings.ModInstalledCounter, 10) },
            { Achievements.TEN_MODS_CREATED, (Achievements.MOD_CREATED, Settings.ModCreatedCounter, 10) },
            { Achievements.TEN_LEVELS_CREATED, (Achievements.NEW_LEVEL_CREATED, Settings.LevelCounter, 10) },
        };

        /// <summary>
        /// Count something done towards the achievement for doing it a number of times: unlocks the achievement for doing it once,
        /// and this one when the count gets there. Counted only that far - the count is for nothing else, and each count writes the
        /// settings file (about 10 ms). Returns the count.
        /// </summary>
        public static int CountTowards(Achievements achievement, int times = 1)
        {
            if (times <= 0 || !_counted.TryGetValue(achievement, out (Achievements first, string setting, int target) counted))
                return 0;
            UnlockAchievement(counted.first);
            int count = SettingsManager.GetInteger(counted.setting);
            if (count < counted.target)
            {
                count = Math.Min(counted.target, count + times);
                SettingsManager.SetInteger(counted.setting, count);
            }
            if (count >= counted.target)
                UnlockAchievement(achievement);
            return count;
        }

        public static void UnlockAchievement(Achievements achievement)
        {
#if SHIP_BUILD
            try
            {
                if (!Initialised)
                    return;

                bool result = SteamUserStats.SetAchievement(achievement.ToString());
                if (result)
                    SteamUserStats.StoreStats();
                else
                    Console.WriteLine("Failed to unlock achievement: " + achievement.ToString());
            }
            catch { }
#endif
        }

        public enum RichPresences
        {
            EditingLevel,

            NO_PRESENCE
        }

        private static RichPresences _currentRP = RichPresences.NO_PRESENCE;
        private static string _currentAI = "";

        public static void UpdatePresence(RichPresences presence, string additionalInfo = "")
        {
#if SHIP_BUILD
            try
            {
                if (!Initialised)
                    return;
                if (presence == _currentRP && additionalInfo == _currentAI)
                    return;

                if (presence == RichPresences.NO_PRESENCE)
                {
                    SteamFriends.ClearRichPresence();
                    return;
                }

                if (additionalInfo != "")
                    SteamFriends.SetRichPresence("AdditionalInfo", additionalInfo);
                SteamFriends.SetRichPresence("steam_display", "#" + presence.ToString());

                _currentRP = presence;
                _currentAI = additionalInfo;
            }
            catch { }
#endif
        }
    }
}
