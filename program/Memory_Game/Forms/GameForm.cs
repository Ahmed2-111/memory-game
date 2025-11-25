using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using System.Collections.Generic;

namespace Memory_Game.Forms
{
    public partial class GameForm : Form
    {
        private string mode;
        private string theme;
        private List<Image> fruitImages = new List<Image>();
        private readonly Random random = new Random();


        public GameForm(string mode)
        {
            InitializeComponent();

            this.mode = mode;
            this.theme = "Früchte";

            LoadResources();
            InitializeTopBar();
            CreateBoardBasedOnMode();
        }


        public GameForm(int pairCount, string theme)
        {
            InitializeComponent();

            this.mode = $"{theme} – {pairCount} Paare";
            this.theme = theme;

            LoadResources();
            InitializeTopBar();

            CreateCardGrid(pairCount * 2);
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
                "Einfach" => 6,
                "Mittel" => 8,
                "Schwer" => 12,
                _ => 6,
            };

            CreateCardGrid(cardCount);
        }



        private void CreateCardGrid(int cardCount)
        {
            flpCards.Controls.Clear();

            if (theme == "Früchte")
            {
                int pairCount = cardCount / 2;

                
                var selected = fruitImages.Take(pairCount).ToList();

                // Paare erstellen
                var cards = selected.Concat(selected).ToList();

                
                for (int i = cards.Count - 1; i > 0; i--)
                {
                    int j = random.Next(i + 1);
                    (cards[i], cards[j]) = (cards[j], cards[i]);
                }

                // Button
                foreach (var img in cards)
                {
                    Button card = CreateCardButton();
                    card.BackgroundImage = img;
                    card.BackgroundImageLayout = ImageLayout.Stretch;
                    flpCards.Controls.Add(card);
                }
            }
            else
            {
                
                for (int i = 0; i < cardCount; i++)
                {
                    flpCards.Controls.Add(CreateCardButton());
                }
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
