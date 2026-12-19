namespace SmugglersParadise.Game;

public enum Move
{
    Fair,
    Cheat
}

/// <summary>
/// The payoffs of the Trust game (an iterated Prisoner's Dilemma).
/// Going fair costs one coin. If both go fair, each receives three coins back.
/// </summary>
public sealed record PayoffRules(int BothFair = 2, int Temptation = 3, int Sucker = -1, int BothCheat = 0)
{
    public static PayoffRules Classic { get; } = new();

    public static PayoffRules LowWinWin { get; } = Classic with { BothFair = 1 };

    public (int First, int Second) Score(Move first, Move second)
    {
        return (first, second) switch
        {
            (Move.Fair, Move.Fair) => (BothFair, BothFair),
            (Move.Fair, Move.Cheat) => (Sucker, Temptation),
            (Move.Cheat, Move.Fair) => (Temptation, Sucker),
            _ => (BothCheat, BothCheat)
        };
    }
}
