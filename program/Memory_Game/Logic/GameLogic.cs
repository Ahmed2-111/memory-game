using Memory_Game.Logic;
using System;

// Für Listen 
using System.Collections.Generic;

// Für Bilder der Karten
using System.Drawing;
using System.Linq;

namespace Memory_Game.Logic
{
    // Diese Klasse enthält die komplette Spiellogik
    public class GameLogic
    {
        // Gibt an, ob das Spiel im Multiplayer-Modus läuft
        public bool IsMultiplayer { get; }

        // Speichert den aktuellen Spielmodus (Einfach, Mittel, Schwer)
        public string Mode { get; }

        // Aktueller Spieler (1 oder 2)
        public int CurrentPlayer { get; private set; } = 1;

        // Punkte von Spieler 1
        public int Player1Points { get; private set; }

        // Punkte von Spieler 2
        public int Player2Points { get; private set; }

        // Enthält das Spielfeld mit allen Karten
        public Board Board { get; private set; }

        // Zählt die Anzahl der Züge
        // EIN Zug = zwei aufgedeckte Karten
        public int Moves { get; private set; }

        // Speichert die gesamte Spielzeit in Sekunden
        // (wichtig für Highscore)
        public int ElapsedTimeSeconds { get; private set; }

        // Erste aufgedeckte Karte (kann leer sein → null)
        private Card? firstCard;

        // Zweite aufgedeckte Karte (kann leer sein → null)
        private Card? secondCard;

        // Blockiert Eingaben, während Karten zurückgedreht werden
        public bool IsBusy { get; private set; } = false;

        // Gibt zurück, ob gerade zwei Karten offen sind
        public bool TwoCardsOpened =>
            firstCard != null && secondCard != null;



        public GameLogic(
            string mode,
            Dictionary<string, List<Image>> imageSets,
            bool isMultiplayer)
        {
            // Sicherheitsprüfung:
            // Falls kein Bildset existiert → Fehler werfen
            if (imageSets == null || !imageSets.ContainsKey(mode))
                throw new ArgumentException(
                    "Ungültiger Spielmodus oder Bildset fehlt");

            // Modus speichern
            Mode = mode;

            // Multiplayer-Status speichern
            IsMultiplayer = isMultiplayer;

            // Anzahl der Karten anhand des Modus bestimmen
            int cardCount = GetCardCount(mode);

            // Passende Bilder für den Modus holen
            var selectedSet = imageSets[mode];

            // Neues Spielfeld erzeugen
            Board = new Board(selectedSet, cardCount);
        }

       
        // ERMITTELT DIE ANZAHL DER KARTEN
       
        private int GetCardCount(string mode)
        {
            return mode switch
            {
                "Einfach" => 12,  // 6 Paare
                "Mittel" => 16,  // 8 Paare
                "Schwer" => 20,  // 10 Paare
                _ => 12
            };
        }

        
        // KARTE AUFDECKEN
        public bool TryFlipCard(
            int index,
            out bool isMatch,
            out bool isComplete)
        {
            // Standardwerte setzen
            isMatch = false;
            isComplete = false;

            // Während Animationen keine Eingaben erlauben
            if (IsBusy)
                return false;

            // Karte anhand des Index holen
            Card clicked = Board.Cards[index];

            // Bereits offene oder gefundene Karten ignorieren
            if (clicked.IsRevealed || clicked.IsMatched)
                return false;

            // Karte aufdecken
            clicked.IsRevealed = true;

            
            // erste Karte
            if (firstCard == null)
            {
                firstCard = clicked;
                return true;
            }

            
            
            // zwei kart
            secondCard = clicked;

            // Ein Zug besteht aus zwei Karten
            Moves++;

            // Weitere Klicks blockieren
            IsBusy = true;

            // Prüfen, ob die Karten gleich sind
            bool match = firstCard.Id == secondCard.Id;
            isMatch = match;

            if (match)
            {
                // Karten als gefunden markieren
                firstCard.IsMatched = true;
                secondCard.IsMatched = true;

                // Punkte nur im Multiplayer vergeben
                if (IsMultiplayer)
                    AddPoint();

                // Karten zurücksetzen
                ClearOpenedCards();

                // Eingaben wieder erlauben
                IsBusy = false;

                // Prüfen, ob alle Karten gefunden wurden
                isComplete = Board.Cards.All(c => c.IsMatched);
            }

            return true;
        }

        
        // Falscch paar zurückgeben
        public void ResetFailedPair()
        {
            // Erste Karte wieder verdecken
            if (firstCard != null)
                firstCard.IsRevealed = false;

            // Zweite Karte wieder verdecken
            if (secondCard != null)
                secondCard.IsRevealed = false;

            // Karten zurücksetzen
            ClearOpenedCards();

            // Eingaben wieder erlauben
            IsBusy = false;
        }

        
        // Hilfs method
       
        private void ClearOpenedCards()
        {
            firstCard = null;
            secondCard = null;
        }

        private void AddPoint()
        {
            if (CurrentPlayer == 1)
                Player1Points++;
            else
                Player2Points++;
        }

        // Spieler wechseln 
        public void SwitchPlayer()
        {
            CurrentPlayer = (CurrentPlayer == 1) ? 2 : 1;
        }

        
        // Spiezeit Speicher (für Highscore)
        
        public void SetElapsedTime(int seconds)
        {
            ElapsedTimeSeconds = seconds;
        }
    }
}
