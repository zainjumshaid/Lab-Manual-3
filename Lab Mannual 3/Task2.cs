using System;

class Product
{
    public string Name;
    public double Price;
    public int Stock;
    public double TaxRate;

    public Product(string name, double price, int stock, double taxRate)
    {
        Name = name;
        Price = price;
        Stock = stock;
        TaxRate = taxRate;
    }

    public double Tax()
    {
        return Price * TaxRate;
    }
}

class Program
{
    static void Main()
    {
        Product[] products = new Product[5];

        products[0] = new Product("Laptop", 1200, 15, 0.1);
        products[1] = new Product("Mouse", 25, 8, 0.05);
        products[2] = new Product("Keyboard", 50, 5, 0.05);
        products[3] = new Product("Monitor", 300, 12, 0.08);
        products[4] = new Product("Printer", 200, 0, 0.07);

        double totalTax = 0;
        Product expensive = products[0];

        for (int i = 0; i < products.Length; i++)
        {
            if (products[i].Stock != 0)
                totalTax += products[i].Tax();

            if (products[i].Price > expensive.Price)
                expensive = products[i];
        }

        Console.WriteLine("Total Store Tax: " + totalTax);
        Console.WriteLine();

        Console.WriteLine("Products Below Minimum Stock:");
        for (int i = 0; i < products.Length; i++)
        {
            if (products[i].Stock < 10 && products[i].Stock > 0)
                Console.WriteLine(products[i].Name + " Stock: " + products[i].Stock);
        }

        Console.WriteLine();
        Console.WriteLine("Most Expensive Product: " + expensive.Name + " Price: " + expensive.Price);
    }
}