namespace SmugglersParadise.Game;

public sealed record ScheduledMatch(int Number, StrategyKind First, StrategyKind Second);

public sealed record Standing(
    int Rank,
    StrategyKind Strategy,
    int Score,
    int Wins,
    int Losses,
    int Draws);

public sealed record TournamentResult(
    IReadOnlyList<ScheduledMatch> Schedule,
    IReadOnlyList<MatchResult> Matches,
    IReadOnlyList<Standing> Standings,
    StrategyKind Winner);

public static class Tournament
{
    /// <summary>The five classic crews from the first tournament in The Evolution of Trust.</summary>
    public static IReadOnlyList<StrategyKind> ClassicCast { get; } =
    [
        StrategyKind.Copycat,
        StrategyKind.AlwaysCheat,
        StrategyKind.AlwaysCooperate,
        StrategyKind.Grudger,
        StrategyKind.Detective
    ];

    public static TournamentResult Run(
        IReadOnlyList<StrategyKind> cast,
        int rounds = 10,
        double noise = 0,
        PayoffRules? rules = null,
        int seed = 1)
    {
        if (cast.Count < 2)
        {
            throw new ArgumentException("A tournament needs at least two crews.", nameof(cast));
        }

        rules ??= PayoffRules.Classic;
        var rng = new Random(seed);
        var schedule = new List<ScheduledMatch>();
        var matches = new List<MatchResult>();

        for (int i = 0; i < cast.Count; i++)
        {
            for (int j = i + 1; j < cast.Count; j++)
            {
                var match = MatchSimulator.Play(cast[i], cast[j], rounds, noise, rules, rng);
                schedule.Add(new ScheduledMatch(schedule.Count + 1, cast[i], cast[j]));
                matches.Add(match);
            }
        }

        var totals = cast.ToDictionary(kind => kind, _ => 0);
        var wins = cast.ToDictionary(kind => kind, _ => 0);
        var losses = cast.ToDictionary(kind => kind, _ => 0);
        var draws = cast.ToDictionary(kind => kind, _ => 0);

        foreach (var match in matches)
        {
            totals[match.FirstStrategy] += match.FirstTotal;
            totals[match.SecondStrategy] += match.SecondTotal;

            if (match.FirstWon)
            {
                wins[match.FirstStrategy]++;
                losses[match.SecondStrategy]++;
            }
            else if (match.SecondWon)
            {
                wins[match.SecondStrategy]++;
                losses[match.FirstStrategy]++;
            }
            else
            {
                draws[match.FirstStrategy]++;
                draws[match.SecondStrategy]++;
            }
        }

        var baseOrder = cast.Select((kind, index) => (kind, index)).ToDictionary(x => x.kind, x => x.index);
        var ordered = cast
            .OrderByDescending(kind => totals[kind])
            .ThenBy(kind => baseOrder[kind])
            .ToList();

        var standings = ordered
            .Select((kind, index) => new Standing(
                index + 1,
                kind,
                totals[kind],
                wins[kind],
                losses[kind],
                draws[kind]))
            .ToList();

        return new TournamentResult(schedule, matches, standings, standings[0].Strategy);
    }
}
