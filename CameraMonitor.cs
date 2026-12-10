using System;
using System.Collections.Generic;

class CameraMonitor
{
    const double PanStep = 0.2;
    const double PanLimit = 1.0;

    static readonly string[] Titles = { "CAM 1 - LEFT HALL", "CAM 2 - RIGHT HALL", "CAM 3 - STAGE" };
    readonly double[] baseAngles = { 0, Math.PI };
    readonly double[] panOffsets = new double[2];
    readonly Camera[] feeds;

    public int Selected { get; private set; }

    public CameraMonitor()
    {
        feeds = new Camera[]
        {
            new Camera(1.5, 4.5, baseAngles[0]),
            new Camera(18.5, 4.5, baseAngles[1])
        };
    }

    public bool ShowingStage => Selected == 2;
    public string Title => Titles[Selected];
    public Camera CurrentFeed => feeds[Selected];
    public string Facing => ShowingStage ? "none" : feeds[Selected].Compass();

    public void Select(int index)
    {
        Selected = index;
    }

    public void Pan(int direction)
    {
        if (ShowingStage) return;

        double next = panOffsets[Selected] + direction * PanStep;
        if (Math.Abs(next) > PanLimit) return;

        panOffsets[Selected] = next;
        feeds[Selected].LookAt(baseAngles[Selected] + next);
    }

    public string[] BuildStage(Game g, int height)
    {
        List<string> lines = new List<string>();
        lines.Add("STAGE: who is still out on the floor?");
        lines.Add("");
        foreach (Animatronic a in g.Animatronics)
        {
            string state = a.Position == 0 ? "back on stage (safe)" : "LEFT THE STAGE";
            lines.Add("    " + a.Name + ": " + state);
            lines.Add("");
        }
        while (lines.Count < height) lines.Add("");

        for (int i = 0; i < lines.Count; i++)
        {
            lines[i] = lines[i].PadRight(Renderer3D.Width);
        }
        return lines.ToArray();
    }

    public string Summary(Game g)
    {
        List<string> parts = new List<string>();

        if (ShowingStage)
        {
            foreach (Animatronic a in g.Animatronics)
            {
                parts.Add(a.Name + (a.Position == 0 ? " on stage" : " LEFT"));
            }
            return string.Join("   ", parts);
        }

        Hallway hall = Selected == 0 ? g.Left : g.Right;
        foreach (Animatronic a in g.Animatronics)
        {
            if (a.Hall == hall && a.Position > 0)
            {
                parts.Add(a.Name + ": " + StatusText(a));
            }
        }

        if (parts.Count == 0) return "Nothing in this hall.";
        return string.Join("   ", parts);
    }

    static string StatusText(Animatronic a)
    {
        string side = a.Hall.IsLeft ? "LEFT" : "RIGHT";
        if (a.Position == 1) return "in the hall, coming closer";
        if (a.Hall.IsClosed) return "AT THE " + side + " DOOR, knocking";
        return "AT THE " + side + " DOOR (open!)";
    }
}