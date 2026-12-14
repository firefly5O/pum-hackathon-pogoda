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
- **O aplikacji** — zespół, źródła danych, licencje, przełącznik ciemnego motywu.

## Dane

- **Pogoda:** Open-Meteo Forecast, bez klucza. Licencja: CC BY 4.0.
- **Progi na „Co to znaczy":** ostrzeżenia meteorologiczne IMGW.

## Technologie

- .NET 9 MAUI (Android, Mac Catalyst, Windows).
- MVVM: `CommunityToolkit.Mvvm` (licencja MIT).
- Ikony zakładek: font Material Icons od Google (licencja Apache 2.0).

## AI

Przy projekcie pomagały modele Claude (Anthropic) i ChatGPT (OpenAI):
pomoc w planowaniu podziału zadań, przygotowaniu szkieletu projektu
i konfiguracji, fragmenty kodu C#/XAML, podpowiedzi przy debugowaniu.
Każdy fragment był rozumiany i przyjmowany przez autora commita.

## Uruchomienie

```
cd PogodaKrakow
dotnet workload install maui                          # raz, .NET SDK 9
dotnet build -t:Run -f net9.0-android                 # emulator Androida
dotnet build -t:Run -f net9.0-maccatalyst             # Mac
dotnet run -f net9.0-windows10.0.19041.0              # Windows
```

W Visual Studio (2022, od wersji 17.12): otwórz `PogodaKrakow.sln` i uruchom na „Windows Machine".
