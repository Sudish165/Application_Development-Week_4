// See https://aka.ms/new-console-template for more information
using System;

public class Program
{
    public static void Main(string[] args)
    {
        // Create first object
        Student s1 = new Student();
        s1.name = "Sudish";
        s1.age = 21;
        s1.address = "Inaruwa";

        // Create second object
        Student s2 = new Student();
        s2.name = "Nabin";
        s2.age = 22;
        s2.address = "BRT";

        // Display object 1 details
        Console.WriteLine("---- Student 1 ----");
        Console.WriteLine("Name: " + s1.name);
        Console.WriteLine("Age: " + s1.age);
        Console.WriteLine("Address: " + s1.address);

        // Display object 2 details
        Console.WriteLine("\n---- Student 2 ----");
        Console.WriteLine("Name: " + s2.name);
        Console.WriteLine("Age: " + s2.age);
        Console.WriteLine("Address: " + s2.address);

        // Print static field
        Console.WriteLine("\nCollege Name (Static Field): " + Student.collegeName);
    }
}

