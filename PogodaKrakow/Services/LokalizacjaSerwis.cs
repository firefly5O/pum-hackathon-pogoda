namespace PogodaKrakow.Services;

// [AZ] Wynik pytania o położenie telefonu: albo współrzędne, albo tekst błędu dla użytkownika.
public record WynikLokalizacji(bool Powodzenie, double Szerokosc, double Dlugosc, string? Blad)
{
    public static WynikLokalizacji Ok(double szerokosc, double dlugosc) =>
        new(true, szerokosc, dlugosc, null);

    public static WynikLokalizacji Niepowodzenie(string blad) =>
        new(false, 0, 0, blad);
}

// [AZ] Lokalizacja urządzenia (przycisk „Moja lokalizacja" w wyborze miasta).
// Cały kod GPS jest tutaj, żeby strony nie musiały znać szczegółów uprawnień.
// Serwis nic nie zapisuje: wybór miasta robi wywołujący (WybraneMiasto).
public class LokalizacjaSerwis
{
    public Task<WynikLokalizacji> PobierzAsync() =>
        // Zgoda i odczyt położenia muszą iść z wątku interfejsu.
        MainThread.InvokeOnMainThreadAsync(PobierzNaWatkuInterfejsuAsync);

    private async Task<WynikLokalizacji> PobierzNaWatkuInterfejsuAsync()
    {
        try
        {
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
            if (status != PermissionStatus.Granted)
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
                return WynikLokalizacji.Niepowodzenie("Brak zgody na lokalizację.");

            var zadanie = new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10));
            var miejsce = await Geolocation.Default.GetLocationAsync(zadanie);
            if (miejsce is null)
                return WynikLokalizacji.Niepowodzenie("Nie udało się ustalić położenia.");

            return WynikLokalizacji.Ok(miejsce.Latitude, miejsce.Longitude);
        }
        catch (FeatureNotSupportedException)
        {
            return WynikLokalizacji.Niepowodzenie("To urządzenie nie obsługuje lokalizacji.");
        }
        catch (FeatureNotEnabledException)
        {
            return WynikLokalizacji.Niepowodzenie("Lokalizacja jest wyłączona.");
        }
        catch (PermissionException)
        {
            return WynikLokalizacji.Niepowodzenie("Brak zgody na lokalizację.");
        }
        catch (Exception)
        {
            return WynikLokalizacji.Niepowodzenie("Nie udało się ustalić położenia.");
        }
    }
}
