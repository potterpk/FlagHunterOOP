using FlagHunter.Challenges;

namespace FlagHunter;

public class Game
{
    private const double FirstTryBonus = 1.5;

    private readonly List<Challenge> _challenges;
    private readonly Player _player;

    public Game(List<Challenge> challenges, Player player)
    {
        _challenges = challenges;
        _player = player;
    }

    public void Run()
    {
        Console.WriteLine($"\nWelcome, {_player.Name}. Flags look like DSU{{something}}. Good luck!\n");

        while (!AllSolved())
        {
            ShowMenu();
            string input = ConsoleUi.Prompt("> ");

            if (!int.TryParse(input, out int choice))
            {
                ConsoleUi.WriteColor("Please enter a number.\n", ConsoleColor.Red);
                continue;
            }

            // Score and Quit are always the last two menu options.
            if (choice == _challenges.Count + 2)
                break;

            if (choice >= 1 && choice <= _challenges.Count)
                PlayChallenge(_challenges[choice - 1]);
            else if (choice == _challenges.Count + 1)
                ShowScore();
            else
                ConsoleUi.WriteColor("That's not an option.\n", ConsoleColor.Red);
        }

        if (AllSolved())
            ConsoleUi.WriteColor("\nYou captured every flag! Nice work.", ConsoleColor.Green);
        ShowFinalSummary();
    }

    private bool AllSolved() => _challenges.All(c => c.IsSolved);

    private void ShowMenu()
    {
        Console.WriteLine($"--- Challenges ---   ({_player.Name}: {_player.Score} pts)");
        for (int i = 0; i < _challenges.Count; i++)
        {
            Challenge c = _challenges[i];
            ConsoleColor color = c.IsSolved ? ConsoleColor.DarkGreen : ConsoleColor.White;
            ConsoleUi.WriteColor($" {i + 1}. {c}", color);
        }
        Console.WriteLine($" {_challenges.Count + 1}. View score");
        Console.WriteLine($" {_challenges.Count + 2}. Quit");
    }

    private void PlayChallenge(Challenge challenge)
    {
        Console.Clear();
        if (challenge.IsSolved)
        {
            ConsoleUi.WriteColor("You already solved this one!\n", ConsoleColor.DarkGreen);
            return;
        }

        challenge.DisplayPrompt();

        while (true)
        {
            Console.WriteLine();
            string input = ConsoleUi.Prompt("Flag (or 'hint' / 'back'): ").Trim();

            if (input.Equals("back", StringComparison.OrdinalIgnoreCase))
            {
                Console.Clear();
                return;
            }

            if (input.Length == 0) continue;

            if (input.ToLower() == "hint")
            {
                BuyHint(challenge);
                continue;
            }

            if (challenge.SubmitFlag(input))
            {
                Console.Clear();
                if (challenge.EarnedBonus)
                {
                    _player.AddPoints(challenge.Points, FirstTryBonus);
                    ConsoleUi.WriteColor($"Correct! First try with no hints, so you get a {FirstTryBonus}x bonus!",
                        ConsoleColor.Green);
                }
                else
                {
                    _player.AddPoints(challenge.Points);
                    ConsoleUi.WriteColor($"Correct! +{challenge.Points} points.", ConsoleColor.Green);
                }
                Console.WriteLine();
                return;
            }

            ConsoleUi.WriteColor("Nope, that's not the flag. Try again.", ConsoleColor.Red);
            // After 3 wrong guesses, remind the player that hints exist.
            if (challenge.Attempts >= 3 && challenge.HasMoreHints)
                ConsoleUi.WriteColor("(Stuck? Type 'hint' to buy a hint.)", ConsoleColor.DarkGray);
        }
    }

    private void BuyHint(Challenge challenge)
    {
        if (!challenge.HasMoreHints)
        {
            ConsoleUi.WriteColor(challenge.GetHint(), ConsoleColor.Yellow);
            return;
        }

        string answer = ConsoleUi.Prompt(
            $"Hint costs {challenge.HintCost} pts off this challenge " +
            $"(worth {challenge.Points} right now). Buy it? (y/n): ");
        answer = answer.Trim().ToLower();
        if (answer != "y" && answer != "yes")
            return;

        _player.RecordHint();
        ConsoleUi.WriteColor($"HINT: {challenge.GetHint()}", ConsoleColor.Yellow);
        Console.WriteLine($"This challenge is now worth {challenge.Points} pts.");
    }

    private void ShowScore()
    {
        Console.Clear();
        int solved = _challenges.Count(c => c.IsSolved);
        Console.WriteLine($"Player:  {_player.Name}");
        Console.WriteLine($"Score:   {_player.Score}");
        Console.WriteLine($"Solved:  {solved}/{_challenges.Count}");
        Console.WriteLine($"Hints:   {_player.HintsUsed}\n");
    }

    private void ShowFinalSummary()
    {
        Console.WriteLine("\n========== GAME OVER ==========");
        Console.WriteLine($" Player:       {_player.Name}");
        Console.WriteLine($" Final score:  {_player.Score}");
        Console.WriteLine($" Flags found:  {_player.ChallengesSolved}/{_challenges.Count}");
        Console.WriteLine($" Hints used:   {_player.HintsUsed}");
        Console.WriteLine("===============================");
    }
}
