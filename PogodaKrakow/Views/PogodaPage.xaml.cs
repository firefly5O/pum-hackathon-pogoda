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
}
