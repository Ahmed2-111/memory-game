using Microsoft.VisualBasic.Logging;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memory_Game.Logic
{
    public class GameLogic
    {
        public bool IsMultiplayer { get; }

        public int CurrentPlayer { get; private set; } = 1;
        public int Player1Points { get; private set; }
        public int Player2Points { get; private set; }

        public Board Board { get; private set; }
        public int Moves { get; private set; }

        public int TotalTimeSeconds { get; private set; }
        public string WinnerName { get; private set; }

        public string Mode { get; }

        private Card firstCard;
        private Card secondCard;
        public bool TwoCardsOpened => firstCard != null && secondCard != null;

        
        public GameLogic(string mode, Dictionary<string, List<Image>> imageSets, bool isMultiplayer)    
        {
            Mode = mode;
            IsMultiplayer = isMultiplayer;

            int cardCount = GetCardCount(mode);
            var set = imageSets[mode];

            Board = new Board(set, cardCount);
        }

        private int GetCardCount(string mode)
        {
            return mode switch
            {
                "Einfach" => 12,
                "Mittel" => 16,
                "schwer" => 20,
                 _ => 12,
            };
        }

        // UI ruft diese Methode auf wenn eine Karte angeklickt wird
        public bool TryFlipCard(int index, out bool isMatch, out bool isComplete)
        {
            isMatch = false;
            isComplete = false;

            Card clicked = Board.Cards[index];

            if (clicked.IsRevealed || clicked.IsMatched)
                return false;

            clicked.IsRevealed = true;

            if (firstCard == null)
            {
                firstCard = clicked;
                return true;
            }

            secondCard = clicked;
            Moves++;

            // MATCH?
            if (firstCard.Image == secondCard.Image)
            {
                firstCard.IsMatched = true;
                secondCard.IsMatched = true;

                isMatch = true;

                if (IsMultiplayer)
                {
                    if (CurrentPlayer == 1) Player1Points++;
                    else Player2Points++;
                }

                firstCard = null;
                secondCard = null;

                isComplete = Board.Cards.All(c => c.IsMatched); // prüft ob alle paare gefunden wurden
                return true;
            }

            if (IsMultiplayer)
            {
                SwitchPlayer();
            }


            // Kein Match → UI soll später wieder umdrehen
            return true;
        }

        // Wird von UI aufgerufen wenn die 2 Karten zurückgedreht werden sollen
        public void ResetFailedPair()
        {
            if (firstCard != null) firstCard.IsRevealed = false;
            if (secondCard != null) secondCard.IsRevealed = false;

            firstCard = null;
            secondCard = null;
        }
        public void HandleWrongPair(Action refreshUI)
        {
            var t = new System.Windows.Forms.Timer();
            t.Interval = 800;
            t.Tick += (s, args) =>
            {
                t.Stop();
                t.Dispose();

                ResetFailedPair();
                refreshUI();
            };
            t.Start();
        }
        private void SwitchPlayer() // Funktion für den Multiplayer ausschließlich
        {
            CurrentPlayer = (CurrentPlayer == 1) ? 2 : 1; 
        }

        public void SetElapsedTime(int seconds)
        {
            TotalTimeSeconds = seconds;
        }



    }
}
