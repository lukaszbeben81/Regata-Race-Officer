# Regatta Race Officer

Aplikacja do sędziowania regat żeglarskich na tablety z systemem Windows.

## 📝 Licencja

**Program jest całkowicie BEZPŁATNY i dostępny na licencji MIT.**

Każdy może używać tego oprogramowania bez żadnych opłat - zarówno do celów prywatnych, jak i komercyjnych. Możesz go swobodnie kopiować, modyfikować i dystrybuować. Zobacz plik [LICENSE.txt](LICENSE.txt) dla szczegółów.

## Opis projektu

**Regatta Race Officer** to aplikacja Windows Forms zaprojektowana dla sędziów regatowych do zarządzania i oceniania zawodów żeglarskich bezpośrednio na tablecie. Aplikacja oferuje intuicyjny interfejs z ciemnym motywem, zaprojektowany do użytku w trybie poziomym (landscape).

## Technologie

- **.NET 10.0** (Windows)
- **Windows Forms**
- **C#**

## Cechy aplikacji

### Kolorystyka i Design
- **Ciemny motyw** - Tło: #1E1E1E
- **Zaokrąglone przyciski** - Nowoczesny wygląd
- **Intuicyjna kolorystyka**:
  - 🔵 Niebieski (#3498DB) - Nawigacja/Informacje
  - 🟢 Zielony - Akcje pozytywne (start, zatwierdź)
  - 🟠 Pomarańczowy (#E67E22) - Ostrzeżenia/flagi
  - 🔴 Czerwony (#E74C3C) - Błędy/dyskwalifikacje
  - ⚪ Biały - Tekst główny
  - ⚫ Szary (#C0C0C0) - Tekst pomocniczy

### Górny pasek
Na każdej stronie wyświetlany jest pasek z:
- Logo organizacji (Logo_kolo.png, Logo_RR.png)
- Aktualną datą i czasem w formacie: **RRRR-MM-DD HH:MM:SS**

## Struktura nawigacji

```
Start
├── Nowe Regaty
│   └── Zgłoszenia załóg (do implementacji)
│       └── Wyścig (do implementacji)
│           └── Podsumowanie wyścigu (do implementacji)
├── Archiwum Regat (do implementacji)
└── Ustawienia (do implementacji)
```

## Aktualnie zaimplementowane strony

### 1. Strona Start
Główna strona aplikacji z trzema przyciskami nawigacyjnymi:
- **Nowe Regaty** - Rozpocznij nowe zawody
- **Archiwum Regat** - Przeglądaj historię
- **Ustawienia Aplikacji** - Konfiguracja

Dodatkowo wyświetlane są logo statku i flag.

### 2. Strona Nowe Regaty
Formularz z następującymi polami:
- **Regaty od/do** - Wybór dat z kalendarza
- **Nazwa Regat** - Pełna nazwa zawodów
- **Miejsce Regat**:
  - Miasto
  - Akwen (jezioro/rzeka/morze)
- **Komisja Sędziowska** - Imiona i nazwiska (oddzielone przecinkami)
- **Sygnatura Regat** - Generowana automatycznie na podstawie: miasto-data-klasa
- **Nazwa klasy** - Klasa łodzi (np. Laser, 420, Optimist)
- **Ilość zgłoszonych załóg** - Licznik

**Funkcje**:
- Automatyczne generowanie sygnatury
- Walidacja formularza
- Nawigacja: Wstecz / Dalej

## Struktura plików

```
RegattaRaceOfficer/
├── AppColors.cs              # Definicje kolorów aplikacji
├── Program.cs                # Punkt wejścia aplikacji
├── Controls/
│   ├── RoundedButton.cs     # Przycisk z zaokrąglonymi rogami
│   └── TopBar.cs            # Górny pasek z logo i czasem
├── Forms/
│   ├── StartForm.cs         # Strona startowa
│   ├── StartForm.Designer.cs
│   ├── NewRegattaForm.cs    # Formularz nowych regat
│   └── NewRegattaForm.Designer.cs
├── Models/
│   └── Regatta.cs           # Model danych regat
└── Resources/               # Miejsce na pliki graficzne (logo)
```

## Instalacja i uruchomienie

### Wymagania
- Windows 10/11
- .NET 10.0 SDK

### Uruchomienie

1. **Sklonuj repozytorium lub otwórz projekt w Visual Studio Code**

2. **Przywróć pakiety NuGet** (jeśli potrzebne):
   ```powershell
   dotnet restore
   ```

3. **Zbuduj projekt**:
   ```powershell
   dotnet build
   ```

4. **Uruchom aplikację**:
   ```powershell
   dotnet run
   ```

### Dodawanie logo

Umieść pliki graficzne w folderze `Resources/`:
- `Logo_kolo.png` - Logo okrągłe (górny pasek)
- `Logo_RR.png` - Logo Regatta Race Officer (górny pasek)
- `Logo_Statek.png` - Logo statku (strona startowa)
- `logo_flagi.png` - Logo flag (strona startowa)

Aplikacja automatycznie załaduje je przy uruchomieniu.

## Rozwój aplikacji

### Do zaimplementowania:

#### Strona: Zgłoszenia załóg
- Lista załóg
- Dodawanie/edycja załóg
- Numeracja startowa

#### Strona: Wyścig
- Licznik czasu
- Zaznaczanie załóg na mecie
- Flagi i dyskwalifikacje
- Zapis kolejności na mecie

#### Strona: Podsumowanie wyścigu
- Wyniki końcowe
- Export do pliku
- Podgląd do druku

#### Strona: Archiwum
- Historia regat
- Wyszukiwanie
- Przeglądanie starych wyników

#### Strona: Ustawienia
- Konfiguracja aplikacji
- Ustawienia wyświetlania
- Backup/restore danych

## Autor

**Łukasz Beben** © 2025

## Licencja

Projekt stworzony na potrzeby sędziowania regat żeglarskich.
