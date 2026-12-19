namespace SmugglersParadise.Services;

/// <summary>Stores which of the four jobs the player has finished.</summary>
public static class GameProgress
{
    private const string CompletedKey = "completed_chapters";
    public const int TotalChapters = 4;

    public static HashSet<int> Completed
    {
        get
        {
            string raw = Preferences.Default.Get(CompletedKey, string.Empty);
            var result = new HashSet<int>();
            foreach (string part in raw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (int.TryParse(part, out int chapter) && chapter >= 1 && chapter <= TotalChapters)
                {
                    result.Add(chapter);
                }
            }

            return result;
        }
    }

    public static int CompletedCount => Completed.Count;

    public static bool AllCompleted => CompletedCount >= TotalChapters;

    public static bool IsCompleted(int chapter) => Completed.Contains(chapter);

    public static bool IsUnlocked(int chapter)
    {
        return chapter <= 1 || IsCompleted(chapter - 1) || IsCompleted(chapter);
    }

    public static void Complete(int chapter)
    {
        var completed = Completed;
        if (completed.Add(chapter))
        {
            Preferences.Default.Set(
                CompletedKey,
                string.Join(",", completed.OrderBy(number => number)));
        }
    }
}
