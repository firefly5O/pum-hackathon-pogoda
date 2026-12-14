using PogodaKrakow.Services;

namespace PogodaKrakow;

public partial class App : Application
{
    public App(MotywSerwis motyw)
    {
        InitializeComponent();

        // [DS] Motyw wybrany poprzednio, zanim pokaże się pierwsza strona.
        motyw.Przywroc(this);
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
