using System;

class Astronaut
{
    public string Name;
    public int Oxygen;
    public int Stamina;
    public bool IsConscious;

    public Astronaut(string name)
    {
        Name = name;
        Oxygen = 100;
        Stamina = 60;
        IsConscious = true;
    }

    public void ApplyEvent(int e)
    {
        if (e == 1)
        {
            Oxygen += 15;
            if (Oxygen > 100) Oxygen = 100;
            Console.WriteLine(Name + " found oxygen supply");
        }
        else if (e == 2)
        {
            Oxygen -= 25;
            Console.WriteLine(Name + " was hit by meteor");
        }
        else if (e == 3)
        {
            Stamina += 10;
            Console.WriteLine(Name + " took a short break");
        }
        else if (e == 4)
        {
            Stamina -= 15;
            Console.WriteLine(Name + " faced equipment failure");
        }
        else
        {
            Console.WriteLine(Name + " had a smooth cycle");
        }

        if (Oxygen <= 0)
        {
            Oxygen = 0;
            IsConscious = false;
            Console.WriteLine(Name + " became unconscious");
        }

        Console.WriteLine("Oxygen: " + Oxygen + "  Stamina: " + Stamina);
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Random r = new Random();

        Astronaut[] a = new Astronaut[4];
        a[0] = new Astronaut("Alex");
        a[1] = new Astronaut("Luna");
        a[2] = new Astronaut("Ryan");
        a[3] = new Astronaut("Sara");

        for (int cycle = 1; cycle <= 10; cycle++)
        {
            Console.WriteLine("Cycle " + cycle);

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i].IsConscious)
                {
                    int e = r.Next(1, 6);
                    a[i].ApplyEvent(e);
                }
            }

            int count = 0;
            for (int i = 0; i < a.Length; i++)
                if (a[i].IsConscious) count++;

            if (count <= 1) break;
        }

        Astronaut winner = null;

        for (int i = 0; i < a.Length; i++)
        {
            if (a[i].IsConscious)
            {
                if (winner == null || a[i].Oxygen > winner.Oxygen)
                    winner = a[i];
            }
        }

        if (winner != null)
            Console.WriteLine("Winner: " + winner.Name + " Oxygen: " + winner.Oxygen);
    }
}