using System.Text;

namespace FlagHunter.Challenges;

public enum CipherType
{
    Caesar,
    Base64
}

public class CryptoChallenge : Challenge
{
    private readonly string _cipherText;
    private readonly CipherType _cipherType;

    public override string Category => "Crypto";

    public CryptoChallenge(string name, int points, string flag, CipherType cipherType,
                           string[] hints, int caesarShift = 3, int hintCost = 25)
        : base(name, points, flag, hints, hintCost)
    {
        _cipherType = cipherType;
        // build the ciphertext from the flag so i dont have to store it twice
        _cipherText = cipherType == CipherType.Caesar
            ? CaesarShift(flag, caesarShift)
            : Convert.ToBase64String(Encoding.UTF8.GetBytes(flag));
    }

    public override void DisplayPrompt()
    {
        ConsoleUi.WriteColor($"== {Name} ({Category}) ==", ConsoleColor.Cyan);
        Console.WriteLine("We intercepted this message from an enemy agent:");
        Console.WriteLine();
        ConsoleUi.WriteColor($"    {_cipherText}", ConsoleColor.Yellow);
        Console.WriteLine();
        Console.WriteLine(_cipherType == CipherType.Caesar
            ? "It looks like the letters have been scrambled somehow..."
            : "It's a weird string of letters and numbers that ends in an odd character.");
    }

    private static string CaesarShift(string text, int shift)
    {
        var sb = new StringBuilder();
        foreach (char c in text)
        {
            if (char.IsUpper(c))
                sb.Append((char)('A' + (c - 'A' + shift) % 26));
            else if (char.IsLower(c))
                sb.Append((char)('a' + (c - 'a' + shift) % 26));
            else
                sb.Append(c);
        }
        return sb.ToString();
    }
}
