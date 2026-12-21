using CATHODE.Scripting;
using CATHODE.Scripting.Internal;
using OpenCAGE.DockPanels;
using OpenCAGE.Popups.Base;
using OpenCAGE;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OpenCAGE
{
    public partial class AddEntity_Function : OpenCAGE.Popups.OCGalleryWindow
    {
        private List<ListViewItem> _items = new List<ListViewItem>();
        private Composite _composite;

        private ListViewColumnSorter _sorter = new ListViewColumnSorter();

        public AddEntity_Function(Composite composite, bool flowgraphMode) : base (WindowClosesOn.NEW_COMPOSITE_SELECTION | WindowClosesOn.COMMANDS_RELOAD)
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            BaseWindow.EnableDocumentation(this, "https://opencage.co.uk/docs/cathode-entities/#entities");
            StayAboveEditor = true; //small dialog - keep it above the editor window
            _composite = composite;

            functionTypeList1.Setup();
            functionTypeList1.SelectedItemChanged += functionTypeList_SelectedIndexChanged;
            //The type it opens on (the last one used) has its name suggested straight away, as an instance's does
            functionTypeList_SelectedIndexChanged();

            addDefaultParams.Checked = SettingsManager.GetBool(Settings.PreviouslySearchedParamPopulation, false);

#if AUTO_POPULATE_PARAMS
            addDefaultParams.Checked = true;
            addDefaultParams.Visible = false;
#endif

            SettingsManager.SettingsChanged += OnSettingsChanged;
            FormClosed += (s, e) => SettingsManager.SettingsChanged -= OnSettingsChanged;
        }

        private void OnSettingsChanged(object sender, SettingsChangedEventArgs e)
        {
            if (!e.ExternalChange || IsDisposed)
                return;

            if (!SettingsChangedEventArgs.ContainsKey(e.ChangedKeys, Settings.PreviouslySearchedParamPopulation))
                return;

            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => OnSettingsChanged(sender, e)));
                return;
            }

            addDefaultParams.Checked = SettingsManager.GetBool(Settings.PreviouslySearchedParamPopulation, false);
        }

        private void createEntity_Click(object sender, EventArgs e)
        {
            if (entityName.Text == "")
            {
                MessageBox.Show("Please enter an entity name!", "No name.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string nameProblem = EditorUtils.UnstorableTextProblem(entityName.Text, "This name");
            if (nameProblem != null)
            {
                MessageBox.Show(nameProblem, "Can't use this name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (functionTypeList1.SelectedItem == null)
            {
                MessageBox.Show("Please select a function type!", "No type.", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            FunctionType function = (FunctionType)Enum.Parse(typeof(FunctionType), functionTypeList1.SelectedItem.Text);

            //The suggested name left as it was is numbered again now, in case another was added while this was open
            if (entityName.Text == _suggestedName)
                entityName.Text = _suggestedName = DockPanels.CompositeDisplay.NewFunctionName(Content.Level.Commands, _composite, function);

            //A composite can only have one PhysicsSystem
            if (function == FunctionType.PhysicsSystem && _composite.functions.FirstOrDefault(o => o.function == FunctionType.PhysicsSystem) != null)
            {
                MessageBox.Show("You are trying to add a PhysicsSystem entity to a composite that already has one applied.", "PhysicsSystem error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //A composite can only have one EnvironmentModelReference
            if (function == FunctionType.EnvironmentModelReference && _composite.functions.FirstOrDefault(o => o.function == FunctionType.EnvironmentModelReference) != null)
            {
                MessageBox.Show("You are trying to add a EnvironmentModelReference entity to a composite that already has one applied.", "EnvironmentModelReference error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //A SimpleWater with no renderable crashes the game as the level loads: it is given one below, or refused here when the level has none to give
            if (function == FunctionType.SimpleWater && SimpleWaterModel.WhyCannot(Content.Level, Singleton.PathToAI) is string noWater)
            {
                MessageBox.Show(noWater, "SimpleWater", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //One undo step for the entity and the node a flowgraph may add for it on OnEntityAdded
            using (OpenCAGE.Undo.UndoStack.Current.BeginGroup("Add " + entityName.Text))
            {
                Singleton.OnEntityAddPending?.Invoke();
                Entity newEntity = _composite.AddFunction(function);

                if (addDefaultParams.Checked)
                {
                    Content.Level.Commands.Utils.AddAllDefaultParameters(newEntity, _composite);
                    newEntity.RemoveParameter("delete_me");
                }
                //As one made from the palette starts: the definitions' zero is an empty volume, drawn a speck
                DockPanels.CompositeDisplay.GiveNewBoxItsShownSize(_composite, newEntity, function);
                if (function == FunctionType.SimpleWater)
                    SimpleWaterModel.Ensure(Content.Level, (FunctionEntity)newEntity, Singleton.PathToAI);

                Content.Level.Commands.Utils.SetEntityName(_composite, newEntity, entityName.Text);
                SettingsManager.SetString(Settings.PreviouslySelectedFunctionType, function.ToString());
                SettingsManager.SetBool(Settings.PreviouslySearchedParamPopulation, addDefaultParams.Checked);
                EntityPaletteRecent.RecordFunction(function);

                OpenCAGE.Undo.UndoStack.Current.Record(new OpenCAGE.Undo.EntityAddEdit(_composite, newEntity, "Add " + entityName.Text));
                Singleton.OnEntityAdded?.Invoke(newEntity);
            }
            this.Close();
        }

        private void CreateEntityOnEnterKey(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                createEntity.PerformClick();
        }

        //The name last suggested, so a name typed over it is left alone
        private string _suggestedName = "";

        private void functionTypeList_SelectedIndexChanged()
        {
            if (functionTypeList1.SelectedItem == null)
                return;

            //Numbered as one added from the palette is: "TriggerSimple_1", then "_2"
            if (entityName.Text == "" || entityName.Text == _suggestedName)
            {
                entityName.Text = Enum.TryParse(functionTypeList1.SelectedItem.Text, out FunctionType type)
                    ? DockPanels.CompositeDisplay.NewFunctionName(Content.Level.Commands, _composite, type)
                    : functionTypeList1.SelectedItem.Text;
                _suggestedName = entityName.Text;
            }
        }
    }
}
