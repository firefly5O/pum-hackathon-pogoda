using Microsoft.Extensions.Logging;
using PogodaKrakow.Services;
using PogodaKrakow.ViewModels;
using PogodaKrakow.Views;

namespace PogodaKrakow;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                // Ikony zakładek (Material Icons, licencja Apache 2.0)
                fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
            });

        // Serwis danych (jeden HttpClient na całą aplikację).
        builder.Services.AddSingleton<WybraneMiasto>();
        builder.Services.AddSingleton<PamiecPogody>();
        builder.Services.AddSingleton<PogodaSerwis>();
        builder.Services.AddSingleton<MotywSerwis>();
        builder.Services.AddSingleton<LokalizacjaSerwis>();

        // ViewModele i strony.
        builder.Services.AddSingleton<PogodaViewModel>();
        builder.Services.AddSingleton<CoToZnaczyViewModel>();
        builder.Services.AddSingleton<PrognozaViewModel>();
        builder.Services.AddSingleton<OAplikacjiViewModel>();

        builder.Services.AddSingleton<PogodaPage>();
        builder.Services.AddSingleton<CoToZnaczyPage>();
        builder.Services.AddSingleton<PrognozaPage>();
        builder.Services.AddSingleton<OAplikacjiPage>();

        // [DS] Wybor miasta
        builder.Services.AddSingleton<MiastaSerwis>();
        builder.Services.AddTransient<WyborMiastaViewModel>();
        builder.Services.AddTransient<WyborMiastaPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

#if ANDROID
        // [SZ] Android rysuje pod polem tekstowym własną kreskę. Nasze pole siedzi w białej
        // zaokrąglonej karcie, więc kreskę i wewnętrzny odstęp zdejmujemy.
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("BezKreski", (handler, view) =>
        {
            handler.PlatformView.Background = null;
            handler.PlatformView.SetPadding(0, 0, 0, 0);
        });
#endif

        return builder.Build();
    }
}
