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
        "&hourly=temperature_2m,weather_code,is_day" +   // [SZ] is_day: ikona nocna   // [AZ] weather_code: ikona i opis w każdej godzinie
        "&forecast_days=2" +                      // [AZ] dwa dni, żeby wieczorem lista od najbliższej godziny miała 24 wiersze
        "&wind_speed_unit=ms" +            // m/s zamiast domyślnych km/h (progi IMGW są w m/s)
        "&timezone=auto";                 // [AZ] czas miasta, nie Warszawy (np. Kijów)

    // [SZ] Adres dla wybranego miasta. Jedno zapytanie bierze current + hourly na dwa dni.
    // InvariantCulture, bo na polskim telefonie 50.06 zamieniłoby się w "50,06" i adres by się zepsuł.
    private string Adres => $"v1/forecast?{Pozycja}{Parametry}";

    // [AZ] Współrzędne wybranego miasta jako fragment adresu (wspólne dla obu zapytań).
    private string Pozycja
    {
        get
        {
            var lat = _miasto.Teraz.Szerokosc.ToString("F4", CultureInfo.InvariantCulture);
            var lon = _miasto.Teraz.Dlugosc.ToString("F4", CultureInfo.InvariantCulture);
            return $"latitude={lat}&longitude={lon}";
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

    // [AZ] Prognoza na 7 dni dla wybranego miasta. Osobne zapytanie (daily),
    // bo wartości dzienne nie są częścią zapytania o bieżącą pogodę.
    public Task<OdpowiedzDni?> PobierzDniAsync() =>
        _http.GetFromJsonAsync<OdpowiedzDni>(
            $"v1/forecast?{Pozycja}" +
            "&daily=weather_code,temperature_2m_max,temperature_2m_min" +
            "&forecast_days=7" +
            "&timezone=auto");
}
