namespace FlagHunter.Challenges;

public class WebChallenge : Challenge
{
    private readonly string _url;
    private readonly string[] _sourceLines;

    public override string Category => "Web";

    public WebChallenge(string name, int points, string flag, string url,
                        string[] sourceLines, string[] hints, int hintCost = 25)
        : base(name, points, flag, hints, hintCost)
    {
        _url = url;
        _sourceLines = sourceLines;
    }

    public override void DisplayPrompt()
    {
        ConsoleUi.WriteColor($"== {Name} ({Category}) ==", ConsoleColor.Cyan);
        Console.WriteLine($"You pressed Ctrl+U on {_url} and got this:");
        Console.WriteLine();
        for (int i = 0; i < _sourceLines.Length; i++)
        {
            ConsoleUi.WriteColor($"  {i + 1,3} | {_sourceLines[i]}", ConsoleColor.Green);
        }
        Console.WriteLine();
    }
}
