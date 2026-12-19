namespace SmugglersParadise.Game;

/// <summary>What a rival can see when it picks its next move.</summary>
public sealed record AiView(
    IReadOnlyList<Move> Own,
    IReadOnlyList<Move> Opp,
    int OwnScore,
    int OppScore,
    int TotalRounds)
{
    public int Round => Opp.Count;
}

public sealed record AiRival(
    string Id,
    string Name,
    string Epithet,
    string Blurb,
    string Rule,
    string Lesson,
    string Accent,
    int Rounds,
    string FairQuote,
    string CheatQuote,
    string EndWinQuote,
    string EndLoseQuote,
    Func<AiView, Move> Brain)
{
    public Move ChooseMove(AiView view) => Brain(view);
}

public static class AiCatalog
{
    public const int DefaultRounds = 8;

    public static IReadOnlyList<AiRival> All { get; } =
    [
        new(
            "darya",
            "Darya",
            "The Mirror with a Grudge",
            "A calm trader who answers kindness with kindness and betrayal with betrayal.",
            "Starts fair. Copies your last move. If you cheat her twice in total, she cheats forever.",
            "Fair play keeps her fair. Two cheats close the door for good.",
            "#167F63",
            DefaultRounds,
            "Fair trade. I like that.",
            "You cheated me. Now I answer the same way.",
            "You played fair enough. The mirror is kind to you.",
            "You cheated twice. I never opened the door again.",
            view => view.Opp.Count(move => move == Move.Cheat) >= 2
                ? Move.Cheat
                : view.Round == 0 ? Move.Fair : view.Opp[^1]),
        new(
            "rostam",
            "Rostam",
            "The Forgiving Giant",
            "A giant with a short memory for anger and a long memory for fair deals.",
            "Starts fair. Cheats back once after each cheat, then returns to fair.",
            "He gives you a way back. A grudge with an end lets a fair route start again.",
            "#8A5A12",
            DefaultRounds,
            "Good. Let us keep the coins moving.",
            "That was low. I will take one back, then we forget it.",
            "You stayed honest and won. Rostam respects that.",
            "You took too much. Rostam does not forget twice.",
            view =>
            {
                if (view.Round == 0)
                {
                    return Move.Fair;
                }

                if (view.Own[^1] == Move.Cheat)
                {
                    return Move.Fair;
                }

                return view.Opp[^1] == Move.Cheat ? Move.Cheat : Move.Fair;
            }),
        new(
            "bahram",
            "Officer Bahram",
            "The Inspector",
            "A port officer who checks your papers before he decides who you are.",
            "Tests you first: fair, cheat, fair, fair. If you cheated in those rounds, he copies you. If not, he cheats you for the rest of the match.",
            "He tests first, then settles. Trust him early and he takes the last coins.",
            "#6540A8",
            DefaultRounds,
            "Good. My notes say you can be trusted.",
            "I am writing this down.",
            "You played fair in the test. The officer took the rest.",
            "You cheated during the test. He only copied you after that.",
            view =>
            {
                int round = view.Round;
                if (round == 0) return Move.Fair;
                if (round == 1) return Move.Cheat;
                if (round <= 3) return Move.Fair;
                bool cheatedEarly = view.Opp.Take(4).Any(move => move == Move.Cheat);
                return cheatedEarly ? view.Opp[^1] : Move.Cheat;
            }),
        new(
            "narges",
            "Narges",
            "The Score Chaser",
            "A merchant who watches the coin count, not your face.",
            "Plays fair while she is level or ahead. When she falls behind on coins, she cheats until she is level again.",
            "She only cheats when she is losing. Keep the score close and she stays fair.",
            "#2C5CC5",
            DefaultRounds,
            "Still even. Fair is fine with me.",
            "You are ahead. I want my coins back.",
            "The count says I am ahead. Good match.",
            "You kept the count close. Well played.",
            view =>
            {
                if (view.Round == 0)
                {
                    return Move.Fair;
                }

                return view.OwnScore < view.OppScore ? Move.Cheat : Move.Fair;
            }),
        new(
            "kian",
            "Magician Kian",
            "The Last-Three Trick",
            "A showman who reads your habits and hides his trick in plain sight.",
            "Opens fair, fair, cheat. After that, he plays whatever you played most in your last three rounds.",
            "He copies your habit, not your last move. Mix your moves and he cannot read you.",
            "#237A9A",
            DefaultRounds,
            "Aha. You are hard to read.",
            "A new trick? I will remember it.",
            "I read your pattern. The trick worked.",
            "You mixed your moves. I could not read you.",
            view =>
            {
                if (view.Round == 0) return Move.Fair;
                if (view.Round == 1) return Move.Fair;
                if (view.Round == 2) return Move.Cheat;
                var lastThree = view.Opp.TakeLast(3).ToList();
                int cheats = lastThree.Count(move => move == Move.Cheat);
                return cheats >= 2 ? Move.Cheat : Move.Fair;
            }),
        new(
            "shirin",
            "Queen Shirin",
            "The Queen of the Final Round",
            "A regal host who smiles through dinner and takes the last toast.",
            "Plays fair every round, except the last two. If you cheat her, she cheats you back the next round.",
            "She keeps the peace, then takes the end. With a known ending, trust breaks at the close.",
            "#A95712",
            DefaultRounds,
            "How lovely. Fair trade suits us both.",
            "You tried to trick the queen. I do not forget.",
            "The queen keeps the last coin.",
            "You saw my ending coming. Clever.",
            view =>
            {
                if (view.Round >= view.TotalRounds - 2)
                {
                    return Move.Cheat;
                }

                if (view.Round > 0 && view.Opp[^1] == Move.Cheat)
                {
                    return Move.Cheat;
                }

                return Move.Fair;
            })
    ];

    public static AiRival Get(string id) => All.First(rival => rival.Id == id);
}
