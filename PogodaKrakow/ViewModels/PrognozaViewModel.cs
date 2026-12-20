using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PogodaKrakow.Models;
using PogodaKrakow.Services;

namespace PogodaKrakow.ViewModels;

// Jeden wiersz listy godzinowej: godzina, kod pogody (ikona i opis robią konwertery), temperatura.
public record WierszGodzinowy(string Godzina, int KodPogody, string Temperatura);

// [AZ] ViewModel strony „Prognoza". Pokazuje prognozę dla miasta wybranego w WybraneMiasto.
public partial class PrognozaViewModel : ObservableObject
{
    private readonly PogodaSerwis _serwis;
    private readonly WybraneMiasto _miasto;

    // Klucz miasta, dla którego lista jest aktualna (żeby nie pokazywać listy poprzedniego miasta).
    private string? _kluczMiasta;

    public PrognozaViewModel(PogodaSerwis serwis, WybraneMiasto miasto)
    {
        _serwis = serwis;
        _miasto = miasto;
    }

    [ObservableProperty]
    private List<WierszGodzinowy> _godziny = new();

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaKomunikat))]
    private string _komunikat = string.Empty;

    public bool MaKomunikat => !string.IsNullOrEmpty(Komunikat);

    // Podpis pod listą: skąd dane i dla jakiego miasta.
    [ObservableProperty]
    private string _zrodlo = string.Empty;

    [RelayCommand]
    private async Task Zaladuj()
    {
        if (IsBusy)
            return;

        IsBusy = true;
        Komunikat = string.Empty;
        try
        {
            var miasto = _miasto.Teraz;
            Zrodlo = $"Dane: Open-Meteo, prognoza dla: {miasto.Nazwa}.";

            if (miasto.Klucz != _kluczMiasta)
            {
                // Inne miasto niż poprzednio: stara lista nie ma prawa zostać na ekranie.
                Godziny = new();
                _kluczMiasta = miasto.Klucz;
            }

            var godzinowa = await _serwis.PobierzAsync();
            Godziny = ZlozGodziny(godzinowa);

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

    // Skleja hourly.time[i] + temperature_2m[i] + weather_code[i].
    // Lista zaczyna się od najbliższej godziny (nie od 00:00) i ma 24 wiersze.
    // „Teraz" bierzemy z odpowiedzi (czas miasta), a nie z zegara telefonu.
    private static List<WierszGodzinowy> ZlozGodziny(OdpowiedzPogoda? odp)
    {
        var h = odp?.Godzinowo;
        if (h is null)
            return new List<WierszGodzinowy>();

        var teraz = DateTime.TryParse(odp?.Teraz?.Czas, CultureInfo.InvariantCulture, DateTimeStyles.None, out var t)
            ? t
            : DateTime.Now;

        var wiersze = new List<WierszGodzinowy>();
        var ile = Math.Min(h.Czas.Count, h.Temperatura.Count);
        for (var i = 0; i < ile && wiersze.Count < 24; i++)
        {
            if (!DateTime.TryParse(h.Czas[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out var godzina)
                || godzina < teraz)
            {
                continue;
            }

            var kod = h.KodPogody is { } kody && i < kody.Count ? kody[i] : -1;
            wiersze.Add(new WierszGodzinowy(
                godzina.ToString("HH:mm", CultureInfo.InvariantCulture),
                kod,
                StopnieC(h.Temperatura[i])));
        }

        return wiersze;
    }

    // −1°  (prawdziwy minus, bez „−0")
    private static string Stopnie(double wartosc)
    {
        var r = Math.Round(wartosc, MidpointRounding.AwayFromZero);
        if (r == 0)
            r = 0;
        return r.ToString("0", CultureInfo.InvariantCulture).Replace('-', '−') + "°";
    }

    // −0,8 °C  (jedno miejsce po przecinku, jak na makiecie)
    private static string StopnieC(double wartosc)
    {
        var r = Math.Round(wartosc, 1, MidpointRounding.AwayFromZero);
        if (r == 0)
            r = 0;
        return r.ToString("0.0", CultureInfo.CurrentCulture).Replace('-', '−') + " °C";
    }
}
