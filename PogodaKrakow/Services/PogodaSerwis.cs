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

    public PogodaSerwis(PamiecPogody pamiec)
    {
        _pamiec = pamiec;
    }

    // Część zapytania wspólna dla każdej lokalizacji.
    private const string Parametry =
        "&current=temperature_2m,wind_speed_10m,weather_code,precipitation,is_day" +
        "&hourly=temperature_2m" +
        "&forecast_days=1" +
        "&wind_speed_unit=ms" +            // m/s zamiast domyślnych km/h (progi IMGW są w m/s)
        "&timezone=Europe/Warsaw";

    // Kraków: 50.06, 19.94. Jedno zapytanie bierze current + hourly na jeden dzień.
    private const string Adres = "v1/forecast?latitude=50.06&longitude=19.94" + Parametry;

    public async Task<OdpowiedzPogoda?> PobierzAsync()
    {
        var dane = await _http.GetFromJsonAsync<OdpowiedzPogoda>(Adres);

        // [SZ] Każdy udany pomiar dla Krakowa zapamiętuję, żeby było co pokazać bez sieci.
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
