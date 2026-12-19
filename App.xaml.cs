using SmugglersParadise.Services;

namespace SmugglersParadise;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        Loc.Load();
        ThemeService.ApplySaved();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell())
        {
            Title = Loc.T("Smuggler's Paradise"),
            Width = 520,
            Height = 680
        };
    }
}
