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

    // Kraków: 50.06, 19.94. Jedno zapytanie bierze current + hourly na jeden dzień.
    private const string Adres =
        "v1/forecast?latitude=50.06&longitude=19.94" +
        "&current=temperature_2m,wind_speed_10m,weather_code,precipitation,is_day" +
        "&hourly=temperature_2m" +
        "&forecast_days=1" +
        "&wind_speed_unit=ms" +            // m/s zamiast domyślnych km/h (progi IMGW są w m/s)
        "&timezone=Europe/Warsaw";

    public Task<OdpowiedzPogoda?> PobierzAsync() =>
        _http.GetFromJsonAsync<OdpowiedzPogoda>(Adres);
}
