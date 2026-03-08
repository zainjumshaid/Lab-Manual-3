using System;

class ClockType
{
    public int Hours;
    public int Minutes;
    public int Seconds;

    public ClockType(int h, int m, int s)
    {
        Hours = h;
        Minutes = m;
        Seconds = s;
    }

    public int ElapsedSeconds()
    {
        return Hours * 3600 + Minutes * 60 + Seconds;
    }

    public int RemainingSeconds()
    {
        return 86400 - ElapsedSeconds();
    }

    public int Difference(ClockType other)
    {
        int diff = ElapsedSeconds() - other.ElapsedSeconds();
        if (diff < 0) diff = -diff;
        return diff;
    }

    public void Display()
    {
        Console.WriteLine(Hours.ToString("D2") + ":" + Minutes.ToString("D2") + ":" + Seconds.ToString("D2"));
    }
}

class Program
{
    static void Main()
    {
        ClockType c1 = new ClockType(10, 15, 30);
        ClockType c2 = new ClockType(14, 20, 10);
        ClockType c3 = new ClockType(21, 5, 5);

        c1.Display();
        Console.WriteLine(c1.ElapsedSeconds());
        Console.WriteLine(c1.RemainingSeconds());
        Console.WriteLine();

        c2.Display();
        Console.WriteLine(c2.ElapsedSeconds());
        Console.WriteLine(c2.RemainingSeconds());
        Console.WriteLine();

        c3.Display();
        Console.WriteLine(c3.ElapsedSeconds());
        Console.WriteLine(c3.RemainingSeconds());
        Console.WriteLine();

        Console.WriteLine(c1.Difference(c2));
    }
}