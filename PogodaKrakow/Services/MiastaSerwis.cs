using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace PogodaKrakow.Services;

/// <summary>
/// [DS] Serwis wyszukiwania miast (geokodowanie Open-Meteo).
/// Osobny od PogodaSerwis: własny HttpClient z innym adresem bazowym.
/// Rejestrowany jako singleton, więc HttpClient powstaje raz na całą aplikację.
/// Wyjątki (HttpRequestException, TaskCanceledException) NIE są tu łapane –
/// obsługuje je ViewModel, tak samo jak na ekranie "Pogoda teraz".
/// </summary>
public class MiastaSerwis
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri("https://geocoding-api.open-meteo.com/"),
        Timeout = TimeSpan.FromSeconds(10) // po 10 s HttpClient rzuca TaskCanceledException
    };

    /// <summary>
    /// Szuka miast po fragmencie nazwy, np. "Krak".
    /// Zwraca pustą listę, gdy nic nie znaleziono (API wtedy w ogóle nie wysyła pola "results").
    /// </summary>
    /// <param name="tekst">Wpisany tekst (min. 1 znak).</param>
    /// <param name="token">Pozwala anulować stare zapytanie, gdy użytkownik pisze dalej.</param>
    public async Task<IReadOnlyList<MiastoZApi>> SzukajAsync(string tekst, CancellationToken token = default)
    {
        if (string.IsNullOrWhiteSpace(tekst))
            return [];

        // EscapeDataString: polskie znaki i spacje muszą być zakodowane w adresie
        string adres = $"v1/search?name={Uri.EscapeDataString(tekst.Trim())}&count=10&language=pl&format=json";

        OdpowiedzGeokodowanie? odpowiedz =
            await _http.GetFromJsonAsync<OdpowiedzGeokodowanie>(adres, token);

        return odpowiedz?.Wyniki ?? [];
    }
}

/// <summary>Cała odpowiedź API: interesuje nas tylko tablica "results".</summary>
public record OdpowiedzGeokodowanie(
    [property: JsonPropertyName("results")] List<MiastoZApi>? Wyniki);

/// <summary>
/// Jedno miasto z API. Dzięki language=pl kraj przychodzi po polsku ("Polska", "Ukraina").
/// </summary>
public record MiastoZApi(
    [property: JsonPropertyName("name")] string Nazwa,
    [property: JsonPropertyName("latitude")] double Szerokosc,
    [property: JsonPropertyName("longitude")] double Dlugosc,
    [property: JsonPropertyName("country")] string? Kraj);
