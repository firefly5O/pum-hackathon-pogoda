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

    [RelayCommand]
    private async Task Zaladuj()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        Komunikat = string.Empty;
        try
        {
            var odp = await _serwis.PobierzAsync();
            Godziny = ZlozWiersze(odp);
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
}
