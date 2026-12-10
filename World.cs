// The monitor room, and nothing else.
// '#' = wall, '.' = floor, 'L' / 'R' = doors (solid only when closed).
class World
{
    static readonly string[] Map =
    {
        "#####################",
        "#######.......#######",
        "#######.......#######",
        "#######.......#######",
        "######L.......R######",
        "#######.......#######",
        "#######.......#######",
        "#######.......#######",
        "#####################",
    };

    readonly Hallway left, right;

    public World(Hallway left, Hallway right)
    {
        this.left = left;
        this.right = right;
    }

    public int Width => Map[0].Length;
    public int Height => Map.Length;

    public char Tile(int x, int y) =>
        x < 0 || y < 0 || y >= Map.Length || x >= Map[0].Length ? '#' : Map[y][x];

    public bool Blocks(int x, int y)
    {
        char c = Tile(x, y);
        if (c == '#') return true;
        if (c == 'L') return left.DoorClosed;
        if (c == 'R') return right.DoorClosed;
        return false;
    }
}