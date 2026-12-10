using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

static class JumpscareScreen
{
    const int ScaleX = 3;
    const int ScaleY = 2;

    public static void Play(Animatronic killer)
    {
        string[] face = Enlarge(killer.Art);

        for (int frame = 0; frame < 6; frame++)
        {
            bool flash = frame % 2 == 0;
            Console.BackgroundColor = flash ? ConsoleColor.White : ConsoleColor.Black;
            Console.ForegroundColor = flash ? ConsoleColor.Black : ConsoleColor.Red;
            Console.Clear();
            Draw(face, flash ? 4 : -4);
            Thread.Sleep(frame < 3 ? 70 : 120);
        }

        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Clear();
        int top = Draw(face, 0);
        WriteCentered(killer.Name + " got you!", top + face.Length + 1);
        Console.ForegroundColor = ConsoleColor.DarkRed;
        WriteCentered("GAME OVER", top + face.Length + 3);
    }

    static string[] Enlarge(string[] art)
    {
        int cols = 0;
        foreach (string line in art) cols = Math.Max(cols, line.Length);

        List<string> result = new List<string>();
        foreach (string line in art)
        {
            StringBuilder wide = new StringBuilder();
            for (int c = 0; c < cols; c++)
            {
                char ch = c < line.Length ? line[c] : ' ';
                wide.Append(ch, ScaleX);
            }
            for (int i = 0; i < ScaleY; i++) result.Add(wide.ToString());
        }
        return result.ToArray();
    }

    static int Draw(string[] lines, int shift)
    {
        int width = Console.WindowWidth;
        int height = Console.WindowHeight;
        int top = Math.Max(0, (height - lines.Length) / 2 - 2);
        int left = Math.Max(0, (width - lines[0].Length) / 2 + shift);

        for (int i = 0; i < lines.Length; i++)
        {
            if (top + i >= height) break;
            Console.SetCursorPosition(Math.Min(left, width - 1), top + i);
            Console.Write(lines[i]);
        }
        return top;
    }

    static void WriteCentered(string text, int row)
    {
        int left = Math.Max(0, (Console.WindowWidth - text.Length) / 2);
        if (row >= Console.WindowHeight) return;
        Console.SetCursorPosition(left, row);
        Console.Write(text);
    }
}