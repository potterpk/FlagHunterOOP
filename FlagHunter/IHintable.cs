namespace FlagHunter;

public interface IHintable
{
    int HintCost { get; }
    string GetHint();
}
