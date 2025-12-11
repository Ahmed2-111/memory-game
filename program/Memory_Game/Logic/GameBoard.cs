using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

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

            // Sicherstellen, dass genügend Bilder vorhanden sind, um die benötigte Anzahl von Paaren zu bilden
            if (imageSet.Count < pairCount)
                throw new Exception($"Nicht genügend Bilder vorhanden! Benötigt: {pairCount} Bilder.");

            // Nur die benötigten Bilder auswählen
            var selectedImages = imageSet.Take(pairCount).ToList();

            var cards = new List<Card>();

            // Für jedes Bild werden zwei Karten mit derselben ID erzeugt
            for (int id = 0; id < pairCount; id++)
            {
                Image img = selectedImages[id];

                cards.Add(new Card(id, img));
                cards.Add(new Card(id, img));
            }

            // Karten mischen (Fisher–Yates-Shuffle)
            Shuffle(cards);

            return cards;
        }

        private void Shuffle(List<Card> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}
