using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memory_Game.Logic
{
    public class Board
    {
        private readonly Random rnd = new Random();

        public List<Card> Cards { get; private set; }

        public Board(List<Image> imageSet, int cardCount)
        {
            Cards = GenerateBoard(imageSet, cardCount);
        }

        private List<Card> GenerateBoard(List<Image> imageSet, int cardCount)
        {
            int pairCount = cardCount / 2;

            // Bilder für Paare wählen
            var selected = imageSet.Take(pairCount).ToList();
            var duplicated = selected.Concat(selected).ToList();

            // Shuffle
            for (int i = duplicated.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                (duplicated[i], duplicated[j]) = (duplicated[j], duplicated[i]);
            }

            // In Card-Objekte umwandeln
            return duplicated.Select(img => new Card(img)).ToList();
        }
    }
}