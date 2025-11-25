using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memory_Game.Logic
{
    public class GameBoard
    {
        public int Rows { get; }
        public int Columns { get; }
        public Card[,] Cards { get; }

        public GameBoard(int rows, int columns, List<Card> allCards)
        {
            Rows = rows;
            Columns = columns;
            Cards = new Card[rows, columns];

            InitializeBoard(allCards);
        }

        private void InitializeBoard(List<Card> cards)
        {
            // Karten mischen
            var random = new Random();
            var shuffled = cards.OrderBy(x => random.Next()).ToList();

            int index = 0;

            // 2D Array füllen
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    Cards[r, c] = shuffled[index];
                    index++;
                }
            }
        }
    }
}
