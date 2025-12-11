using Memory_Game.Logic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Memory_Game.Forms
{
    public partial class GameForm : Form
    {
        private readonly bool isMultiplayer;
        private readonly string player1;
        private readonly string player2;

        private readonly string mode;

        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Timer flipBackTimer;

        private int elapsedSeconds;

        private Dictionary<string, List<Image>> imageSets;
        private GameLogic logic;

        public GameForm(string mode, bool isMultiplayer, string player1 = null, string player2 = null)
        {
            InitializeComponent();

            this.mode = mode;
            this.isMultiplayer = isMultiplayer;
            this.player1 = player1;
            this.player2 = player2;

            InitTimers();
            LoadResources();
            CreateImageSetDictionary();

            logic = new GameLogic(mode, imageSets, isMultiplayer);

            InitializeTopBar();
            BuildUIBoard();

            UpdateUI();
        }

        private void InitTimers()
        {
            gameTimer = new System.Windows.Forms.Timer();
            flipBackTimer = new System.Windows.Forms.Timer();

            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            gameTimer = new System.Windows.Forms.Timer();
            flipBackTimer = new System.Windows.Forms.Timer();

            flipBackTimer.Interval = 900;
            flipBackTimer.Tick += FlipBackTimer_Tick;
        }

        private void LoadResources()
        {
            imageSets = new Dictionary<string, List<Image>>
            {
                { "Einfach", new List<Image>
                    {
                        Properties.Resources.apple,
                        Properties.Resources.banana,
                        Properties.Resources.kiwi,
                        Properties.Resources.orange,
                        Properties.Resources.pear,
                        Properties.Resources.watermelon
                    }
                },

                { "Mittel", new List<Image>
                    {
                        Properties.Resources.cat,
                        Properties.Resources.dog,
                        Properties.Resources.lion,
                        Properties.Resources.monkey,
                        Properties.Resources.panda,
                        Properties.Resources.elephant,
                        Properties.Resources.bird,
                        Properties.Resources.fish
                    }
                },

                { "Schwer", new List<Image>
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
                    }
                }
            };
        }

        private void CreateImageSetDictionary()
        {
            // Done above in LoadResources — no need to duplicate
        }

        private void InitializeTopBar()
        {
            lblMode.Text = "Modus: " + mode;

            if (isMultiplayer)
                lblUser.Text = $"{player1} VS {player2}";
            else
                lblUser.Text = $"Spieler: {player1}";

            lblTimer.Text = "Zeit: 00:00";
            lblMoves.Text = "Züge: 0";
        }

        private void BuildUIBoard()
        {
            flpCards.Controls.Clear();

            for (int i = 0; i < logic.Board.Cards.Count; i++)
            {
                Button btn = CreateCardButton();
                btn.Tag = i;
                btn.Click += Card_Click;
                flpCards.Controls.Add(btn);
            }
        }

        private Button CreateCardButton()
        {
            return new Button
            {
                Width = 95,
                Height = 95,
                Margin = new Padding(6),
                BackgroundImageLayout = ImageLayout.Stretch,
                BackColor = Color.FromArgb(60, 60, 60),
                FlatStyle = FlatStyle.Flat,
            };
        }

        // -----------------------------
        //        EVENT: CARD CLICK
        // -----------------------------
        private void Card_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int index = (int)btn.Tag;

            bool isMatch, isComplete;

            if (!logic.TryFlipCard(index, out isMatch, out isComplete))
                return;

            UpdateUI();

            if (!isMatch && logic.TwoCardsOpened)
            {
                flipBackTimer.Start();
            }
            else if (isMatch && isMultiplayer)
            {
                // do nothing — same player continues
            }
            else if (!isMatch && isMultiplayer)
            {
                logic.SwitchPlayer();
            }

            if (isComplete)
                EndGame();
        }

        // Flip-back logic after delay
        private void FlipBackTimer_Tick(object sender, EventArgs e)
        {
            flipBackTimer.Stop();
            logic.ResetFailedPair();
            UpdateUI();
        }

        // -----------------------------
        //        UPDATE UI
        // -----------------------------
        private void UpdateUI()
        {
            for (int i = 0; i < logic.Board.Cards.Count; i++)
            {
                var card = logic.Board.Cards[i];
                Button btn = (Button)flpCards.Controls[i];

                if (card.IsMatched || card.IsRevealed)
                    btn.BackgroundImage = card.Image;
                else
                    btn.BackgroundImage = Properties.Resources.questionmark;
            }

            lblMoves.Text = "Züge: " + logic.Moves;

            if (isMultiplayer)
            {
                lblPlayerTurn.Text = $"Am Zug: Spieler {logic.CurrentPlayer}";
                lblP1.Text = $"{player1}: {logic.Player1Points}";
                lblP2.Text = $"{player2}: {logic.Player2Points}";
            }
        }

        // -----------------------------
        //         TIMER UI
        // -----------------------------
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (logic.Board.Cards.TrueForAll(c => c.IsMatched))
                return;  

            elapsedSeconds++;

            int minutes = elapsedSeconds / 60;
            int seconds = elapsedSeconds % 60;

            lblTimer.Text = $"Zeit: {minutes:00}:{seconds:00}";
        }


        // -----------------------------
        //         END GAME
        // -----------------------------
        private void EndGame()
        {
           
            gameTimer.Stop();
            gameTimer.Enabled = false;

            logic.SetElapsedTime(elapsedSeconds);

            
            foreach (Control c in flpCards.Controls)
                c.Enabled = false;

            if (isMultiplayer)
            {
                string winner;
                if (logic.Player1Points > logic.Player2Points)
                    winner = $"{player1} gewinnt!";
                else if (logic.Player2Points > logic.Player1Points)
                    winner = $"{player2} gewinnt!";
                else
                    winner = "Unentschieden!";

                MessageBox.Show(
                    $"Spiel beendet!\n\n{winner}\n\n" +
                    $"{player1}: {logic.Player1Points}\n" +
                    $"{player2}: {logic.Player2Points}"
                );
            }
            else
            {
                var entry = new HighscoreEntry
                {
                    Player = player1,
                    TimeSeconds = elapsedSeconds,
                    Moves = logic.Moves,
                    Mode = mode
                };

                HighscoreManager.SaveHighscore(entry);

                MessageBox.Show(
                    $"Spiel beendet!\n" +
                    $"Highscore gespeichert!\n\n" +
                    $"Name: {entry.Player}\n" +
                    $"Zeit: {entry.TimeSeconds} Sekunden\n" +
                    $"Züge: {entry.Moves}\n" +
                    $"Modus: {entry.Mode}"
                );
                this.Hide();
                new HighscoreForm().Show();
            }
        }


        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormMainMenu(isMultiplayer, player1, player2).Show();
            this.Close();
        }
    }
}
