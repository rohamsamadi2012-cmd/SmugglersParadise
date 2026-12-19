namespace SmugglersParadise.Game;

public sealed record CrewCounts(
    int AlwaysCooperate = 0,
    int AlwaysCheat = 0,
    int Copycat = 0,
    int Grudger = 0,
    int Detective = 0,
    int Copykitten = 0,
    int Simpleton = 0,
    int Random = 0)
{
    public int Total =>
        AlwaysCooperate + AlwaysCheat + Copycat + Grudger + Detective + Copykitten + Simpleton + Random;

    public int Get(StrategyKind kind)
    {
        return kind switch
        {
            StrategyKind.AlwaysCooperate => AlwaysCooperate,
            StrategyKind.AlwaysCheat => AlwaysCheat,
            StrategyKind.Copycat => Copycat,
            StrategyKind.Grudger => Grudger,
            StrategyKind.Detective => Detective,
            StrategyKind.Copykitten => Copykitten,
            StrategyKind.Simpleton => Simpleton,
            StrategyKind.Random => Random,
            _ => 0
        };
    }

    public CrewCounts With(StrategyKind kind, int delta)
    {
        return kind switch
        {
            StrategyKind.AlwaysCooperate => this with { AlwaysCooperate = AlwaysCooperate + delta },
            StrategyKind.AlwaysCheat => this with { AlwaysCheat = AlwaysCheat + delta },
            StrategyKind.Copycat => this with { Copycat = Copycat + delta },
            StrategyKind.Grudger => this with { Grudger = Grudger + delta },
            StrategyKind.Detective => this with { Detective = Detective + delta },
            StrategyKind.Copykitten => this with { Copykitten = Copykitten + delta },
            StrategyKind.Simpleton => this with { Simpleton = Simpleton + delta },
            StrategyKind.Random => this with { Random = Random + delta },
            _ => this
        };
    }
}

public sealed record EvolutionSettings(
    int RoundsPerMatch,
    double Noise,
    int BothFair,
    int Generations,
    int EliminateCount,
    CrewCounts Start);

public sealed record GenerationSnapshot(
    int Generation,
    CrewCounts Before,
    CrewCounts After,
    IReadOnlyList<StrategyKind> Cloned,
    IReadOnlyList<StrategyKind> Removed,
    StrategyKind Champion,
    int ChampionAverage,
    StrategyKind? Dominant,
    string Insight);

public sealed record EvolutionResult(
    IReadOnlyList<GenerationSnapshot> Generations,
    CrewCounts FinalCounts,
    StrategyKind? FinalDominant,
    StrategyKind FinalLeader);

public sealed record EvolutionPreset(
    string Id,
    string ShortName,
    string Title,
    string Summary,
    string Lesson,
    EvolutionSettings Settings);

public static class EvolutionSimulator
{
    /// <summary>The eight crews that can appear in the evolution simulation.</summary>
    public static IReadOnlyList<StrategyKind> Tracked { get; } =
    [
        StrategyKind.AlwaysCooperate,
        StrategyKind.AlwaysCheat,
        StrategyKind.Copycat,
        StrategyKind.Copykitten,
        StrategyKind.Simpleton,
        StrategyKind.Grudger,
        StrategyKind.Detective,
        StrategyKind.Random
    ];

    public static EvolutionResult Run(EvolutionSettings settings, int seed = 2026)
    {
        if (settings.Generations < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(settings), "At least one generation is needed.");
        }

        var rng = new Random(seed);
        var rules = PayoffRules.Classic with { BothFair = settings.BothFair };
        var individuals = new List<Individual>();
        var nextId = 0;

        foreach (var kind in Tracked)
        {
            for (int i = 0; i < settings.Start.Get(kind); i++)
            {
                individuals.Add(new Individual(nextId++, kind));
            }
        }

        if (individuals.Count == 0)
        {
            throw new InvalidOperationException("The starting population is empty.");
        }

        var snapshots = new List<GenerationSnapshot>(settings.Generations);

        for (int generation = 1; generation <= settings.Generations; generation++)
        {
            CrewCounts before = CountOf(individuals);
            var scores = individuals.ToDictionary(individual => individual.Id, _ => 0);

            for (int i = 0; i < individuals.Count; i++)
            {
                for (int j = i + 1; j < individuals.Count; j++)
                {
                    var match = MatchSimulator.Play(
                        individuals[i].Kind,
                        individuals[j].Kind,
                        settings.RoundsPerMatch,
                        settings.Noise,
                        rules,
                        rng);

                    scores[individuals[i].Id] += match.FirstTotal;
                    scores[individuals[j].Id] += match.SecondTotal;
                }
            }

            var tieBreak = individuals.ToDictionary(individual => individual.Id, _ => rng.NextDouble());
            var ranked = individuals
                .OrderByDescending(individual => scores[individual.Id])
                .ThenBy(individual => tieBreak[individual.Id])
                .ToList();

            int replaceCount = Math.Min(settings.EliminateCount, Math.Max(0, individuals.Count / 2));
            var cloned = ranked.Take(replaceCount).ToList();
            var removed = ranked.TakeLast(replaceCount).ToList();
            var removedIds = removed.Select(individual => individual.Id).ToHashSet();

            var next = ranked.Where(individual => !removedIds.Contains(individual.Id)).ToList();
            foreach (var winner in cloned)
            {
                next.Add(new Individual(nextId++, winner.Kind));
            }

            CrewCounts after = CountOf(next);

            var averages = Tracked
                .Select((kind, index) => new
                {
                    Kind = kind,
                    Index = index,
                    Count = before.Get(kind),
                    Average = before.Get(kind) == 0
                        ? double.NegativeInfinity
                        : individuals.Where(individual => individual.Kind == kind)
                            .Average(individual => scores[individual.Id])
                })
                .Where(row => row.Count > 0)
                .OrderByDescending(row => row.Average)
                .ThenBy(row => row.Index)
                .ToList();

            StrategyKind champion = averages[0].Kind;
            int championAverage = (int)Math.Round(averages[0].Average, MidpointRounding.AwayFromZero);

            var dominantRows = Tracked
                .Select((kind, index) => new { Kind = kind, Index = index, Count = after.Get(kind) })
                .Where(row => row.Count * 2 > next.Count)
                .OrderByDescending(row => row.Count)
                .ThenBy(row => row.Index)
                .ToList();
            StrategyKind? dominant = dominantRows.Count > 0 ? dominantRows[0].Kind : null;

            string insight = BuildInsight(
                generation,
                champion,
                championAverage,
                dominant,
                before,
                after,
                next.Count,
                replaceCount);

            snapshots.Add(new GenerationSnapshot(
                generation,
                before,
                after,
                cloned.Select(individual => individual.Kind).ToList(),
                removed.Select(individual => individual.Kind).ToList(),
                champion,
                championAverage,
                dominant,
                insight));

            individuals = next;
        }

        CrewCounts finalCounts = CountOf(individuals);
        var dominantFinalRows = Tracked
            .Select((kind, index) => new { Kind = kind, Index = index, Count = finalCounts.Get(kind) })
            .Where(row => row.Count * 2 > individuals.Count)
            .OrderByDescending(row => row.Count)
            .ThenBy(row => row.Index)
            .ToList();
        StrategyKind? finalDominant = dominantFinalRows.Count > 0 ? dominantFinalRows[0].Kind : null;

        StrategyKind finalLeader = Tracked
            .Select((kind, index) => new { Kind = kind, Index = index, Count = finalCounts.Get(kind) })
            .OrderByDescending(row => row.Count)
            .ThenBy(row => row.Index)
            .First()
            .Kind;

        return new EvolutionResult(snapshots, finalCounts, finalDominant, finalLeader);
    }

    private static CrewCounts CountOf(IEnumerable<Individual> individuals)
    {
        var counts = new CrewCounts();
        foreach (var individual in individuals)
        {
            counts = counts.With(individual.Kind, 1);
        }

        return counts;
    }

    private static string BuildInsight(
        int generation,
        StrategyKind champion,
        int championAverage,
        StrategyKind? dominant,
        CrewCounts before,
        CrewCounts after,
        int population,
        int replaced)
    {
        string championName = StrategyCatalog.Get(champion).Name;

        if (dominant is StrategyKind leader && leader == champion)
        {
            int count = after.Get(leader);
            string leaderName = StrategyCatalog.Get(leader).Name;

            return count == population
                ? $"{leaderName} now runs the whole port."
                : $"{leaderName} holds {count} of {population} crews and leads the port.";
        }

        int beforeCount = before.Get(champion);
        int afterCount = after.Get(champion);

        if (afterCount > beforeCount)
        {
            return $"{championName} leads the tally at {championAverage} coins per crew and grows from {beforeCount} to {afterCount} crews.";
        }

        if (generation == 1)
        {
            return $"{championName} leads the first tally at {championAverage} coins per crew. The weakest {replaced} crews are replaced.";
        }

        return $"{championName} still leads the tally at {championAverage} coins per crew. The port is still shifting.";
    }

    private sealed record Individual(int Id, StrategyKind Kind);
}

public static class EvolutionLab
{
    private static readonly CrewCounts ClassicStart = new(AlwaysCooperate: 15, AlwaysCheat: 5, Copycat: 5);
    private static readonly CrewCounts DistrustStart = new(AlwaysCooperate: 23, AlwaysCheat: 1, Copycat: 1);
    private static readonly CrewCounts HostileStart = new(AlwaysCheat: 13, Copycat: 3, Copykitten: 3, Simpleton: 3, Random: 3);

    public static IReadOnlyList<EvolutionPreset> Presets { get; } =
    [
        new(
            "classic",
            "Classic",
            "Classic port",
            "10 rounds per match · both fair +2 · 0% mistakes · start: 15 Always Cooperate, 5 Always Cheat, 5 Copycat",
            "With 10 rounds, a real win-win, and no mistakes, fair reciprocity wins. Copycat is nice, but not naive.",
            new EvolutionSettings(10, 0.0, 2, 12, 5, ClassicStart)),
        new(
            "few",
            "Few meetings",
            "Few meetings",
            "1 round per match · both fair +2 · 0% mistakes · start: 23 Always Cooperate, 1 Always Cheat, 1 Copycat",
            "With only one round per match, cheating pays and trust cannot grow. Fewer repeat interactions mean more distrust.",
            new EvolutionSettings(1, 0.0, 2, 12, 5, DistrustStart)),
        new(
            "nowin",
            "No win-win",
            "No win-win",
            "10 rounds per match · both fair +1 · 0% mistakes · start: 23 Always Cooperate, 1 Always Cheat, 1 Copycat",
            "When going fair together pays only +1, cheating keeps a strong edge. Without a real win-win, trust cannot evolve.",
            new EvolutionSettings(10, 0.0, 1, 12, 5, DistrustStart)),
        new(
            "forgiving",
            "A little noise",
            "A little noise",
            "10 rounds · both fair +2 · 5% mistakes · start: 13 Always Cheat, 3 each of Copycat, Copykitten, Simpleton, Random",
            "A little miscommunication rewards forgiveness. Copykitten forgives one bad round, so it can rebuild a fair deal.",
            new EvolutionSettings(10, 0.05, 2, 12, 5, HostileStart)),
        new(
            "noisy",
            "Noisy port",
            "Noisy port",
            "10 rounds per match · both fair +2 · 20% mistakes · start: 23 Always Cooperate, 1 Always Cheat, 1 Copycat",
            "At 20% mistakes, fair crews often look like cheaters. Trust breaks down. Too much miscommunication breeds distrust.",
            new EvolutionSettings(10, 0.20, 2, 12, 5, DistrustStart))
    ];

    public static EvolutionResult Run(EvolutionPreset preset, int seed = 2026)
    {
        return EvolutionSimulator.Run(preset.Settings, seed);
    }
}
