using OpenCAGE.Popups.Base;
using OpenCAGE.RuntimeUtilsConnection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OpenCAGE.ConfigEditors
{
    public partial class HairAndSkinShadingEditor : OpenCAGE.Popups.OCGalleryWindow
    {
        //Keys the files don't have (the stock hair file has no alpha_threshold_shadow): their boxes show the editor's own default,
        //which needn't be what the game uses without the key, so such a key is only written, and sent over Live Link, once its box is changed
        private readonly HashSet<NumericUpDown> _notInFile = new HashSet<NumericUpDown>();

        public HairAndSkinShadingEditor() : base()
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            OpenCAGE.Popups.Base.BaseWindow.EnableDocumentation(this, "https://opencage.co.uk/docs/configs/hair-and-skin-shading/");
            ConfigEditorUtils.ExpandNumericRanges(this.Controls);

            string[] skin = File.ReadAllLines(Singleton.PathToAI + "/DATA/SKIN_SHADING_SETTINGS.TXT");
            GetValue(skin, "scattering_radius", scattering_radius);
            GetValue(skin, "scattering_saturation", scattering_saturation);

            string[] hair = File.ReadAllLines(Singleton.PathToAI + "/DATA/HAIR_SHADING_SETTINGS.TXT");
            GetValue(hair, "alpha_threshold", alpha_threshold);
            GetValue(hair, "alpha_threshold_shadow", alpha_threshold_shadow);
            GetValue(hair, "primary_spec_level", primary_spec_level);
            GetValue(hair, "secondary_spec_level", secondary_spec_level);
            GetValue(hair, "primary_spec_width", primary_spec_width);
            GetValue(hair, "secondary_spec_width", secondary_spec_width);
            GetValue(hair, "spec_separation", spec_separation);
            GetValue(hair, "diffuse_level", diffuse_level);
            GetValue(hair, "base_absorption", base_absorption);
            GetValue(hair, "absorption_rate", absorption_rate);
            GetValue(hair, "ao_absorption", ao_absorption);
            GetValue(hair, "scatter_dist_rate", scatter_dist_rate);
            GetValue(hair, "occlusion_rate", occlusion_rate);
            GetValue(hair, "occlusion_bias", occlusion_bias);
            GetValue(hair, "occlusion_ao_infl", occlusion_ao_infl);
            GetValue(hair, "specular_occlusion", specular_occlusion);
            GetValue(hair, "specular_ao", specular_ao);
            GetValue(hair, "softening_length", softening_length);
            GetValue(hair, "softening_normal_bias", softening_normal_bias);
            GetValue(hair, "softening_distance_rate", softening_distance_rate);

            ConfigEditorUtils.Subscribe(this.Controls, Save);
            this.FormClosing += HairAndSkinShadingEditor_FormClosing;
            CloseOnConfigReset();

            //The game reads these when a level loads; with Live Link connected each change reaches it at once
            LiveSettings.Attach(this, liveStatus,
                (LiveLink.SettingsFile.SkinShading, () => LiveSettings.Values(InFile(scattering_radius, scattering_saturation))),
                (LiveLink.SettingsFile.HairShading, () => LiveSettings.Values(InFile(alpha_threshold, alpha_threshold_shadow, primary_spec_level, secondary_spec_level,
                    primary_spec_width, secondary_spec_width, spec_separation, diffuse_level, base_absorption, absorption_rate, ao_absorption, scatter_dist_rate,
                    occlusion_rate, occlusion_bias, occlusion_ao_infl, specular_occlusion, specular_ao, softening_length, softening_normal_bias, softening_distance_rate))));
        }

        //The boxes whose keys are in the files, or which have been changed since
        private NumericUpDown[] InFile(params NumericUpDown[] updowns)
        {
            return updowns.Where(o => !_notInFile.Contains(o)).ToArray();
        }

        private void HairAndSkinShadingEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.FormClosing -= HairAndSkinShadingEditor_FormClosing;
            ConfigEditorUtils.Unsubscribe(this.Controls, Save);
        }

        private void GetValue(string[] config, string name, NumericUpDown updown)
        {
            foreach (string value in config)
            {
                if (IsKey(value, name))
                {
                    ConfigEditorUtils.SetNumericFromText(updown, value.Substring(value.IndexOf('=') + 1));
                    return;
                }
            }
            _notInFile.Add(updown);
        }

        private void Save(object sender, EventArgs e)
        {
            //A box changed by the user is written from now on, whether or not the file had its key
            if (sender is NumericUpDown edited)
                _notInFile.Remove(edited);

            //Edited in place: the stock files carry keys this editor has no control for (glint_intensity,
            //sub_strand_frequency...) and they should survive a save rather than vanish on the first edit
            string skinPath = Singleton.PathToAI + "/DATA/SKIN_SHADING_SETTINGS.TXT";
            List<string> skin = File.Exists(skinPath) ? File.ReadAllLines(skinPath).ToList() : new List<string>();
            SetValue(skin, "scattering_radius", scattering_radius);
            SetValue(skin, "scattering_saturation", scattering_saturation);
            File.WriteAllLines(skinPath, skin);

            string hairPath = Singleton.PathToAI + "/DATA/HAIR_SHADING_SETTINGS.TXT";
            List<string> hair = File.Exists(hairPath) ? File.ReadAllLines(hairPath).ToList() : new List<string>();
            SetValue(hair, "alpha_threshold", alpha_threshold);
            SetValue(hair, "alpha_threshold_shadow", alpha_threshold_shadow);
            SetValue(hair, "primary_spec_level", primary_spec_level);
            SetValue(hair, "secondary_spec_level", secondary_spec_level);
            SetValue(hair, "primary_spec_width", primary_spec_width);
            SetValue(hair, "secondary_spec_width", secondary_spec_width);
            SetValue(hair, "spec_separation", spec_separation);
            SetValue(hair, "diffuse_level", diffuse_level);
            SetValue(hair, "base_absorption", base_absorption);
            SetValue(hair, "absorption_rate", absorption_rate);
            SetValue(hair, "ao_absorption", ao_absorption);
            SetValue(hair, "scatter_dist_rate", scatter_dist_rate);
            SetValue(hair, "occlusion_rate", occlusion_rate);
            SetValue(hair, "occlusion_bias", occlusion_bias);
            SetValue(hair, "occlusion_ao_infl", occlusion_ao_infl);
            SetValue(hair, "specular_occlusion", specular_occlusion);
            SetValue(hair, "specular_ao", specular_ao);
            SetValue(hair, "softening_length", softening_length);
            SetValue(hair, "softening_normal_bias", softening_normal_bias);
            SetValue(hair, "softening_distance_rate", softening_distance_rate);
            File.WriteAllLines(hairPath, hair);
            LiveSettings.Changed(LiveLink.SettingsFile.SkinShading, LiveLink.SettingsFile.HairShading);

            Steam.UnlockAchievement(Steam.Achievements.CONFIG_MODIFIED);
        }

        private void SetValue(List<string> config, string name, NumericUpDown updown)
        {
            string line = name + "=" + ConfigEditorUtils.NumberText(updown);
            for (int i = 0; i < config.Count; i++)
            {
                if (!IsKey(config[i], name)) continue;
                //A line the game reads that already holds this number keeps its spelling ("1.0", "1.500000"), so a save changes only what was edited
                if (config[i].StartsWith(name + "=") && decimal.TryParse(config[i].Substring(name.Length + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out decimal current) && current == updown.Value)
                    return;
                config[i] = line;
                return;
            }
            if (!_notInFile.Contains(updown))
                config.Add(line);
        }

        //"key=1", " key = 1": the same key, so a spaced line is replaced rather than left beside the new one (the game itself
        //only reads a key written at the very start of its line, straight before the '=')
        internal static bool IsKey(string line, string name)
        {
            int eq = line.IndexOf('=');
            return eq >= 0 && line.Substring(0, eq).Trim() == name;
        }
    }
}
