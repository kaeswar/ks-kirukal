using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using QRCoder;

namespace MyScreenWriter;

public partial class DonateWindow : Window
{
    private const string PayeeUpiId = "kaeswar@okicici";
    private const string Payee = "Venkateswaran Ponnusamy";
    private const int PixelsPerModule = 10;

    private readonly ScreenBounds monitor;

    public DonateWindow(ScreenBounds monitor)
    {
        InitializeComponent();
        this.monitor = monitor;
        UpiId.Text = PayeeUpiId;
        PayeeName.Text = Payee;
        QrCode.Source = CreateQrCode($"upi://pay?pa={PayeeUpiId}&pn={Uri.EscapeDataString(Payee)}&cu=INR");
        Loaded += (_, _) => MoveToCenter();
    }

    private static BitmapSource CreateQrCode(string content)
    {
        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(content, QRCodeGenerator.ECCLevel.M);
        using var code = new PngByteQRCode(data);
        return BitmapFrame.Create(new MemoryStream(code.GetGraphic(PixelsPerModule)), BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
    }

    private void MoveToCenter()
    {
        var scale = VisualTreeHelper.GetDpi(this).DpiScaleX;
        NativeWindow.MoveTo(this,
            monitor.Left + (monitor.Width - (int)(ActualWidth * scale)) / 2,
            monitor.Top + (monitor.Height - (int)(ActualHeight * scale)) / 2);
    }

    private void CopyUpiId(object sender, RoutedEventArgs e)
    {
        try
        {
            Clipboard.SetText(PayeeUpiId);
            CopyButton.Content = "Copied";
        }
        catch (ExternalException)
        {
            // Another program is holding the clipboard.
            CopyButton.Content = "Try again";
        }
    }
}
