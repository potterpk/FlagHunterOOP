namespace FlagHunter;

/// <summary>
/// Anything that can give the player a hint (for a cost).
/// </summary>
public interface IHintable
{
    int HintCost { get; }
    string GetHint();
}
