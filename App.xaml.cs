using System.Collections.Generic;
using System.Threading;
using System.Windows;
using System.Windows.Input;

namespace MyScreenWriter;

public partial class App : Application
{
    private const string AppName = "K's Kirukal";

    private Mutex? singleInstance;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        singleInstance = new Mutex(true, "KsKirukal.SingleInstance", out var isFirst);
        if (!isFirst)
        {
            MessageBox.Show("K's Kirukal is already running.\nIf it is hidden, press Ctrl+Alt+H.", AppName);
            Shutdown();
            return;
        }

        var overlay = new OverlayWindow();
        overlay.Show();
        var toolbar = new ToolbarWindow(overlay) { Owner = overlay };
        MainWindow = toolbar;
        toolbar.Show();

        RegisterHotkeys(overlay, toolbar);
    }

    private static void RegisterHotkeys(OverlayWindow overlay, ToolbarWindow toolbar)
    {
        var hotkeys = new HotkeyService(overlay);
        var unavailable = new List<string>();

        if (!hotkeys.Register(Key.D, () => toolbar.ToggleDrawing())) unavailable.Add("Ctrl+Alt+D (draw)");
        if (!hotkeys.Register(Key.C, overlay.ClearAll)) unavailable.Add("Ctrl+Alt+C (clear)");
        if (!hotkeys.Register(Key.H, toolbar.ToggleHidden))
        {
            unavailable.Add("Ctrl+Alt+H (hide)");
            toolbar.DisableHiding();
        }

        if (unavailable.Count > 0)
            MessageBox.Show("Another program already uses:\n" + string.Join("\n", unavailable), AppName);
    }
}
