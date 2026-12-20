using System.Globalization;

namespace PogodaKrakow.Converters;

// [SZ] Odwraca wartość logiczną w wiązaniu: IsVisible="{Binding Ostatni, Converter=...}"
// pokazuje element wtedy, gdy Ostatni jest false.
public class Odwrotnosc : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => value is bool b && !b;
}
