namespace SmugglersParadise.Services;

public static class ThemeService
{
    public static bool IsDarkMode
    {
        get
        {
            Application? app = Application.Current;
            AppTheme theme = app?.UserAppTheme ?? AppTheme.Unspecified;
            if (theme == AppTheme.Unspecified)
            {
                theme = app?.RequestedTheme ?? AppTheme.Unspecified;
            }

            return theme switch
            {
                AppTheme.Light => false,
                AppTheme.Dark => true,
                _ => true
            };
        }
    }

    public static string SavedTheme => Preferences.Default.Get("user_theme", "System Default");

    public static void ApplySaved()
    {
        string theme = SavedTheme;
        if (Application.Current is not null)
        {
            Application.Current.UserAppTheme = ToAppTheme(theme);
        }
    }

    public static void Apply(string theme)
    {
        Preferences.Default.Set("user_theme", theme);
        if (Application.Current is not null)
        {
            Application.Current.UserAppTheme = ToAppTheme(theme);
        }
    }

    private static AppTheme ToAppTheme(string theme)
    {
        return theme switch
        {
            "Light" => AppTheme.Light,
            "Dark" => AppTheme.Dark,
            _ => AppTheme.Unspecified
        };
    }
}
