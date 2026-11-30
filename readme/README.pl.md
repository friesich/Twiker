# Twiker

[English](README.en.md) | [Русский](README.ru.md) | [Polski](README.pl.md) | [Українська](README.ua.md)

**Twiker** zmienia kolor wypełnienia i obramowania ramki zaznaczenia na pulpicie oraz w Eksploratorze Windows. W Ustawieniach systemu nie ma takiej opcji, a oba kolory są zapisane w rejestrze jako ciągi RGB rozdzielone spacjami.

Program jest napisany w WPF i Win32 API dla .NET Framework 4.5. Plik wykonywalny zajmuje około 50 KB, nie wymaga instalacji i nie korzysta z zewnętrznych bibliotek.

---

## Główne funkcje

### Podwójny edytor kolorów (`Hilight` oraz `HotTrackingColor`)
Za wygląd ramki zaznaczenia w Windows odpowiadają dwa systemowe wpisy:
- Wypełnienie (`Hilight`) odpowiada za półprzezroczyste wnętrze ramki. Domyślnie w Windows: `0 120 215` (`#0078D7`).
- Obramowanie (`HotTrackingColor`) odpowiada za zewnętrzny kontur. Domyślnie w Windows: `0 102 204` (`#0066CC`).

Każda karta (`ColorPickerCard`) oferuje:
- Dwuwymiarowe pole nasycenia i jasności z przechwytywaniem kursora podczas przeciągania
- Pełne spektrum odcieni w zakresie 360 stopni
- Podgląd próbki z poświatą w wybranym kolorze
- Bezpośrednie pole `#RRGGBB` z natychmiastową synchronizacją HSV

### Bezpośrednie wdrożenie w systemie
Kliknięcie przycisku **Zastosuj** wykonuje pełną sekwencję aktualizacji bez konieczności wylogowania:
1. Zapisuje obie trójki `R G B` w kluczach `HKEY_CURRENT_USER\Control Panel\Colors` oraz `HKEY_CURRENT_USER\Control Panel\Desktop\Colors`.
2. Odświeża aktywną paletę systemu za pomocą funkcji `SetSysColors` (`COLOR_HIGHLIGHT` = `13`, `COLOR_HOTLIGHT` = `26`).
3. Rozsyła komunikaty `WM_SYSCOLORCHANGE` (`0x0015`) oraz `WM_SETTINGCHANGE` (`0x001A`, `"Colors"`) do otwartych okien przez `SendMessageTimeout` z flagą `SMTO_ABORTIFHUNG`.
4. Restartuje proces `explorer.exe` wyłącznie w bieżącej sesji użytkownika w wątku w tle, dzięki czemu pulpit i okna Eksploratora od razu przyjmują nowe barwy.

### Powrót do domyślnych kolorów
Przycisk **Przywróć domyślne** ustawia wartości `0 120 215` oraz `0 102 204` w obu polach wyboru i natychmiast zapisuje je w systemie.

### Ciemny interfejs bez obramowania
- Okno bez ramek na tle `#000000` z animacją otwierania, minimalizowania oraz zamykania.
- Ogranicza przesuwanie okna do obszaru roboczego aktywnego monitora przez `WM_MOVING` (`0x0216`) i `MonitorFromWindow` / `GetMonitorInfo`. Margines: 14 px.
- Przełącza języki **PL**, **RU**, **UA** oraz **EN** bez restartu przy użyciu wektorowych flag w XAML i zapisuje wybór w `config.ini`.
- Przycisk wstecz otwiera panel główny z aktywnym modułem **Zaznaczenie** oraz miejscem na sekcje **System**, **Interfejs** i **Czyszczenie**.

---

## Pasek podglądu rejestru

Na dole okna znajduje się pasek stanu pokazujący na bieżąco wartości RGB w formacie stosowanym przez rejestr Windows:

```text
Rejestr: Hilight: 0 120 215 | HotTrackingColor: 0 102 204
```

Wartości aktualizują się natychmiast w trakcie przesuwania wskaźnika lub po wpisaniu kodu Hex.

---

## Budowanie ze źródeł

### Wymagania
- Windows z **.NET Framework 4.5** lub nowszym
- **MSBuild** (`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe`, dostępny standardowo w systemie Windows)

### Metoda 1: skrypt `build.bat`
Uruchom plik `build.bat` z głównego katalogu repozytorium. Skrypt skompiluje wersję `Release` dla `x64` i skopiuje `Twiker.exe` do katalogu głównego.

### Metoda 2: bezpośrednio przez MSBuild
```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe Twiker.csproj /p:Configuration=Release /v:minimal
```

Plik wykonywalny zostanie wygenerowany w ścieżce `bin\Release\Twiker.exe`.

---

## Struktura projektu

```text
Twiker/
├── App.xaml / App.xaml.cs              Punkt startowy aplikacji oraz metadane zestawu
├── Controls/
│   ├── ColorPickerCard.xaml            Widok pola HSV, paska odcieni, próbki i pola Hex
│   └── ColorPickerCard.xaml.cs         Obsługa myszy, konwersja HSV/RGB i parsowanie Hex
├── Core/
│   └── NativeMethods.cs                Deklaracje Win32 P/Invoke (user32.dll)
├── Helpers/
│   ├── AnimationHelper.cs              Zamrożone krzywe CubicEase i animacje przezroczystości
│   ├── ColorHelper.cs                  Konwersje HSV, RGB, Hex oraz Win32 COLORREF
│   └── LanguageSwitcher.cs             Animowany przełącznik flag i tekstów interfejsu
├── Models/
│   └── AppLang.cs                      Typ wyliczeniowy języków (PL, RU, UA, EN)
├── Services/
│   ├── LocalizationService.cs          Słownik tłumaczeń i obsługa pliku config.ini
│   ├── SystemThemeService.cs           Zapis do rejestru, SetSysColors i restart Eksploratora
│   └── WindowBoundsService.cs          Dopasowanie położenia okna do obszaru roboczego
├── Views/
│   ├── MainWindow.xaml                 Okno bez ramek, hub zakładek i przyciski sterujące
│   └── MainWindow.xaml.cs              Obsługa WndProc, przejścia widoków i logika okna
├── Twiker.csproj                       Konfiguracja projektu MSBuild (.NET 4.5, x64)
└── build.bat                           Skrypt budowania wersji Release
```

---

## Informacje techniczne

- Przycisk **Zastosuj** restartuje wyłącznie proces `explorer.exe` przypisany do aktywnej sesji użytkownika (`SessionId`), przez co otwarte foldery Eksploratora zamkną się na moment odświeżenia powłoki.
- Wybrany język zapisywany jest obok programu w pliku `config.ini` w sekcji `[Settings]`.
- Program modyfikuje wyłącznie gałąź `HKEY_CURRENT_USER`, dlatego nie wymaga uruchamiania z uprawnieniami administratora.
