using SmugglersParadise.Game;
using SmugglersParadise.Services;

namespace SmugglersParadise;

public sealed class EvolutionPage : GamePageBase
{
    private readonly EvolutionPreset[] _presets = EvolutionLab.Presets.ToArray();
    private readonly Dictionary<int, Button> _presetButtons = new();
    private readonly Dictionary<StrategyKind, Label> _crewLabels = new();
    private readonly Label _presetSummary;
    private readonly Label _roundsValue;
    private readonly Label _bothFairValue;
    private readonly Label _noiseValue;
    private readonly Label _totalLabel;
    private readonly Label _generationLabel;
    private readonly VerticalStackLayout _populationList;
    private readonly Border _insightCard;
    private readonly Label _insightLabel;
    private readonly Label _championLabel;
    private readonly Label _topLabel;
    private readonly Label _bottomLabel;
    private readonly Border _logCard;
    private readonly VerticalStackLayout _logList;
    private readonly Grid _controlsGrid;
    private readonly Button _stepButton;
    private readonly Button _runAllButton;
    private readonly Border _finalCard;
    private readonly Label _finalResult;
    private readonly Label _finalLesson;

    private EvolutionResult? _run;
    private EvolutionSettings _settings;
    private int _presetIndex;
    private int _shown;
    private bool _busy;
    private bool _active;

    public EvolutionPage()
        : base("JOB 04 OF 04", "Evolution of the Coast", "25 smugglers run the port. Each generation, the weakest crews leave and the strongest are cloned. Change the rules and watch who takes over.")
    {
        _settings = _presets[0].Settings;

        var intro = new VerticalStackLayout { Spacing = 8 };
        intro.Add(Ui.Body(
            "One generation has three steps: every pair plays a match, the 5 lowest scorers leave, and the 5 highest scorers are cloned. Then it repeats.",
            C, 14));
        intro.Add(Ui.Body(
            "A mistake flips a move by accident. A crew that meant to go fair may cheat, and the other crew only sees the cheat.",
            C, 13, C.Muted));
        Root.Add(Ui.Card(intro, C));

        // Rules: presets + sandbox
        var rulesContent = new VerticalStackLayout { Spacing = 10 };
        rulesContent.Add(Ui.Overline("CHOOSE THE RULES", C));

        var presetGrid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            },
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto)
            },
            ColumnSpacing = 8,
            RowSpacing = 8
        };

        for (int i = 0; i < _presets.Length; i++)
        {
            int index = i;
            var button = Ui.SecondaryButton(_presets[i].ShortName, C);
            button.Clicked += (_, _) => StartPreset(index);
            Grid.SetRow(button, i / 2);
            Grid.SetColumn(button, i % 2);
            if (i == _presets.Length - 1 && _presets.Length % 2 == 1)
            {
                Grid.SetColumnSpan(button, 2);
            }

            _presetButtons[index] = button;
            presetGrid.Add(button);
        }

        _presetSummary = Ui.Body(string.Empty, C, 13, C.Muted);
        rulesContent.Add(presetGrid);
        rulesContent.Add(_presetSummary);

        // Sandbox section
        var sandbox = new VerticalStackLayout { Spacing = 10 };
        sandbox.Add(Ui.Overline("CUSTOM SANDBOX", C));

        var (roundsView, roundsValue, _, _) = Ui.Stepper(
            string.Empty,
            () => ChangeSettings(_settings with { RoundsPerMatch = Math.Max(1, _settings.RoundsPerMatch - 1) }),
            () => ChangeSettings(_settings with { RoundsPerMatch = Math.Min(20, _settings.RoundsPerMatch + 1) }),
            C,
            valueWidth: Loc.IsFa ? 130 : 96);
        _roundsValue = roundsValue;
        sandbox.Add(SettingRow("Rounds per match", roundsView));

        var (fairView, fairValue, _, _) = Ui.Stepper(
            string.Empty,
            () => ChangeSettings(_settings with { BothFair = Math.Max(0, _settings.BothFair - 1) }),
            () => ChangeSettings(_settings with { BothFair = Math.Min(3, _settings.BothFair + 1) }),
            C,
            valueWidth: Loc.IsFa ? 170 : 110);
        _bothFairValue = fairValue;
        sandbox.Add(SettingRow("Both-fair reward", fairView));

        var (noiseView, noiseValue, _, _) = Ui.Stepper(
            string.Empty,
            () => ChangeSettings(_settings with { Noise = Math.Max(0, _settings.Noise - 0.05) }),
            () => ChangeSettings(_settings with { Noise = Math.Min(0.30, _settings.Noise + 0.05) }),
            C,
            valueWidth: Loc.IsFa ? 90 : 70);
        _noiseValue = noiseValue;
        sandbox.Add(SettingRow("Mistake chance", noiseView));

        var crewsHeader = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            }
        };
        crewsHeader.Add(Ui.Body("Starting crews", C, 14, C.Text, true));
        _totalLabel = Ui.Body(string.Empty, C, 12, C.Muted, true);
        _totalLabel.VerticalOptions = LayoutOptions.Center;
        Grid.SetColumn(_totalLabel, 1);
        crewsHeader.Add(_totalLabel);
        sandbox.Add(crewsHeader);

        foreach (StrategyKind kind in EvolutionSimulator.Tracked)
        {
            StrategyKind captured = kind;
            StrategyInfo info = Loc.Strategy(StrategyCatalog.Get(kind));
            var (crewView, crewValue, _, _) = Ui.Stepper(
                string.Empty,
                () =>
                {
                    int next = Math.Max(0, _settings.Start.Get(captured) - 1);
                    ChangeSettings(_settings with { Start = _settings.Start.With(captured, next - _settings.Start.Get(captured)) });
                },
                () =>
                {
                    int current = _settings.Start.Get(captured);
                    if (current >= 20 || _settings.Start.Total >= 40)
                    {
                        return;
                    }

                    ChangeSettings(_settings with { Start = _settings.Start.With(captured, 1) });
                },
                C,
                valueWidth: 44);
            _crewLabels[kind] = crewValue;
            sandbox.Add(SettingRow(info.Name, crewView));
        }

        rulesContent.Add(sandbox);
        Root.Add(Ui.Card(rulesContent, C));

        // Simulation card
        _generationLabel = Ui.Title("Starting port", C, 22);
        _populationList = new VerticalStackLayout { Spacing = 9 };

        _insightLabel = Ui.Body(string.Empty, C, 15, C.Text, true);
        _championLabel = Ui.Body(string.Empty, C, 13, C.Text);
        _topLabel = Ui.Body(string.Empty, C, 12, C.Muted);
        _bottomLabel = Ui.Body(string.Empty, C, 12, C.Muted);

        var insightContent = new VerticalStackLayout { Spacing = 5 };
        insightContent.Add(_insightLabel);
        insightContent.Add(_championLabel);
        insightContent.Add(_topLabel);
        insightContent.Add(_bottomLabel);
        _insightCard = Ui.Card(insightContent, C, C.PanelAlt, 14, 14);
        _insightCard.IsVisible = false;

        _logList = new VerticalStackLayout { Spacing = 5 };
        var logContent = new VerticalStackLayout { Spacing = 6 };
        logContent.Add(Ui.Overline("PORT LOG", C));
        logContent.Add(_logList);
        _logCard = Ui.Card(logContent, C, C.PanelAlt, 14, 14);
        _logCard.IsVisible = false;

        _stepButton = Ui.PrimaryButton("Next port →", C);
        _stepButton.Clicked += OnStepClicked;
        _runAllButton = Ui.SecondaryButton("Run all 12", C);
        _runAllButton.Clicked += OnRunAllClicked;

        _controlsGrid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Star)
            },
            ColumnSpacing = 8
        };
        _controlsGrid.Add(_stepButton);
        Grid.SetColumn(_runAllButton, 1);
        _controlsGrid.Add(_runAllButton);

        var simulationContent = new VerticalStackLayout { Spacing = 12 };
        simulationContent.Add(_generationLabel);
        simulationContent.Add(_populationList);
        simulationContent.Add(_insightCard);
        simulationContent.Add(_logCard);
        simulationContent.Add(_controlsGrid);
        Root.Add(Ui.Card(simulationContent, C));

        // Final card
        _finalResult = Ui.Body(string.Empty, C, 15, C.Text, true);
        _finalLesson = Ui.Body(string.Empty, C, 14);

        var againButton = Ui.SecondaryButton("Play again with these rules", C);
        againButton.Clicked += (_, _) => RestartRun();
        var backButton = Ui.PrimaryButton("Back to campaign", C);
        backButton.Clicked += async (_, _) => await Navigation.PopAsync();

        var finalContent = new VerticalStackLayout { Spacing = 10 };
        finalContent.Add(Ui.Overline("RESULT", C));
        finalContent.Add(Ui.Title("The port has spoken", C, 22));
        finalContent.Add(_finalResult);
        finalContent.Add(_finalLesson);
        finalContent.Add(backButton);
        finalContent.Add(againButton);
        _finalCard = Ui.Card(finalContent, C, C.FairSoft);
        _finalCard.IsVisible = false;
        Root.Add(_finalCard);

        StartPreset(0);
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _active = true;
    }

    protected override void OnDisappearing()
    {
        _active = false;
        base.OnDisappearing();
    }

    private static View SettingRow(string label, View control)
    {
        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 8
        };
        var title = Ui.Body(label, Palettes.Current, 13, Palettes.Current.Text);
        title.VerticalOptions = LayoutOptions.Center;
        grid.Add(title);
        Grid.SetColumn(control, 1);
        grid.Add(control);
        return grid;
    }

    private void ChangeSettings(EvolutionSettings next)
    {
        if (_busy)
        {
            return;
        }

        if (next == _settings)
        {
            return;
        }

        _settings = next;
        _presetIndex = -1;
        UpdatePresetButtons();
        SyncSandbox();
        _presetSummary.Text = CustomSummary();
        RestartRun();
    }

    private void SyncSandbox()
    {
        _roundsValue.Text = Loc.F("{0} rounds", _settings.RoundsPerMatch);
        _bothFairValue.Text = Loc.F("{0} coins each", _settings.BothFair);
        _noiseValue.Text = Loc.F("{0}%", (int)Math.Round(_settings.Noise * 100));
        foreach (var (kind, label) in _crewLabels)
        {
            label.Text = Loc.Digits(_settings.Start.Get(kind).ToString());
        }

        _totalLabel.Text = Loc.F("Total crews: {0}", _settings.Start.Total);
    }

    private string CustomSummary()
    {
        return Loc.F(
            "Custom rules · {0} rounds · both fair +{1} · {2}% mistakes · {3} crews",
            _settings.RoundsPerMatch,
            _settings.BothFair,
            (int)Math.Round(_settings.Noise * 100),
            _settings.Start.Total);
    }

    private void StartPreset(int index)
    {
        if (_busy)
        {
            return;
        }

        _presetIndex = index;
        _settings = _presets[index].Settings;
        UpdatePresetButtons();
        SyncSandbox();
        _presetSummary.Text = Loc.T(_presets[index].Summary);
        RestartRun();
    }

    private void RestartRun()
    {
        if (_settings.Start.Total < 1)
        {
            _run = null;
            _presetSummary.Text = Loc.T("Add at least one crew to run the port.");
            _finalCard.IsVisible = false;
            _insightCard.IsVisible = false;
            _logCard.IsVisible = false;
            _logList.Clear();
            _controlsGrid.IsVisible = false;
            _populationList.Clear();
            _generationLabel.Text = Loc.T("Starting port");
            return;
        }

        _run = EvolutionSimulator.Run(_settings);
        _shown = 0;

        _finalCard.IsVisible = false;
        _insightCard.IsVisible = false;
        _logCard.IsVisible = false;
        _logList.Clear();
        _controlsGrid.IsVisible = true;
        _runAllButton.Text = Loc.F("Run all {0}", _run.Generations.Count);
        _generationLabel.Text = Loc.T("Starting port");
        UpdatePopulation(_run.Generations[0].Before);
        SetControlsEnabled(true);
    }

    private void UpdatePresetButtons()
    {
        foreach (var (index, button) in _presetButtons)
        {
            bool selected = index == _presetIndex;
            button.BackgroundColor = Ui.Hex(selected ? C.GoldButton : C.PanelAlt);
            button.TextColor = Ui.Hex(selected ? C.OnGold : C.Text);
            button.BorderColor = Ui.Hex(selected ? C.GoldButton : C.Border);
            button.BorderWidth = 1;
        }
    }

    private void SetControlsEnabled(bool enabled)
    {
        _stepButton.IsEnabled = enabled;
        _runAllButton.IsEnabled = enabled;
        foreach (Button button in _presetButtons.Values)
        {
            button.IsEnabled = enabled;
        }
    }

    private void UpdatePopulation(CrewCounts counts)
    {
        _populationList.Clear();
        int total = Math.Max(1, counts.Total);

        foreach (StrategyKind kind in EvolutionSimulator.Tracked)
        {
            int count = counts.Get(kind);
            StrategyInfo raw = StrategyCatalog.Get(kind);
            StrategyInfo info = Loc.Strategy(raw);

            var header = new Grid
            {
                ColumnDefinitions =
                {
                    new ColumnDefinition(GridLength.Star),
                    new ColumnDefinition(GridLength.Auto)
                }
            };
            header.Add(Ui.Body(info.Name, C, 13, count > 0 ? C.Text : C.Muted, count > 0));

            var number = Ui.Body(Loc.Digits(count.ToString()), C, 13, count > 0 ? C.Text : C.Muted, true);
            Grid.SetColumn(number, 1);
            header.Add(number);

            double target = count / (double)total;
            var bar = new ProgressBar
            {
                Progress = 0,
                ProgressColor = Ui.Hex(raw.Accent),
                BackgroundColor = Ui.Hex(C.Track),
                HeightRequest = 6
            };

            var row = new VerticalStackLayout { Spacing = 2 };
            row.Add(header);
            row.Add(bar);
            _populationList.Add(row);
            if (bar.IsLoaded)
            {
                _ = bar.ProgressTo(target, 380, Easing.CubicOut);
            }
            else
            {
                void OnBarLoaded(object? sender, EventArgs e)
                {
                    bar.Loaded -= OnBarLoaded;
                    bar.Progress = 0;
                    _ = bar.ProgressTo(target, 380, Easing.CubicOut);
                }

                bar.Loaded += OnBarLoaded;
            }
        }
    }

    private void ApplySnapshot(GenerationSnapshot snapshot)
    {
        if (_run is null)
        {
            return;
        }

        _generationLabel.Text = Loc.F("After generation {0} of {1}", snapshot.Generation, _run.Generations.Count);
        UpdatePopulation(snapshot.After);

        int replaced = Math.Min(_settings.EliminateCount, Math.Max(0, snapshot.Before.Total / 2));

        bool insightFirst = !_insightCard.IsVisible;
        _insightLabel.Text = BuildInsight(snapshot, snapshot.After.Total, replaced);
        _championLabel.Text = Loc.F(
            "Best average this generation: {0} ({1} coins per crew).",
            Loc.StrategyName(snapshot.Champion),
            snapshot.ChampionAverage);
        _topLabel.Text = Loc.F("Cloned: {0}", FormatKinds(snapshot.Cloned));
        _bottomLabel.Text = Loc.F("Removed: {0}", FormatKinds(snapshot.Removed));

        if (insightFirst)
        {
            Motion.Show(_insightCard, 12, 0.98, 240);
        }
        else
        {
            _insightCard.CancelAnimations();
            _insightCard.Opacity = 0.4;
            _ = _insightCard.FadeTo(1, 220, Easing.CubicOut);
        }

        if (!_logCard.IsVisible)
        {
            _logCard.Opacity = 1;
            Motion.Show(_logCard, 10, 1, 220);
        }

        var logRow = Ui.Body(Loc.F("Gen {0}: {1}", snapshot.Generation, FormatCounts(snapshot.After)), C, 12, C.Muted);
        _logList.Add(logRow);
        Motion.Show(logRow, 6, 1, 180);
    }

    private static string BuildInsight(GenerationSnapshot snapshot, int population, int replaced)
    {
        string championName = Loc.StrategyName(snapshot.Champion);

        if (snapshot.Dominant is StrategyKind leader && leader == snapshot.Champion)
        {
            int count = snapshot.After.Get(leader);
            string leaderName = Loc.StrategyName(leader);
            return count == population
                ? Loc.F("{0} now runs the whole port.", leaderName)
                : Loc.F("{0} holds {1} of {2} crews and leads the port.", leaderName, count, population);
        }

        int beforeCount = snapshot.Before.Get(snapshot.Champion);
        int afterCount = snapshot.After.Get(snapshot.Champion);

        if (afterCount > beforeCount)
        {
            return Loc.F(
                "{0} leads the tally at {1} coins per crew and grows from {2} to {3} crews.",
                championName,
                snapshot.ChampionAverage,
                beforeCount,
                afterCount);
        }

        if (snapshot.Generation == 1)
        {
            return Loc.F(
                "{0} leads the first tally at {1} coins per crew. The weakest {2} crews are replaced.",
                championName,
                snapshot.ChampionAverage,
                replaced);
        }

        return Loc.F(
            "{0} still leads the tally at {1} coins per crew. The port is still shifting.",
            championName,
            snapshot.ChampionAverage);
    }

    private static string FormatKinds(IReadOnlyList<StrategyKind> kinds)
    {
        return string.Join(
            ", ",
            kinds.GroupBy(kind => kind).Select(group =>
            {
                string name = Loc.StrategyName(group.Key);
                int count = group.Count();
                return count > 1 ? Loc.F("{0} ×{1}", name, count) : name;
            }));
    }

    private static string FormatCounts(CrewCounts counts)
    {
        return string.Join(
            " · ",
            EvolutionSimulator.Tracked
                .Where(kind => counts.Get(kind) > 0)
                .Select(kind => Loc.F("{0} {1}", Loc.StrategyName(kind), counts.Get(kind))));
    }

    private void OnStepClicked(object? sender, EventArgs e)
    {
        if (_busy || _run is null || _shown >= _run.Generations.Count)
        {
            return;
        }

        _shown++;
        ApplySnapshot(_run.Generations[_shown - 1]);

        if (_shown >= _run.Generations.Count)
        {
            FinalizeRun();
        }
    }

    private async void OnRunAllClicked(object? sender, EventArgs e)
    {
        if (_busy || _run is null || _shown >= _run.Generations.Count)
        {
            return;
        }

        _busy = true;
        SetControlsEnabled(false);

        while (_shown < _run.Generations.Count && _active)
        {
            _shown++;
            ApplySnapshot(_run.Generations[_shown - 1]);
            await Task.Delay(220);
        }

        _busy = false;

        if (!_active)
        {
            SetControlsEnabled(true);
            return;
        }

        FinalizeRun();
    }

    private void FinalizeRun()
    {
        if (_run is null)
        {
            return;
        }

        _controlsGrid.IsVisible = false;
        Motion.Show(_finalCard, 16);

        if (_run.FinalDominant is StrategyKind dominant)
        {
            int count = _run.FinalCounts.Get(dominant);
            string name = Loc.StrategyName(dominant);
            _finalResult.Text = count >= _run.FinalCounts.Total
                ? Loc.F("{0} runs the whole port.", name)
                : Loc.F("{0} takes control with {1} of {2} crews.", name, count, _run.FinalCounts.Total);
        }
        else
        {
            StrategyKind leader = _run.FinalLeader;
            _finalResult.Text = Loc.F(
                "No crew takes over. {0} holds the largest share with {1} of {2} crews.",
                Loc.StrategyName(leader),
                _run.FinalCounts.Get(leader),
                _run.FinalCounts.Total);
        }

        _finalLesson.Text = Loc.T(
            _presetIndex >= 0
                ? _presets[_presetIndex].Lesson
                : "You changed the rules. Look at who won, then change one rule and run it again.");
        SetControlsEnabled(true);
        GameProgress.Complete(4);
    }
}
