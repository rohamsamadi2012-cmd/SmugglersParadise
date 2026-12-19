using Microsoft.Maui.Controls.Shapes;
using SmugglersParadise.Services;

namespace SmugglersParadise;

public sealed class CampaignPage : GamePageBase
{
    private readonly Label _progress;
    private readonly VerticalStackLayout _list;

    public CampaignPage()
        : base("THE PORT", "Choose your next job", "Each job teaches one part of the Smuggler's Code. Finish a job to unlock the next one.")
    {
        _progress = Ui.Body(string.Empty, C, 13, C.Muted);
        _list = new VerticalStackLayout { Spacing = 14 };
        Root.Add(_progress);
        Root.Add(_list);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        BuildList();
    }

    private void BuildList()
    {
        _list.Clear();
        int done = GameProgress.CompletedCount;
        _progress.Text = Loc.F("{0} of {1} jobs done.", done, GameProgress.TotalChapters);

        if (GameProgress.AllCompleted)
        {
            var banner = new VerticalStackLayout { Spacing = 4 };
            banner.Add(Ui.Overline("CAMPAIGN COMPLETE", C));
            banner.Add(Ui.Body(
                "You know the Smuggler's Code. Trust grows with repeat meetings, real win-wins, and clear signals.",
                C, 14, C.Text, true));
            _list.Add(Ui.Card(banner, C, C.FairSoft));
        }

        _list.Add(ChapterCard(
            1,
            "The One-Time Deal",
            "A stranger. One drop. No tomorrow.",
            "ONE-OFF GAME · DOMINANT STRATEGY",
            "Start job",
            () => new OneOffPage()));

        _list.Add(ChapterCard(
            2,
            "The Regular Route",
            "Five contacts. Hidden endings. Your move changes theirs.",
            "REPEATED GAME · RECIPROCITY",
            "Start job",
            () => new RepeatedRoutePage()));

        _list.Add(ChapterCard(
            3,
            "The Smugglers' Tournament",
            "Five crews. Every pair plays. Bet on the winner.",
            "ROUND ROBIN · COPYCAT'S EDGE",
            "Start job",
            () => new TournamentPage()));

        _list.Add(ChapterCard(
            4,
            "Evolution of the Coast",
            "Remove the weakest. Clone the strongest. Change the rules.",
            "EVOLUTION · THREE BARRIERS TO TRUST",
            "Start job",
            () => new EvolutionPage()));
    }

    private Border ChapterCard(
        int number,
        string title,
        string tagline,
        string skill,
        string callToAction,
        Func<Page> pageFactory)
    {
        bool completed = GameProgress.IsCompleted(number);
        bool unlocked = GameProgress.IsUnlocked(number);

        var content = new VerticalStackLayout { Spacing = 10 };

        var top = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 12
        };

        var badge = new Border
        {
            BackgroundColor = Ui.Hex(unlocked ? C.GoldButton : C.PanelAlt),
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 22 },
            WidthRequest = 44,
            HeightRequest = 44,
            VerticalOptions = LayoutOptions.Start,
            Content = new Label
            {
                Text = Loc.Digits(number.ToString("00")),
                FontFamily = Loc.Font(true),
                FontSize = 15,
                FontAttributes = FontAttributes.Bold,
                TextColor = Ui.Hex(unlocked ? C.OnGold : C.Muted),
                HorizontalTextAlignment = TextAlignment.Center,
                VerticalTextAlignment = TextAlignment.Center
            }
        };
        top.Add(badge);

        var titles = new VerticalStackLayout { Spacing = 3 };
        titles.Add(Ui.Body(title, C, 18, unlocked ? C.Text : C.Muted, true));
        titles.Add(Ui.Body(skill, C, 11, unlocked ? C.Gold : C.Muted, true));
        Grid.SetColumn(titles, 1);
        top.Add(titles);
        content.Add(top);

        content.Add(Ui.Body(tagline, C, 14, unlocked ? C.Text : C.Muted));

        var bottom = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 10
        };

        string status = completed ? "Completed" : unlocked ? "Open" : "Locked";
        var pill = Ui.Pill(
            status,
            completed ? C.FairSoft : C.PanelAlt,
            completed ? C.Fair : C.Muted);
        pill.VerticalOptions = LayoutOptions.Center;
        bottom.Add(pill);

        var button = unlocked
            ? Ui.PrimaryButton(completed ? "Play again" : callToAction, C)
            : Ui.SecondaryButton("Locked", C);
        button.WidthRequest = 150;
        button.HorizontalOptions = LayoutOptions.End;
        button.IsEnabled = unlocked;
        if (unlocked)
        {
            button.Clicked += async (_, _) => await PushPageAsync(pageFactory());
        }

        Grid.SetColumn(button, 1);
        bottom.Add(button);
        content.Add(bottom);

        return Ui.Card(content, C, unlocked ? C.Panel : C.PanelAlt);
    }
}
