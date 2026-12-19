using SmugglersParadise.Services;

namespace SmugglersParadise;

public sealed class MainPage : ContentPage
{
    private readonly ScrollView _scroll;
    private readonly VerticalStackLayout _root;
    private Label _progressLabel = null!;

    public MainPage()
    {
        Shell.SetNavBarIsVisible(this, false);
        _root = new VerticalStackLayout
        {
            Spacing = 18,
            Padding = new Thickness(22, 18, 22, 36),
            HorizontalOptions = LayoutOptions.Center
        };
        _scroll = new ScrollView { Content = _root };
        _scroll.SizeChanged += (_, _) =>
        {
            if (_scroll.Width > 0)
            {
                _root.WidthRequest = Math.Min(760, Math.Max(280, _scroll.Width - 8));
            }
        };
        Content = _scroll;
        BuildUi();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        RefreshProgress();
    }

    private void BuildUi()
    {
        var c = Palettes.Current;
        BackgroundColor = Ui.Hex(c.PageBg);
        FlowDirection = Loc.Dir;
        _root.Clear();

        _root.Add(BuildSettingsCard(c));

        var hero = new VerticalStackLayout { Spacing = 6 };
        hero.Add(Ui.Overline("A GAME ABOUT TRUST", c));
        hero.Add(Ui.Title("Smuggler's Paradise", c, Loc.IsFa ? 34 : 36));
        hero.Add(Ui.Body(
            "Four jobs in one lawless port. Learn when to go fair, when to cheat, and why trust grows.",
            c, 16, c.Muted));
        _root.Add(hero);

        _root.Add(BuildPayoffRow(c));

        _progressLabel = Ui.Body(string.Empty, c, 13, c.Muted);
        _root.Add(Ui.Card(_progressLabel, c, padding: 16, radius: 16));
        RefreshProgress();

        var buttons = new VerticalStackLayout { Spacing = 10 };
        var startButton = Ui.PrimaryButton("Start Game", c);
        startButton.Clicked += async (_, _) => await Navigation.PushAsync(new CampaignPage());
        var aiButton = Ui.PrimaryButton("Play against AI", c);
        aiButton.Clicked += async (_, _) => await Navigation.PushAsync(new VersusAiPage());
        var rulesButton = Ui.SecondaryButton("Game Rules", c);
        rulesButton.Clicked += async (_, _) => await Navigation.PushAsync(new TutorialPage());
        buttons.Add(startButton);
        buttons.Add(aiButton);
        buttons.Add(rulesButton);
        _root.Add(buttons);

        var credit = Ui.Body(
            "Inspired by The Evolution of Trust by Nicky Case (ncase.me/trust), which builds on Robert Axelrod's The Evolution of Cooperation. This is a themed adaptation for learning.",
            c, 12, c.Muted);
        _root.Add(credit);

        Motion.StaggerIn(_root.Children, 45, 18, 300);
    }

    private View BuildSettingsCard(ThemeColors c)
    {
        var content = new VerticalStackLayout { Spacing = 12 };

        // Theme row
        var themeRow = new VerticalStackLayout { Spacing = 6 };
        themeRow.Add(Ui.Overline("THEME", c));
        themeRow.Add(Ui.Picker(
            new[] { ("System Default", "System Default"), ("Light", "Light"), ("Dark", "Dark") },
            ThemeService.SavedTheme,
            theme =>
            {
                ThemeService.Apply(theme);
                BuildUi();
            },
            c));
        content.Add(themeRow);

        // Language row
        var languageRow = new VerticalStackLayout { Spacing = 6 };
        languageRow.Add(Ui.Overline("LANGUAGE", c));
        languageRow.Add(Ui.Picker(
            new[] { ("en", "English"), ("fa", "فارسی") },
            Loc.IsFa ? "fa" : "en",
            lang =>
            {
                Loc.Set(lang);
                if (Window is not null)
                {
                    Window.Title = Loc.T("Smuggler's Paradise");
                }

                BuildUi();
            },
            c));
        content.Add(languageRow);

        return Ui.Card(content, c, padding: 16, radius: 16);
    }

    private static View BuildPayoffRow(ThemeColors c)
    {
        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 8
        };

        grid.Add(PayoffTile("BOTH FAIR", "+2 each", c.Fair, c));
        var cheatTile = PayoffTile("CHEAT A FAIR DEAL", "+3 vs -1", c.Cheat, c);
        Grid.SetColumn(cheatTile, 1);
        grid.Add(cheatTile);
        var bothCheat = PayoffTile("BOTH CHEAT", "0 each", c.Muted, c);
        Grid.SetColumn(bothCheat, 2);
        grid.Add(bothCheat);
        return grid;
    }

    private static Border PayoffTile(string label, string value, string labelColor, ThemeColors c)
    {
        var stack = new VerticalStackLayout { Spacing = 2 };
        var overline = Ui.Overline(label, c);
        overline.TextColor = Ui.Hex(labelColor);
        overline.FontSize = Loc.IsFa ? 11 : 10;
        overline.CharacterSpacing = 0;
        stack.Add(overline);
        stack.Add(Ui.Title(value, c, 17));
        return Ui.Card(stack, c, padding: 10, radius: 14);
    }

    private void RefreshProgress()
    {
        if (_progressLabel is null)
        {
            return;
        }

        int done = GameProgress.CompletedCount;
        _progressLabel.Text = done == 0
            ? Loc.T("No jobs completed yet. Your first deal is waiting.")
            : done >= GameProgress.TotalChapters
                ? Loc.T("Campaign complete. All four jobs are done. Play any job again.")
                : Loc.F("{0} of {1} jobs completed.", done, GameProgress.TotalChapters);
    }
}
