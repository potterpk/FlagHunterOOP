namespace FlagHunter.Challenges;

// abstract bc a challenge with no category doesnt really make sense
public abstract class Challenge : IHintable
{
    // no getter on purpose, only way to check it is SubmitFlag()
    private readonly string _flag;
    private readonly string[] _hints;
    private int _points;

    public string Name { get; }
    public abstract string Category { get; }
    public int HintCost { get; }
    public bool IsSolved { get; private set; }

    // points cant go below 0
    public int Points
    {
        get => _points;
        protected set => _points = value < 0 ? 0 : value;
    }

    public int Attempts { get; private set; }
    protected int HintsUsed { get; private set; }

    protected Challenge(string name, int points, string flag, string[] hints, int hintCost)
    {
        Name = name;
        Points = points;
        _flag = flag;
        _hints = hints;
        HintCost = hintCost;
    }

    // first try + no hints = bonus
    public bool EarnedBonus => IsSolved && Attempts == 1 && HintsUsed == 0;

    public bool SubmitFlag(string guess)
    {
        if (IsSolved) return true;

        Attempts++;
        if (guess.Trim() == _flag)
        {
            IsSolved = true;
        }
        return IsSolved;
    }

    public bool HasMoreHints => HintsUsed < _hints.Length;

    // each hint takes HintCost off this challenge
    public string GetHint()
    {
        if (!HasMoreHints)
            return "No more hints for this one. You've got this!";

        string hint = _hints[HintsUsed];
        HintsUsed++;
        Points -= HintCost;
        return hint;
    }

    // each challenge type shows itself its own way
    public abstract void DisplayPrompt();

    public override string ToString() =>
        $"[{Category,-9}] {Name,-24} {Points,4} pts  {(IsSolved ? "SOLVED" : "")}";
}
