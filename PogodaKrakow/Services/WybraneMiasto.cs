using System.Globalization;
using System.Text.Json;

namespace PogodaKrakow.Services;

// [SZ] Jedno miasto, dla którego pokazujemy pogodę, oraz lista ulubionych.
// Nazwa i współrzędne pochodzą z wyszukiwarki miast (geocoding Open-Meteo).
public record Miasto(string Nazwa, double Szerokosc, double Dlugosc, string Kraj)
{
    // Krótki, stały tekst identyfikujący miasto. Używam go jako klucza pamięci
    // (osobny zapis pogody dla każdego miasta) i do porównywania miast między sobą.
    // InvariantCulture, bo na polskim telefonie 50,06 i 50.06 dałyby dwa różne klucze.
    public string Klucz =>
        $"{Nazwa}_{Szerokosc.ToString("F2", CultureInfo.InvariantCulture)}" +
        $"_{Dlugosc.ToString("F2", CultureInfo.InvariantCulture)}";
}

// [SZ] Wybrane miasto i ulubione miasta trzymam w Preferences jako mały JSON,
// dzięki czemu po zamknięciu aplikacji wybór zostaje.
public class WybraneMiasto
{
    private const string KluczWybrane = "wybrane_miasto";
    private const string KluczUlubione = "ulubione_miasta";

    // Przy pierwszym uruchomieniu pokazujemy Kraków - to nasze miasto z zadania.
    public static readonly Miasto Domyslne = new("Kraków", 50.06, 19.94, "Polska");

    private List<Miasto> _ulubione;

    public WybraneMiasto()
    {
        Teraz = Odczytaj<Miasto>(KluczWybrane) ?? Domyslne;
        _ulubione = Odczytaj<List<Miasto>>(KluczUlubione) ?? new List<Miasto> { Domyslne };
    }

    // Miasto, dla którego pobieramy pogodę.
    public Miasto Teraz { get; private set; }

    // Zgłaszane po zmianie miasta - strony odświeżają wtedy nazwę i dane.
    public event EventHandler? Zmienilo;

    public IReadOnlyList<Miasto> Ulubione => _ulubione;

    public void Ustaw(Miasto miasto)
    {
        if (miasto.Klucz == Teraz.Klucz)
        {
            return;
        }

        Teraz = miasto;
        Preferences.Default.Set(KluczWybrane, JsonSerializer.Serialize(miasto));
        Zmienilo?.Invoke(this, EventArgs.Empty);
    }

    public bool CzyUlubione(Miasto miasto) => _ulubione.Any(m => m.Klucz == miasto.Klucz);

    // Jedno dotknięcie serca: dodaje albo usuwa miasto z ulubionych.
    public void PrzelaczUlubione(Miasto miasto)
    {
        if (CzyUlubione(miasto))
        {
            _ulubione = _ulubione.Where(m => m.Klucz != miasto.Klucz).ToList();
        }
        else
        {
            _ulubione = _ulubione.Append(miasto).ToList();
        }

        Preferences.Default.Set(KluczUlubione, JsonSerializer.Serialize(_ulubione));
    }

    private static T? Odczytaj<T>(string klucz) where T : class
    {
        var json = Preferences.Default.Get(klucz, string.Empty);
        if (string.IsNullOrEmpty(json))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<T>(json);
        }
        catch (JsonException)
        {
            // Zapis z innej wersji aplikacji - traktuję jak brak zapisu.
            return null;
        }
    }
}
