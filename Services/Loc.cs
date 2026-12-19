using System.Globalization;
using SmugglersParadise.Game;

namespace SmugglersParadise.Services;

/// <summary>English text is the key. Persian text lives in the LocText files.</summary>
public static class Loc
{
    private static readonly Dictionary<string, string> Fa = Build();

    public static string Lang { get; private set; } = "en";

    public static bool IsFa => Lang == "fa";

    public static FlowDirection Dir => IsFa ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;

    public static void Load()
    {
        string saved = Preferences.Default.Get("user_lang", "en");
        Lang = saved == "fa" ? "fa" : "en";
    }

    public static void Set(string lang)
    {
        Lang = lang == "fa" ? "fa" : "en";
        Preferences.Default.Set("user_lang", Lang);
    }

    public static string Font(bool semibold)
    {
        if (IsFa)
        {
            return semibold ? "VazirmatnBold" : "VazirmatnRegular";
        }

        return semibold ? "OpenSansSemibold" : "OpenSansRegular";
    }

    public static string T(string en)
    {
        if (!IsFa || string.IsNullOrEmpty(en))
        {
            return en;
        }

        return Fa.TryGetValue(en, out string? fa) ? ToFaDigits(fa) : en;
    }

    public static string F(string template, params object?[] args)
    {
        string pattern = IsFa && Fa.TryGetValue(template, out string? fa) ? fa : template;
        string result = string.Format(CultureInfo.InvariantCulture, pattern, args);
        return IsFa ? ToFaDigits(result) : result;
    }

    public static string Digits(string text) => IsFa ? ToFaDigits(text) : text;

    public static string StrategyName(StrategyKind kind) => T(StrategyCatalog.Get(kind).Name);

    public static StrategyInfo Strategy(StrategyInfo raw)
    {
        if (!IsFa)
        {
            return raw;
        }

        return raw with
        {
            Name = T(raw.Name),
            Alias = T(raw.Alias),
            Rule = T(raw.Rule),
            Lesson = T(raw.Lesson)
        };
    }

    public static string MoveWord(Move move) => T(move == Move.Fair ? "fair" : "cheat");

    private static string ToFaDigits(string text)
    {
        var chars = text.ToCharArray();
        for (int i = 0; i < chars.Length; i++)
        {
            if (chars[i] >= '0' && chars[i] <= '9')
            {
                chars[i] = (char)('۰' + (chars[i] - '0'));
            }
        }

        return new string(chars);
    }

    private static Dictionary<string, string> Build()
    {
        var d = new Dictionary<string, string>(StringComparer.Ordinal);
        LocTextUi.Add(d);
        LocTextGame.Add(d);
        LocTextEvolution.Add(d);
        LocTextAi.Add(d);
        return d;
    }
}
