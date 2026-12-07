using CommunityToolkit.Mvvm.ComponentModel;
using PogodaKrakow.Services;

namespace PogodaKrakow.ViewModels;

// Jeden wiersz listy: godzina + temperatura.
public record WierszGodzinowy(string Godzina, double Temperatura);

// [AZ] ViewModel strony „Prognoza na godziny".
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
}
