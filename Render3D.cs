using System;
using System.Collections.Generic;
using System.Text;

class RayHit
{
    public double Distance;
    public bool HitHorizontalWall;
    public char Tile;
    public double Along;
}

class Renderer3D
{
    public static int Width { get; private set; } = 78;
    public static int Height { get; private set; } = 20;

    public static void UseConsoleSize()
    {
        Width = Math.Max(60, Console.WindowWidth - 1);
        Height = Math.Max(20, Console.WindowHeight - 8);
    }

    const double FieldOfView = Math.PI / 3;
    const double MaxDistance = 30;
    const double SpriteScale = 1.0;
    const int MinSpriteRows = 3;

    const int BrickRows = 8;
    const int BricksPerTile = 2;
    const string BrickShades = "█▓▒░";

    World world;
    char[,] screen;
    double[] depthOfColumn;

    public Renderer3D(World world)
    {
        this.world = world;
        screen = new char[Height, Width];
        depthOfColumn = new double[Width];
    }

    public void Draw(Camera cam, IEnumerable<ISprite> sprites, bool showMinimap)
    {
        for (int col = 0; col < Width; col++)
        {
            double rayAngle = cam.Angle - FieldOfView / 2 + FieldOfView * col / Width;
            RayHit hit = CastRay(cam, rayAngle);
            depthOfColumn[col] = hit.Distance;

            int wallHeight = (int)Math.Min(Height * 4, Height / hit.Distance);
            if (wallHeight < 2) wallHeight = 2;
            int top = (Height - wallHeight) / 2;
            int bottom = top + wallHeight;

            for (int row = 0; row < Height; row++)
            {
                if (row < top)
                {
                    screen[row, col] = ' ';
                }
                else if (row >= bottom)
                {
                    screen[row, col] = '.';
                }
                else
                {
                    double heightPosition = (row - top) / (double)wallHeight;
                    screen[row, col] = WallChar(hit, heightPosition);
                }
            }
        }

        foreach (ISprite sprite in sprites)
        {
            if (sprite.IsVisible)
            {
                DrawSprite(cam, sprite);
            }
        }

        if (showMinimap)
        {
            DrawMinimap(cam, sprites);
        }
    }

    public void Present()
    {
        StringBuilder text = new StringBuilder(Width * Height + Height);
        for (int row = 0; row < Height; row++)
        {
            for (int col = 0; col < Width; col++)
            {
                text.Append(screen[row, col]);
            }
            text.Append('\n');
        }
        Console.SetCursorPosition(0, 0);
        Console.Write(text.ToString());
    }

    RayHit CastRay(Camera cam, double angle)
    {
        double dirX = Math.Cos(angle);
        double dirY = Math.Sin(angle);

        int tileX = (int)cam.X;
        int tileY = (int)cam.Y;

        double stepLengthX = Math.Abs(dirX) < 1e-9 ? 1e9 : Math.Abs(1 / dirX);
        double stepLengthY = Math.Abs(dirY) < 1e-9 ? 1e9 : Math.Abs(1 / dirY);

        int stepX;
        int stepY;
        double sideDistX;
        double sideDistY;

        if (dirX < 0)
        {
            stepX = -1;
            sideDistX = (cam.X - tileX) * stepLengthX;
        }
        else
        {
            stepX = 1;
            sideDistX = (tileX + 1 - cam.X) * stepLengthX;
        }

        if (dirY < 0)
        {
            stepY = -1;
            sideDistY = (cam.Y - tileY) * stepLengthY;
        }
        else
        {
            stepY = 1;
            sideDistY = (tileY + 1 - cam.Y) * stepLengthY;
        }

        bool hitHorizontalWall = false;
        for (int i = 0; i < 200; i++)
        {
            if (sideDistX < sideDistY)
            {
                sideDistX += stepLengthX;
                tileX += stepX;
                hitHorizontalWall = false;
            }
            else
            {
                sideDistY += stepLengthY;
                tileY += stepY;
                hitHorizontalWall = true;
            }

            if (world.Blocks(tileX, tileY))
            {
                double distance;
                if (hitHorizontalWall)
                {
                    distance = sideDistY - stepLengthY;
                }
                else
                {
                    distance = sideDistX - stepLengthX;
                }

                double straightDistance = distance * Math.Cos(angle - cam.Angle);

                double hitPosition;
                if (hitHorizontalWall)
                {
                    hitPosition = cam.X + distance * dirX;
                }
                else
                {
                    hitPosition = cam.Y + distance * dirY;
                }

                RayHit hit = new RayHit();
                hit.Distance = Math.Max(straightDistance, 0.05);
                hit.HitHorizontalWall = hitHorizontalWall;
                hit.Tile = world.Tile(tileX, tileY);
                hit.Along = hitPosition - Math.Floor(hitPosition);
                return hit;
            }
        }

        RayHit farAway = new RayHit();
        farAway.Distance = MaxDistance;
        farAway.HitHorizontalWall = false;
        farAway.Tile = '#';
        farAway.Along = 0;
        return farAway;
    }

    static char WallChar(RayHit hit, double heightPosition)
    {
        if (hit.Tile == 'L' || hit.Tile == 'R')
        {
            return DoorChar(hit.Distance, hit.Along, heightPosition);
        }
        return BrickChar(hit.Distance, hit.HitHorizontalWall, hit.Along, heightPosition);
    }

    static char DoorChar(double distance, double along, double heightPosition)
    {
        if (heightPosition < 0.06 || heightPosition > 0.94) return '=';
        if (along < 0.08 || along > 0.92) return '|';
        if (distance < 4) return '█';
        if (distance < 8) return '▓';
        return '▒';
    }

    static char BrickChar(double distance, bool hitHorizontalWall, double along, double heightPosition)
    {
        double rowPosition = heightPosition * BrickRows;
        int row = (int)rowPosition;
        double brickPosition = along * BricksPerTile;
        if (row % 2 == 1)
        {
            brickPosition += 0.5;
        }
        int brick = (int)Math.Floor(brickPosition);

        int tone = (row + brick) % 3;

        int distanceBand = 3;
        if (distance < 4) distanceBand = 0;
        else if (distance < 8) distanceBand = 1;
        else if (distance < 14) distanceBand = 2;

        int shadeIndex = distanceBand + tone - 1;
        if (hitHorizontalWall)
        {
            shadeIndex++;
        }
        if (shadeIndex < 0) shadeIndex = 0;
        if (shadeIndex > BrickShades.Length - 1) shadeIndex = BrickShades.Length - 1;

        return BrickShades[shadeIndex];
    }

    void DrawSprite(Camera cam, ISprite sprite)
    {
        double dx = sprite.X - cam.X;
        double dy = sprite.Y - cam.Y;
        double angleOff = Camera.Normalize(Math.Atan2(dy, dx) - cam.Angle);
        if (Math.Abs(angleOff) > FieldOfView / 2) return;

        double distance = Math.Sqrt(dx * dx + dy * dy) * Math.Cos(angleOff);
        if (distance < 0.2) return;

        int centerCol = (int)((angleOff / FieldOfView + 0.5) * Width);
        int rows = Math.Min(Height, (int)(Height * SpriteScale / distance));
        int top = (Height - rows) / 2;

        if (rows < MinSpriteRows)
        {
            PlaceCell(centerCol, Height / 2, distance, sprite.Symbol);
        }
        else
        {
            DrawArt(sprite.Art, centerCol, top, rows, distance);
        }

        string label = sprite.Name;
        for (int i = 0; i < label.Length; i++)
        {
            PlaceCell(centerCol - label.Length / 2 + i, top - 1, distance, label[i]);
        }
    }

    void DrawArt(string[] art, int centerCol, int top, int rows, double distance)
    {
        int artCols = 0;
        foreach (string artLine in art)
        {
            if (artLine.Length > artCols) artCols = artLine.Length;
        }

        int cols = Math.Max(1, rows * artCols / art.Length);
        int left = centerCol - cols / 2;

        for (int r = 0; r < rows; r++)
        {
            string source = art[r * art.Length / rows];
            for (int c = 0; c < cols; c++)
            {
                int sourceCol = c * artCols / cols;
                if (sourceCol >= source.Length) continue;

                char ch = source[sourceCol];
                if (ch != ' ')
                {
                    PlaceCell(left + c, top + r, distance, ch);
                }
            }
        }
    }

    void PlaceCell(int col, int row, double distance, char ch)
    {
        if (row < 0 || row >= Height || col < 0 || col >= Width) return;
        if (distance >= depthOfColumn[col]) return;
        screen[row, col] = ch;
    }

    void DrawMinimap(Camera cam, IEnumerable<ISprite> sprites)
    {
        int mapWidth = world.Width + 2;
        int mapHeight = world.Height + 2;

        for (int r = 0; r < mapHeight; r++)
        {
            for (int c = 0; c < mapWidth; c++)
            {
                bool isEdge = r == 0 || c == 0 || r == mapHeight - 1 || c == mapWidth - 1;
                if (isEdge)
                {
                    screen[r, c] = '*';
                }
                else
                {
                    screen[r, c] = MapChar(c - 1, r - 1);
                }
            }
        }

        foreach (ISprite sprite in sprites)
        {
            if (sprite.IsVisible)
            {
                screen[(int)sprite.Y + 1, (int)sprite.X + 1] = sprite.Symbol;
            }
        }

        double cos = Math.Cos(cam.Angle);
        double sin = Math.Sin(cam.Angle);
        char arrow;
        if (Math.Abs(cos) > Math.Abs(sin))
        {
            if (cos > 0) arrow = '>';
            else arrow = '<';
        }
        else
        {
            if (sin > 0) arrow = 'v';
            else arrow = '^';
        }
        screen[(int)cam.Y + 1, (int)cam.X + 1] = arrow;
    }

    char MapChar(int x, int y)
    {
        char tile = world.Tile(x, y);
        if (tile == 'L' || tile == 'R')
        {
            if (world.Blocks(x, y)) return '+';
            return '/';
        }
        if (tile == '#') return '#';
        return '.';
    }
}