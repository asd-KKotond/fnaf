using System;
using System.Runtime.InteropServices;

static class Fullscreen
{
    const int StdOutputHandle = -11;
    const uint FullscreenMode = 1;
    const uint WindowedMode = 2;

    const byte KeyF11 = 0x7A;
    const uint KeyUpFlag = 0x0002;

    [StructLayout(LayoutKind.Sequential)]
    struct Coord
    {
        public short X;
        public short Y;
    }

    [DllImport("kernel32.dll")]
    static extern IntPtr GetStdHandle(int handle);

    [DllImport("kernel32.dll")]
    static extern bool SetConsoleDisplayMode(IntPtr handle, uint mode, out Coord newSize);

    [DllImport("user32.dll")]
    static extern void keybd_event(byte key, byte scan, uint flags, UIntPtr extra);

    static bool isFullscreen;

    public static void Toggle()
    {
        if (!OperatingSystem.IsWindows()) return;

        bool wantFullscreen = !isFullscreen;

        if (!SetConsoleMode(wantFullscreen))
        {
            PressAndRelease(KeyF11);
        }

        isFullscreen = wantFullscreen;
    }

    static bool SetConsoleMode(bool fullscreen)
    {
        try
        {
            IntPtr handle = GetStdHandle(StdOutputHandle);
            Coord size;
            uint mode = fullscreen ? FullscreenMode : WindowedMode;
            return SetConsoleDisplayMode(handle, mode, out size);
        }
        catch
        {
            return false;
        }
    }

    static void PressAndRelease(byte key)
    {
        keybd_event(key, 0, 0, UIntPtr.Zero);
        keybd_event(key, 0, KeyUpFlag, UIntPtr.Zero);
    }
}