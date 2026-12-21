using CATHODE;
using OpenCAGE.Popups.Base;
using OpenCAGE.RuntimeUtilsConnection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.XPath;
using WeifenLuo.WinFormsUI.Docking;

namespace OpenCAGE.ConfigEditors
{
    public partial class ViewconeEditor : OpenCAGE.Popups.OCGalleryWindow
    {
        BML _activeSet = null;

        //Note to self, I think the engine supports adding in new sets. If I add one it needs adding to the difficulty settings 'ViewconeSets' too.

        public ViewconeEditor() : base()
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            BaseWindow.EnableDocumentation(this, "https://opencage.co.uk/docs/configs/viewcones/");
            ConfigEditorUtils.ExpandNumericRanges(this.Controls);

            BML viewconeTypes = new BML(Singleton.PathToAI + "\\DATA\\VIEW_CONE_SETS\\VIEWCONESETS.BML");
            var viewcones = viewconeTypes.Content["ViewconeSets"];
            viewconeSets.BeginUpdate();
            foreach (XmlElement viewcone in viewcones)
            {
                string name = viewcone["Name"].InnerText;
                switch (name)
                {
                    case "VIEWCONESET_STANDARD":
                    case "VIEWCONESET_HUMAN":
                    case "VIEWCONESET_SLEEPING": //unused? it doesnt have all sets.
                    case "VIEWCONESET_ANDROID":
                        break;
                    default:
                        // It appears the game skips any other than the ones above, so ignore them.
                        continue;
                }
                viewconeSets.Items.Add(name);
            }
            viewconeSets.EndUpdate();

            this.FormClosing += ViewconeEditor_FormClosing;
            CloseOnConfigReset();
        }

        private void ViewconeEditor_Load(object sender, EventArgs e)
        {
            viewconeSets.SelectedIndex = 0;

            //The game reads these when it starts; with Live Link connected each edit has it read them again
            LiveSettings.AttachReload(this, liveStatus, LiveSettings.ReloadableConfig.Viewcones);
        }

        private void ViewconeEditor_FormClosing(object sender, FormClosingEventArgs e)
        {
            ConfigEditorUtils.Unsubscribe(this.Controls, Save);
            this.FormClosing -= ViewconeEditor_FormClosing;
        }

        private void viewconeSets_SelectedIndexChanged(object sender, EventArgs e)
        {
            ConfigEditorUtils.Unsubscribe(this.Controls, Save);
            tabControl1.SuspendLayout();

            _activeSet = new BML(Singleton.PathToAI + "\\DATA\\VIEW_CONE_SETS\\" + viewconeSets.Text + ".BML");
            var viewcones = _activeSet.Content["ViewconeSet"]["ViewconeSettings"];

            //Pages taken off the tab control keep their window handles (a page with its viewcone controls is ~70 windows)
            //until they are disposed: dispose what is replaced - the designer's placeholder pages on open, the previous set's on a switch.
            //Their autosave handlers came off with the Unsubscribe above.
            List<TabPage> replaced = tabControl1.TabPages.Cast<TabPage>().ToList();
            tabControl1.TabPages.Clear();
            foreach (TabPage old in replaced)
                old.Dispose();

            foreach (XmlElement viewcone in viewcones)
            {
                TabPage page = new TabPage();
                ViewCone editor = new ViewCone();
                page.Controls.Add(editor);
                tabControl1.TabPages.Add(page);

                page.Text = viewcone["ViewconeSettings_type"].InnerText;
                editor.Populate(viewcone);
            }

            tabControl1.ResumeLayout();
            ConfigEditorUtils.Subscribe(this.Controls, Save);

            //Earlier builds wrote the entries as <steeringBoundary>, which the engine ignores (the character ends up blind): re-save on sight to repair the file (#604)
            if (viewcones.ChildNodes.OfType<XmlElement>().Any(o => o.Name != "ViewconeSetting"))
                Save(null, EventArgs.Empty);
        }
        
        private void Save(object sender, EventArgs e)
        {
            var doc = _activeSet.Content;

            doc["ViewconeSet"]["ViewconeSettings"].RemoveAll();
            foreach (TabPage page in tabControl1.TabPages)
            {
                XmlElement set = doc.CreateElement("ViewconeSetting"); 
                page.Controls.OfType<ViewCone>().FirstOrDefault().Save(set);
                doc["ViewconeSet"]["ViewconeSettings"].AppendChild(set);
            }

            _activeSet.Content = doc;
            _activeSet.Save();

            //Only an edit goes to the game: the saves made as another set is picked (or to repair a file) change nothing it reads
            if (sender != null && sender != viewconeSets)
                LiveSettings.ReloadAfterEdit(LiveSettings.ReloadableConfig.Viewcones);

            Steam.UnlockAchievement(Steam.Achievements.CONFIG_MODIFIED);
        }
    }
}
