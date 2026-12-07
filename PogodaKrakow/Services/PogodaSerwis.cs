using PogodaKrakow.Models;

namespace PogodaKrakow.Services;

// [SZ] TODO: tu będzie HttpClient do Open-Meteo.
// Jeden HttpClient na całą aplikację (singleton), BaseAddress + Timeout = 10 s.
// Metoda PobierzAsync() wywoła GetFromJsonAsync<OdpowiedzPogoda>().
public class PogodaSerwis
{
    public Task<OdpowiedzPogoda?> PobierzAsync()
    {
        // TODO [SZ]: implementacja w kroku „Serwis z HttpClient".
        return Task.FromResult<OdpowiedzPogoda?>(null);
    }
}
