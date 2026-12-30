using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace MyScreenWriter;

public static class ToolCursors
{
    private const int Size = 32;
    private static readonly Brush Dark = new SolidColorBrush(Color.FromRgb(0x20, 0x24, 0x30));
    private static readonly Brush Wood = new SolidColorBrush(Color.FromRgb(0xF6, 0xE3, 0xC3));
    private static readonly Brush Rubber = new SolidColorBrush(Color.FromRgb(0xFF, 0x9E, 0xB5));

    public static Cursor Pencil(Color color) => Create(new Point(4, 27),
        ("M4,27 L7,18 L13,24 Z", Wood),
        ("M7,18 L21,4 L27,10 L13,24 Z", new SolidColorBrush(color)));

    public static Cursor Marker(Color color) => Create(new Point(5, 27),
        ("M3,28 L6,20 L12,26 L9,28 Z", new SolidColorBrush(color)),
        ("M5,18 L18,4 L28,14 L14,27 Z", new SolidColorBrush(color)));

    public static Cursor Eraser() => Create(new Point(8, 24),
        ("M3,19 L9,13 L19,23 L13,29 Z", Rubber),
        ("M9,13 L18,4 L28,14 L19,23 Z", Brushes.White));

    public static Cursor Text(Color color) => Create(new Point(16, 16),
        ("M10,4 L22,4 L22,7 L17.5,7 L17.5,25 L22,25 L22,28 L10,28 L10,25 L14.5,25 L14.5,7 L10,7 Z", new SolidColorBrush(color)));

    // A white halo around a dark outline keeps the cursor visible on every background.
    private static Cursor Create(Point hotspot, params (string Outline, Brush Fill)[] parts)
    {
        var halo = new Pen(Brushes.White, 4) { LineJoin = PenLineJoin.Round };
        var edge = new Pen(Dark, 1.4) { LineJoin = PenLineJoin.Round };

        var visual = new DrawingVisual();
        using (var context = visual.RenderOpen())
        {
            foreach (var part in parts) context.DrawGeometry(null, halo, Geometry.Parse(part.Outline));
            foreach (var part in parts) context.DrawGeometry(part.Fill, edge, Geometry.Parse(part.Outline));
        }

        var image = new RenderTargetBitmap(Size, Size, 96, 96, PixelFormats.Pbgra32);
        image.Render(visual);
        return new Cursor(ToCursorFile(new FormatConvertedBitmap(image, PixelFormats.Bgra32, null, 0), hotspot));
    }

    private static MemoryStream ToCursorFile(BitmapSource image, Point hotspot)
    {
        const int stride = Size * 4;
        const int maskLength = Size * Size / 8;
        const int bitmapHeaderLength = 40;
        const int fileHeaderLength = 22;

        var pixels = new byte[stride * Size];
        image.CopyPixels(pixels, stride, 0);

        var stream = new MemoryStream();
        var writer = new BinaryWriter(stream);

        writer.Write((short)0);
        writer.Write((short)2);
        writer.Write((short)1);
        writer.Write((byte)Size);
        writer.Write((byte)Size);
        writer.Write((short)0);
        writer.Write((short)hotspot.X);
        writer.Write((short)hotspot.Y);
        writer.Write(bitmapHeaderLength + pixels.Length + maskLength);
        writer.Write(fileHeaderLength);

        writer.Write(bitmapHeaderLength);
        writer.Write(Size);
        writer.Write(Size * 2);
        writer.Write((short)1);
        writer.Write((short)32);
        writer.Write(new byte[24]);

        for (var row = Size - 1; row >= 0; row--) writer.Write(pixels, row * stride, stride);
        writer.Write(new byte[maskLength]);

        stream.Position = 0;
        return stream;
    }
}
