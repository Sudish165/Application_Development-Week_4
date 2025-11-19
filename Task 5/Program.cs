// See https://aka.ms/new-console-template for more information
using System;

public class Program
{
    public static void Main(string[] args)
    {
        // ---------------- ENUM PART ----------------

        Console.Write("Enter the day: ");
        string day = Console.ReadLine();

        DayType result;

        // Check weekend: Friday or Saturday
        if (day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
            day.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
        {
            result = DayType.Weekend;
        }
        else
        {
            result = DayType.Weekday;
        }

        Console.WriteLine("It is: " + result);


        // ---------------- RECORD PART ----------------

        // Create first book object
        Book b1 = new Book("C# Fundamentals", "Sudish Karki", 799.50);

        // Create second object and modify using 'with'
        Book b2 = b1 with { title = "Advanced C#", price = 999.99 };

        // Print first book
        Console.WriteLine("\n--- First Book ---");
        Console.WriteLine(b1);

        // Deconstruction of second book
        var (title, author, price) = b2;

        Console.WriteLine("\n--- Deconstructed Second Book ---");
        Console.WriteLine("Title: " + title);
        Console.WriteLine("Author: " + author);
        Console.WriteLine("Price: " + price);
    }
}

