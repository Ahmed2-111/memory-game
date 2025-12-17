
using Memory_Game.Data;


namespace Memory_Game.Data
{
    // Diese Klasse ist STATIC,
    // weil wir keinen Zustand speichern müssen
    // und sie überall im Projekt leicht aufrufbar sein soll
    public static class HighscoreManager
    {
        // Zentrale Datenbank-Instanz
        // Wird genau EINMAL erstellt und wiederverwendet
        private static readonly LocalDatabaseService _db =
            new LocalDatabaseService();

        
        // SPEICHERT EINEN HIGHSCORE IN DER DATENBANK
        
        public static void SaveHighscore(
            string playerName,            // Name des Spielers
            int timeSeconds,              // Spielzeit in Sekunden
            int moves,                   // Anzahl der Züge
            string gameMode              // Spielmodus (Einfach/Mittel/Schwer)
        )
        {
           
            // Neues Highscore-Objekt erstellen
            var score = new Highscore
            {
                PlayerName = playerName,      // Spielername setzen
                TimeSeconds = timeSeconds,    // Zeit setzen
                Moves = moves,                // Züge setzen
                GameMode = gameMode,          // Modus setzen
                PlayedAt = DateTime.Now       // Aktuelles Datum/Zeit
            };

           
            // Übergibt das Objekt an den Datenbank-Service,
            _db.SaveHighscore(score);
        }


        // Lädt ALLE HIGHSCORES AUS DER DATENBANK
        public static List<Highscore> LoadHighscores()
        {
            // Holt alle Highscores aus der Datenbank
            // und gibt sie als Liste zurück
            return _db.LoadHighscores();
        }
    }
}
