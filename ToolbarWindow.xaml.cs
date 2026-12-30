using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MyScreenWriter;

public partial class ToolbarWindow : Window
{
    private const int TopMargin = 8;

    private readonly OverlayWindow overlay;
    private readonly Dictionary<RadioButton, DrawingTool> tools;
    private RadioButton selectedTool;
    private DonateWindow? donateWindow;

    public ToolbarWindow(OverlayWindow overlay)
    {
        InitializeComponent();
        this.overlay = overlay;
        tools = new()
        {
            [Pen] = new PenTool(),
            [Highlighter] = new HighlighterTool(),
            [Line] = new LineTool(),
            [Arrow] = new ArrowTool(),
            [Box] = new RectangleTool(),
            [TextButton] = new TextTool(),
            [Eraser] = new EraserTool()
        };
        selectedTool = Pen;
        overlay.UseColor(Color.FromRgb(0xFF, 0x3B, 0x30));
        overlay.ModeChanged += ShowMode;
        PreviewKeyDown += (_, e) => overlay.HandleShortcut(e);
        ContentRendered += (_, _) => MoveToTopCenter();
        FontPicker.ItemsSource = Fonts.SystemFontFamilies.Select(font => font.Source).Order().ToList();
        SizePicker.ItemsSource = new double[] { 14, 18, 24, 32, 48, 64, 96 };
        FontPicker.SelectedItem = "Segoe UI";
        SizePicker.SelectedItem = 24d;
        ShowMode();
    }

    public void ToggleDrawing()
    {
        if (!IsVisible) ToggleHidden();
        overlay.SetDrawing(!overlay.IsDrawing);
    }

    public void ToggleHidden()
    {
        if (IsVisible)
        {
            overlay.SetDrawing(false);
            donateWindow?.Close();
            Hide();
            overlay.Hide();
        }
        else
        {
            overlay.Show();
            Show();
        }
    }

    public void DisableHiding() => HideButton.IsEnabled = false;

    private void ShowMode()
    {
        MouseMode.IsChecked = !overlay.IsDrawing;
        selectedTool.IsChecked = overlay.IsDrawing;
        TextOptions.Visibility = overlay.IsDrawing && selectedTool == TextButton ? Visibility.Visible : Visibility.Collapsed;
        BoardIcon.Background = overlay.Board switch
        {
            Board.White => Brushes.White,
            Board.Black => Brushes.Black,
            _ => Brushes.Transparent
        };
    }

    private void MoveToTopCenter()
    {
        var monitor = overlay.CurrentMonitor;
        var width = (int)(ActualWidth * VisualTreeHelper.GetDpi(this).DpiScaleX);
        NativeWindow.MoveTo(this, monitor.Left + (monitor.Width - width) / 2, monitor.Top + TopMargin);
    }

    private void SelectTool(object sender, RoutedEventArgs e)
    {
        selectedTool = (RadioButton)e.Source;
        overlay.UseTool(tools[selectedTool]);
    }

    private void SelectColor(object sender, RoutedEventArgs e) =>
        overlay.UseColor(((SolidColorBrush)((RadioButton)e.Source).Background).Color);

    private void SelectThickness(object sender, RoutedEventArgs e) =>
        overlay.UseThickness(double.Parse((string)((RadioButton)e.Source).Tag, CultureInfo.InvariantCulture));

    private void SelectTextStyle(object sender, SelectionChangedEventArgs e)
    {
        if (FontPicker.SelectedItem is string font && SizePicker.SelectedItem is double size)
            overlay.UseTextStyle(new FontFamily(font), size);
    }

    private void MoveToNextMonitor(object sender, RoutedEventArgs e)
    {
        overlay.MoveToNextMonitor();
        MoveToTopCenter();
    }

    private void UseMouse(object sender, RoutedEventArgs e) => overlay.SetDrawing(false);
    private void Undo(object sender, RoutedEventArgs e) => overlay.Undo();
    private void Redo(object sender, RoutedEventArgs e) => overlay.Redo();
    private void ClearAll(object sender, RoutedEventArgs e) => overlay.ClearAll();
    private void ShowNextBoard(object sender, RoutedEventArgs e) => overlay.ShowNextBoard();
    private void HideAll(object sender, RoutedEventArgs e) => ToggleHidden();
    private void ShowDonation(object sender, RoutedEventArgs e)
    {
        overlay.SetDrawing(false);
        donateWindow?.Close();
        donateWindow = new DonateWindow(overlay.CurrentMonitor) { Owner = this };
        donateWindow.Show();
    }

    private void Exit(object sender, RoutedEventArgs e) => Close();
    private void DragToolbar(object sender, MouseButtonEventArgs e) => DragMove();
}
