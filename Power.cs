using System;

class Power
{
    public double Level { get; private set; } = 100;
    public bool IsOut => Level <= 0;

    public void Drain(double amount)
    {
        if (!IsOut)
        {
            Level = Math.Max(0, Level - amount);
        }
    }

    public string Bar()
    {
        int filled = (int)(Level / 10);
        return new string('#', filled) + new string('-', 10 - filled);
    }
}