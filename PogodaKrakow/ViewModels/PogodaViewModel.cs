using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PogodaKrakow.Models;
using PogodaKrakow.Services;

namespace PogodaKrakow.ViewModels;

public partial class PogodaViewModel : ObservableObject
{
    // Serwis Sofii – wstrzykiwany przez DI (AddSingleton<PogodaSerwis> w MauiProgram)
    private readonly PogodaSerwis _serwis;

    public PogodaViewModel(PogodaSerwis serwis)
    {
        _serwis = serwis;
    }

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
        IsBusy = true;
        try
        {
            OdpowiedzPogoda? dane = await _serwis.PobierzAsync();

            if (dane?.Current is not null)
            {
                UstawDane(dane);
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void UstawDane(OdpowiedzPogoda dane)
    {
        var teraz = dane.Current;

        // "0.0" formatuje wg kultury telefonu (w Polsce z przecinkiem: 3,5)
        TemperaturaTekst = $"{teraz.Temperature2m:0.0} °C";
        WiatrTekst = $"{teraz.WindSpeed10m:0.0} m/s";
        OpadyTekst = teraz.Precipitation is double opady
            ? $"Opady: {opady:0.0} mm"
            : "Opady: brak danych";
        KodPogody = teraz.WeatherCode;

        // API zwraca czas w formacie ISO, np. "2026-12-07T09:45"
        CzasPomiaru = DateTime.TryParse(teraz.Time, CultureInfo.InvariantCulture, DateTimeStyles.None, out var czas)
            ? $"Pomiar z godziny {czas:HH:mm}"
            : $"Pomiar: {teraz.Time}";
    }
}
