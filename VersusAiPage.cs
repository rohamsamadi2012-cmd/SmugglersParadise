using SmugglersParadise.Game;
using SmugglersParadise.Services;

namespace SmugglersParadise;

public sealed class VersusAiPage : GamePageBase
{
    private readonly IReadOnlyList<AiRival> _rivals = AiCatalog.All;
    private readonly Dictionary<string, (Border Box, Label Title, Label Desc)> _rivalButtons = new();

    private readonly Border _selectCard;
    private readonly Border _ruleCard;
    private readonly Label _ruleHint;
    private readonly Button _startButton;

    private readonly Border _matchCard;
    private readonly Label _rivalLabel;
    private readonly Label _roundLabel;
    private readonly Label _scoreLabel;
    private readonly VerticalStackLayout _historyList;
    private readonly Button _fairButton;
    private readonly Button _cheatButton;
    private readonly VerticalStackLayout _moveStack;
    private readonly Border _outcomeCard;
    private readonly Label _outcomeTitle;
    private readonly Label _outcomeText;
    private readonly Button _nextButton;

    private readonly Border _summaryCard;
    private readonly Label _resultTitle;
    private readonly Label _resultScore;
    private readonly Label _resultQuote;
    private readonly Label _resultRule;
    private readonly Label _resultLesson;

    private AiRival? _rival;
    private readonly List<Move> _playerMoves = new();
    private readonly List<Move> _rivalMoves = new();
    private int _playerTotal;
    private int _rivalTotal;
    private bool _roundResolved;
    private bool _matchOver;

    public VersusAiPage()
        : base("SIDE GAME", "Play against AI", "Face one rival for 8 rounds. Watch how they move, then find the best answer.")
    {
        var intro = new VerticalStackLayout { Spacing = 8 };
        intro.Add(Ui.Body(
            "Each rival has a different rule and a different voice. Pick one, play the rounds, and read their rule when the match ends.",
            C, 14));
        intro.Add(Ui.Body(
            "The match has a known end: 8 rounds. Think about what that does to the last rounds.",
            C, 13, C.Muted));
        Root.Add(Ui.Card(intro, C));

        // Rival picker
        var selectContent = new VerticalStackLayout { Spacing = 10 };
        selectContent.Add(Ui.Overline("CHOOSE YOUR RIVAL", C));
        foreach (AiRival rival in _rivals)
        {
            AiRival captured = rival;
            var title = Ui.Body(Loc.F("{0} — {1}", Loc.T(rival.Name), Loc.T(rival.Epithet)), C, 15, C.Text, true);
            var desc = Ui.Body(Loc.T(rival.Blurb), C, 13, C.Muted);
            var option = new Border
            {
                BackgroundColor = Ui.Hex(C.PanelAlt),
                Stroke = Ui.Hex(C.Border),
                StrokeThickness = 1,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 14 },
                Padding = new Thickness(14, 12),
                Content = new VerticalStackLayout { Spacing = 4 }.With(title).With(desc)
            };
            var tap = new TapGestureRecognizer();
            tap.Tapped += (_, _) => SelectRival(captured);
            option.GestureRecognizers.Add(tap);
            _rivalButtons[rival.Id] = (option, title, desc);
            selectContent.Add(option);
        }

        _ruleHint = Ui.Body(string.Empty, C, 13, C.Muted);
        _ruleCard = Ui.Card(
            new VerticalStackLayout { Spacing = 4 }
                .With(Ui.Overline("RIVAL'S RULE", C))
                .With(_ruleHint),
            C, C.PanelAlt, 12, 14);
        _ruleCard.IsVisible = false;
        selectContent.Add(_ruleCard);

        _startButton = Ui.PrimaryButton("Start match", C);
        _startButton.IsEnabled = false;
        _startButton.Clicked += (_, _) => StartMatch();
        selectContent.Add(_startButton);

        _selectCard = Ui.Card(selectContent, C);
        Root.Add(_selectCard);

        // Match card
        _rivalLabel = Ui.Overline("RIVAL", C);
        _roundLabel = Ui.Title("Round 1", C, 24);
        _scoreLabel = Ui.Body(string.Empty, C, 16, C.Text, true);
        var statusContent = new VerticalStackLayout { Spacing = 4 };
        statusContent.Add(_rivalLabel);
        statusContent.Add(_roundLabel);
        statusContent.Add(_scoreLabel);

        _historyList = new VerticalStackLayout { Spacing = 8 };
        var historyContent = new VerticalStackLayout { Spacing = 8 };
        historyContent.Add(Ui.Overline("MATCH LOG", C));
        historyContent.Add(_historyList);

        _fairButton = Ui.FairButton("Go fair — put 1 coin in the drop", C);
        _fairButton.Clicked += (_, _) => PlayRound(Move.Fair);
        _cheatButton = Ui.CheatButton("Cheat — keep your coin", C);
        _cheatButton.Clicked += (_, _) => PlayRound(Move.Cheat);
        _moveStack = new VerticalStackLayout { Spacing = 10, Children = { _fairButton, _cheatButton } };

        _outcomeTitle = Ui.Body(string.Empty, C, 16, C.Text, true);
        _outcomeText = Ui.Body(string.Empty, C, 14);
        var outcomeContent = new VerticalStackLayout { Spacing = 6 };
        outcomeContent.Add(_outcomeTitle);
        outcomeContent.Add(_outcomeText);
        _outcomeCard = Ui.Card(outcomeContent, C, C.PanelAlt, 14, 14);
        _outcomeCard.IsVisible = false;

        _nextButton = Ui.PrimaryButton("Next round →", C);
        _nextButton.Clicked += OnNextClicked;
        _nextButton.IsVisible = false;

        var matchContent = new VerticalStackLayout { Spacing = 12 };
        matchContent.Add(statusContent);
        matchContent.Add(historyContent);
        matchContent.Add(_moveStack);
        matchContent.Add(_outcomeCard);
        matchContent.Add(_nextButton);
        _matchCard = Ui.Card(matchContent, C);
        _matchCard.IsVisible = false;
        Root.Add(_matchCard);

        // Summary card
        _resultTitle = Ui.Title(string.Empty, C, 24);
        _resultScore = Ui.Body(string.Empty, C, 16, C.Text, true);
        _resultQuote = Ui.Body(string.Empty, C, 14, C.Muted);
        _resultRule = Ui.Body(string.Empty, C, 14);
        _resultLesson = Ui.Body(string.Empty, C, 14, C.Muted);

        var rematchButton = Ui.PrimaryButton("Rematch", C);
        rematchButton.Clicked += (_, _) => StartMatch();
        var anotherButton = Ui.SecondaryButton("Choose another rival", C);
        anotherButton.Clicked += (_, _) => BackToSelect();

        var summaryContent = new VerticalStackLayout { Spacing = 10 };
        summaryContent.Add(Ui.Overline("MATCH OVER", C));
        summaryContent.Add(_resultTitle);
        summaryContent.Add(_resultScore);
        summaryContent.Add(_resultQuote);
        summaryContent.Add(Ui.Overline("RIVAL'S RULE", C));
        summaryContent.Add(_resultRule);
        summaryContent.Add(_resultLesson);
        summaryContent.Add(rematchButton);
        summaryContent.Add(anotherButton);
        _summaryCard = Ui.Card(summaryContent, C);
        _summaryCard.IsVisible = false;
        Root.Add(_summaryCard);
    }

    private void SelectRival(AiRival rival)
    {
        _rival = rival;
        UpdateRivalButtons();
        _ruleHint.Text = Loc.T(rival.Rule);
        _ruleCard.IsVisible = true;
        _startButton.IsEnabled = true;
    }

    private void UpdateRivalButtons()
    {
        foreach (var (id, option) in _rivalButtons)
        {
            bool selected = _rival is not null && _rival.Id == id;
            option.Box.BackgroundColor = Ui.Hex(selected ? C.GoldButton : C.PanelAlt);
            option.Box.Stroke = Ui.Hex(selected ? C.GoldButton : C.Border);
            option.Title.TextColor = Ui.Hex(selected ? C.OnGold : C.Text);
            option.Desc.TextColor = Ui.Hex(selected ? C.OnGold : C.Muted);
        }
    }

    private void StartMatch()
    {
        if (_rival is null)
        {
            return;
        }

        _selectCard.IsVisible = false;
        _summaryCard.IsVisible = false;
        _playerMoves.Clear();
        _rivalMoves.Clear();
        _playerTotal = 0;
        _rivalTotal = 0;
        _roundResolved = false;
        _matchOver = false;
        _outcomeCard.IsVisible = false;
        _nextButton.IsVisible = false;
        _moveStack.IsVisible = true;
        _fairButton.IsEnabled = true;
        _cheatButton.IsEnabled = true;

        _rivalLabel.Text = Loc.F("RIVAL · {0}", Loc.T(_rival.Name));
        _historyList.Clear();
        UpdateStatus();
        RebuildHistory();
        Motion.Show(_matchCard, 14);
    }

    private void PlayRound(Move playerMove)
    {
        if (_rival is null || _roundResolved || _matchOver)
        {
            return;
        }

        AiRival rival = _rival;
        Move rivalMove = rival.ChooseMove(new AiView(_rivalMoves, _playerMoves, _rivalTotal, _playerTotal, rival.Rounds));
        (int you, int them) = PayoffRules.Classic.Score(playerMove, rivalMove);

        _playerMoves.Add(playerMove);
        _rivalMoves.Add(rivalMove);
        _playerTotal += you;
        _rivalTotal += them;
        _roundResolved = true;
        _matchOver = _playerMoves.Count >= rival.Rounds;

        _moveStack.IsVisible = false;
        _outcomeTitle.Text = Loc.F(
            "Round {0}: you went {1}, {2} went {3}.",
            _playerMoves.Count,
            Loc.MoveWord(playerMove),
            Loc.T(rival.Name),
            Loc.MoveWord(rivalMove));

        string reason = you > them ? "You won this round." : you < them ? "They won this round." : you > 0 ? "Both gained this round." : "Nobody gained this round.";
        string quote = Loc.T(playerMove == Move.Cheat ? rival.CheatQuote : rival.FairQuote);
        _outcomeText.Text =
            Loc.F("You {0} · {2} {1}. {3}", Ui.Signed(you), Ui.Signed(them), Loc.T(rival.Name), Loc.T(reason)) +
            "\n" + quote;
        Motion.Show(_outcomeCard, 10, 0.98, 220);

        RebuildHistory();
        UpdateStatus();

        _nextButton.Text = Loc.T(_matchOver ? "See result →" : "Next round →");
        Motion.Show(_nextButton, 8, 1, 200);
    }

    private void OnNextClicked(object? sender, EventArgs e)
    {
        if (!_roundResolved)
        {
            return;
        }

        if (_matchOver)
        {
            ShowSummary();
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
        if (_rival is null)
        {
            return;
        }

        _roundLabel.Text = _matchOver
            ? Loc.T("Match over")
            : Loc.F("Round {0} of {1}", _playerMoves.Count + 1, _rival.Rounds);
        _scoreLabel.Text = Loc.F(
            "You {0}   ·   {1} {2}",
            Ui.Signed(_playerTotal),
            Loc.T(_rival.Name),
            Ui.Signed(_rivalTotal));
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
            Move themMove = _rivalMoves[i];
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
                Loc.F("You: {0}", Loc.T(youMove == Move.Fair ? "Fair" : "Cheat")),
                youMove == Move.Fair ? C.FairSoft : C.CheatSoft,
                youMove == Move.Fair ? C.Fair : C.Cheat);
            Grid.SetColumn(youBadge, 1);
            row.Add(youBadge);

            var themBadge = Ui.Pill(
                Loc.F("Them: {0}", Loc.T(themMove == Move.Fair ? "Fair" : "Cheat")),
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

    private void ShowSummary()
    {
        if (_rival is null)
        {
            return;
        }

        _matchCard.IsVisible = false;

        bool playerWon = _playerTotal > _rivalTotal;
        bool draw = _playerTotal == _rivalTotal;
        _resultTitle.Text = Loc.T(draw ? "The match is a draw." : playerWon ? "You won the match." : "You lost the match.");
        _resultTitle.TextColor = Ui.Hex(draw ? C.Text : playerWon ? C.Fair : C.Cheat);
        _resultScore.Text = Loc.F(
            "You {0} coins   ·   {1} {2} coins",
            Ui.Signed(_playerTotal),
            Loc.T(_rival.Name),
            Ui.Signed(_rivalTotal));
        _resultQuote.Text = Loc.T(draw ? _rival.EndWinQuote : playerWon ? _rival.EndLoseQuote : _rival.EndWinQuote);
        _resultRule.Text = Loc.T(_rival.Rule);
        _resultLesson.Text = Loc.T(_rival.Lesson);
        Motion.Show(_summaryCard, 14);
    }

    private void BackToSelect()
    {
        _summaryCard.IsVisible = false;
        _matchCard.IsVisible = false;
        Motion.Show(_selectCard, 10, 1, 220);
    }
}

internal static class LayoutExtensions
{
    public static T With<T>(this T stack, params View[] children) where T : Layout
    {
        foreach (View child in children)
        {
            stack.Add(child);
        }

        return stack;
    }
}
