using CATHODE;
using CATHODE.Scripting;
using CATHODE.Scripting.Internal;
using CathodeLib;
using OpenCAGE.DockPanels;
using OpenCAGE;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OpenCAGE.Scripts
{
    public readonly struct SearchResultTag
    {
        public Entity Entity { get; }
        public Composite Composite { get; }

        public SearchResultTag(Entity entity, Composite composite)
        {
            Entity = entity;
            Composite = composite;
        }
    }

    public static class GlobalEntitySearchHelper
    {
        public static void SetupEntityListColumns(ListView entityList, bool showId)
        {
            bool hasId = entityList.Columns.ContainsKey("ID");
            if (showId && !hasId)
                entityList.Columns.Add(new ColumnHeader() { Name = "ID", Text = "ID", Width = 100 });
            else if (!showId && hasId)
                entityList.Columns.RemoveByKey("ID");
        }

        public static int SearchByName(LevelContent content, string name, ListView entityList, Dictionary<Entity, Composite> entityComposites)
        {
            return SearchByName(content, name, entityList, entityComposites, GlobalEntitySearchScopeSettings.Scope);
        }

        public static int SearchByName(LevelContent content, string name, ListView entityList, Dictionary<Entity, Composite> entityComposites, GlobalEntitySearchScope scope)
        {
            if (string.IsNullOrWhiteSpace(name))
                return 0;

            bool showId = SettingsManager.GetBool(Settings.ShowShortGuids);
            entityComposites.Clear();

            ResultRows rows = new ResultRows(entityList);

            var query = new EditorSearch(name);
            string idSearch = name.Replace("-", "");
            foreach (Composite comp in GetCompositesInScope(content, scope))
            {
                List<Entity> ents = comp.GetEntities().FindAll(o =>
                    query.Matches(content.Level.Commands.Utils.GetEntityName(comp, o))
                    || (showId && idSearch.Length != 0 && o.shortGUID.ToByteString().Replace("-", "").IndexOf(idSearch, StringComparison.OrdinalIgnoreCase) >= 0));

                if (ents.Count == 0)
                    continue;

                rows.StartGroup(comp);
                foreach (Entity ent in ents)
                    rows.Add(content, ent, comp, entityComposites);
            }

            return rows.Fill();
        }

        public static int SearchByFunction(LevelContent content, ShortGuid functionGuid, ListView entityList, Dictionary<Entity, Composite> entityComposites)
        {
            return SearchByFunction(content, functionGuid, entityList, entityComposites, GlobalEntitySearchScopeSettings.Scope);
        }

        public static int SearchByFunction(LevelContent content, ShortGuid functionGuid, ListView entityList, Dictionary<Entity, Composite> entityComposites, GlobalEntitySearchScope scope)
        {
            FunctionType? functionType = functionGuid.IsFunctionType ? functionGuid.AsFunctionType : (FunctionType?)null;
            return SearchByFunction(content, functionType, functionGuid, entityList, entityComposites, scope);
        }

        public static int SearchByFunction(LevelContent content, FunctionType functionType, ListView entityList, Dictionary<Entity, Composite> entityComposites)
        {
            return SearchByFunction(content, functionType, new ShortGuid((uint)functionType), entityList, entityComposites, GlobalEntitySearchScopeSettings.Scope);
        }

        private static int SearchByFunction(LevelContent content, FunctionType? functionType, ShortGuid functionGuid, ListView entityList, Dictionary<Entity, Composite> entityComposites, GlobalEntitySearchScope scope)
        {
            entityComposites.Clear();

            ResultRows rows = new ResultRows(entityList);

            foreach (Composite comp in GetCompositesInScope(content, scope))
            {
                List<FunctionEntity> funcs = comp.functions.FindAll(o =>
                    functionType.HasValue
                        ? o.function.IsFunctionType && o.function.AsFunctionType == functionType.Value
                        : o.function == functionGuid);
                if (funcs.Count == 0)
                    continue;

                rows.StartGroup(comp);
                foreach (FunctionEntity ent in funcs)
                    rows.Add(content, ent, comp, entityComposites);
            }

            return rows.Fill();
        }

        public static int SearchByComposite(LevelContent content, ShortGuid compositeGuid, ListView entityList, Dictionary<Entity, Composite> entityComposites)
        {
            return SearchByComposite(content, compositeGuid, entityList, entityComposites, GlobalEntitySearchScopeSettings.Scope);
        }

        public static int SearchByComposite(LevelContent content, ShortGuid compositeGuid, ListView entityList, Dictionary<Entity, Composite> entityComposites, GlobalEntitySearchScope scope)
        {
            entityComposites.Clear();

            ResultRows rows = new ResultRows(entityList);

            foreach (Composite comp in GetCompositesInScope(content, scope))
            {
                List<FunctionEntity> funcs = comp.functions.FindAll(o => o.function == compositeGuid);
                if (funcs.Count == 0)
                    continue;

                rows.StartGroup(comp);
                foreach (FunctionEntity ent in funcs)
                    rows.Add(content, ent, comp, entityComposites);
            }

            return rows.Fill();
        }

        /* A search's rows, made before any go in: then the groups, and all the rows, are each added to the list in one go.
           Added a group and its rows at a time, a few thousand results took longer to fill, and twice as long again to
           empty for the next search - which a scope following the open composite runs for every composite opened. */
        private sealed class ResultRows
        {
            private readonly ListView _list;
            private readonly List<ListViewGroup> _groups = new List<ListViewGroup>();
            private readonly List<ListViewItem> _items = new List<ListViewItem>();
            private ListViewGroup _group;

            public ResultRows(ListView list)
            {
                _list = list;
                _list.BeginUpdate();
                ClearResultList(_list);
            }

            public void StartGroup(Composite comp)
            {
                _group = new ListViewGroup() { Header = comp.name };
                _groups.Add(_group);
            }

            public void Add(LevelContent content, Entity ent, Composite comp, Dictionary<Entity, Composite> entityComposites)
            {
                ListViewItem item = (ListViewItem)content.GenerateListViewItem(ent, comp).Clone();
                item.Tag = new SearchResultTag(ent, comp);
                item.Group = _group;
                item.ImageIndex = EditorUtils.GetIndexesForListViewItem(ent, comp, content.Level.Commands).Item1;
                _items.Add(item);
                entityComposites.Add(ent, comp);
            }

            public int Fill()
            {
                _list.Groups.AddRange(_groups.ToArray());
                _list.Items.AddRange(_items.ToArray());
                _list.EndUpdate();
                return _list.Items.Count;
            }
        }

        /* Empties a list of results and their groups. Group view is off while the rows go: the list ends the same either
           way (the framework turns the native group view off once the last group has gone), but thousands of rows are
           deleted in about half the time when the native list isn't keeping its groups up to date as each one goes. */
        public static void ClearResultList(ListView entityList)
        {
            bool showGroups = entityList.ShowGroups;
            if (showGroups && entityList.Items.Count != 0)
                entityList.ShowGroups = false;
            entityList.Items.Clear();
            entityList.Groups.Clear();
            entityList.ShowGroups = showGroups;
        }

        public static void JumpToSelectedEntity(ListView entityList, Dictionary<Entity, Composite> entityComposites)
        {
            JumpToSelectedEntity(entityList, entityComposites, GlobalEntitySearchScopeSettings.Scope);
        }

        public static void JumpToSelectedEntity(ListView entityList, Dictionary<Entity, Composite> entityComposites, GlobalEntitySearchScope scope)
        {
            if (entityList.SelectedItems.Count == 0)
                return;

            if (!TryResolveSelectedSearchResult(entityList.SelectedItems[0].Tag, entityComposites, out Entity selected, out Composite composite))
                return;

            JumpToEntity(selected, composite, scope);
        }

        /// <summary>
        /// Navigates the editor to the given entity within the given composite, honouring the search
        /// scope so that "current" / "current and nested" / "root and nested" jumps stay inside the
        /// relevant hierarchy (drilling down through composite instances) instead of re-opening the
        /// composite at the root.
        /// </summary>
        public static void JumpToEntity(Entity selected, Composite composite, GlobalEntitySearchScope scope)
        {
            if (selected == null || composite == null)
                return;

            CompositeDisplay display = Singleton.Editor?.CompositeDisplay;
            Composite displayedComposite = display?.Populated == true ? display.Composite : null;
            Commands commands = Singleton.Editor?.CompositeBrowser?.Content?.Level?.Commands;

            if (scope == GlobalEntitySearchScope.CurrentComposite
                && displayedComposite != null)
            {
                if (composite.shortGUID == displayedComposite.shortGUID)
                {
                    display.LoadEntity(selected, true);
                    return;
                }

                Singleton.Editor?.CompositeBrowser?.LoadCompositeAndEntity(composite, selected);
                return;
            }

            //Where the hierarchy is entered (kept, so the breadcrumb stays as it is), the steps already taken from there, and the
            //composite the result is looked for under: for "current and nested" that is the composite on show, so the jump carries
            //on down from where the user is standing
            Composite nestedEntry = null;
            Composite searchRoot = null;
            List<uint> pathGuids = new List<uint>();
            if (scope == GlobalEntitySearchScope.CurrentCompositeAndNested && displayedComposite != null)
            {
                nestedEntry = GetHierarchyEntryComposite(display, displayedComposite);
                searchRoot = displayedComposite;
                if (display.Path?.AllEntities != null && nestedEntry != displayedComposite)
                    foreach (Entity step in display.Path.AllEntities)
                        pathGuids.Add(step.shortGUID.AsUInt32);
            }
            else if (scope == GlobalEntitySearchScope.RootCompositeAndNested && commands?.EntryPoints != null && commands.EntryPoints.Length > 0)
            {
                nestedEntry = commands.EntryPoints[0];
                searchRoot = nestedEntry;
            }

            if (nestedEntry != null && commands != null && display != null)
            {
                if (!IsHierarchyEntryReachable(display, nestedEntry))
                {
                    display = Singleton.Editor?.CompositeBrowser?.LoadComposite(nestedEntry);
                    if (display == null)
                    {
                        Singleton.Editor?.CompositeBrowser?.LoadCompositeAndEntity(composite, selected);
                        return;
                    }
                }

                if (composite.shortGUID != searchRoot.shortGUID)
                {
                    if (!TryFindCompositeInstancePath(searchRoot, composite, commands, out List<Entity> instancePath))
                    {
                        Singleton.Editor?.CompositeBrowser?.LoadCompositeAndEntity(composite, selected);
                        return;
                    }

                    foreach (Entity stepEntity in instancePath)
                        pathGuids.Add(stepEntity.shortGUID.AsUInt32);
                }

                pathGuids.Add(selected.shortGUID.AsUInt32);

                if (display.ApplyViewerSelectionPath(
                    nestedEntry,
                    pathGuids,
                    selectLeafEntity: true,
                    entity => GetChildCompositeForSearch(entity, commands)))
                {
                    return;
                }

                if (display.TrySelectLeafEntityInCurrentComposite(pathGuids))
                    return;
            }

            Singleton.Editor?.CompositeBrowser?.LoadCompositeAndEntity(composite, selected);
        }

        public static bool ShouldRefreshSearchForCompositeChange(GlobalEntitySearchScope scope)
        {
            return scope == GlobalEntitySearchScope.CurrentComposite
                || scope == GlobalEntitySearchScope.CurrentCompositeAndNested;
        }

        private static bool TryResolveSelectedSearchResult(
            object tag,
            Dictionary<Entity, Composite> entityComposites,
            out Entity selected,
            out Composite composite)
        {
            selected = null;
            composite = null;

            if (tag is SearchResultTag searchResult)
            {
                selected = searchResult.Entity;
                composite = searchResult.Composite;
                return selected != null && composite != null;
            }

            selected = tag as Entity;
            if (!TryResolveEntityComposite(selected, entityComposites, out composite))
                return false;

            return true;
        }

        private static Composite GetHierarchyEntryComposite(CompositeDisplay display, Composite currentComposite)
        {
            if (display?.Path?.AllComposites != null && display.Path.AllComposites.Count > 0)
                return display.Path.AllComposites[0];
            return currentComposite;
        }

        /// <summary>
        /// The composite on show - after stepping into instances, the one stepped into, not the one first opened from the
        /// browser. This is the shared definition of "current composite" for the search scopes and find references.
        /// </summary>
        public static Composite GetCurrentComposite()
        {
            CompositeDisplay display = Singleton.Editor?.CompositeDisplay;
            if (display == null || !display.Populated)
                return null;
            return display.Composite;
        }

        /// <summary>
        /// Returns the set of composite IDs that fall within the given search scope, relative to the
        /// active hierarchy root. Useful for callers that need to filter their own iteration by scope.
        /// </summary>
        public static HashSet<ShortGuid> GetScopedCompositeGuids(LevelContent content, GlobalEntitySearchScope scope)
        {
            HashSet<ShortGuid> guids = new HashSet<ShortGuid>();
            foreach (Composite comp in GetCompositesInScope(content, scope))
            {
                if (comp != null)
                    guids.Add(comp.shortGUID);
            }
            return guids;
        }

        private static bool IsHierarchyEntryReachable(CompositeDisplay display, Composite entryComposite)
        {
            if (display == null || entryComposite == null || !display.Populated)
                return false;

            if (display.Composite?.shortGUID == entryComposite.shortGUID)
                return true;

            if (display.Path?.AllComposites == null)
                return false;

            foreach (Composite composite in display.Path.AllComposites)
            {
                if (composite.shortGUID == entryComposite.shortGUID)
                    return true;
            }

            return false;
        }

        private static bool TryResolveEntityComposite(Entity selected, Dictionary<Entity, Composite> entityComposites, out Composite composite)
        {
            composite = null;
            if (selected == null || entityComposites == null)
                return false;

            if (entityComposites.TryGetValue(selected, out composite))
                return true;

            foreach (KeyValuePair<Entity, Composite> pair in entityComposites)
            {
                if (pair.Key?.shortGUID == selected.shortGUID)
                {
                    composite = pair.Value;
                    return true;
                }
            }

            return false;
        }

        private static Composite GetChildCompositeForSearch(Entity entity, Commands commands)
        {
            if (entity == null || entity.variant != EntityVariant.FUNCTION || commands == null)
                return null;

            FunctionEntity function = (FunctionEntity)entity;
            if (function.function.IsFunctionType)
                return null;

            return commands.GetComposite(function.function);
        }

        private static IEnumerable<Composite> GetCompositesInScope(LevelContent content, GlobalEntitySearchScope scope)
        {
            if (content?.Level?.Commands == null)
                yield break;

            Composite currentComposite = GetCurrentComposite();

            if (scope == GlobalEntitySearchScope.AllComposites || currentComposite == null && scope != GlobalEntitySearchScope.RootCompositeAndNested)
            {
                foreach (Composite comp in content.Level.Commands.Entries)
                    yield return comp;
                yield break;
            }

            if (scope == GlobalEntitySearchScope.CurrentComposite)
            {
                yield return currentComposite;
                yield break;
            }

            Composite nestedRoot = null;
            if (scope == GlobalEntitySearchScope.CurrentCompositeAndNested)
                nestedRoot = currentComposite;
            else if (scope == GlobalEntitySearchScope.RootCompositeAndNested)
            {
                if (content.Level.Commands.EntryPoints != null && content.Level.Commands.EntryPoints.Length > 0)
                    nestedRoot = content.Level.Commands.EntryPoints[0];
            }

            if (nestedRoot == null)
            {
                foreach (Composite comp in content.Level.Commands.Entries)
                    yield return comp;
                yield break;
            }

            HashSet<ShortGuid> visited = new HashSet<ShortGuid>();
            foreach (Composite comp in CollectNestedComposites(nestedRoot, content.Level.Commands, visited))
                yield return comp;
        }

        private static List<Composite> CollectNestedComposites(Composite root, Commands commands, HashSet<ShortGuid> visited)
        {
            List<Composite> composites = new List<Composite>();
            CollectNestedCompositesRecursive(root, commands, visited, composites);
            return composites;
        }

        private static void CollectNestedCompositesRecursive(Composite composite, Commands commands, HashSet<ShortGuid> visited, List<Composite> composites)
        {
            if (composite == null || !visited.Add(composite.shortGUID))
                return;

            composites.Add(composite);

            foreach (FunctionEntity function in composite.functions)
            {
                if (function.function.IsFunctionType)
                    continue;

                Composite child = commands.GetComposite(function.function);
                if (child != null)
                    CollectNestedCompositesRecursive(child, commands, visited, composites);
            }
        }

        private static bool TryFindCompositeInstancePath(Composite start, Composite target, Commands commands, out List<Entity> instancePath)
        {
            instancePath = null;
            if (start == null || target == null)
                return false;

            if (start.shortGUID == target.shortGUID)
            {
                instancePath = new List<Entity>();
                return true;
            }

            Queue<(Composite composite, List<Entity> path)> queue = new Queue<(Composite, List<Entity>)>();
            HashSet<ShortGuid> visited = new HashSet<ShortGuid>();
            queue.Enqueue((start, new List<Entity>()));
            visited.Add(start.shortGUID);

            while (queue.Count > 0)
            {
                (Composite composite, List<Entity> path) = queue.Dequeue();
                foreach (FunctionEntity function in composite.functions)
                {
                    if (function.function.IsFunctionType)
                        continue;

                    Composite child = commands.GetComposite(function.function);
                    if (child == null)
                        continue;

                    List<Entity> newPath = new List<Entity>(path) { function };
                    if (child.shortGUID == target.shortGUID)
                    {
                        instancePath = newPath;
                        return true;
                    }

                    if (visited.Add(child.shortGUID))
                        queue.Enqueue((child, newPath));
                }
            }

            return false;
        }
    }
}
