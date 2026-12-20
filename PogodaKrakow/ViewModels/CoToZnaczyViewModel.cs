using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PogodaKrakow.Models;
using PogodaKrakow.Services;

namespace PogodaKrakow.ViewModels;

// [SZ] Sofiia: ViewModel obowiązkowej strony „Co to znaczy".
// Dwa bloki: temperatura i wiatr, każdy z wartością, progiem, komunikatem i radą.
// Progi i rady biorę z ProgiPogody, żeby cała aplikacja miała jedną skalę.
// Źródło progów: ostrzeżenia IMGW.
public partial class CoToZnaczyViewModel : ObservableObject
{
    private readonly PogodaSerwis _serwis;
    private readonly PamiecPogody _pamiec;

    // [SZ] Wybrane miasto - jego nazwa stoi u góry strony.
    private readonly WybraneMiasto _miasto;

    public CoToZnaczyViewModel(PogodaSerwis serwis, PamiecPogody pamiec, WybraneMiasto miasto)
    {
        _serwis = serwis;
        _pamiec = pamiec;
        _miasto = miasto;

        // [SZ] Po zmianie miasta zmieniam nazwę i pobieram dane nowego miasta.
        NazwaMiasta = _miasto.Teraz.Nazwa;
        _miasto.Zmienilo += async (_, _) =>
        {
            NazwaMiasta = _miasto.Teraz.Nazwa;
            await OdswiezCommand.ExecuteAsync(null);
        };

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

    public string Zrodlo => ProgiPogody.Zrodlo;

    // Podpisy pod paskami: początek i koniec skali.
    public string SkalaTemperaturyOd => $"{ProgiPogody.TemperaturaOd:0} °C";
    public string SkalaTemperaturyDo => $"{ProgiPogody.TemperaturaDo:0} °C";
    public string SkalaWiatruOd => $"{ProgiPogody.WiatrOd:0} m/s";
    public string SkalaWiatruDo => $"{ProgiPogody.WiatrDo:0} m/s";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool isBusy;

    // Czy w ogóle mamy co pokazać (przed pierwszym pobraniem - nie).
    [ObservableProperty]
    private bool saDane;

    // Pasek „dane sprzed chwili, bez sieci".
    [ObservableProperty]
    private bool stareDane;

    [ObservableProperty]
    private string stareDaneTekst = string.Empty;

    // [SZ] Nazwa miasta, dla którego są te wartości - żeby było widać, czyja to pogoda.
    [ObservableProperty]
    private string nazwaMiasta = WybraneMiasto.Domyslne.Nazwa;

    [ObservableProperty]
    private string temperaturaTekst = "--";

    [ObservableProperty]
    private string komunikatTemperatury = string.Empty;

    [ObservableProperty]
    private string przedzialTemperatury = string.Empty;

    [ObservableProperty]
    private string radaTemperatury = string.Empty;

    [ObservableProperty]
    private Color kolorTemperatury = Colors.Gray;

    // Położenie wartości na pasku, od 0 do 1.
    [ObservableProperty]
    private double postepTemperatury;

    [ObservableProperty]
    private string wiatrTekst = "--";

    [ObservableProperty]
    private string komunikatWiatru = string.Empty;

    [ObservableProperty]
    private string przedzialWiatru = string.Empty;

    [ObservableProperty]
    private string radaWiatru = string.Empty;

    [ObservableProperty]
    private Color kolorWiatru = Colors.Gray;

    [ObservableProperty]
    private double postepWiatru;

    private bool MozeOdswiezyc() => !IsBusy;

    [RelayCommand(CanExecute = nameof(MozeOdswiezyc))]
    private async Task OdswiezAsync()
    {
        // Bez internetu nie ma sensu pytać serwera - pokazuję ostatni zapamiętany wynik.
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            if (!PokazZapamietane())
            {
                BladWystapil?.Invoke(this,
                    "Brak połączenia z internetem, a aplikacja nie ma jeszcze zapisanych danych.");
            }

            return;
        }

        IsBusy = true;
        try
        {
            OdpowiedzPogoda? dane = await _serwis.PobierzAsync();

            if (dane?.Teraz is null)
            {
                if (!PokazZapamietane())
                {
                    BladWystapil?.Invoke(this, "Serwer pogody zwrócił puste dane. Spróbuj ponownie za chwilę.");
                }

                return;
            }

            UstawDane(dane.Teraz);
            StareDane = false;
            StareDaneTekst = string.Empty;
        }
        catch (TaskCanceledException)
        {
            if (!PokazZapamietane())
            {
                BladWystapil?.Invoke(this, "Serwer pogody nie odpowiada. Spróbuj ponownie za chwilę.");
            }
        }
        catch (HttpRequestException)
        {
            if (!PokazZapamietane())
            {
                BladWystapil?.Invoke(this, "Nie udało się połączyć z serwerem pogody.");
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Ostatni udany wynik z Preferences. Zwraca false, gdy nic nie zapisano.
    private bool PokazZapamietane()
    {
        var zapis = _pamiec.Odczytaj();
        if (zapis is null)
        {
            return false;
        }

        UstawDane(zapis.Dane);
        StareDane = true;
        StareDaneTekst = zapis.Opis;

        return true;
    }

    private void UstawDane(PogodaTeraz teraz)
    {
        var temperatura = ProgiPogody.DlaTemperatury(teraz.Temperatura);
        TemperaturaTekst = teraz.Temperatura.ToString("0.0", CultureInfo.InvariantCulture) + " °C";
        KomunikatTemperatury = temperatura.Komunikat;
        PrzedzialTemperatury = temperatura.Przedzial;
        RadaTemperatury = temperatura.Rada;
        _nazwaKoloruTemperatury = temperatura.Kolor;
        PostepTemperatury = ProgiPogody.PozycjaTemperatury(teraz.Temperatura);

        var wiatr = ProgiPogody.DlaWiatru(teraz.Wiatr);
        WiatrTekst = teraz.Wiatr.ToString("0.0", CultureInfo.InvariantCulture) + " m/s";
        KomunikatWiatru = wiatr.Komunikat;
        PrzedzialWiatru = wiatr.Przedzial;
        RadaWiatru = wiatr.Rada;
        _nazwaKoloruWiatru = wiatr.Kolor;
        PostepWiatru = ProgiPogody.PozycjaWiatru(teraz.Wiatr);

        UstawKolory();
        SaDane = true;
    }

    // Nazwa z ProgiPogody -> kolor z palety, odpowiedni dla jasnego albo ciemnego motywu.
    private void UstawKolory()
    {
        KolorTemperatury = Paleta.Kolor(_nazwaKoloruTemperatury);
        KolorWiatru = Paleta.Kolor(_nazwaKoloruWiatru);
    }
}
