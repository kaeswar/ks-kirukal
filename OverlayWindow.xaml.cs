using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace MyScreenWriter;

public enum Board { None, White, Black }

public partial class OverlayWindow : Window
{
    private const double MinimumShapeSize = 4;
    private const double MinimumTextSpace = 200;

    // Windows sends clicks through fully transparent pixels, so drawing needs a barely visible fill.
    private static readonly Brush DrawableGlass = new SolidColorBrush(Color.FromArgb(1, 0, 0, 0));

    private readonly HistoryManager history;
    private DrawingTool tool = new PenTool();
    private Color inkColor = Colors.Red;
    private double thickness = 4;
    private FontFamily textFont = new("Segoe UI");
    private double textSize = 24;
    private Point? shapeStart;
    private int monitorIndex;

    public event Action? ModeChanged;

    public bool IsDrawing { get; private set; }
    public Board Board { get; private set; }
    public ScreenBounds CurrentMonitor { get; private set; }
    private bool IsTyping => TextEditor.Visibility == Visibility.Visible;

    public OverlayWindow()
    {
        InitializeComponent();
        history = new HistoryManager(Ink.Strokes);

        Ink.PreviewMouseLeftButtonDown += BeginShape;
        Ink.PreviewMouseLeftButtonDown += BeginText;
        Ink.PreviewMouseMove += PreviewShape;
        Ink.PreviewMouseLeftButtonUp += CommitShape;
        Ink.LostMouseCapture += (_, _) => CancelShape();
        PreviewKeyDown += (_, e) => HandleShortcut(e);
    }

    protected override void OnSourceInitialized(EventArgs e)
    {
        base.OnSourceInitialized(e);
        CoverMonitor();
        ApplyState();
    }

    public void SetDrawing(bool enabled)
    {
        IsDrawing = enabled;
        // A board hides the chart, so it must never be shown while clicks reach the chart.
        if (!enabled) Board = Board.None;
        ApplyState();
        if (enabled) Activate();
    }

    public void ShowNextBoard()
    {
        Board = (Board)(((int)Board + 1) % 3);
        SetDrawing(true);
    }

    public void UseTool(DrawingTool selected)
    {
        tool = selected;
        SetDrawing(true);
    }

    public void UseColor(Color color)
    {
        inkColor = color;
        ApplyState();
    }

    public void UseThickness(double value)
    {
        thickness = value;
        ApplyState();
    }

    public void UseTextStyle(FontFamily font, double size)
    {
        textFont = font;
        textSize = size;
        ApplyState();
    }

    public void Undo()
    {
        FinishText();
        history.Undo();
    }

    public void Redo()
    {
        FinishText();
        history.Redo();
    }

    public void ClearAll()
    {
        FinishText();
        if (Ink.Strokes.Count > 0) Ink.Strokes.Clear();
    }

    public void MoveToNextMonitor()
    {
        monitorIndex++;
        CoverMonitor();
    }

    public void HandleShortcut(KeyEventArgs e)
    {
        if (IsTyping)
        {
            if (e.Key != Key.Escape) return;
            FinishText();
            e.Handled = true;
            return;
        }

        var isControl = Keyboard.Modifiers == ModifierKeys.Control;
        if (e.Key == Key.Escape) SetDrawing(false);
        else if (isControl && e.Key == Key.Z) Undo();
        else if (isControl && e.Key == Key.Y) Redo();
        else return;
        e.Handled = true;
    }

    private void CoverMonitor()
    {
        var monitors = NativeWindow.Monitors();
        monitorIndex %= monitors.Count;
        CurrentMonitor = monitors[monitorIndex];
        NativeWindow.Cover(this, CurrentMonitor);
    }

    private void ApplyState()
    {
        CancelShape();
        if (IsDrawing && tool is TextTool) StyleTextEditor();
        else FinishText();
        Ink.EditingMode = IsDrawing ? tool.EditingMode : InkCanvasEditingMode.None;
        Ink.Cursor = tool.CreateCursor(inkColor);
        Ink.DefaultDrawingAttributes = tool.CreateAttributes(inkColor, thickness);
        Ink.Background = Board switch
        {
            Board.White => Brushes.White,
            Board.Black => Brushes.Black,
            _ => IsDrawing ? DrawableGlass : Brushes.Transparent
        };
        NativeWindow.SetClickThrough(this, !IsDrawing);
        ModeChanged?.Invoke();
    }

    private void BeginText(object sender, MouseButtonEventArgs e)
    {
        if (!IsDrawing || tool is not TextTool) return;
        FinishText();

        var position = e.GetPosition(Ink);
        var left = Math.Max(0, Math.Min(position.X, Ink.ActualWidth - MinimumTextSpace));
        Canvas.SetLeft(TextEditor, left);
        Canvas.SetTop(TextEditor, position.Y - textSize / 2);
        TextEditor.MaxWidth = Ink.ActualWidth - left;
        TextEditor.Visibility = Visibility.Visible;
        StyleTextEditor();
        e.Handled = true;
    }

    private void StyleTextEditor()
    {
        TextEditor.FontFamily = textFont;
        TextEditor.FontSize = textSize;
        TextEditor.Foreground = TextEditor.CaretBrush = new SolidColorBrush(inkColor);
        if (!IsTyping) return;
        Activate();
        TextEditor.Focus();
    }

    private void FinishText()
    {
        if (!IsTyping) return;

        if (!string.IsNullOrWhiteSpace(TextEditor.Text))
        {
            TextEditor.UpdateLayout();
            TextEditor.ScrollToHome();
            var origin = TextEditor.TranslatePoint(TextEditor.GetRectFromCharacterIndex(0).TopLeft, Ink);
            var typeface = new Typeface(TextEditor.FontFamily, TextEditor.FontStyle, TextEditor.FontWeight, TextEditor.FontStretch);
            var text = new FormattedText(TextEditor.Text.TrimEnd(), CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                typeface, TextEditor.FontSize, TextEditor.Foreground, VisualTreeHelper.GetDpi(this).PixelsPerDip)
            {
                MaxTextWidth = Ink.ActualWidth - origin.X
            };
            Ink.Strokes.Add(new TextStroke(text, origin));
        }

        TextEditor.Clear();
        TextEditor.Visibility = Visibility.Collapsed;
    }

    private void BeginShape(object sender, MouseButtonEventArgs e)
    {
        if (!IsDrawing || tool is not ShapeTool) return;
        Ink.CaptureMouse();
        shapeStart = e.GetPosition(Ink);
    }

    private void PreviewShape(object sender, MouseEventArgs e)
    {
        if (shapeStart is not { } start || tool is not ShapeTool shape) return;
        ShapePreview.Strokes.Clear();
        var end = e.GetPosition(Ink);
        if ((end - start).Length >= MinimumShapeSize)
            ShapePreview.Strokes.Add(shape.CreateStroke(start, end, Ink.DefaultDrawingAttributes));
    }

    private void CommitShape(object sender, MouseButtonEventArgs e)
    {
        if (shapeStart is not { } start || tool is not ShapeTool shape) return;
        var end = e.GetPosition(Ink);
        if ((end - start).Length >= MinimumShapeSize)
            Ink.Strokes.Add(shape.CreateStroke(start, end, Ink.DefaultDrawingAttributes));
        CancelShape();
    }

    private void CancelShape()
    {
        if (shapeStart is null) return;
        shapeStart = null;
        ShapePreview.Strokes.Clear();
        Ink.ReleaseMouseCapture();
    }
}
