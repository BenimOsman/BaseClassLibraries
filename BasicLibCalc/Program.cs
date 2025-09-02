using CalculationDemo;
using System;

class Program
{
    static void Main(string[] args)
    {
        // Ask user for the first number
        Console.WriteLine("Enter 1st Number: ");
        int num1 = Convert.ToInt32(Console.ReadLine());

        // Ask user for the second number
        Console.WriteLine("Enter 2nd Number:");
        int num2 = Convert.ToInt32(Console.ReadLine());

        // Ask user for operation
        Console.WriteLine("Choose the operation you want to perform:");
        Console.WriteLine("1. Add (+)");
        Console.WriteLine("2. Subtract (-)");
        Console.WriteLine("3. Multiply (*)");
        Console.WriteLine("4. Divide (/)");
        int choice = Convert.ToInt32(Console.ReadLine());

        // Perform operation based on user choice using if-else
        if (choice == 1)
        {
            Console.WriteLine($"{num1} + {num2} = {Calculator.Add(num1, num2)}");
        }
        else if (choice == 2)
        {
            Console.WriteLine($"{num1} - {num2} = {Calculator.Sub(num1, num2)}");
        }
        else if (choice == 3)
        {
            Console.WriteLine($"{num1} * {num2} = {Calculator.Mul(num1, num2)}");
        }
        else if (choice == 4)
        {
            try
            {
                Console.WriteLine($"{num1} / {num2} = {Calculator.Div(num1, num2)}");
            }
            catch (DivideByZeroException ex)
            {
                Console.WriteLine(ex.Message);                                          
            }
        } else {
            Console.WriteLine("Invalid operation selected.");
        }
    }
}