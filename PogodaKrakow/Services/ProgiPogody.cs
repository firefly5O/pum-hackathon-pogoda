namespace PogodaKrakow.Services;

// [SZ] Gotowa ocena jednej wartości: co to znaczy i co z tym zrobić.
// Przedzial – w którym przedziale skali jesteśmy (pokazujemy obok wartości).
// Kolor to nazwa koloru z palety (Colors.xaml) - widok sam go stamtąd bierze,
// dzięki czemu progi i paleta nie rozjeżdżają się w dwóch miejscach.
public record Ocena(string Komunikat, string Przedzial, string Rada, string Kolor);

// [SZ] Wszystkie progi aplikacji w jednym miejscu.
// Nie trzymam ich ani w widoku, ani w ViewModelu, bo z tej samej skali
// korzysta strona „Co to znaczy", a może też skorzystać kolorowanie wartości
// na stronie głównej. Jedno miejsce = jedna skala w całej aplikacji.
// Źródło przedziałów: skala ostrzeżeń meteorologicznych IMGW.
public static class ProgiPogody
{
    public const string Zrodlo =
        "Progi według skali ostrzeżeń meteorologicznych IMGW. " +
        "Granice 10 i 18 °C wewnątrz szerokiej strefy komfortu dodaliśmy sami, " +
        "żeby rada o ubraniu była konkretna.";

    // Zakresy, na których rysujemy pasek ze znacznikiem.
    // Nie są to progi, tylko początek i koniec skali na ekranie.
    public const double TemperaturaOd = -25;
    public const double TemperaturaDo = 35;
    public const double WiatrOd = 0;
    public const double WiatrDo = 20;

    // Pozycja wartości na pasku, od 0 do 1.
    public static double PozycjaTemperatury(double stopnie) =>
        Pozycja(stopnie, TemperaturaOd, TemperaturaDo);

    public static double PozycjaWiatru(double metryNaSekunde) =>
        Pozycja(metryNaSekunde, WiatrOd, WiatrDo);

    private static double Pozycja(double wartosc, double od, double do_)
    {
        var ulamek = (wartosc - od) / (do_ - od);
        return Math.Clamp(ulamek, 0, 1);
    }

    // Temperatura w °C. Przedziały ze skali IMGW: poniżej -20 silny mróz,
    // -20...-10 mróz, -10...0 chłodno, 0...25 komfort, 25...30 ciepło,
    // powyżej 30 silny upał.
    // Strefa komfortu IMGW (0...25) jest za szeroka na jedną radę: przy 1 °C
    // napis "komfort" wprowadzałby w błąd, a przy 20 °C nikt nie nosi kurtki.
    // Dzielimy ją więc na 0...10, 10...18 i 18...25. Te dwie granice są nasze
    // i jest o tym mowa w zdaniu o źródle progów.
    public static Ocena DlaTemperatury(double stopnie) => stopnie switch
    {
        < -20 => new Ocena(
            "Silny mróz",
            "poniżej -20 °C",
            "Ogranicz wyjścia. Czapka, szalik i rękawiczki obowiązkowo, zakryj też twarz.",
            "ProgMrozSilny"),

        < -10 => new Ocena(
            "Mróz",
            "-20...-10 °C",
            "Ubierz się warstwowo. Czapka, szalik i rękawiczki są konieczne.",
            "ProgMroz"),

        < 0 => new Ocena(
            "Chłodno, poniżej zera",
            "-10...0 °C",
            "Kurtka zimowa, czapka i rękawiczki. Uważaj na oblodzone chodniki.",
            "ProgChlodPonizejZera"),

        < 10 => new Ocena(
            "Chłodno",
            "0...10 °C",
            "Kurtka konieczna, a bliżej zera dołóż czapkę i szalik.",
            "ProgChlodno"),

        < 18 => new Ocena(
            "Łagodnie",
            "10...18 °C",
            "Wystarczy bluza albo lekka kurtka.",
            "ProgZielenJasna"),

        < 25 => new Ocena(
            "Przyjemnie",
            "18...25 °C",
            "Lekkie ubranie wystarczy, kurtka niepotrzebna.",
            "ProgZielenMocna"),

        < 30 => new Ocena(
            "Ciepło",
            "25...30 °C",
            "Pij wodę i szukaj cienia w środku dnia. Lekkie, przewiewne ubranie.",
            "ProgCieplo"),

        _ => new Ocena(
            "Silny upał",
            "powyżej 30 °C",
            "Unikaj słońca między 12 a 16. Pij dużo wody, nakryj głowę.",
            "ProgUpal")
    };

    // Wiatr w m/s: poniżej 5 spokojnie, 5...10 wiatr, 10...17 silny wiatr,
    // powyżej 17 bardzo silny wiatr.
    public static Ocena DlaWiatru(double metryNaSekunde) => metryNaSekunde switch
    {
        < 5 => new Ocena(
            "Spokojnie",
            "poniżej 5 m/s",
            "Wiatr nie przeszkadza. Rzeczy na balkonie mogą zostać.",
            "ProgSpokojnie"),

        < 10 => new Ocena(
            "Wieje",
            "5...10 m/s",
            "Czuć podmuchy, parasol może się wywinąć. Zabezpiecz lekkie rzeczy na balkonie.",
            "ProgUwaga"),

        < 17 => new Ocena(
            "Silny wiatr",
            "10...17 m/s",
            "Trudno iść pod wiatr, łamią się gałęzie. Omijaj drzewa i rusztowania.",
            "ProgAlarm"),

        _ => new Ocena(
            "Bardzo silny wiatr",
            "powyżej 17 m/s",
            "Wiatr łamie konary i zrywa dachówki. Lepiej zostań w domu, nie parkuj pod drzewami.",
            "ProgAlarmMocny")
    };
}
