using PogodaKrakow.ViewModels;

namespace PogodaKrakow.Views;

public partial class CoToZnaczyPage : ContentPage
{
    private readonly CoToZnaczyViewModel _vm;

    // [SZ] ViewModel przychodzi z DI (rejestracja w MauiProgram.cs)
    public CoToZnaczyPage(CoToZnaczyViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = _vm;

        _vm.BladWystapil += PokazBlad;
    }

    // [SZ] Za każdym wejściem na zakładkę bierzemy świeże dane,
    // a gdy nie ma sieci - ostatni zapisany wynik.
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_vm.OdswiezCommand.CanExecute(null))
        {
            await _vm.OdswiezCommand.ExecuteAsync(null);
        }
    }

    private async void PokazBlad(object? sender, string komunikat)
    {
        await MainThread.InvokeOnMainThreadAsync(() =>
            DisplayAlert("Nie udało się pokazać pogody", komunikat, "OK"));
    }
}
