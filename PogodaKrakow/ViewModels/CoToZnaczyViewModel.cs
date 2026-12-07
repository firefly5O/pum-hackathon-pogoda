using CommunityToolkit.Mvvm.ComponentModel;
using PogodaKrakow.Services;

namespace PogodaKrakow.ViewModels;

// [SZ] Sofiia: ViewModel obowiązkowej strony „Co to znaczy".
// Dwa bloki: temperatura i wiatr, każdy z wartością, progiem, komunikatem i radą.
// Źródło progów: ostrzeżenia IMGW.
public partial class CoToZnaczyViewModel : ObservableObject
{
    private readonly PogodaSerwis _serwis;

    public CoToZnaczyViewModel(PogodaSerwis serwis)
    {
        _serwis = serwis;
    }

    // TODO [SZ]: pola Temperatura, Wiatr, KomunikatTemp, RadaTemp, KomunikatWiatr, RadaWiatr.
    // TODO [SZ]: logika progów (switch po wartości) → komunikat i rada po polsku.
}
