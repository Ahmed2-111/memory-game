using Memory_Game.Logic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Memory_Game.Forms
{
    public partial class GameForm : Form
    {
        private string mode;

        private List<Image> fruitImages;
        private List<Image> animalImages;
        private List<Image> objectImages;

        private Dictionary<string, List<Image>> imageSets;

        private GameLogic logic;

        public GameForm(string mode)
        {
            InitializeComponent();

            this.mode = mode;

            LoadResources();
            CreateImageSetDictionary();

            logic = new GameLogic(mode, imageSets);

            InitializeTopBar();
            BuildUIBoard();
        }

        
        //  Ressourcen laden (UI darf das tun)
        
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

        private void CreateImageSetDictionary()
        {
            imageSets = new Dictionary<string, List<Image>>
            {
                { "Einfach", fruitImages },
                { "Mittel", animalImages },
                { "schwer", objectImages }
            };
        }

        
        //  UI Setup
        
        private void InitializeTopBar()
        {
            lblMode.Text = "Modus: " + mode;
            lblUser.Text = "Spieler: -";
            lblTimer.Text = "Zeit: 00:00";
            lblMoves.Text = "Züge: 0";
        }

        private void BuildUIBoard()
        {
            flpCards.Controls.Clear();
            var cards = logic.Board.Cards;

            for (int i = 0; i < cards.Count; i++)
            {
                Button btn = CreateCardButton();
                btn.Tag = i;
                btn.Click += Card_Click;
                flpCards.Controls.Add(btn);
            }

            RefreshUI();
        }

        
        //  Kartenklick UI 
       
        private void Card_Click(object sender, EventArgs e)
        {
            Button clickedBtn = (Button)sender;
            int index = (int)clickedBtn.Tag;

            bool isMatch, isComplete;

            // Logik entscheidet
            if (!logic.TryFlipCard(index, out isMatch, out isComplete))
                return;

            RefreshUI();

            if (!isMatch)
            {
                var t = new System.Windows.Forms.Timer();
                t.Interval = 800;
                t.Tick += (s, args) =>
                {
                    t.Stop();
                    logic.ResetFailedPair();
                    RefreshUI();
                };
                t.Start();
            }

            if (isComplete)
            {
                MessageBox.Show("Glückwunsch, du hast das Spiel beendet!");
            }
        }

        
        //  UI aktualisieren anhand des Zustands der Logik
        
        private void RefreshUI()
        {
            for (int i = 0; i < logic.Board.Cards.Count; i++)
            {
                var card = logic.Board.Cards[i];
                Button btn = (Button)flpCards.Controls[i];

                if (card.IsRevealed || card.IsMatched)
                {
                    btn.BackgroundImage = card.Image;
                }
                else
                {
                    btn.BackgroundImage = Properties.Resources.orange;
                }

                btn.BackgroundImageLayout = ImageLayout.Stretch;
            }

            lblMoves.Text = "Züge: " + logic.Moves;
        }

        
        //  UI – Kartenaussehen
     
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