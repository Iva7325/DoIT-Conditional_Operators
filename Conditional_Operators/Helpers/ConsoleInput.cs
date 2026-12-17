using System.Globalization;

namespace Conditional_Operators.Helpers;

internal static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            ConsoleOutput.Write(prompt, ConsoleColor.Yellow);

            if (int.TryParse(Console.ReadLine(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
            {
                return value;
            }

            ConsoleOutput.WriteLine("Invalid input. Please enter a valid integer.", ConsoleColor.Red);
        }
    }

    public static int ReadNonNegativeInt(string prompt, string validationMessage)
    {
        while (true)
        {
            int value = ReadInt(prompt);

            if (value >= 0)
            {
                return value;
            }

            ConsoleOutput.WriteLine(validationMessage, ConsoleColor.Red);
        }
    }
}
