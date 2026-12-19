using SmugglersParadise.Game;
using SmugglersParadise.Services;

namespace SmugglersParadise;

public sealed class TournamentPage : GamePageBase
{
    private readonly IReadOnlyList<StrategyKind> _cast = Tournament.ClassicCast;
    private readonly Dictionary<StrategyKind, Button> _betButtons = new();
    private readonly Border _betCard;
    private readonly Button _runButton;
    private readonly Label _betHint;
    private readonly Border _tournamentCard;
    private readonly Label _matchLabel;
    private readonly VerticalStackLayout _matchList;
    private readonly Button _nextMatchButton;
    private readonly Border _standingsCard;
    private readonly Label _resultTitle;
    private readonly Label _resultText;
    private readonly VerticalStackLayout _standingsList;

    private StrategyKind? _bet;
    private TournamentResult? _result;
    private int _revealed;

    public TournamentPage()
        : base("JOB 03 OF 04", "The Smugglers' Tournament", "Five crews. Each pair plays one 10-round match. Every coin adds to the crew's total. Who will finish first?")
    {
        var intro = new VerticalStackLayout { Spacing = 8 };
        intro.Add(Ui.Body(
            "Place your bet, then reveal the ten matches one by one. In the round list, F means fair and C means cheat. Each pair is one round: first crew / second crew.",
            C, 14));
        intro.Add(Ui.Body(
            "A crew's score is the sum of its coins from all four of its matches.",
            C, 13, C.Muted));
        Root.Add(Ui.Card(intro, C));

        // Bet card
        var betContent = new VerticalStackLayout { Spacing = 10 };
        betContent.Add(Ui.Overline("PLACE YOUR BET", C));
        betContent.Add(Ui.Body("Which crew will score the most coins in total?", C, 16, C.Text, true));

        foreach (StrategyKind kind in _cast)
        {
            StrategyInfo info = Loc.Strategy(StrategyCatalog.Get(kind));
            var button = Ui.SecondaryButton(Loc.F("{0} — {1}", info.Name, info.Alias), C);
            button.Clicked += (_, _) => SelectBet(kind);
            _betButtons[kind] = button;
            betContent.Add(button);
        }

        _betHint = Ui.Body("Pick one crew to unlock the tournament.", C, 13, C.Muted);
        betContent.Add(_betHint);

        _runButton = Ui.PrimaryButton("Run tournament", C);
        _runButton.IsEnabled = false;
        _runButton.Clicked += (_, _) => RunTournament();
        betContent.Add(_runButton);

        _betCard = Ui.Card(betContent, C);
        Root.Add(_betCard);

        // Tournament card
        _matchLabel = Ui.Title("Match 1 of 10", C, 22);
        var matchHint = Ui.Body("F = fair · C = cheat · first crew / second crew", C, 12, C.Muted);
        _matchList = new VerticalStackLayout { Spacing = 8 };
        _nextMatchButton = Ui.PrimaryButton("Reveal match 1 →", C);
        _nextMatchButton.Clicked += OnRevealClicked;

        var tournamentContent = new VerticalStackLayout { Spacing = 10 };
        tournamentContent.Add(_matchLabel);
        tournamentContent.Add(matchHint);
        tournamentContent.Add(_matchList);
        tournamentContent.Add(_nextMatchButton);
        _tournamentCard = Ui.Card(tournamentContent, C);
        _tournamentCard.IsVisible = false;
        Root.Add(_tournamentCard);

        // Standings card
        _resultTitle = Ui.Title(string.Empty, C, 22);
        _resultText = Ui.Body(string.Empty, C, 14);
        _standingsList = new VerticalStackLayout { Spacing = 8 };

        var againButton = Ui.SecondaryButton("Play again", C);
        againButton.Clicked += (_, _) => ResetTournament();
        var nextJobButton = Ui.PrimaryButton("Next job: Evolution of the Coast →", C);
        nextJobButton.Clicked += async (_, _) => await PushPageAsync(new EvolutionPage());

        var standingsContent = new VerticalStackLayout { Spacing = 10 };
        standingsContent.Add(Ui.Overline("FINAL STANDINGS", C));
        standingsContent.Add(_resultTitle);
        standingsContent.Add(_resultText);
        standingsContent.Add(_standingsList);
        standingsContent.Add(nextJobButton);
        standingsContent.Add(againButton);
        _standingsCard = Ui.Card(standingsContent, C);
        _standingsCard.IsVisible = false;
        Root.Add(_standingsCard);
    }

    private void SelectBet(StrategyKind kind)
    {
        _bet = kind;
        UpdateBetButtons();
        _runButton.IsEnabled = true;
        _betHint.Text = Loc.F("Your bet: {0}. Run the tournament when ready.", Loc.StrategyName(kind));
    }

    private void UpdateBetButtons()
    {
        foreach (var (kind, button) in _betButtons)
        {
            bool selected = _bet == kind;
            button.BackgroundColor = Ui.Hex(selected ? C.GoldButton : C.PanelAlt);
            button.TextColor = Ui.Hex(selected ? C.OnGold : C.Text);
            button.BorderColor = Ui.Hex(selected ? C.GoldButton : C.Border);
            button.BorderWidth = 1;
        }
    }

    private void RunTournament()
    {
        if (_bet is null)
        {
            return;
        }

        _result = Tournament.Run(_cast, 10, 0, PayoffRules.Classic, 1);
        _revealed = 0;
        _matchList.Clear();
        _betCard.IsVisible = false;
        UpdateMatchPrompt();
        Motion.Show(_tournamentCard, 12);
    }

    private void UpdateMatchPrompt()
    {
        if (_result is null)
        {
            return;
        }

        int total = _result.Schedule.Count;
        _matchLabel.Text = Loc.F("Match {0} of {1}", _revealed + 1, total);
        _nextMatchButton.Text = Loc.F("Reveal match {0} →", _revealed + 1);
        _nextMatchButton.IsEnabled = true;
    }

    private void OnRevealClicked(object? sender, EventArgs e)
    {
        if (_result is null || _revealed >= _result.Schedule.Count)
        {
            return;
        }

        ScheduledMatch schedule = _result.Schedule[_revealed];
        MatchResult match = _result.Matches[_revealed];
        Border row = BuildMatchRow(schedule, match);
        _matchList.Add(row);
        Motion.Show(row, 10, 0.98, 220);
        _revealed++;

        if (_revealed >= _result.Schedule.Count)
        {
            ShowStandings();
        }
        else
        {
            UpdateMatchPrompt();
        }
    }

    private Border BuildMatchRow(ScheduledMatch schedule, MatchResult match)
    {
        StrategyInfo first = Loc.Strategy(StrategyCatalog.Get(schedule.First));
        StrategyInfo second = Loc.Strategy(StrategyCatalog.Get(schedule.Second));

        var header = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 10
        };

        header.Add(Ui.Body(Loc.F("{0} vs {1}", first.Name, second.Name), C, 14, C.Text, true));

        var score = Ui.Body(
            Loc.F("{0} – {1}", match.FirstTotal, match.SecondTotal),
            C, 18, match.IsDraw ? C.Text : C.Gold, true);
        Grid.SetColumn(score, 1);
        header.Add(score);

        string rounds = string.Join(
            "  ",
            match.Rounds.Select(round =>
                $"{(round.FirstActual == Move.Fair ? "F" : "C")}/{(round.SecondActual == Move.Fair ? "F" : "C")}"));

        var content = new VerticalStackLayout { Spacing = 4 };
        content.Add(header);
        content.Add(Ui.Body(Loc.F("Rounds: {0}", rounds), C, 11, C.Muted));

        return Ui.Card(content, C, C.PanelAlt, 12, 14);
    }

    private void ShowStandings()
    {
        if (_result is null || _bet is null)
        {
            return;
        }

        _tournamentCard.IsVisible = false;
        _standingsList.Clear();

        foreach (Standing standing in _result.Standings)
        {
            StrategyInfo info = Loc.Strategy(StrategyCatalog.Get(standing.Strategy));
            bool isWinner = standing.Rank == 1;

            var row = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto)
                },
                ColumnSpacing = 10
            };

            var rank = Ui.Body(Loc.F("#{0}", standing.Rank), C, 14, isWinner ? C.Gold : C.Muted, true);
            rank.VerticalOptions = LayoutOptions.Center;
            row.Add(rank);

            var names = new VerticalStackLayout { Spacing = 1 };
            names.Add(Ui.Body(info.Name, C, 15, C.Text, true));
            names.Add(Ui.Body(
                Loc.F("{0} · {1}W {2}L {3}D", info.Alias, standing.Wins, standing.Losses, standing.Draws),
                C, 11, C.Muted));
            Grid.SetColumn(names, 1);
            row.Add(names);

            var score = Ui.Body(standing.Score.ToString(), C, 20, isWinner ? C.Gold : C.Text, true);
            score.VerticalOptions = LayoutOptions.Center;
            Grid.SetColumn(score, 2);
            row.Add(score);

            _standingsList.Add(Ui.Card(row, C, isWinner ? C.FairSoft : C.PanelAlt, 10, 14));
        }

        Motion.Show(_standingsCard, 12);
        Motion.StaggerIn(_standingsList.Children, 40, 10, 240);

        StrategyInfo winner = Loc.Strategy(StrategyCatalog.Get(_result.Winner));
        StrategyInfo bet = Loc.Strategy(StrategyCatalog.Get(_bet.Value));
        _resultTitle.Text = Loc.F("{0} wins the port.", winner.Name);
        _resultText.Text =
            Loc.F(_bet == _result.Winner ? "You bet on {0}. You called it." : "You bet on {0}. Not this time.", bet.Name) +
            " " +
            Loc.T("Copycat is nice, but not naive. It starts fair, rewards fair play, and punishes cheating at once. In a repeated game with the same crews, reciprocity wins.");

        GameProgress.Complete(3);
    }

    private void ResetTournament()
    {
        _bet = null;
        _result = null;
        _revealed = 0;
        _matchList.Clear();
        _standingsCard.IsVisible = false;
        _tournamentCard.IsVisible = false;
        Motion.Show(_betCard, 10, 1, 220);
        _runButton.IsEnabled = false;
        _betHint.Text = Loc.T("Pick one crew to unlock the tournament.");
        UpdateBetButtons();
    }
}
