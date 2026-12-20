using System.Globalization;
using System.Net.Http.Json;
using PogodaKrakow.Models;

namespace PogodaKrakow.Services;

// Jeden HttpClient na całą aplikację. Zarejestrowane jako singleton w MauiProgram.
public class PogodaSerwis
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://api.open-meteo.com/"),
        Timeout = TimeSpan.FromSeconds(10),
    };

    // [SZ] Pamięć ostatniego wyniku (część B: „Ostatni wynik bez sieci").
    private readonly PamiecPogody _pamiec;

    // [SZ] Miasto wybrane przez użytkownika - stąd biorę współrzędne zapytania.
    private readonly WybraneMiasto _miasto;

    public PogodaSerwis(PamiecPogody pamiec, WybraneMiasto miasto)
    {
        _pamiec = pamiec;
        _miasto = miasto;
    }

    // Część zapytania wspólna dla każdej lokalizacji.
    private const string Parametry =
        "&current=temperature_2m,wind_speed_10m,weather_code,precipitation,is_day" +
        "&hourly=temperature_2m" +
        "&forecast_days=1" +
        "&wind_speed_unit=ms" +            // m/s zamiast domyślnych km/h (progi IMGW są w m/s)
        "&timezone=Europe/Warsaw";

    // [SZ] Adres dla wybranego miasta. Jedno zapytanie bierze current + hourly na jeden dzień.
    // InvariantCulture, bo na polskim telefonie 50.06 zamieniłoby się w "50,06" i adres by się zepsuł.
    private string Adres
    {
        get
        {
            var lat = _miasto.Teraz.Szerokosc.ToString("F4", CultureInfo.InvariantCulture);
            var lon = _miasto.Teraz.Dlugosc.ToString("F4", CultureInfo.InvariantCulture);
            return $"v1/forecast?latitude={lat}&longitude={lon}{Parametry}";
        }
    }

    public async Task<OdpowiedzPogoda?> PobierzAsync()
    {
        var dane = await _http.GetFromJsonAsync<OdpowiedzPogoda>(Adres);

        // [SZ] Każdy udany pomiar zapamiętuję (osobno dla każdego miasta), żeby było co pokazać bez sieci.
        if (dane?.Teraz is not null)
        {
            _pamiec.Zapisz(dane.Teraz);
        }

        return dane;
    }

    // [AZ] To samo zapytanie, ale dla podanych współrzędnych (najbliższe miejsce).
    public Task<OdpowiedzPogoda?> PobierzAsync(double szerokosc, double dlugosc)
    {
        // InvariantCulture: na polskim telefonie 50.06 inaczej zamieni się w "50,06" i adres się zepsuje.
        var lat = szerokosc.ToString("F4", CultureInfo.InvariantCulture);
        var lon = dlugosc.ToString("F4", CultureInfo.InvariantCulture);
        return _http.GetFromJsonAsync<OdpowiedzPogoda>($"v1/forecast?latitude={lat}&longitude={lon}{Parametry}");
    }
}
