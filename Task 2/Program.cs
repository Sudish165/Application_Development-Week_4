// See https://aka.ms/new-console-template for more information
using System;

public class Program
{
    public static void Main(string[] args)
    {
        Calculator calc = new Calculator();

        // Call welcome method
        calc.PrintWelcome();

        // Call Add method
        int sum = calc.Add(10, 45);
        Console.WriteLine("Addition: " + sum);

        // Call Multiply with 2 parameters
        int product1 = calc.Multiply(6, 18);
        Console.WriteLine("Multiplication (6 * 18): " + product1);

        // Call Multiply with default parameter
        int product2 = calc.Multiply(7);
        Console.WriteLine("Multiplication using default (7 * 1): " + product2);
    }
}
