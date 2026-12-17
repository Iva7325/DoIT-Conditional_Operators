using Conditional_Operators.Helpers;

namespace Conditional_Operators.Services;

public static class GreatestOfThreeService
{
    public static void Run()
    {
        int firstNumber = ConsoleInput.ReadInt("Enter the first integer: ");
        int secondNumber = ConsoleInput.ReadInt("Enter the second integer: ");
        int thirdNumber = ConsoleInput.ReadInt("Enter the third integer: ");

        int greatestNumber = Math.Max(firstNumber, Math.Max(secondNumber, thirdNumber));

        ConsoleOutput.WriteLine($"The greatest number is {greatestNumber}.", ConsoleColor.Green);
    }
}
