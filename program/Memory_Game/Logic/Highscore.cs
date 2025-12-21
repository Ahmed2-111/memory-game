using System;

namespace Memory_Game.Data
{

    // Represents a single highscore entry in the database

    public class Highscore
    {
        // Primary key from the database
        public int Id { get; set; }

        // Player name
        public string PlayerName { get; set; } = string.Empty;

        // Time required in seconds
        public int TimeSeconds { get; set; }

        // Number of moves made
        public int Moves { get; set; }

        // Game mode (Easy / Medium / Hard / Multi)
        public string GameMode { get; set; } = string.Empty;

        // Date and time when the game was finished
        public DateTime PlayedAt { get; set; }
    }
}
