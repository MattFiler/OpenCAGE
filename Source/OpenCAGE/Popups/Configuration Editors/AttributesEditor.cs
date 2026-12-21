using CATHODE;
using OpenCAGE.Popups.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Xml;

namespace OpenCAGE.ConfigEditors
{
    public partial class AttributesEditor : OpenCAGE.Popups.OCGalleryWindow
    {
        List<BML> _selectedCharacter;

        public AttributesEditor() : base()
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            BaseWindow.EnableDocumentation(this, "https://opencage.co.uk/docs/configs/attributes/");
            ConfigEditorUtils.ExpandNumericRanges(this.Controls);

            LoadBehaviourTrees();

            Character_Sound.BeginUpdate();
            Character_Sound.Items.Add("PLAYER1");
            Character_Sound.Items.Add("PLAYER2");
            Character_Sound.Items.Add("ALIEN");
            Character_Sound.Items.Add("FACEHUGGER");
            Character_Sound.Items.Add("ANDROID");
            Character_Sound.Items.Add("CIVILIAN");
            Character_Sound.Items.Add("SECURITY_GUARD");
            Character_Sound.EndUpdate();

            TargetingSystem.BeginUpdate();
            TargetingSystem.Items.Add("TM_NONE");
            TargetingSystem.Items.Add("TM_ALIEN");
            TargetingSystem.Items.Add("TM_FACEHUGGER");
            TargetingSystem.Items.Add("TM_ANDROID");
            TargetingSystem.Items.Add("TM_HUMAN");
            TargetingSystem.Items.Add("TM_PLAYER");
            TargetingSystem.EndUpdate();

            ATTACK_GROUP.BeginUpdate();
            ATTACK_GROUP.Items.Add("AT_NONE");
            ATTACK_GROUP.Items.Add("AT_FHUGGER");
            ATTACK_GROUP.Items.Add("AT_ANDROID");
            ATTACK_GROUP.Items.Add("AT_HUMAN");
            ATTACK_GROUP.Items.Add("AT_ALIEN");
            ATTACK_GROUP.EndUpdate();

            BML attributeTypes = new BML(Singleton.PathToAI + "\\DATA\\CHR_INFO\\ATTRIBUTES\\ATTRIBUTES.BML");
            characters.BeginUpdate();
            try
            {
                var attributes = attributeTypes.Loaded ? attributeTypes.Content?["Attributes"] : null;
                if (attributes != null)
                {
                    foreach (XmlElement attribute in attributes)
                    {
                        string name = attribute?["Name"]?.InnerText;
                        if (!string.IsNullOrEmpty(name))
                            characters.Items.Add(name);
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.Log("AttributesEditor", "Failed to enumerate attributes: " + ex.Message);
            }
            characters.EndUpdate();

            if (characters.Items.Count == 0)
            {
                MessageBox.Show(
                    "Could not load character attribute definitions from ATTRIBUTES.BML.",
                    "Attributes Editor",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            this.FormClosing += AttributesEditor_FormClosing;
            this.Activated += AttributesEditor_Activated;
            CloseOnConfigReset();
            //Global: says so, and shows who uses each set and which are spare
            ConfigRecordsBanner.Attach(this, ConfigRecords.Kind.Attributes, () => characters.Text);
        }

        private static string BehaviourTreesPath => Singleton.PathToAI + "\\DATA\\BINARY_BEHAVIOR\\_DIRECTORY_CONTENTS.BML";
        private DateTime _behaviourTreesWritten = DateTime.MinValue;
        private string _missingBehaviourTree = null;
        private string _loadedBehaviourTree = null;
        private bool _behaviourTreeChanged = false;
        private bool _closingForReset = false;

        protected override void OnConfigsReset()
        {
            _closingForReset = true;
            base.OnConfigsReset();
        }

        /* The trees a class can use: every tree in the directory, which the Behaviour Tree Editor adds new ones to */
        private void LoadBehaviourTrees()
        {
            _behaviourTreesWritten = File.Exists(BehaviourTreesPath) ? File.GetLastWriteTimeUtc(BehaviourTreesPath) : DateTime.MinValue;
            BML behaviourTrees = new BML(BehaviourTreesPath);
            Behavior_Tree.BeginUpdate();
            Behavior_Tree.Items.Clear();
            _missingBehaviourTree = null;
            try
            {
                var behaviours = behaviourTrees.Loaded ? behaviourTrees.Content?["DIR"] : null;
                if (behaviours != null)
                {
                    foreach (XmlElement behaviour in behaviours)
                    {
                        if (behaviour.Name != "File")
                            continue;

                        Behavior_Tree.Items.Add(Path.GetFileNameWithoutExtension(behaviour.GetAttribute("name")));
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.Log("AttributesEditor", "Failed to enumerate behaviour trees: " + ex.Message);
            }
            Behavior_Tree.EndUpdate();
        }

        /* A tree made in the Behaviour Tree Editor while this was open is offered as soon as the user comes back */
        private void AttributesEditor_Activated(object sender, EventArgs e)
        {
            DateTime written = File.Exists(BehaviourTreesPath) ? File.GetLastWriteTimeUtc(BehaviourTreesPath) : DateTime.MinValue;
            if (written == _behaviourTreesWritten)
                return;

            //Reloading the list clears the selection: show the class again rather than saving a blank tree into it
            ConfigEditorUtils.Unsubscribe(this.Controls, Save);
            LoadBehaviourTrees();
            if (characters.SelectedIndex >= 0)
                characters_SelectedIndexChanged(characters, EventArgs.Empty);
        }

        private void AttributesEditor_Load(object sender, EventArgs e)
        {
            if (characters.Items.Count == 0)
                return;

            // Ensure missing attributes exist on each character file, but don't crash the whole editor on one bad BML
            for (int i = 0; i < characters.Items.Count; i++)
            {
                try
                {
                    characters.SelectedIndex = i;
                    if (_selectedCharacter == null || _selectedCharacter.Count == 0 || !_selectedCharacter[0].Loaded)
                        continue;
                    Save(null, EventArgs.Empty);
                }
                catch (Exception ex)
                {
                    Debug.Log("AttributesEditor", "Migrate failed for " + characters.Items[i] + ": " + ex.Message);
                }
            }

            try
            {
                characters.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                Debug.Log("AttributesEditor", "Failed to select first character: " + ex.Message);
            }
        }

        private void AttributesEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            ConfigEditorUtils.Unsubscribe(this.Controls, Save);
            this.FormClosing -= AttributesEditor_FormClosing;

            //Each level lists the trees its characters can run, and only saving a level brings its list up to date: a
            //class moved onto a tree a level doesn't list crashes the game there. Revert Configs says this itself, and an AI
            //assistant's write that closes this window hears it in the tool's result.
            if (_behaviourTreeChanged && !_closingForReset && System.Threading.Volatile.Read(ref OpenCAGE.MCP.McpDialogs.UiDepth) == 0)
            {
                string behaviourTrees = BehaviourTreeLevels.Describe();
                if (behaviourTrees != null)
                    MessageBox.Show(behaviourTrees, "Behaviour trees changed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void characters_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConfigEditorUtils.Unsubscribe(this.Controls, Save);

            _selectedCharacter = new List<BML>();
            if (string.IsNullOrWhiteSpace(characters.Text))
                return;

            string attributePath = Singleton.PathToAI + "\\DATA\\CHR_INFO\\ATTRIBUTES\\" + characters.Text + ".BML";
            BML primary = new BML(attributePath);
            _selectedCharacter.Add(primary);

            if (!primary.Loaded)
            {
                MessageBox.Show(
                    "Failed to load character attributes:\n" + attributePath,
                    "Attributes load failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                while (true)
                {
                    XmlElement attributeRoot = _selectedCharacter[_selectedCharacter.Count - 1].Content?["Attribute"];
                    string template = attributeRoot?["Template_Name"]?.InnerText;
                    if (string.IsNullOrEmpty(template))
                        break;

                    string templatePath = Singleton.PathToAI + "\\DATA\\CHR_INFO\\ATTRIBUTES\\" + template + ".BML";
                    BML templateBml = new BML(templatePath);
                    if (!templateBml.Loaded)
                        break;

                    _selectedCharacter.Add(templateBml);
                }
            }
            catch (Exception ex)
            {
                Debug.Log("AttributesEditor", "Template chain failed: " + ex.Message);
            }

            //Each file in the template chain is read once for all the fields, not once per field
            using (ConfigEditorUtils.ReadOnce())
                ShowCharacterFields();

            ConfigEditorUtils.Subscribe(this.Controls, Save);
        }

        /* Fill every field from the selected character, falling back through its templates */
        private void ShowCharacterFields()
        {
            ConfigEditorUtils.SetNumber(_selectedCharacter, Max_Health, "Attribute", "Health", "Max_Health");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Injured_State_1, "Attribute", "Health", "Injured_State_1");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Injured_State_2, "Attribute", "Health", "Injured_State_2");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Injured_State_3, "Attribute", "Health", "Injured_State_3");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Health_Regeneration_Rate, "Attribute", "Health", "Health_Regeneration_Rate");
            //A class can name a tree the directory no longer has (deleted, or lost to Revert Configs). The list can only show
            //what it holds, and saving writes what it shows, so keep the name in it rather than save another class's tree
            if (_missingBehaviourTree != null)
                Behavior_Tree.Items.Remove(_missingBehaviourTree);
            _missingBehaviourTree = null;
            _loadedBehaviourTree = _selectedCharacter.Select(c => ConfigEditorUtils.ContentOf(c)?["Attribute"]?["Behavior"]?["Behavior_Tree"]?.InnerText).FirstOrDefault(t => t != null);
            if (_loadedBehaviourTree != null && !Behavior_Tree.Items.Contains(_loadedBehaviourTree))
            {
                Behavior_Tree.Items.Add(_loadedBehaviourTree);
                _missingBehaviourTree = _loadedBehaviourTree;
            }
            ConfigEditorUtils.SetCombo(_selectedCharacter, Behavior_Tree, "Attribute", "Behavior", "Behavior_Tree");
            ConfigEditorUtils.SetCombo(_selectedCharacter, ATTACK_GROUP, "Attribute", "Behavior", "ATTACK_GROUP");
            ConfigEditorUtils.SetCombo(_selectedCharacter, TargetingSystem, "Attribute", "Behavior", "TargetingSystem");
            ConfigEditorUtils.SetNumber(_selectedCharacter, alien_stun_damage_guage_decrease_per_sec, "Attribute", "Defence", "alien_stun_damage_guage_decrease_per_sec");
            ConfigEditorUtils.SetNumber(_selectedCharacter, EMP_Stunned_Damage_Taken_Multiplier, "Attribute", "Defence", "EMP_Stunned_Damage_Taken_Multiplier");
            ConfigEditorUtils.SetNumber(_selectedCharacter, put_melee_weapon_away_time, "Attribute", "Putting_weapons_away", "put_melee_weapon_away_time");
            ConfigEditorUtils.SetNumber(_selectedCharacter, percentage_chance_of_shooting_over_cover_vs_side, "Attribute", "Attack", "NPC_Shooting", "Cover", "percentage_chance_of_shooting_over_cover_vs_side");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Min_Non_Shooting_In_Cover_Interval_Time, "Attribute", "Attack", "NPC_Shooting", "Cover", "Min_Non_Shooting_In_Cover_Interval_Time");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Max_Non_Shooting_In_Cover_Interval_Time, "Attribute", "Attack", "NPC_Shooting", "Cover", "Max_Non_Shooting_In_Cover_Interval_Time");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Min_Shooting_In_Cover_Interval_Time, "Attribute", "Attack", "NPC_Shooting", "Cover", "Min_Shooting_In_Cover_Interval_Time");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Max_Shooting_In_Cover_Interval_Time, "Attribute", "Attack", "NPC_Shooting", "Cover", "Max_Shooting_In_Cover_Interval_Time");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Damage_From_Hit, "Attribute", "Attack", "Melee_Damage", "Damage_From_Hit");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Damage_From_Grapple_Break, "Attribute", "Attack", "Melee_Damage", "Damage_From_Grapple_Break");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Grapple_Damage_Per_Tick, "Attribute", "Attack", "Melee_Damage", "Grapple_Damage_Per_Tick");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Grapple_Attack_Interval, "Attribute", "Attack", "Melee_Damage", "Grapple_Attack_Interval");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Grapple_Attack_Interval_After_Block, "Attribute", "Attack", "Melee_Damage", "Grapple_Attack_Interval_After_Block");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Grapple_Gauge_Decay_Rate, "Attribute", "Attack", "Melee_Damage", "Grapple_Gauge_Decay_Rate");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Grapple_Gauge_Presses_Required, "Attribute", "Attack", "Melee_Damage", "Grapple_Gauge_Presses_Required");
            ConfigEditorUtils.SetNumber(_selectedCharacter, min_time_between_shots, "Attribute", "Attack", "NPC_Shooting", "Rate_of_Fire", "min_time_between_shots");
            ConfigEditorUtils.SetNumber(_selectedCharacter, max_time_between_shots, "Attribute", "Attack", "NPC_Shooting", "Rate_of_Fire", "max_time_between_shots");
            ConfigEditorUtils.SetNumber(_selectedCharacter, min_time_between_shots_for_shotgun, "Attribute", "Attack", "NPC_Shooting", "Rate_of_Fire", "min_time_between_shots_for_shotgun");
            ConfigEditorUtils.SetNumber(_selectedCharacter, max_time_between_shots_for_shotgun, "Attribute", "Attack", "NPC_Shooting", "Rate_of_Fire", "max_time_between_shots_for_shotgun");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Max_Aiming_Accuracy_Normalised_Value, "Attribute", "Attack", "NPC_Shooting", "Aiming", "Max_Aiming_Accuracy_Normalised_Value");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Min_Aiming_Accuracy_Normalised_Value, "Attribute", "Attack", "NPC_Shooting", "Aiming", "Min_Aiming_Accuracy_Normalised_Value");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Min_Shooting_Interval_Time, "Attribute", "Attack", "NPC_Shooting", "Interval", "Min_Shooting_Interval_Time");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Max_Shooting_Interval_Time, "Attribute", "Attack", "NPC_Shooting", "Interval", "Max_Shooting_Interval_Time");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Max_Non_Shooting_Interval_Time, "Attribute", "Attack", "NPC_Shooting", "Interval", "Max_Non_Shooting_Interval_Time");
            ConfigEditorUtils.SetNumber(_selectedCharacter, Min_Non_Shooting_Interval_Time, "Attribute", "Attack", "NPC_Shooting", "Interval", "Min_Non_Shooting_Interval_Time");
            ConfigEditorUtils.SetNumber(_selectedCharacter, stop_shooting_if_no_visual_after_time, "Attribute", "Attack", "NPC_Shooting", "stop_shooting_if_no_visual_after_time");
            ConfigEditorUtils.SetNumber(_selectedCharacter, min_delay_before_shooting, "Attribute", "Attack", "min_delay_before_shooting");
            ConfigEditorUtils.SetNumber(_selectedCharacter, max_delay_before_shooting, "Attribute", "Attack", "max_delay_before_shooting");
            ConfigEditorUtils.SetNumber(_selectedCharacter, cover_job_minimum_distance_to_player, "Attribute", "Cover", "cover_job_minimum_distance_to_player");
            ConfigEditorUtils.SetNumber(_selectedCharacter, footstep_loudness_maxed_out_speed, "Attribute", "Footsteps_sense_generation", "footstep_loudness_maxed_out_speed");
            ConfigEditorUtils.SetNumber(_selectedCharacter, footstep_loudness_min_speed_considered, "Attribute", "Footsteps_sense_generation", "footstep_loudness_min_speed_considered");
            ConfigEditorUtils.SetNumber(_selectedCharacter, footstep_loudness_min_clamped_input_loudness, "Attribute", "Footsteps_sense_generation", "footstep_loudness_min_clamped_input_loudness");
            ConfigEditorUtils.SetNumber(_selectedCharacter, footstep_loudness_max_clamped_input_loudness, "Attribute", "Footsteps_sense_generation", "footstep_loudness_max_clamped_input_loudness");
            ConfigEditorUtils.SetNumber(_selectedCharacter, footstep_loudness_min_scaled_output_loudness, "Attribute", "Footsteps_sense_generation", "footstep_loudness_min_scaled_output_loudness");
            ConfigEditorUtils.SetNumber(_selectedCharacter, footstep_loudness_max_scaled_output_loudness, "Attribute", "Footsteps_sense_generation", "footstep_loudness_max_scaled_output_loudness");
            ConfigEditorUtils.SetNumber(_selectedCharacter, footstep_loudness_crouch_multiplier, "Attribute", "Footsteps_sense_generation", "footstep_loudness_crouch_multiplier");
            ConfigEditorUtils.SetNumber(_selectedCharacter, hiding_max_search_time, "Attribute", "Hiding", "hiding_max_search_time");
            ConfigEditorUtils.SetNumber(_selectedCharacter, hiding_search_radius, "Attribute", "Hiding", "hiding_search_radius");
            ConfigEditorUtils.SetNumber(_selectedCharacter, hiding_post_search_exclusion_radius, "Attribute", "Hiding", "hiding_post_search_exclusion_radius");
            ConfigEditorUtils.SetNumber(_selectedCharacter, hiding_max_QTE_selection_weighting, "Attribute", "Hiding", "hiding_max_QTE_selection_weighting");
            ConfigEditorUtils.SetNumber(_selectedCharacter, hiding_hearing_range, "Attribute", "Hiding", "hiding_hearing_range");
            ConfigEditorUtils.SetCombo(_selectedCharacter, Character_Sound, "Attribute", "Sound_Attributes", "Character_Sound");
            ConfigEditorUtils.SetNumber(_selectedCharacter, max_range_to_search_for_IDLE_job, "Attribute", "Job_Behaviour", "max_range_to_search_for_IDLE_job");
            ConfigEditorUtils.SetNumber(_selectedCharacter, min_time_between_idles_for_stalk, "Attribute", "Job_Behaviour", "min_time_between_idles_for_stalk");
        }

        private void Save(object sender, EventArgs e)
        {
            if (_selectedCharacter == null || _selectedCharacter.Count == 0 || _selectedCharacter[0] == null || !_selectedCharacter[0].Loaded)
                return;

            var doc = _selectedCharacter[0].Content;
            if (doc == null)
                return;

            if (Max_Health.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Health", "Max_Health").InnerText = ConfigEditorUtils.NumberText(Max_Health);
            if (Injured_State_1.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Health", "Injured_State_1").InnerText = ConfigEditorUtils.NumberText(Injured_State_1);
            if (Injured_State_2.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Health", "Injured_State_2").InnerText = ConfigEditorUtils.NumberText(Injured_State_2);
            if (Injured_State_3.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Health", "Injured_State_3").InnerText = ConfigEditorUtils.NumberText(Injured_State_3);
            if (Health_Regeneration_Rate.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Health", "Health_Regeneration_Rate").InnerText = ConfigEditorUtils.NumberText(Health_Regeneration_Rate);
            if (Behavior_Tree.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Behavior", "Behavior_Tree").InnerText = Behavior_Tree.Text;
            if (Behavior_Tree.Enabled && Behavior_Tree.Text != _loadedBehaviourTree)
            {
                _behaviourTreeChanged = true;
                _loadedBehaviourTree = Behavior_Tree.Text;
            }
            if (ATTACK_GROUP.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Behavior", "ATTACK_GROUP").InnerText = ATTACK_GROUP.Text;
            if (TargetingSystem.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Behavior", "TargetingSystem").InnerText = TargetingSystem.Text;
            if (alien_stun_damage_guage_decrease_per_sec.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Defence", "alien_stun_damage_guage_decrease_per_sec").InnerText = ConfigEditorUtils.NumberText(alien_stun_damage_guage_decrease_per_sec);
            if (EMP_Stunned_Damage_Taken_Multiplier.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Defence", "EMP_Stunned_Damage_Taken_Multiplier").InnerText = ConfigEditorUtils.NumberText(EMP_Stunned_Damage_Taken_Multiplier);
            if (put_melee_weapon_away_time.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Putting_weapons_away", "put_melee_weapon_away_time").InnerText = ConfigEditorUtils.NumberText(put_melee_weapon_away_time);
            if (percentage_chance_of_shooting_over_cover_vs_side.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Cover", "percentage_chance_of_shooting_over_cover_vs_side").InnerText = ConfigEditorUtils.NumberText(percentage_chance_of_shooting_over_cover_vs_side);
            if (Min_Non_Shooting_In_Cover_Interval_Time.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Cover", "Min_Non_Shooting_In_Cover_Interval_Time").InnerText = ConfigEditorUtils.NumberText(Min_Non_Shooting_In_Cover_Interval_Time);
            if (Max_Non_Shooting_In_Cover_Interval_Time.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Cover", "Max_Non_Shooting_In_Cover_Interval_Time").InnerText = ConfigEditorUtils.NumberText(Max_Non_Shooting_In_Cover_Interval_Time);
            if (Min_Shooting_In_Cover_Interval_Time.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Cover", "Min_Shooting_In_Cover_Interval_Time").InnerText = ConfigEditorUtils.NumberText(Min_Shooting_In_Cover_Interval_Time);
            if (Max_Shooting_In_Cover_Interval_Time.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Cover", "Max_Shooting_In_Cover_Interval_Time").InnerText = ConfigEditorUtils.NumberText(Max_Shooting_In_Cover_Interval_Time);
            if (Damage_From_Hit.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "Melee_Damage", "Damage_From_Hit").InnerText = ConfigEditorUtils.NumberText(Damage_From_Hit);
            if (Damage_From_Grapple_Break.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "Melee_Damage", "Damage_From_Grapple_Break").InnerText = ConfigEditorUtils.NumberText(Damage_From_Grapple_Break);
            if (Grapple_Damage_Per_Tick.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "Melee_Damage", "Grapple_Damage_Per_Tick").InnerText = ConfigEditorUtils.NumberText(Grapple_Damage_Per_Tick);
            if (Grapple_Attack_Interval.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "Melee_Damage", "Grapple_Attack_Interval").InnerText = ConfigEditorUtils.NumberText(Grapple_Attack_Interval);
            if (Grapple_Attack_Interval_After_Block.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "Melee_Damage", "Grapple_Attack_Interval_After_Block").InnerText = ConfigEditorUtils.NumberText(Grapple_Attack_Interval_After_Block);
            if (Grapple_Gauge_Decay_Rate.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "Melee_Damage", "Grapple_Gauge_Decay_Rate").InnerText = ConfigEditorUtils.NumberText(Grapple_Gauge_Decay_Rate);
            if (Grapple_Gauge_Presses_Required.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "Melee_Damage", "Grapple_Gauge_Presses_Required").InnerText = ConfigEditorUtils.NumberText(Grapple_Gauge_Presses_Required);
            if (min_time_between_shots.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Rate_of_Fire", "min_time_between_shots").InnerText = ConfigEditorUtils.NumberText(min_time_between_shots);
            if (max_time_between_shots.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Rate_of_Fire", "max_time_between_shots").InnerText = ConfigEditorUtils.NumberText(max_time_between_shots);
            if (min_time_between_shots_for_shotgun.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Rate_of_Fire", "min_time_between_shots_for_shotgun").InnerText = ConfigEditorUtils.NumberText(min_time_between_shots_for_shotgun);
            if (max_time_between_shots_for_shotgun.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Rate_of_Fire", "max_time_between_shots_for_shotgun").InnerText = ConfigEditorUtils.NumberText(max_time_between_shots_for_shotgun);
            if (Max_Aiming_Accuracy_Normalised_Value.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Aiming", "Max_Aiming_Accuracy_Normalised_Value").InnerText = ConfigEditorUtils.NumberText(Max_Aiming_Accuracy_Normalised_Value);
            if (Min_Aiming_Accuracy_Normalised_Value.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Aiming", "Min_Aiming_Accuracy_Normalised_Value").InnerText = ConfigEditorUtils.NumberText(Min_Aiming_Accuracy_Normalised_Value);
            if (Min_Shooting_Interval_Time.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Interval", "Min_Shooting_Interval_Time").InnerText = ConfigEditorUtils.NumberText(Min_Shooting_Interval_Time);
            if (Max_Shooting_Interval_Time.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Interval", "Max_Shooting_Interval_Time").InnerText = ConfigEditorUtils.NumberText(Max_Shooting_Interval_Time);
            if (Max_Non_Shooting_Interval_Time.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Interval", "Max_Non_Shooting_Interval_Time").InnerText = ConfigEditorUtils.NumberText(Max_Non_Shooting_Interval_Time);
            if (Min_Non_Shooting_Interval_Time.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "Interval", "Min_Non_Shooting_Interval_Time").InnerText = ConfigEditorUtils.NumberText(Min_Non_Shooting_Interval_Time);
            if (stop_shooting_if_no_visual_after_time.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "NPC_Shooting", "stop_shooting_if_no_visual_after_time").InnerText = ConfigEditorUtils.NumberText(stop_shooting_if_no_visual_after_time);
            if (min_delay_before_shooting.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "min_delay_before_shooting").InnerText = ConfigEditorUtils.NumberText(min_delay_before_shooting);
            if (max_delay_before_shooting.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Attack", "max_delay_before_shooting").InnerText = ConfigEditorUtils.NumberText(max_delay_before_shooting);
            if (cover_job_minimum_distance_to_player.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Cover", "cover_job_minimum_distance_to_player").InnerText = ConfigEditorUtils.NumberText(cover_job_minimum_distance_to_player);
            if (footstep_loudness_maxed_out_speed.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Footsteps_sense_generation", "footstep_loudness_maxed_out_speed").InnerText = ConfigEditorUtils.NumberText(footstep_loudness_maxed_out_speed);
            if (footstep_loudness_min_speed_considered.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Footsteps_sense_generation", "footstep_loudness_min_speed_considered").InnerText = ConfigEditorUtils.NumberText(footstep_loudness_min_speed_considered);
            if (footstep_loudness_min_clamped_input_loudness.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Footsteps_sense_generation", "footstep_loudness_min_clamped_input_loudness").InnerText = ConfigEditorUtils.NumberText(footstep_loudness_min_clamped_input_loudness);
            if (footstep_loudness_max_clamped_input_loudness.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Footsteps_sense_generation", "footstep_loudness_max_clamped_input_loudness").InnerText = ConfigEditorUtils.NumberText(footstep_loudness_max_clamped_input_loudness);
            if (footstep_loudness_min_scaled_output_loudness.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Footsteps_sense_generation", "footstep_loudness_min_scaled_output_loudness").InnerText = ConfigEditorUtils.NumberText(footstep_loudness_min_scaled_output_loudness);
            if (footstep_loudness_max_scaled_output_loudness.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Footsteps_sense_generation", "footstep_loudness_max_scaled_output_loudness").InnerText = ConfigEditorUtils.NumberText(footstep_loudness_max_scaled_output_loudness);
            if (footstep_loudness_crouch_multiplier.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Footsteps_sense_generation", "footstep_loudness_crouch_multiplier").InnerText = ConfigEditorUtils.NumberText(footstep_loudness_crouch_multiplier);
            if (hiding_max_search_time.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Hiding", "hiding_max_search_time").InnerText = ConfigEditorUtils.NumberText(hiding_max_search_time);
            if (hiding_search_radius.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Hiding", "hiding_search_radius").InnerText = ConfigEditorUtils.NumberText(hiding_search_radius);
            if (hiding_post_search_exclusion_radius.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Hiding", "hiding_post_search_exclusion_radius").InnerText = ConfigEditorUtils.NumberText(hiding_post_search_exclusion_radius);
            if (hiding_max_QTE_selection_weighting.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Hiding", "hiding_max_QTE_selection_weighting").InnerText = ConfigEditorUtils.NumberText(hiding_max_QTE_selection_weighting);
            if (hiding_hearing_range.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Hiding", "hiding_hearing_range").InnerText = ConfigEditorUtils.NumberText(hiding_hearing_range);
            if (Character_Sound.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Sound_Attributes", "Character_Sound").InnerText = Character_Sound.Text;
            if (max_range_to_search_for_IDLE_job.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Job_Behaviour", "max_range_to_search_for_IDLE_job").InnerText = ConfigEditorUtils.NumberText(max_range_to_search_for_IDLE_job);
            if (min_time_between_idles_for_stalk.Enabled) ConfigEditorUtils.EnsureChildElements(doc, "Attribute", "Job_Behaviour", "min_time_between_idles_for_stalk").InnerText = ConfigEditorUtils.NumberText(min_time_between_idles_for_stalk);

            _selectedCharacter[0].Content = doc;
            _selectedCharacter[0].Save();

            Steam.UnlockAchievement(Steam.Achievements.CONFIG_MODIFIED);
        }
    }
}
