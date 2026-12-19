namespace SmugglersParadise.Game;

/// <summary>
/// One player with one fixed strategy. Histories contain the moves that were
/// actually played (after any mistake), because that is what a player can see.
/// </summary>
public sealed class StrategyPlayer
{
    private readonly Random _rng;

    public StrategyKind Kind { get; }

    public StrategyPlayer(StrategyKind kind, Random? rng = null)
    {
        Kind = kind;
        _rng = rng ?? new Random();
    }

    public Move ChooseMove(IReadOnlyList<Move> ownHistory, IReadOnlyList<Move> opponentHistory)
    {
        int round = opponentHistory.Count;

        return Kind switch
        {
            StrategyKind.Copycat => round == 0 ? Move.Fair : opponentHistory[^1],
            StrategyKind.AlwaysCheat => Move.Cheat,
            StrategyKind.AlwaysCooperate => Move.Fair,
            StrategyKind.Grudger =>
                round == 0 || !opponentHistory.Any(m => m == Move.Cheat) ? Move.Fair : Move.Cheat,
            StrategyKind.Detective => DetectiveMove(opponentHistory),
            StrategyKind.Copykitten => CopykittenMove(opponentHistory),
            StrategyKind.Simpleton => SimpletonMove(ownHistory, opponentHistory),
            StrategyKind.Random => _rng.Next(2) == 0 ? Move.Fair : Move.Cheat,
            _ => throw new ArgumentOutOfRangeException(nameof(Kind), Kind, "Unknown strategy.")
        };
    }

    private static Move DetectiveMove(IReadOnlyList<Move> opponentHistory)
    {
        int round = opponentHistory.Count;

        return round switch
        {
            0 => Move.Fair,
            1 => Move.Cheat,
            2 => Move.Fair,
            3 => Move.Fair,
            _ => opponentHistory.Take(4).Any(m => m == Move.Cheat) ? opponentHistory[^1] : Move.Cheat
        };
    }

    private static Move CopykittenMove(IReadOnlyList<Move> opponentHistory)
    {
        if (opponentHistory.Count < 2)
        {
            return Move.Fair;
        }

        return opponentHistory[^1] == Move.Cheat && opponentHistory[^2] == Move.Cheat
            ? Move.Cheat
            : Move.Fair;
    }

    private static Move SimpletonMove(IReadOnlyList<Move> ownHistory, IReadOnlyList<Move> opponentHistory)
    {
        if (opponentHistory.Count == 0)
        {
            return Move.Fair;
        }

        Move ownLast = ownHistory[^1];
        return opponentHistory[^1] == Move.Fair
            ? ownLast
            : ownLast == Move.Fair ? Move.Cheat : Move.Fair;
    }
}
