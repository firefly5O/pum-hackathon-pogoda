using System.Text.Json.Serialization;

namespace PogodaKrakow.Models;

// [AZ] Odpowiedź Open-Meteo dla prognozy na 7 dni.
// Adres: https://api.open-meteo.com/v1/forecast?latitude=50.06&longitude=19.94
//        &daily=weather_code,temperature_2m_max,temperature_2m_min&forecast_days=7&timezone=auto
public record OdpowiedzDni(
    [property: JsonPropertyName("daily")] PogodaDzienna? Dzienna);

public record PogodaDzienna(
    [property: JsonPropertyName("time")] List<string> Czas,
    [property: JsonPropertyName("weather_code")] List<int>? KodPogody,
    [property: JsonPropertyName("temperature_2m_max")] List<double> Maksimum,
    [property: JsonPropertyName("temperature_2m_min")] List<double> Minimum);
