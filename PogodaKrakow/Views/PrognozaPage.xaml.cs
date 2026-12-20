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
        // Zawsze zaczynamy od „Godziny", także gdy ktoś wchodzi tu z głównej przyciskiem „Zobacz prognozę".
        _vm.PokazDni = false;
        await _vm.ZaladujCommand.ExecuteAsync(null);
    }
}
