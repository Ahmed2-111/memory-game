using System;
using System.Drawing;
using System.Windows.Forms;

namespace Memory_Game.Logic
{
    public class Card
    {
        public Image Image { get; }
        public bool IsRevealed { get; set; }
        public bool IsMatched { get; set; }

        public Card(Image image)
        {
            Image = image;
            IsRevealed = false;
            IsMatched = false;
        }
    }
}