using System;
using System.Collections.Generic;

class Game
{
    const int TurnsPerHour = 15;
    const int WinHour = 6;
    const double BaseDrain = 0.5;
    const double LightDrain = 0.5;
    const double MonitorDrain = 0.4;

    static readonly string[] HourNames = { "12 AM", "1 AM", "2 AM", "3 AM", "4 AM", "5 AM", "6 AM" };

    public Random Rng { get; } = new Random();
    public Hallway Left { get; } = new Hallway("Left Hall", true);
    public Hallway Right { get; } = new Hallway("Right Hall", false);
    public Power Power { get; } = new Power();
    public Camera Camera { get; } = new Camera(10.5, 4.5, -Math.PI / 2);
    public World World { get; }
    public Renderer3D Renderer { get; }
    public List<Animatronic> Animatronics { get; }
    public Hallway FlashedHall { get; private set; }
    public bool MonitorOpen { get; private set; }

    public int Hour => Math.Min(tick / TurnsPerHour, WinHour);
    public double Aggression => Power.IsOut ? 2.0 : 1.0;

    readonly List<string> messages = new List<string>();
    readonly CameraMonitor monitor = new CameraMonitor();
    int tick;
    Animatronic killer;

    public Game()
    {
        World = new World(Left, Right);
        Renderer = new Renderer3D(World);
        Animatronics = new List<Animatronic>
        {
            new Bonnie(Left),
            new Foxy(Left),
            new Freddy(Right)
        };
    }

    public void Say(string text)
    {
        messages.Add(text);
    }

    public void Jumpscare(Animatronic a)
    {
        if (killer == null) killer = a;
    }

    public void Run()
    {
        Console.Title = "Five Nights at C#";
        Console.CursorVisible = false;
        ShowIntro();
        Console.Clear();

        while (true)
        {
            Render();
            ConsoleKey key = Console.ReadKey(true).Key;
            if (key == ConsoleKey.Escape) return;

            if (HandleKey(key)) TakeTurn();

            if (killer != null)
            {
                ShowJumpscare();
                return;
            }
            if (Hour >= WinHour)
            {
                ShowWin();
                return;
            }
        }
    }

    bool HandleKey(ConsoleKey key)
    {
        if (MonitorOpen) return HandleMonitorKey(key);

        switch (key)
        {
            case ConsoleKey.A:
            case ConsoleKey.LeftArrow:
                Camera.TurnLeft();
                return false;

            case ConsoleKey.D:
            case ConsoleKey.RightArrow:
                Camera.TurnRight();
                return false;

            case ConsoleKey.S:
                Camera.LookAt(-Math.PI / 2);
                return false;

            case ConsoleKey.Q:
                return ToggleDoor(Left);

            case ConsoleKey.E:
                return ToggleDoor(Right);

            case ConsoleKey.L:
                return FlashLight();

            case ConsoleKey.Spacebar:
                MonitorOpen = true;
                Say("You bring up the security cameras.");
                return false;

            case ConsoleKey.W:
                Say("You wait...");
                return true;

            default:
                return false;
        }
    }

    bool HandleMonitorKey(ConsoleKey key)
    {
        switch (key)
        {
            case ConsoleKey.A:
            case ConsoleKey.LeftArrow:
                monitor.Pan(-1);
                return false;

            case ConsoleKey.D:
            case ConsoleKey.RightArrow:
                monitor.Pan(1);
                return false;

            case ConsoleKey.D1:
            case ConsoleKey.NumPad1:
                monitor.Select(0);
                Say("Switched to CAM 1: left hall.");
                return true;

            case ConsoleKey.D2:
            case ConsoleKey.NumPad2:
                monitor.Select(1);
                Say("Switched to CAM 2: right hall.");
                return true;

            case ConsoleKey.D3:
            case ConsoleKey.NumPad3:
                monitor.Select(2);
                Say("Switched to CAM 3: stage.");
                return true;

            case ConsoleKey.Spacebar:
                MonitorOpen = false;
                Say("You put the monitor away.");
                return false;

            default:
                return false;
        }
    }

    bool ToggleDoor(Hallway hall)
    {
        if (Power.IsOut)
        {
            Say("No power. The door is stuck!");
            return false;
        }

        hall.Toggle();
        if (hall.IsClosed)
        {
            Say("You slam the " + hall.Name.ToLower() + " door shut.");
        }
        else
        {
            Say("You open the " + hall.Name.ToLower() + " door.");
        }
        return true;
    }

    bool FlashLight()
    {
        if (Power.IsOut)
        {
            Say("The light is dead.");
            return false;
        }

        Hallway hall = null;
        if (Camera.FacingHall(Left)) hall = Left;
        else if (Camera.FacingHall(Right)) hall = Right;

        if (hall == null)
        {
            Say("Turn toward a hallway (A or D) to flash the light.");
            return false;
        }

        FlashedHall = hall;
        Say("You flash the light down the " + hall.Name.ToLower() + "...");
        return true;
    }

    void TakeTurn()
    {
        tick++;

        bool wasOut = Power.IsOut;
        double cost = BaseDrain
                    + Left.PowerCost
                    + Right.PowerCost
                    + (FlashedHall != null ? LightDrain : 0)
                    + (MonitorOpen ? MonitorDrain : 0);
        Power.Drain(cost);

        if (Power.IsOut && !wasOut)
        {
            Left.Open();
            Right.Open();
            Say("POWER OUT! The doors are stuck open and they're moving faster!");
        }

        foreach (Animatronic a in Animatronics)
        {
            a.Update(this);
            if (killer != null) break;
        }

        FlashedHall = null;
    }

    void ShowIntro()
    {
        Console.WriteLine("FIVE NIGHTS AT C#");
        Console.WriteLine("You're the night guard. Survive until 6 AM.");
        Console.WriteLine();
        Console.WriteLine("  A / Left arrow   turn left");
        Console.WriteLine("  D / Right arrow  turn right");
        Console.WriteLine("  S                face the desk");
        Console.WriteLine("  Q / E            close left / right door");
        Console.WriteLine("  L                flash light at the door you're facing");
        Console.WriteLine("  Space            open / close the cameras");
        Console.WriteLine("  A / D            look around (while the cameras are open)");
        Console.WriteLine("  1 2 3            switch cameras (while the cameras are open)");
        Console.WriteLine("  W                wait     Esc  quit");
        Console.WriteLine();
        Console.WriteLine("Tip: maximize the window, or press F11 in Windows Terminal.");
        Console.WriteLine();
        Console.WriteLine("Press any key to start...");
        Console.ReadKey(true);
    }

    void Render()
    {
        Console.SetCursorPosition(0, 0);
        if (MonitorOpen)
        {
            RenderMonitorView();
        }
        else
        {
            Renderer.Draw(Camera, Animatronics, true);
            Renderer.Present();
        }

        Console.SetCursorPosition(0, Renderer3D.Height);
        if (MonitorOpen)
        {
            Line(HourNames[Hour] + "   " + monitor.Title + "   facing " + monitor.Facing + "   Power [" + Power.Bar() + "] " + (int)Power.Level + "%");
            Line(monitor.Summary(this));
            Line("[A/D] Look around   [1/2/3] Switch cam   [Space] Close monitor   [Esc] Quit");
        }
        else
        {
            Line(HourNames[Hour] + "   Power [" + Power.Bar() + "] " + (int)Power.Level + "%   Facing: " + Camera.Compass());
            Line("Left door: " + Left.Status + "   Right door: " + Right.Status);
            Line("[A/D] Turn  [S] Desk  [Q] Left door  [E] Right door  [L] Flash  [Space] Cameras  [W] Wait  [Esc] Quit");
        }

        int start = Math.Max(0, messages.Count - 3);
        for (int i = 0; i < 3; i++)
        {
            Line(start + i < messages.Count ? "> " + messages[start + i] : "");
        }

        messages.Clear();
    }

    void RenderMonitorView()
    {
        if (monitor.ShowingStage)
        {
            foreach (string line in monitor.BuildStage(this, Renderer3D.Height))
            {
                Console.WriteLine(line);
            }
        }
        else
        {
            Renderer.Draw(monitor.CurrentFeed, Animatronics, false);
            Renderer.Present();
        }
    }

    static void Line(string s)
    {
        if (s.Length > Renderer3D.Width) s = s.Substring(0, Renderer3D.Width);
        Console.WriteLine(s.PadRight(Renderer3D.Width));
    }

    void ShowJumpscare()
    {
        JumpscareScreen.Play(killer);
        Console.ResetColor();
        Console.ReadKey(true);
    }

    void ShowWin()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("6 AM! Your shift is over. You survived the night!");
        Console.ResetColor();
        Console.ReadKey(true);
    }
}