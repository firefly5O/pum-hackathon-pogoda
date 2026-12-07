using PogodaKrakow.ViewModels;

namespace PogodaKrakow.Views;

public partial class CoToZnaczyPage : ContentPage
{
    public CoToZnaczyPage(CoToZnaczyViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
