using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace MyScreenWriter;

public class HotkeyService
{
    private const int HotkeyMessage = 0x0312;
    private const uint ControlAltNoRepeat = 0x0002 | 0x0001 | 0x4000;

    private readonly IntPtr handle;
    private readonly Dictionary<int, Action> actions = new();

    public HotkeyService(Window window)
    {
        handle = NativeWindow.Handle(window);
        HwndSource.FromHwnd(handle).AddHook(OnMessage);
    }

    public bool Register(Key key, Action action)
    {
        var id = actions.Count + 1;
        actions[id] = action;
        return RegisterHotKey(handle, id, ControlAltNoRepeat, (uint)KeyInterop.VirtualKeyFromKey(key));
    }

    private IntPtr OnMessage(IntPtr window, int message, IntPtr id, IntPtr details, ref bool handled)
    {
        if (message == HotkeyMessage && actions.TryGetValue((int)id, out var action))
        {
            action();
            handled = true;
        }
        return IntPtr.Zero;
    }

    [DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr window, int id, uint modifiers, uint key);
}
