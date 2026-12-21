using CATHODE;
using CATHODE.Scripting;
using CATHODE.Scripting.Internal;
using OpenCAGE.DockPanels;
using OpenCAGE.Popups.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;

namespace OpenCAGE
{
    public partial class RenameGeneric : OpenCAGE.Popups.OCGalleryWindow
    {
        public Action<string> OnRenamed;
        /// <summary>Optional: why a name can't be used (shown, and the window stays open), or null when it can.</summary>
        public Func<string, string> Validate;

        public RenameGeneric(string initialText, RenameGenericContent content) : base(WindowClosesOn.COMMANDS_RELOAD | WindowClosesOn.NEW_COMPOSITE_SELECTION)
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            
            entity_name.Text = initialText;

            this.Text = content.Title;
            label1.Text = content.Description;
            save_entity_name.Text = content.ButtonText;
        }

        private void save_entity_name_Click(object sender, EventArgs e)
        {
            if (entity_name.Text == "") return;

            string problem = Validate?.Invoke(entity_name.Text);
            if (problem != null)
            {
                MessageBox.Show(problem, "Can't use this name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OnRenamed?.Invoke(entity_name.Text);
            this.Close();
        }

        public class RenameGenericContent
        {
            public string Title;
            public string Description;
            public string ButtonText;
        }
    }
}
