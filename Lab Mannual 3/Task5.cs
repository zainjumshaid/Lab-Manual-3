using System;
using System.Collections.Generic;

class Book
{
    public string Title;
    public string Author;
    public string Genre;
    public float Rating;

    public Book(string t, string a, string g, float r)
    {
        Title = t;
        Author = a;
        Genre = g;
        Rating = r;
    }

    public Book(Book b)
    {
        Title = b.Title;
        Author = b.Author;
        Genre = b.Genre;
        Rating = b.Rating;
    }
}

class Program
{
    static void Main()
    {
        List<Book> books = new List<Book>();

        books.Add(new Book("Clean Code", "Robert Martin", "Programming", 4.8f));
        books.Add(new Book("Atomic Habits", "James Clear", "Self Help", 4.7f));
        books.Add(new Book("The Alchemist", "Paulo Coelho", "Fiction", 4.4f));
        books.Add(new Book("Deep Work", "Cal Newport", "Productivity", 4.6f));
        books.Add(new Book("C# in Depth", "Jon Skeet", "Programming", 4.9f));

        Console.WriteLine("Top Rated Books");
        foreach (Book b in books)
        {
            if (b.Rating > 4.5f)
                Console.WriteLine(b.Title + " - " + b.Author + " (" + b.Rating + ")");
        }

        Console.WriteLine();
        Console.Write("Enter Genre: ");
        string g = Console.ReadLine();

        Console.WriteLine("Books in Genre");
        foreach (Book b in books)
        {
            if (b.Genre.ToLower() == g.ToLower())
                Console.WriteLine(b.Title + " - " + b.Author + " (" + b.Rating + ")");
        }

        Book highest = books[0];
        foreach (Book b in books)
        {
            if (b.Rating > highest.Rating)
                highest = b;
        }

        List<Book> recommended = new List<Book>();
        recommended.Add(new Book(highest));

        Console.WriteLine();
        Console.WriteLine("Recommended Book");
        foreach (Book b in recommended)
            Console.WriteLine(b.Title + " - " + b.Author + " (" + b.Rating + ")");
    }
}