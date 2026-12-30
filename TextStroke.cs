using System.Windows;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;

namespace MyScreenWriter;

// Text stored as a stroke, so undo, clear and the eraser treat it like any other drawing.
public class TextStroke : Stroke
{
    private readonly FormattedText text;
    private readonly Point origin;

    public TextStroke(FormattedText text, Point origin) : base(CenterLine(text, origin), CoverText(text))
    {
        this.text = text;
        this.origin = origin;
    }

    protected override void DrawCore(DrawingContext context, DrawingAttributes attributes) =>
        context.DrawText(text, origin);

    private static StylusPointCollection CenterLine(FormattedText text, Point origin)
    {
        var middle = origin.Y + text.Height / 2;
        return new([new Point(origin.X, middle), new Point(origin.X + text.Width, middle)]);
    }

    private static DrawingAttributes CoverText(FormattedText text) =>
        new() { StylusTip = StylusTip.Rectangle, Width = 1, Height = text.Height };
}
