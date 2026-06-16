using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using MediaColor = System.Windows.Media.Color;
using WpfButton = System.Windows.Controls.Button;
using WpfTextBox = System.Windows.Controls.TextBox;

namespace GradientGenerator;

public partial class ColorPickerWindow : Window
{
    private const int CustomColorCount = 16;
    private static readonly List<MediaColor?> CustomColors = Enumerable.Repeat<MediaColor?>(null, CustomColorCount).ToList();
    private bool isUpdating;

    public ColorPickerWindow(MediaColor initialColor)
    {
        InitializeComponent();
        SelectedColor = initialColor;
        RenderCustomColors();
        UpdateInputs(initialColor);
    }

    public MediaColor SelectedColor { get; private set; }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source && IsInteractiveElement(source))
        {
            return;
        }

        DragMove();
    }

    private static bool IsInteractiveElement(DependencyObject source)
    {
        DependencyObject? current = source;
        while (current is not null)
        {
            if (current is WpfButton or WpfTextBox)
            {
                return true;
            }

            current = VisualTreeHelper.GetParent(current);
        }

        return false;
    }

    private void PresetButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is WpfButton { Background: SolidColorBrush brush })
        {
            SelectedColor = brush.Color;
            UpdateInputs(SelectedColor);
        }
    }

    private void CustomColorButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is WpfButton { Tag: int index } && CustomColors[index] is { } color)
        {
            SelectedColor = color;
            UpdateInputs(color);
        }
    }

    private void AddCustomColorButton_Click(object sender, RoutedEventArgs e)
    {
        int emptyIndex = CustomColors.FindIndex(color => color is null);
        int targetIndex = emptyIndex >= 0 ? emptyIndex : 0;

        if (emptyIndex < 0)
        {
            for (int i = CustomColors.Count - 1; i > 0; i--)
            {
                CustomColors[i] = CustomColors[i - 1];
            }
        }

        CustomColors[targetIndex] = SelectedColor;
        RenderCustomColors();
    }

    private void RgbTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (isUpdating)
        {
            return;
        }

        if (TryGetByte(RedTextBox.Text, out byte red) &&
            TryGetByte(GreenTextBox.Text, out byte green) &&
            TryGetByte(BlueTextBox.Text, out byte blue))
        {
            SelectedColor = MediaColor.FromRgb(red, green, blue);
            UpdatePreview();
            UpdateHexText();
        }
    }

    private void HexTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (isUpdating)
        {
            return;
        }

        string text = HexTextBox.Text.Trim().TrimStart('#');
        if (text.Length == 6 &&
            byte.TryParse(text[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte red) &&
            byte.TryParse(text.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte green) &&
            byte.TryParse(text.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte blue))
        {
            SelectedColor = MediaColor.FromRgb(red, green, blue);
            UpdatePreview();
            UpdateRgbText();
        }
    }

    private void NumberTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(char.IsDigit);
    }

    private void ConfirmButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = true;
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }

    private void RenderCustomColors()
    {
        CustomColorsPanel.Children.Clear();
        for (int i = 0; i < CustomColorCount; i++)
        {
            var color = CustomColors[i];
            WpfButton button = new()
            {
                Style = (Style)FindResource("ColorSlotButtonStyle"),
                Background = color is { } actualColor
                    ? new SolidColorBrush(actualColor)
                    : new SolidColorBrush(MediaColor.FromArgb(72, 255, 255, 255)),
                BorderBrush = color is null
                    ? new SolidColorBrush(MediaColor.FromArgb(150, 146, 168, 255))
                    : new SolidColorBrush(MediaColor.FromArgb(255, 146, 168, 255)),
                Tag = i,
                ToolTip = color is null ? "空自定义颜色" : ToHex(color.Value)
            };
            button.Click += CustomColorButton_Click;
            CustomColorsPanel.Children.Add(button);
        }
    }

    private void UpdateInputs(MediaColor color)
    {
        isUpdating = true;
        SelectedColor = color;
        RedTextBox.Text = color.R.ToString(CultureInfo.InvariantCulture);
        GreenTextBox.Text = color.G.ToString(CultureInfo.InvariantCulture);
        BlueTextBox.Text = color.B.ToString(CultureInfo.InvariantCulture);
        HexTextBox.Text = ToHex(color);
        isUpdating = false;
        UpdatePreview();
    }

    private void UpdateRgbText()
    {
        isUpdating = true;
        RedTextBox.Text = SelectedColor.R.ToString(CultureInfo.InvariantCulture);
        GreenTextBox.Text = SelectedColor.G.ToString(CultureInfo.InvariantCulture);
        BlueTextBox.Text = SelectedColor.B.ToString(CultureInfo.InvariantCulture);
        isUpdating = false;
    }

    private void UpdateHexText()
    {
        isUpdating = true;
        HexTextBox.Text = ToHex(SelectedColor);
        isUpdating = false;
    }

    private void UpdatePreview()
    {
        PreviewBorder.Background = new SolidColorBrush(SelectedColor);
    }

    private static bool TryGetByte(string text, out byte value)
    {
        return byte.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value);
    }

    private static string ToHex(MediaColor color)
    {
        return string.Create(CultureInfo.InvariantCulture, $"{color.R:x2}{color.G:x2}{color.B:x2}");
    }
}
