using OpenCAGE.Popups.Base;
using System.Windows.Forms;

namespace OpenCAGE.ConfigEditors
{
    public partial class BlueprintEditorDocs : OpenCAGE.Popups.OCGalleryWindow
    {
        public BlueprintEditorDocs() : base()
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
        }
    }
}
