using System.Globalization;
using System.Text.Json;
using PogodaKrakow.Models;

namespace PogodaKrakow.Services;

// [SZ] Część B: „Ostatni wynik bez sieci".
// Po każdym udanym pobraniu zapisuję odpowiedź w Preferences (mały JSON).
// Każde miasto ma własny zapis - klucz bierze się z nazwy i współrzędnych,
// więc po przełączeniu miasta bez sieci widać dane tego miasta, a nie poprzedniego.
// Gdy internetu nie ma, aplikacja pokazuje ten zapis razem z godziną,
// o której został zrobiony - dzięki temu użytkownik widzi, że dane nie są świeże.
public class PamiecPogody
{
    private readonly WybraneMiasto _miasto;

    public PamiecPogody(WybraneMiasto miasto)
    {
        _miasto = miasto;
    }

    private string KluczDane => $"ostatnia_pogoda_{_miasto.Teraz.Klucz}";
    private string KluczCzas => $"ostatnia_pogoda_zapisano_{_miasto.Teraz.Klucz}";

    public void Zapisz(PogodaTeraz teraz)
    {
        Preferences.Default.Set(KluczDane, JsonSerializer.Serialize(teraz));
        Preferences.Default.Set(KluczCzas, DateTime.Now.ToString("o", CultureInfo.InvariantCulture));
    }

    // Zwraca null, gdy nic jeszcze nie zapisano albo zapis jest uszkodzony.
    public ZapisanaPogoda? Odczytaj()
    {
        var json = Preferences.Default.Get(KluczDane, string.Empty);
        if (string.IsNullOrEmpty(json))
        {
            return null;
        }

        try
        {
            var dane = JsonSerializer.Deserialize<PogodaTeraz>(json);
            if (dane is null)
            {
                return null;
            }

            var tekstCzasu = Preferences.Default.Get(KluczCzas, string.Empty);
            var zapisano = DateTime.TryParse(tekstCzasu, CultureInfo.InvariantCulture,
                                             DateTimeStyles.RoundtripKind, out var czas)
                ? czas
                : DateTime.MinValue;

            return new ZapisanaPogoda(dane, zapisano);
        }
        catch (JsonException)
        {
            // Zapis z innej wersji aplikacji albo uszkodzony - traktuję jak brak zapisu.
            return null;
        }
    }
}

public record ZapisanaPogoda(PogodaTeraz Dane, DateTime Zapisano)
{
    // Jedno zdanie dla użytkownika: że nie ma sieci i jak stary jest pomiar.
    // Trzymam je tutaj, bo korzystają z niego obie strony.
    public string Opis => Zapisano == DateTime.MinValue
        ? "Brak sieci. Pokazujemy ostatnie zapisane dane."
        : $"Brak sieci. Dane z {Zapisano:HH:mm}, {Wiek.TrimEnd('.')}.";

    private string Wiek
    {
        get
        {
            var minuty = (int)(DateTime.Now - Zapisano).TotalMinutes;
            return minuty switch
            {
                < 1 => "sprzed chwili",
                < 60 => $"sprzed {minuty} min",
                < 1440 => $"sprzed {minuty / 60} godz.",
                _ => "starsze niż doba"
            };
        }
    }
}
