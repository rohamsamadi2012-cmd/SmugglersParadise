namespace SmugglersParadise.Game;

public sealed record RoundRecord(
    int Number,
    Move FirstIntended,
    Move SecondIntended,
    Move FirstActual,
    Move SecondActual,
    int FirstScore,
    int SecondScore)
{
    public bool FirstMistake => FirstIntended != FirstActual;

    public bool SecondMistake => SecondIntended != SecondActual;
}

public sealed record MatchResult(
    StrategyKind FirstStrategy,
    StrategyKind SecondStrategy,
    IReadOnlyList<RoundRecord> Rounds,
    int FirstTotal,
    int SecondTotal)
{
    public bool FirstWon => FirstTotal > SecondTotal;

    public bool SecondWon => SecondTotal > FirstTotal;

    public bool IsDraw => FirstTotal == SecondTotal;
}

public static class MatchSimulator
{
    public static MatchResult Play(
        StrategyKind firstStrategy,
        StrategyKind secondStrategy,
        int rounds,
        double noise = 0,
        PayoffRules? rules = null,
        Random? rng = null)
    {
        if (rounds < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(rounds), "A match needs at least one round.");
        }

        rules ??= PayoffRules.Classic;
        rng ??= new Random();

        var firstPlayer = new StrategyPlayer(firstStrategy, rng);
        var secondPlayer = new StrategyPlayer(secondStrategy, rng);

        var firstHistory = new List<Move>(rounds);
        var secondHistory = new List<Move>(rounds);
        var records = new List<RoundRecord>(rounds);
        int firstTotal = 0;
        int secondTotal = 0;

        for (int round = 1; round <= rounds; round++)
        {
            Move firstIntended = firstPlayer.ChooseMove(firstHistory, secondHistory);
            Move secondIntended = secondPlayer.ChooseMove(secondHistory, firstHistory);

            Move firstActual = Distort(firstIntended, noise, rng);
            Move secondActual = Distort(secondIntended, noise, rng);

            (int firstScore, int secondScore) = rules.Score(firstActual, secondActual);
            firstTotal += firstScore;
            secondTotal += secondScore;

            firstHistory.Add(firstActual);
            secondHistory.Add(secondActual);
            records.Add(new RoundRecord(
                round,
                firstIntended,
                secondIntended,
                firstActual,
                secondActual,
                firstScore,
                secondScore));
        }

        return new MatchResult(firstStrategy, secondStrategy, records, firstTotal, secondTotal);
    }

    private static Move Distort(Move intended, double noise, Random rng)
    {
        if (noise <= 0 || rng.NextDouble() >= noise)
        {
            return intended;
        }

        return intended == Move.Fair ? Move.Cheat : Move.Fair;
    }
}
