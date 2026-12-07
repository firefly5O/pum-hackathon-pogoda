using PogodaKrakow.ViewModels;

namespace PogodaKrakow.Views;

public partial class PrognozaPage : ContentPage
{
    private readonly PrognozaViewModel _vm;

    public PrognozaPage(PrognozaViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _vm.ZaladujCommand.ExecuteAsync(null);
    }
}
