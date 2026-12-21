using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PogodaKrakow.Models;
using PogodaKrakow.Services;

namespace PogodaKrakow.ViewModels;

// Jeden wiersz listy godzinowej: godzina, kod pogody (ikona i opis robią konwertery), temperatura.
public record WierszGodzinowy(string Godzina, string Ikona, int KodPogody, string Temperatura, bool Ostatni);

// Jeden wiersz listy 7 dni: minimum (szare) i maksimum (ciemniejsze, większe) bez podpisów.
public record WierszDnia(string Dzien, int KodPogody, string Minimum, string Maksimum, bool Ostatni);

// [AZ] ViewModel strony „Prognoza". Pokazuje prognozę dla miasta wybranego w WybraneMiasto.
public partial class PrognozaViewModel : ObservableObject
{
    private static readonly string[] SkrotyDni = { "Nd", "Pn", "Wt", "Śr", "Czw", "Pt", "Sob" };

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
    [NotifyPropertyChangedFor(nameof(PokazKarteGodzin))]
    private List<WierszGodzinowy> _godziny = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PokazKarteDni))]
    private List<WierszDnia> _dni = new();

    // Przełącznik Godziny | Dni. Domyślnie widać godziny (strona ustawia to przy każdym wejściu).
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PokazGodziny))]
    [NotifyPropertyChangedFor(nameof(PokazKarteGodzin))]
    [NotifyPropertyChangedFor(nameof(PokazKarteDni))]
    private bool _pokazDni;

    public bool PokazGodziny => !PokazDni;

    // [SZ] Pusta biała karta bez sieci wyglądała jak błąd - karta pojawia się dopiero z danymi.
    public bool PokazKarteGodzin => PokazGodziny && Godziny.Count > 0;

    public bool PokazKarteDni => PokazDni && Dni.Count > 0;

    [RelayCommand]
    private void WybierzGodziny() => PokazDni = false;

    [RelayCommand]
    private void WybierzDni() => PokazDni = true;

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

        var miasto = _miasto.Teraz;
        Zrodlo = $"Dane: Open-Meteo, prognoza dla: {miasto.Nazwa}.";

        if (miasto.Klucz != _kluczMiasta)
        {
            // Inne miasto niż poprzednio: stara lista nie ma prawa zostać na ekranie.
            Godziny = new();
            Dni = new();
            _kluczMiasta = miasto.Klucz;
        }

        // [SZ] Sieć sprawdzamy PRZED zapytaniem — tak samo jak na stronie głównej,
        // inaczej użytkownik czeka 10 s na timeout, zanim zobaczy komunikat.
        // Sprawdzenie jest PO podmianie miasta, żeby bez sieci nie została lista poprzedniego miasta.
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            Komunikat = "Brak połączenia z internetem. Włącz Wi-Fi lub dane komórkowe i spróbuj ponownie.";
            return;
        }

        IsBusy = true;
        Komunikat = string.Empty;
        try
        {
            var godzinowa = await _serwis.PobierzAsync();
            Godziny = ZlozGodziny(godzinowa);
            var dzienna = await _serwis.PobierzDniAsync();
            Dni = ZlozDni(dzienna);

            if (Godziny.Count == 0 && Dni.Count == 0)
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

            // [SZ] Pora doby prosto z API (is_day): bez tego w nocy świeciło słońce.
            var dzien = h.Dzien is not { } doba || i >= doba.Count || doba[i] == 1;

            wiersze.Add(new WierszGodzinowy(
                godzina.ToString("HH:mm", CultureInfo.InvariantCulture),
                Converters.KodPogodyNaIkone.Dla(kod, dzien),
                kod,
                StopnieC(h.Temperatura[i]),
                Ostatni: false));
        }

        return OznaczOstatni(wiersze, (w, ostatni) => w with { Ostatni = ostatni });
    }

    // Dzienna prognoza: skrót dnia po polsku (jak na makiecie), pierwszy wiersz to „Dziś".
    private static List<WierszDnia> ZlozDni(OdpowiedzDni? odp)
    {
        var d = odp?.Dzienna;
        if (d is null)
            return new List<WierszDnia>();

        var wiersze = new List<WierszDnia>();
        var ile = Math.Min(d.Czas.Count, Math.Min(d.Minimum.Count, d.Maksimum.Count));
        for (var i = 0; i < ile; i++)
        {
            var dzien = i == 0
                ? "Dziś"
                : DateTime.TryParse(d.Czas[i], CultureInfo.InvariantCulture, DateTimeStyles.None, out var data)
                    ? SkrotyDni[(int)data.DayOfWeek]
                    : d.Czas[i];

            var kod = d.KodPogody is { } kody && i < kody.Count ? kody[i] : -1;
            wiersze.Add(new WierszDnia(dzien, kod, Stopnie(d.Minimum[i]), Stopnie(d.Maksimum[i]), Ostatni: false));
        }

        return OznaczOstatni(wiersze, (w, ostatni) => w with { Ostatni = ostatni });
    }

    // [SZ] Ostatni wiersz listy nie rysuje pod sobą kreski — inaczej wisi nad pustym miejscem.
    private static List<T> OznaczOstatni<T>(List<T> lista, Func<T, bool, T> zOstatnim)
    {
        if (lista.Count > 0)
            lista[^1] = zOstatnim(lista[^1], true);

        return lista;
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
