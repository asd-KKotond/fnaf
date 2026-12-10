class Bonnie : Animatronic
{
    static readonly string[] Drawing =
    {
        " ||  || ",
        " ||  || ",
        " .----. ",
        " |o  o| ",
        " |_><_| ",
        "/      \\",
    };

    public Bonnie(Hallway hall) : base("Bonnie", hall)
    {
    }

    public override char Symbol => '&';
    public override string[] Art => Drawing;

    protected override double StepChance(Game g)
    {
        return 0.25 * g.Aggression + 0.01 * g.Hour;
    }
}