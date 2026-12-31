
using System;

namespace Calculator;

internal class Program
{
    private const string ExitOption = "5";

    private static void Main()
    {
        bool isRunning = true;

        while (isRunning)
        {
            DisplayMenu();

            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine() ?? string.Empty;

            if (choice == ExitOption)
            {
                isRunning = false;
                Console.WriteLine("Calculator closed.");
                continue;
            }

            if (!IsValidChoice(choice))
            {
                Console.WriteLine("Invalid choice. Please select 1 to 5.");
                continue;
            }

            decimal firstNumber = ReadNumber("Enter first number: ");
            decimal secondNumber = ReadNumber("Enter second number: ");

            Calculate(choice, firstNumber, secondNumber);
        }
    }

    private static void DisplayMenu()
    {
        Console.WriteLine("\n===== CALCULATOR =====");
        Console.WriteLine("1. Addition");
        Console.WriteLine("2. Subtraction");
        Console.WriteLine("3. Multiplication");
        Console.WriteLine("4. Division");
        Console.WriteLine("5. Exit");
    }

    private static bool IsValidChoice(string choice)
    {
        return choice == "1"
            || choice == "2"
            || choice == "3"
            || choice == "4";
    }

    private static decimal ReadNumber(string message)
    {
        while (true)
        {
            Console.Write(message);
            string input = Console.ReadLine() ?? string.Empty;

            if (decimal.TryParse(input, out decimal number))
            {
                return number;
            }

            Console.WriteLine("Invalid number. Please try again.");
        }
    }

    private static void Calculate(
        string choice,
        decimal firstNumber,
        decimal secondNumber)
    {
        switch (choice)
        {
            case "1":
                Console.WriteLine($"Result: {firstNumber + secondNumber}");
                break;

            case "2":
                Console.WriteLine($"Result: {firstNumber - secondNumber}");
                break;

            case "3":
                Console.WriteLine($"Result: {firstNumber * secondNumber}");
                break;

            case "4":
                if (secondNumber == 0)
                {
                    Console.WriteLine("Error: Cannot divide by zero.");
                }
                else
                {
                    Console.WriteLine($"Result: {firstNumber / secondNumber}");
                }

                break;
        }
    }
}
