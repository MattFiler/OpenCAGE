using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CathodeEditorGUI.Popups
{
    public partial class CathodeEditorGUI_HierarchyEditor : OpenCAGE.Popups.OCGalleryWindow
    {
        public CathodeEditorGUI_HierarchyEditor()
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            Theming.ThemeManager.ApplyToForm(this);
        }
    }
}
