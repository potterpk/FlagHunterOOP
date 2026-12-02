namespace FlagHunter;

public class Player
{
    public string Name { get; }

    // Anyone can read the score, only Player can change it.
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

    public void RecordHint()
    {
        HintsUsed++;
    }
}
