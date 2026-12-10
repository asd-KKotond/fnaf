class Foxy : Animatronic
{
    static readonly string[] Drawing =
    {
        "  /\\/\\  ",
        " |o  o| ",
        " | ~~~ | ",
        " |_____| ",
        "/|     |\\",
    };

    public Foxy(Hallway hall) : base("Foxy", hall)
    {
    }

    public override char Symbol => 'X';
    public override string[] Art => Drawing;

    protected override double StepChance(Game g)
    {
        return 0.2 * g.Aggression + 0.01 * g.Hour;
    }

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
