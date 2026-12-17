using Conditional_Operators.Helpers;

namespace Conditional_Operators.Services;

public static class VotingEligibilityService
{
    private const int MinimumVotingAge = 18;

    public static void Run()
    {
        int age = ConsoleInput.ReadNonNegativeInt("Enter your age: ", "Age cannot be negative.");

        if (age >= MinimumVotingAge)
        {
            ConsoleOutput.WriteLine("Congratulations! You are eligible to vote.", ConsoleColor.Green);
            return;
        }

        ConsoleOutput.WriteLine("Sorry, you are not eligible to vote yet.", ConsoleColor.Yellow);
    }
}
