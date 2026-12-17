namespace Conditional_Operators.Helpers;

internal static class ConsoleOutput
{
    public static void Write(string message, ConsoleColor color)
    {
        ConsoleColor originalColor = Console.ForegroundColor;

        try
        {
            Console.ForegroundColor = color;
            Console.Write(message);
        }
        finally
        {
            Console.ForegroundColor = originalColor;
        }
    }

    public static void WriteLine(string message, ConsoleColor color)
    {
        Write(message + Environment.NewLine, color);
    }
}
