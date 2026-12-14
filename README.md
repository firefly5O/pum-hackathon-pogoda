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
dotnet build -t:Run -f net9.0-android       # emulator Androida
dotnet build -t:Run -f net9.0-maccatalyst   # Mac
```

### Windows, .NET 9

Potrzebne: Windows 10 (1809) lub nowszy i [.NET SDK 9](https://dotnet.microsoft.com/download/dotnet/9.0).

1. Sprawdź SDK, na liście ma być wersja `9.0.x`:

   ```
   dotnet --list-sdks
   ```

2. Doinstaluj MAUI (raz, w terminalu uruchomionym jako administrator):

   ```
   dotnet workload install maui
   ```

3. Uruchom aplikację z głównego folderu repozytorium:

   ```
   dotnet run --project PogodaKrakow -f net9.0-windows10.0.19041.0
   ```

   Pierwsze budowanie trwa kilka minut. `-f` jest konieczne, bo projekt ma kilka platform.

**Kilka wersji SDK.** Polecenie `dotnet` bierze domyślnie najnowszy zainstalowany SDK, np. 10.
Żeby używać 9, utwórz `global.json` w folderze **nad** repozytorium
(działa też w podfolderach, a nie trafia do gita):

```
cd ..
dotnet new globaljson --sdk-version 9.0.100 --roll-forward latestFeature
cd pum-hackathon-pogoda
dotnet --version
```

Ostatnie polecenie ma wypisać `9.0.x`.

**Visual Studio.** Potrzebne VS 2022 w wersji 17.12 lub nowszej (starsze nie obsługuje .NET 9)
z pakietem „.NET Multi-platform App UI development". Otwórz `PogodaKrakow.sln`
i uruchom na „Windows Machine".
