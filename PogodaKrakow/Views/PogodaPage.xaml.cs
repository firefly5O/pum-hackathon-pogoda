using PogodaKrakow.ViewModels;

namespace PogodaKrakow.Views;

public partial class PogodaPage : ContentPage
{
    private readonly PogodaViewModel _vm;

    // ViewModel przychodzi z DI (rejestracja w MauiProgram.cs)
    public PogodaPage(PogodaViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;

        // ViewModel zgłasza błąd zdarzeniem, a strona pokazuje DisplayAlert
        _vm.BladWystapil += PokazBlad;
    }

    // Za każdym wejściem na zakładkę pobieramy świeże dane
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // CanExecute = false, gdy pobieranie już trwa – wtedy nie startujemy drugi raz
        if (_vm.OdswiezCommand.CanExecute(null))
        {
            await _vm.OdswiezCommand.ExecuteAsync(null);
        }
    }

    // Okienko z czytelnym komunikatem po polsku
    private async void PokazBlad(object? sender, string komunikat)
    {
        // DisplayAlert musi być wywołany w wątku UI
        await MainThread.InvokeOnMainThreadAsync(() =>
            DisplayAlert("Nie udało się pobrać pogody", komunikat, "OK"));
    }
}
