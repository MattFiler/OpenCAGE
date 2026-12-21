using AlienPAK;
using CATHODE;
using CATHODE.ShaderTypes;
using CathodeLib;
using CathodeLib.Ubershaders;
using CathodeLib.ObjectExtensions;
using OpenCAGE.Modding;
using OpenCAGE.Popups.Base;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using WpfBorder = System.Windows.Controls.Border;
using WpfButton = System.Windows.Controls.Button;
using WpfCheckBox = System.Windows.Controls.CheckBox;
using WpfGroupBox = System.Windows.Controls.GroupBox;
using WpfImage = System.Windows.Controls.Image;
using WpfOrientation = System.Windows.Controls.Orientation;
using WpfScrollViewer = System.Windows.Controls.ScrollViewer;
using WpfStackPanel = System.Windows.Controls.StackPanel;
using WpfTabItem = System.Windows.Controls.TabItem;
using WpfTextBlock = System.Windows.Controls.TextBlock;
using WpfTextBox = System.Windows.Controls.TextBox;
using System.Windows.Media;
using static CATHODE.Materials.Material;
using AssetKind = CathodeLib.AssetModificationInfoTable.AssetKind;

namespace OpenCAGE
{
    public partial class EditMaterial : OpenCAGE.Popups.OCGalleryWindow
    {
        List<Materials.Material> _sortedMaterials = new List<Materials.Material>();

        //Sampler information: (sampler name, sampler index, texture reference index)
        List<Tuple<string, int, int>> _samplerInfo = new List<Tuple<string, int, int>>();

        MaterialInfoWPF _controls = null;

        //The material to select when the list is first filled, in Load
        Materials.Material _initialMaterial = null;

        public Action<Materials.Material> OnMaterialSelected;

        public EditMaterial(Materials.Material material = null, bool showSelectBtn = true) : base(EditorOrPicker(showSelectBtn))
        {
            InitializeComponent();
            UseTitleBar(_titleBar);
            OpenCAGE.Popups.Base.BaseWindow.EnableDocumentation(this, "https://opencage.co.uk/docs/material-editor/");

            this.Text = "Material Editor";

            _controls = (MaterialInfoWPF)elementHost1.Child;
            Theming.WpfTheme.Follow(_controls);
            _controls.OnSamplerSelected += OnSamplerSelected;
            _controls.OnPickTexture += OnPickTexture;

            _initialMaterial = material;

            selectMaterialBtn.Visible = showSelectBtn;
        }

        private void EditMaterial_Load(object sender, EventArgs e)
        {
            //Filled here, once the list's window exists, not in the constructor: items added before that are inserted one at
            //a time while the window is being created, which took minutes for a big level's materials
            PopulateUI(_initialMaterial);
            _initialMaterial = null;

            if (materialList.SelectedItems.Count > 0)
            {
                materialList.SelectedItems[0].EnsureVisible();
                materialList.EnsureVisible(materialList.SelectedItems[0].Index);
            }
        }

        private void OnSamplerSelected(int samplerTabIndex)
        {
        }

        private void OnPickTexture()
        {
            if (materialList.SelectedItems.Count == 0 || _controls.SamplerTabControl.SelectedIndex < 0)
                return;

            Materials.Material material = materialList.SelectedItems[0].Tag as Materials.Material;
            if (material == null)
                return;
            int samplerTabIndex = _controls.SamplerTabControl.SelectedIndex;
            if (samplerTabIndex >= _samplerInfo.Count)
                return;

            var samplerInfo = _samplerInfo[samplerTabIndex];
            int samplerIndex = samplerInfo.Item2;
            int textureRefIndex = samplerInfo.Item3;

            Textures levelTex = Content.Level.Textures;
            Textures globalTex = Singleton.Global?.Textures;

            if (levelTex == null && globalTex == null)
            {
                System.Windows.Forms.MessageBox.Show("No texture data is loaded for this material.", "Cannot pick texture", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Textures.TEX4 currentTexture = null;
            if (textureRefIndex != 255 && textureRefIndex < material.TextureReferences.Count)
            {
                var textureRef = material.TextureReferences[textureRefIndex];
                currentTexture = textureRef?.Texture;
            }

            Textures.TEX4 chosenTexture = null;
            using (var textureEditor = new EditTexture(currentTexture, showSelectBtn: true))
            {
                void OnChosen(Textures.TEX4 tex) { chosenTexture = tex; }
                textureEditor.OnTextureSelected += OnChosen;
                textureEditor.CloseWith(this);
                textureEditor.ShowDialog(this);
                textureEditor.OnTextureSelected -= OnChosen;
            }

            if (chosenTexture == null)
                return;

            if (textureRefIndex != 255 && textureRefIndex < material.TextureReferences.Count)
            {
                var textureRef = material.TextureReferences[textureRefIndex];
                textureRef.Texture = chosenTexture;
                textureRef.Location = TexturePtr.Source.LEVEL;
            }
            else
            {
                Shaders.Shader shader = OwnShader(material);
                while (shader.SamplerRemaps.Count <= samplerIndex)
                    shader.SamplerRemaps.Add(255);

                textureRefIndex = material.TextureReferences.Count;
                TexturePtr texturePtr = new TexturePtr
                {
                    Texture = chosenTexture,
                    Location = TexturePtr.Source.LEVEL
                };
                material.TextureReferences.Add(texturePtr);
                shader.SamplerRemaps[samplerIndex] = textureRefIndex;

                _samplerInfo[samplerTabIndex] = new Tuple<string, int, int>(samplerInfo.Item1, samplerIndex, textureRefIndex);
            }

            //Binding ENVIRONMENT_MAP gives an environment-mapped material its index (see MaterialConsistency)
            MaterialConsistency.SyncEnvironmentMapIndex(material);
            EditHistory.AssetChanged(Content?.Level, AssetKind.MATERIAL, material.Name);
            Singleton.OnResourceModified?.Invoke();
            materialList_SelectedIndexChanged(null, EventArgs.Empty);
        }

        /* The level's shader entries are shared by many materials, and a sampler's texture slot (its remap) lives on the
           entry: before changing one for a material, it gets an entry of its own - otherwise every material sharing it
           would lose or change that texture too. The copy shares the original's bytecode (as the permutation service's
           clones do), so the save writes it once. */
        private Shaders.Shader OwnShader(Materials.Material material)
        {
            if (!Content.Level.Materials.Entries.Any(o => !ReferenceEquals(o, material) && ReferenceEquals(o.Shader, material.Shader)))
                return material.Shader;
            Shaders.Shader original = material.Shader;
            Shaders.Shader own = original.Copy();
            own.VertexShader = original.VertexShader;
            own.PixelShader = original.PixelShader;
            own.HullShader = original.HullShader;
            own.DomainShader = original.DomainShader;
            own.GeometryShader = original.GeometryShader;
            own.ComputeShader = original.ComputeShader;
            Content.Level.Shaders.Entries.Add(own);
            material.Shader = own;
            return own;
        }

        private void ClearSamplerTexture()
        {
            if (materialList.SelectedItems.Count == 0 || _controls.SamplerTabControl.SelectedIndex < 0)
                return;

            Materials.Material material = materialList.SelectedItems[0].Tag as Materials.Material;
            if (material == null)
                return;
            int samplerTabIndex = _controls.SamplerTabControl.SelectedIndex;
            if (samplerTabIndex >= _samplerInfo.Count)
                return;

            var samplerInfo = _samplerInfo[samplerTabIndex];
            int samplerIndex = samplerInfo.Item2;
            int textureRefIndex = samplerInfo.Item3;

            if (textureRefIndex != 255 && textureRefIndex < material.TextureReferences.Count)
            {
                var textureRef = material.TextureReferences[textureRefIndex];
                textureRef.Texture = null;
            }

            if (samplerIndex < material.Shader.SamplerRemaps.Count)
                OwnShader(material).SamplerRemaps[samplerIndex] = 255;

            _samplerInfo[samplerTabIndex] = new Tuple<string, int, int>(samplerInfo.Item1, samplerIndex, 255);

            EditHistory.AssetChanged(Content?.Level, AssetKind.MATERIAL, material.Name);
            Singleton.OnResourceModified?.Invoke();
            materialList_SelectedIndexChanged(null, EventArgs.Empty);
        }

        private bool _suppressFeatureEvents = false;

        /* Toggling a feature means binding the material to a DIFFERENT shader permutation - the
         * flags on a shader entry describe its bytecode and can't just be edited in place. Resolve
         * the new mask (level pool -> database -> recompile), rebind, and carry the material's constants 
         * over to the new entry's slot layout. */
        private void OnFeatureCheckboxChanged(Materials.Material material, int featureIndex, bool isChecked, WpfCheckBox checkBox)
        {
            if (_suppressFeatureEvents)
                return;

            Shaders.Shader oldShader = material.Shader;
            long newMask = isChecked
                ? oldShader.UbershaderFeatureFlags | (1L << featureIndex)
                : oldShader.UbershaderFeatureFlags & ~(1L << featureIndex);
            if (newMask == oldShader.UbershaderFeatureFlags)
                return;

            PermutationSource source;
            string error;
            Shaders.Shader newShader = ShaderPermutationService.Resolve(
                Content.Level.Shaders, oldShader.Ubershader, newMask, oldShader, Singleton.PathToAI, out source, out error);

            if (newShader == null)
            {
                _suppressFeatureEvents = true;
                checkBox.IsChecked = !isChecked;
                _suppressFeatureEvents = false;
                System.Windows.Forms.MessageBox.Show(
                    error ?? "This feature combination isn't available.",
                    "Cannot change feature", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ReferenceEquals(newShader, oldShader))
            {
                ShaderPermutationService.MigrateConstants(material, oldShader, newShader);
                material.Shader = newShader;
            }

            WarnIfInconsistent(material);
            EditHistory.AssetChanged(Content?.Level, AssetKind.MATERIAL, material.Name);
            Singleton.OnResourceModified?.Invoke();
            materialList_SelectedIndexChanged(null, EventArgs.Empty);
        }

        private static bool IsColorLikeParameter(string parameterName, UberShaderParameterType parameterType)
        {
            return (parameterType == UberShaderParameterType.Float3 || parameterType == UberShaderParameterType.Float4 ||
                    parameterType == UberShaderParameterType.Half3 || parameterType == UberShaderParameterType.Half4) &&
                   (parameterName.IndexOf("color", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    parameterName.IndexOf("colour", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    parameterName.IndexOf("tint", StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private static string[] GetComponentLabels(int floatCount, bool isColorLike)
        {
            if (isColorLike)
            {
                switch (floatCount)
                {
                    case 2: return new[] { "R:", "G:" };
                    case 3: return new[] { "R:", "G:", "B:" };
                    case 4: return new[] { "R:", "G:", "B:", "A:" };
                }
            }

            switch (floatCount)
            {
                case 2: return new[] { "X:", "Y:" };
                case 3: return new[] { "X:", "Y:", "Z:" };
                case 4: return new[] { "X:", "Y:", "Z:", "W:" };
                default: return new[] { "Value:" };
            }
        }

        private static byte ClampColorByte(float value) =>
            (byte)Math.Max(0, Math.Min(255, (int)Math.Round(value * 255f)));

        private static Color GetWpfColorFromConstants(Materials.Material material, int remappedIndex, int floatCount)
        {
            float r = remappedIndex + 0 < material.PixelShaderConstants.Count ? material.PixelShaderConstants[remappedIndex + 0] : 0f;
            float g = remappedIndex + 1 < material.PixelShaderConstants.Count ? material.PixelShaderConstants[remappedIndex + 1] : 0f;
            float b = remappedIndex + 2 < material.PixelShaderConstants.Count ? material.PixelShaderConstants[remappedIndex + 2] : 0f;
            float a = floatCount >= 4 && remappedIndex + 3 < material.PixelShaderConstants.Count
                ? material.PixelShaderConstants[remappedIndex + 3]
                : 1f;
            return Color.FromArgb(ClampColorByte(a), ClampColorByte(r), ClampColorByte(g), ClampColorByte(b));
        }

        private WpfGroupBox BuildParameterGroupBox(Materials.Material material, string parameterName)
        {
            int parameterIndex = ShaderUtility.GetShaderFunctionalityIndex(material.Shader.Ubershader, ShaderIndexType.PARAMETERS, parameterName).Value;
            UberShaderParameterType parameterType = ShaderUtility.GetParameterType(material.Shader.Ubershader, parameterName).Value;
            int remappedIndex = material.Shader.PixelShaderParameterRemaps[parameterIndex];
            int floatCount = GetFloatCountForParameterType(parameterType);

            bool isInt = parameterType == UberShaderParameterType.Int;
            bool isColorLike = IsColorLikeParameter(parameterName, parameterType);

            var content = new WpfStackPanel
            {
                Margin = new Thickness(4)
            };

            var row = new WpfStackPanel
            {
                Orientation = WpfOrientation.Horizontal
            };

            WpfBorder colorPreview = null;
            Action updateColorPreview = null;
            if (isColorLike)
            {
                colorPreview = new WpfBorder
                {
                    Width = 36,
                    Height = 22,
                    Margin = new Thickness(0, 0, 12, 0),
                    BorderBrush = Brushes.Gray,
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(3),
                    VerticalAlignment = VerticalAlignment.Center,
                    ToolTip = "Color preview"
                };
                updateColorPreview = () => colorPreview.Background = new SolidColorBrush(GetWpfColorFromConstants(material, remappedIndex, floatCount));
                updateColorPreview();
                row.Children.Add(colorPreview);
            }

            Func<float, string> toString = v => v.ToString("F6", CultureInfo.InvariantCulture);

            Action<WpfTextBox, int> attachFloatHandler = (box, componentOffset) =>
            {
                box.LostKeyboardFocus += (s, eArgs) =>
                {
                    if (remappedIndex + componentOffset >= material.PixelShaderConstants.Count)
                        return;

                    float current = material.PixelShaderConstants[remappedIndex + componentOffset];

                    if (isInt)
                    {
                        if (int.TryParse(box.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int intVal))
                        {
                            material.PixelShaderConstants[remappedIndex + componentOffset] = intVal;
                            box.Text = intVal.ToString(CultureInfo.InvariantCulture);
                        }
                        else
                            box.Text = ((int)current).ToString(CultureInfo.InvariantCulture);
                    }
                    else
                    {
                        if (float.TryParse(box.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float val))
                        {
                            material.PixelShaderConstants[remappedIndex + componentOffset] = val;
                            box.Text = toString(val);
                        }
                        else
                            box.Text = toString(current);
                    }
                    updateColorPreview?.Invoke();
                    EditHistory.AssetChanged(Content?.Level, AssetKind.MATERIAL, material.Name);
                    Singleton.OnResourceModified?.Invoke();
                };
            };

            if (floatCount == 1)
            {
                float v = remappedIndex < material.PixelShaderConstants.Count ? material.PixelShaderConstants[remappedIndex] : 0f;

                var label = new WpfTextBlock
                {
                    Text = isInt ? "Value (int):" : "Value:",
                    Margin = new Thickness(0, 0, 5, 0),
                    VerticalAlignment = VerticalAlignment.Center
                };
                row.Children.Add(label);

                var box = new WpfTextBox
                {
                    Width = 100,
                    Text = isInt ? ((int)v).ToString(CultureInfo.InvariantCulture) : toString(v)
                };
                attachFloatHandler(box, 0);
                row.Children.Add(box);
            }
            else
            {
                string[] labels = GetComponentLabels(floatCount, isColorLike);

                for (int i = 0; i < floatCount; i++)
                {
                    float v = (remappedIndex + i) < material.PixelShaderConstants.Count
                        ? material.PixelShaderConstants[remappedIndex + i]
                        : 0f;

                    var label = new WpfTextBlock
                    {
                        Text = labels[i],
                        Margin = new Thickness((i == 0 && colorPreview == null) ? 0 : 10, 0, 5, 0),
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    row.Children.Add(label);

                    var box = new WpfTextBox
                    {
                        Width = isColorLike ? 52 : 80,
                        Text = isInt ? ((int)v).ToString(CultureInfo.InvariantCulture) : toString(v)
                    };
                    attachFloatHandler(box, i);
                    row.Children.Add(box);
                }
            }

            content.Children.Add(row);

            if (isColorLike)
            {
                var colorActionsRow = new WpfStackPanel
                {
                    Orientation = WpfOrientation.Horizontal,
                    Margin = new Thickness(0, 8, 0, 0)
                };

                var colorButton = new WpfButton
                {
                    Content = "Pick Color...",
                    Width = 100
                };

                colorButton.Click += (s, eArgs) =>
                {
                    Color currentColor = GetWpfColorFromConstants(material, remappedIndex, floatCount);

                    using (var dialog = new ColorDialog())
                    {
                        dialog.Color = System.Drawing.Color.FromArgb(
                            currentColor.A,
                            currentColor.R,
                            currentColor.G,
                            currentColor.B);

                        if (dialog.ShowDialog() != DialogResult.OK)
                            return;

                        float fromByte(byte c) => c / 255f;

                        if (remappedIndex + 0 < material.PixelShaderConstants.Count)
                            material.PixelShaderConstants[remappedIndex + 0] = fromByte(dialog.Color.R);
                        if (remappedIndex + 1 < material.PixelShaderConstants.Count)
                            material.PixelShaderConstants[remappedIndex + 1] = fromByte(dialog.Color.G);
                        if (remappedIndex + 2 < material.PixelShaderConstants.Count)
                            material.PixelShaderConstants[remappedIndex + 2] = fromByte(dialog.Color.B);
                        if (floatCount >= 4 && remappedIndex + 3 < material.PixelShaderConstants.Count)
                            material.PixelShaderConstants[remappedIndex + 3] = fromByte(dialog.Color.A);

                        EditHistory.AssetChanged(Content?.Level, AssetKind.MATERIAL, material.Name);
                        Singleton.OnResourceModified?.Invoke();
                        RefreshParameterGroupBox(material, parameterName);
                    }
                };

                colorActionsRow.Children.Add(colorButton);
                content.Children.Add(colorActionsRow);
            }

            return new WpfGroupBox
            {
                Header = new WpfTextBlock { Text = $"{parameterName} ({parameterType})" },   //not a string: AccessText would eat the first underscore
                Tag = parameterName,
                Margin = new Thickness(0, 0, 0, 10),
                Padding = new Thickness(10, 8, 10, 8),
                Content = content
            };
        }

        private void RefreshParameterGroupBox(Materials.Material material, string parameterName)
        {
            for (int i = 0; i < _controls.ParametersPanel.Children.Count; i++)
            {
                if (_controls.ParametersPanel.Children[i] is WpfGroupBox groupBox && groupBox.Tag as string == parameterName)
                {
                    _controls.ParametersPanel.Children.RemoveAt(i);
                    _controls.ParametersPanel.Children.Insert(i, BuildParameterGroupBox(material, parameterName));
                    return;
                }
            }
        }

        private int GetFloatCountForParameterType(UberShaderParameterType parameterType)
        {
            switch (parameterType)
            {
                case UberShaderParameterType.Float:
                case UberShaderParameterType.Half:
                case UberShaderParameterType.Int:
                    return 1;
                case UberShaderParameterType.Float2:
                case UberShaderParameterType.Half2:
                    return 2;
                case UberShaderParameterType.Float3:
                case UberShaderParameterType.Half3:
                    return 3;
                case UberShaderParameterType.Float4:
                case UberShaderParameterType.Half4:
                    return 4;
                default:
                    return 1;
            }
        }

        private void PopulateUI(Materials.Material material = null, string filter = null)
        {
            _sortedMaterials.Clear();
            IEnumerable<Materials.Material> source = Content.Level.Materials.Entries;

            Dictionary<Materials.Material, string> materialNames = new Dictionary<Materials.Material, string>();
            foreach (Materials.Material mat in Content.Level.Materials.Entries)
            {
                materialNames.Add(mat, Content.Level.Materials.GetMaterialName(mat));
            }

            if (!string.IsNullOrWhiteSpace(filter))
            {
                var query = new EditorSearch(filter);
                source = source.Where(m => query.Matches(materialNames[m]));
            }

            _sortedMaterials.AddRange(source);
            _sortedMaterials = _sortedMaterials.OrderBy(o => materialNames[o]).ToList();

            materialList.BeginUpdate();
            materialList.Items.Clear();
            materialList.Groups.Clear();
            materialList.Columns.Clear();

            materialList.Columns.Add("Material Name", 360);

            var groupedMaterials = _sortedMaterials.Where(m => m.Shader != null).GroupBy(m => m.Shader.Ubershader).OrderBy(g => g.Key.ToString());

            _controls.Visibility = System.Windows.Visibility.Hidden;
            foreach (var group in groupedMaterials)
            {
                string groupName = group.Key.ToString();
                var listGroup = new System.Windows.Forms.ListViewGroup(groupName, groupName);
                materialList.Groups.Add(listGroup);

                foreach (var mat in group.OrderBy(m => materialNames[m]))
                {
                    var item = new System.Windows.Forms.ListViewItem(materialNames[mat]);
                    item.Group = listGroup;
                    item.Tag = mat;
                    materialList.Items.Add(item);

                    if (mat == material)
                    {
                        item.Selected = true;
                        _controls.Visibility = System.Windows.Visibility.Visible;
                    }
                }
            }
            materialList.EndUpdate();
        }

        private void ApplyMaterialSearch()
        {
            string filter = materialSearchTextBox.Text;

            Materials.Material selectedMaterial = null;
            if (materialList.SelectedItems.Count > 0)
                selectedMaterial = materialList.SelectedItems[0].Tag as Materials.Material;

            PopulateUI(selectedMaterial, filter);
        }

        private void materialSearchButton_Click(object sender, EventArgs e)
        {
            ApplyMaterialSearch();
        }

        private void materialSearchClearButton_Click(object sender, EventArgs e)
        {
            Materials.Material selectedMaterial = null;
            if (materialList.SelectedItems.Count > 0)
                selectedMaterial = materialList.SelectedItems[0].Tag as Materials.Material;

            materialSearchTextBox.Text = string.Empty;
            PopulateUI(selectedMaterial);
        }

        private void materialSearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                materialSearchButton.PerformClick();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void materialList_SelectedIndexChanged(object sender, EventArgs e)
        {
            _controls.SamplerTabControl.Items.Clear();
            _samplerInfo.Clear();
            _controls.ParametersPanel.Children.Clear();
            _controls.FeatureDetailsPanel.Children.Clear();
            _controls.MaterialNameText.Text = "";
            _controls.ShaderUbershaderText.Text = "";

            _controls.Visibility = System.Windows.Visibility.Hidden;
            if (materialList.SelectedItems.Count == 0)
                return;
            _controls.Visibility = System.Windows.Visibility.Visible;

            Materials.Material material = materialList.SelectedItems[0].Tag as Materials.Material;
            if (material == null || material.Shader == null)
                return;

            _controls.MaterialNameText.Text = Content.Level.Materials.GetMaterialName(material);
            _controls.ShaderUbershaderText.Text = material.Shader.Ubershader.ToString();

            List<string> samplers = ShaderUtility.GetSamplers(material.Shader.Ubershader);
            int firstSamplerWithTextureIndex = -1;
            for (int i = 0; i < samplers.Count; i++)
            {
                string sampler = samplers[i];
                int? samplerIndexNullable = ShaderUtility.GetShaderFunctionalityIndex(material.Shader.Ubershader, ShaderIndexType.SAMPLERS, sampler);
                if (!samplerIndexNullable.HasValue)
                    continue;

                int samplerIndex = samplerIndexNullable.Value;
                int textureRefIndex = 255;
                if (samplerIndex < material.Shader.SamplerRemaps.Count)
                    textureRefIndex = material.Shader.SamplerRemaps[samplerIndex];

                bool hasTexture = false;
                Textures.TEX4 texture = null;
                if (textureRefIndex != 255 && textureRefIndex < material.TextureReferences.Count)
                {
                    var textureRef = material.TextureReferences[textureRefIndex];
                    if (textureRef?.Texture != null)
                    {
                        hasTexture = true;
                        texture = textureRef.Texture;
                    }
                }

                if (hasTexture && firstSamplerWithTextureIndex == -1)
                    firstSamplerWithTextureIndex = _controls.SamplerTabControl.Items.Count;

                var tabHeader = new WpfTextBlock
                {
                    Text = sampler,
                    FontWeight = hasTexture ? FontWeights.Bold : FontWeights.Normal
                };

                var tabContent = new WpfStackPanel { Margin = new System.Windows.Thickness(10) };

                var textureFileText = new WpfTextBlock
                {
                    Text = $"Sampler: {sampler}",
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new System.Windows.Thickness(0, 0, 0, 10)
                };

                var imageScrollViewer = new WpfScrollViewer
                {
                    VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Auto
                };

                //The GDI+ bitmap is only a step on the way to the image, so it goes as soon as the image is made
                System.Windows.Media.ImageSource textureImage = null;
                using (System.Drawing.Bitmap bitmap = texture?.ToBitmap())
                    textureImage = bitmap?.ToImageSource();
                var texturePreview = new WpfImage
                {
                    Source = textureImage,
                    Stretch = Stretch.Uniform,
                    MaxHeight = 400
                };
                imageScrollViewer.Content = texturePreview;

                var samplerButtonsPanel = new WpfStackPanel
                {
                    Orientation = WpfOrientation.Horizontal,
                    Margin = new System.Windows.Thickness(0, 10, 0, 0)
                };

                var pickTextureButton = new WpfButton
                {
                    Content = hasTexture ? "Edit Texture..." : "Pick Texture...",
                    Margin = new System.Windows.Thickness(0, 0, 10, 0)
                };
                pickTextureButton.Click += (s, args) => OnPickTexture();

                var clearTextureButton = new WpfButton
                {
                    Content = "Clear Texture",
                    IsEnabled = textureRefIndex != 255,
                    Margin = new System.Windows.Thickness(0, 0, 0, 0)
                };
                clearTextureButton.Click += (s, args) => ClearSamplerTexture();

                samplerButtonsPanel.Children.Add(pickTextureButton);
                samplerButtonsPanel.Children.Add(clearTextureButton);

                var detailsText = new WpfTextBlock
                {
                    TextWrapping = TextWrapping.Wrap,
                    Margin = new System.Windows.Thickness(0, 10, 0, 0)
                };

                var details = new StringBuilder();
                details.AppendLine($"Sampler Name: {sampler}");
                details.AppendLine($"Sampler Index: {samplerIndex}");
                details.AppendLine($"Texture Reference Index: {(textureRefIndex == 255 ? "Not assigned" : textureRefIndex.ToString())}");

                if (hasTexture && texture != null)
                {
                    textureFileText.Text += $"\nTexture: {texture.Name}";
                    details.AppendLine($"Texture Name: {texture.Name}");
                    details.AppendLine($"Texture Format: {texture.Format}");
                }
                else if (textureRefIndex != 255 && textureRefIndex < material.TextureReferences.Count)
                {
                    textureFileText.Text += "\nTexture: (Empty slot)";
                    details.AppendLine("Texture: Empty slot (no texture assigned)");
                }
                else
                {
                    textureFileText.Text += "\nTexture: (Not assigned)";
                    details.AppendLine("Texture: Not assigned to this sampler");
                }

                detailsText.Text = details.ToString();

                tabContent.Children.Add(textureFileText);
                tabContent.Children.Add(imageScrollViewer);
                tabContent.Children.Add(samplerButtonsPanel);
                tabContent.Children.Add(detailsText);

                var tabItem = new WpfTabItem
                {
                    Header = tabHeader,
                    Content = tabContent
                };

                _controls.SamplerTabControl.Items.Add(tabItem);
                _samplerInfo.Add(new Tuple<string, int, int>(sampler, samplerIndex, textureRefIndex));
            }
            if (_controls.SamplerTabControl.Items.Count != 0)
            {
                int selectedIndex = firstSamplerWithTextureIndex >= 0 ? firstSamplerWithTextureIndex : 0;
                _controls.SamplerTabControl.SelectedIndex = selectedIndex;
            }

            List<string> features = ShaderUtility.GetFeatures(material.Shader.Ubershader);
            List<Tuple<string, int>> featureBits = new List<Tuple<string, int>>();
            foreach (string feature in features)
            {
                int? featureIndexNullable = ShaderUtility.GetShaderFunctionalityIndex(material.Shader.Ubershader, ShaderIndexType.FEATURES, feature);
                if (featureIndexNullable.HasValue)
                    featureBits.Add(new Tuple<string, int>(feature, featureIndexNullable.Value));
            }

            _controls.FeatureDetailsPanel.Children.Add(BuildFeatureHeader(material));

            /* Families CathodeLib ships no reconstructed master for cannot have a permutation
             * compiled for them, so their features are not free to tick - the only masks obtainable
             * are the ones the game already shipped. Show them read-only and send the user to the
             * combination picker instead. The test is derived from the shipped table, so removing a
             * family from it moves that family onto this path with no list here to update. */
            if (!ShaderPermutationService.CanBuildArbitraryPermutations(material.Shader.Ubershader))
            {
                BuildFixedFeatureList(material, featureBits);
            }
            else
            {
                Dictionary<int, PermutationSource> availability = ShaderPermutationService.AvailabilityForToggles(
                    Content.Level.Shaders, material.Shader.Ubershader, material.Shader.UbershaderFeatureFlags,
                    Singleton.PathToAI, featureBits.Select(o => o.Item2));

                //A feature we can't switch is not shown at all. Leaving a dead checkbox on screen only
                //invites someone to click it and wonder why nothing happened.
                int hiddenFeatures = 0;

                foreach (Tuple<string, int> featureBit in featureBits)
                {
                    string feature = featureBit.Item1;
                    int featureIndex = featureBit.Item2;
                    bool isEnabled = (material.Shader.UbershaderFeatureFlags & (1L << featureIndex)) != 0;

                    PermutationSource source = availability[featureIndex];
                    if (source == PermutationSource.Unimplemented || source == PermutationSource.None)
                    {
                        hiddenFeatures++;
                        continue;
                    }

                    var checkBox = new WpfCheckBox
                    {
                        Content = new WpfTextBlock { Text = feature },   //not a string: AccessText would eat the first underscore
                        IsChecked = isEnabled,
                        Margin = new System.Windows.Thickness(0, 0, 0, 5)
                    };

                    switch (source)
                    {
                        case PermutationSource.LevelPool:
                            checkBox.ToolTip = (isEnabled ? "Disabling" : "Enabling") + " this uses a permutation already shipped in this level.";
                            break;
                        case PermutationSource.Database:
                            checkBox.ToolTip = (isEnabled ? "Disabling" : "Enabling") + " this pulls a permutation harvested from your game data.";
                            break;
                        case PermutationSource.Recompiled:
                            checkBox.ToolTip = (isEnabled ? "Disabling" : "Enabling") + " this creates a permutation reconstructed via CathodeLib.";
                            break;
                    }

                    checkBox.Checked += (s, args) => OnFeatureCheckboxChanged(material, featureIndex, true, checkBox);
                    checkBox.Unchecked += (s, args) => OnFeatureCheckboxChanged(material, featureIndex, false, checkBox);

                    _controls.FeatureDetailsPanel.Children.Add(checkBox);
                }

                if (hiddenFeatures != 0)
                {
                    var hiddenNote = new WpfTextBlock
                    {
                        Text = hiddenFeatures + (hiddenFeatures == 1 ? " feature is" : " features are") + " not listed: nothing in your game data uses "
                            + (hiddenFeatures == 1 ? "it" : "them") + ", so there is no shader to switch to."
                            + (ShaderDatabase.IsBuilt(Singleton.PathToAI) ? "" : " More may appear once the shader harvest finishes."),
                        TextWrapping = TextWrapping.Wrap,
                        FontStyle = FontStyles.Italic,
                        Foreground = System.Windows.Media.Brushes.Gray,
                        Margin = new System.Windows.Thickness(0, 6, 0, 0)
                    };
                    _controls.FeatureDetailsPanel.Children.Add(hiddenNote);
                }
            }

            List<string> parameters = ShaderUtility.GetParameters(material.Shader.Ubershader);
            foreach (string parameter in parameters)
            {
                int parameterIndex = ShaderUtility.GetShaderFunctionalityIndex(material.Shader.Ubershader, ShaderIndexType.PARAMETERS, parameter).Value;
                if (parameterIndex >= material.Shader.PixelShaderParameterRemaps.Count)
                    continue;

                int remappedIndex = material.Shader.PixelShaderParameterRemaps[parameterIndex];
                if (remappedIndex != 255 && remappedIndex < material.PixelShaderConstants.Count)
                    _controls.ParametersPanel.Children.Add(BuildParameterGroupBox(material, parameter));
            }
        }

        /* Two different things put a family on the read-only path and they want different wording:
         * CathodeLib ships nothing for it (the usual case - the table carries the instancing families only), 
         * or it does but there is no compiler on this machine to use it with (in which case nothing is 
         * recompilable and saying otherwise would send them looking for a shader problem that isn't there). */
        internal static string FixedFeatureReason(SHADER_LIST family)
        {
            if (!UberShaderRecompiler.HasMaster(family))
                return "OpenCAGE doesn't carry content for this shader type,";
            return "No HLSL compiler (d3dcompiler_43.dll) was found on this machine,";
        }

        /* The read-only half of the feature UI. Every feature is listed - including the ones no
         * shipped permutation ever turns on - because they are describing the shader rather than
         * offering a switch, and a feature silently missing from a read-only list is just confusing.
         * Changing anything goes through the combination picker. */
        private void BuildFixedFeatureList(Materials.Material material, List<Tuple<string, int>> featureBits)
        {
            List<ShaderPermutationService.Permutation> permutations = ShaderPermutationService.AvailablePermutations(
                Content.Level.Materials, Content.Level.Shaders, material.Shader.Ubershader, Singleton.PathToAI);

            var note = new WpfTextBlock
            {
                Text = FixedFeatureReason(material.Shader.Ubershader)
                     + " so its features can only be set to a combination your game data already ships. "
                     + permutations.Count
                     + (permutations.Count == 1 ? " combination is" : " combinations are") + " available."
                     + (ShaderDatabase.IsBuilt(Singleton.PathToAI) ? "" : " More may appear once the shader harvest finishes."),
                TextWrapping = TextWrapping.Wrap,
                FontStyle = FontStyles.Italic,
                Foreground = System.Windows.Media.Brushes.Gray,
                Margin = new System.Windows.Thickness(0, 0, 0, 8)
            };
            _controls.FeatureDetailsPanel.Children.Add(note);

            var change = new WpfButton
            {
                Content = "Change combination...",
                HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                Padding = new System.Windows.Thickness(10, 3, 10, 3),
                Margin = new System.Windows.Thickness(0, 0, 0, 10),
                IsEnabled = permutations.Count > 1,
                ToolTip = permutations.Count > 1
                    ? "Pick from the feature combinations shipped for this shader type."
                    : "Your game data only ships one combination for this shader type, so there is nothing to switch to."
            };
            change.Click += (s, args) => ChoosePermutation(material, permutations);
            _controls.FeatureDetailsPanel.Children.Add(change);

            foreach (Tuple<string, int> featureBit in featureBits)
            {
                _controls.FeatureDetailsPanel.Children.Add(new WpfCheckBox
                {
                    Content = new WpfTextBlock { Text = featureBit.Item1 },
                    IsChecked = (material.Shader.UbershaderFeatureFlags & (1L << featureBit.Item2)) != 0,
                    IsEnabled = false,
                    Margin = new System.Windows.Thickness(0, 0, 0, 5)
                });
            }
        }

        /* Same rebind as a checkbox toggle, just with the whole mask chosen at once. */
        private void ChoosePermutation(Materials.Material material, List<ShaderPermutationService.Permutation> permutations)
        {
            Shaders.Shader oldShader = material.Shader;
            SelectShaderPermutation picker = new SelectShaderPermutation(
                oldShader.Ubershader, oldShader.UbershaderFeatureFlags, permutations, material);
            if (picker.ShowDialog() != System.Windows.Forms.DialogResult.OK)
                return;
            if (picker.Mask == oldShader.UbershaderFeatureFlags)
                return;

            PermutationSource source;
            string error;
            Shaders.Shader newShader = ShaderPermutationService.Resolve(
                Content.Level.Shaders, oldShader.Ubershader, picker.Mask, oldShader, Singleton.PathToAI, out source, out error);

            if (newShader == null)
            {
                System.Windows.Forms.MessageBox.Show(
                    error ?? "That feature combination isn't available.",
                    "Cannot change features", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ReferenceEquals(newShader, oldShader))
            {
                ShaderPermutationService.MigrateConstants(material, oldShader, newShader);
                material.Shader = newShader;
            }

            WarnIfInconsistent(material);
            EditHistory.AssetChanged(Content?.Level, AssetKind.MATERIAL, material.Name);
            Singleton.OnResourceModified?.Invoke();
            materialList_SelectedIndexChanged(null, EventArgs.Empty);
        }

        /* Changing the feature mask does not change the material's textures, so a permutation that
         * samples maps this material has not got leaves it declaring features it cannot feed. Every
         * one of 15,625 shipped materials keeps feature and sampler in step, and the engine relies on
         * it - a material that breaks it renders wrongly rather than failing, so nothing would say
         * what happened. Say it here instead. */
        private void WarnIfInconsistent(Materials.Material material)
        {
            //The environment map index follows ENVIRONMENT_MAPPING on its own (left at 255 the game draws the material black)
            MaterialConsistency.SyncEnvironmentMapIndex(material);
            List<MaterialConsistency.Problem> problems = MaterialConsistency.Check(material);
            if (problems.Count == 0)
                return;

            System.Windows.Forms.MessageBox.Show(
                "This feature combination doesn't match the material's textures:\n\n  "
                + string.Join("\n  ", problems.Select(o => o.Text))
                + "\n\nNo shipped material is like this, and the engine will not draw it correctly. "
                + "Set the missing textures in the Samplers tab, or pick a combination that matches what this material has.",
                "Features and textures disagree", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>
        /// The draw pass row (the material's render priority): picked by name (MaterialConsistency.DrawPasses), the raw number
        /// beside it for any other priority, with a warning when the pass is wrong for the material's features - a see-through
        /// material in the lit opaque pass draws nothing, and a first-person one there draws behind the arms.
        /// </summary>
        private WpfStackPanel BuildPriorityRow(Materials.Material material)
        {
            var panel = new WpfStackPanel { Margin = new System.Windows.Thickness(0, 4, 0, 0) };
            var row = new WpfStackPanel { Orientation = WpfOrientation.Horizontal };
            panel.Children.Add(row);
            row.Children.Add(new WpfTextBlock
            {
                Text = "Draw pass:",
                VerticalAlignment = System.Windows.VerticalAlignment.Center,
                Margin = new System.Windows.Thickness(0, 0, 6, 0)
            });

            void SetPriority(int value)
            {
                if (value == material.Priority) return;
                material.Priority = value;
                EditHistory.AssetChanged(Content?.Level, AssetKind.MATERIAL, material.Name);
                Singleton.OnResourceModified?.Invoke();
                materialList_SelectedIndexChanged(null, EventArgs.Empty);
            }

            string passHelp = string.Join("\n", MaterialConsistency.DrawPasses.Select(o => o + ": " + o.Description));
            var picker = new System.Windows.Controls.ComboBox
            {
                Width = 170,
                ToolTip = "Which pass this material draws in (its render priority).\n\n" + passHelp
            };
            foreach (MaterialConsistency.DrawPass pass in MaterialConsistency.DrawPasses)
                picker.Items.Add(new System.Windows.Controls.ComboBoxItem { Content = pass.ToString(), Tag = pass, ToolTip = pass.Description });
            MaterialConsistency.DrawPass current = MaterialConsistency.FindDrawPass(material.Priority);
            if (current == null)
                picker.Items.Add(new System.Windows.Controls.ComboBoxItem { Content = material.Priority + " - other", Tag = null, ToolTip = "No named pass: retail uses " + material.Priority + " rarely, if at all. Type a number in the box beside it to change it." });
            picker.SelectedIndex = current == null ? picker.Items.Count - 1 : Array.IndexOf(MaterialConsistency.DrawPasses, current);
            picker.SelectionChanged += (s, e) =>
            {
                if ((picker.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Tag is MaterialConsistency.DrawPass pass)
                    SetPriority(pass.Priority);
            };
            row.Children.Add(picker);

            var box = new WpfTextBox
            {
                Text = material.Priority.ToString(CultureInfo.InvariantCulture),
                Width = 40,
                Margin = new System.Windows.Thickness(6, 0, 0, 0),
                VerticalContentAlignment = System.Windows.VerticalAlignment.Center,
                ToolTip = "The render priority as a number (0-255), for a pass the list doesn't name."
            };
            box.LostKeyboardFocus += (s, e) =>
            {
                int value;
                if (int.TryParse(box.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value) && value >= 0 && value <= 255)
                    SetPriority(value);
                else
                    box.Text = material.Priority.ToString(CultureInfo.InvariantCulture);
            };
            row.Children.Add(box);

            /* A see-through material in the lit opaque pass, or a first-person one behind the arms: retail ships neither, and in
             * game the first is invisible. Says so, with the pass retail uses one click away. */
            string problem = MaterialConsistency.DrawPassProblem(material);
            if (problem != null)
            {
                var warning = new WpfStackPanel { Orientation = WpfOrientation.Horizontal, Margin = new System.Windows.Thickness(0, 4, 0, 0) };
                warning.Children.Add(new WpfTextBlock
                {
                    Text = problem,
                    TextWrapping = TextWrapping.Wrap,
                    MaxWidth = 520,
                    Foreground = System.Windows.Media.Brushes.Firebrick,
                    VerticalAlignment = System.Windows.VerticalAlignment.Center
                });
                int? suggested = MaterialConsistency.DrawPassForFeatures(material.Shader.Ubershader, material.Shader.UbershaderFeatureFlags);
                if (suggested != null)
                {
                    var use = new WpfButton { Content = "Use " + suggested.Value, Margin = new System.Windows.Thickness(6, 0, 0, 0), Padding = new System.Windows.Thickness(6, 0, 6, 0), VerticalAlignment = System.Windows.VerticalAlignment.Center };
                    use.Click += (s, e) => SetPriority(suggested.Value);
                    warning.Children.Add(use);
                }
                panel.Children.Add(warning);
            }
            return panel;
        }

        /// <summary>
        /// The physical material collision drawn with this material reads - footsteps, impacts - by index into the game's
        /// MATERIALS.BML (255: none, the engine's default). Collision proxies name this material by its index, so rows using
        /// it pick a change up from the next save.
        /// </summary>
        private WpfStackPanel BuildPhysicalMaterialRow(Materials.Material material)
        {
            var row = new WpfStackPanel { Orientation = WpfOrientation.Horizontal, Margin = new System.Windows.Thickness(0, 4, 0, 0) };
            row.Children.Add(new WpfTextBlock
            {
                Text = "Physical material:",
                VerticalAlignment = System.Windows.VerticalAlignment.Center,
                Margin = new System.Windows.Thickness(0, 0, 6, 0)
            });
            List<string> names = PhysicalMaterialNames();
            var box = new System.Windows.Controls.ComboBox
            {
                Width = 200,
                ToolTip = "What collision drawn with this material sounds and reacts like (MATERIALS.BML) - footsteps, impacts, bullet holes. "
                        + "'none' leaves it to the engine's default."
            };
            box.Items.Add("none");
            for (int i = 0; i < names.Count && i < 255; i++)
                box.Items.Add(i + ": " + names[i]);
            int current = material.PhysicalMaterialIndex;
            if (current >= 0 && current < names.Count && current < 255)
                box.SelectedIndex = current + 1;
            else if (current == 255)
                box.SelectedIndex = 0;
            else
                box.Items.Add(current + ": (not in MATERIALS.BML)");
            if (box.SelectedIndex < 0)
                box.SelectedIndex = box.Items.Count - 1;
            box.SelectionChanged += (s, e) =>
            {
                if (box.SelectedIndex < 0 || box.SelectedIndex > Math.Min(names.Count, 255))
                    return;
                int value = box.SelectedIndex == 0 ? 255 : box.SelectedIndex - 1;
                if (value == material.PhysicalMaterialIndex) return;
                material.PhysicalMaterialIndex = value;
                EditHistory.AssetChanged(Content?.Level, AssetKind.MATERIAL, material.Name);
                Singleton.OnResourceModified?.Invoke();
            };
            row.Children.Add(box);
            return row;
        }

        //MATERIALS.BML's names in index order, read once per game folder
        private static string _physicalNamesPath;
        private static List<string> _physicalNames;
        private static List<string> PhysicalMaterialNames()
        {
            string path = System.IO.Path.Combine(Singleton.PathToAI ?? "", "DATA", "MATERIAL_DATA", "MATERIALS.BML");
            if (_physicalNames != null && string.Equals(_physicalNamesPath, path, StringComparison.OrdinalIgnoreCase))
                return _physicalNames;
            List<string> names = new List<string>();
            try
            {
                if (System.IO.File.Exists(path))
                    names = new BML(path).Content?["Materials"]?.ChildNodes.OfType<System.Xml.XmlElement>().Select(o => o.GetAttribute("name")).ToList() ?? names;
            }
            catch (Exception e)
            {
                Debug.Log("EditMaterial", "Could not read " + path + ": " + e.Message);
            }
            _physicalNamesPath = path;
            _physicalNames = names;
            return names;
        }

        private WpfStackPanel BuildFeatureHeader(Materials.Material material)
        {
            var panel = new WpfStackPanel { Margin = new System.Windows.Thickness(0, 0, 0, 10) };

            var maskText = new WpfTextBlock
            {
                Text = "Permutation mask: 0x" + material.Shader.UbershaderFeatureFlags.ToString("X"),
                TextWrapping = TextWrapping.Wrap
            };
            panel.Children.Add(maskText);
            panel.Children.Add(BuildPriorityRow(material));
            panel.Children.Add(BuildPhysicalMaterialRow(material));

            /* Stays up for as long as the material is inconsistent, not just at the moment it is made
             * so - a material can be left in this state, saved, and opened again days later, and the
             * only symptom in game is that it draws wrongly. */
            List<MaterialConsistency.Problem> problems = MaterialConsistency.Check(material);
            if (problems.Count != 0)
            {
                panel.Children.Add(new WpfTextBlock
                {
                    Text = "This material's features and textures disagree, which no shipped material does:\n  "
                         + string.Join("\n  ", problems.Select(o => o.Text)),
                    TextWrapping = TextWrapping.Wrap,
                    Foreground = System.Windows.Media.Brushes.Firebrick,
                    Margin = new System.Windows.Thickness(0, 6, 0, 0)
                });
            }

            /* The database harvests itself in the background on startup, so there is normally nothing
             * to ask for here - just say which permutations are reachable right now. The only case
             * that still needs a control is a harvest that failed, where saying nothing would leave
             * someone wondering why half the combinations are missing. */
            if (!ShaderDatabase.IsBuilt(Singleton.PathToAI))
            {
                ShaderDatabase.AutoBuildState state = ShaderDatabase.AutoBuild;
                string message;
                if (state == ShaderDatabase.AutoBuildState.Running)
                    message = "Harvesting shipped shader permutations in the background"
                            + (string.IsNullOrEmpty(ShaderDatabase.AutoBuildProgress) ? "" : " (" + ShaderDatabase.AutoBuildProgress + ")")
                            + " - until it finishes, only permutations shipped with this level are available. Reopen this window to pick up the rest.";
                else if (state == ShaderDatabase.AutoBuildState.Failed)
                    message = "Couldn't harvest the shipped shader permutations: "
                            + (ShaderDatabase.AutoBuildError ?? "unknown error")
                            + ". Only permutations shipped with this level are available.";
                else
                    message = "Only permutations shipped with this level are available.";

                var note = new WpfTextBlock
                {
                    Text = message,
                    TextWrapping = TextWrapping.Wrap,
                    FontStyle = FontStyles.Italic,
                    Margin = new System.Windows.Thickness(0, 6, 0, 6)
                };
                panel.Children.Add(note);

                if (state == ShaderDatabase.AutoBuildState.Failed)
                {
                    var retryButton = new WpfButton
                    {
                        Content = "Try again",
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                        Padding = new System.Windows.Thickness(10, 3, 10, 3),
                        ToolTip = "Re-scan every level's shader data (pristine files only) so any shipped feature combination becomes available here."
                    };
                    retryButton.Click += (s, args) => BuildShaderDatabase();
                    panel.Children.Add(retryButton);
                }
            }

            return panel;
        }

        /* Only reachable from the retry button after a background harvest failed, so this one is
         * modal and does report its result - the user explicitly asked for it this time. */
        private void BuildShaderDatabase()
        {
            ShaderDatabase.ResetAutoBuild();

            ProgressUI progress = new ProgressUI();
            progress.ShowTransferring("Building shader database...");

            string gameRoot = Singleton.PathToAI;
            Task.Run(() => ShaderDatabase.Build(gameRoot, msg =>
            {
                try
                {
                    progress.BeginInvoke(new Action(() => { progress.Text = "Shader database: " + msg; }));
                }
                catch { }
            })).ContinueWith(task =>
            {
                progress.Close();
                ShaderPermutationService.InvalidateDatabase();

                if (task.IsFaulted)
                {
                    System.Windows.Forms.MessageBox.Show(
                        "Failed to build the shader database:\n" + (task.Exception?.GetBaseException()?.Message ?? "unknown error"),
                        "Shader database", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    ShaderDatabase.BuildReport report = task.Result;
                    int totalMasks = report.FamilyMaskCounts.Values.Sum();
                    string summary = "Harvested " + totalMasks + " shader permutations across " + report.FamilyMaskCounts.Count +
                        " shader types, from " + report.LevelsHarvested.Count + " levels.";
                    if (report.LevelsSkipped.Count > 0)
                        summary += "\n\nSkipped " + report.LevelsSkipped.Count + " level(s) with modified or missing shader data:\n - " +
                            string.Join("\n - ", report.LevelsSkipped.Take(10)) +
                            (report.LevelsSkipped.Count > 10 ? "\n   ..." : "");
                    System.Windows.Forms.MessageBox.Show(summary, "Shader database", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                materialList_SelectedIndexChanged(null, EventArgs.Empty);
            }, TaskScheduler.FromCurrentSynchronizationContext());
        }

        private void selectMaterial_Click(object sender, EventArgs e)
        {
            if (materialList.SelectedItems.Count == 0)
                return;

            Materials.Material material = materialList.SelectedItems[0].Tag as Materials.Material;
            if (material == null)
                return;

            OnMaterialSelected?.Invoke(material);
            Close();
        }

        /* A material from nothing. The shader family is the only thing that can't be changed later -
         * everything else the material needs is reached from the editor once it exists, so the popup
         * asks for that and a name and stops there. */
        private void newMaterial_Click(object sender, EventArgs e)
        {
            List<ShaderPermutationService.Creatable> options =
                ShaderPermutationService.CreatableFamilies(Content.Level.Shaders, Singleton.PathToAI);
            if (options.Count == 0)
            {
                System.Windows.Forms.MessageBox.Show("No shader families are available to build a material on.",
                    "New material", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SHADER_LIST family;
            string name;
            using (NewMaterialPicker picker = new NewMaterialPicker(options, o => Content.Level.Materials.GetMaterialName(MaterialCalled(o))))
            {
                if (picker.ShowDialog(this) != DialogResult.OK)
                    return;
                family = picker.Family;
                name = picker.MaterialName;
            }
            Materials.Material clash = MaterialCalled(name);
            if (clash != null)
            {
                System.Windows.Forms.MessageBox.Show("The level already has a material called '" + Content.Level.Materials.GetMaterialName(clash) + "'. Pick another name.",
                    "New material", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string error;
            Materials.Material material = ShaderPermutationService.CreateMaterial(
                Content.Level.Materials, Content.Level.Shaders, family, name, Singleton.PathToAI, out error);
            if (material == null)
            {
                System.Windows.Forms.MessageBox.Show(error ?? "The material couldn't be created.",
                    "New material", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            EditHistory.AssetChanged(Content?.Level, AssetKind.MATERIAL, material.Name);
            Singleton.OnResourceModified?.Invoke();
            PopulateUI(material);

            foreach (System.Windows.Forms.ListViewItem item in materialList.Items)
            {
                if (ReferenceEquals(item.Tag, material))
                {
                    item.Selected = true;
                    item.EnsureVisible();
                    break;
                }
            }
        }

        /* The material already called this - by its stored name or the name it shows as, in any case - or null. Two of one
         * name can't be told apart by what finds a material by name (a material mapping's target, an entity's material
         * parameter, the MCP tools), so a new or copied material never takes a name in use */
        private Materials.Material MaterialCalled(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || Content?.Level?.Materials?.Entries == null)
                return null;
            string tidy = name.Trim();
            return Content.Level.Materials.Entries.FirstOrDefault(o => o != null &&
                (string.Equals(o.Name, tidy, StringComparison.OrdinalIgnoreCase) || string.Equals(Content.Level.Materials.GetMaterialName(o), tidy, StringComparison.OrdinalIgnoreCase)));
        }

        /* Only a material nothing draws with can go - a save writes anything still pointing at a
         * removed one as -1 - so what does use it is named, to be pointed elsewhere first. Its
         * textures can go with it, again only those nothing else is left using. */
        private void deleteMaterial_Click(object sender, EventArgs e)
        {
            if (materialList.SelectedItems.Count == 0)
                return;

            Materials.Material material = materialList.SelectedItems[0].Tag as Materials.Material;
            if (material == null)
                return;

            string name = Content.Level.Materials.GetMaterialName(material);
            List<string> uses = AssetUsage.FindMaterialReferences(Content.Level).Describe(material);
            if (uses.Count != 0)
            {
                System.Windows.Forms.MessageBox.Show("'" + name + "' can't be deleted while it is still used by:\n\n"
                    + string.Join("\n", uses.Select(o => "    " + o)) + "\n\nPoint those at another material first.",
                    "Material in use", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (System.Windows.Forms.MessageBox.Show("Are you sure you want to delete '" + name + "'?", "About to delete...",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            List<Materials.Material> deleting = new List<Materials.Material> { material };
            List<Textures.TEX4> textures = AssetUsage.TexturesOnlyUsedBy(Content.Level, deleting, out int sharedTextures);
            if (textures.Count != 0 && System.Windows.Forms.MessageBox.Show(
                    "Also delete the " + (textures.Count == 1 ? "texture" : textures.Count + " textures") + " only this material uses?\n\n"
                    + AssetUsage.ListNames(textures.Select(o => o.Name))
                    + (sharedTextures == 0 ? "" : "\n\n" + sharedTextures + (sharedTextures == 1 ? " other texture it uses is" : " other textures it uses are") + " used elsewhere too, and will be kept."),
                    "Delete associated textures?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                textures.Clear();

            EditHistory.AssetChanged(Content.Level, AssetKind.MATERIAL, material.Name);
            AssetUsage.RemoveByReference(Content.Level.Materials.Entries, deleting);
            foreach (Textures.TEX4 texture in textures)
                EditHistory.AssetChanged(Content.Level, AssetKind.TEXTURE, texture.Name);
            AssetUsage.RemoveByReference(Content.Level.Textures.Entries, textures);

            Singleton.OnResourceModified?.Invoke();
            PopulateUI(null, materialSearchTextBox.Text);
        }

        private void duplicateMaterial_Click(object sender, EventArgs e)
        {
            if (materialList.SelectedItems.Count == 0)
                return;

            Materials.Material material = materialList.SelectedItems[0].Tag as Materials.Material;
            if (material == null)
                return;

            //A second copy of the same material gets a number, never the first copy's name
            string cloneOf = Content.Level.Materials.GetMaterialName(material) + " Clone";
            string cloneName = cloneOf;
            for (int i = 2; MaterialCalled(cloneName) != null; i++)
                cloneName = cloneOf + " " + i;

            var newMaterial = new Materials.Material
            {
                Name = cloneName,
                EngineConstants = new List<float>(material.EngineConstants),
                VertexShaderConstants = new List<float>(material.VertexShaderConstants),
                PixelShaderConstants = new List<float>(material.PixelShaderConstants),
                HullShaderConstants = new List<float>(material.HullShaderConstants),
                DomainShaderConstants = new List<float>(material.DomainShaderConstants),
                Shader = material.Shader,
                PhysicalMaterialIndex = material.PhysicalMaterialIndex,
                EnvironmentMapIndex = material.EnvironmentMapIndex,
                Priority = material.Priority
            };

            for (int i = 0; i < material.TextureReferences.Count; i++)
            {
                var texturePtr = new TexturePtr
                {
                    Texture = material.TextureReferences[i].Texture,
                    Location = material.TextureReferences[i].Location
                };
                newMaterial.TextureReferences.Add(texturePtr);
            }

            newMaterial.OfflineLightFeatures = material.OfflineLightFeatures == null
                ? null
                : (Materials.LightFlags)material.OfflineLightFeatures.Copy();

            Content.Level.Materials.Entries.Add(newMaterial);
            EditHistory.AssetChanged(Content.Level, AssetKind.MATERIAL, newMaterial.Name);
            Singleton.OnResourceModified?.Invoke();
            PopulateUI(newMaterial);

            foreach (System.Windows.Forms.ListViewItem item in materialList.Items)
            {
                if (ReferenceEquals(item.Tag, newMaterial))
                {
                    item.Selected = true;
                    item.EnsureVisible();
                    break;
                }
            }
        }
    }
}
