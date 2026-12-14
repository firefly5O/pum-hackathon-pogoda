using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PogodaKrakow.Models;
using PogodaKrakow.Services;

namespace PogodaKrakow.ViewModels;

public partial class PogodaViewModel : ObservableObject
{
    private readonly PogodaSerwis _serwis;

    // [SZ] Część B „Ostatni wynik bez sieci": pamięć ostatniego udanego pomiaru.
    private readonly PamiecPogody _pamiec;

    public PogodaViewModel(PogodaSerwis serwis, PamiecPogody pamiec)
    {
        _serwis = serwis;
        _pamiec = pamiec;

        // [DS] Kolory progów ustawiamy z kodu, więc po zmianie motywu trzeba je wybrać ponownie.
        if (Application.Current is { } aplikacja)
        {
            aplikacja.RequestedThemeChanged += (_, _) => UstawKolory();
        }
    }

    // [DS] Nazwy kolorów ostatniego pomiaru (z ProgiPogody), null = brak danych.
    private string? _nazwaKoloruTemperatury;
    private string? _nazwaKoloruWiatru;

    public event EventHandler<string>? BladWystapil;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool isBusy;

    // Osobna flaga dla RefreshView (pociągnij, aby odświeżyć).
    // RefreshView sam ustawia ją na true przy przeciągnięciu, a my zerujemy ją po pobraniu.
    [ObservableProperty]
    private bool isRefreshing;

    [ObservableProperty]
    private string temperaturaTekst = "--";

    [ObservableProperty]
    private string wiatrTekst = "--";

    [ObservableProperty]
    private string opadyTekst = "";

    [ObservableProperty]
    private string czasPomiaru = "";

    // null, dopóki nie ma danych – inaczej 0 dałoby fałszywe "Bezchmurnie" przed pobraniem
    [ObservableProperty]
    private int? kodPogody;

    // [SZ] Widoczne tylko wtedy, gdy pokazujemy zapis z pamięci, a nie świeże dane.
    [ObservableProperty]
    private bool stareDane;

    [ObservableProperty]
    private string stareDaneTekst = string.Empty;

    // Kolor wartości wg progów IMGW. Szary, dopóki nie ma danych ("--")
    [ObservableProperty]
    private Color kolorTemperatury = Colors.Gray;

    [ObservableProperty]
    private Color kolorWiatru = Colors.Gray;

    // nie da się odświeżyć, gdy trwa pobieranie
    private bool MozeOdswiezyc() => !IsBusy;

    [RelayCommand(CanExecute = nameof(MozeOdswiezyc))]
    private async Task OdswiezAsync()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            // [SZ] Zamiast pustego ekranu pokazujemy ostatni zapisany pomiar.
            if (!PokazZapamietane())
            {
                ZglosBlad("Brak połączenia z internetem. Włącz Wi-Fi lub dane komórkowe i spróbuj ponownie.");
            }

            // wychodzimy przed finally, więc kręciołek RefreshView trzeba schować tutaj
            IsRefreshing = false;
            return;
        }

        IsBusy = true;
        try
        {
            OdpowiedzPogoda? dane = await _serwis.PobierzAsync();

            if (dane?.Teraz is null)
            {
                ZglosBlad("Serwer pogody zwrócił puste dane. Spróbuj ponownie za chwilę.");
                return;
            }

            UstawDane(dane);
            StareDane = false;
            StareDaneTekst = string.Empty;
        }
        catch (TaskCanceledException)
        {
            PokazZapamietane();
            ZglosBlad("Serwer pogody nie odpowiada (przekroczono czas oczekiwania). Spróbuj ponownie za chwilę.");
        }
        catch (HttpRequestException ex)
        {
            PokazZapamietane();

            if (ex.StatusCode is not null)
            {
                ZglosBlad($"Serwer pogody zwrócił błąd ({(int)ex.StatusCode}). Spróbuj ponownie później.");
            }
            else
            {
                ZglosBlad("Nie udało się połączyć z serwerem pogody. Sprawdź połączenie z internetem.");
            }
        }
        catch (Exception)
        {
            ZglosBlad("Wystąpił nieoczekiwany błąd podczas pobierania pogody.");
        }
        finally
        {
            // zawsze chowamy oba wskaźniki ładowania, także po błędzie
            IsBusy = false;
            IsRefreshing = false;
        }
    }

    
    private void UstawDane(OdpowiedzPogoda dane)
    {
        var teraz = dane.Teraz;

        TemperaturaTekst = $"{teraz.Temperatura:0.0} °C";
        WiatrTekst = $"{teraz.Wiatr:0.0} m/s";
        OpadyTekst = teraz.Opady is double opady
            ? $"Opady: {opady:0.0} mm"
            : "Opady: brak danych";
        KodPogody = teraz.KodPogody;

        CzasPomiaru = DateTime.TryParse(teraz.Czas, CultureInfo.InvariantCulture, DateTimeStyles.None, out var czas)
            ? $"Pomiar z godziny {czas:HH:mm}"
            : $"Pomiar: {teraz.Czas}";

        // Ta sama skala co na stronie "Co to znaczy" – progi są tylko w ProgiPogody
        _nazwaKoloruTemperatury = ProgiPogody.DlaTemperatury(teraz.Temperatura).Kolor;
        _nazwaKoloruWiatru = ProgiPogody.DlaWiatru(teraz.Wiatr).Kolor;
        UstawKolory();
    }

    // Nazwa z ProgiPogody -> kolor z palety, odpowiedni dla jasnego albo ciemnego motywu.
    private void UstawKolory()
    {
        KolorTemperatury = Paleta.Kolor(_nazwaKoloruTemperatury);
        KolorWiatru = Paleta.Kolor(_nazwaKoloruWiatru);
    }

    // [SZ] Ostatni udany pomiar z Preferences. Zwraca false, gdy nic nie zapisano.
    private bool PokazZapamietane()
    {
        var zapis = _pamiec.Odczytaj();
        if (zapis is null)
        {
            return false;
        }

        UstawDane(new OdpowiedzPogoda(zapis.Dane, null));
        StareDane = true;
        StareDaneTekst = zapis.Opis;

        return true;
    }

    private void ZglosBlad(string komunikat)
    {
        BladWystapil?.Invoke(this, komunikat);
    }
}
