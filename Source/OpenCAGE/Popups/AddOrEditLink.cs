using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CATHODE;
using CATHODE.Scripting;
using CATHODE.Scripting.Internal;
using CathodeLib;
using OpenCAGE.DockPanels;
using OpenCAGE.Popups.Base;
using OpenCAGE.Popups.UserControls;

namespace OpenCAGE
{
    public partial class AddOrEditLink : OpenCAGE.Popups.OCGalleryWindow
    {
        public Action OnSaved;

        private List<Entity> _entityList = null;
        private Entity _initialParentEntity = null;
        private ShortGuid _initialLinkID;

        private EntityInspector _entityDisplay;

        //FOR CREATING A NEW LINK
        public AddOrEditLink(EntityInspector entityDisplay) : base(WindowClosesOn.COMMANDS_RELOAD | WindowClosesOn.NEW_ENTITY_SELECTION | WindowClosesOn.NEW_COMPOSITE_SELECTION)
        {
            _entityDisplay = entityDisplay;
            InitializeComponent();
            UseTitleBar(_titleBar);
            OpenCAGE.Popups.Base.BaseWindow.EnableDocumentation(this, "https://opencage.co.uk/docs/scripting-intro/");
            StayAboveEditor = true; //small dialog - keep it above the editor window

            RefreshEntityLists(entityDisplay.Composite);
            RefreshChildParamList();
            RefreshParentParamList();

            parentEntityList.SelectedIndex = _entityList.IndexOf(entityDisplay.Entity);
            parentEntityList.Enabled = false;
            selectEntityOut.Enabled = false;

            parentParameterList.AutoSelectOff();
            childParameterList.AutoSelectOff();
        }

        //FOR EDITING AN EXISTING LINK
        public AddOrEditLink(EntityInspector entityDisplay, Entity parentEntity, Entity childEntity, string parentParameter, string childParameter, bool isLinkingToChild, ShortGuid initialLinkID) : base(WindowClosesOn.COMMANDS_RELOAD | WindowClosesOn.NEW_ENTITY_SELECTION | WindowClosesOn.NEW_COMPOSITE_SELECTION)
        {
            _entityDisplay = entityDisplay;
            InitializeComponent();
            UseTitleBar(_titleBar);
            OpenCAGE.Popups.Base.BaseWindow.EnableDocumentation(this, "https://opencage.co.uk/docs/scripting-intro/");
            StayAboveEditor = true; //small dialog - keep it above the editor window

            RefreshEntityLists(entityDisplay.Composite);
            RefreshChildParamList();
            RefreshParentParamList();

            parentParameterList.Text = parentParameter;
            childParameterList.Text = childParameter;

            parentEntityList.SelectedIndex = _entityList.IndexOf(parentEntity);
            childEntityList.SelectedIndex = _entityList.IndexOf(childEntity);

            parentEntityList.Enabled = !isLinkingToChild;
            childEntityList.Enabled = isLinkingToChild;

            selectEntityOut.Enabled = !isLinkingToChild;
            selectEntityIn.Enabled = isLinkingToChild;

            _initialParentEntity = parentEntity;
            _initialLinkID = initialLinkID;

            parentParameterList.AutoSelectOff();
            childParameterList.AutoSelectOff();
        }

        private void RefreshEntityLists(Composite comp)
        {
            _entityList = comp.GetEntities();
            _entityList = _entityList.OrderBy(o => _entityDisplay.Content.EditorUtils.GenerateEntityName(o, comp)).ToList<Entity>();

            childEntityList.Enabled = true;
            parentEntityList.Enabled = true;

            childEntityList.BeginUpdate();
            parentEntityList.BeginUpdate();
            for (int i = 0; i < _entityList.Count; i++)
            {
                childEntityList.Items.Add(_entityDisplay.Content.EditorUtils.GenerateEntityName(_entityList[i], comp));
                parentEntityList.Items.Add(_entityDisplay.Content.EditorUtils.GenerateEntityName(_entityList[i], comp));
            }
            childEntityList.EndUpdate();
            parentEntityList.EndUpdate();
        }

        private void save_pin_Click(object sender, EventArgs e)
        {
            if (parentEntityList.SelectedIndex == -1 || childEntityList.SelectedIndex == -1 || parentParameterList.Text == "" || childParameterList.Text == "")
            {
                MessageBox.Show("Please complete all information for the link before saving!", "Incomplete information.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Composite composite = _entityDisplay?.Composite;
            using (OpenCAGE.Undo.UndoStack.Current.BeginGroup(_initialParentEntity != null ? "Edit link" : "Add link"))
            {
                if (_initialParentEntity != null)
                {
                    int index = _initialParentEntity.childLinks.FindIndex(o => o.ID == _initialLinkID);
                    if (index >= 0)
                    {
                        EntityConnector removed = _initialParentEntity.childLinks[index];
                        _initialParentEntity.childLinks.RemoveAt(index);
                        if (composite != null)
                            OpenCAGE.Undo.UndoStack.Current.Record(new OpenCAGE.Undo.LinkDataEdit(composite, _initialParentEntity, removed, index, false, "Remove link"));
                    }
                }

                Entity parent = _entityList[parentEntityList.SelectedIndex];
                parent.AddParameterLink(parentParameterList.Text, _entityList[childEntityList.SelectedIndex], childParameterList.Text);
                if (composite != null && parent.childLinks.Count > 0)
                    OpenCAGE.Undo.UndoStack.Current.Record(new OpenCAGE.Undo.LinkDataEdit(composite, parent, parent.childLinks[parent.childLinks.Count - 1], parent.childLinks.Count - 1, true,
                        "Add link from " + OpenCAGE.Undo.UndoLabels.Entity(composite, parent)));
            }

            DirtyTracker.MarkLevelDataModified();
            OnSaved?.Invoke();
            this.Close();
        }

        private void pin_out_node_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshParentParamList();
        }
        private void RefreshParentParamList()
        {
            parentParameterList.BeginUpdate();
            parentParameterList.Items.Clear();
            if (parentEntityList.SelectedIndex == -1) return;
            List<string> items = _entityDisplay.Content.EditorUtils.GenerateParameterListAsString(_entityList[parentEntityList.SelectedIndex], _entityDisplay.Composite);
            for (int i = 0; i < items.Count; i++) parentParameterList.Items.Add(items[i]);
            parentParameterList.EndUpdate();
        }

        private void pin_in_node_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshChildParamList();
        }
        private void RefreshChildParamList()
        {
            childParameterList.BeginUpdate();
            childParameterList.Items.Clear();
            if (childEntityList.SelectedIndex == -1) return;
            List<string> items = _entityDisplay.Content.EditorUtils.GenerateParameterListAsString(_entityList[childEntityList.SelectedIndex], _entityDisplay.Composite);
            for (int i = 0; i < items.Count; i++) childParameterList.Items.Add(items[i]);
            childParameterList.EndUpdate();
        }

        SelectHierarchy _selectEntOut = null;
        private void selectEntityOut_Click(object sender, EventArgs e)
        {
            if (_selectEntOut != null)
            {
                _selectEntOut.Close();
                _selectEntOut = null;
            }

            _selectEntOut = new SelectHierarchy(_entityDisplay.Composite, new CompositeEntityList.DisplayOptions(), false);
            _selectEntOut.Show();
            _selectEntOut.OnHierarchyGenerated += OnSelectedEntityOut;
        }
        private void OnSelectedEntityOut(ShortGuid[] hierarchy)
        {
            parentEntityList.SelectedIndex = _entityList.IndexOf(_entityDisplay.Composite.GetEntityByID(hierarchy[0]));
        }

        SelectHierarchy _selectEntIn = null;
        private void selectEntityIn_Click(object sender, EventArgs e)
        {
            if (_selectEntIn != null)
            {
                _selectEntIn.Close();
                _selectEntIn = null;
            }

            _selectEntIn = new SelectHierarchy(_entityDisplay.Composite, new CompositeEntityList.DisplayOptions(), false);
            _selectEntIn.Show();
            _selectEntIn.OnHierarchyGenerated += OnSelectedEntityIn;
        }
        private void OnSelectedEntityIn(ShortGuid[] hierarchy)
        {
            childEntityList.SelectedIndex = _entityList.IndexOf(_entityDisplay.Composite.GetEntityByID(hierarchy[0]));
        }
    }
}
