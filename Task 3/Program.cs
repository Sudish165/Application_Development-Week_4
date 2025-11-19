// See https://aka.ms/new-console-template for more information
using System;

public class Program
{
    public static void Main(string[] args)
    {
        ParameterDemo pd = new ParameterDemo();

        // ----- ref example -----
        int value = 5;
        pd.Increase(ref value);
        Console.WriteLine("Value after Increase: " + value);

        // ----- out example -----
        string fullName;
        pd.GetFullName(out fullName);
        Console.WriteLine("Full Name: " + fullName);

        // ----- params example -----
        int total = pd.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of all numbers: " + total);
    }
}

