# Twiker

[English](readme/README.en.md) | [Русский](readme/README.ru.md) | [Polski](readme/README.pl.md) | [Українська](readme/README.ua.md)

[![Download Latest Release](https://img.shields.io/github/v/release/friesich/Twiker?label=Download%20Latest%20Release&style=for-the-badge)](https://github.com/friesich/Twiker/releases/latest)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg?style=for-the-badge)](LICENSE)

> **[Download Latest Release (`Twiker.exe`)](https://github.com/friesich/Twiker/releases/latest)** — Standalone ~50 KB x64 Windows executable, zero external dependencies.

A compact Windows desktop utility for customizing the marquee selection rectangle in File Explorer and on the desktop. Built with WPF and Win32 P/Invoke on .NET Framework 4.5, compiling into a single standalone executable around 50 KB with zero external dependencies.

## What Twiker Does

Windows hardcodes the desktop drag-selection box to a familiar blue palette (`0 120 215` fill and `0 102 204` border) and exposes no control for it inside Windows Settings. Changing it manually requires converting colors to space-separated RGB strings, writing two registry keys, notifying active windows, and restarting `explorer.exe`.

Twiker handles the entire pipeline in one click:

- Dual HSV color cards for **Fill Color** (`Hilight`) and **Border Color** (`HotTrackingColor`)
- Interactive 2D Saturation/Value canvas, Hue spectrum bar, live glow preview, and `#RRGGBB` hex input
- Direct registry sync, live `SetSysColors` and broadcast messaging (`WM_SYSCOLORCHANGE`, `WM_SETTINGCHANGE`), and automatic session-scoped `explorer.exe` restart
- One-click restore to stock Windows colors (`0 120 215` / `0 102 204`)
- Live UI localization in Polish, Russian, Ukrainian, and English stored in `config.ini`

## Documentation

Read the full guide, technical pipeline breakdown, and build instructions in your preferred language:

- [English documentation](readme/README.en.md)
- [Документация на русском](readme/README.ru.md)
- [Dokumentacja po polsku](readme/README.pl.md)
- [Документація українською](readme/README.ua.md)

## Quick Build

Run `build.bat` on Windows, or invoke MSBuild directly:

```bat
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe Twiker.csproj /p:Configuration=Release /v:minimal
```
