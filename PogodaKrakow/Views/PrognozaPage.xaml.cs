using PogodaKrakow.ViewModels;

namespace PogodaKrakow.Views;

public partial class PrognozaPage : ContentPage
{
    public PrognozaPage(PrognozaViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
