using System;
using System.Drawing;
using System.Windows.Forms;

namespace Memory_Game.Logic
{
    public class Card : Button
    {
        public int Id { get; }
        public bool IsFlipped { get; private set; }
        public bool IsMatched { get; private set; }

        private readonly Image frontImage;
        private readonly Image backImage;

        public event EventHandler<Card>? CardClicked;

        public Card(int id, Image front, Image back)
        {
            Id = id;

            frontImage = front;
            backImage = back;

            Width = 100;
            Height = 100;

            BackgroundImage = backImage;
            BackgroundImageLayout = ImageLayout.Stretch;

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;

            Margin = new Padding(10);
            Cursor = Cursors.Hand;

            // WICHTIG: Event korrekt aufrufen
            Click += (s, e) => CardClicked?.Invoke(this, this);
        }

        public void Flip()
        {
            if (IsMatched) return;

            IsFlipped = !IsFlipped;
            BackgroundImage = IsFlipped ? frontImage : backImage;
        }

        public void Match()
        {
            IsMatched = true;
            Enabled = false;
            BackColor = Color.LightGreen;
        }

        public void Reset()
        {
            IsFlipped = false;
            IsMatched = false;
            Enabled = true;

            BackgroundImage = backImage;
            BackColor = DefaultBackColor;
        }
    }
}
