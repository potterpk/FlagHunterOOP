namespace FlagHunter.Challenges;

/// <summary>
/// Base class for every challenge. Abstract because a "plain" challenge
/// with no category doesn't make sense.
/// </summary>
public abstract class Challenge : IHintable
{
    // Encapsulation: the flag is private and has NO getter.
    // The only way to check it is SubmitFlag().
    private readonly string _flag;
    private int _points;

    public string Name { get; }
    public abstract string Category { get; }
    public int HintCost { get; }
    public bool IsSolved { get; private set; }

    // Custom setter: the reward can never drop below 0.
    public int Points
    {
        get => _points;
        protected set => _points = value < 0 ? 0 : value;
    }

    // Protected: subclasses can read these, outside code can't.
    protected int Attempts { get; private set; }
    protected int HintsUsed { get; private set; }

    // Subclasses say how many hints they have.
    protected abstract int HintCount { get; }

    protected Challenge(string name, int points, string flag, int hintCost)
    {
        Name = name;
        Points = points;
        _flag = flag;
        HintCost = hintCost;
    }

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

    public bool HasMoreHints => HintsUsed < HintCount;

    /// <summary>
    /// Gives the next hint. Each hint lowers this challenge's reward by HintCost.
    /// </summary>
    public string GetHint()
    {
        if (!HasMoreHints)
            return "No more hints for this one. You've got this!";

        string hint = GetHintText(HintsUsed);
        HintsUsed++;
        Points -= HintCost;
        return hint;
    }

    // Polymorphism: each subclass shows its own puzzle and its own hints.
    public abstract void DisplayPrompt();
    protected abstract string GetHintText(int hintNumber);

    public override string ToString() =>
        $"[{Category,-9}] {Name,-24} {Points,4} pts  {(IsSolved ? "SOLVED" : "")}";
}
