using CommunityToolkit.Mvvm.ComponentModel;
using PogodaKrakow.Services;

namespace PogodaKrakow.ViewModels;

// [AZ] Andrii: ViewModel strony „Prognoza na godziny".
// Sklejasz dwa listy z odpowiedzi: hourly.time[i] + hourly.temperature_2m[i]
// → jedno List<WierszGodzinowy> dla CollectionView.
public partial class PrognozaViewModel : ObservableObject
{
    private readonly PogodaSerwis _serwis;

    public PrognozaViewModel(PogodaSerwis serwis)
    {
        _serwis = serwis;
    }

    // TODO [AZ]: public record WierszGodzinowy(string Godzina, double Temperatura);
    // TODO [AZ]: [ObservableProperty] List<WierszGodzinowy> _godziny = new();
    // TODO [AZ]: metoda Zaladuj() woła _serwis.PobierzAsync() i zip-uje listy.
}
