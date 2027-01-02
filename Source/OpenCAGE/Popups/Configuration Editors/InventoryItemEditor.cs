using CATHODE;
using CATHODE.Enums;
using CATHODE.Scripting;
using OpenCAGE.Popups.Base;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using WeifenLuo.WinFormsUI.Docking;

namespace OpenCAGE.ConfigEditors
{
    public partial class InventoryItemEditor : OpenCAGE.Popups.OCGalleryWindow
    {
        private readonly BML _gblItem;
        private string _ogName;
        internal static readonly string[] CreatableTypes = { "object", "weapon", "ammo", "medikit", "ied", "light" };

        public InventoryItemEditor() : base()
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            BaseWindow.EnableDocumentation(this, "https://opencage.co.uk/docs/configs/inventory-items/");
            ConfigEditorUtils.ExpandNumericRanges(this.Controls);

            _gblItem = new BML(Singleton.PathToAI + @"\DATA\GBL_ITEM.BML");

            //Held and thrown names an older OpenCAGE wrote with their folder in front can't be found by the game, so the items
            //can't be held (issue 752): put them right straight away, and say so once the window is up
            {
                XmlDocument doc = _gblItem.Content;
                List<string> repaired = RepairHeldNames(doc);
                if (repaired.Count > 0)
                {
                    _gblItem.Content = doc;
                    _gblItem.Save();
                    this.Shown += (s, ev) => MessageBox.Show(this,
                        "Fixed the held and thrown composite names of " + repaired.Count + " inventory item" + (repaired.Count == 1 ? "" : "s") + " (" + string.Join(", ", repaired) + ").\n\n" +
                        "Earlier versions of OpenCAGE saved these names with their folder in front (Equipment\\flare_held instead of flare_held). The game adds the folder itself, so it couldn't find them, and those items couldn't be held in game.",
                        "Inventory Items Fixed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            weapon_type.BeginUpdate();
            foreach (WEAPON_TYPE type in Enum.GetValues(typeof(WEAPON_TYPE)))
            {
                if ((int)type == -1)
                    continue;
                weapon_type.Items.Add(type.ToString());
            }
            weapon_type.EndUpdate();

            ammo_type.BeginUpdate();
            foreach (AMMO_TYPE type in Enum.GetValues(typeof(AMMO_TYPE)))
            {
                if ((int)type == -1)
                    continue;
                ammo_type.Items.Add(type.ToString());
            }
            ammo_type.EndUpdate();

            Dictionary<string, ListViewGroup> groups = new Dictionary<string, ListViewGroup>();
            foreach (ListViewGroup group in listView.Groups)
            {
                groups.Add(group.Name, group);
            }

            listView.BeginUpdate();
            target_weapon.BeginUpdate();
            var objects = _gblItem.Content["item_database"]["objects"];
            foreach (XmlElement obj in objects)
            {
                listView.Items.Add(new ListViewItem() { Text = obj.GetAttribute("name"), Group = groups[obj.Name] });
                if (obj.Name == "weapon")
                    target_weapon.Items.Add(obj.GetAttribute("name"));
            }
            listView.EndUpdate();
            target_weapon.EndUpdate();

            if (listView.Items.Count > 0)
                listView.Items[0].Selected = true;

            this.FormClosing += InventoryItemEditor_FormClosing;
            CloseOnConfigReset();
        }

        /// <summary>
        /// Every item this editor lists (DATA\GBL_ITEM.BML, item_database/objects), as (name, type) - the names InventoryItem and
        /// PickupSpawner entities take. Read from disk each time, so an item added or renamed here shows straight away. Empty when
        /// the file can't be read.
        /// </summary>
        public static List<KeyValuePair<string, string>> ReadItemNames()
        {
            List<KeyValuePair<string, string>> names = new List<KeyValuePair<string, string>>();
            try
            {
                BML gblItem = new BML(Singleton.PathToAI + @"\DATA\GBL_ITEM.BML");
                foreach (XmlNode node in gblItem.Content["item_database"]["objects"])
                {
                    if (node is XmlElement obj && obj.HasAttribute("name"))
                        names.Add(new KeyValuePair<string, string>(obj.GetAttribute("name"), obj.Name));
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to read inventory items: " + ex.Message);
            }
            return names;
        }

        private void InventoryItemEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.FormClosing -= InventoryItemEditor_FormClosing;

            ConfigEditorUtils.Unsubscribe(baseObject.Controls, Save);
            ConfigEditorUtils.Unsubscribe(weapon.Controls, Save);
            ConfigEditorUtils.Unsubscribe(ammo.Controls, Save);
            ConfigEditorUtils.Unsubscribe(held.Controls, Save);
            ConfigEditorUtils.Unsubscribe(medikit.Controls, Save);
        }

        private void listView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView.SelectedItems.Count != 1 || listView.SelectedItems[0].Group == null)
                return;

            string type = listView.SelectedItems[0].Group.Name;
            XmlElement selectedElement = null;
            {
                var objects = _gblItem.Content["item_database"]["objects"];
                foreach (XmlElement obj in objects)
                {
                    if (obj.Name != type)
                        continue;
                    if (obj.GetAttribute("name") != listView.SelectedItems[0].Text)
                        continue;
                    selectedElement = obj;
                    break;
                }
            }

            ConfigEditorUtils.Unsubscribe(baseObject.Controls, Save);
            ConfigEditorUtils.Unsubscribe(weapon.Controls, Save);
            ConfigEditorUtils.Unsubscribe(ammo.Controls, Save);
            ConfigEditorUtils.Unsubscribe(held.Controls, Save);
            ConfigEditorUtils.Unsubscribe(medikit.Controls, Save);

            baseObject.Visible = false;
            weapon.Visible = false;
            ammo.Visible = false;
            held.Visible = false;
            medikit.Visible = false;

            SetObjectInfo(selectedElement);
            switch (type)
            {
                case "weapon":
                    weapon.Visible = true;
                    weapon_type.Text = selectedElement.GetAttribute("weapon_type");
                    if (weapon_type.Text == "") weapon_type.SelectedIndex = 0;
                    ConfigEditorUtils.Subscribe(weapon.Controls, Save);
                    break;
                case "ammo":
                    ammo.Visible = true;
                    target_weapon.Text = selectedElement.GetAttribute("target_weapon");
                    if (target_weapon.Text == "") target_weapon.SelectedIndex = 0;
                    if (selectedElement.GetAttribute("ammo_type") == "")
                        ammo_type.SelectedIndex = 0;
                    else
                        ammo_type.Text = ((AMMO_TYPE)Convert.ToInt32(selectedElement.GetAttribute("ammo_type"))).ToString();
                    ConfigEditorUtils.Subscribe(ammo.Controls, Save);
                    break;
                case "medikit":
                    SetHeldInfo(selectedElement);
                    medikit.Visible = true;
                    if (selectedElement.GetAttribute("health_increase_percentage") == "")
                        ConfigEditorUtils.SetNumericValue(health_increase_percentage, 0);
                    else
                        ConfigEditorUtils.SetNumericFromText(health_increase_percentage, selectedElement.GetAttribute("health_increase_percentage"));
                    if (selectedElement.GetAttribute("upgraded_health_increase_percentage") == "")
                        ConfigEditorUtils.SetNumericValue(upgraded_health_increase_percentage, 0);
                    else
                        ConfigEditorUtils.SetNumericFromText(upgraded_health_increase_percentage, selectedElement.GetAttribute("upgraded_health_increase_percentage"));
                    ConfigEditorUtils.Subscribe(medikit.Controls, Save);
                    break;
                case "ied":
                case "light":
                    SetHeldInfo(selectedElement);
                    break;
            }

            _ogName = name.Text;
        }

        private void SetObjectInfo(XmlElement selectedElement)
        {
            baseObject.Visible = true;
            name.Text = selectedElement.GetAttribute("name");
            localisation_tag.Text = selectedElement.GetAttribute("localisation_tag");
            if (localisation_tag.Text == "") localisation_tag.Text = name.Text;
            keyframe.Text = selectedElement.GetAttribute("keyframe");
            if (keyframe.Text == "") keyframe.Text = name.Text;
            vanish_when_collected.Checked = !(selectedElement.GetAttribute("vanish_when_collected") == "true");
            if (selectedElement.GetAttribute("default_quantity") == "")
                ConfigEditorUtils.SetNumericValue(default_quantity, 1);
            else
                ConfigEditorUtils.SetNumericFromText(default_quantity, selectedElement.GetAttribute("default_quantity"));
            if (selectedElement.GetAttribute("stack_limit") == "")
                ConfigEditorUtils.SetNumericValue(stack_limit, 1);
            else
                ConfigEditorUtils.SetNumericFromText(stack_limit, selectedElement.GetAttribute("stack_limit"));
            display_quantity.Checked = selectedElement.GetAttribute("display_quantity") == "true";
            if (selectedElement.GetAttribute("radial_menu_order_index") == "")
                ConfigEditorUtils.SetNumericValue(radial_menu_order_index, 0);
            else
                ConfigEditorUtils.SetNumericFromText(radial_menu_order_index, selectedElement.GetAttribute("radial_menu_order_index"));
            crafting_resource.Checked = selectedElement.GetAttribute("crafting_resource") == "true";
            string compositeAttr = selectedElement.GetAttribute("composite");
            composite.Text = string.IsNullOrEmpty(compositeAttr)
                ? name.Text
                : StripKnownPrefixes(compositeAttr, "Required_Assets\\Pickups\\", "Pickups\\", "Required_Assets\\");
            special_slot.Text = selectedElement.GetAttribute("special_slot");
            ConfigEditorUtils.Subscribe(baseObject.Controls, Save);
        }
        private void SetHeldInfo(XmlElement selectedElement)
        {
            held.Visible = true;
            held_object_name.Text = HeldName(selectedElement.GetAttribute("held_object_name"));
            thrown_object_name.Text = ThrownName(selectedElement.GetAttribute("thrown_object_name"));
            droppable_when_held.Checked = selectedElement.GetAttribute("droppable_when_held") == "true";
            drop_when_consume.Checked = selectedElement.GetAttribute("drop_when_consume") == "true";
            consume_when.Text = selectedElement.GetAttribute("consume_when");
            if (consume_when.Text == "") consume_when.SelectedIndex = 0;
            activated_by.Text = selectedElement.GetAttribute("activated_by");
            if (activated_by.Text == "") activated_by.SelectedIndex = 0;
            if (selectedElement.GetAttribute("cancellable_duration_in_seconds") == "")
                ConfigEditorUtils.SetNumericValue(cancellable_duration_in_seconds, 0);
            else
                ConfigEditorUtils.SetNumericFromText(cancellable_duration_in_seconds, selectedElement.GetAttribute("cancellable_duration_in_seconds"));
            ConfigEditorUtils.Subscribe(held.Controls, Save);
        }

        private void Save(object sender, EventArgs e)
        {
            if (listView.SelectedItems.Count != 1 || listView.SelectedItems[0].Group == null)
                return;

            var doc = _gblItem.Content;

            string type = listView.SelectedItems[0].Group.Name;
            XmlElement selectedElement = null;
            {
                var objects = doc["item_database"]["objects"];
                foreach (XmlElement obj in objects)
                {
                    if (obj.Name != type)
                        continue;
                    if (obj.GetAttribute("name") != _ogName)
                        continue;
                    selectedElement = obj;
                    break;
                }
            }

            if (baseObject.Visible)
            {
                ApplySpecialSlot(doc, selectedElement, special_slot.Text);

                string compositeLeaf = StripKnownPrefixes(composite.Text, "Required_Assets\\Pickups\\", "Pickups\\", "Required_Assets\\");
                if (string.IsNullOrWhiteSpace(compositeLeaf))
                    compositeLeaf = name.Text;

                selectedElement.SetAttribute("name", name.Text); 
                selectedElement.SetAttribute("localisation_tag", localisation_tag.Text);
                selectedElement.SetAttribute("keyframe", keyframe.Text);
                selectedElement.SetAttribute("vanish_when_collected", (!vanish_when_collected.Checked).ToString().ToLower());
                selectedElement.SetAttribute("default_quantity", ConfigEditorUtils.NumberText(default_quantity));
                selectedElement.SetAttribute("stack_limit", ConfigEditorUtils.NumberText(stack_limit));
                selectedElement.SetAttribute("display_quantity", display_quantity.Checked.ToString().ToLower());
                selectedElement.SetAttribute("radial_menu_order_index", ConfigEditorUtils.NumberText(radial_menu_order_index));
                selectedElement.SetAttribute("crafting_resource", crafting_resource.Checked.ToString().ToLower());
                selectedElement.SetAttribute("composite", "Pickups\\" + compositeLeaf);
                selectedElement.SetAttribute("special_slot", special_slot.Text);
            }
            if (weapon.Visible)
            {
                selectedElement.SetAttribute("weapon_type", weapon_type.Text);
            }
            if (ammo.Visible)
            {
                selectedElement.SetAttribute("target_weapon", target_weapon.Text);
                selectedElement.SetAttribute("ammo_type", ((int)(AMMO_TYPE)Enum.Parse(typeof(AMMO_TYPE), ammo_type.Text)).ToString());
            }
            if (held.Visible)
            {
                //Bare names: the game puts Equipment\ and Thrown\ in front itself (see HeldName)
                string heldLeaf = HeldName(held_object_name.Text);
                string thrownLeaf = ThrownName(thrown_object_name.Text);

                if (!string.IsNullOrWhiteSpace(heldLeaf))
                    selectedElement.SetAttribute("held_object_name", heldLeaf);
                else
                    selectedElement.RemoveAttribute("held_object_name");

                if (!string.IsNullOrWhiteSpace(thrownLeaf))
                    selectedElement.SetAttribute("thrown_object_name", thrownLeaf);
                else
                    selectedElement.RemoveAttribute("thrown_object_name");

                selectedElement.SetAttribute("droppable_when_held", droppable_when_held.Checked.ToString().ToLower());
                selectedElement.SetAttribute("drop_when_consume", drop_when_consume.Checked.ToString().ToLower());
                selectedElement.SetAttribute("consume_when", consume_when.Text);
                selectedElement.SetAttribute("activated_by", activated_by.Text);
                selectedElement.SetAttribute("cancellable_duration_in_seconds", ConfigEditorUtils.NumberText(cancellable_duration_in_seconds));
            }
            if (medikit.Visible)
            {
                selectedElement.SetAttribute("health_increase_percentage", ConfigEditorUtils.NumberText(health_increase_percentage));
                selectedElement.SetAttribute("upgraded_health_increase_percentage", ConfigEditorUtils.NumberText(upgraded_health_increase_percentage));
            }

            if (name.Text != _ogName)
            {
                RenameAmmoTargets(doc, _ogName, name.Text);
                target_weapon.BeginUpdate();
                target_weapon.Items.Clear();
                var objects = doc["item_database"]["objects"];
                foreach (XmlElement obj in objects)
                {
                    if (obj.Name == "weapon")
                        target_weapon.Items.Add(obj.GetAttribute("name"));
                }
                target_weapon.EndUpdate();

                for (int i = 0; i < listView.Items.Count; i++)
                {
                    if (!listView.Items[i].Selected)
                        continue;
                    listView.Items[i].Text = name.Text;
                    break;
                }

                _ogName = name.Text;
            }

            ConfigEditorUtils.SaveItemSections(_gblItem, doc, "objects", "special_slots");

            Steam.UnlockAchievement(Steam.Achievements.CONFIG_MODIFIED);
        }

        /// <summary>
        /// Keep item_database/special_slots in step with an item's new special_slot (call before setting the
        /// attribute): the slot it had is renamed, or a slot of the new name is added if none exists yet.
        /// </summary>
        internal static void ApplySpecialSlot(XmlDocument doc, XmlElement item, string newSlot)
        {
            var specialSlots = doc["item_database"]["special_slots"];
            string oldSpecialSlot = (item.GetAttribute("special_slot") ?? "").Trim();
            string newSpecialSlot = (newSlot ?? "").Trim();
            bool renamedExistingSlot = false;
            bool newSlotAlreadyExists = false;
            string slotNodeName = "special_slot";
            foreach (XmlElement specialSlot in specialSlots)
            {
                slotNodeName = specialSlot.Name;

                string existingName = (specialSlot.GetAttribute("name") ?? "").Trim();
                if (!string.IsNullOrEmpty(newSpecialSlot) && existingName.Equals(newSpecialSlot, StringComparison.OrdinalIgnoreCase))
                    newSlotAlreadyExists = true;

                if (!string.IsNullOrEmpty(oldSpecialSlot) && existingName.Equals(oldSpecialSlot, StringComparison.Ordinal))
                {
                    specialSlot.SetAttribute("name", newSpecialSlot);
                    renamedExistingSlot = true;
                }
            }

            if (!renamedExistingSlot && !string.IsNullOrEmpty(newSpecialSlot) && !newSlotAlreadyExists)
            {
                XmlElement newSpecialSlotElement = doc.CreateElement(slotNodeName);
                newSpecialSlotElement.SetAttribute("name", newSpecialSlot);
                specialSlots.AppendChild(newSpecialSlotElement);
            }
        }

        /// <summary>A renamed item: ammo that names it as its target_weapon follows the rename.</summary>
        internal static void RenameAmmoTargets(XmlDocument doc, string oldName, string newName)
        {
            foreach (XmlElement obj in doc["item_database"]["objects"])
            {
                if (obj.Name == "ammo" && obj.GetAttribute("target_weapon") == oldName)
                    obj.SetAttribute("target_weapon", newName);
            }
        }

        private void addItemBtn_Click(object sender, EventArgs e)
        {
            var createResult = ShowCreateItemDialog();
            if (createResult == null)
                return;

            string itemName = createResult.Item1;
            string itemType = createResult.Item2;

            var doc = _gblItem.Content;
            var objects = doc["item_database"]["objects"];

            XmlElement newElement = doc.CreateElement(itemType);
            newElement.SetAttribute("name", itemName);
            newElement.SetAttribute("x", "0");
            newElement.SetAttribute("y", "1");
            newElement.SetAttribute("width", "1");
            newElement.SetAttribute("height", "1");
            objects.AppendChild(newElement);
            _gblItem.Content = doc;

            ListViewGroup targetGroup = null;
            foreach (ListViewGroup group in listView.Groups)
            {
                if (group.Name != itemType)
                    continue;
                targetGroup = group;
                break;
            }

            listView.BeginUpdate();
            foreach (ListViewItem item in listView.Items)
            {
                item.Selected = false;
            }
            var listItem = listView.Items.Add(new ListViewItem() { Text = itemName, Group = targetGroup });
            listItem.Selected = true;
            listItem.Focused = true;
            listItem.EnsureVisible();
            listView.EndUpdate();
            listView.Focus();

            if (itemType == "weapon")
                target_weapon.Items.Add(itemName);

            Save(this, EventArgs.Empty);
        }

        private Tuple<string, string> ShowCreateItemDialog()
        {
            using (var dialog = new Form())
            {
                dialog.Text = "Create Inventory Item";
                dialog.ClientSize = new System.Drawing.Size(380, 130);
                dialog.StartPosition = FormStartPosition.CenterParent;
                dialog.FormBorderStyle = FormBorderStyle.FixedDialog;
                dialog.MaximizeBox = false;
                dialog.MinimizeBox = false;

                var nameLabel = new Label() { Text = "Item Name:", Left = 12, Top = 18, Width = 90 };
                var nameBox = new TextBox() { Left = 108, Top = 15, Width = 255 };
                var typeLabel = new Label() { Text = "Item Type:", Left = 12, Top = 50, Width = 90 };
                var typeBox = new ComboBox() { Left = 108, Top = 47, Width = 255, DropDownStyle = ComboBoxStyle.DropDownList };
                typeBox.Items.AddRange(CreatableTypes);
                typeBox.SelectedIndex = 0;

                var createButton = new Button() { Text = "Create", Left = 208, Top = 90, Width = 75, DialogResult = DialogResult.OK };
                var cancelButton = new Button() { Text = "Cancel", Left = 288, Top = 90, Width = 75, DialogResult = DialogResult.Cancel };

                dialog.Controls.Add(nameLabel);
                dialog.Controls.Add(nameBox);
                dialog.Controls.Add(typeLabel);
                dialog.Controls.Add(typeBox);
                dialog.Controls.Add(createButton);
                dialog.Controls.Add(cancelButton);
                dialog.AcceptButton = createButton;
                dialog.CancelButton = cancelButton;

                dialog.Shown += (_, __) => nameBox.Focus();

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return null;

                if (string.IsNullOrWhiteSpace(nameBox.Text))
                {
                    MessageBox.Show(this, "Item name cannot be empty.", "Invalid Item Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return null;
                }

                return Tuple.Create(nameBox.Text.Trim(), typeBox.SelectedItem?.ToString() ?? "object");
            }
        }

        /* held_object_name and thrown_object_name are names INSIDE the game's Equipment and Thrown folders: the game puts the
           folder in front itself (INVENTORY::DATABASE::read_holdable_item_info_from_xml formats "Equipment\%s" and "Thrown\%s"),
           as vanilla's bare names (flare_held, flare) expect. OpenCAGE wrote them with the folder in front for years, which the
           game then looked for as Equipment\Equipment\flare_held - so an item saved here could no longer be held (issue 752).
           These give the bare name from any spelling the editor ever wrote or shows. (composite is the other way round: the game
           takes it as written, Pickups\ included, and only builds Pickups\<name> when it is missing - so it keeps its folder.) */
        internal static string HeldName(string value) => StripKnownPrefixes(value, "Required_Assets\\Archetypes\\Equipment\\", "Equipment\\", "Required_Assets\\Archetypes\\");
        internal static string ThrownName(string value) => StripKnownPrefixes(value, "Required_Assets\\Thrown\\", "Thrown\\", "Required_Assets\\");

        /// <summary>
        /// Every item's held and thrown names put back to the bare names the game wants (see HeldName): what an older OpenCAGE
        /// wrote with the folder in front. Returns the names of the items changed.
        /// </summary>
        internal static List<string> RepairHeldNames(XmlDocument doc)
        {
            List<string> repaired = new List<string>();
            XmlElement objects = doc?["item_database"]?["objects"];
            if (objects == null)
                return repaired;
            foreach (XmlNode node in objects.ChildNodes)
            {
                if (!(node is XmlElement item))
                    continue;
                bool changed = RepairName(item, "held_object_name", HeldName);
                changed |= RepairName(item, "thrown_object_name", ThrownName);
                if (changed)
                    repaired.Add(item.GetAttribute("name"));
            }
            return repaired;
        }

        private static bool RepairName(XmlElement item, string attribute, Func<string, string> bare)
        {
            if (!item.HasAttribute(attribute))
                return false;
            string value = item.GetAttribute(attribute);
            string name = bare(value);
            if (name.Length == 0 || name == value)
                return false;
            item.SetAttribute(attribute, name);
            return true;
        }

        internal static string StripKnownPrefixes(string value, params string[] prefixes)
        {
            if (string.IsNullOrWhiteSpace(value))
                return "";

            string normalised = value.Trim().Replace('/', '\\').TrimStart('\\');
            bool stripped;
            do
            {
                stripped = false;
                for (int i = 0; i < prefixes.Length; i++)
                {
                    string prefix = prefixes[i];
                    if (string.IsNullOrEmpty(prefix))
                        continue;
                    if (!normalised.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                        continue;
                    normalised = normalised.Substring(prefix.Length).TrimStart('\\');
                    stripped = true;
                    break;
                }
            } while (stripped && normalised.Length > 0);

            return normalised;
        }
    }
}
