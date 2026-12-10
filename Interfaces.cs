interface IDoor
{
    string Name { get; }
    bool IsClosed { get; }
    void Toggle();
    void Open();
}

interface ISprite
{
    string Name { get; }
    char Symbol { get; }
    string[] Art { get; }
    double X { get; }
    double Y { get; }
    bool IsVisible { get; }
}
