using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PogodaKrakow.Services;

namespace PogodaKrakow.ViewModels;

// [DS] Dmytro: ViewModel głównego ekranu „Pogoda teraz".
// Twoja robota: IsBusy, OdswiezCommand, pola na wartości (temperatura, wiatr, czas),
// potem obsługa błędów (brak sieci, HttpRequestException, TaskCanceledException).
public partial class PogodaViewModel : ObservableObject
{
    private readonly PogodaSerwis _serwis;

    public PogodaViewModel(PogodaSerwis serwis)
    {
        _serwis = serwis;
    }

    // TODO [DS]: [ObservableProperty] bool _isBusy;
    // TODO [DS]: [ObservableProperty] double _temperatura;
    // TODO [DS]: [ObservableProperty] double _wiatr;
    // TODO [DS]: [ObservableProperty] string _czas;
    // TODO [DS]: bool MoznaPobrac() => !IsBusy;
    // TODO [DS]: [RelayCommand(CanExecute = nameof(MoznaPobrac))] async Task Odswiez() { ... }
}
