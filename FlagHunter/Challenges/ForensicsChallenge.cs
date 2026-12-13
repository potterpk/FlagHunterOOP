namespace FlagHunter.Challenges;

public class ForensicsChallenge : Challenge
{
    private readonly string _evidenceName;
    private readonly string[] _evidenceLines;
    private readonly string[] _hints;

    public override string Category => "Forensics";
    protected override int HintCount => _hints.Length;

    public ForensicsChallenge(string name, int points, string flag, string evidenceName,
                              string[] evidenceLines, string[] hints, int hintCost = 25)
        : base(name, points, flag, hintCost)
    {
        _evidenceName = evidenceName;
        _evidenceLines = evidenceLines;
        _hints = hints;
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
        if (Attempts >= 3)
            ConsoleUi.WriteColor("(Stuck? Type 'hint' to buy a hint.)", ConsoleColor.DarkGray);
    }

    protected override string GetHintText(int hintNumber) => _hints[hintNumber];

    // turns bytes into lines like a hexdump (offset then 16 bytes)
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
