class Freddy : Animatronic
{
    static readonly string[] Drawing =
    {
        "  _____  ",
        " |O   O| ",
        " |  ^  | ",
        " |_____| ",
        " /     \\ ",
        " |_____| ",
    };

    public Freddy(Hallway hall) : base("Freddy", hall)
    {
    }

    public override char Symbol => '@';
    public override string[] Art => Drawing;

    protected override double GiveUpChance => 0.1;

    protected override double StepChance(Game g)
    {
        return 0.15 * g.Aggression + 0.01 * g.Hour;
    }
}
