using CATHODE;
using CATHODE.Scripting;
using CATHODE.Scripting.Internal;
using CathodeLib;
using OpenCAGE.DockPanels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using static CathodeLib.CathodeEnumTable;

namespace OpenCAGE
{
    /// <summary>
    /// Wraps an Entity for display in the inspector's parameter grid, exposing its visible parameters
    /// as PropertyDescriptors. One proxy per entity - the PropertyGrid merges same-named rows when
    /// multiple proxies are selected, which is what powers multi-entity editing.
    /// </summary>
    public class EntityParameterProxy : ICustomTypeDescriptor
    {
        //VECTOR parameters that represent colours (shown with a colour picker) - keep in sync with the legacy inspector list
        private static readonly HashSet<string> _colourParams = new HashSet<string>()
        {
            "AMBIENT_LIGHTING_COLOUR", "COLOUR_TINT_START", "COLOUR_TINT_MID", "COLOUR_TINT_END",
            "COLOUR_TINT", "COLOUR_TINT_OUTER", "DEPTH_INTERSECT_COLOUR_VALUE", "DEPTH_INTERSECT_INITIAL_COLOUR",
            "DEPTH_INTERSECT_MIDPOINT_COLOUR", "DEPTH_INTERSECT_END_COLOUR", "DEPTH_FOG_INITIAL_COLOUR",
            "DEPTH_FOG_MIDPOINT_COLOUR", "DEPTH_FOG_END_COLOUR", "ColourFactor", "lens_flare_colour",
            "light_shaft_colour", "initial_colour", "near_colour", "far_colour", "colour", "Colour"
        };

        /// <summary>Whether a vector parameter of this name is shown as a colour whatever it is on (see also ColourParameters).</summary>
        public static bool IsColourName(string name) => _colourParams.Contains(name);

        public Entity Entity { get; }
        public Composite Composite { get; }
        public LevelContent Content { get; }
        public ParameterGridPanel Host { get; }

        private PropertyDescriptorCollection _properties;

        //Parameter context highlights: params fed by flowgraph links (blue), params overridden by
        //aliases (orange), and params a CAGEAnimation drives (purple)
        private readonly HashSet<ShortGuid> _linkedInputParams = new HashSet<ShortGuid>();
        //Show Aliases can still find overrides on other placements. Only this
        //placement supplies values. Proxies remain runtime-dependent highlights.
        private readonly HashSet<ShortGuid> _referencedParams = new HashSet<ShortGuid>();
        private readonly HashSet<ShortGuid> _proxyOverrides = new HashSet<ShortGuid>();
        private Dictionary<ShortGuid, InstanceOverride> _instanceOverrides;

        internal bool HasOverrideReference(ShortGuid name) => _referencedParams.Contains(name) || _proxyOverrides.Contains(name);
        private readonly HashSet<ShortGuid> _animatedParams = new HashSet<ShortGuid>();
        private bool _statusesComputed = false;

        public EntityParameterProxy(ParameterGridPanel host, Entity entity, Composite composite, LevelContent content)
        {
            Host = host;
            Entity = entity;
            Composite = composite;
            Content = content;
        }

        /* Force parameter rows to be rebuilt on next access */
        public void InvalidateProperties()
        {
            _properties = null;
            _statusesComputed = false;
        }

        /* Find this proxy's descriptor for a parameter by display name */
        public ParameterGridDescriptor GetParameterDescriptor(string name)
        {
            return GetProperties().Find(name, false) as ParameterGridDescriptor;
        }

        /* Contextual status for a parameter, used to colour its row in the grid (not shown in multi-edit) */
        public ParameterStatus GetParameterStatus(ShortGuid parameter)
        {
            if (Host == null || Host.IsMultiEditing)
                return ParameterStatus.None;
            if (!_statusesComputed)
                RefreshParameterStatuses();

            //An animated parameter is overwritten outright while the animation runs, so it is the most
            //that can be said about a row - it wins over both of the others
            if (_animatedParams.Contains(parameter))
                return ParameterStatus.Animated;

            //On an alias, rows with a real override are orange - virtual rows just show the target's value, and so
            //does an empty name row (the alias shows the name it inherits). The same rule decides bold.
            if (Entity.variant == EntityVariant.ALIAS)
                return _instanceOverrides?.ContainsKey(parameter) == true || ParameterGridDescriptor.IsModified(Composite, Entity, parameter) ? ParameterStatus.AliasOverride : ParameterStatus.None;

            //A proxy's rows for the entity it stands for go the same way: what it carries overrides that entity (issue 742)
            if (ProxyParameters.IsOverride(Entity, parameter))
            {
                if (_linkedInputParams.Contains(parameter))
                    return ParameterStatus.LinkedInput;
                return ParameterGridDescriptor.IsModified(Composite, Entity, parameter) ? ParameterStatus.AliasOverride : ParameterStatus.None;
            }

            //A flowgraph-fed pin means the inspector value is ignored entirely, so it wins over alias overrides
            if (_linkedInputParams.Contains(parameter))
                return ParameterStatus.LinkedInput;
            if (_instanceOverrides?.ContainsKey(parameter) == true || _proxyOverrides.Contains(parameter))
                return ParameterStatus.AliasOverride;

            return ParameterStatus.None;
        }

        /* Recompute the linked-pin highlight state (called live as flowgraph connections change).
           Returns true if the set of linked parameters actually changed. */
        public bool RefreshLinkedPinStatuses()
        {
            HashSet<ShortGuid> previous = new HashSet<ShortGuid>(_linkedInputParams);

            _linkedInputParams.Clear();
            if (Host == null || Host.IsMultiEditing || Entity == null || Composite == null)
                return previous.Count != 0;

            //Live flowgraph state reflects connections the user is making right now - but pages are
            //built lazily, so if this entity has no nodes on any built page yet, fall back to the
            //loaded entity links instead (otherwise vanilla links would never highlight)
            CompositeDisplay display = Host.Inspector?.CompositeDisplay;
            if (display != null && display.SupportsFlowgraphs && display.AnyFlowgraphsContainEntity(Entity))
            {
                display.CollectConnectedInputPins(Entity, _linkedInputParams);
            }
            else
            {
                foreach (Entity ent in Composite.GetEntities())
                {
                    foreach (EntityConnector link in ent.childLinks)
                    {
                        if (link.linkedEntityID == Entity.shortGUID)
                            _linkedInputParams.Add(link.linkedParamID);
                    }
                }
            }

            return !previous.SetEquals(_linkedInputParams);
        }

        /* Recompute which parameters a CAGEAnimation drives on THIS instance of the entity - the same
           entity in another placement of its composite can be animated by something else, or by
           nothing. Returns true if the set actually changed. */
        public bool RefreshAnimatedStatuses()
        {
            HashSet<ShortGuid> previous = new HashSet<ShortGuid>(_animatedParams);

            _animatedParams.Clear();
            if (Host == null || Host.IsMultiEditing || Entity == null || Composite == null)
                return previous.Count != 0;

            EntityInspector inspector = Host.Inspector;
            Commands commands = Content?.Level?.Commands;
            if (inspector == null || commands == null)
                return previous.Count != 0;

            List<uint> instancePath = inspector.InstancePathFor(Entity);
            HashSet<uint> driven = CageAnimationDrivers
                .For(commands, inspector.HierarchyRootComposite ?? Composite)
                .DrivenParameters(instancePath);
            if (driven != null)
            {
                foreach (uint parameter in driven)
                    _animatedParams.Add(new ShortGuid(parameter));
            }

            return !previous.SetEquals(_animatedParams);
        }

        //An alias is relative to the composite holding it. Match every placement from
        //there down, not just the final entity (shared by all instances of its composite).
        internal static Dictionary<ShortGuid, Dictionary<ShortGuid, InstanceOverride>> InstanceOverrides(
            CompositePath path, Composite current, IEnumerable<Entity> selection)
        {
            var result = new Dictionary<ShortGuid, Dictionary<ShortGuid, InstanceOverride>>();
            if (path == null || current == null)
                return result;
            //A pasted reference has its own ID, but its virtual rows describe the
            //same target as the ancestor alias. Match the remaining path as well.
            var references = new List<AliasEntity>();
            foreach (Entity target in selection)
            {
                if (target == null || target is ProxyEntity) continue;
                if (target is AliasEntity reference)
                {
                    if (PathLength(reference.alias?.path) == 0) continue;
                    references.Add(reference);
                }
                result[target.shortGUID] = new Dictionary<ShortGuid, InstanceOverride>();
            }
            if (result.Count == 0)
                return result;

            //CathodeLib applies local aliases before inherited ones. Walk from the
            //outside in and take the first value for each parameter independently.
            List<CompositePath.CompAndEnt> steps = path.GetPathRich(current);
            for (int depth = 0; depth < steps.Count; depth++)
            {
                Composite holder = steps[depth].Composite;
                foreach (AliasEntity alias in holder.aliases)
                {
                    ShortGuid[] ids = alias.alias?.path;
                    if (ids == null || alias.parameters.Count == 0)
                        continue;
                    int length = PathLength(ids);
                    int prefix = steps.Count - depth - 1;
                    if (length <= prefix) continue;
                    int index = 0;
                    while (index < prefix && ids[index] == steps[depth + index].Entity.shortGUID)
                        index++;
                    if (index != prefix) continue;

                    void AddValues(Dictionary<ShortGuid, InstanceOverride> values, AliasEntity reference)
                    {
                        foreach (Parameter parameter in alias.parameters)
                        {
                            if (parameter?.content == null || values.ContainsKey(parameter.name)
                                || !ParameterGridDescriptor.IsModified(holder, alias, parameter.name))
                                continue;
                            //Keep the definition editable, including its own name.
                            if (reference != null && (parameter.name == ShortGuids.name || reference.GetParameter(parameter.name) != null))
                                continue;
                            values.Add(parameter.name, new InstanceOverride(holder, depth, alias, parameter));
                        }
                    }

                    if (length == prefix + 1 && result.TryGetValue(ids[prefix], out var direct))
                        AddValues(direct, null);
                    if (prefix == 0) continue;
                    foreach (AliasEntity reference in references)
                    {
                        ShortGuid[] suffix = reference.alias.path;
                        if (length - prefix != PathLength(suffix)) continue;
                        int i = 0;
                        while (i < length - prefix && ids[prefix + i] == suffix[i]) i++;
                        if (i == length - prefix)
                            AddValues(result[reference.shortGUID], reference);
                    }
                }
            }
            return result;
        }

        private static int PathLength(ShortGuid[] ids)
        {
            int length = ids?.Length ?? 0;
            return length > 0 && ids[length - 1] == ShortGuid.Invalid ? length - 1 : length;
        }

        /* Recompute all contextual statuses (linked pins + alias overrides + animated) */
        public void RefreshParameterStatuses()
        {
            _statusesComputed = true;
            RefreshLinkedPinStatuses();
            RefreshAnimatedStatuses();

            _referencedParams.Clear();
            _proxyOverrides.Clear();
            _instanceOverrides = Host?.OverridesFor(Entity);
            if (Host == null || Host.IsMultiEditing || Entity == null || Composite == null)
                return;
            if (Entity.variant == EntityVariant.ALIAS)
                return;

            Commands commands = Content?.Level?.Commands;
            if (commands?.Utils == null)
                return;

            foreach (Composite composite in commands.Entries)
            {
                foreach (AliasEntity alias in composite.aliases)
                {
                    if (alias.alias?.path == null || alias.parameters.Count == 0)
                        continue;
                    //Fast pre-filter on the pointed entity ID before doing the full resolution walk
                    if (alias.alias.GetPointedEntityID() != Entity.shortGUID)
                        continue;
                    (Composite resolvedComposite, Entity resolvedEntity) = commands.Utils.GetResolvedTarget(commands.Utils.ResolveAlias(alias, composite));
                    if (resolvedEntity != Entity)
                        continue;

                    //Only what the alias really overrides: the empty name row the inspector gives an alias it shows isn't
                    foreach (Parameter parameter in alias.parameters)
                        if (parameter?.content != null && ParameterGridDescriptor.IsModified(composite, alias, parameter.name))
                            _referencedParams.Add(parameter.name);
                }

                //An enabled proxy applies what it carries to this entity too (issue 742): those rows are overridden elsewhere as well
                foreach (ProxyEntity proxy in composite.proxies)
                {
                    if (proxy.parameters.Count == 0 || proxy.proxy?.GetPointedEntityID() != Entity.shortGUID)
                        continue;
                    (Composite resolvedComposite, Entity resolvedEntity) = commands.Utils.GetResolvedTarget(commands.Utils.ResolveProxy(proxy));
                    if (resolvedEntity != Entity)
                        continue;
                    foreach (Parameter parameter in proxy.parameters)
                        if (parameter?.content != null && ProxyParameters.IsOverride(proxy, parameter.name))
                            _proxyOverrides.Add(parameter.name);
                }
            }
        }

        private PropertyDescriptorCollection GetProperties()
        {
            if (_properties == null)
            {
                /* The PropertyGrid catches whatever this throws and shows an empty grid without a word
                   (issue 677: every alias to an inspected entity lost its rows to one parameter that
                   could not be copied), so say what went wrong somewhere it can be found */
                try
                {
                    _properties = BuildProperties();
                }
                catch (Exception ex)
                {
                    Debug.Log("Parameter Grid", "Failed to build the parameter rows for " + (Entity?.shortGUID.ToByteString() ?? "null") + ": " + ex);
                    _properties = new PropertyDescriptorCollection(new PropertyDescriptor[0], true);
                }
            }
            return _properties;
        }

        private PropertyDescriptorCollection BuildProperties()
        {
            List<PropertyDescriptor> descriptors = new List<PropertyDescriptor>();
            Commands commands = Content?.Level?.Commands;
            if (commands?.Utils == null || Composite == null || Entity == null)
                return new PropertyDescriptorCollection(descriptors.ToArray(), true);

            //Figure out what parameters we should show - input/output pin values are 'delay' values
            //for flowgraph pins, not actual parameters
            bool filterParams = Host != null && Host.FilterPinParameters;
            HashSet<ShortGuid> visibleParams = new HashSet<ShortGuid>();
            Dictionary<ShortGuid, ParameterVariant> parameterVariants = new Dictionary<ShortGuid, ParameterVariant>();
            foreach ((ShortGuid, ParameterVariant, DataType) parameter in commands.Utils.GetAllParameters(Entity, Composite))
            {
                if (!parameterVariants.ContainsKey(parameter.Item1))
                    parameterVariants.Add(parameter.Item1, parameter.Item2);

                switch (parameter.Item2)
                {
                    case ParameterVariant.INTERNAL: //NOTE: still showing internal until values are handled better (resources, spline points, etc)
                    case ParameterVariant.INPUT_PIN:
                    case ParameterVariant.PARAMETER:
                    case ParameterVariant.STATE_PARAMETER:
                        visibleParams.Add(parameter.Item1);
                        break;
                }
            }
            HashSet<ShortGuid> dynamicPinParams = NodeUtils.GetDynamicPinParameters(Entity, Composite, commands);

            //A dead proxy (see CommandsUtils.IsDeadProxy) to a composite this level does not have is known
            //only by ProxyInterface: what it carries itself is the rest of what there is to show. An alias
            //that resolves to nothing has only its own overrides, and they need showing to be cleared.
            bool unresolvable = (Entity is ProxyEntity deadProxy && commands.Utils.IsDeadProxy(deadProxy))
                || (Entity is AliasEntity deadAlias && !commands.Utils.CouldResolve(commands.Utils.ResolveAlias(deadAlias, Composite)));
            if (unresolvable)
            {
                foreach (Parameter carried in Entity.parameters)
                {
                    if (carried == null)
                        continue;
                    visibleParams.Add(carried.name);
                    if (!parameterVariants.ContainsKey(carried.name))
                        parameterVariants.Add(carried.name, carried.variant);
                }
            }

            //'name' is the entity's name - always editable, on every named entity type
            visibleParams.Add(ShortGuids.name);
            dynamicPinParams.Remove(ShortGuids.name);
            EnsureNameParameter();

            //Statuses drive the row highlights, and the linked set below, so resolve them up front
            RefreshParameterStatuses();
            EnsureRowsForLinkedParameters(commands, visibleParams, dynamicPinParams, parameterVariants);

            List<Parameter> displayParameters;
            if (Entity.variant == EntityVariant.ALIAS || Entity.variant == EntityVariant.PROXY)
            {
                //Aliases and proxies display the pointed-to entity's full parameter set: rows without an override are
                //"virtual" (showing the target's value) and become real overrides the moment they're edited
                displayParameters = BuildAliasParameterList(commands);
            }
            else
            {
                Entity.parameters = Entity.parameters.OrderBy(o => o.name.ToString()).ToList();
                displayParameters = Entity.parameters;
            }

            //An alias can supply a value the base entity doesn't store. Show it
            //without adding a parameter to the shared definition.
            if (_instanceOverrides != null && _instanceOverrides.Count != 0 && !Host.IsMultiEditing)
            {
                displayParameters = new List<Parameter>(displayParameters);
                foreach (InstanceOverride source in _instanceOverrides.Values)
                    if (!displayParameters.Any(p => p?.name == source.Value.name) && GetParameterStatus(source.Value.name) == ParameterStatus.AliasOverride)
                        displayParameters.Add(source.Value);
            }

            Dictionary<ShortGuid, string> parameterGroups = ParameterGroupProvider.HasGroups(Entity)
                ? ParameterGroupProvider.GetGroups(Entity, Composite, commands)
                : null;
            for (int i = 0; i < displayParameters.Count; i++)
            {
                Parameter parameter = displayParameters[i];
                if (parameter?.content == null)
                    continue;
                if (EntityParameterVisibility.IsHiddenFromEditor(Entity, parameter.name))
                    continue;
                if (filterParams && (!visibleParams.Contains(parameter.name) || dynamicPinParams.Contains(parameter.name)))
                    continue;

                //"resource" is always edited via the Resources button
                if (parameter.name == ShortGuids.resource && parameter.content.dataType == DataType.RESOURCE)
                    continue;

                //A row that cannot be built is left out, not the whole grid
                try
                {
                    //Keep the stored parameter untouched. Descriptor construction can normalise
                    //the type of a texture or mapping, so give it its own display parameter.
                    if (_instanceOverrides != null && _instanceOverrides.TryGetValue(parameter.name, out InstanceOverride source))
                    {
                        //A merged property edits every member. Leave it out if any
                        //member would write through an override to the shared base.
                        if (Host.IsMultiEditing) continue;
                        if (GetParameterStatus(parameter.name) == ParameterStatus.AliasOverride)
                        {
                            var shown = new Parameter(parameter.name, source.Value.content, parameter.variant);
                            var value = CreateDescriptor(shown, parameterGroups, commands);
                            descriptors.Add(new InstanceOverrideDescriptor(value, source));
                            continue;
                        }
                    }

                    //Use our metadata to update any wrongly typed cEnumStrings to get the nice UI
                    if (parameter.content.dataType == DataType.STRING)
                    {
                        ParameterData data = commands.Utils.CreateDefaultParameterData(Entity, Composite, parameter.name);
                        if (data != null && data.dataType == DataType.ENUM_STRING)
                        {
                            ((cEnumString)data).value = ((cString)parameter.content).value;
                            parameter.content = data;
                        }
                    }

                    PropertyDescriptor descriptor = CreateDescriptor(parameter, parameterGroups, commands);
                    if (descriptor != null)
                        descriptors.Add(descriptor);
                }
                catch (Exception ex)
                {
                    Debug.Log("Parameter Grid", "Could not show parameter " + parameter.name + " on " + Entity.shortGUID.ToByteString() + ": " + ex.Message);
                }
            }

            return new PropertyDescriptorCollection(descriptors.ToArray(), true);
        }

        /// <summary>
        /// The name an alias/proxy inherits from the entity it points at (null when it has no name to inherit).
        /// </summary>
        public string GetInheritedName()
        {
            if (Entity.variant != EntityVariant.ALIAS && Entity.variant != EntityVariant.PROXY)
                return null;

            Commands commands = Content?.Level?.Commands;
            if (commands?.Utils == null || Composite == null)
                return null;

            string resolved = commands.Utils.GetEntityName(Composite, Entity);
            //GetEntityName falls back to the GUID when nothing is named - don't show that as a name
            if (string.IsNullOrEmpty(resolved) || resolved == Entity.shortGUID.ToByteString())
                return null;
            return resolved;
        }

        /// <summary>
        /// Entity names live in a 'name' parameter, so make sure there's always a row to edit - an empty one
        /// for entities that have no name yet. Variables are excluded: their name is their ShortGuid (the pin name).
        /// </summary>
        private void EnsureNameParameter()
        {
            if (Entity.variant == EntityVariant.VARIABLE)
                return;
            if (Entity.GetParameter(ShortGuids.name) != null)
                return;

            Entity.AddParameter(ShortGuids.name, new cString(""), ParameterVariant.PARAMETER);
        }

        /// <summary>
        /// A parameter fed by a flowgraph link usually has no value stored on the entity (the link supplies it),
        /// so it would have no row to highlight blue. Add the missing rows from defaults for linked parameters
        /// that are genuine data parameters - method/logic pins (trigger etc.) are deliberately excluded, as
        /// they aren't editable values.
        /// </summary>
        private void EnsureRowsForLinkedParameters(Commands commands, HashSet<ShortGuid> visibleParams,
            HashSet<ShortGuid> dynamicPinParams, Dictionary<ShortGuid, ParameterVariant> parameterVariants)
        {
            //Not on an alias or proxy: a row added there is an override of the entity it points at (issue 742)
            if (_linkedInputParams.Count == 0 || Entity.variant == EntityVariant.ALIAS || Entity.variant == EntityVariant.PROXY)
                return;

            foreach (ShortGuid linkedParam in _linkedInputParams)
            {
                if (!visibleParams.Contains(linkedParam) || dynamicPinParams.Contains(linkedParam))
                    continue;
                if (Entity.GetParameter(linkedParam) != null)
                    continue;
                if (EntityParameterVisibility.IsHiddenFromEditor(Entity, linkedParam))
                    continue;

                ParameterData defaultData = commands.Utils.CreateDefaultParameterData(Entity, Composite, linkedParam);
                if (defaultData == null)
                    continue;

                ParameterVariant variant = parameterVariants.TryGetValue(linkedParam, out ParameterVariant found)
                    ? found : ParameterVariant.PARAMETER;
                Entity.parameters.Add(new Parameter(linkedParam, defaultData, variant));
            }
        }

        /* The alias's (or proxy's) own overrides plus virtual rows for every other parameter on the resolved target. A proxy's
           own ProxyInterface parameters are its own rows, never the target's. */
        private List<Parameter> BuildAliasParameterList(Commands commands)
        {
            List<Parameter> result = new List<Parameter>(Entity.parameters);

            (Composite targetComposite, Entity targetEntity) = Entity is ProxyEntity pointer
                ? commands.Utils.GetResolvedTarget(commands.Utils.ResolveProxy(pointer))
                : commands.Utils.GetResolvedTarget(commands.Utils.ResolveAlias((AliasEntity)Entity, Composite));
            if (targetEntity != null && targetComposite != null)
            {
#if AUTO_POPULATE_PARAMS
                //Make sure the target carries its full default set so the alias shows everything available
                DockPanels.EntityInspector.EnsureDefaultsApplied(targetEntity, targetComposite, Content);
#endif
                foreach (Parameter targetParameter in targetEntity.parameters)
                {
                    if (targetParameter?.content == null)
                        continue;
                    if (targetParameter.name == ShortGuids.name)
                        continue; //the alias has its own name row - blank there means "inherit the target's name"
                    if (Entity is ProxyEntity && ProxyParameters.IsOwn(targetParameter.name))
                        continue; //a proxy's reference and delete_me are its own
                    if (Entity.GetParameter(targetParameter.name) != null)
                        continue; //an override exists - show that instead

                    //A value that cannot be copied gets no virtual row; the rest of the target still shows
                    try
                    {
                        result.Add(new Parameter(targetParameter.name, (ParameterData)targetParameter.content.Clone(), targetParameter.variant));
                    }
                    catch (Exception ex)
                    {
                        Debug.Log("Parameter Grid", "Could not copy " + targetParameter.name + " from " + targetEntity.shortGUID.ToByteString() + " for alias " + Entity.shortGUID.ToByteString() + ": " + ex.Message);
                    }
                }
            }

            return result.OrderBy(o => o.name.ToString()).ToList();
        }

        private ParameterGridDescriptor CreateDescriptor(Parameter parameter, Dictionary<ShortGuid, string> parameterGroups, Commands commands)
        {
            string paramName = parameter.name.ToString();
            Attribute[] attributes = BuildAttributes(parameter, parameterGroups);

            //The entity name - aliases/proxies show the name they inherit when they have none of their own
            if (parameter.name == ShortGuids.name)
                return new NameParameterDescriptor(this, parameter, paramName, attributes);

            //HACK: We handle composite material mappings as a special type!
            if (paramName == "mapping")
            {
                if (parameter.content.dataType != DataType.RESOURCE)
                    parameter.content = new cResource(null, ShortGuid.Invalid);
                return new MappingParameterDescriptor(this, parameter, paramName, attributes);
            }
            if (Entity is FunctionEntity function)
            {
                if (function.function == FunctionType.SwitchLevel && parameter.content is cString &&
                    string.Equals(paramName, "next_level_movie_playlist", StringComparison.OrdinalIgnoreCase))
                    return new PlaylistParameterDescriptor(this, parameter, paramName, attributes);

                //A texture named by its path: picked in the texture editor
                if (IsTexturePathParameter(function, paramName, out bool environmentMapsOnly))
                {
                    if (parameter.content.dataType != DataType.STRING)
                        parameter.content = new cString(parameter.content is cString existing ? existing.value : "");
                    return new TexturePathParameterDescriptor(this, parameter, paramName, attributes, environmentMapsOnly);
                }

                //An inventory item's name: picked from the Item & Inventory editor's items
                if (parameter.content.dataType == DataType.STRING && IsInventoryItemParameter(function, paramName))
                    return new InventoryItemParameterDescriptor(this, parameter, paramName, attributes);
            }

            switch (parameter.content.dataType)
            {
                case DataType.TRANSFORM:
                    return new TransformParameterDescriptor(this, parameter, paramName, attributes);
                case DataType.INTEGER:
                    return new IntParameterDescriptor(this, parameter, paramName, attributes);
                case DataType.FLOAT:
                    return new FloatParameterDescriptor(this, parameter, paramName, attributes);
                case DataType.BOOL:
                    return new BoolParameterDescriptor(this, parameter, paramName, attributes);
                case DataType.STRING:
                    return new StringParameterDescriptor(this, parameter, paramName, attributes);
                case DataType.ENUM_STRING:
                    return new EnumStringParameterDescriptor(this, parameter, paramName, attributes);
                case DataType.VECTOR:
                    //A colour by its name, or a composite parameter chosen to be shown as one (Treat As Colour)
                    if (_colourParams.Contains(paramName) || ColourParameters.IsColour(commands, Entity, Composite, parameter.name))
                        return new ColourParameterDescriptor(this, parameter, paramName, attributes);
                    return new VectorParameterDescriptor(this, parameter, paramName, attributes);
                case DataType.ENUM:
                {
                    cEnum enumData = (cEnum)parameter.content;
                    EnumDescriptor enumDescriptor = enumData.enumID == ShortGuid.Invalid ? null : commands.Utils.GetEnum(enumData.enumID);
                    return new EnumParameterDescriptor(this, parameter, paramName, attributes, enumDescriptor);
                }
                case DataType.RESOURCE:
                    return new ResourceParameterDescriptor(this, parameter, paramName, attributes);
                case DataType.SPLINE:
                    return new SplineParameterDescriptor(this, parameter, paramName, attributes);
                default:
                    return new ReadOnlyParameterDescriptor(this, parameter, paramName, attributes);
            }
        }

        /* String parameters that name a texture by its path, per function, and whether each takes an environment map (cubemap) */
        private static readonly (FunctionType function, string parameter, bool environmentMap)[] _texturePathParameters =
        {
            (FunctionType.EnvironmentMap, "Texture", true),
            (FunctionType.SimpleWater, "NORMAL_MAP", false),
            (FunctionType.SimpleWater, "ALPHA_MASK", false),
            (FunctionType.SimpleWater, "FLOW_MAP", false),
            (FunctionType.SimpleWater, "ENVIRONMENT_MAP", true),
        };

        /* String parameters that name an inventory item (GBL_ITEM.BML), per function */
        private static readonly (FunctionType function, string parameter)[] _inventoryItemParameters =
        {
            (FunctionType.InventoryItem, "item"),
            (FunctionType.InventoryItem, "itemName"),
            (FunctionType.PickupSpawner, "item_name"),
        };

        private static bool IsTexturePathParameter(FunctionEntity entity, string paramName, out bool environmentMapsOnly)
        {
            foreach ((FunctionType function, string parameter, bool environmentMap) in _texturePathParameters)
            {
                if (parameter == paramName && entity.function == function)
                {
                    environmentMapsOnly = environmentMap;
                    return true;
                }
            }
            environmentMapsOnly = false;
            return false;
        }

        private static bool IsInventoryItemParameter(FunctionEntity entity, string paramName)
        {
            foreach ((FunctionType function, string parameter) in _inventoryItemParameters)
            {
                if (parameter == paramName && entity.function == function)
                    return true;
            }
            return false;
        }

        private Attribute[] BuildAttributes(Parameter parameter, Dictionary<ShortGuid, string> parameterGroups)
        {
            string group = ParameterGroupProvider.DefaultGroup;
            if (parameterGroups != null && parameterGroups.TryGetValue(parameter.name, out string declaredBy))
                group = declaredBy;

            string description = BuildParameters.Describe(Entity, parameter.name) ?? (parameter.content.dataType.ToString() + " (" + parameter.variant.ToString() + ")");
            return new Attribute[]
            {
                new CategoryAttribute(group),
                new DescriptionAttribute(description)
            };
        }

        #region ICustomTypeDescriptor
        public AttributeCollection GetAttributes() => AttributeCollection.Empty;
        public string GetClassName() => Entity?.variant.ToString() ?? "Entity";
        public string GetComponentName() => Entity?.shortGUID.ToString();
        public TypeConverter GetConverter() => new TypeConverter();
        public EventDescriptor GetDefaultEvent() => null;
        public PropertyDescriptor GetDefaultProperty() => null;
        public object GetEditor(Type editorBaseType) => null;
        public EventDescriptorCollection GetEvents() => EventDescriptorCollection.Empty;
        public EventDescriptorCollection GetEvents(Attribute[] attributes) => EventDescriptorCollection.Empty;
        PropertyDescriptorCollection ICustomTypeDescriptor.GetProperties() => GetProperties();
        public PropertyDescriptorCollection GetProperties(Attribute[] attributes) => GetProperties();
        public object GetPropertyOwner(PropertyDescriptor pd) => this;
        #endregion
    }
}
