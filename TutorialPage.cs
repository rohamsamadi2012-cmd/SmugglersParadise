using SmugglersParadise.Game;
using SmugglersParadise.Services;

namespace SmugglersParadise;

public sealed class TutorialPage : ContentPage
{
    private readonly VerticalStackLayout _root;
    private bool _entrancePlayed;

    public TutorialPage()
    {
        var c = Palettes.Current;
        BackgroundColor = Ui.Hex(c.PageBg);
        FlowDirection = Loc.Dir;
        Shell.SetNavBarIsVisible(this, false);

        var root = new VerticalStackLayout
        {
            Spacing = 16,
            Padding = new Thickness(20, 12, 20, 36),
            HorizontalOptions = LayoutOptions.Center
        };

        var back = Ui.GhostButton("← Back to port", c);
        back.Clicked += async (_, _) => await Navigation.PopAsync();
        root.Add(back);

        root.Add(Ui.Overline("FIELD MANUAL", c));
        root.Add(Ui.Title("The Smuggler's Code", c, Loc.IsFa ? 32 : 34));
        root.Add(Ui.Body("How the game works, and what game theory says about trust.", c, 15, c.Muted));

        root.Add(BuildPayoffCard(c));
        root.Add(BuildRepeatedCard(c));
        root.Add(BuildCrewsSection(c));
        root.Add(BuildLessonCard(c));

        var bottomBack = Ui.PrimaryButton("Back to port", c);
        bottomBack.Clicked += async (_, _) => await Navigation.PopAsync();
        root.Add(bottomBack);

        var scroll = new ScrollView { Content = root };
        scroll.SizeChanged += (_, _) =>
        {
            if (scroll.Width > 0)
            {
                root.WidthRequest = Math.Min(760, Math.Max(280, scroll.Width - 8));
            }
        };
        Content = scroll;
        _root = root;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_entrancePlayed)
        {
            return;
        }

        _entrancePlayed = true;
        Dispatcher.Dispatch(() => Motion.StaggerIn(_root.Children, 45, 18, 300));
    }

    private static View BuildPayoffCard(ThemeColors c)
    {
        var content = new VerticalStackLayout { Spacing = 12 };
        content.Add(Ui.Title("1 · One deal", c, Loc.IsFa ? 22 : 21));
        content.Add(Ui.Body(
            "You each have 1 coin. Go fair and you put your coin in the shared drop. Cheat and you keep it. If you go fair, the other player receives 3 coins from the drop. If you cheat, you keep your coin and still receive 3 if they went fair.",
            c, 14));
        content.Add(Ui.Body("Coins you each gain or lose in one round:", c, 12, c.Muted));

        var table = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(new GridLength(1.15, GridUnitType.Star)),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            },
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto)
            },
            ColumnSpacing = 6,
            RowSpacing = 6
        };

        var corner = Ui.Body("YOU / THEM", c, 12, c.Muted, true);
        corner.VerticalTextAlignment = TextAlignment.Center;
        table.Add(corner);

        table.Add(TableCell("They go fair", c, TableKind.Header), 0, 1);
        table.Add(TableCell("They cheat", c, TableKind.Header), 0, 2);
        table.Add(TableCell("You go fair", c, TableKind.Header), 1, 0);
        table.Add(TableCell("You +2\nThem +2", c, TableKind.Fair), 1, 1);
        table.Add(TableCell("You -1\nThem +3", c, TableKind.Cheat), 1, 2);
        table.Add(TableCell("You cheat", c, TableKind.Header), 2, 0);
        table.Add(TableCell("You +3\nThem -1", c, TableKind.Cheat), 2, 1);
        table.Add(TableCell("You 0\nThem 0", c, TableKind.Header), 2, 2);
        content.Add(table);

        content.Add(Ui.Body(
            "In a one-time deal, cheating is the safer move. If they go fair, cheating gives you +3 instead of +2. If they cheat, cheating gives you 0 instead of -1. Cheating scores 1 more coin in both cases. This is the Prisoner's Dilemma: what is best for each player alone leaves both worse off.",
            c, 14));
        return Ui.Card(content, c);
    }

    private enum TableKind
    {
        Header,
        Fair,
        Cheat
    }

    private static View TableCell(string text, ThemeColors c, TableKind kind)
    {
        string background = kind switch
        {
            TableKind.Fair => c.FairSoft,
            TableKind.Cheat => c.CheatSoft,
            _ => c.PanelAlt
        };

        var label = Ui.Body(text, c, kind == TableKind.Header ? 13 : 15, c.Text, true);
        label.HorizontalTextAlignment = TextAlignment.Center;
        label.VerticalTextAlignment = TextAlignment.Center;
        label.LineHeight = 1.35;

        return new Border
        {
            BackgroundColor = Ui.Hex(background),
            StrokeThickness = 0,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 10 },
            Padding = new Thickness(8, 10),
            Content = label
        };
    }

    private static View BuildRepeatedCard(ThemeColors c)
    {
        var content = new VerticalStackLayout { Spacing = 12 };
        content.Add(Ui.Title("2 · More than once", c, Loc.IsFa ? 22 : 21));
        content.Add(Ui.Body(
            "A repeated deal changes the choice. In Job 02 you meet five contacts. Each route lasts 3 to 7 rounds, and you do not know when it will end. What you do now changes what the contact does next.",
            c, 14));
        content.Add(PrincipleCard(
            "1 · REPEAT INTERACTIONS",
            "Trust needs a future. The same people must expect to meet again. When the last round is known, everyone has a reason to cheat at the end.",
            c));
        content.Add(PrincipleCard(
            "2 · POSSIBLE WIN-WINS",
            "Both going fair must create value (+2 each), not just move coins from one pocket to another. A game where only one side can gain is a zero-sum game. Trust cannot grow there.",
            c));
        content.Add(PrincipleCard(
            "3 · LOW MISCOMMUNICATION",
            "Accidents happen. A small chance of a mistake pays to forgive. Too many mistakes make every partner look like a cheater, and trust breaks down.",
            c));
        content.Add(Ui.Body(
            "Copycat sums this up: start fair, then copy the other player's last move. It is nice, but not naive. In the classic tournament, Copycat beats every other crew.",
            c, 14));
        return Ui.Card(content, c);
    }

    private static View PrincipleCard(string title, string text, ThemeColors c)
    {
        var stack = new VerticalStackLayout { Spacing = 4 };
        stack.Add(Ui.Overline(title, c));
        stack.Add(Ui.Body(text, c, 13));
        return Ui.Card(stack, c, c.PanelAlt, 14, 14);
    }

    private static View BuildCrewsSection(ThemeColors c)
    {
        var content = new VerticalStackLayout { Spacing = 10 };
        content.Add(Ui.Title("3 · Meet the crews", c, Loc.IsFa ? 22 : 21));
        content.Add(Ui.Body(
            "Each crew follows one fixed rule. You meet the first five on the Regular Route. All eight can appear in the evolution simulation.",
            c, 14, c.Muted));
        foreach (StrategyInfo info in StrategyCatalog.All)
        {
            content.Add(Ui.StrategyCard(info, c));
        }

        return content;
    }

    private static View BuildLessonCard(ThemeColors c)
    {
        var content = new VerticalStackLayout { Spacing = 10 };
        content.Add(Ui.Title("4 · The big lesson", c, Loc.IsFa ? 22 : 21));
        content.Add(Ui.Body("What the game is, defines what the players do.", c, 18, c.Gold, true));
        content.Add(Ui.Body(
            "Change the number of rounds, the reward for going fair together, or the level of mistakes, and the winning behavior changes. In the short run, the game shapes the players. In the long run, players can shape the game.",
            c, 14));
        content.Add(Ui.Body("Build relationships. Find win-wins. Communicate clearly.", c, 14, c.Text, true));
        content.Add(Ui.Body(
            "Rules and lessons adapted from The Evolution of Trust by Nicky Case (ncase.me/trust), which is based on Robert Axelrod's The Evolution of Cooperation. The original work is dedicated to the public domain.",
            c, 12, c.Muted));
        return Ui.Card(content, c);
    }
}
