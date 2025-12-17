using System;

namespace Memory_Game.Data
{
    
    //Repräsentiert einen einzelnen Highscore-Eintrag in der Datenbank.
    
    public class Highscore
    {
        // Primärschlüssel aus der Datenbank
        public int Id { get; set; }

        // Name des Spielers
        public string PlayerName { get; set; } = string.Empty;

        // Benötigte Zeit in Sekunden
        public int TimeSeconds { get; set; }

        // Anzahl der Spielzüge
        public int Moves { get; set; }

        // Spielmodus (Einfach / Mittel / Schwer / Multi)
        public string GameMode { get; set; } = string.Empty;

        // Zeitpunkt, wann das Spiel beendet wurde
        public DateTime PlayedAt { get; set; }
    }
}
