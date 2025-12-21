using Memory_Game.Logic;
using System;

// For lists
using System.Collections.Generic;

// For card images
using System.Drawing;
using System.Linq;

namespace Memory_Game.Logic
{
    // This class contains the complete game logic
    public class GameLogic
    {
        // Indicates whether the game is running in multiplayer mode
        public bool IsMultiplayer { get; }

        // Stores the current game mode (Easy, Medium, Hard)
        public string Mode { get; }

        // Current player (1 or 2)
        public int CurrentPlayer { get; private set; } = 1;

        // Points of player 1
        public int Player1Points { get; private set; }

        // Points of player 2
        public int Player2Points { get; private set; }

        // Contains the game board with all cards
        public Board Board { get; private set; }

        // Counts the number of moves
        // ONE move = two flipped cards
        public int Moves { get; private set; }

        // Stores the total game time in seconds
        // (important for highscore)
        public int ElapsedTimeSeconds { get; private set; }

        // First revealed card (can be empty → null)
        private Card? firstCard;

        // Second revealed card (can be empty → null)
        private Card? secondCard;

        // Blocks input while cards are being flipped back
        public bool IsBusy { get; private set; } = false;

        // Returns whether two cards are currently opened
        public bool TwoCardsOpened =>
            firstCard != null && secondCard != null;



        public GameLogic(
            string mode,
            Dictionary<string, List<Image>> imageSets,
            bool isMultiplayer)
        {
            // Safety check:
            // If no image set exists → throw error
            if (imageSets == null || !imageSets.ContainsKey(mode))
                throw new ArgumentException(
                    "Invalid game mode or image set missing");

            // Store mode
            Mode = mode;

            // Store multiplayer status
            IsMultiplayer = isMultiplayer;

            // Determine number of cards based on the mode
            int cardCount = GetCardCount(mode);

            // Get matching images for the selected mode
            var selectedSet = imageSets[mode];

            // Create a new game board
            Board = new Board(selectedSet, cardCount);
        }


        // DETERMINES THE NUMBER OF CARDS

        private int GetCardCount(string mode)
        {
            return mode switch
            {
                "Einfach" => 12,  // 6 pairs
                "Mittel" => 16,   // 8 pairs
                "Schwer" => 20,   // 10 pairs
                _ => 12
            };
        }


        // FLIP A CARD
        public bool TryFlipCard(
            int index,
            out bool isMatch,
            out bool isComplete)
        {
            // Set default values
            isMatch = false;
            isComplete = false;

            // Do not allow input during animations
            if (IsBusy)
                return false;

            // Get card by index
            Card clicked = Board.Cards[index];

            // Ignore already revealed or matched cards
            if (clicked.IsRevealed || clicked.IsMatched)
                return false;

            // Reveal card
            clicked.IsRevealed = true;


            // First card
            if (firstCard == null)
            {
                firstCard = clicked;
                return true;
            }



            // Second card
            secondCard = clicked;

            // One move consists of two cards
            Moves++;

            // Block further clicks
            IsBusy = true;

            // Check if the cards match
            bool match = firstCard.Id == secondCard.Id;
            isMatch = match;

            if (match)
            {
                // Mark cards as matched
                firstCard.IsMatched = true;
                secondCard.IsMatched = true;

                // Award points only in multiplayer mode
                if (IsMultiplayer)
                    AddPoint();

                // Reset opened cards
                ClearOpenedCards();

                // Allow input again
                IsBusy = false;

                // Check if all cards have been matched
                isComplete = Board.Cards.All(c => c.IsMatched);
            }

            return true;
        }


        // Flip back a wrong pair
        public void ResetFailedPair()
        {
            // Hide first card again
            if (firstCard != null)
                firstCard.IsRevealed = false;

            // Hide second card again
            if (secondCard != null)
                secondCard.IsRevealed = false;

            // Reset opened cards
            ClearOpenedCards();

            // Allow input again
            IsBusy = false;
        }


        // Helper method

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

        // Switch player
        public void SwitchPlayer()
        {
            CurrentPlayer = (CurrentPlayer == 1) ? 2 : 1;
        }


        // Store game time (for highscore)

        public void SetElapsedTime(int seconds)
        {
            ElapsedTimeSeconds = seconds;
        }
    }
}
