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

    public CoToZnaczyViewModel(PogodaSerwis serwis)
    {
        _serwis = serwis;
    }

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
            BladWystapil?.Invoke(this, "Brak połączenia z internetem.");
            return;
        }

        IsBusy = true;
        try
        {
            OdpowiedzPogoda? dane = await _serwis.PobierzAsync();

            if (dane?.Teraz is null)
            {
                BladWystapil?.Invoke(this, "Serwer pogody zwrócił puste dane. Spróbuj ponownie za chwilę.");

                return;
            }

            UstawDane(dane.Teraz);
        }
        catch (TaskCanceledException)
        {
            BladWystapil?.Invoke(this, "Serwer pogody nie odpowiada. Spróbuj ponownie za chwilę.");
        }
        catch (HttpRequestException)
        {
            BladWystapil?.Invoke(this, "Nie udało się połączyć z serwerem pogody.");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void UstawDane(PogodaTeraz teraz)
    {
        var temperatura = ProgiPogody.DlaTemperatury(teraz.Temperatura);
        TemperaturaTekst = teraz.Temperatura.ToString("0.0", CultureInfo.InvariantCulture) + " °C";
        KomunikatTemperatury = temperatura.Komunikat;
        PrzedzialTemperatury = temperatura.Przedzial;
        RadaTemperatury = temperatura.Rada;
        KolorTemperatury = Kolor(temperatura.Kolor);
        PostepTemperatury = ProgiPogody.PozycjaTemperatury(teraz.Temperatura);

        var wiatr = ProgiPogody.DlaWiatru(teraz.Wiatr);
        WiatrTekst = teraz.Wiatr.ToString("0.0", CultureInfo.InvariantCulture) + " m/s";
        KomunikatWiatru = wiatr.Komunikat;
        PrzedzialWiatru = wiatr.Przedzial;
        RadaWiatru = wiatr.Rada;
        KolorWiatru = Kolor(wiatr.Kolor);
        PostepWiatru = ProgiPogody.PozycjaWiatru(teraz.Wiatr);

        SaDane = true;
    }

    // Kolor przedziału jest w palecie aplikacji (Colors.xaml), a ProgiPogody podaje
    // tylko jego nazwę. Dzięki temu kolory są w jednym miejscu, razem z resztą motywu.
    private static Color Kolor(string nazwaKoloru) =>
        Application.Current?.Resources.TryGetValue(nazwaKoloru, out var wartosc) == true && wartosc is Color kolor
            ? kolor
            : Colors.Gray;
}
