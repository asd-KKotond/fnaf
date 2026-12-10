using System;

abstract class Animatronic : ISprite
{
    const double RowY = 4.5;
    const double LeftHallX = 3.5;
    const double LeftDoorX = 6.5;
    const double RightHallX = 17.5;
    const double RightDoorX = 14.5;

    public string Name { get; }
    public Hallway Hall { get; }
    public int Position { get; protected set; }

    public abstract char Symbol { get; }
    public abstract string[] Art { get; }

    public bool IsVisible => Position > 0;

    public double X
    {
        get
        {
            if (Hall.IsLeft)
            {
                return Position >= 2 ? LeftDoorX : LeftHallX;
            }
            return Position >= 2 ? RightDoorX : RightHallX;
        }
    }

    public double Y => RowY;

    protected virtual double GiveUpChance => 0.3;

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
            g.Say("The light hits " + Name + " and it backs off into the dark!");
            return;
        }

        if (Position == 2)
        {
            AtDoor(g);
            return;
        }

        if (g.Rng.NextDouble() < StepChance(g))
        {
            Advance(g);
        }
    }

    protected virtual void Advance(Game g)
    {
        Position++;
        if (Position == 1)
        {
            g.Say("You hear footsteps in the " + Hall.Name.ToLower() + ".");
        }
        else if (Position == 2)
        {
            ReachDoor(g);
        }
    }

    protected virtual void ReachDoor(Game g)
    {
        if (!Hall.IsClosed)
        {
            g.Jumpscare(this);
        }
        else
        {
            g.Say(Name + " is knocking at the " + Hall.Name.ToLower() + " door!");
        }
    }

    protected virtual void AtDoor(Game g)
    {
        if (!Hall.IsClosed)
        {
            g.Jumpscare(this);
            return;
        }

        if (g.Rng.NextDouble() < GiveUpChance)
        {
            Position = 1;
            g.Say(Name + " gives up at the door and drifts back.");
        }
    }
}