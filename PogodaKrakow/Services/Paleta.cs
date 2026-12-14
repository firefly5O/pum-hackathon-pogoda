namespace PogodaKrakow.Services;

// [DS] Kolor progu z palety (Colors.xaml) po nazwie z ProgiPogody.
// Kolory ustawiane z kodu nie korzystają z AppThemeBinding, dlatego wariant
// dla ciemnego motywu wybieramy tutaj: ta sama nazwa z końcówką "Ciemny".
public static class Paleta
{
    private const string KoncowkaCiemny = "Ciemny";

    // Szary, gdy nie ma jeszcze danych (nazwa = null) albo nazwy nie ma w palecie.
    public static Color Kolor(string? nazwa)
    {
        if (nazwa is null || Application.Current is not { } aplikacja)
        {
            return Colors.Gray;
        }

        if (aplikacja.RequestedTheme == AppTheme.Dark
            && aplikacja.Resources.TryGetValue(nazwa + KoncowkaCiemny, out var ciemny)
            && ciemny is Color kolorCiemny)
        {
            return kolorCiemny;
        }

        return aplikacja.Resources.TryGetValue(nazwa, out var jasny) && jasny is Color kolorJasny
            ? kolorJasny
            : Colors.Gray;
    }
}
