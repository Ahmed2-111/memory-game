// Access to database logic (saving highscores)
using Memory_Game.Data;

// Access to game logic (board, cards, players)
using Memory_Game.Logic;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Memory_Game.Forms
{
    // GameForm is the main game window
    public partial class GameForm : Form
    {
        // Indicates whether multiplayer mode is active
        private readonly bool isMultiplayer;

        // Player names
        private readonly string player1;
        private readonly string player2;

        // Current difficulty mode
        private readonly string mode;

        // Timer for game time
        private Timer gameTimer;

        // Timer for flipping cards back
        private Timer flipBackTimer;

        // Elapsed game time in seconds
        private int elapsedSeconds = 0;

        // Dictionary containing image sets per mode
        private Dictionary<string, List<Image>> imageSets = new();

        // Central game logic
        private GameLogic logic;



        //        CONSTRUCTOR
        public GameForm(string mode, bool isMultiplayer, string player1 = null, string player2 = null)
        {
            InitializeComponent();

            // Store constructor parameters
            this.mode = mode;
            this.isMultiplayer = isMultiplayer;
            this.player1 = player1 ?? "Spieler 1";
            this.player2 = player2 ?? "Spieler 2";

            // Load images
            LoadResources();

            // Initialize timers
            InitTimers();

            // Initialize game logic
            logic = new GameLogic(mode, imageSets, isMultiplayer);

            // Initialize UI
            InitializeTopBar();
            BuildUIBoard();
            UpdateUI();
        }



        //        TIMERS
        private void InitTimers()
        {
            // Timer for tracking game time
            gameTimer = new Timer();
            gameTimer.Interval = 1000;            // 1 second
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            // Timer for flipping cards back
            flipBackTimer = new Timer();
            flipBackTimer.Interval = 900;         // short delay
            flipBackTimer.Tick += FlipBackTimer_Tick;
        }



        //        RESOURCES
        private void LoadResources()
        {
            // Assign images to each difficulty level
            imageSets = new Dictionary<string, List<Image>>
            {
                {
                    "Einfach",
                    new List<Image>
                    {
                        Properties.Resources.apple,
                        Properties.Resources.banana,
                        Properties.Resources.kiwi,
                        Properties.Resources.orange,
                        Properties.Resources.pear,
                        Properties.Resources.watermelon
                    }
                },
                {
                    "Mittel",
                    new List<Image>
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
                {
                    "Schwer",
                    new List<Image>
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



        //        UI TOP BAR
        private void InitializeTopBar()
        {
            // Display game mode
            lblMode.Text = $"Modus: {mode}";

            // Display player names
            lblUser.Text = isMultiplayer
                ? $"{player1} VS {player2}"
                : $"Spieler: {player1}";

            // Initial values
            lblTimer.Text = "Zeit: 00:00";
            lblMoves.Text = "Züge: 0";
        }



        //        GAME BOARD
        private void BuildUIBoard()
        {
            // Remove existing cards
            flpCards.Controls.Clear();

            // Create a button for each card
            for (int i = 0; i < logic.Board.Cards.Count; i++)
            {
                Button btn = new Button
                {
                    Width = 95,
                    Height = 95,
                    Margin = new Padding(6),
                    BackgroundImageLayout = ImageLayout.Stretch,
                    BackColor = Color.FromArgb(60, 60, 60),
                    FlatStyle = FlatStyle.Flat,
                    Tag = i // Card index
                };

                // Click event
                btn.Click += Card_Click;

                // Add button to layout
                flpCards.Controls.Add(btn);
            }
        }



        private void Card_Click(object sender, EventArgs e)
        {
            // Check if sender is a button
            if (sender is not Button btn)
                return;

            int index = (int)btn.Tag;

            // No input during animation
            if (logic.IsBusy)
                return;

            // Try to flip card
            if (!logic.TryFlipCard(index, out bool isMatch, out bool isComplete))
                return;

            UpdateUI();

            // No match → flip cards back
            if (!isMatch && logic.TwoCardsOpened)
            {
                flipBackTimer.Start();
                return;
            }

            // Game finished?
            if (isComplete)
                EndGame();
        }



        //        FLIP CARDS BACK
        private void FlipBackTimer_Tick(object sender, EventArgs e)
        {
            // Stop timer
            flipBackTimer.Stop();

            // Reset cards
            logic.ResetFailedPair();

            // Switch player in multiplayer
            if (isMultiplayer)
                logic.SwitchPlayer();

            UpdateUI();
        }



        //        UPDATE UI
        private void UpdateUI()
        {
            // Update all cards
            for (int i = 0; i < logic.Board.Cards.Count; i++)
            {
                var card = logic.Board.Cards[i];
                var btn = (Button)flpCards.Controls[i];

                // Show image or question mark
                btn.BackgroundImage =
                    (card.IsMatched || card.IsRevealed)
                        ? card.Image
                        : Properties.Resources.questionmark;
            }

            // Update move counter
            lblMoves.Text = $"Züge: {logic.Moves}";
        }



        //        TIME TRACKING
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            elapsedSeconds++;

            lblTimer.Text =
                $"Zeit: {elapsedSeconds / 60:00}:{elapsedSeconds % 60:00}";
        }



        //        GAME OVER
        private void EndGame()
        {
            // Stop timer
            gameTimer.Stop();

            // Disable all cards
            foreach (Control c in flpCards.Controls)
                c.Enabled = false;

            // Singleplayer
            if (!isMultiplayer)
            {
                // Save highscore
                HighscoreManager.SaveHighscore(
                    player1,
                    elapsedSeconds,
                    logic.Moves,
                    mode
                );

                MessageBox.Show(
                    $"Game Over!\n\n" +
                    $"Name: {player1}\n" +
                    $"Time: {elapsedSeconds} seconds\n" +
                    $"Moves: {logic.Moves}\n" +
                    $"Mode: {mode}"
                );
            }

            // Multiplayer
            else
            {
                int p1 = logic.Player1Points;
                int p2 = logic.Player2Points;

                string winner =
                    p1 > p2 ? player1 :
                    p2 > p1 ? player2 :
                    "Draw";

                // Save both players
                HighscoreManager.SaveHighscore(player1, elapsedSeconds, p1, mode + " (Multi)");
                HighscoreManager.SaveHighscore(player2, elapsedSeconds, p2, mode + " (Multi)");

                MessageBox.Show(
                    $"Game Over!\n\n" +
                    $"Winner: {winner}\n\n" +
                    $"{player1}: {p1}\n" +
                    $"{player2}: {p2}"
                );
            }

            // Show highscore screen
            this.Hide();
            new HighscoreForm().Show();
        }



        //        BACK
        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormMainMenu(isMultiplayer, player1, player2).Show();
            this.Close();
        }
    }
}
