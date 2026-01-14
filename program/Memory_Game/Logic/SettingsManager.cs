using System.Configuration;

namespace Memory_Game.Logic
{
    // Verwaltet alle globalen Spieleinstellungen
    public static class SettingsManager
    {
        // ---------------- SOUND ----------------
        public static bool SoundEnabled
        {
            get => GetBool("SoundEnabled", true);
            set => UpdateSetting("SoundEnabled", value.ToString().ToLower());
        }

        // ---------------- TIMER ----------------
        public static bool ShowTimer
        {
            get => GetBool("ShowTimer", true);
            set => UpdateSetting("ShowTimer", value.ToString().ToLower());
        }

        // ---------------- THEME ----------------
        public static string Theme
        {
            get => GetString("Theme", "Dark");
            set => UpdateSetting("Theme", value);
        }

        // ---------------- IMAGE CATEGORY ----------------
        // Mögliche Werte:
        // "Tiere", "Früchte", "Gemüse", "Fahrzeuge"
        public static string ImageCategory
        {
            get => GetString("ImageCategory", "Tiere");
            set => UpdateSetting("ImageCategory", value);
        }

        // =================================================
        // HILFSMETHODEN
        // =================================================

        private static bool GetBool(string key, bool defaultValue)
        {
            if (bool.TryParse(ConfigurationManager.AppSettings[key], out bool result))
                return result;

            return defaultValue;
        }

        private static string GetString(string key, string defaultValue)
        {
            return ConfigurationManager.AppSettings[key] ?? defaultValue;
        }

        private static void UpdateSetting(string key, string value)
        {
            var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            if (config.AppSettings.Settings[key] == null)
                config.AppSettings.Settings.Add(key, value);
            else
                config.AppSettings.Settings[key]!.Value = value;

            config.Save(ConfigurationSaveMode.Modified);
            ConfigurationManager.RefreshSection("appSettings");
        }
    }
}
