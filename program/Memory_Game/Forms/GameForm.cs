using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Memory_Game.Forms
{
    public partial class GameForm : Form
    {
        private string mode;
       
        private List<Image> fruitImages = new List<Image>();
        private List<Image> animalImages = new List<Image>();
        private List<Image> objectImages = new List<Image>();
        private readonly Random random = new Random();


        public GameForm(string mode )
        {
            InitializeComponent();

            this.mode = mode;
            


            LoadResources();
            InitializeTopBar();
            CreateBoardBasedOnMode();
        }


       



        
        private void LoadResources()
        {
            fruitImages = new List<Image>
            {
                Properties.Resources.apple,
                Properties.Resources.banana,
                Properties.Resources.kiwi,
                Properties.Resources.orange,
                Properties.Resources.pear,
                Properties.Resources.watermelon
            };

            animalImages = new List<Image>
            {
                Properties.Resources.cat,
                Properties.Resources.dog,
                Properties.Resources.lion,
                Properties.Resources.monkey,
                Properties.Resources.panda,
                Properties.Resources.elephant,
                Properties.Resources.bird,
                Properties.Resources.fish
            };


            objectImages = new List<Image>   
            {
              Properties.Resources.bus,
              Properties.Resources.house,
              Properties.Resources.key,
              Properties.Resources.bicycle,
              Properties.Resources.camera,
              Properties.Resources.padlock,
              Properties.Resources.star,
              Properties.Resources.encrypted,
              Properties.Resources.ship,
              Properties.Resources.heart

            };



        }



        private void InitializeTopBar()
        {
            lblMode.Text = "Modus: " + mode;
            lblUser.Text = "Spieler: -";
            lblTimer.Text = "Zeit: 00:00";
            lblMoves.Text = "Züge: 0";
        }



        private void CreateBoardBasedOnMode()
        {
            int cardCount = mode switch
            {
                "Einfach" => 12,
                "Mittel" => 16,
                "schwer" => 20,
                _ => 12,
            };

            CreateCardGrid(cardCount);
        }

      

        private void CreateCardGrid(int cardCount)
        {
            flpCards.Controls.Clear();

            // Automatisches Theme je Modus
            List<Image> selectedSet = mode switch
            {
                "Einfach" => fruitImages,                   
                "Mittel" => animalImages,

                "schwer" => objectImages,
                _ => fruitImages
            };

            int pairCount = cardCount / 2;

            var selectedImages = selectedSet.Take(pairCount).ToList();

            var cards = selectedImages.Concat(selectedImages).ToList();

            // Shuffle
            for (int i = cards.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                (cards[i], cards[j]) = (cards[j], cards[i]);
            }

            foreach (Image img in cards)
            {
                Button card = CreateCardButton();
                card.BackgroundImage = img;
                card.BackgroundImageLayout = ImageLayout.Stretch;
                flpCards.Controls.Add(card);
            }
        }





        private Button CreateCardButton()
        {
            return new Button
            {
                Width = 90,
                Height = 90,
                Margin = new Padding(8),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(45, 45, 48),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
        }



        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormMainMenu().Show();
            this.Close();
        }
    }
}
