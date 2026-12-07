# Pogoda Kraków

Aplikacja MAUI pokazująca aktualną pogodę w Krakowie z Open-Meteo i wyjaśniająca ją mieszkańcowi.

Projekt na przedmiot *Programowanie urządzeń mobilnych w C#*, UKEN 2026/27, hackathon spotkania 9-10.

## Zespół

- Sofiia Zhmud (SZ) · 177911
- Dmytro Sereda (DS) · 180033
- Andrii Zadorozhniuk (AZ) · 177946

## Co robi

- **Pogoda teraz** — temperatura, wiatr, czas i ikona pogody; „Odśwież".
- **Co to znaczy** — porównanie z progami IMGW (temperatura i wiatr), krótka rada dla mieszkańca.
- **Prognoza** — temperatura na najbliższe godziny.
- **O aplikacji** — zespół, źródła danych, licencje.

## Dane

- **Pogoda:** Open-Meteo Forecast, bez klucza. Licencja: CC BY 4.0.
- **Progi na „Co to znaczy":** ostrzeżenia meteorologiczne IMGW.

## Technologie

- .NET 9 MAUI (Android, Mac Catalyst, Windows).
- MVVM: `CommunityToolkit.Mvvm` (licencja MIT).

## AI



## Uruchomienie

```
dotnet build -t:Run -f net9.0-android       # emulator Androida
dotnet build -t:Run -f net9.0-maccatalyst   # Mac
# Windows: otwórz w Visual Studio i uruchom na „Windows Machine".
```
