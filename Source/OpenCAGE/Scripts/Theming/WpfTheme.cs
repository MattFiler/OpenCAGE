using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup;
using System.Windows.Media;

namespace OpenCAGE.Theming
{
    /// <summary>
    /// OC styling (both light and dark) for WPF views hosted in an ElementHost.
    ///
    /// ThemeEngine only walks WinForms controls, so WPF views otherwise keep WPF's legacy Win7/Aero chrome.
    /// This merges a theme-matched OCStyle ResourceDictionary onto the view's root and refreshes it live
    /// whenever ThemeManager.ThemeChanged fires, covering controls declared in XAML and built in code.
    /// </summary>
    public static class WpfTheme
    {
        private const string Marker = "OpenCAGE.WpfTheme.OC";
        private static string _darkXaml;
        private static string _lightXaml;

        /// <summary>Theme the view now, and again whenever the theme changes for as long as it is loaded.</summary>
        public static void Follow(FrameworkElement root)
        {
            if (root == null)
                return;

            Apply(root);
            Action changed = () => root.Dispatcher.BeginInvoke(new Action(() => Apply(root)));
            ThemeManager.ThemeChanged += changed;
            root.Unloaded += (s, e) => ThemeManager.ThemeChanged -= changed;
            root.Loaded += (s, e) =>
            {
                ThemeManager.ThemeChanged -= changed;
                ThemeManager.ThemeChanged += changed;
                Apply(root);
            };
        }

        public static void Apply(FrameworkElement root)
        {
            if (root == null)
                return;

            for (int i = root.Resources.MergedDictionaries.Count - 1; i >= 0; i--)
                if (root.Resources.MergedDictionaries[i].Contains(Marker))
                    root.Resources.MergedDictionaries.RemoveAt(i);

            if (System.Windows.Forms.SystemInformation.HighContrast)
            {
                root.ClearValue(TextElement.ForegroundProperty);
                if (root is Control hcControl)
                    hcControl.ClearValue(Control.BackgroundProperty);
                else if (root is Panel hcPanel)
                    hcPanel.ClearValue(Panel.BackgroundProperty);
                return;
            }

            root.Resources.MergedDictionaries.Add(BuildStyles(ThemeManager.IsDark));
            root.SetValue(TextElement.ForegroundProperty, Brush(OCStyle.Text));
            SolidColorBrush bg = Brush(OCStyle.Canvas);
            if (root is Control control)
                control.Background = bg;
            else if (root is Panel panel)
                panel.Background = bg;
        }

        private static SolidColorBrush Brush(System.Drawing.Color colour)
        {
            SolidColorBrush brush = new SolidColorBrush(Color.FromArgb(colour.A, colour.R, colour.G, colour.B));
            brush.Freeze();
            return brush;
        }

        private static string Hex(System.Drawing.Color colour)
        {
            return "#" + colour.R.ToString("X2") + colour.G.ToString("X2") + colour.B.ToString("X2");
        }

        private static ResourceDictionary BuildStyles(bool dark)
        {
            string cached = dark ? _darkXaml : _lightXaml;
            if (cached != null)
                return (ResourceDictionary)XamlReader.Parse(cached);

            // Compute palette directly from OCStyle for the requested mode.
            string canvas = Hex(dark ? System.Drawing.Color.FromArgb(25, 27, 33) : System.Drawing.Color.FromArgb(228, 232, 239));
            string surface = Hex(dark ? System.Drawing.Color.FromArgb(34, 37, 44) : System.Drawing.Color.FromArgb(246, 247, 250));
            string input = Hex(dark ? System.Drawing.Color.FromArgb(25, 27, 33) : System.Drawing.Color.White);
            string text = Hex(dark ? System.Drawing.Color.FromArgb(235, 237, 245) : System.Drawing.Color.FromArgb(33, 36, 48));
            string muted = Hex(dark ? System.Drawing.Color.FromArgb(178, 184, 201) : System.Drawing.Color.FromArgb(83, 91, 112));
            string disabledText = Hex(dark ? System.Drawing.Color.FromArgb(120, 126, 142) : System.Drawing.Color.FromArgb(148, 154, 170));
            string border = Hex(dark ? System.Drawing.Color.FromArgb(70, 74, 86) : System.Drawing.Color.FromArgb(196, 202, 216));
            string fill = Hex(OCStyle.Fill);
            string accent = Hex(dark ? OCStyle.Blend(OCStyle.Berry, System.Drawing.Color.White, 62) : OCStyle.Blend(OCStyle.Violet, OCStyle.Berry, 45));
            string hover = Hex(dark ? OCStyle.Blend(System.Drawing.Color.FromArgb(34, 37, 44), OCStyle.Berry, 38) : System.Drawing.Color.FromArgb(220, 225, 236));
            string pressed = Hex(dark ? OCStyle.Fill : OCStyle.LightActiveFill);
            string pressedText = dark ? "#FFFFFF" : text;
            string tabSelectedBg = dark ? fill : surface;
            string tabSelectedBorder = dark ? fill : border;
            string tabSelectedText = dark ? "#FFFFFF" : text;
            string tabIdleBg = canvas;
            string itemSelectedBg = dark ? fill : Hex(OCStyle.LightActiveFill);
            string itemSelectedText = dark ? "#FFFFFF" : text;
            string thumb = Hex(dark ? System.Drawing.Color.FromArgb(82, 87, 102) : System.Drawing.Color.FromArgb(176, 183, 200));
            string thumbHover = Hex(dark ? System.Drawing.Color.FromArgb(110, 116, 134) : System.Drawing.Color.FromArgb(146, 154, 174));
            string thumbDrag = Hex(dark ? System.Drawing.Color.FromArgb(140, 146, 166) : System.Drawing.Color.FromArgb(118, 126, 148));

            string xaml = @"
<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>
  <SolidColorBrush x:Key='OpenCAGE.WpfTheme.OC' Color='Black'/>

  <Style TargetType='GroupBox'>
    <Setter Property='BorderBrush' Value='{border}'/>
    <Setter Property='Foreground' Value='{text}'/>
    <Setter Property='Background' Value='{canvas}'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='GroupBox'>
          <Grid SnapsToDevicePixels='True'>
            <Grid.RowDefinitions>
              <RowDefinition Height='Auto'/>
              <RowDefinition Height='*'/>
            </Grid.RowDefinitions>
            <ContentPresenter Grid.Row='0' ContentSource='Header' Margin='4,0,4,5' RecognizesAccessKey='True'/>
            <Border Grid.Row='1' CornerRadius='6' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='1' Background='{TemplateBinding Background}' Padding='{TemplateBinding Padding}'>
              <ContentPresenter/>
            </Border>
          </Grid>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='Label'>
    <Setter Property='Foreground' Value='{text}'/>
  </Style>

  <Style TargetType='TabControl'>
    <Setter Property='Background' Value='{surface}'/>
    <Setter Property='BorderBrush' Value='{border}'/>
    <Setter Property='Foreground' Value='{text}'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='TabControl'>
          <Grid SnapsToDevicePixels='True'>
            <Grid.RowDefinitions>
              <RowDefinition Height='Auto'/>
              <RowDefinition Height='*'/>
            </Grid.RowDefinitions>
            <TabPanel x:Name='HeaderPanel' Grid.Row='0' IsItemsHost='True' Margin='2,0,2,-1' Panel.ZIndex='1'/>
            <Border x:Name='ContentPanel' Grid.Row='1' CornerRadius='6' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='1' Padding='4'>
              <ContentPresenter x:Name='PART_SelectedContentHost' ContentSource='SelectedContent'/>
            </Border>
          </Grid>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='TabItem'>
    <Setter Property='Foreground' Value='{muted}'/>
    <Setter Property='Margin' Value='0,0,2,0'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='TabItem'>
          <Border x:Name='Bd' CornerRadius='6,6,0,0' Background='{tabIdleBg}' BorderBrush='{border}' BorderThickness='1,1,1,0' Padding='10,5' SnapsToDevicePixels='True'>
            <ContentPresenter x:Name='HeaderContent' ContentSource='Header' HorizontalAlignment='Center' VerticalAlignment='Center' RecognizesAccessKey='True'/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property='IsMouseOver' Value='True'>
              <Setter TargetName='Bd' Property='Background' Value='{hover}'/>
              <Setter Property='Foreground' Value='{text}'/>
            </Trigger>
            <Trigger Property='IsSelected' Value='True'>
              <Setter TargetName='Bd' Property='Background' Value='{tabSelectedBg}'/>
              <Setter TargetName='Bd' Property='BorderBrush' Value='{tabSelectedBorder}'/>
              <Setter Property='Foreground' Value='{tabSelectedText}'/>
              <Setter Property='Panel.ZIndex' Value='2'/>
            </Trigger>
            <Trigger Property='IsEnabled' Value='False'>
              <Setter Property='Foreground' Value='{disabledText}'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='Button'>
    <Setter Property='Foreground' Value='{text}'/>
    <Setter Property='Background' Value='{surface}'/>
    <Setter Property='BorderBrush' Value='{border}'/>
    <Setter Property='BorderThickness' Value='1'/>
    <Setter Property='Padding' Value='10,4'/>
    <Setter Property='MinHeight' Value='26'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='Button'>
          <Border x:Name='Bd' CornerRadius='5' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' Padding='{TemplateBinding Padding}' SnapsToDevicePixels='True'>
            <ContentPresenter HorizontalAlignment='{TemplateBinding HorizontalContentAlignment}' VerticalAlignment='{TemplateBinding VerticalContentAlignment}' RecognizesAccessKey='True'/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property='IsMouseOver' Value='True'>
              <Setter TargetName='Bd' Property='Background' Value='{hover}'/>
              <Setter TargetName='Bd' Property='BorderBrush' Value='{accent}'/>
            </Trigger>
            <Trigger Property='IsPressed' Value='True'>
              <Setter TargetName='Bd' Property='Background' Value='{pressed}'/>
              <Setter TargetName='Bd' Property='BorderBrush' Value='{accent}'/>
              <Setter Property='Foreground' Value='{pressedText}'/>
            </Trigger>
            <Trigger Property='IsEnabled' Value='False'>
              <Setter Property='Foreground' Value='{disabledText}'/>
              <Setter TargetName='Bd' Property='Background' Value='{canvas}'/>
              <Setter TargetName='Bd' Property='BorderBrush' Value='{border}'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='TextBox'>
    <Setter Property='Foreground' Value='{text}'/>
    <Setter Property='Background' Value='{input}'/>
    <Setter Property='BorderBrush' Value='{border}'/>
    <Setter Property='BorderThickness' Value='1'/>
    <Setter Property='Padding' Value='6,3'/>
    <Setter Property='MinHeight' Value='26'/>
    <Setter Property='VerticalContentAlignment' Value='Center'/>
    <Setter Property='CaretBrush' Value='{text}'/>
    <Setter Property='SelectionBrush' Value='{fill}'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='TextBox'>
          <Border x:Name='Bd' CornerRadius='5' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' SnapsToDevicePixels='True'>
            <ScrollViewer x:Name='PART_ContentHost' Margin='0' VerticalAlignment='{TemplateBinding VerticalContentAlignment}'/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property='IsKeyboardFocused' Value='True'>
              <Setter TargetName='Bd' Property='BorderBrush' Value='{accent}'/>
            </Trigger>
            <Trigger Property='IsMouseOver' Value='True'>
              <Setter TargetName='Bd' Property='BorderBrush' Value='{accent}'/>
            </Trigger>
            <Trigger Property='IsEnabled' Value='False'>
              <Setter Property='Foreground' Value='{disabledText}'/>
              <Setter TargetName='Bd' Property='Opacity' Value='0.7'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='ComboBoxItem'>
    <Setter Property='Foreground' Value='{text}'/>
    <Setter Property='Background' Value='Transparent'/>
    <Setter Property='Padding' Value='8,4'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='ComboBoxItem'>
          <Border x:Name='Bd' CornerRadius='4' Margin='2,1' Background='{TemplateBinding Background}' Padding='{TemplateBinding Padding}' SnapsToDevicePixels='True'>
            <ContentPresenter VerticalAlignment='Center'/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property='IsHighlighted' Value='True'>
              <Setter TargetName='Bd' Property='Background' Value='{hover}'/>
            </Trigger>
            <Trigger Property='IsSelected' Value='True'>
              <Setter TargetName='Bd' Property='Background' Value='{itemSelectedBg}'/>
              <Setter Property='Foreground' Value='{itemSelectedText}'/>
            </Trigger>
            <Trigger Property='IsEnabled' Value='False'>
              <Setter Property='Foreground' Value='{disabledText}'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='ComboBox'>
    <Setter Property='Foreground' Value='{text}'/>
    <Setter Property='Background' Value='{input}'/>
    <Setter Property='BorderBrush' Value='{border}'/>
    <Setter Property='BorderThickness' Value='1'/>
    <Setter Property='Padding' Value='8,3,26,3'/>
    <Setter Property='MinHeight' Value='26'/>
    <Setter Property='VerticalContentAlignment' Value='Center'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='ComboBox'>
          <Grid SnapsToDevicePixels='True'>
            <Border x:Name='Bd' CornerRadius='5' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}'/>
            <ToggleButton x:Name='ToggleButton' Focusable='False' ClickMode='Press' IsChecked='{Binding IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'>
              <ToggleButton.Template>
                <ControlTemplate TargetType='ToggleButton'>
                  <Grid Background='Transparent'>
                    <Grid.ColumnDefinitions>
                      <ColumnDefinition Width='*'/>
                      <ColumnDefinition Width='24'/>
                    </Grid.ColumnDefinitions>
                    <Path x:Name='Arrow' Grid.Column='1' Data='M 0,0 L 4,4 L 8,0' Stroke='{muted}' StrokeThickness='1.5' StrokeStartLineCap='Round' StrokeEndLineCap='Round' StrokeLineJoin='Round' HorizontalAlignment='Center' VerticalAlignment='Center'/>
                  </Grid>
                </ControlTemplate>
              </ToggleButton.Template>
            </ToggleButton>
            <ContentPresenter x:Name='ContentSite' IsHitTestVisible='False' Content='{TemplateBinding SelectionBoxItem}' ContentTemplate='{TemplateBinding SelectionBoxItemTemplate}' ContentTemplateSelector='{TemplateBinding ItemTemplateSelector}' Margin='{TemplateBinding Padding}' VerticalAlignment='{TemplateBinding VerticalContentAlignment}' HorizontalAlignment='Left'/>
            <Popup x:Name='PART_Popup' Placement='Bottom' IsOpen='{TemplateBinding IsDropDownOpen}' AllowsTransparency='True' Focusable='False' PopupAnimation='Fade'>
              <Border x:Name='DropDownBorder' CornerRadius='5' Margin='0,2,0,0' MinWidth='{TemplateBinding ActualWidth}' MaxHeight='{TemplateBinding MaxDropDownHeight}' Background='{surface}' BorderBrush='{border}' BorderThickness='1' Padding='2' SnapsToDevicePixels='True'>
                <ScrollViewer VerticalScrollBarVisibility='Auto' HorizontalScrollBarVisibility='Disabled'>
                  <StackPanel IsItemsHost='True' KeyboardNavigation.DirectionalNavigation='Contained'/>
                </ScrollViewer>
              </Border>
            </Popup>
          </Grid>
          <ControlTemplate.Triggers>
            <Trigger Property='IsMouseOver' Value='True'>
              <Setter TargetName='Bd' Property='BorderBrush' Value='{accent}'/>
            </Trigger>
            <Trigger Property='IsDropDownOpen' Value='True'>
              <Setter TargetName='Bd' Property='BorderBrush' Value='{accent}'/>
            </Trigger>
            <Trigger Property='IsKeyboardFocusWithin' Value='True'>
              <Setter TargetName='Bd' Property='BorderBrush' Value='{accent}'/>
            </Trigger>
            <Trigger Property='IsEnabled' Value='False'>
              <Setter Property='Foreground' Value='{disabledText}'/>
              <Setter TargetName='Bd' Property='Opacity' Value='0.65'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='CheckBox'>
    <Setter Property='Foreground' Value='{text}'/>
    <Setter Property='Margin' Value='0,2'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='CheckBox'>
          <StackPanel Orientation='Horizontal' Background='Transparent'>
            <Border x:Name='Box' Width='15' Height='15' CornerRadius='3' Background='{input}' BorderBrush='{muted}' BorderThickness='1' VerticalAlignment='Center' SnapsToDevicePixels='True'>
              <Path x:Name='Mark' Data='M 2.5,6.8 L 5.6,9.8 L 10.8,3.2' Stroke='#FFFFFF' StrokeThickness='1.8' StrokeStartLineCap='Round' StrokeEndLineCap='Round' StrokeLineJoin='Round' Visibility='Collapsed'/>
            </Border>
            <ContentPresenter Margin='6,0,0,0' VerticalAlignment='Center' RecognizesAccessKey='True'/>
          </StackPanel>
          <ControlTemplate.Triggers>
            <Trigger Property='IsChecked' Value='True'>
              <Setter TargetName='Mark' Property='Visibility' Value='Visible'/>
              <Setter TargetName='Box' Property='Background' Value='{fill}'/>
              <Setter TargetName='Box' Property='BorderBrush' Value='{fill}'/>
            </Trigger>
            <Trigger Property='IsMouseOver' Value='True'>
              <Setter TargetName='Box' Property='BorderBrush' Value='{accent}'/>
            </Trigger>
            <Trigger Property='IsEnabled' Value='False'>
              <Setter Property='Foreground' Value='{disabledText}'/>
              <Setter TargetName='Box' Property='Opacity' Value='0.5'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='RadioButton'>
    <Setter Property='Foreground' Value='{text}'/>
    <Setter Property='Margin' Value='0,2'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='RadioButton'>
          <StackPanel Orientation='Horizontal' Background='Transparent'>
            <Grid Width='15' Height='15' VerticalAlignment='Center' SnapsToDevicePixels='True'>
              <Ellipse x:Name='Ring' Fill='{input}' Stroke='{muted}' StrokeThickness='1'/>
              <Ellipse x:Name='Dot' Width='7' Height='7' Fill='#FFFFFF' Visibility='Collapsed'/>
            </Grid>
            <ContentPresenter Margin='6,0,0,0' VerticalAlignment='Center' RecognizesAccessKey='True'/>
          </StackPanel>
          <ControlTemplate.Triggers>
            <Trigger Property='IsChecked' Value='True'>
              <Setter TargetName='Dot' Property='Visibility' Value='Visible'/>
              <Setter TargetName='Ring' Property='Fill' Value='{fill}'/>
              <Setter TargetName='Ring' Property='Stroke' Value='{fill}'/>
            </Trigger>
            <Trigger Property='IsMouseOver' Value='True'>
              <Setter TargetName='Ring' Property='Stroke' Value='{accent}'/>
            </Trigger>
            <Trigger Property='IsEnabled' Value='False'>
              <Setter Property='Foreground' Value='{disabledText}'/>
              <Setter TargetName='Ring' Property='Opacity' Value='0.5'/>
              <Setter TargetName='Dot' Property='Opacity' Value='0.5'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='ToolTip'>
    <Setter Property='Foreground' Value='{text}'/>
    <Setter Property='Background' Value='{surface}'/>
    <Setter Property='BorderBrush' Value='{border}'/>
    <Setter Property='BorderThickness' Value='1'/>
    <Setter Property='Padding' Value='8,5'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='ToolTip'>
          <Border CornerRadius='5' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' Padding='{TemplateBinding Padding}' SnapsToDevicePixels='True'>
            <ContentPresenter/>
          </Border>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='ContextMenu'>
    <Setter Property='Foreground' Value='{text}'/>
    <Setter Property='Background' Value='{surface}'/>
    <Setter Property='BorderBrush' Value='{border}'/>
    <Setter Property='BorderThickness' Value='1'/>
    <Setter Property='Padding' Value='3'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='ContextMenu'>
          <Border CornerRadius='6' Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='{TemplateBinding BorderThickness}' Padding='{TemplateBinding Padding}' SnapsToDevicePixels='True'>
            <StackPanel IsItemsHost='True' KeyboardNavigation.DirectionalNavigation='Cycle'/>
          </Border>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='MenuItem'>
    <Setter Property='Foreground' Value='{text}'/>
    <Setter Property='Background' Value='Transparent'/>
    <Setter Property='Padding' Value='10,5'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='MenuItem'>
          <Border x:Name='Bd' CornerRadius='4' Margin='1' Background='{TemplateBinding Background}' Padding='{TemplateBinding Padding}' SnapsToDevicePixels='True'>
            <ContentPresenter ContentSource='Header' RecognizesAccessKey='True' VerticalAlignment='Center'/>
          </Border>
          <ControlTemplate.Triggers>
            <Trigger Property='IsHighlighted' Value='True'>
              <Setter TargetName='Bd' Property='Background' Value='{hover}'/>
            </Trigger>
            <Trigger Property='IsEnabled' Value='False'>
              <Setter Property='Foreground' Value='{disabledText}'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='Separator'>
    <Setter Property='Margin' Value='6,4'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='Separator'>
          <Border Height='1' Background='{border}' SnapsToDevicePixels='True'/>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style x:Key='OCScrollThumb' TargetType='Thumb'>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='Thumb'>
          <Border x:Name='T' CornerRadius='3' Background='{thumb}' Margin='2'/>
          <ControlTemplate.Triggers>
            <Trigger Property='IsMouseOver' Value='True'>
              <Setter TargetName='T' Property='Background' Value='{thumbHover}'/>
            </Trigger>
            <Trigger Property='IsDragging' Value='True'>
              <Setter TargetName='T' Property='Background' Value='{thumbDrag}'/>
            </Trigger>
          </ControlTemplate.Triggers>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style x:Key='OCScrollPage' TargetType='RepeatButton'>
    <Setter Property='Focusable' Value='False'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='RepeatButton'>
          <Border Background='Transparent'/>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
  </Style>

  <Style TargetType='ScrollBar'>
    <Setter Property='Background' Value='{canvas}'/>
    <Setter Property='Width' Value='10'/>
    <Setter Property='MinWidth' Value='10'/>
    <Setter Property='Template'>
      <Setter.Value>
        <ControlTemplate TargetType='ScrollBar'>
          <Border Background='{TemplateBinding Background}'>
            <Track x:Name='PART_Track' IsDirectionReversed='True'>
              <Track.DecreaseRepeatButton><RepeatButton Style='{StaticResource OCScrollPage}' Command='ScrollBar.PageUpCommand'/></Track.DecreaseRepeatButton>
              <Track.Thumb><Thumb Style='{StaticResource OCScrollThumb}'/></Track.Thumb>
              <Track.IncreaseRepeatButton><RepeatButton Style='{StaticResource OCScrollPage}' Command='ScrollBar.PageDownCommand'/></Track.IncreaseRepeatButton>
            </Track>
          </Border>
        </ControlTemplate>
      </Setter.Value>
    </Setter>
    <Style.Triggers>
      <Trigger Property='Orientation' Value='Horizontal'>
        <Setter Property='Width' Value='Auto'/>
        <Setter Property='MinWidth' Value='0'/>
        <Setter Property='Height' Value='10'/>
        <Setter Property='MinHeight' Value='10'/>
        <Setter Property='Template'>
          <Setter.Value>
            <ControlTemplate TargetType='ScrollBar'>
              <Border Background='{TemplateBinding Background}'>
                <Track x:Name='PART_Track' IsDirectionReversed='False'>
                  <Track.DecreaseRepeatButton><RepeatButton Style='{StaticResource OCScrollPage}' Command='ScrollBar.PageLeftCommand'/></Track.DecreaseRepeatButton>
                  <Track.Thumb><Thumb Style='{StaticResource OCScrollThumb}'/></Track.Thumb>
                  <Track.IncreaseRepeatButton><RepeatButton Style='{StaticResource OCScrollPage}' Command='ScrollBar.PageRightCommand'/></Track.IncreaseRepeatButton>
                </Track>
              </Border>
            </ControlTemplate>
          </Setter.Value>
        </Setter>
      </Trigger>
    </Style.Triggers>
  </Style>
</ResourceDictionary>";

            xaml = xaml
                .Replace("{canvas}", canvas)
                .Replace("{surface}", surface)
                .Replace("{input}", input)
                .Replace("{text}", text)
                .Replace("{muted}", muted)
                .Replace("{disabledText}", disabledText)
                .Replace("{border}", border)
                .Replace("{fill}", fill)
                .Replace("{accent}", accent)
                .Replace("{hover}", hover)
                .Replace("{pressed}", pressed)
                .Replace("{pressedText}", pressedText)
                .Replace("{tabSelectedBg}", tabSelectedBg)
                .Replace("{tabSelectedBorder}", tabSelectedBorder)
                .Replace("{tabSelectedText}", tabSelectedText)
                .Replace("{tabIdleBg}", tabIdleBg)
                .Replace("{itemSelectedBg}", itemSelectedBg)
                .Replace("{itemSelectedText}", itemSelectedText)
                .Replace("{thumbHover}", thumbHover)
                .Replace("{thumbDrag}", thumbDrag)
                .Replace("{thumb}", thumb);

            if (dark) _darkXaml = xaml;
            else _lightXaml = xaml;

            return (ResourceDictionary)XamlReader.Parse(xaml);
        }
    }
}
