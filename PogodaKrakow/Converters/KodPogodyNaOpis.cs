using System.Globalization;

namespace PogodaKrakow.Converters;

// Konwerter kodu pogody WMO (int, pole weather_code z Open-Meteo)
// na krótki opis po polsku, np. 61 -> "Deszcz".
// Użycie w XAML: Text="{Binding KodPogody, Converter={StaticResource KodPogodyNaOpis}}"
public class KodPogodyNaOpis : IValueConverter
{
    // Zamiana int -> string (ViewModel -> ekran)
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        // null = dane jeszcze nie przyszły, więc nic nie piszemy
        if (value is null)
            return "";

        if (value is not int kod)
            return "Brak opisu";

        // switch expression: kilka kodów WMO może mieć ten sam opis
        return kod switch
        {
            0 => "Bezchmurnie",
            1 => "Przeważnie słonecznie",
            2 => "Częściowe zachmurzenie",
            3 => "Pochmurno",
            45 or 48 => "Mgła",
            51 or 53 or 55 => "Mżawka",
            56 or 57 => "Marznąca mżawka",
            61 or 63 or 65 => "Deszcz",
            66 or 67 => "Marznący deszcz",
            71 or 73 or 75 => "Śnieg",
            77 => "Ziarna śniegu",
            80 or 81 or 82 => "Przelotne opady deszczu",
            85 or 86 => "Przelotne opady śniegu",
            95 => "Burza",
            96 or 99 => "Burza z gradem",
            _ => "Brak opisu" // każdy inny kod
        };
    }

    // Odwrotna zamiana nie jest potrzebna: Label tylko wyświetla tekst
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
