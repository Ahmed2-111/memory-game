using Memory_Game.Data;


namespace Memory_Game.Data
{
    // This class is STATIC
    // because we do not need to store state
    // and it should be easily accessible throughout the project
    public static class HighscoreManager
    {
        // Central database instance
        // Created exactly ONCE and reused
        private static readonly LocalDatabaseService _db =
            new LocalDatabaseService();


        // STORES A HIGHSCORE IN THE DATABASE

        public static void SaveHighscore(
            string playerName,            // Player name
            int timeSeconds,              // Game time in seconds
            int moves,                    // Number of moves
            string gameMode               // Game mode (Easy/Medium/Hard)
        )
        {

            // Create a new highscore object
            var score = new Highscore
            {
                PlayerName = playerName,      // Set player name
                TimeSeconds = timeSeconds,    // Set time
                Moves = moves,                // Set moves
                GameMode = gameMode,          // Set mode
                PlayedAt = DateTime.Now       // Current date/time
            };


            // Pass the object to the database service
            _db.SaveHighscore(score);
        }


        // LOADS ALL HIGHSCORES FROM THE DATABASE
        public static List<Highscore> LoadHighscores()
        {
            // Fetches all highscores from the database
            // and returns them as a list
            return _db.LoadHighscores();
        }
    }
}
