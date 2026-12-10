using System;

abstract class Animatronic
{
    const double RowY = 4.5;
    const double LeftHallX = 3.5, LeftDoorX = 6.5;
    const double RightHallX = 17.5, RightDoorX = 14.5;

    public string Name { get; }
    public Hallway Hall { get; }
    public int Position { get; protected set; }      // 0 = stage, 1 = hall, 2 = at door

    public abstract char Symbol { get; }             // how they look in the 3D view
    public bool Visible => Position > 0;

    public double X => Hall.IsLeft
        ? (Position >= 2 ? LeftDoorX : LeftHallX)
        : (Position >= 2 ? RightDoorX : RightHallX);
    public double Y => RowY;

    protected Animatronic(string name, Hallway hall)
    {
        Name = name;
        Hall = hall;
    }

    protected abstract double StepChance(Game g);

    public virtual void Update(Game g)
    {
        if (g.FlashedHall == Hall && Position > 0)
        {
            Position = 0;
            g.Say($"The light hits {Name} and it backs off into the dark!");
            return;
        }

        if (Position == 2)
        {
            AtDoor(g);
            return;
        }

        if (g.Rng.NextDouble() < StepChance(g))
            Advance(g);
    }

    protected virtual void Advance(Game g)
    {
        Position++;
        if (Position == 1)
            g.Say($"You hear footsteps in the {Hall.Name.ToLower()}.");
        else if (Position == 2)
            ReachDoor(g);
    }

    protected virtual void ReachDoor(Game g)
    {
        if (!Hall.DoorClosed)
            g.Jumpscare(this);
        else
            g.Say($"{Name} is knocking at the {Hall.Name.ToLower()} door!");
    }

    protected virtual void AtDoor(Game g)
    {
        if (!Hall.DoorClosed)
        {
            g.Jumpscare(this);
            return;
        }

        if (g.Rng.NextDouble() < 0.3)
        {
            Position = 1;
            g.Say($"{Name} gives up at the door and drifts back.");
        }
    }
}

class Bonnie : Animatronic
{
    public Bonnie(Hallway hall) : base("Bonnie", hall) { }

    public override char Symbol => '&';
    protected override double StepChance(Game g) => 0.25 * g.Aggression + 0.01 * g.Hour;
}

class Freddy : Animatronic
{
    public Freddy(Hallway hall) : base("Freddy", hall) { }

    public override char Symbol => '@';
    protected override double StepChance(Game g) => 0.15 * g.Aggression + 0.01 * g.Hour;

    // Freddy is more persistent: he rarely gives up at a closed door.
    protected override void AtDoor(Game g)
    {
        if (!Hall.DoorClosed)
        {
            g.Jumpscare(this);
            return;
        }

        if (g.Rng.NextDouble() < 0.1)
        {
            Position = 1;
            g.Say("Freddy's knocking stops. He drifts back into the dark.");
        }
    }
}

class Foxy : Animatronic
{
    public Foxy(Hallway hall) : base("Foxy", hall) { }

    public override char Symbol => 'X';
    protected override double StepChance(Game g) => 0.2 * g.Aggression + 0.01 * g.Hour;

    // Foxy occasionally sprints from the hall straight to the door.
    protected override void Advance(Game g)
    {
        if (Position == 1 && g.Rng.NextDouble() < 0.15)
        {
            g.Say("Foxy sprints down the hall!");
            Position = 2;
            ReachDoor(g);
            return;
        }
        base.Advance(g);
    }
}