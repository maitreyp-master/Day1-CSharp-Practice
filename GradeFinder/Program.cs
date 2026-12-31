
using System;

namespace GradeFinder;

internal class Program
{
    private const int MinimumMarks = 0;
    private const int MaximumMarks = 100;

    private static void Main()
    {
        Console.WriteLine("===== GRADE FINDER =====");

        Console.Write("Enter student marks: ");
        string input = Console.ReadLine() ?? string.Empty;

        if (!int.TryParse(input, out int marks))
        {
            Console.WriteLine("Invalid input. Please enter a whole number.");
            return;
        }

        if (marks < MinimumMarks || marks > MaximumMarks)
        {
            Console.WriteLine("Invalid marks. Enter marks between 0 and 100.");
            return;
        }

        string grade = GetGrade(marks);

        Console.WriteLine($"Marks: {marks}");
        Console.WriteLine($"Grade: {grade}");
    }

    private static string GetGrade(int marks)
    {
        if (marks >= 90)
        {
            return "A";
        }
        else if (marks >= 80)
        {
            return "B";
        }
        else if (marks >= 70)
        {
            return "C";
        }
        else if (marks >= 60)
        {
            return "D";
        }
        else if (marks >= 35)
        {
            return "E";
        }
        else
        {
            return "F";
        }
    }
}
