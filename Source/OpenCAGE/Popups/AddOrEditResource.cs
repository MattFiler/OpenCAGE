using CATHODE;
using CATHODE.Scripting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenCAGE.Popups.UserControls;
using System.Windows.Interop;
using OpenCAGE.Popups.Base;
using CATHODE.EXPERIMENTAL;
using OpenCAGE.DockPanels;
using CATHODE.Scripting.Internal;

namespace OpenCAGE
{
    //TODO: this whole resource editor needs a bit of a rework & improvement as it's not good enough.

    public partial class AddOrEditResource : OpenCAGE.Popups.OCGalleryWindow
    {
        private ShortGuid guid_parent;
        private int current_ui_offset = 7;

        private EntityInspector _entDisplay = null;

        private FunctionEntity _entity = null;
        private cResource _parameter = null;

        public AddOrEditResource(EntityInspector entDisplay) : base(WindowClosesOn.COMMANDS_RELOAD | WindowClosesOn.NEW_ENTITY_SELECTION | WindowClosesOn.NEW_COMPOSITE_SELECTION)
        {
            _entDisplay = entDisplay;
            _entity = (FunctionEntity)entDisplay.Entity;
            guid_parent = entDisplay.Entity.shortGUID;

            InitializeComponent();
            UseTitleBar(_titleBar);
            OpenCAGE.Popups.Base.BaseWindow.EnableDocumentation(this, "https://opencage.co.uk/docs/scripting-intro/");

            this.Text += " - " + Content.EditorUtils.GenerateEntityName(entDisplay.Entity, entDisplay.Composite);
            resourceType.SelectedIndex = 0;

            RefreshUI();
        }

        public AddOrEditResource(EntityInspector entDisplay, cResource parameter, string windowTitle) : base(WindowClosesOn.COMMANDS_RELOAD | WindowClosesOn.NEW_ENTITY_SELECTION | WindowClosesOn.NEW_COMPOSITE_SELECTION)
        {
            _entDisplay = entDisplay;
            _parameter = parameter;
            _entity = entDisplay?.Entity as FunctionEntity;
            guid_parent = parameter.shortGUID;

            InitializeComponent();
            UseTitleBar(_titleBar);
            OpenCAGE.Popups.Base.BaseWindow.EnableDocumentation(this, "https://opencage.co.uk/docs/scripting-intro/");

            this.Text += " - " + windowTitle;
            resourceType.SelectedIndex = 0;

            RefreshUI();
        }

        private void RefreshUI()
        {
            current_ui_offset = 7;
            resource_panel.Controls.Clear();

            List<ResourceReference> resources = (_parameter != null) ? _parameter.value : _entity.resources;
            for (int i = 0; i < resources.Count; i++)
            {
                //these types are just managed on save, no need to show in ui
                if (EntityInspector.IsMarkerOnlyResourceType(resources[i].resource_type))
                    continue;

                ResourceUserControl resourceGroup = null;
                switch (resources[i].resource_type)
                {
                    case ResourceType.ANIMATED_MODEL:
                        if (resources[i].AnimatedModel == null)
                            continue;
                        resourceGroup = new GUI_Resource_AnimatedModel();
                        break;
                    case ResourceType.COLLISION_MAPPING:
                        if (resources[i].CollisionMapping == null)
                            continue;
                        resourceGroup = new GUI_Resource_CollisionMapping() { HostComposite = _entDisplay?.Composite, HostEntity = _entity };
                        break;
                    case ResourceType.DYNAMIC_PHYSICS_SYSTEM:
                        resourceGroup = new GUI_Resource_DynamicPhysicsSystem() { HostComposite = _entDisplay?.Composite, HostEntity = _entity };
                        break;
                    case ResourceType.RENDERABLE_INSTANCE:
                        if (resources[i].RenderableInstance == null)
                            continue;
                        resourceGroup = new GUI_Resource_RenderableInstance();
                        break;
                    default:
                        resourceGroup = new GUI_Resource_Default();
                        break;
                }
                resourceGroup.PopulateUI(resources[i]);
                resourceGroup.Location = new Point(15, current_ui_offset);
                current_ui_offset += resourceGroup.Height + 6;
                resource_panel.Controls.Add(resourceGroup);
            }
        }

        /* Add a new resource reference to the list */
        private void addResource_Click(object sender, EventArgs e)
        {
            ResourceType type = (ResourceType)Enum.Parse(typeof(ResourceType), resourceType.Items[resourceType.SelectedIndex].ToString());

            //If we don't have EntityDisplay, we can't make DynamicPhysicsSystem: this is the result of this editor being made in a crap way. really we should probs implicitly handle the resource parameter
            if (type == ResourceType.DYNAMIC_PHYSICS_SYSTEM && _entDisplay == null)
            {
                MessageBox.Show("Dynamic Physics Systems cannot currently be added as Resource parameters.", "Currently unsupported.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //A resource reference list can only ever point to one of a type
            List<ResourceReference> resources = (_parameter != null) ? _parameter.value : _entity.resources;
            for (int i = 0; i < resources.Count; i++)
            {
                if (resources[i].resource_type == type)
                {
                    MessageBox.Show("This resource type is already referenced!\nOnly one reference to " + type + " can be added.", "Can't add duplicate type.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            ResourceReference newReference = new ResourceReference();
            newReference.resource_id = guid_parent;
            newReference.resource_type = type;

            //We now auto create ANIMATED_MODEL entries. We should probs do the same for others too.
            if (newReference.resource_type == ResourceType.ANIMATED_MODEL)
            {
                if (Content.Level.EnvironmentAnimations.Entries.Count == 0)
                {
                    MessageBox.Show("Cannot add ANIMATED_MODEL for a level with no Environment Animations!");
                    return;
                }

                //Empty but complete: the save writes every one of these lists (and hashes the skeleton name), so none may be null
                newReference.AnimatedModel = new EnvironmentAnimations.EnvironmentAnimation()
                {
                    Matrix = System.Numerics.Matrix4x4.Identity,
                    SkeletonName = "",
                    BoneMappings = new List<ShortGuid>(),
                    MeshMappings = new List<ShortGuid>(),
                    InverseBindPoses = new List<System.Numerics.Matrix4x4>(),
                    HavokToCathodeMappings = new List<System.Numerics.Matrix4x4>(),
                    HelperMatrices = new List<EnvironmentAnimations.WeightedHelperData>(),
                };
                newReference.AnimatedModel.ID = Content.Level.EnvironmentAnimations.AllocateUniqueId();
                Content.Level.EnvironmentAnimations.Entries.Add(newReference.AnimatedModel);
            }
            
            if (newReference.resource_type == ResourceType.COLLISION_MAPPING)
            {
                //Walked on and shot at: once it has a proxy, the mapping group makes this retail's pair (CollisionPairs)
                newReference.CollisionMapping = new CollisionMaps.COLLISION_MAPPING();
                newReference.CollisionMapping.Flags = CollisionMaps.CollisionFlags.WORLD | CollisionMaps.CollisionFlags.BALLISTIC;
                Content.Level.CollisionMaps.Entries.Add(newReference.CollisionMapping);
            }

            ((_parameter != null) ? _parameter.value : _entity.resources).Add(newReference);
            RefreshUI();
        }

        /* Delete an existing resource reference from the list */
        private void deleteResource_Click(object sender, EventArgs e)
        {
            ResourceType type = (ResourceType)Enum.Parse(typeof(ResourceType), resourceType.Items[resourceType.SelectedIndex].ToString());
            ResourceReference reference = ((_parameter != null) ? _parameter.value : _entity.resources).FirstOrDefault(o => o.resource_type == type);
            if (reference == null)
            {
                MessageBox.Show("Resource type " + type + " is not referenced!\nThere is nothing to delete.", "Type not referenced!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                /* Removing a collision pair's mapping removes its ballistic half too (the sibling entity holding the BALLISTIC row):
                   when this window closes, in the one undo step that records what was changed in it (EntityInspector), so undo brings
                   the mapping and the half back together */
                Composite composite = _entDisplay?.Composite;
                FunctionEntity half = type == ResourceType.COLLISION_MAPPING && composite != null ? CollisionPairs.FindSibling(Content.Level.Commands, composite, _entity) : null;
                string also = half == null ? "" : "\n\nIts ballistic half, " + Content.Level.Commands.Utils.GetEntityName(composite, half) + " (the entity holding the BALLISTIC collision row), is deleted with it when this window closes.";
                if (MessageBox.Show("You are about to remove resource reference for type " + type + ".\nThis is a destructive action - are you sure?" + also, "Are you sure?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ((_parameter != null) ? _parameter.value : _entity.resources).Remove(reference);
                    RefreshUI();
                }
            }
        }
    }
}
