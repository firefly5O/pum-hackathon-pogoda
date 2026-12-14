namespace PogodaKrakow.Services;

// [DS] Motyw aplikacji: jasny albo ciemny.
// Wybór zapisuję w Preferences, więc po ponownym uruchomieniu zostaje ten sam.
// Dopóki użytkownik nic nie wybrał, aplikacja ma motyw systemu.
public class MotywSerwis
{
    private const string KluczCiemny = "motyw_ciemny";

    // Czy teraz widać ciemny motyw (z wyboru użytkownika albo z systemu).
    public bool CzyCiemny => Application.Current?.RequestedTheme == AppTheme.Dark;

    // Wywoływane raz, przy starcie aplikacji (App.xaml.cs).
    public void Przywroc(Application aplikacja)
    {
        if (Preferences.Default.ContainsKey(KluczCiemny))
        {
            aplikacja.UserAppTheme = NaMotyw(Preferences.Default.Get(KluczCiemny, false));
        }
    }

    public void Ustaw(bool ciemny)
    {
        Preferences.Default.Set(KluczCiemny, ciemny);

        // Zmiana UserAppTheme od razu przelicza wszystkie AppThemeBinding.
        if (Application.Current is { } aplikacja)
        {
            aplikacja.UserAppTheme = NaMotyw(ciemny);
        }
    }

    private static AppTheme NaMotyw(bool ciemny) => ciemny ? AppTheme.Dark : AppTheme.Light;
}
