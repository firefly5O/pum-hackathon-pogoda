using PogodaKrakow.ViewModels;

namespace PogodaKrakow.Views;

public partial class OAplikacjiPage : ContentPage
{
    // ViewModel przychodzi z DI (rejestracja w MauiProgram.cs)
    public OAplikacjiPage(OAplikacjiViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
