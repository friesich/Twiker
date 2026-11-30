# Twiker

[English](README.en.md) | [Русский](README.ru.md) | [Polski](README.pl.md) | [Українська](README.ua.md)

**Twiker** changes the fill and border colors of the drag-selection rectangle on the Windows desktop and in File Explorer. Windows has no option for this in Settings and stores both colors in the registry as space-separated RGB strings.

The app is built with WPF and Win32 API on .NET Framework 4.5. The compiled binary is around 50 KB, needs no installer on modern Windows, and uses no third-party packages.

---

## Features

### Color Pickers (`Hilight` and `HotTrackingColor`)
Windows draws the marquee using two distinct system colors:
- Fill (`Hilight`) sets the translucent interior of the selection box. Windows default is `0 120 215` (`#0078D7`).
- Border (`HotTrackingColor`) sets the outer outline. Windows default is `0 102 204` (`#0066CC`).

Each color gets its own card (`ColorPickerCard`) featuring:
- 2D Saturation/Value field with mouse capture while dragging
- 360-degree Hue bar
- Color preview with matching glow
- `#RRGGBB` hex input synced with HSV

### Instant System Integration
Pressing **Apply** triggers a complete update sequence without forcing a Windows sign-out:
1. Writes both `R G B` triplets to `HKEY_CURRENT_USER\Control Panel\Colors` and `HKEY_CURRENT_USER\Control Panel\Desktop\Colors`.
2. Updates the live Win32 palette via `SetSysColors` (`COLOR_HIGHLIGHT` = `13`, `COLOR_HOTLIGHT` = `26`).
3. Broadcasts `WM_SYSCOLORCHANGE` (`0x0015`) and `WM_SETTINGCHANGE` (`0x001A`, `"Colors"`) to top-level windows using `SendMessageTimeout` with `SMTO_ABORTIFHUNG`.
4. Restarts `explorer.exe` inside the current Windows session on a background thread so the desktop and Explorer windows adopt the new marquee immediately.

### One-Click Stock Restore
The **Restore Defaults** button resets both pickers to `0 120 215` and `0 102 204` and applies them back to the system right away.

### Window & Interface
- Frameless `#000000` window with open, minimize, restore, and close animations.
- Clamps window movement to the active monitor's work area via `WM_MOVING` (`0x0216`) and `MonitorFromWindow` / `GetMonitorInfo`, with a 14 px edge tolerance.
- Switches between **PL**, **RU**, **UA**, and **EN** without restarting using XAML vector flags, and saves the choice to `config.ini`.
- The back button opens the main hub with the active **Selection** module and placeholders for **System**, **Interface**, and **Cleanup**.

---

## Registry Status Bar

At the bottom of the window, a status strip mirrors the currently selected RGB triplets in real time in exact Windows registry format:

```text
Registry: Hilight: 0 120 215 | HotTrackingColor: 0 102 204
```

Values update as you move the picker or type a hex code.

---

## Building from Source

### Requirements
- Windows with **.NET Framework 4.5** or newer
- **MSBuild** (`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe`, built into Windows)

### Option 1: Using `build.bat`
Run `build.bat` from the repository root. It builds `Release` (`x64`) and copies `Twiker.exe` to the project root.

### Option 2: Using MSBuild Directly
```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe Twiker.csproj /p:Configuration=Release /v:minimal
```

The output executable will be located at `bin\Release\Twiker.exe`.

---

## Project Structure

```text
Twiker/
├── App.xaml / App.xaml.cs              Application entry point and assembly metadata
├── Controls/
│   ├── ColorPickerCard.xaml            HSV canvas, Hue bar, glow swatch, and hex box UI
│   └── ColorPickerCard.xaml.cs         Mouse capture, HSV/RGB conversion, and hex parsing
├── Core/
│   └── NativeMethods.cs                Win32 P/Invoke declarations (user32.dll)
├── Helpers/
│   ├── AnimationHelper.cs              Frozen CubicEase curves and brush alpha helpers
│   ├── ColorHelper.cs                  HSV/RGB/Hex/Win32 COLORREF conversions
│   └── LanguageSwitcher.cs             Animated flag indicator and label transitions
├── Models/
│   └── AppLang.cs                      Supported language enum (PL, RU, UA, EN)
├── Services/
│   ├── LocalizationService.cs          4-language dictionary and config.ini persistence
│   ├── SystemThemeService.cs           Registry read/write, SetSysColors, explorer restart
│   └── WindowBoundsService.cs          Multi-monitor work-area clamping on WM_MOVING
├── Views/
│   ├── MainWindow.xaml                 Frameless shell, hub layout, custom window controls
│   └── MainWindow.xaml.cs              WndProc hooks, window transitions, UI orchestration
├── Twiker.csproj                       MSBuild project configuration (.NET 4.5, x64)
└── build.bat                           One-click release build script
```

---

## Technical Notes

- Clicking **Apply** restarts `explorer.exe` only within your active Windows session (`SessionId`), closing open Explorer folders briefly while the shell reloads the updated selection colors.
- Language preference is stored alongside the executable in `config.ini` under `[Settings]`.
- All Win32 calls target standard `HKEY_CURRENT_USER` keys, so administrator privileges are not required.
