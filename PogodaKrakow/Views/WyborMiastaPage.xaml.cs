using PogodaKrakow.ViewModels;

namespace PogodaKrakow.Views;

/// <summary>
/// [DS] Code-behind ekranu "Wybierz miasto". Bez logiki:
/// podpięcie ViewModelu, odświeżenie listy przy wejściu i okienko z błędem.
/// </summary>
public partial class WyborMiastaPage : ContentPage
{
    private readonly WyborMiastaViewModel _vm;

    // ViewModel z DI (AddTransient w MauiProgram.cs)
    public WyborMiastaPage(WyborMiastaViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;
    }

    // Subskrypcja tylko gdy strona jest widoczna – po zamknięciu nie trzymamy referencji
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _vm.BladWystapil += PokazBlad;
        await _vm.NaPojawienieAsync();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _vm.BladWystapil -= PokazBlad;
    }

    private async void PokazBlad(object? sender, string komunikat)
    {
        // DisplayAlert tylko w wątku UI
        await MainThread.InvokeOnMainThreadAsync(() =>
            DisplayAlert("Wybór miasta", komunikat, "OK"));
    }
}
