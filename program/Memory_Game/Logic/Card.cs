using System.Drawing;

namespace Memory_Game.Logic
{
    public class Card
    {
        public int Id { get; }
        public Image Image { get; }
        public bool IsRevealed { get; set; }
        public bool IsMatched { get; set; }

        public Card(int id, Image image)
        {
            Id = id;
            Image = image;
            IsRevealed = false;
            IsMatched = false;
        }
    }
}
