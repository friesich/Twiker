using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using Twiker.Models;

namespace Twiker.Services
{
    public struct LocalizedStrings
    {
        public string FillTitle;
        public string BorderTitle;
        public string Hue;
        public string Apply;
        public string Reset;
        public string RegistryPrefix;
        public string HubSelection;
        public string HubSystem;
        public string HubInterface;
        public string HubCleanup;
        public string HubSubtitle;
        public string HubInDev;
    }

    public static class LocalizationService
    {
        private static readonly string ConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.ini");

        private static readonly Dictionary<AppLang, LocalizedStrings> Translations = new Dictionary<AppLang, LocalizedStrings>
        {
            {
                AppLang.PL, new LocalizedStrings
                {
                    FillTitle = "Kolor wypełnienia",
                    BorderTitle = "Kolor obramowania",
                    Hue = "Odcień",
                    Apply = "Zastosuj",
                    Reset = "Przywróć domyślne",
                    RegistryPrefix = "Rejestr:",
                    HubSelection = "Zaznaczenie",
                    HubSystem = "System",
                    HubInterface = "Interfejs",
                    HubCleanup = "Czyszczenie",
                    HubSubtitle = "Wybierz zakładkę powyżej",
                    HubInDev = "W przygotowaniu"
                }
            },
            {
                AppLang.RU, new LocalizedStrings
                {
                    FillTitle = "Цвет заливки",
                    BorderTitle = "Цвет обводки",
                    Hue = "Оттенок",
                    Apply = "Применить",
                    Reset = "Вернуть стандартные",
                    RegistryPrefix = "Реестр:",
                    HubSelection = "Выделение",
                    HubSystem = "Система",
                    HubInterface = "Интерфейс",
                    HubCleanup = "Очистка",
                    HubSubtitle = "Выберите вкладку выше для настройки",
                    HubInDev = "Раздел в разработке"
                }
            },
            {
                AppLang.UA, new LocalizedStrings
                {
                    FillTitle = "Колір заливки",
                    BorderTitle = "Колір обводки",
                    Hue = "Відтінок",
                    Apply = "Застосувати",
                    Reset = "Повернути стандартні",
                    RegistryPrefix = "Реєстр:",
                    HubSelection = "Виділення",
                    HubSystem = "Система",
                    HubInterface = "Інтерфейс",
                    HubCleanup = "Очищення",
                    HubSubtitle = "Оберіть вкладку вище для налаштування",
                    HubInDev = "У розробці"
                }
            },
            {
                AppLang.EN, new LocalizedStrings
                {
                    FillTitle = "Fill Color",
                    BorderTitle = "Border Color",
                    Hue = "Hue",
                    Apply = "Apply",
                    Reset = "Restore Defaults",
                    RegistryPrefix = "Registry:",
                    HubSelection = "Selection",
                    HubSystem = "System",
                    HubInterface = "Interface",
                    HubCleanup = "Cleanup",
                    HubSubtitle = "Select a tab above to configure",
                    HubInDev = "In development"
                }
            }
        };

        public static LocalizedStrings GetStrings(AppLang lang)
        {
            LocalizedStrings result;
            return Translations.TryGetValue(lang, out result) ? result : Translations[AppLang.RU];
        }

        public static AppLang LoadLanguage()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    foreach (string line in File.ReadLines(ConfigPath))
                    {
                        string trimmed = line.TrimStart();
                        if (trimmed.StartsWith("language=", StringComparison.OrdinalIgnoreCase))
                        {
                            int eqIndex = trimmed.IndexOf('=');
                            if (eqIndex > 0)
                            {
                                string code = trimmed.Substring(eqIndex + 1).Trim().ToLowerInvariant();
                                return ParseLangCode(code);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error loading language: " + ex.Message);
            }

            return AppLang.RU;
        }

        public static void SaveLanguage(AppLang lang)
        {
            try
            {
                File.WriteAllText(ConfigPath, "[Settings]\r\nlanguage=" + GetLangCode(lang) + "\r\n");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error saving language: " + ex.Message);
            }
        }

        public static AppLang ParseLangCode(string code)
        {
            switch (code)
            {
                case "pl": return AppLang.PL;
                case "ua": return AppLang.UA;
                case "en": return AppLang.EN;
                default: return AppLang.RU;
            }
        }

        public static string GetLangCode(AppLang lang)
        {
            switch (lang)
            {
                case AppLang.PL: return "pl";
                case AppLang.UA: return "ua";
                case AppLang.EN: return "en";
                default: return "ru";
            }
        }
    }
}
