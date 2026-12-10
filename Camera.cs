using System;
using System.Linq;

// The player's viewpoint at the desk.
class Camera
{
    const double TurnStep = 0.25;

    public double X { get; } = 10.5;   // desk position in the office
    public double Y { get; } = 4.5;
    public double Angle { get; private set; } = -Math.PI / 2;   // start facing the monitors

    public void TurnLeft() => Angle = Normalize(Angle - TurnStep);
    public void TurnRight() => Angle = Normalize(Angle + TurnStep);
    public void LookAt(double angle) => Angle = Normalize(angle);

    public bool FacingHall(Hallway hall) => Math.Abs(Normalize(hall.Direction - Angle)) < 0.5;

    public string Compass()
    {
        var dirs = new (double a, string name)[]
        {
            (0.0, "East (right hall)"),
            (Math.PI / 2, "South (back wall)"),
            (Math.PI, "West (left hall)"),
            (-Math.PI / 2, "North (monitors)")
        };
        return dirs.OrderBy(d => Math.Abs(Normalize(d.a - Angle))).First().name;
    }

    public static double Normalize(double a)
    {
        while (a > Math.PI) a -= 2 * Math.PI;
        while (a < -Math.PI) a += 2 * Math.PI;
        return a;
    }
}