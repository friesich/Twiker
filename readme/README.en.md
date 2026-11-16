# Twiker

[English](README.en.md) | [Русский](README.ru.md) | [Polski](README.pl.md) | [Українська](README.ua.md)

Drag a selection box across the Windows desktop or File Explorer and you get the exact same blue rectangle every time. Windows offers no option in Settings to change how that selection looks, burying both colors inside the registry as plain space-separated RGB strings.

**Twiker** turns those hidden parameters into a fast, tactile color studio built in pure WPF and Win32 API. The compiled binary weighs roughly 50 KB, needs no runtime installer on modern Windows, and ships with zero third-party packages.

---

## Core Capabilities

### Dual Color Studio (`Hilight` and `HotTrackingColor`)
Windows draws the marquee using two distinct system colors:
- **Fill Color (`Hilight`)**: the inner translucent area of the selection box (Windows default: `0 120 215` / `#0078D7`).
- **Border Color (`HotTrackingColor`)**: the crisp outer outline around the selection area (Windows default: `0 102 204` / `#0066CC`).

Each color gets its own card (`ColorPickerCard`) featuring:
- A 2D Saturation/Value canvas with smooth mouse capture during drag
- A full 360-degree Hue spectrum bar
- A live swatch preview with subtle matching glow
- A direct `#RRGGBB` hex input field with instant HSV synchronization

### Instant System Integration
Pressing **Apply** triggers a complete update sequence without forcing a Windows sign-out:
1. Writes both `R G B` triplets to `HKEY_CURRENT_USER\Control Panel\Colors` and `HKEY_CURRENT_USER\Control Panel\Desktop\Colors`.
2. Updates the live Win32 palette via `SetSysColors` (`COLOR_HIGHLIGHT` = `13`, `COLOR_HOTLIGHT` = `26`).
3. Broadcasts `WM_SYSCOLORCHANGE` (`0x0015`) and `WM_SETTINGCHANGE` (`0x001A`, `"Colors"`) to top-level windows using `SendMessageTimeout` with `SMTO_ABORTIFHUNG`.
4. Restarts `explorer.exe` inside the current Windows session on a background thread so the desktop and Explorer windows adopt the new marquee immediately.

### One-Click Stock Restore
The **Restore Defaults** button resets both pickers to `0 120 215` and `0 102 204` and applies them back to the system right away.

### Custom Frameless Interface
- **Monochrome Dark Surface**: `#000000` canvas with soft borders, scale/opacity/translate transitions on open, minimize, restore, and close.
- **Smart Work-Area Clamping**: hooks `WM_MOVING` (`0x0216`) and queries `MonitorFromWindow` / `GetMonitorInfo` so dragging the window stays neatly within the active monitor work area (with a 14 px edge tolerance).
- **Live 4-Language Switcher**: vector flags drawn directly in XAML for **PL**, **RU**, **UA**, and **EN**, complete with animated text fades, width interpolation on buttons, and persistence in `config.ini`.
- **Modular Hub Shell**: the back button opens the central hub featuring **Selection** (active marquee editor) alongside upcoming **System**, **Interface**, and **Cleanup** modules.

---

## Live Registry Status Bar

At the bottom of the window, a status strip mirrors the currently selected RGB triplets in real time in exact Windows registry format:

```text
Registry: Hilight: 0 120 215 | HotTrackingColor: 0 102 204
```

This makes it easy to inspect or copy exact `R G B` values before applying them.

---

## Building from Source

### Requirements
- Windows with **.NET Framework 4.5** or newer
- **MSBuild** (`C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe`, built into Windows)

### Option 1: Using `build.bat`
Run `build.bat` from the repository root. It builds the `Release` target (`x64`, optimizations enabled) and copies the compiled `Twiker.exe` right into the project root.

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
