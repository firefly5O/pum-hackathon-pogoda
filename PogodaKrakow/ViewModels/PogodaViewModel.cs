using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PogodaKrakow.Models;
using PogodaKrakow.Services;

namespace PogodaKrakow.ViewModels;

public partial class PogodaViewModel : ObservableObject
{
    private readonly PogodaSerwis _serwis;

    public PogodaViewModel(PogodaSerwis serwis)
    {
        _serwis = serwis;
    }

    public event EventHandler<string>? BladWystapil;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(OdswiezCommand))]
    private bool isBusy;

    [ObservableProperty]
    private string temperaturaTekst = "--";

    [ObservableProperty]
    private string wiatrTekst = "--";

    [ObservableProperty]
    private string opadyTekst = "";

    [ObservableProperty]
    private string czasPomiaru = "";

    [ObservableProperty]
    private int kodPogody;

    // nie da się odświeżyć, gdy trwa pobieranie
    private bool MozeOdswiezyc() => !IsBusy;

    [RelayCommand(CanExecute = nameof(MozeOdswiezyc))]
    private async Task OdswiezAsync()
    {
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            ZglosBlad("Brak połączenia z internetem. Włącz Wi-Fi lub dane komórkowe i spróbuj ponownie.");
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
        }
        catch (TaskCanceledException)
        {
            ZglosBlad("Serwer pogody nie odpowiada (przekroczono czas oczekiwania). Spróbuj ponownie za chwilę.");
        }
        catch (HttpRequestException ex)
        {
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
            IsBusy = false;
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
    }

    private void ZglosBlad(string komunikat)
    {
        BladWystapil?.Invoke(this, komunikat);
    }
}
