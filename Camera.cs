using System;

class Camera
{
    const double TurnStep = 0.25;

    public double X { get; }
    public double Y { get; }
    public double Angle { get; private set; }

    public Camera(double x, double y, double angle)
    {
        X = x;
        Y = y;
        Angle = Normalize(angle);
    }

    public void TurnLeft()
    {
        Angle = Normalize(Angle - TurnStep);
    }

    public void TurnRight()
    {
        Angle = Normalize(Angle + TurnStep);
    }

    public void LookAt(double angle)
    {
        Angle = Normalize(angle);
    }

    public bool FacingHall(Hallway hall)
    {
        return Math.Abs(Normalize(hall.Direction - Angle)) < 0.5;
    }

    public string Compass()
    {
        string[] names = { "East", "South", "West", "North" };
        double[] angles = { 0, Math.PI / 2, Math.PI, -Math.PI / 2 };

        string best = names[0];
        double bestDiff = double.MaxValue;
        for (int i = 0; i < angles.Length; i++)
        {
            double diff = Math.Abs(Normalize(angles[i] - Angle));
            if (diff < bestDiff)
            {
                bestDiff = diff;
                best = names[i];
            }
        }
        return best;
    }

    public static double Normalize(double a)
    {
        while (a > Math.PI) a -= 2 * Math.PI;
        while (a < -Math.PI) a += 2 * Math.PI;
        return a;
    }
}