using System;
using System.IO;
using System.Media;
using System.Reflection;

namespace Memory_Game.Logic
{
    // Zentrale Verwaltung aller Soundeffekte im Spiel
    public static class SoundManager
    {
        // ---------------- BASIS ----------------
        private static void Play(string fileName)
        {
            // Wenn Sound deaktiviert ist → nichts tun
            if (!SettingsManager.SoundEnabled)
                return;

            try
            {
                // Embedded Resource Pfad
                string resourcePath = $"Memory_Game.Properties.Resources.Sounds.{fileName}";

                Assembly assembly = Assembly.GetExecutingAssembly();
                using Stream? stream = assembly.GetManifestResourceStream(resourcePath);

                if (stream == null)
                    return;

                SoundPlayer player = new SoundPlayer(stream);
                player.Play();
            }
            catch
            {
                // Fehler bewusst ignorieren
                // Sound darf das Spiel niemals crashen
            }
        }

        // ---------------- SPIEL SOUNDS ----------------

        // Karte wird umgedreht
        public static void PlayCardFlip()
            => Play("card_flip.wav");

        // Richtiges Paar gefunden
        public static void PlayMatchSuccess()
            => Play("match_success.wav");

        // Falsches Paar
        public static void PlayMatchFail()
            => Play("match_fail.wav");

        // Spiel beendet
        public static void PlayGameEnd()
            => Play("game_end.wav");

        // Button-Klick (z.B. Zurück, Speichern)
        public static void PlayButtonClick()
            => Play("button_click.wav");

        // Spiel pausiert
        public static void PlayPause()
            => Play("pause.wav");

        // Spiel fortgesetzt
        public static void PlayResume()
            => Play("resume.wav");
    }
}
