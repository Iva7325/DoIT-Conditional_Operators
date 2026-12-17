using Conditional_Operators.Helpers;
using Conditional_Operators.Services;

namespace Conditional_Operators;

internal static class Program
{
    private static void Main()
    {
        while (true)
        {
            PrintMenu();

            switch (Console.ReadLine())
            {
                case "0":
                case null:
                    return;
                case "1":
                    VotingEligibilityService.Run();
                    break;
                case "2":
                    GreatestOfThreeService.Run();
                    break;
                case "3":
                    ConditionalSumService.Run();
                    break;
                default:
                    ConsoleOutput.WriteLine(
                        "Invalid selection. Please choose 0, 1, 2, or 3.",
                        ConsoleColor.Red);
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void PrintMenu()
    {
        ConsoleOutput.WriteLine("Conditional Operators", ConsoleColor.Cyan);
        Console.WriteLine("1. Check voting eligibility");
        Console.WriteLine("2. Find the greatest of three numbers");
        Console.WriteLine("3. Calculate the conditional sum of two numbers");
        Console.WriteLine("0. Exit");
        ConsoleOutput.Write("Select a task: ", ConsoleColor.Yellow);
    }
}
