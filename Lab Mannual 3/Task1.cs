using System;

class Character
{
    public string Name;
    public int Health;
    public int Attack;

    public Character(string name, int health, int attack)
    {
        Name = name;
        Health = health;
        Attack = attack;
    }

    public Character(Character c)
    {
        Name = c.Name + " Clone";
        Health = c.Health;
        Attack = c.Attack;
    }

    public void Hit(Character enemy)
    {
        enemy.Health -= Attack;
    }
}

class Program
{
    static void Main()
    {
        Character c1 = new Character("Knight", 100, 20);
        Character c2 = new Character(c1);

        int round = 1;

        while (c1.Health > 0 && c2.Health > 0)
        {
            Console.WriteLine("Round " + round);

            c1.Hit(c2);
            c2.Hit(c1);

            Console.WriteLine(c1.Name + " Health: " + c1.Health);
            Console.WriteLine(c2.Name + " Health: " + c2.Health);
            Console.WriteLine();

            round++;
        }

        if (c1.Health > 0)
            Console.WriteLine(c1.Name + " Wins");
        else
            Console.WriteLine(c2.Name + " Wins");
    }
}