using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;

// Switches the console to fullscreen automatically when the game starts.
static class Fullscreen
{
    const byte VK_MENU = 0x12;      // Alt
    const byte VK_RETURN = 0x0D;    // Enter
    const byte VK_F11 = 0x7A;       // F11
    const uint KEYEVENTF_KEYUP = 0x0002;

    [DllImport("user32.dll")] static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

    public static void Enable()
    {
        if (OperatingSystem.IsWindows()) EnableWindows();
        else if (OperatingSystem.IsMacOS()) EnableMac();
        else EnableLinux();

        ResizeBuffer();
    }

    // Windows: Windows Terminal uses F11 for fullscreen; the classic console uses Alt+Enter.
    static void EnableWindows()
    {
        try
        {
            Thread.Sleep(200);
            if (Environment.GetEnvironmentVariable("WT_SESSION") != null)
            {
                Tap(VK_F11);
            }
            else
            {
                KeyDown(VK_MENU);
                Tap(VK_RETURN);
                KeyUp(VK_MENU);
            }
            Thread.Sleep(800);   // give the window time to finish resizing
        }
        catch { }
    }

    // macOS: sends Command+Control+F to Terminal (needs Accessibility permission the first time).
    static void EnableMac()
    {
        try
        {
            RunProcess("/usr/bin/osascript",
                "-e 'tell application \"System Events\" to keystroke \"f\" using {command down, control down}'");
            Thread.Sleep(1500);
        }
        catch { }
    }

    // Linux: uses xdotool if it's installed (F11 is the usual fullscreen key).
    static void EnableLinux()
    {
        try
        {
            RunProcess("xdotool", "key F11");
            Thread.Sleep(800);
        }
        catch { }
    }

    // Grows the buffer and window to the largest size the screen now allows.
    static void ResizeBuffer()
    {
        try
        {
            int w = Math.Min(Console.LargestWindowWidth, 240);
            int h = Math.Min(Console.LargestWindowHeight, 80);
            Console.SetBufferSize(w, h);
            Console.SetWindowSize(w, h);
        }
        catch { }
    }

    static void Tap(byte key)
    {
        KeyDown(key);
        keybd_event(key, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);
    }

    static void KeyDown(byte key) => keybd_event(key, 0, 0, UIntPtr.Zero);
    static void KeyUp(byte key) => keybd_event(key, 0, KEYEVENTF_KEYUP, UIntPtr.Zero);

    static void RunProcess(string file, string args)
    {
        using var p = Process.Start(new ProcessStartInfo(file, args)
        {
            UseShellExecute = false,
            CreateNoWindow = true
        });
        p?.WaitForExit(3000);
    }
}