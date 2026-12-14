namespace FlagHunter.Challenges;

public class ForensicsChallenge : Challenge
{
    private readonly string _evidenceName;
    private readonly string[] _evidenceLines;

    public override string Category => "Forensics";

    public ForensicsChallenge(string name, int points, string flag, string evidenceName,
                              string[] evidenceLines, string[] hints, int hintCost = 25)
        : base(name, points, flag, hints, hintCost)
    {
        _evidenceName = evidenceName;
        _evidenceLines = evidenceLines;
    }

    public override void DisplayPrompt()
    {
        ConsoleUi.WriteColor($"== {Name} ({Category}) ==", ConsoleColor.Cyan);
        Console.WriteLine($"Evidence file: {_evidenceName}");
        Console.WriteLine(new string('-', 60));
        foreach (string line in _evidenceLines)
        {
            ConsoleUi.WriteColor(line, ConsoleColor.Gray);
        }
        Console.WriteLine(new string('-', 60));
    }

    // Turns bytes into hexdump-style lines (an offset, then up to 16 bytes).
    public static string[] ToHexDump(byte[] data)
    {
        var lines = new List<string>();
        for (int offset = 0; offset < data.Length; offset += 16)
        {
            int count = Math.Min(16, data.Length - offset);
            string hex = BitConverter.ToString(data, offset, count).Replace("-", " ");
            lines.Add($"{offset:x8}  {hex}");
        }
        return lines.ToArray();
    }
}
