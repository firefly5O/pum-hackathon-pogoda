using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PogodaKrakow.Models;
using PogodaKrakow.Services;

namespace PogodaKrakow.ViewModels;

// Jeden wiersz listy: godzina + temperatura.
public record WierszGodzinowy(string Godzina, double Temperatura);

// [AZ] ViewModel strony „Prognoza na godziny".
// Skleja dwie listy z odpowiedzi: hourly.time[i] + hourly.temperature_2m[i].
public partial class PrognozaViewModel : ObservableObject
{
    private readonly PogodaSerwis _serwis;

    private const double KrakowSzerokosc = 50.06;
    private const double KrakowDlugosc = 19.94;

    public PrognozaViewModel(PogodaSerwis serwis)
    {
        _serwis = serwis;
    }

    [ObservableProperty]
    private List<WierszGodzinowy> _godziny = new();

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _komunikat = string.Empty;

    // Opis na ekranie: skąd wzięła się lokalizacja (GPS albo Kraków z powodu odmowy).
    [ObservableProperty]
    private string _opisLokalizacji = string.Empty;

    // Teraz.KodPogody (weather_code), -1 = brak danych; ikonę robi KodPogodyNaIkone.
    [ObservableProperty]
    private int _kodPogody = -1;

    [RelayCommand]
    private async Task Zaladuj()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        Komunikat = string.Empty;
        try
        {
            var (szerokosc, dlugosc) = await UstalLokalizacjeAsync();
            var odp = await _serwis.PobierzAsync(szerokosc, dlugosc);
            Godziny = ZlozWiersze(odp);
            KodPogody = odp?.Teraz?.KodPogody ?? -1;
            if (Godziny.Count == 0)
                Komunikat = "Brak danych prognozy.";
        }
        catch (HttpRequestException)
        {
            Komunikat = "Nie udało się pobrać prognozy (brak sieci albo błąd serwera).";
        }
        catch (TaskCanceledException)
        {
            Komunikat = "Serwer odpowiada zbyt długo. Spróbuj ponownie.";
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Model SZ: Godzinowo.Czas (godziny) + Godzinowo.Temperatura.
    private static List<WierszGodzinowy> ZlozWiersze(OdpowiedzPogoda? odp)
    {
        var h = odp?.Godzinowo;
        if (h is null)
            return new List<WierszGodzinowy>();

        return h.Czas
            .Zip(h.Temperatura, (czas, temp) => new WierszGodzinowy(FormatujGodzine(czas), temp))
            .ToList();
    }

    // "2026-12-07T14:00" -> "14:00"
    private static string FormatujGodzine(string czas) =>
        DateTime.TryParse(czas, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
            ? d.ToString("HH:mm", CultureInfo.InvariantCulture)
            : czas;

    // Najbliższe miejsce: GPS, a przy odmowie / braku GPS — fallback na Kraków z komunikatem.
    private async Task<(double Szerokosc, double Dlugosc)> UstalLokalizacjeAsync()
    {
        try
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
                return Krakow("Brak zgody na lokalizację. Pokazuję prognozę dla Krakowa.");

            var zadanie = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var miejsce = await Geolocation.Default.GetLocationAsync(zadanie);
            if (miejsce is null)
                return Krakow("Nie udało się ustalić położenia. Pokazuję prognozę dla Krakowa.");

            OpisLokalizacji = $"Twoje położenie: {miejsce.Latitude:F2}, {miejsce.Longitude:F2}";
            return (miejsce.Latitude, miejsce.Longitude);
        }
        catch (FeatureNotSupportedException)
        {
            return Krakow("To urządzenie nie obsługuje lokalizacji. Pokazuję prognozę dla Krakowa.");
        }
        catch (FeatureNotEnabledException)
        {
            return Krakow("Lokalizacja jest wyłączona. Pokazuję prognozę dla Krakowa.");
        }
        catch (PermissionException)
        {
            return Krakow("Brak zgody na lokalizację. Pokazuję prognozę dla Krakowa.");
        }
    }

    private (double, double) Krakow(string wyjasnienie)
    {
        OpisLokalizacji = wyjasnienie;
        return (KrakowSzerokosc, KrakowDlugosc);
    }
}
