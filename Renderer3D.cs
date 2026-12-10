using System;
using System.Collections.Generic;
using System.Text;

// Raycasting renderer for the monitor room. Walls are drawn as shaded bricks.
class Renderer3D
{


    public static int Width { get; private set; } = 78;
    public static int Height { get; private set; } = 20;

    // Sizes the view to whatever the console window is.
    public static void UseConsoleSize()
    {
        Width = Math.Max(60, Console.WindowWidth - 1);
        Height = Math.Max(20, Console.WindowHeight - 8);
    }

    const double Fov = Math.PI / 3;   // 60 degree field of view
    const double MaxDist = 30;

    const int Courses = 8;            // brick rows per wall height
    const int BricksPerUnit = 2;      // bricks per grid tile along a wall

    // Brick shades from brightest (near) to faintest (far)
    const string BrickShades = "█▓▒░";
    const char Mortar = ':';

    readonly World world;
    readonly char[,] screen = new char[Height, Width];
    readonly double[] depth = new double[Width];

    public Renderer3D(World world) => this.world = world;

    public void Draw(Camera cam, IEnumerable<Animatronic> sprites)
    {
        for (int col = 0; col < Width; col++)
        {
            double rayAngle = cam.Angle - Fov / 2 + Fov * col / Width;
            var hit = Cast(cam, rayAngle);
            depth[col] = hit.dist;

            int wallH = (int)Math.Min(Height * 4, Height / hit.dist);
            int top = (Height - wallH) / 2;
            int bottom = top + wallH;

            for (int row = 0; row < Height; row++)
            {
                if (row < top) { screen[row, col] = ' '; continue; }
                if (row >= bottom) { screen[row, col] = '.'; continue; }

                double v = (row - top) / (double)wallH;   // 0 = top of wall, 1 = bottom
                screen[row, col] = WallChar(hit.dist, hit.ySide, hit.tile, hit.u, v);
            }
        }
        DrawSprites(cam, sprites);
        DrawMinimap(cam, sprites);
        DrawSprites(cam, sprites);
    }

    public void Present()
    {
        var sb = new StringBuilder(Width * Height + Height);
        for (int r = 0; r < Height; r++)
        {
            for (int c = 0; c < Width; c++) sb.Append(screen[r, c]);
            sb.Append('\n');
        }
        Console.SetCursorPosition(0, 0);
        Console.Write(sb.ToString());
    }

    // DDA: step through grid cells until we hit a solid tile.
    // Also returns u, the position along the wall face (0 to 1), used for the brick pattern.
    (double dist, bool ySide, char tile, double u) Cast(Camera cam, double angle)
    {
        double rx = Math.Cos(angle), ry = Math.Sin(angle);
        int mx = (int)cam.X, my = (int)cam.Y;

        double dX = Math.Abs(rx) < 1e-9 ? 1e9 : Math.Abs(1 / rx);
        double dY = Math.Abs(ry) < 1e-9 ? 1e9 : Math.Abs(1 / ry);

        int sx, sy;
        double sdX, sdY;
        if (rx < 0) { sx = -1; sdX = (cam.X - mx) * dX; }
        else { sx = 1; sdX = (mx + 1 - cam.X) * dX; }
        if (ry < 0) { sy = -1; sdY = (cam.Y - my) * dY; }
        else { sy = 1; sdY = (my + 1 - cam.Y) * dY; }

        bool ySide = false;
        for (int i = 0; i < 200; i++)
        {
            if (sdX < sdY) { sdX += dX; mx += sx; ySide = false; }
            else { sdY += dY; my += sy; ySide = true; }

            if (world.Blocks(mx, my))
            {
                double d = ySide ? sdY - dY : sdX - dX;
                double perp = d * Math.Cos(angle - cam.Angle);   // remove fisheye

                // Exact hit point along the ray, then the fractional position on that tile face
                double hitCoord = ySide ? cam.X + d * rx : cam.Y + d * ry;
                double u = hitCoord - Math.Floor(hitCoord);

                return (Math.Max(perp, 0.05), ySide, world.Tile(mx, my), u);
            }
        }
        return (MaxDist, false, '#', 0);
    }

    static char WallChar(double dist, bool ySide, char tile, double u, double v)
    {
        if (tile == 'L' || tile == 'R')
            return DoorChar(dist, u, v);

        return BrickChar(dist, ySide, u, v);
    }

    // A closed door: a framed panel that fills the doorway, shaded by distance.
    static char DoorChar(double dist, double u, double v)
    {
        if (v < 0.06 || v > 0.94) return '=';          // top and bottom frame
        if (u < 0.08 || u > 0.92) return '|';          // side frame
        if (dist < 4) return '█';
        if (dist < 8) return '▓';
        return '▒';
    }

    static char BrickChar(double dist, bool ySide, double u, double v)
    {
        // Lay out brick courses, offsetting every other row by half a brick
        double vc = v * Courses;
        int course = (int)vc;
        double fy = vc - course;

        double uo = u * BricksPerUnit + (course % 2) * 0.5;
        int bc = (int)Math.Floor(uo);
        double fx = uo - bc;

        // Mortar lines between bricks
        if (fy < 0.15 || fx < 0.08) return Mortar;

        // Vary the shade of each brick using a simple hash of its position
        int tone = Math.Abs((course * 73) ^ (bc * 151)) % 3;   // 0, 1, or 2

        // Distance band: 0 = near (brightest), 3 = far (faintest)
        int band = dist < 4 ? 0 : dist < 8 ? 1 : dist < 14 ? 2 : 3;
        int idx = band + tone - 1;
        if (ySide) idx++;                   // faces turned north/south are darker
        idx = Math.Max(0, Math.Min(BrickShades.Length - 1, idx));

        return BrickShades[idx];
    }
    // Top-left minimap: the room layout, doors, the player, and any animatronic in a doorway.
    // Top-left minimap: the room, the hallways beside each door, doors, animatronics, and the player.
    void DrawMinimap(Camera cam, IEnumerable<Animatronic> sprites)
    {
        int w = world.Width + 2, h = world.Height + 2;

        for (int r = 0; r < h; r++)
        {
            for (int c = 0; c < w; c++)
            {
                bool edge = r == 0 || c == 0 || r == h - 1 || c == w - 1;
                screen[r, c] = edge ? '*' : MapChar(c - 1, r - 1);
            }
        }

        // Animatronics show in the hallway (Position 1) or the doorway (Position 2).
        // Those on stage (Position 0) are out of sight.
        foreach (var s in sprites)
        {
            if (s.Position == 0) continue;
            screen[(int)s.Y + 1, (int)s.X + 1] = s.Symbol;
        }

        // Player: an arrow showing the way you're facing
        double cos = Math.Cos(cam.Angle), sin = Math.Sin(cam.Angle);
        char arrow = Math.Abs(cos) > Math.Abs(sin)
            ? (cos > 0 ? '>' : '<')
            : (sin > 0 ? 'v' : '^');
        screen[(int)cam.Y + 1, (int)cam.X + 1] = arrow;
    }

    char MapChar(int x, int y)
    {
        // Hallway strips beside each door (row 4 is the door row in World's map)
        if (y == 4 && ((x >= 3 && x <= 5) || (x >= 15 && x <= 17)))
            return ':';

        char t = world.Tile(x, y);
        if (t == 'L' || t == 'R')
            return world.Blocks(x, y) ? '+' : '/';   // closed door / open door
        if (t == '#') return '#';
        return '.';
    }
    void DrawSprites(Camera cam, IEnumerable<Animatronic> sprites)
    {
        foreach (var s in sprites)
        {
            if (!s.Visible) continue;

            double dx = s.X - cam.X, dy = s.Y - cam.Y;
            double diff = Camera.Normalize(Math.Atan2(dy, dx) - cam.Angle);
            if (Math.Abs(diff) > Fov / 2) continue;

            double dist = Math.Sqrt(dx * dx + dy * dy) * Math.Cos(diff);
            if (dist < 0.2) continue;

            int cx = (int)((diff / Fov + 0.5) * Width);
            int size = Math.Min(Height, (int)(Height / dist));
            int half = Math.Max(1, size / 4);
            int top = (Height - size) / 2;

            for (int c = cx - half; c <= cx + half; c++)
            {
                if (c < 0 || c >= Width || dist >= depth[c]) continue;
                for (int r = top; r < top + size; r++)
                    if (r >= 0 && r < Height) screen[r, c] = s.Symbol;
            }

            int labelRow = top - 1;
            if (labelRow >= 0)
            {
                for (int i = 0; i < s.Name.Length; i++)
                {
                    int c = cx - s.Name.Length / 2 + i;
                    if (c >= 0 && c < Width && dist < depth[c])
                        screen[labelRow, c] = s.Name[i];
                }
            }
        }
    }
}