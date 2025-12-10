using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Memory_Game.Logic
{
    public class GameLogic
    {
        public bool IsMultiplayer { get; }
        public string Mode { get; }

        public int CurrentPlayer { get; private set; } = 1;
        public int Player1Points { get; private set; }
        public int Player2Points { get; private set; }

        public Board Board { get; private set; }
        public int Moves { get; private set; }
        public int TotalTimeSeconds { get; private set; }

        private Card firstCard;
        private Card secondCard;

        
        public bool IsBusy { get; private set; } = false;

        public bool TwoCardsOpened => firstCard != null && secondCard != null;


        public GameLogic(string mode, Dictionary<string, List<Image>> imageSets, bool isMultiplayer)
        {
            Mode = mode;
            IsMultiplayer = isMultiplayer;

            int cardCount = GetCardCount(mode);
            var selectedSet = imageSets[mode];

            Board = new Board(selectedSet, cardCount);
        }

        private int GetCardCount(string mode)
        {
            return mode switch
            {
                "Einfach" => 12,
                "Mittel" => 16,
                "Schwer" => 20,
                _ => 12,
            };
        }


      
        public bool TryFlipCard(int index, out bool isMatch, out bool isComplete)
        {
            isMatch = false;
            isComplete = false;

            
            if (IsBusy)
                return false;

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

           
            IsBusy = true;

           
            bool match = firstCard.Id == secondCard.Id;
            isMatch = match;

            if (match)
            {
                firstCard.IsMatched = true;
                secondCard.IsMatched = true;

                if (IsMultiplayer)
                    AddPoint();

               
                ClearOpenedCards();
                IsBusy = false;

                isComplete = Board.Cards.All(c => c.IsMatched);
            }

            return true;
        }


      
        public void ResetFailedPair()
        {
            if (firstCard != null) firstCard.IsRevealed = false;
            if (secondCard != null) secondCard.IsRevealed = false;

            ClearOpenedCards();
            IsBusy = false;
        }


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


        public void SwitchPlayer()
        {
            CurrentPlayer = (CurrentPlayer == 1) ? 2 : 1;
        }


       
        public void SetElapsedTime(int seconds)
        {
            TotalTimeSeconds = seconds;
        }
    }
}
