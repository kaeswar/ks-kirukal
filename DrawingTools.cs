using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Media;

namespace MyScreenWriter;

public abstract class DrawingTool
{
    public abstract InkCanvasEditingMode EditingMode { get; }

    public virtual Cursor CreateCursor(Color color) => ToolCursors.Pencil(color);

    public virtual DrawingAttributes CreateAttributes(Color color, double thickness) =>
        new() { Color = color, Width = thickness, Height = thickness };
}

public class PenTool : DrawingTool
{
    public override InkCanvasEditingMode EditingMode => InkCanvasEditingMode.Ink;
}

public class HighlighterTool : PenTool
{
    private const double WidthFactor = 5;

    public override Cursor CreateCursor(Color color) => ToolCursors.Marker(color);

    public override DrawingAttributes CreateAttributes(Color color, double thickness)
    {
        var attributes = base.CreateAttributes(color, thickness * WidthFactor);
        attributes.IsHighlighter = true;
        return attributes;
    }
}

public class EraserTool : DrawingTool
{
    public override InkCanvasEditingMode EditingMode => InkCanvasEditingMode.EraseByStroke;
    public override Cursor CreateCursor(Color color) => ToolCursors.Eraser();
}

public class TextTool : DrawingTool
{
    public override InkCanvasEditingMode EditingMode => InkCanvasEditingMode.None;
    public override Cursor CreateCursor(Color color) => ToolCursors.Text(color);
}

public abstract class ShapeTool : DrawingTool
{
    public override InkCanvasEditingMode EditingMode => InkCanvasEditingMode.None;

    public Stroke CreateStroke(Point start, Point end, DrawingAttributes attributes) =>
        new(new StylusPointCollection(Outline(start, end, attributes.Width)), attributes.Clone());

    protected abstract IEnumerable<Point> Outline(Point start, Point end, double thickness);
}

public class LineTool : ShapeTool
{
    protected override IEnumerable<Point> Outline(Point start, Point end, double thickness) => [start, end];
}

public class RectangleTool : ShapeTool
{
    protected override IEnumerable<Point> Outline(Point start, Point end, double thickness) =>
        [start, new(end.X, start.Y), end, new(start.X, end.Y), start];
}

public class ArrowTool : ShapeTool
{
    private const double HeadAngle = 28;

    protected override IEnumerable<Point> Outline(Point start, Point end, double thickness)
    {
        var shaft = start - end;
        var headLength = Math.Min(12 + thickness * 3, shaft.Length);
        shaft.Normalize();
        return [start, end, end + Rotate(shaft, HeadAngle) * headLength, end, end + Rotate(shaft, -HeadAngle) * headLength];
    }

    private static Vector Rotate(Vector vector, double degrees)
    {
        var rotation = Matrix.Identity;
        rotation.Rotate(degrees);
        return rotation.Transform(vector);
    }
}
