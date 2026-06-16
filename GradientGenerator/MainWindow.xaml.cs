using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using MediaBrushes = System.Windows.Media.Brushes;
using MediaColor = System.Windows.Media.Color;
using InputKeyEventArgs = System.Windows.Input.KeyEventArgs;
using InputMouseEventArgs = System.Windows.Input.MouseEventArgs;
using ShapeRectangle = System.Windows.Shapes.Rectangle;
using WpfButtonBase = System.Windows.Controls.Primitives.ButtonBase;
using WpfClipboard = System.Windows.Clipboard;
using WpfComboBox = System.Windows.Controls.ComboBox;
using WpfCursors = System.Windows.Input.Cursors;
using WpfPoint = System.Windows.Point;
using WpfTextBox = System.Windows.Controls.TextBox;

namespace GradientGenerator;

public partial class MainWindow : Window
{
    private readonly List<MediaColor> colors = [];
    private readonly List<double> colorPositions = [];
    private int selectedColorIndex;
    private bool isDraggingColorStop;

    public MainWindow()
    {
        InitializeComponent();
        GradientTemplateComboBox.ItemsSource = GradientTemplates.Templates.Keys;
        GradientTemplateComboBox.Text = "模板";
        SyncColor();
    }

    private void WindowShell_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            return;
        }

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
            if (current is WpfButtonBase or WpfTextBox or WpfComboBox or Canvas)
            {
                return true;
            }

            current = VisualTreeHelper.GetParent(current);
        }

        return false;
    }

    private void GithubButton_Click(object sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo
        {
            FileName = "https://github.com/bilimoing/GradientGenerator",
            UseShellExecute = true
        });
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void InputPasteButton_Click(object sender, RoutedEventArgs e)
    {
        if (WpfClipboard.ContainsText())
        {
            InputTextBox.Text = WpfClipboard.GetText();
        }
    }

    private void CopyInputButton_Click(object sender, RoutedEventArgs e)
    {
        WpfClipboard.SetText(InputTextBox.Text);
    }

    private void CopyOutputButton_Click(object sender, RoutedEventArgs e)
    {
        WpfClipboard.SetText(OutputTextBox.Text);
    }

    private void InputTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        InputCountChars.Text = InputTextBox.Text.Length.ToString(CultureInfo.InvariantCulture);
    }

    private void OutputTextBox_TextChanged(object sender, TextChangedEventArgs e)
    {
        OutputCountChars.Text = OutputTextBox.Text.Length.ToString(CultureInfo.InvariantCulture);
    }

    private void AddColorButton_Click(object sender, RoutedEventArgs e)
    {
        ColorPickerWindow colorPicker = new(colors.Count > 0 ? colors[selectedColorIndex] : MediaColor.FromRgb(122, 168, 255))
        {
            Owner = this
        };

        if (colorPicker.ShowDialog() != true)
        {
            return;
        }

        colors.Add(colorPicker.SelectedColor);
        colorPositions.Add(colors.Count == 1 ? 0 : 1);
        NormalizeColorPositions();
        selectedColorIndex = colors.Count - 1;
        SyncColor();
    }

    private void ChangeColorButton_Click(object sender, RoutedEventArgs e)
    {
        if (colors.Count == 0)
        {
            return;
        }

        ColorPickerWindow colorPicker = new(colors[selectedColorIndex])
        {
            Owner = this
        };

        if (colorPicker.ShowDialog() == true)
        {
            colors[selectedColorIndex] = colorPicker.SelectedColor;
            SyncColor();
        }
    }

    private void ClearColorsButton_Click(object sender, RoutedEventArgs e)
    {
        colors.Clear();
        colorPositions.Clear();
        selectedColorIndex = 0;
        SyncColor();
    }

    private void DeleteColorButton_Click(object sender, RoutedEventArgs e)
    {
        if (colors.Count == 0)
        {
            SyncColor();
            return;
        }

        colors.RemoveAt(selectedColorIndex);
        colorPositions.RemoveAt(selectedColorIndex);
        if (selectedColorIndex >= colors.Count)
        {
            selectedColorIndex = Math.Max(0, colors.Count - 1);
        }

        NormalizeColorPositions();
        SyncColor();
    }

    private void Reverse_Click(object sender, RoutedEventArgs e)
    {
        colors.Reverse();
        colorPositions.Reverse();
        for (int i = 0; i < colorPositions.Count; i++)
        {
            colorPositions[i] = 1 - colorPositions[i];
        }

        SortColorStops();
        selectedColorIndex = colors.Count > 0 ? colors.Count - 1 - selectedColorIndex : 0;
        SyncColor();
    }

    private void GradientTemplateComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (GradientTemplateComboBox.SelectedItem is not string templateName ||
            !GradientTemplates.Templates.TryGetValue(templateName, out MediaColor[]? templateColors))
        {
            return;
        }

        colors.Clear();
        colors.AddRange(templateColors);
        RebuildEvenPositions();
        selectedColorIndex = 0;
        SyncColor();
    }

    private void ColorPickedID_LostFocus(object sender, RoutedEventArgs e)
    {
        ApplyColorIndexInput();
    }

    private void ColorPickedID_KeyDown(object sender, InputKeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ApplyColorIndexInput();
        }
    }

    private void ColorChannel_LostFocus(object sender, RoutedEventArgs e)
    {
        ApplyRgbChannelInput();
    }

    private void ColorChannel_KeyDown(object sender, InputKeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ApplyRgbChannelInput();
        }
    }

    private void ColorHEX_LostFocus(object sender, RoutedEventArgs e)
    {
        ApplyHexInput();
    }

    private void ColorHEX_KeyDown(object sender, InputKeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            ApplyHexInput();
        }
    }

    private void NumberTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !e.Text.All(char.IsDigit);
    }

    private void ColorStopCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (colors.Count == 0)
        {
            return;
        }

        selectedColorIndex = GetNearestStopIndex(e.GetPosition(ColorStopCanvas).X);
        isDraggingColorStop = true;
        ColorStopCanvas.CaptureMouse();
        UpdateSelectedPosition(e.GetPosition(ColorStopCanvas).X);
    }

    private void ColorStopCanvas_MouseMove(object sender, InputMouseEventArgs e)
    {
        if (!isDraggingColorStop || colors.Count == 0)
        {
            return;
        }

        UpdateSelectedPosition(e.GetPosition(ColorStopCanvas).X);
    }

    private void ColorStopCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!isDraggingColorStop)
        {
            return;
        }

        isDraggingColorStop = false;
        ColorStopCanvas.ReleaseMouseCapture();
        SortColorStops();
        SyncColor();
    }

    private void ApplyColorIndexInput()
    {
        if (colors.Count == 0)
        {
            selectedColorIndex = 0;
            SyncColor();
            return;
        }

        if (int.TryParse(ColorPickedID.Text, NumberStyles.None, CultureInfo.InvariantCulture, out int newIndex))
        {
            selectedColorIndex = Math.Clamp(newIndex, 0, colors.Count - 1);
        }

        SyncColor();
    }

    private void ApplyRgbChannelInput()
    {
        if (colors.Count == 0)
        {
            SyncColor();
            return;
        }

        if (TryGetByte(ColorRedTextBox.Text, out byte red) &&
            TryGetByte(ColorGreenTextBox.Text, out byte green) &&
            TryGetByte(ColorBlueTextBox.Text, out byte blue))
        {
            colors[selectedColorIndex] = MediaColor.FromRgb(red, green, blue);
        }

        SyncColor();
    }

    private void ApplyHexInput()
    {
        if (colors.Count == 0)
        {
            SyncColor();
            return;
        }

        string text = ColorHEX.Text.Trim().TrimStart('#');
        if (text.Length == 6 &&
            byte.TryParse(text[..2], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte red) &&
            byte.TryParse(text.Substring(2, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte green) &&
            byte.TryParse(text.Substring(4, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out byte blue))
        {
            colors[selectedColorIndex] = MediaColor.FromRgb(red, green, blue);
        }

        SyncColor();
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
        if (colors.Count == 0 || InputTextBox.Text.Length == 0)
        {
            OutputTextBox.Text = string.Empty;
            return;
        }

        string text = InputTextBox.Text;
        MediaColor[] gradient = GenerateGradient(colors, colorPositions, text.Length);
        StringBuilder result = new(text.Length * 15);

        for (int i = 0; i < text.Length; i++)
        {
            if (char.IsWhiteSpace(text[i]))
            {
                result.Append(text[i]);
                continue;
            }

            result.Append("[c/")
                .Append(ToHex(gradient[i]))
                .Append(':')
                .Append(text[i])
                .Append(']');
        }

        OutputTextBox.Text = result.ToString();
    }

    private void SyncColor()
    {
        CountColors.Text = colors.Count.ToString(CultureInfo.InvariantCulture);
        ColorPickedID.Text = selectedColorIndex.ToString(CultureInfo.InvariantCulture);

        if (colors.Count == 0)
        {
            ColorRedTextBox.Text = "-";
            ColorGreenTextBox.Text = "-";
            ColorBlueTextBox.Text = "-";
            ColorHEX.Text = "-";
            PickedColorBorder.Background = MediaBrushes.Transparent;
            GradientExampleBorder.Background = MediaBrushes.Transparent;
            ColorStopCanvas.Children.Clear();
            return;
        }

        selectedColorIndex = Math.Clamp(selectedColorIndex, 0, colors.Count - 1);
        EnsurePositionCount();
        SortColorStops();
        ColorPickedID.Text = selectedColorIndex.ToString(CultureInfo.InvariantCulture);

        MediaColor pickedColor = colors[selectedColorIndex];
        ColorRedTextBox.Text = pickedColor.R.ToString(CultureInfo.InvariantCulture);
        ColorGreenTextBox.Text = pickedColor.G.ToString(CultureInfo.InvariantCulture);
        ColorBlueTextBox.Text = pickedColor.B.ToString(CultureInfo.InvariantCulture);
        ColorHEX.Text = ToHex(pickedColor);
        PickedColorBorder.Background = new SolidColorBrush(pickedColor);
        UpdatePreviewBrushes();
        RenderColorStops();
    }

    private void UpdatePreviewBrushes()
    {
        if (colors.Count == 0)
        {
            return;
        }
GradientExampleBorder.Background = CreateLinearGradientBrush(colors, colorPositions);
}


    private void RenderColorStops()
    {
        ColorStopCanvas.Children.Clear();
        if (colors.Count == 0)
        {
            return;
        }

        double width = Math.Max(1, ColorStopCanvas.ActualWidth);
        double height = Math.Max(1, ColorStopCanvas.ActualHeight);
        double railY = Math.Max(24, height - 28);

        ShapeRectangle rail = new()
        {
            Height = 2,
            Width = width - 32,
            Fill = new SolidColorBrush(MediaColor.FromArgb(100, 255, 255, 255)),
            RadiusX = 1,
            RadiusY = 1
        };
        Canvas.SetLeft(rail, 16);
        Canvas.SetTop(rail, railY);
        ColorStopCanvas.Children.Add(rail);

        for (int i = 0; i < colors.Count; i++)
        {
            double x = 16 + (width - 32) * colorPositions[i];
            Ellipse marker = new()
            {
                Width = i == selectedColorIndex ? 22 : 18,
                Height = i == selectedColorIndex ? 22 : 18,
                Fill = new SolidColorBrush(colors[i]),
                Stroke = MediaBrushes.White,
                StrokeThickness = i == selectedColorIndex ? 3 : 2,
                Cursor = WpfCursors.Hand,
                Tag = i
            };
            marker.MouseLeftButtonDown += ColorStopMarker_MouseLeftButtonDown;
            marker.MouseLeftButtonUp += ColorStopCanvas_MouseLeftButtonUp;
            marker.MouseMove += ColorStopCanvas_MouseMove;
            Canvas.SetLeft(marker, x - marker.Width / 2);
            Canvas.SetTop(marker, railY - marker.Height / 2);
            ColorStopCanvas.Children.Add(marker);
        }
    }

    private void ColorStopMarker_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement { Tag: int index })
        {
            selectedColorIndex = index;
            isDraggingColorStop = true;
            ColorStopCanvas.CaptureMouse();
            e.Handled = true;
            SyncColor();
        }
    }

    private void UpdateSelectedPosition(double mouseX)
    {
        double width = Math.Max(1, ColorStopCanvas.ActualWidth - 32);
        double position = Math.Clamp((mouseX - 16) / width, 0, 1);
        colorPositions[selectedColorIndex] = position;
        UpdatePreviewBrushes();
        RenderColorStops();
    }

    private int GetNearestStopIndex(double mouseX)
    {
        double width = Math.Max(1, ColorStopCanvas.ActualWidth - 32);
        double normalized = Math.Clamp((mouseX - 16) / width, 0, 1);
        int nearestIndex = 0;
        double nearestDistance = double.MaxValue;

        for (int i = 0; i < colorPositions.Count; i++)
        {
            double distance = Math.Abs(colorPositions[i] - normalized);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestIndex = i;
            }
        }

        return nearestIndex;
    }

    private void RebuildEvenPositions()
    {
        colorPositions.Clear();
        if (colors.Count == 0)
        {
            return;
        }

        if (colors.Count == 1)
        {
            colorPositions.Add(0);
            return;
        }

        for (int i = 0; i < colors.Count; i++)
        {
            colorPositions.Add((double)i / (colors.Count - 1));
        }
    }

    private void EnsurePositionCount()
    {
        while (colorPositions.Count < colors.Count)
        {
            colorPositions.Add(colors.Count == 1 ? 0 : 1);
        }

        while (colorPositions.Count > colors.Count)
        {
            colorPositions.RemoveAt(colorPositions.Count - 1);
        }
    }

    private void NormalizeColorPositions()
    {
        EnsurePositionCount();
        if (colors.Count == 1)
        {
            colorPositions[0] = 0;
            return;
        }

        if (colorPositions.Distinct().Count() == 1)
        {
            RebuildEvenPositions();
        }

        SortColorStops();
    }

    private void SortColorStops()
    {
        if (colors.Count <= 1)
        {
            return;
        }

        MediaColor selectedColor = colors[selectedColorIndex];
        double selectedPosition = colorPositions[selectedColorIndex];
        List<(MediaColor Color, double Position)> sorted = colors
            .Select((color, index) => (Color: color, Position: colorPositions[index]))
            .OrderBy(stop => stop.Position)
            .ToList();

        colors.Clear();
        colorPositions.Clear();
        colors.AddRange(sorted.Select(stop => stop.Color));
        colorPositions.AddRange(sorted.Select(stop => stop.Position));
        selectedColorIndex = sorted.FindIndex(stop => stop.Color.Equals(selectedColor) && Math.Abs(stop.Position - selectedPosition) < 0.0001);
        if (selectedColorIndex < 0)
        {
            selectedColorIndex = 0;
        }
    }

    private static bool TryGetByte(string text, out byte value)
    {
        return byte.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out value);
    }

    private static LinearGradientBrush CreateLinearGradientBrush(IReadOnlyList<MediaColor> sourceColors, IReadOnlyList<double> sourcePositions)
    {
        LinearGradientBrush brush = new()
        {
            StartPoint = new WpfPoint(0, 0.5),
            EndPoint = new WpfPoint(1, 0.5)
        };

        AddGradientStops(brush.GradientStops, sourceColors, sourcePositions);
        return brush;
    }

    private static void AddGradientStops(GradientStopCollection stops, IReadOnlyList<MediaColor> sourceColors, IReadOnlyList<double> sourcePositions)
    {
        if (sourceColors.Count == 1)
        {
            stops.Add(new GradientStop(sourceColors[0], 0));
            stops.Add(new GradientStop(sourceColors[0], 1));
            return;
        }

        for (int i = 0; i < sourceColors.Count; i++)
        {
            double offset = sourcePositions.Count > i ? sourcePositions[i] : (double)i / (sourceColors.Count - 1);
            stops.Add(new GradientStop(sourceColors[i], Math.Clamp(offset, 0, 1)));
        }
    }

    private static MediaColor[] GenerateGradient(IReadOnlyList<MediaColor> sourceColors, IReadOnlyList<double> sourcePositions, int count)
    {
        MediaColor[] result = new MediaColor[count];
        if (count == 0)
        {
            return result;
        }

        if (sourceColors.Count == 1 || count == 1)
        {
            Array.Fill(result, sourceColors[0]);
            return result;
        }

        for (int i = 0; i < count; i++)
        {
            double position = (double)i / (count - 1);
            int colorIndex = 0;
            for (int stopIndex = 0; stopIndex < sourceColors.Count - 1; stopIndex++)
            {
                if (position >= sourcePositions[stopIndex] && position <= sourcePositions[stopIndex + 1])
                {
                    colorIndex = stopIndex;
                    break;
                }
            }

            double startPosition = sourcePositions[colorIndex];
            double endPosition = sourcePositions[colorIndex + 1];
            double range = Math.Max(0.0001, endPosition - startPosition);
            double partPosition = Math.Clamp((position - startPosition) / range, 0, 1);

            MediaColor start = sourceColors[colorIndex];
            MediaColor end = sourceColors[colorIndex + 1];

            result[i] = MediaColor.FromRgb(
                Interpolate(start.R, end.R, partPosition),
                Interpolate(start.G, end.G, partPosition),
                Interpolate(start.B, end.B, partPosition));
        }

        return result;
    }

    private static byte Interpolate(byte start, byte end, double position)
    {
        return (byte)(start + ((end - start) * position));
    }

    private static string ToHex(MediaColor color)
    {
        return string.Create(CultureInfo.InvariantCulture, $"{color.R:x2}{color.G:x2}{color.B:x2}");
    }

}
