namespace SmugglersParadise.Game;

public enum StrategyKind
{
    Copycat,
    AlwaysCheat,
    AlwaysCooperate,
    Grudger,
    Detective,
    Copykitten,
    Simpleton,
    Random
}

public sealed record StrategyInfo(
    StrategyKind Kind,
    string Name,
    string Alias,
    string Rule,
    string Lesson,
    string Accent);

public static class StrategyCatalog
{
    private static readonly IReadOnlyDictionary<StrategyKind, StrategyInfo> InfoByKind =
        new Dictionary<StrategyKind, StrategyInfo>
        {
            [StrategyKind.Copycat] = new(
                StrategyKind.Copycat,
                "Copycat",
                "The Mirror Runner",
                "Starts fair. Then copies your last move.",
                "Nice, but not naive. It rewards fair play and punishes cheating at once.",
                "#167F63"),
            [StrategyKind.AlwaysCheat] = new(
                StrategyKind.AlwaysCheat,
                "Always Cheat",
                "The Dockside Pirate",
                "Cheats every round.",
                "It beats saints and loses to mirrors. With no trust, nobody creates new coins.",
                "#B8322A"),
            [StrategyKind.AlwaysCooperate] = new(
                StrategyKind.AlwaysCooperate,
                "Always Cooperate",
                "The True Believer",
                "Goes fair every round.",
                "Generous, but easy to exploit. It keeps a fair port alive only while no cheaters appear.",
                "#2C5CC5"),
            [StrategyKind.Grudger] = new(
                StrategyKind.Grudger,
                "Grudger",
                "The Old Grudge",
                "Starts fair. After one cheat, it cheats forever.",
                "Fair until hurt, then closed for good. One cheat can end a long friendship.",
                "#8A5A12"),
            [StrategyKind.Detective] = new(
                StrategyKind.Detective,
                "Detective",
                "The Inspector",
                "Opens Fair, Cheat, Fair, Fair. If you ever cheat, it copies you. If you never cheat, it cheats you.",
                "It tests you first. Cheat it, and it mirrors you. Never cheat it, and it takes advantage.",
                "#6540A8"),
            [StrategyKind.Copykitten] = new(
                StrategyKind.Copykitten,
                "Copykitten",
                "The Forgiving Fox",
                "Starts fair. Cheats back only after you cheat it twice in a row.",
                "It forgives one cheat in a row. When mistakes are common, that mercy helps.",
                "#A95712"),
            [StrategyKind.Simpleton] = new(
                StrategyKind.Simpleton,
                "Simpleton",
                "The Lucky Drunk",
                "Starts fair. If you went fair, it repeats its last move. If you cheated, it flips its last move.",
                "It repeats a winning move and flips a losing one. Simple, and strong in a messy port.",
                "#237A9A"),
            [StrategyKind.Random] = new(
                StrategyKind.Random,
                "Random",
                "The Dice Thrower",
                "Goes fair or cheats at random, 50/50.",
                "No plan and no memory. It makes noise, not trust.",
                "#566573")
        };

    public static IReadOnlyList<StrategyInfo> All { get; } =
    [
        InfoByKind[StrategyKind.Copycat],
        InfoByKind[StrategyKind.AlwaysCheat],
        InfoByKind[StrategyKind.AlwaysCooperate],
        InfoByKind[StrategyKind.Grudger],
        InfoByKind[StrategyKind.Detective],
        InfoByKind[StrategyKind.Copykitten],
        InfoByKind[StrategyKind.Simpleton],
        InfoByKind[StrategyKind.Random]
    ];

    public static StrategyInfo Get(StrategyKind kind) => InfoByKind[kind];
}
