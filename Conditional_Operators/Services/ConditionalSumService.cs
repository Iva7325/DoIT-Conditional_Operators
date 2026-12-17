using Conditional_Operators.Helpers;

namespace Conditional_Operators.Services;

public static class ConditionalSumService
{
    public static void Run()
    {
        int firstNumber = ConsoleInput.ReadInt("Enter the first integer: ");
        int secondNumber = ConsoleInput.ReadInt("Enter the second integer: ");

        long sum = (long)firstNumber + secondNumber;
        long result = firstNumber == secondNumber ? sum * 3 : sum;

        ConsoleOutput.WriteLine($"Result: {result}", ConsoleColor.Green);
    }
}
