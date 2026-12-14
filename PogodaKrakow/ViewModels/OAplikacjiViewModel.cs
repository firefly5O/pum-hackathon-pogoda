using CommunityToolkit.Mvvm.ComponentModel;
using PogodaKrakow.Services;

namespace PogodaKrakow.ViewModels;

// [DS] ViewModel strony „O aplikacji": przełącznik ciemnego motywu.
public partial class OAplikacjiViewModel : ObservableObject
{
    private readonly MotywSerwis _motyw;

    public OAplikacjiViewModel(MotywSerwis motyw)
    {
        _motyw = motyw;

        // Pole, a nie właściwość: samo odczytanie stanu nie ma zapisywać wyboru.
        ciemnyMotyw = motyw.CzyCiemny;
    }

    [ObservableProperty]
    private bool ciemnyMotyw;

    // Wywoływane przez CommunityToolkit po przestawieniu przełącznika.
    partial void OnCiemnyMotywChanged(bool value) => _motyw.Ustaw(value);
}
