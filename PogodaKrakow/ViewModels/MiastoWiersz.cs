using CommunityToolkit.Mvvm.ComponentModel;

namespace PogodaKrakow.ViewModels;

/// <summary>
/// [DS] Jeden wiersz listy na ekranie "Wybierz miasto".
/// Osobny obiekt (a nie sam rekord z API), bo serce w wierszu musi się
/// przełączać na żywo: CzyUlubione wysyła PropertyChanged i XAML zmienia wygląd.
/// </summary>
public partial class MiastoWiersz : ObservableObject
{
    public MiastoWiersz(string nazwa, string kraj, double szerokosc, double dlugosc, bool czyUlubione)
    {
        Nazwa = nazwa;
        Kraj = kraj;
        Szerokosc = szerokosc;
        Dlugosc = dlugosc;
        this.czyUlubione = czyUlubione;
    }

    public string Nazwa { get; }
    public string Kraj { get; }
    public double Szerokosc { get; }
    public double Dlugosc { get; }

    // true = serce zamalowane na różowo, false = szary kontur
    [ObservableProperty]
    private bool czyUlubione;

    // [SZ] Ostatni wiersz listy nie rysuje kreski pod sobą (kreska wisiałaby nad pustym miejscem).
    [ObservableProperty]
    private bool ostatni;
}
