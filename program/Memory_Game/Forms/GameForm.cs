using Memory_game.Logic;
using Memory_Game.Logic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Memory_Game.Forms
{
    public partial class GameForm : Form
    {
        private bool isMultiplayer;
        private string player1;
        private string player2;

        private string mode;

        private System.Windows.Forms.Timer gameTimer;
        private int elapsedSeconds;

        private List<Image> fruitImages;
        private List<Image> animalImages;
        private List<Image> objectImages;

        private Dictionary<string, List<Image>> imageSets;

        private GameLogic logic;

        public GameForm(string mode, bool isMultiplayer, string player1 = null, string player2 = null)
        {
            InitializeComponent();



            this.mode = mode;
            this.isMultiplayer = isMultiplayer;
            this.player1 = player1;
            this.player2 = player2;

            elapsedSeconds = 0;
            lblTimer.Text = "Zeit: 00:00";

            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            LoadResources();
            CreateImageSetDictionary();

            logic = new GameLogic(mode, imageSets, isMultiplayer);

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
            lblMode.Text = "Schwierigkeit: " + mode;



            if (isMultiplayer)
            {
                lblUser.Text = $"{player1} VS {player2}";
            }
            else
            {
                lblUser.Text = $"Spieler: {player1}";
            }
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

            if (!logic.TryFlipCard(index, out isMatch, out isComplete))
                return;

            RefreshUI();

            // Nur wenn 2 Karten offen sind & NICHT matchen
            if (!isMatch && logic.TwoCardsOpened)
            {
                logic.HandleWrongPair(RefreshUI);
            }

            if (isComplete)
            {
                gameTimer.Stop();
                logic.SetElapsedTime(elapsedSeconds);


                if (logic.IsMultiplayer)
                {
                    string winner;
                    if (logic.Player1Points > logic.Player2Points) winner = $"{player1} gewinnt!";
                    else if (logic.Player2Points > logic.Player1Points) winner = $" {player2} gewinnt!";
                    else winner = "Unentschieden!";

                    MessageBox.Show(
                        $"Spiel vorbei!\n\n{winner}\n\n" +
                        $"Punkte {player1}: {logic.Player1Points}\n" +
                        $"Punkte {player2}: {logic.Player2Points}"
                    );
                }

                if (!logic.IsMultiplayer)   // Nur Einzelspieler
                {
                    HighscoreManager.SaveHighscore(new HighscoreEntry
                    {
                        Player = logic.WinnerName,                // "Spieler 1"
                        TimeSeconds = logic.TotalTimeSeconds,     // gemessene Zeit
                        Moves = logic.Moves,                      // Züge
                        Mode = mode                               // Einfach/Mittel/Schwer
                    });

                    if (!logic.IsMultiplayer)
                    {
                        var entry = new HighscoreEntry
                        {
                            Player = logic.WinnerName,
                            TimeSeconds = logic.TotalTimeSeconds,
                            Moves = logic.Moves,
                            Mode = mode
                        };

                        HighscoreManager.SaveHighscore(entry);

                        MessageBox.Show(
                            $"Highscore gespeichert!\n\n" +
                            $"Name: {entry.Player}\n" +
                            $"Zeit: {entry.TimeSeconds} Sekunden\n" +
                            $"Züge: {entry.Moves}\n" +
                            $"Modus: {entry.Mode}"
                        );
                    }


                }

                else
                {
                    MessageBox.Show("Glückwunsch, du hast das Spiel beendet!");
                }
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
                    btn.BackgroundImage = Properties.Resources.questionmark;
                }

                btn.BackgroundImageLayout = ImageLayout.Stretch;
            }

            // --- Einzelspieler Standard ---
            lblMoves.Text = "Züge: " + logic.Moves;

            // --- Multiplayer Bereich ---
            if (logic.IsMultiplayer)
            {
                lblPlayerTurn.Text = "Am Zug: Spieler " + logic.CurrentPlayer;
                lblP1.Text = "Punkte P1: " + logic.Player1Points;
                lblP2.Text = "Punkte P2: " + logic.Player2Points;

                lblPlayerTurn.Visible = true;
                lblP1.Visible = true;
                lblP2.Visible = true;
            }
            else
            {
                lblPlayerTurn.Visible = false;
                lblP1.Visible = false;
                lblP2.Visible = false;
            }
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

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            elapsedSeconds++;

            int minutes = elapsedSeconds / 60;
            int seconds = elapsedSeconds % 60;

            lblTimer.Text = $"Zeit: {minutes:00}:{seconds:00}";
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormMainMenu(isMultiplayer, player1, player2).Show();
            this.Close();
        }

        private void lblUser_Click(object sender, EventArgs e)
        {

        }
    }
}