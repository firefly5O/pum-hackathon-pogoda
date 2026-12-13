namespace PogodaKrakow.Converters;

// [AZ] weather_code (Open-Meteo, WMO) -> emoji.
public class KodPogodyNaIkone : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        if (value is not int kod)
            return "❔";

        return kod switch
        {
            0 => "☀️",
            >= 1 and <= 3 => "⛅",
            45 or 48 => "🌫️",
            >= 51 and <= 67 => "🌧️",   // plan: 51-65; 66-67 (marznący deszcz) dodane
            >= 71 and <= 77 => "❄️",
            >= 80 and <= 82 => "🌧️",   // dodane: przelotny deszcz
            85 or 86 => "❄️",           // dodane: przelotny śnieg
            >= 95 => "⛈️",              // plan: 95; 96 i 99 (burza z gradem) dodane
            _ => "❔"
        };
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => throw new NotSupportedException();
}
