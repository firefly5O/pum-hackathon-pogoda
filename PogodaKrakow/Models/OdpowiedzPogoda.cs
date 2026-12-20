using System.Text.Json.Serialization;

namespace PogodaKrakow.Models;

// Całа odpowiedź serwera Open-Meteo Forecast.
// Adres: https://api.open-meteo.com/v1/forecast?latitude=50.06&longitude=19.94
//        &current=temperature_2m,wind_speed_10m,weather_code,precipitation,is_day
//        &hourly=temperature_2m,weather_code
//        &forecast_days=2
//        &timezone=auto
public record OdpowiedzPogoda(
    [property: JsonPropertyName("current")] PogodaTeraz Teraz,
    [property: JsonPropertyName("hourly")] PogodaGodzinowo? Godzinowo);

public record PogodaTeraz(
    [property: JsonPropertyName("time")] string Czas,
    [property: JsonPropertyName("temperature_2m")] double Temperatura,
    [property: JsonPropertyName("wind_speed_10m")] double Wiatr,
    [property: JsonPropertyName("weather_code")] int KodPogody,
    [property: JsonPropertyName("precipitation")] double? Opady,
    [property: JsonPropertyName("is_day")] int? Dzien);

public record PogodaGodzinowo(
    [property: JsonPropertyName("time")] List<string> Czas,
    [property: JsonPropertyName("temperature_2m")] List<double> Temperatura,
    [property: JsonPropertyName("weather_code")] List<int>? KodPogody);
