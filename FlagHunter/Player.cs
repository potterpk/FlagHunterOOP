namespace FlagHunter;

public class Player
{
    public string Name { get; }

    // private set so only Player can change these
    public int Score { get; private set; }
    public int HintsUsed { get; private set; }
    public int ChallengesSolved { get; private set; }

    public Player(string name)
    {
        Name = name;
    }

    public void AddPoints(int points)
    {
        Score += points;
        ChallengesSolved++;
    }

    // overload for the first try bonus
    public void AddPoints(int points, double multiplier)
    {
        AddPoints((int)Math.Round(points * multiplier));
    }

    public void RecordHint()
    {
        HintsUsed++;
    }
}
