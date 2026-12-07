using PogodaKrakow.ViewModels;

namespace PogodaKrakow.Views;

public partial class PogodaPage : ContentPage
{
    public PogodaPage(PogodaViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
