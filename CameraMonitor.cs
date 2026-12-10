// Security camera monitor: one feed at a time, plus a status panel for every animatronic.
class CameraMonitor
{
    static readonly string[] CameraNames = { "CAM 1 - LEFT HALL", "CAM 2 - RIGHT HALL", "CAM 3 - STAGE" };
    const string Noise = ".:' `";

    public int Selected { get; private set; }

    public void Select(int index) => Selected = index;

    public string[] Build(Game g)
    {
        int w = Renderer3D.Width, h = Renderer3D.Height;
        var grid = new char[h, w];
        for (int r = 0; r < h; r++)
            for (int c = 0; c < w; c++)
                grid[r, c] = ' ';

        string title = CameraNames[Selected];
        Put(grid, 0, 2, "SECURITY CAMERAS");
        Put(grid, 0, w - title.Length - 2, title);
        for (int c = 0; c < w; c++) grid[1, c] = '=';

        int feedTop = 2, feedBottom = h - 9;
        Box(grid, feedTop, 2, feedBottom, w - 3);
        DrawFeed(grid, g, feedTop + 1, feedBottom - 1, 3, w - 4);

        int row = feedBottom + 2;
        Put(grid, row++, 2, "ANIMATRONIC STATUS");
        foreach (var a in g.Animatronics)
            Put(grid, row++, 4, $"{a.Name,-8} {StatusText(a)}");
        row++;
        Put(grid, row, 2, $"Left door: {g.Left.Status}    Right door: {g.Right.Status}");

        var lines = new string[h];
        for (int r = 0; r < h; r++)
        {
            var chars = new char[w];
            for (int c = 0; c < w; c++) chars[c] = grid[r, c];
            lines[r] = new string(chars);
        }
        return lines;
    }

    void DrawFeed(char[,] grid, Game g, int top, int bottom, int left, int right)
    {
        int inner = right - left - 1;

        // CAM 3: the stage. Shows who is back on stage and who has left it.
        if (Selected == 2)
        {
            Put(grid, top, left + 2, "STAGE: who is still out on the floor?");
            for (int i = 0; i < g.Animatronics.Count; i++)
            {
                var a = g.Animatronics[i];
                string state = a.Position == 0 ? "back on stage (safe)" : "LEFT THE STAGE";
                Put(grid, top + 2 + i * 2, left + 3, $"{a.Name}: {state}");
            }
            return;
        }

        // CAM 1 and CAM 2: a hallway with a door at the far end
        Hallway hall = Selected == 0 ? g.Left : g.Right;
        int mid = (top + bottom) / 2;

        Put(grid, top, left + 2, $"{hall.Name.ToUpper()}   door {hall.Status}");
        for (int c = left + 1; c < right; c++) grid[mid, c] = '.';
        Put(grid, mid, right - 8, hall.DoorClosed ? "[CLOSED]" : "[ OPEN ]");

        bool anyone = false;
        foreach (var a in g.Animatronics)
        {
            if (a.Hall != hall || a.Position == 0) continue;
            anyone = true;
            int col = a.Position == 2 ? right - 18 : left + inner / 3;
            Put(grid, mid - 1, col, a.Name);
            Put(grid, mid, col, $"{a.Symbol}");
        }

        if (!anyone) Put(grid, mid + 2, left + 2, "No movement in this hall.");

        // Static on the feed, drawn with the game's random generator
        for (int c = left + 1; c < right; c++)
            if (g.Rng.Next(10) == 0) grid[bottom - 1, c] = Noise[g.Rng.Next(Noise.Length)];
    }

    static string StatusText(Animatronic a)
    {
        string side = a.Hall.IsLeft ? "LEFT" : "RIGHT";
        if (a.Position == 0) return "on stage (out of sight)";
        if (a.Position == 1) return $"in the {a.Hall.Name.ToUpper()}, coming closer";
        return a.Hall.DoorClosed ? $"AT THE {side} DOOR, knocking" : $"AT THE {side} DOOR (open!)";
    }

    static void Put(char[,] grid, int row, int col, string text)
    {
        if (row < 0 || row >= grid.GetLength(0)) return;
        for (int i = 0; i < text.Length; i++)
        {
            int c = col + i;
            if (c >= 0 && c < grid.GetLength(1)) grid[row, c] = text[i];
        }
    }

    static void Box(char[,] grid, int top, int left, int bottom, int right)
    {
        for (int c = left; c <= right; c++)
        {
            grid[top, c] = '-';
            grid[bottom, c] = '-';
        }
        for (int r = top; r <= bottom; r++)
        {
            grid[r, left] = '|';
            grid[r, right] = '|';
        }
        grid[top, left] = grid[top, right] = grid[bottom, left] = grid[bottom, right] = '+';
    }
}