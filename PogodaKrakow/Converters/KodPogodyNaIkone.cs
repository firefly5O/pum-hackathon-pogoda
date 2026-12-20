namespace PogodaKrakow.Converters;

// [AZ] weather_code (Open-Meteo, WMO) -> emoji.
public class KodPogodyNaIkone : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        if (value is not int kod)
            return "❔";

        return Dla(kod, dzien: true);
    }

    // [SZ] Ta sama tabela, ale z porą doby: w nocy czyste niebo to księżyc, a nie słońce.
    public static string Dla(int kod, bool dzien)
    {
        if (!dzien)
        {
            if (kod == 0 || kod == 1)
                return "🌙";
            if (kod == 2)
                return "☁️";
        }

        return kod switch
        {
            0 => "☀️",
            1 => "🌤️",                 // [SZ] przeważnie bezchmurnie
            2 => "⛅",                  // [SZ] częściowe zachmurzenie
            3 => "☁️",                  // [SZ] pochmurno - ikona musi zgadzać się z opisem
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
