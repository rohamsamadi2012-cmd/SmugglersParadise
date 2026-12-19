using SmugglersParadise.Game;
using SmugglersParadise.Services;

namespace SmugglersParadise;

public sealed class RepeatedRoutePage : GamePageBase
{
    private static readonly StrategyKind[] Contacts =
    [
        StrategyKind.Copycat,
        StrategyKind.AlwaysCheat,
        StrategyKind.AlwaysCooperate,
        StrategyKind.Grudger,
        StrategyKind.Detective
    ];

    private readonly Random _rng = new(20261218);
    private int _contactIndex;
    private int _hiddenEnd;
    private StrategyPlayer _partner = null!;
    private readonly List<Move> _playerMoves = new();
    private readonly List<Move> _partnerMoves = new();
    private int _playerTotal;
    private int _partnerTotal;
    private int _contactPlayerScore;
    private int _contactPartnerScore;
    private bool _roundResolved;
    private bool _contactFinished;

    private readonly Label _contactLabel;
    private readonly Label _roundLabel;
    private readonly Label _scoreLabel;
    private readonly Label _contactScoreLabel;
    private readonly VerticalStackLayout _historyList;
    private readonly VerticalStackLayout _moveStack;
    private readonly Button _fairButton;
    private readonly Button _cheatButton;
    private readonly Button _nextButton;
    private readonly Border _outcomeCard;
    private readonly Label _outcomeTitle;
    private readonly Label _outcomeText;
    private readonly Border _revealCard;
    private readonly Label _revealTitle;
    private readonly Label _revealRule;
    private readonly Label _revealLesson;
    private readonly VerticalStackLayout _playPanel;
    private readonly VerticalStackLayout _summaryPanel;
    private readonly Label _summaryTitle;
    private readonly Label _summaryScore;
    private readonly Label _summaryText;
    private readonly Label _summaryLesson;

    public RepeatedRoutePage()
        : base("JOB 02 OF 04", "The Regular Route", "Five contacts. Each route lasts 3 to 7 rounds. You will not know the last round until it arrives.")
    {
        var intro = new VerticalStackLayout { Spacing = 8 };
        intro.Add(Ui.Body(
            "Each round, choose Go fair or Cheat. The contact chooses at the same time. The route can end after any round, so every round may be the one that matters next.",
            C, 14));
        intro.Add(Ui.Body(
            "You meet each contact once. Their name stays hidden until the route ends.",
            C, 13, C.Muted));
        Root.Add(Ui.Card(intro, C));

        _playPanel = new VerticalStackLayout { Spacing = 14 };

        _contactLabel = Ui.Overline("CONTACT 1 OF 5 · UNKNOWN", C);
        _roundLabel = Ui.Title("Round 1", C, 24);
        _scoreLabel = Ui.Body(string.Empty, C, 16, C.Text, true);
        _contactScoreLabel = Ui.Body(string.Empty, C, 12, C.Muted);

        var statusContent = new VerticalStackLayout { Spacing = 4 };
        statusContent.Add(_contactLabel);
        statusContent.Add(_roundLabel);
        statusContent.Add(_scoreLabel);
        statusContent.Add(_contactScoreLabel);
        _playPanel.Add(Ui.Card(statusContent, C));

        _historyList = new VerticalStackLayout { Spacing = 8 };
        var historyContent = new VerticalStackLayout { Spacing = 8 };
        historyContent.Add(Ui.Overline("ROUTE LOG", C));
        historyContent.Add(_historyList);
        _playPanel.Add(Ui.Card(historyContent, C));

        _fairButton = Ui.FairButton("Go fair — put 1 coin in the drop", C);
        _fairButton.Clicked += (_, _) => PlayRound(Move.Fair);
        _cheatButton = Ui.CheatButton("Cheat — keep your coin", C);
        _cheatButton.Clicked += (_, _) => PlayRound(Move.Cheat);
        _moveStack = new VerticalStackLayout { Spacing = 10 };
        _moveStack.Add(_fairButton);
        _moveStack.Add(_cheatButton);
        _playPanel.Add(_moveStack);

        _outcomeTitle = Ui.Body(string.Empty, C, 16, C.Text, true);
        _outcomeText = Ui.Body(string.Empty, C, 14);
        var outcomeContent = new VerticalStackLayout { Spacing = 6 };
        outcomeContent.Add(_outcomeTitle);
        outcomeContent.Add(_outcomeText);
        _outcomeCard = Ui.Card(outcomeContent, C, C.PanelAlt);
        _outcomeCard.IsVisible = false;
        _playPanel.Add(_outcomeCard);

        _revealTitle = Ui.Body(string.Empty, C, 17, C.Text, true);
        _revealRule = Ui.Body(string.Empty, C, 14);
        _revealLesson = Ui.Body(string.Empty, C, 13, C.Muted);
        var revealContent = new VerticalStackLayout { Spacing = 6 };
        revealContent.Add(Ui.Overline("CONTACT REVEALED", C));
        revealContent.Add(_revealTitle);
        revealContent.Add(_revealRule);
        revealContent.Add(_revealLesson);
        _revealCard = Ui.Card(revealContent, C);
        _revealCard.IsVisible = false;
        _playPanel.Add(_revealCard);

        _nextButton = Ui.PrimaryButton("Next round →", C);
        _nextButton.Clicked += OnNextClicked;
        _nextButton.IsVisible = false;
        _playPanel.Add(_nextButton);

        Root.Add(_playPanel);

        _summaryPanel = new VerticalStackLayout { Spacing = 14 };
        _summaryTitle = Ui.Title(string.Empty, C, 24);
        _summaryScore = Ui.Body(string.Empty, C, 17, C.Text, true);
        _summaryText = Ui.Body(string.Empty, C, 14);
        _summaryLesson = Ui.Body(
            "In a repeated game, the best move depends on what comes next. Copycat starts fair, rewards fair play, and punishes cheating at once. It is nice, but not naive.",
            C, 14, C.Muted);

        var againButton = Ui.SecondaryButton("Play the route again", C);
        againButton.Clicked += (_, _) => ResetRoute();
        var nextJobButton = Ui.PrimaryButton("Next job: The Smugglers' Tournament →", C);
        nextJobButton.Clicked += async (_, _) => await PushPageAsync(new TournamentPage());

        var summaryContent = new VerticalStackLayout { Spacing = 10 };
        summaryContent.Add(Ui.Overline("ROUTE COMPLETE", C));
        summaryContent.Add(_summaryTitle);
        summaryContent.Add(_summaryScore);
        summaryContent.Add(_summaryText);
        summaryContent.Add(_summaryLesson);
        summaryContent.Add(nextJobButton);
        summaryContent.Add(againButton);
        _summaryPanel.Add(Ui.Card(summaryContent, C));
        _summaryPanel.IsVisible = false;
        Root.Add(_summaryPanel);

        StartContact();
    }

    private void StartContact()
    {
        _partner = new StrategyPlayer(Contacts[_contactIndex], _rng);
        _hiddenEnd = _rng.Next(3, 8);
        _playerMoves.Clear();
        _partnerMoves.Clear();
        _contactPlayerScore = 0;
        _contactPartnerScore = 0;
        _roundResolved = false;
        _contactFinished = false;

        _contactLabel.Text = Loc.F("CONTACT {0} OF {1} · UNKNOWN", _contactIndex + 1, Contacts.Length);
        _outcomeCard.IsVisible = false;
        _revealCard.IsVisible = false;
        _nextButton.IsVisible = false;
        _moveStack.IsVisible = true;
        _fairButton.IsEnabled = true;
        _cheatButton.IsEnabled = true;

        UpdateStatus();
        RebuildHistory();
    }

    private void PlayRound(Move playerMove)
    {
        if (_roundResolved || _contactFinished)
        {
            return;
        }

        Move partnerMove = _partner.ChooseMove(_partnerMoves, _playerMoves);
        (int you, int them) = PayoffRules.Classic.Score(playerMove, partnerMove);

        _playerMoves.Add(playerMove);
        _partnerMoves.Add(partnerMove);
        _playerTotal += you;
        _partnerTotal += them;
        _contactPlayerScore += you;
        _contactPartnerScore += them;

        _roundResolved = true;
        _contactFinished = _playerMoves.Count >= _hiddenEnd;

        _moveStack.IsVisible = false;
        _outcomeTitle.Text = Loc.F(
            "Round {0}: you went {1}, they went {2}.",
            _playerMoves.Count,
            Loc.MoveWord(playerMove),
            Loc.MoveWord(partnerMove));
        string reason = you > them
            ? "You won this round."
            : you < them
                ? "They won this round."
                : you > 0
                    ? "Both gained this round."
                    : "Nobody gained this round.";
        _outcomeText.Text =
            Loc.F("You {0} · Contact {1}. {2}", Ui.Signed(you), Ui.Signed(them), Loc.T(reason));
        Motion.Show(_outcomeCard, 10, 0.98, 220);

        RebuildHistory();
        UpdateStatus();

        if (_contactFinished)
        {
            ShowReveal();
            _nextButton.Text = Loc.T(_contactIndex == Contacts.Length - 1
                ? "Finish the route →"
                : "Meet the next contact →");
        }
        else
        {
            _nextButton.Text = Loc.T("Next round →");
        }

        Motion.Show(_nextButton, 8, 1, 200);
    }

    private void OnNextClicked(object? sender, EventArgs e)
    {
        if (!_roundResolved)
        {
            return;
        }

        if (_contactFinished)
        {
            if (_contactIndex == Contacts.Length - 1)
            {
                ShowSummary();
                return;
            }

            _contactIndex++;
            StartContact();
            return;
        }

        _roundResolved = false;
        _outcomeCard.IsVisible = false;
        _nextButton.IsVisible = false;
        _moveStack.IsVisible = true;
        _fairButton.IsEnabled = true;
        _cheatButton.IsEnabled = true;
        UpdateStatus();
    }

    private void UpdateStatus()
    {
        _roundLabel.Text = _contactFinished
            ? Loc.F("Route ended after {0} rounds", _playerMoves.Count)
            : Loc.F("Round {0}", _playerMoves.Count + 1);
        _scoreLabel.Text = Loc.F("Your coins: {0}   ·   Contact coins: {1}", _playerTotal, _partnerTotal);
        _contactScoreLabel.Text = Loc.F(
            "This contact — you {0} · them {1}",
            Ui.Signed(_contactPlayerScore),
            Ui.Signed(_contactPartnerScore));
    }

    private void RebuildHistory()
    {
        _historyList.Clear();

        if (_playerMoves.Count == 0)
        {
            _historyList.Add(Ui.Body("No rounds yet. The first move is yours.", C, 13, C.Muted));
            return;
        }

        for (int i = 0; i < _playerMoves.Count; i++)
        {
            Move youMove = _playerMoves[i];
            Move themMove = _partnerMoves[i];
            (int youScore, _) = PayoffRules.Classic.Score(youMove, themMove);

            var row = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Auto),
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto)
                },
                ColumnSpacing = 8
            };

            var round = Ui.Body(Loc.F("R{0}", i + 1), C, 12, C.Muted, true);
            round.VerticalOptions = LayoutOptions.Center;
            row.Add(round);

            var youBadge = Ui.Pill(
                Loc.F("You: {0}", Loc.MoveWord(youMove)),
                youMove == Move.Fair ? C.FairSoft : C.CheatSoft,
                youMove == Move.Fair ? C.Fair : C.Cheat);
            Grid.SetColumn(youBadge, 1);
            row.Add(youBadge);

            var themBadge = Ui.Pill(
                Loc.F("Them: {0}", Loc.MoveWord(themMove)),
                themMove == Move.Fair ? C.FairSoft : C.CheatSoft,
                themMove == Move.Fair ? C.Fair : C.Cheat);
            Grid.SetColumn(themBadge, 2);
            row.Add(themBadge);

            var delta = Ui.Body(Ui.Signed(youScore), C, 14, youScore >= 0 ? C.Fair : C.Cheat, true);
            delta.VerticalOptions = LayoutOptions.Center;
            Grid.SetColumn(delta, 3);
            row.Add(delta);

            _historyList.Add(row);
        }

        if (_historyList.Children.LastOrDefault() is VisualElement last)
        {
            Motion.Show(last, 8, 1, 200);
        }
    }

    private void ShowReveal()
    {
        StrategyInfo info = Loc.Strategy(StrategyCatalog.Get(_partner.Kind));
        _contactLabel.Text = Loc.F(
            "CONTACT {0} OF {1} · {2}",
            _contactIndex + 1,
            Contacts.Length,
            info.Name.ToUpperInvariant());
        _revealTitle.Text = Loc.F("{0} — {1}", info.Name, info.Alias);
        _revealTitle.TextColor = Ui.Hex(StrategyCatalog.Get(_partner.Kind).Accent);
        _revealRule.Text = info.Rule + "\n" + ContactOutcomeLine(_partner.Kind);
        _revealLesson.Text = info.Lesson;
        Motion.Show(_revealCard, 12);
    }

    private string ContactOutcomeLine(StrategyKind kind)
    {
        int cheats = _playerMoves.Count(move => move == Move.Cheat);
        int fairs = _playerMoves.Count - cheats;

        return kind switch
        {
            StrategyKind.Copycat => cheats == 0
                ? Loc.T("You never cheated, so it stayed fair.")
                : cheats == 1
                    ? Loc.T("You cheated once, so it cheated you back.")
                    : Loc.F("You cheated {0} times, so it cheated you back.", cheats),
            StrategyKind.AlwaysCheat => Loc.T("It cheated in every round. Each fair move you made lost 1 coin."),
            StrategyKind.AlwaysCooperate => fairs == 1
                ? Loc.T("It went fair in every round. You went fair once.")
                : Loc.F("It went fair in every round. You went fair {0} times.", fairs),
            StrategyKind.Grudger => cheats == 0
                ? Loc.T("You never cheated, so it stayed fair.")
                : Loc.T("You cheated once, so it never forgave you."),
            StrategyKind.Detective => cheats == 0
                ? Loc.T("You never cheated it, so it kept cheating you.")
                : Loc.T("You cheated it, so it copied you from then on."),
            _ => string.Empty
        };
    }

    private void ShowSummary()
    {
        _playPanel.IsVisible = false;
        Motion.Show(_summaryPanel, 14);

        _summaryScore.Text = Loc.F(
            "Your total: {0} coins   ·   Contacts: {1} coins",
            _playerTotal,
            _partnerTotal);

        if (_playerTotal >= 55)
        {
            _summaryTitle.Text = Loc.T("Port legend.");
            _summaryText.Text = Loc.T("You found win-wins and kept them. You played fair with fair contacts and did not let cheaters profit.");
        }
        else if (_playerTotal >= 35)
        {
            _summaryTitle.Text = Loc.T("Sharp trader.");
            _summaryText.Text = Loc.T("You built fair routes and cut off contacts who cheated.");
        }
        else if (_playerTotal >= 15)
        {
            _summaryTitle.Text = Loc.T("Steady hand.");
            _summaryText.Text = Loc.T("You made gains and paid for a few lessons.");
        }
        else if (_playerTotal >= 0)
        {
            _summaryTitle.Text = Loc.T("You survived the route.");
            _summaryText.Text = Loc.T("Look at the rounds where you lost coins, and ask what you could change next time.");
        }
        else
        {
            _summaryTitle.Text = Loc.T("The route took your coins.");
            _summaryText.Text = Loc.T("Cheating is safe in a one-time deal, but it burns a repeated partner.");
        }

        GameProgress.Complete(2);
    }

    private void ResetRoute()
    {
        _summaryPanel.IsVisible = false;
        _playPanel.IsVisible = true;
        Motion.Show(_playPanel, 8, 1, 220);
        _contactIndex = 0;
        _playerTotal = 0;
        _partnerTotal = 0;
        StartContact();
    }
}
