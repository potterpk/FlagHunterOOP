using FlagHunter.Challenges;

namespace FlagHunter;

/// <summary>Builds the list of challenges for a new game.</summary>
public static class ChallengeFactory
{
    public static List<Challenge> CreateAll()
    {
        return new List<Challenge>
        {
            // ---------- Crypto ----------
            new CryptoChallenge(
                "Hail Caesar", 100, "DSU{caesar_salad}", CipherType.Caesar,
                new[]
                {
                    "Every letter was moved the same number of spots in the alphabet.",
                    "The flag starts with DSU. How far is G from D?",
                    "Shift every letter back by 3."
                }),

            new CryptoChallenge(
                "All Your Base", 150, "DSU{b4se64_is_not_encrypti0n}", CipherType.Base64,
                new[]
                {
                    "That trailing character is padding. Which encoding uses it?",
                    "It's Base64. Try decoding it (CyberChef works great)."
                }),

            // TODO: Web challenges (view source, client-side js check)
            // TODO: Forensics challenges (log file, hex dump)
        };
    }
}
