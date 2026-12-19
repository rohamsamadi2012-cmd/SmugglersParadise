using SmugglersParadise.Game;
using SmugglersParadise.Services;

namespace SmugglersParadise;

public sealed class OneOffPage : GamePageBase
{
    private readonly Label _promptLabel;
    private readonly Button _fairButton;
    private readonly Button _cheatButton;
    private readonly Border _resultCard;
    private readonly Label _resultTitle;
    private readonly Label _resultText;
    private readonly Label _youScore;
    private readonly Label _youCaption;
    private readonly Label _themScore;
    private readonly Label _themCaption;

    public OneOffPage()
        : base("JOB 01 OF 04", "The One-Time Deal", "A stranger at the dock offers one drop. You will never meet again.")
    {
        var story = new VerticalStackLayout { Spacing = 10 };
        story.Add(Ui.Body(
            "You each hold 1 coin. Put your coin in the shared drop to go fair. Keep it to cheat. The drop pays 3 coins to the other side for every coin inside.",
            C, 15));
        story.Add(Ui.Body(
            "There is only one round. No names. No future. No second chance.",
            C, 14, C.Muted, true));
        Root.Add(Ui.Card(story, C));

        _promptLabel = Ui.Body("What do you do?", C, 16, C.Text, true);
        Root.Add(_promptLabel);

        _fairButton = Ui.FairButton("Go fair — put 1 coin in the drop", C);
        _fairButton.Clicked += (_, _) => Play(Move.Fair);
        Root.Add(_fairButton);

        _cheatButton = Ui.CheatButton("Cheat — keep your coin", C);
        _cheatButton.Clicked += (_, _) => Play(Move.Cheat);
        Root.Add(_cheatButton);

        _resultTitle = Ui.Title(string.Empty, C, 22);
        _resultText = Ui.Body(string.Empty, C, 14);

        _youScore = Ui.Title("0", C, 28);
        _youCaption = Ui.Body(string.Empty, C, 12, C.Muted);
        _themScore = Ui.Title("0", C, 28);
        _themCaption = Ui.Body(string.Empty, C, 12, C.Muted);

        var scoreRow = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 10
        };

        var youBox = BuildScoreBox("YOU", _youScore, _youCaption);
        scoreRow.Add(youBox);
        var themBox = BuildScoreBox("THE STRANGER", _themScore, _themCaption);
        Grid.SetColumn(themBox, 1);
        scoreRow.Add(themBox);

        var againButton = Ui.SecondaryButton("Play again", C);
        againButton.Clicked += (_, _) => ResetDeal();

        var nextButton = Ui.PrimaryButton("Next job: The Regular Route →", C);
        nextButton.Clicked += async (_, _) => await PushPageAsync(new RepeatedRoutePage());

        var resultContent = new VerticalStackLayout { Spacing = 12 };
        resultContent.Add(_resultTitle);
        resultContent.Add(scoreRow);
        resultContent.Add(_resultText);
        resultContent.Add(nextButton);
        resultContent.Add(againButton);

        _resultCard = Ui.Card(resultContent, C, C.PanelAlt);
        _resultCard.IsVisible = false;
        Root.Add(_resultCard);

        var rule = new VerticalStackLayout { Spacing = 6 };
        rule.Add(Ui.Overline("THE ONE-TIME RULE", C));
        rule.Add(Ui.Body(
            "If the stranger goes fair: cheat gives +3, fair gives +2. If the stranger cheats: cheat gives 0, fair gives -1. Cheating always gives 1 more coin. So the stranger has the same reason to cheat.",
            C, 14));
        Root.Add(Ui.Card(rule, C));
    }

    private Border BuildScoreBox(string caption, Label score, Label note)
    {
        var stack = new VerticalStackLayout { Spacing = 2 };
        stack.Add(Ui.Overline(caption, C));
        stack.Add(score);
        stack.Add(note);
        return Ui.Card(stack, C, C.Panel, 12, 14);
    }

    private void Play(Move playerMove)
    {
        Move strangerMove = Move.Cheat;
        (int you, int them) = PayoffRules.Classic.Score(playerMove, strangerMove);

        _fairButton.IsEnabled = false;
        _cheatButton.IsEnabled = false;
        _promptLabel.Text = Loc.T("Deal closed.");

        _youScore.Text = Ui.Signed(you);
        _youScore.TextColor = Ui.Hex(you >= 0 ? C.Fair : C.Cheat);
        _youCaption.Text = Loc.T(playerMove == Move.Fair ? "You put in 1 coin" : "You kept your coin");

        _themScore.Text = Ui.Signed(them);
        _themScore.TextColor = Ui.Hex(C.Text);
        _themCaption.Text = Loc.T("The stranger kept their coin");

        if (playerMove == Move.Cheat)
        {
            _resultTitle.Text = Loc.T("You both kept the coin.");
            _resultText.Text = Loc.T(
                "You gained 0. The stranger gained 0. You did not lose. In a one-time deal, cheating is the safe choice. The stranger thought the same.");
        }
        else
        {
            _resultTitle.Text = Loc.T("The stranger took the drop.");
            _resultText.Text = Loc.T(
                "You lost 1 coin. The stranger gained 3. Going fair would have paid +2 each only if the stranger also went fair. With no tomorrow, you could not trust them to do that.");
        }

        Motion.Show(_resultCard, 16);
        _ = Motion.PulseAsync(_youScore);
        _ = Motion.PulseAsync(_themScore);
        GameProgress.Complete(1);
    }

    private void ResetDeal()
    {
        _resultCard.IsVisible = false;
        _fairButton.IsEnabled = true;
        _cheatButton.IsEnabled = true;
        _promptLabel.Text = Loc.T("What do you do?");
    }
}
