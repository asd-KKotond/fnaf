class World
{
    static readonly string[] Map =
    {
        "#####################",
        "#######.......#######",
        "#######.......#######",
        "......#.......#......",
        "......L.......R......",
        "......#.......#......",
        "#######.......#######",
        "#######.......#######",
        "#####################",
    };

    readonly IDoor left;
    readonly IDoor right;

    public World(IDoor left, IDoor right)
    {
        this.left = left;
        this.right = right;
    }

    public int Width => Map[0].Length;
    public int Height => Map.Length;

    public char Tile(int x, int y)
    {
        if (x < 0 || y < 0 || y >= Map.Length || x >= Map[0].Length) return '#';
        return Map[y][x];
    }

    public bool Blocks(int x, int y)
    {
        char c = Tile(x, y);
        if (c == '#') return true;
        if (c == 'L') return left.IsClosed;
        if (c == 'R') return right.IsClosed;
        return false;
    }
}