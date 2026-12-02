namespace FlagHunter;

/// <summary>Small helpers for colored console output.</summary>
public static class ConsoleUi
{
    public static void WriteColor(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    public static string Prompt(string message)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(message);
        Console.ResetColor();
        return Console.ReadLine() ?? "";
    }

    public static void PrintTitle()
    {
        WriteColor(@"
  _____ _             _   _             _
 |  ___| | __ _  __ _| | | |_   _ _ __ | |_ ___ _ __
 | |_  | |/ _` |/ _` | |_| | | | | '_ \| __/ _ \ '__|
 |  _| | | (_| | (_| |  _  | |_| | | | | ||  __/ |
 |_|   |_|\__,_|\__, |_| |_|\__,_|_| |_|\__\___|_|
                |___/       a tiny terminal CTF
", ConsoleColor.Green);
    }
}
