using System;

// One of the two side hallways and its door.
class Hallway
{
    public string Name { get; }
    public bool IsLeft { get; }
    public bool DoorClosed { get; private set; }

    public Hallway(string name, bool isLeft)
    {
        Name = name;
        IsLeft = isLeft;
    }

    // Compass angle of the hallway from the desk (West = PI, East = 0)
    public double Direction => IsLeft ? Math.PI : 0;
    public string Status => DoorClosed ? "CLOSED" : "open";
    public double PowerCost => DoorClosed ? 0.8 : 0;

    public void Toggle() => DoorClosed = !DoorClosed;
    public void ForceOpen() => DoorClosed = false;
}