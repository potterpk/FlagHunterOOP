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
        // Build the ciphertext from the flag so it doesn't have to be stored twice.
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
        string result = "";
        foreach (char c in text)
        {
            if (c >= 'A' && c <= 'Z')
                result += (char)('A' + (c - 'A' + shift) % 26);
            else if (c >= 'a' && c <= 'z')
                result += (char)('a' + (c - 'a' + shift) % 26);
            else
                result += c;
        }
        return result;
    }
}
