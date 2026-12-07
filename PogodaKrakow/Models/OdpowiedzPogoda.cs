using System.Text.Json.Serialization;

namespace PogodaKrakow.Models;

// [SZ] TODO: tu będzie rekord pod odpowiedź Open-Meteo Forecast.
// Adres: https://api.open-meteo.com/v1/forecast?latitude=50.06&longitude=19.94
//        &current=temperature_2m,wind_speed_10m,weather_code,precipitation,is_day
//        &hourly=temperature_2m
//        &forecast_days=1
//        &wind_speed_unit=ms
//        &timezone=Europe/Warsaw
// Pola z JSON opisujemy przez JsonPropertyName.
public record OdpowiedzPogoda();
