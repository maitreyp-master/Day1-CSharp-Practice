
using System;

namespace NumberGuessingGame;

internal class Program
{
    private const int MinimumNumber = 1;
    private const int MaximumNumber = 100;

    private static void Main()
    {
        int secretNumber = Random.Shared.Next(
            MinimumNumber,
            MaximumNumber + 1);

        int attempts = 0;
        bool hasGuessedCorrectly = false;

        Console.WriteLine("===== NUMBER GUESSING GAME =====");
        Console.WriteLine("Guess a number between 1 and 100.");

        while (!hasGuessedCorrectly)
        {
            Console.Write("Enter your guess: ");
            string input = Console.ReadLine() ?? string.Empty;

            if (!int.TryParse(input, out int guess))
            {
                Console.WriteLine("Invalid input. Enter a whole number.");
                continue;
            }

            if (guess < MinimumNumber || guess > MaximumNumber)
            {
                Console.WriteLine("Enter a number between 1 and 100.");
                continue;
            }

            attempts++;

            if (guess > secretNumber)
            {
                Console.WriteLine("Too high! Try a smaller number.");
            }
            else if (guess < secretNumber)
            {
                Console.WriteLine("Too low! Try a bigger number.");
            }
            else
            {
                hasGuessedCorrectly = true;

                Console.WriteLine("Congratulations! Correct guess.");
                Console.WriteLine($"Total attempts: {attempts}");
            }
        }
    }
}
`