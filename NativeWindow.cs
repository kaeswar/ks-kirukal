using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace MyScreenWriter;

[StructLayout(LayoutKind.Sequential)]
public struct ScreenBounds
{
    public int Left, Top, Right, Bottom;
    public readonly int Width => Right - Left;
    public readonly int Height => Bottom - Top;
}

public static class NativeWindow
{
    private const int ExtendedStyle = -20;
    private const long ClickThroughStyle = 0x20;
    private const uint KeepSize = 0x0001;
    private const uint DoNotActivate = 0x0010;
    private static readonly IntPtr AlwaysOnTop = new(-1);

    public static IntPtr Handle(Window window) => new WindowInteropHelper(window).Handle;

    public static void SetClickThrough(Window window, bool enabled)
    {
        var handle = Handle(window);
        var style = (long)GetWindowLongPtr(handle, ExtendedStyle);
        style = enabled ? style | ClickThroughStyle : style & ~ClickThroughStyle;
        SetWindowLongPtr(handle, ExtendedStyle, (IntPtr)style);
    }

    public static void Cover(Window window, ScreenBounds area) =>
        Place(window, area.Left, area.Top, area.Width, area.Height, DoNotActivate);

    public static void MoveTo(Window window, int left, int top) =>
        Place(window, left, top, 0, 0, DoNotActivate | KeepSize);

    // Crossing to a monitor with different scaling makes WPF resize the window, so the second call restores the bounds.
    private static void Place(Window window, int left, int top, int width, int height, uint flags)
    {
        SetWindowPos(Handle(window), AlwaysOnTop, left, top, width, height, flags);
        SetWindowPos(Handle(window), AlwaysOnTop, left, top, width, height, flags);
    }

    // The primary monitor always starts at 0,0 and comes first.
    public static List<ScreenBounds> Monitors()
    {
        var monitors = new List<ScreenBounds>();
        EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (IntPtr _, IntPtr _, ref ScreenBounds bounds, IntPtr _) =>
        {
            var isPrimary = bounds.Left == 0 && bounds.Top == 0;
            monitors.Insert(isPrimary ? 0 : monitors.Count, bounds);
            return true;
        }, IntPtr.Zero);
        return monitors;
    }

    private delegate bool MonitorCallback(IntPtr monitor, IntPtr context, ref ScreenBounds bounds, IntPtr data);

    [DllImport("user32.dll")]
    private static extern bool EnumDisplayMonitors(IntPtr context, IntPtr clip, MonitorCallback callback, IntPtr data);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtr(IntPtr window, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern IntPtr SetWindowLongPtr(IntPtr window, int index, IntPtr value);

    [DllImport("user32.dll")]
    private static extern bool SetWindowPos(IntPtr window, IntPtr after, int x, int y, int width, int height, uint flags);
}
