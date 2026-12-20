using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PogodaKrakow.Services;

namespace PogodaKrakow.ViewModels;

/// <summary>
/// [DS] ViewModel ekranu "Wybierz miasto" (ekrany 2 i 3 na makiecie – jedna strona, dwa stany).
/// - filtr wyłączony: szukanie w API (MiastaSerwis), serce w wierszu dodaje/usuwa z ulubionych;
/// - filtr włączony: lista ulubionych z WybraneMiasto, pole szukania tylko ją zawęża (bez sieci).
/// Błędy jak na "Pogoda teraz": zdarzenie BladWystapil, okienko pokazuje strona.
/// </summary>
public partial class WyborMiastaViewModel : ObservableObject
{
    // Ile czekamy po ostatnim wpisanym znaku, zanim pójdzie zapytanie (żeby nie strzelać na każdą literę)
    private static readonly TimeSpan OpoznienieSzukania = TimeSpan.FromMilliseconds(400);

    private readonly MiastaSerwis _miasta;
    private readonly WybraneMiasto _wybrane; // serwis Sofii (SZ)
    private readonly LokalizacjaSerwis _lokalizacja; // serwis Andrija (AZ)

    // Anuluje poprzednie szukanie, gdy użytkownik dopisze kolejną literę
    private CancellationTokenSource? _anulujSzukanie;

    public WyborMiastaViewModel(MiastaSerwis miasta, WybraneMiasto wybrane, LokalizacjaSerwis lokalizacja)
    {
        _miasta = miasta;
        _wybrane = wybrane;
        _lokalizacja = lokalizacja;

        // [SZ] Pusta karta listy nie ma się pokazywać, więc strona musi wiedzieć, czy lista jest pusta.
        Wyniki.CollectionChanged += (_, _) => OnPropertyChanged(nameof(JestLista));
    }

    /// <summary>Strona subskrybuje i pokazuje DisplayAlert (ViewModel nie zna UI).</summary>
    public event EventHandler<string>? BladWystapil;

    /// <summary>Wiersze wyświetlane w CollectionView.</summary>
    public ObservableCollection<MiastoWiersz> Wyniki { get; } = [];

    // Tekst z pola szukania (TwoWay). Każda zmiana uruchamia OnTekstSzukaniaChanged.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(JestTekst))]
    private string tekstSzukania = "";

    // [SZ] Krzyżyk w polu szukania pokazuje się dopiero wtedy, gdy jest co czyścić.
    public bool JestTekst => !string.IsNullOrEmpty(TekstSzukania);

    // [SZ] Biała karta listy pojawia się dopiero wtedy, gdy są w niej miasta.
    public bool JestLista => Wyniki.Count > 0;

    // Serce obok pola: false = różowe na białym (ekran 2), true = białe na różowym (ekran 3)
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Naglowek))]
    private bool filtrUlubionych;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(MojaLokalizacjaCommand))]
    [NotifyPropertyChangedFor(nameof(JestCoPokazac))]
    private bool isBusy;

    // "Nic nie znaleziono" – pokazywane pod nagłówkiem, bez okienka (to nie jest błąd)
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(JestKomunikat))]
    [NotifyPropertyChangedFor(nameof(JestCoPokazac))]
    private string komunikat = "";

    public bool JestKomunikat => !string.IsNullOrEmpty(Komunikat);

    // [SZ] Wiersz z kręciołkiem/komunikatem znika razem z odstępem, gdy nie ma czego pokazać.
    public bool JestCoPokazac => IsBusy || JestKomunikat;

    public string Naglowek => FiltrUlubionych ? "Ulubione" : "Wyniki szukania";

    // Dwie szare linijki na dole strony są w XAML (jak na makiecie 69_wybor_miasta_final):
    // [SZ] oba serca muszą być rysowane, a tego nie da się zrobić zwykłym tekstem.
    // [SZ] Druga linijka podpowiedzi jest zbudowana w XAML, bo serce musi być rysowane (♥ wychodzi jako emoji).

    // ---------- Reakcje na zmiany właściwości (metody partial z CommunityToolkit) ----------

    // Każda litera w polu → nowe szukanie (z opóźnieniem)
    partial void OnTekstSzukaniaChanged(string value) => _ = OdswiezListeAsync();

    // Przełączenie filtra → od razu inna lista
    partial void OnFiltrUlubionychChanged(bool value) => _ = OdswiezListeAsync();

    // ---------- Komendy ----------

    /// <summary>[SZ] Krzyżyk w polu szukania: czyści tekst, lista wraca do stanu początkowego.</summary>
    [RelayCommand]
    private void Wyczysc() => TekstSzukania = "";

    /// <summary>Serce obok pola szukania: włącza/wyłącza filtr ulubionych.</summary>
    [RelayCommand]
    private void PrzelaczFiltr() => FiltrUlubionych = !FiltrUlubionych;

    /// <summary>
    /// Serce w wierszu: dodaje lub usuwa miasto z ulubionych. Strona się NIE zamyka.
    /// </summary>
    [RelayCommand]
    private void PrzelaczUlubione(MiastoWiersz? wiersz)
    {
        if (wiersz is null)
            return;

        PrzelaczWUlubionych(wiersz);
        wiersz.CzyUlubione = !wiersz.CzyUlubione;

        // W trybie "tylko ulubione" odznaczone miasto znika z listy od razu
        if (FiltrUlubionych && !wiersz.CzyUlubione)
        {
            Wyniki.Remove(wiersz);
            if (Wyniki.Count == 0)
                Komunikat = "Nic nie znaleziono";
        }
    }

    /// <summary>Dotknięcie wiersza: zapisuje wybrane miasto i wraca na poprzedni ekran.</summary>
    [RelayCommand]
    private async Task WybierzAsync(MiastoWiersz? wiersz)
    {
        if (wiersz is null)
            return;

        UstawWybrane(wiersz);
        await Shell.Current.GoToAsync("..");
    }

    /// <summary>
    /// Przycisk 📍: pobiera współrzędne z LokalizacjaSerwis (AZ), zapisuje je jako wybrane miasto
    /// i zamyka stronę. Przy odmowie dostępu / braku GPS – komunikat, strona zostaje otwarta.
    /// Open-Meteo nie ma odwrotnego geokodowania, więc nazwa to po prostu "Moja lokalizacja".
    /// </summary>
    [RelayCommand(CanExecute = nameof(MozeLokalizowac))]
    private async Task MojaLokalizacjaAsync()
    {
        IsBusy = true;
        try
        {
            // Serwis sam zamienia wyjątki (brak zgody, wyłączony GPS) na tekst błędu
            WynikLokalizacji wynik = await _lokalizacja.PobierzAsync();
            if (!wynik.Powodzenie)
            {
                ZglosBlad(wynik.Blad ?? "Nie udało się ustalić położenia.");
                return;
            }

            _wybrane.Ustaw(new Miasto("Moja lokalizacja", wynik.Szerokosc, wynik.Dlugosc, ""));
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception)
        {
            // Tylko zabezpieczenie – aplikacja nie może się wysypać
            ZglosBlad("Nie udało się ustalić położenia.");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private bool MozeLokalizowac() => !IsBusy;

    /// <summary>Wywoływane przez stronę w OnAppearing – np. pokazuje ulubione po powrocie.</summary>
    public Task NaPojawienieAsync() => OdswiezListeAsync();

    // ---------- Logika listy ----------

    /// <summary>
    /// Buduje listę zależnie od stanu: ulubione (lokalnie) albo wyniki z API.
    /// Każde wywołanie anuluje poprzednie, więc na ekranie zawsze jest wynik dla OSTATNIEGO tekstu.
    /// </summary>
    private async Task OdswiezListeAsync()
    {
        _anulujSzukanie?.Cancel();
        _anulujSzukanie = new CancellationTokenSource();
        CancellationToken token = _anulujSzukanie.Token;

        string tekst = TekstSzukania?.Trim() ?? "";

        if (FiltrUlubionych)
        {
            PokazUlubione(tekst);
            return;
        }

        // Puste pole i filtr wyłączony: pusta lista, bez komunikatu
        if (tekst.Length == 0)
        {
            Wyniki.Clear();
            Komunikat = "";
            return;
        }

        // Open-Meteo dla jednej litery zwraca pustą listę – zamiast mylącego "Nic nie znaleziono" podpowiadamy
        if (tekst.Length < 2)
        {
            Wyniki.Clear();
            Komunikat = "Wpisz co najmniej 2 litery";
            return;
        }

        try
        {
            // Czekamy chwilę – jeśli w tym czasie przyjdzie kolejna litera, token zostanie anulowany
            await Task.Delay(OpoznienieSzukania, token);
            await SzukajWApiAsync(tekst, token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // To MY anulowaliśmy (użytkownik pisze dalej) – nie jest to błąd, nic nie pokazujemy
        }
    }

    /// <summary>Tryb "tylko ulubione": filtrowanie lokalne, bez internetu.</summary>
    private void PokazUlubione(string tekst)
    {
        var lista = PobierzUlubione()
            .Where(m => tekst.Length == 0 || m.Nazwa.Contains(tekst, StringComparison.CurrentCultureIgnoreCase))
            .ToList();

        UstawWyniki(lista);
    }

    /// <summary>
    /// Zapytanie do API z pełną obsługą błędów (jak na ekranie "Pogoda teraz").
    /// </summary>
    private async Task SzukajWApiAsync(string tekst, CancellationToken token)
    {
        // 1. Sieć sprawdzamy PRZED zapytaniem – nie czekamy 10 s na timeout
        if (Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            ZglosBlad("Brak połączenia z internetem. Włącz Wi-Fi lub dane komórkowe i spróbuj ponownie.");
            return;
        }

        IsBusy = true;
        try
        {
            IReadOnlyList<MiastoZApi> zApi = await _miasta.SzukajAsync(tekst, token);

            // Wynik przyszedł, ale użytkownik zdążył już wpisać coś innego – wyrzucamy
            if (token.IsCancellationRequested)
                return;

            var lista = zApi
                .Select(m => new MiastoWiersz(
                    m.Nazwa,
                    m.Kraj ?? "",
                    m.Szerokosc,
                    m.Dlugosc,
                    CzyUlubione(m.Nazwa, m.Szerokosc, m.Dlugosc)))
                .ToList();

            UstawWyniki(lista);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            // Nasze anulowanie (kolejna litera) – przepuszczamy wyżej, tam jest ignorowane
            throw;
        }
        catch (TaskCanceledException)
        {
            // Token nie był anulowany, więc to HttpClient.Timeout (10 s)
            ZglosBlad("Serwer wyszukiwania nie odpowiada (przekroczono czas oczekiwania). Spróbuj ponownie za chwilę.");
        }
        catch (HttpRequestException ex)
        {
            // StatusCode != null → serwer odpowiedział błędem 4xx/5xx; null → brak połączenia
            ZglosBlad(ex.StatusCode is not null
                ? $"Serwer wyszukiwania zwrócił błąd ({(int)ex.StatusCode}). Spróbuj ponownie później."
                : "Nie udało się połączyć z serwerem wyszukiwania. Sprawdź połączenie z internetem.");
        }
        catch (Exception)
        {
            // Np. zły format JSON – aplikacja nie może się wysypać
            ZglosBlad("Wystąpił nieoczekiwany błąd podczas wyszukiwania miasta.");
        }
        finally
        {
            IsBusy = false;
        }
    }

    // Wspólne dla obu trybów: podmiana listy + komunikat "Nic nie znaleziono"
    private void UstawWyniki(List<MiastoWiersz> lista)
    {
        Wyniki.Clear();
        for (var i = 0; i < lista.Count; i++)
        {
            // [SZ] Kreska pod wierszem tylko wtedy, gdy niżej jest następne miasto.
            lista[i].Ostatni = i == lista.Count - 1;
            Wyniki.Add(lista[i]);
        }

        Komunikat = lista.Count == 0 ? "Nic nie znaleziono" : "";
    }

    private void ZglosBlad(string tekst) => BladWystapil?.Invoke(this, tekst);

    // ---------- Adapter do WybraneMiasto (część SZ) ----------
    // TYLKO te metody znają API serwisu Sofii: rekord Miasto(Nazwa, Szerokosc, Dlugosc, Kraj),
    // Ulubione, CzyUlubione, PrzelaczUlubione i Ustaw.

    private IEnumerable<MiastoWiersz> PobierzUlubione() =>
        _wybrane.Ulubione.Select(m => new MiastoWiersz(m.Nazwa, m.Kraj, m.Szerokosc, m.Dlugosc, czyUlubione: true));

    // Miasta porównuje Miasto.Klucz (nazwa + współrzędne), kraj nie ma znaczenia
    private bool CzyUlubione(string nazwa, double szerokosc, double dlugosc) =>
        _wybrane.CzyUlubione(new Miasto(nazwa, szerokosc, dlugosc, ""));

    private void PrzelaczWUlubionych(MiastoWiersz w) => _wybrane.PrzelaczUlubione(NaMiasto(w));

    private void UstawWybrane(MiastoWiersz w) => _wybrane.Ustaw(NaMiasto(w));

    private static Miasto NaMiasto(MiastoWiersz w) => new(w.Nazwa, w.Szerokosc, w.Dlugosc, w.Kraj);
}
