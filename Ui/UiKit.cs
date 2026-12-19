using Microsoft.Maui.Controls.Shapes;
using SmugglersParadise.Game;
using SmugglersParadise.Services;

namespace SmugglersParadise;

public sealed record ThemeColors(
    string PageBg,
    string Panel,
    string PanelAlt,
    string Text,
    string Muted,
    string Border,
    string Gold,
    string GoldButton,
    string OnGold,
    string Fair,
    string FairButton,
    string OnFair,
    string Cheat,
    string CheatButton,
    string OnCheat,
    string FairSoft,
    string CheatSoft,
    string Track);

public static class Palettes
{
    public static readonly ThemeColors Light = new(
        PageBg: "#F6F0E4",
        Panel: "#FFFBF4",
        PanelAlt: "#EDE2CF",
        Text: "#15262F",
        Muted: "#5B6970",
        Border: "#D9C9AE",
        Gold: "#91600F",
        GoldButton: "#DFA02E",
        OnGold: "#10202A",
        Fair: "#0F7A5C",
        FairButton: "#137A5C",
        OnFair: "#FFFFFF",
        Cheat: "#B8322A",
        CheatButton: "#BE3B32",
        OnCheat: "#FFFFFF",
        FairSoft: "#DDF1E8",
        CheatSoft: "#F8DFDA",
        Track: "#E4D8C4");

    public static readonly ThemeColors Dark = new(
        PageBg: "#0A1720",
        Panel: "#132632",
        PanelAlt: "#1B3443",
        Text: "#F1F5F3",
        Muted: "#9BB0BA",
        Border: "#294655",
        Gold: "#F4B942",
        GoldButton: "#F4B942",
        OnGold: "#11202A",
        Fair: "#4AD3A8",
        FairButton: "#43CDA1",
        OnFair: "#082018",
        Cheat: "#FF8479",
        CheatButton: "#F07167",
        OnCheat: "#2B0A08",
        FairSoft: "#123A34",
        CheatSoft: "#3D2224",
        Track: "#223D4C");

    public static ThemeColors Current => ThemeService.IsDarkMode ? Dark : Light;
}

public static class Ui
{
    public static Color Hex(string hex) => Color.FromArgb(hex);

    public static Label Overline(string text, ThemeColors? colors = null)
    {
        var c = colors ?? Palettes.Current;
        return new Label
        {
            Text = Loc.T(text).ToUpperInvariant(),
            TextColor = Hex(c.Gold),
            FontFamily = Loc.Font(true),
            FontSize = Loc.IsFa ? 13 : 12,
            CharacterSpacing = Loc.IsFa ? 0 : 1.6
        };
    }

    public static Label Title(string text, ThemeColors? colors = null, double size = 30)
    {
        var c = colors ?? Palettes.Current;
        return new Label
        {
            Text = Loc.T(text),
            TextColor = Hex(c.Text),
            FontFamily = Loc.Font(true),
            FontSize = size,
            LineHeight = 1.15
        };
    }

    public static Label Body(
        string text,
        ThemeColors? colors = null,
        double size = 14,
        string? colorHex = null,
        bool bold = false)
    {
        var c = colors ?? Palettes.Current;
        return new Label
        {
            Text = Loc.T(text),
            TextColor = Hex(colorHex ?? c.Text),
            FontFamily = Loc.Font(bold),
            FontSize = Loc.IsFa ? size + 1 : size,
            LineHeight = Loc.IsFa ? 1.45 : 1.25
        };
    }

    public static Border Card(
        View content,
        ThemeColors? colors = null,
        string? backgroundHex = null,
        double padding = 18,
        double radius = 18)
    {
        var c = colors ?? Palettes.Current;
        return new Border
        {
            Content = content,
            BackgroundColor = Hex(backgroundHex ?? c.Panel),
            Stroke = new SolidColorBrush(Hex(c.Border)),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = radius },
            Padding = new Thickness(padding)
        };
    }

    public static Border Pill(string text, string backgroundHex, string textHex, double size = 12)
    {
        return new Border
        {
            BackgroundColor = Hex(backgroundHex),
            StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 20 },
            Padding = new Thickness(10, 4),
            HorizontalOptions = LayoutOptions.Start,
            Content = new Label
            {
                Text = Loc.T(text),
                TextColor = Hex(textHex),
                FontFamily = Loc.Font(true),
                FontSize = size
            }
        };
    }

    public static Button PrimaryButton(string text, ThemeColors? colors = null)
    {
        var c = colors ?? Palettes.Current;
        return MakeButton(text, c.GoldButton, c.OnGold, c, false);
    }

    public static Button SecondaryButton(string text, ThemeColors? colors = null)
    {
        var c = colors ?? Palettes.Current;
        return MakeButton(text, c.PanelAlt, c.Text, c, true);
    }

    public static Button FairButton(string text, ThemeColors? colors = null)
    {
        var c = colors ?? Palettes.Current;
        return MakeButton(text, c.FairButton, c.OnFair, c, false);
    }

    public static Button CheatButton(string text, ThemeColors? colors = null)
    {
        var c = colors ?? Palettes.Current;
        return MakeButton(text, c.CheatButton, c.OnCheat, c, false);
    }

    public static Button GhostButton(string text, ThemeColors? colors = null)
    {
        var c = colors ?? Palettes.Current;
        var button = new Button
        {
            Text = Loc.T(text),
            BackgroundColor = Colors.Transparent,
            TextColor = Hex(c.Muted),
            FontFamily = Loc.Font(true),
            FontSize = 14,
            FontAttributes = FontAttributes.Bold,
            Padding = new Thickness(4, 6),
            MinimumHeightRequest = 40,
            MinimumWidthRequest = 40,
            HorizontalOptions = LayoutOptions.Start,
            BorderWidth = 0
        };
        Motion.PressFeedback(button);
        return button;
    }

    public static Button SmallButton(string text, ThemeColors? colors = null)
    {
        var c = colors ?? Palettes.Current;
        var button = new Button
        {
            Text = Loc.T(text),
            BackgroundColor = Hex(c.PanelAlt),
            TextColor = Hex(c.Text),
            FontFamily = Loc.Font(true),
            FontSize = Loc.IsFa ? 16 : 15,
            FontAttributes = FontAttributes.Bold,
            CornerRadius = 10,
            Padding = new Thickness(0),
            MinimumHeightRequest = 40,
            MinimumWidthRequest = 40,
            WidthRequest = 42,
            HeightRequest = 40,
            BorderWidth = 1,
            BorderColor = Hex(c.Border),
            HorizontalOptions = LayoutOptions.Center,
            VerticalOptions = LayoutOptions.Center
        };
        Motion.PressFeedback(button);
        return button;
    }

    private static Button MakeButton(string text, string backgroundHex, string textHex, ThemeColors c, bool outline)
    {
        var button = new Button
        {
            Text = Loc.T(text),
            BackgroundColor = Hex(backgroundHex),
            TextColor = Hex(textHex),
            FontFamily = Loc.Font(true),
            FontSize = Loc.IsFa ? 16 : 15,
            FontAttributes = FontAttributes.Bold,
            CornerRadius = 14,
            Padding = new Thickness(16, 12),
            MinimumHeightRequest = 48,
            HorizontalOptions = LayoutOptions.Fill,
            BorderWidth = outline ? 1 : 0,
            BorderColor = Hex(c.Border)
        };
        Motion.PressFeedback(button);
        return button;
    }

    /// <summary>Returns a compact "− value +" control for sandbox rows.</summary>
    public static (View View, Label Value, Button Minus, Button Plus) Stepper(
        string initialValue,
        Action onMinus,
        Action onPlus,
        ThemeColors? colors = null,
        double valueWidth = 96)
    {
        var c = colors ?? Palettes.Current;
        var minus = SmallButton("−", c);
        var plus = SmallButton("+", c);
        var value = new Label
        {
            Text = Loc.T(initialValue),
            TextColor = Hex(c.Text),
            FontFamily = Loc.Font(true),
            FontSize = Loc.IsFa ? 14 : 13,
            HorizontalTextAlignment = TextAlignment.Center,
            VerticalTextAlignment = TextAlignment.Center,
            WidthRequest = valueWidth
        };
        minus.Clicked += (_, _) => onMinus();
        plus.Clicked += (_, _) => onPlus();

        var row = new HorizontalStackLayout
        {
            Spacing = 6,
            VerticalOptions = LayoutOptions.Center,
            Children = { minus, value, plus }
        };
        return (row, value, minus, plus);
    }

    public static View StrategyCard(StrategyInfo rawInfo, ThemeColors? colors = null)
    {
        var c = colors ?? Palettes.Current;
        StrategyInfo info = Loc.Strategy(rawInfo);
        var header = new HorizontalStackLayout { Spacing = 8 };
        header.Add(Pill(info.Name, rawInfo.Accent, "#FFFFFF"));
        header.Add(Body(info.Alias, c, 12, c.Muted, true));

        var content = new VerticalStackLayout { Spacing = 6 };
        content.Add(header);
        content.Add(Body(info.Rule, c, 14, c.Text));
        content.Add(Body(Loc.F("Read: {0}", info.Lesson), c, 13, c.Muted));

        return Card(content, c, padding: 14, radius: 14);
    }

    /// <summary>Returns a custom-drawn dropdown picker that looks the same on every platform.</summary>
    public static View Picker(
        IReadOnlyList<(string Value, string Label)> options,
        string selectedValue,
        Action<string> onSelect,
        ThemeColors? colors = null)
    {
        var c = colors ?? Palettes.Current;
        var host = new VerticalStackLayout { Spacing = 4, HorizontalOptions = LayoutOptions.Fill };
        var list = new Border { IsVisible = false };
        var clip = new Grid
        {
            IsClippedToBounds = true,
            HeightRequest = 0,
            IsVisible = false,
            RowDefinitions = { new RowDefinition(GridLength.Auto) }
        };

        string selectedLabel = options.FirstOrDefault(o => o.Value == selectedValue).Label ?? selectedValue;
        var valueLabel = new Label
        {
            Text = Loc.T(selectedLabel),
            TextColor = Hex(c.Text),
            FontFamily = Loc.Font(true),
            FontSize = Loc.IsFa ? 15 : 14,
            FontAttributes = FontAttributes.Bold,
            VerticalTextAlignment = TextAlignment.Center,
            LineBreakMode = LineBreakMode.TailTruncation,
            HorizontalOptions = LayoutOptions.Fill
        };
        var chevron = new Label
        {
            Text = "▼",
            TextColor = Hex(c.Gold),
            FontSize = 9,
            VerticalTextAlignment = TextAlignment.Center,
            HorizontalOptions = LayoutOptions.End
        };
        var fieldGrid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto)
            },
            ColumnSpacing = 10
        };
        fieldGrid.Add(valueLabel);
        Grid.SetColumn(chevron, 1);
        fieldGrid.Add(chevron);

        var field = new Border
        {
            Content = fieldGrid,
            BackgroundColor = Hex(c.PanelAlt),
            Stroke = new SolidColorBrush(Hex(c.Border)),
            StrokeThickness = 1,
            StrokeShape = new RoundRectangle { CornerRadius = 12 },
            Padding = new Thickness(14, 12),
            MinimumHeightRequest = 46,
            HorizontalOptions = LayoutOptions.Fill
        };
        bool open = false;
        bool busy = false;

        async Task WaitForLayout()
        {
            var tcs = new TaskCompletionSource();
            void OnSizeChanged(object? sender, EventArgs e)
            {
                clip.SizeChanged -= OnSizeChanged;
                tcs.TrySetResult();
            }

            clip.SizeChanged += OnSizeChanged;
            await Task.WhenAny(tcs.Task, Task.Delay(160));
            clip.SizeChanged -= OnSizeChanged;
        }

        async Task SetOpen(bool want)
        {
            if (busy || open == want)
            {
                return;
            }

            busy = true;
            open = want;
            if (want)
            {
                // Show the list at full size first so we can measure it, then slide it open.
                clip.CancelAnimations();
                list.CancelAnimations();
                list.IsVisible = true;
                clip.IsVisible = true;
                clip.HeightRequest = -1;
                list.Opacity = 0;
                list.TranslationY = -10;
                await WaitForLayout();
                double target = list.Height > 1 ? list.Height : clip.Height;
                clip.HeightRequest = target > 1 ? 0 : -1;

                var tcs = new TaskCompletionSource();
                if (target > 1)
                {
                    new Animation(value => clip.HeightRequest = value, 0, target)
                        .Commit(clip, "picker-open", 16, 230, Easing.CubicOut, (_, _) => tcs.TrySetResult());
                }
                else
                {
                    tcs.TrySetResult();
                }

                await Task.WhenAll(
                    tcs.Task,
                    list.FadeTo(1, 180, Easing.CubicOut),
                    list.TranslateTo(0, 0, 230, Easing.CubicOut),
                    chevron.RotateTo(180, 230, Easing.CubicOut));
                clip.HeightRequest = -1;
            }
            else
            {
                clip.CancelAnimations();
                list.CancelAnimations();
                double start = clip.Height > 1 ? clip.Height : list.Height;
                var tcs = new TaskCompletionSource();
                if (start > 1)
                {
                    new Animation(value => clip.HeightRequest = value, start, 0)
                        .Commit(clip, "picker-close", 16, 180, Easing.CubicIn, (_, _) => tcs.TrySetResult());
                }
                else
                {
                    tcs.TrySetResult();
                }

                await Task.WhenAll(
                    tcs.Task,
                    list.FadeTo(0, 140, Easing.CubicIn),
                    list.TranslateTo(0, -8, 180, Easing.CubicIn),
                    chevron.RotateTo(0, 180, Easing.CubicOut));
                clip.HeightRequest = 0;
                clip.IsVisible = false;
                list.IsVisible = false;
                list.Opacity = 1;
                list.TranslationY = 0;
            }

            busy = false;
        }

        var fieldTap = new TapGestureRecognizer();
        fieldTap.Tapped += async (_, _) =>
        {
            _ = Motion.TapAsync(field);
            await SetOpen(!open);
        };
        field.GestureRecognizers.Add(fieldTap);
        host.Add(field);

        var items = new VerticalStackLayout { Spacing = 2 };
        foreach (var (value, label) in options)
        {
            bool selected = value == selectedValue;
            string captured = value;
            var itemLabel = new Label
            {
                Text = Loc.T(label),
                TextColor = Hex(selected ? c.OnGold : c.Text),
                FontFamily = Loc.Font(true),
                FontSize = Loc.IsFa ? 15 : 14,
                FontAttributes = selected ? FontAttributes.Bold : FontAttributes.None,
                VerticalTextAlignment = TextAlignment.Center,
                LineBreakMode = LineBreakMode.TailTruncation
            };
            var item = new Border
            {
                Content = itemLabel,
                BackgroundColor = selected ? Hex(c.GoldButton) : Hex(c.PanelAlt),
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 9 },
                Padding = new Thickness(12, 10),
                MinimumHeightRequest = 42,
                HorizontalOptions = LayoutOptions.Fill
            };
            var itemTap = new TapGestureRecognizer();
            itemTap.Tapped += async (_, _) =>
            {
                _ = Motion.TapAsync(item);
                await SetOpen(false);
                onSelect(captured);
            };
            item.GestureRecognizers.Add(itemTap);
            items.Add(item);
        }

        list.Content = items;
        list.BackgroundColor = Hex(c.PanelAlt);
        list.Stroke = new SolidColorBrush(Hex(c.Border));
        list.StrokeThickness = 1;
        list.StrokeShape = new RoundRectangle { CornerRadius = 12 };
        list.Padding = new Thickness(4);
        list.HorizontalOptions = LayoutOptions.Fill;
        clip.Add(list);
        host.Add(clip);
        return host;
    }

    public static string Signed(int value)
    {
        string text = value > 0 ? $"+{value}" : value.ToString();
        return Loc.Digits(text);
    }

    public static string MoveName(Move move) => Loc.T(move == Move.Fair ? "Fair" : "Cheat");
}

public static class Motion
{
    public static void PressFeedback(Button button, double scale = 0.96)
    {
        button.Pressed += async (_, _) =>
        {
            button.CancelAnimations();
            await button.ScaleTo(scale, 70, Easing.CubicOut);
        };
        button.Released += async (_, _) =>
        {
            button.CancelAnimations();
            await button.ScaleTo(1, 180, Easing.SpringOut);
        };
    }

    public static async Task TapAsync(VisualElement view, double scale = 0.97)
    {
        view.CancelAnimations();
        await view.ScaleTo(scale, 70, Easing.CubicOut);
        await view.ScaleTo(1, 180, Easing.SpringOut);
    }

    /// <summary>Fades and slides a group of views into place, one after another.</summary>
    public static void StaggerIn(IEnumerable<IView> views, int stepMs = 45, double slide = 18, uint duration = 280)
    {
        int index = 0;
        foreach (IView item in views)
        {
            if (item is not VisualElement view || !view.IsVisible)
            {
                continue;
            }

            view.Opacity = 0;
            view.TranslationY = slide;
            int delay = Math.Min(index * stepMs, 450);
            index++;
            if (view.IsLoaded)
            {
                _ = FadeSlideIn(view, delay, duration);
            }
            else
            {
                void OnLoaded(object? sender, EventArgs e)
                {
                    view.Loaded -= OnLoaded;
                    _ = FadeSlideIn(view, delay, duration);
                }

                view.Loaded += OnLoaded;
            }
        }
    }

    private static async Task FadeSlideIn(VisualElement view, int delay, uint duration)
    {
        if (delay > 0)
        {
            await Task.Delay(delay);
        }

        await Task.WhenAll(
            view.FadeTo(1, duration, Easing.CubicOut),
            view.TranslateTo(0, 0, duration, Easing.CubicOut));
    }

    /// <summary>Shows a hidden view with a small fade, slide and pop.</summary>
    public static void Show(VisualElement view, double slide = 12, double startScale = 0.98, uint duration = 240)
    {
        view.CancelAnimations();
        view.IsVisible = true;
        view.Opacity = 0;
        view.TranslationY = slide;
        view.Scale = startScale;
        _ = Task.WhenAll(
            view.FadeTo(1, duration, Easing.CubicOut),
            view.TranslateTo(0, 0, duration + 20, Easing.CubicOut),
            view.ScaleTo(1, duration + 80, Easing.SpringOut));
    }

    public static async Task PulseAsync(VisualElement view, double scale = 1.06)
    {
        view.CancelAnimations();
        await view.ScaleTo(scale, 110, Easing.CubicOut);
        await view.ScaleTo(1, 200, Easing.SpringOut);
    }
}

public abstract class GamePageBase : ContentPage
{
    protected readonly ThemeColors C;
    protected readonly VerticalStackLayout Root;
    private readonly ScrollView _scroll;

    protected GamePageBase(string overline, string title, string? subtitle = null)
    {
        C = Palettes.Current;
        BackgroundColor = Ui.Hex(C.PageBg);
        FlowDirection = Loc.Dir;
        Shell.SetNavBarIsVisible(this, false);

        Root = new VerticalStackLayout
        {
            Spacing = 16,
            Padding = new Thickness(20, 12, 20, 36),
            HorizontalOptions = LayoutOptions.Center
        };

        var back = Ui.GhostButton("← Back", C);
        bool popping = false;
        back.Clicked += async (_, _) =>
        {
            if (popping)
            {
                return;
            }

            popping = true;
            await Navigation.PopAsync();
        };
        Root.Add(back);
        Root.Add(Ui.Overline(overline, C));
        Root.Add(Ui.Title(title, C));
        if (!string.IsNullOrWhiteSpace(subtitle))
        {
            Root.Add(Ui.Body(subtitle, C, 15, C.Muted));
        }

        _scroll = new ScrollView { Content = Root };
        _scroll.SizeChanged += (_, _) =>
        {
            if (_scroll.Width > 0)
            {
                Root.WidthRequest = Math.Min(760, Math.Max(280, _scroll.Width - 8));
            }
        };
        Content = _scroll;
    }

    private bool _entrancePlayed;

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (_entrancePlayed)
        {
            return;
        }

        _entrancePlayed = true;
        Dispatcher.Dispatch(() => Motion.StaggerIn(Root.Children, 45, 18, 300));
    }

    protected async Task PushPageAsync(Page page) => await Navigation.PushAsync(page);
}
