using System;

class Hallway : IDoor
{
    public string Name { get; }
    public bool IsLeft { get; }
    public bool IsClosed { get; private set; }

    public Hallway(string name, bool isLeft)
    {
        Name = name;
        IsLeft = isLeft;
    }

    public double Direction => IsLeft ? Math.PI : 0;
    public string Status => IsClosed ? "CLOSED" : "open";
    public double PowerCost => IsClosed ? 0.8 : 0;

    public void Toggle()
    {
        IsClosed = !IsClosed;
    }

    public void Open()
    {
        IsClosed = false;
    }
}