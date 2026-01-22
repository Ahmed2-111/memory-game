using Memory_Game.Data;
using Memory_Game.Logic;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Memory_Game.Forms
{
    public partial class GameForm : Form
    {
        // Indicates whether multiplayer mode is active
        private readonly bool isMultiplayer;

        // Player names
        private readonly string player1;
        private readonly string player2;

        // Current difficulty mode (Easy/Medium/Hard)
        private readonly string mode;

        // Timer for tracking total game time
        private Timer gameTimer = null!;

        // Timer used to flip two non-matching cards back
        private Timer flipBackTimer = null!;

        // Pause state
        private bool isPaused = false;

        // Elapsed game time in seconds
        private int elapsedSeconds = 0;

        // Image pools per difficulty mode
        private Dictionary<string, List<Image>> imageSets = new();

        // Central game logic instance
        private GameLogic logic = null!;

        // ---------------- CONSTRUCTOR ----------------
        public GameForm(string mode, bool isMultiplayer, string player1 = null, string player2 = null)
        {
            InitializeComponent();

            // Store constructor parameters
            this.mode = mode;
            this.isMultiplayer = isMultiplayer;
            this.player1 = player1 ?? "Spieler 1";
            this.player2 = player2 ?? "Spieler 2";

            // Load images according to the selected category
            LoadResources();

            // Initialize and start timers
            InitTimers();

            // Initialize game logic
            logic = new GameLogic(mode, imageSets, isMultiplayer);

            // Initialize UI
            InitializeTopBar();
            BuildUIBoard();
            UpdateUI();
        }

        // ---------------- TIMERS ----------------
        private void InitTimers()
        {
            // Timer for game time (ticks every second)
            gameTimer = new Timer { Interval = 1000 };
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            // Timer used for flipping cards back after a short delay
            flipBackTimer = new Timer { Interval = 900 };
            flipBackTimer.Tick += FlipBackTimer_Tick;
        }

        // ---------------- RESOURCES (CATEGORIES) ----------------
        private void LoadResources()
        {
            imageSets.Clear();

            // Read selected category from settings
            string category = SettingsManager.ImageCategory;
            List<Image> allImages = new();

            // -------- Images per category --------
            switch (category)
            {
                case "Früchte":
                    allImages.AddRange(new[]
                    {
                        Properties.Resources.apple,
                        Properties.Resources.banana,
                        Properties.Resources.kiwi,
                        Properties.Resources.orange,
                        Properties.Resources.pear,
                        Properties.Resources.watermelon,
                        Properties.Resources.strawberry,
                        Properties.Resources.pineapple,
                        Properties.Resources.cherry,
                        Properties.Resources.grape,
                        Properties.Resources.lemon,
                        Properties.Resources.peach
                    });
                    break;

                case "Gemüse":
                    allImages.AddRange(new[]
                    {
                        Properties.Resources.carrot,
                        Properties.Resources.tomato,
                        Properties.Resources.broccoli,
                        Properties.Resources.cucumber,
                        Properties.Resources.onion,
                        Properties.Resources.potato,
                        Properties.Resources.pepper,
                        Properties.Resources.corn,
                        Properties.Resources.eggplant,
                        Properties.Resources.lettuce,
                        Properties.Resources.garlic,
                        Properties.Resources.pumpkin
                    });
                    break;

                case "Fahrzeuge":
                    allImages.AddRange(new[]
                    {
                        Properties.Resources.car,
                        Properties.Resources.bus,
                        Properties.Resources.bicycle,
                        Properties.Resources.ship,
                        Properties.Resources.house,
                        Properties.Resources.camera,
                        Properties.Resources.truck,
                        Properties.Resources.train,
                        Properties.Resources.motorcycle,
                        Properties.Resources.airplane,
                        Properties.Resources.helicopter,
                        Properties.Resources.tractor
                    });
                    break;

                case "Tiere":
                default:
                    allImages.AddRange(new[]
                    {
                        Properties.Resources.cat,
                        Properties.Resources.dog,
                        Properties.Resources.lion,
                        Properties.Resources.monkey,
                        Properties.Resources.panda,
                        Properties.Resources.elephant,
                        Properties.Resources.tiger,
                        Properties.Resources.horse,
                        Properties.Resources.cow,
                        Properties.Resources.sheep,
                        Properties.Resources.rabbit,
                        Properties.Resources.bear
                    });
                    break;
            }

            // Safety check: each category must provide at least 12 images (for hard mode)
            if (allImages.Count < 12)
            {
                MessageBox.Show(
                    $"The category '{category}' needs at least 12 images.\n" +
                    $"Available: {allImages.Count}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                // Fallback to "Tiere" (Animals)
                SettingsManager.ImageCategory = "Tiere";
                LoadResources();
                return;
            }

            // -------- Assign images per difficulty mode --------
            imageSets["Einfach"] = allImages.Take(6).ToList();   // 6 pairs
            imageSets["Mittel"] = allImages.Take(8).ToList();   // 8 pairs
            imageSets["Schwer"] = allImages.Take(12).ToList();  // 12 pairs
        }

        // ---------------- UI ----------------
        private void InitializeTopBar()
        {
            // Show mode
            lblMode.Text = $"Modus: {mode}";

            // Show players
            lblUser.Text = isMultiplayer
                ? $"{player1} VS {player2}"
                : $"Spieler: {player1}";

            // Initial values
            lblTimer.Text = "Zeit: 00:00";
            lblMoves.Text = "Züge: 0";

            // Show/hide timer depending on settings
            lblTimer.Visible = SettingsManager.ShowTimer;

            // Apply theme colors
            ApplyTheme();
        }

        private void BuildUIBoard()
        {
            // Remove existing card buttons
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

                // Click event to flip cards
                btn.Click += Card_Click;

                // Add to the panel
                flpCards.Controls.Add(btn);
            }
        }

        // ---------------- GAME LOGIC ----------------
        private void Card_Click(object? sender, EventArgs e)
        {
            // Ignore clicks while paused or if sender isn't a button
            if (isPaused || sender is not Button btn)
                return;

            int index = (int)btn.Tag;

            // Ignore input while the game logic is busy (e.g., while 2 cards are open)
            if (logic.IsBusy)
                return;

            // Try to flip the selected card
            if (!logic.TryFlipCard(index, out bool isMatch, out bool isComplete))
                return;

            // Play flip sound and refresh UI
            SoundManager.PlayCardFlip();
            UpdateUI();

            // If no match and two cards are open, start flip-back timer
            if (!isMatch && logic.TwoCardsOpened)
            {
                SoundManager.PlayMatchFail();
                flipBackTimer.Start();
                return;
            }

            // If it's a match, play success sound
            if (isMatch)
                SoundManager.PlayMatchSuccess();

            // If the game is complete, end the game
            if (isComplete)
                EndGame();
        }

        private void FlipBackTimer_Tick(object? sender, EventArgs e)
        {
            // Stop flip-back timer
            flipBackTimer.Stop();

            // Hide the failed pair again
            logic.ResetFailedPair();

            // Switch player in multiplayer mode
            if (isMultiplayer)
                logic.SwitchPlayer();

            UpdateUI();
        }

        private void UpdateUI()
        {
            // Update all card buttons (show image or question mark)
            for (int i = 0; i < logic.Board.Cards.Count; i++)
            {
                var card = logic.Board.Cards[i];
                var btn = (Button)flpCards.Controls[i];

                btn.BackgroundImage =
                    (card.IsMatched || card.IsRevealed)
                        ? card.Image
                        : Properties.Resources.questionmark;
            }

            // Update move counter
            lblMoves.Text = $"Züge: {logic.Moves}";
        }

        // ---------------- TIME ----------------
        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            // Do not count time while paused
            if (isPaused)
                return;

            elapsedSeconds++;
            lblTimer.Text = $"Zeit: {elapsedSeconds / 60:00}:{elapsedSeconds % 60:00}";
        }

        // ---------------- PAUSE / RESUME ----------------
        private void TogglePause()
        {
            if (!isPaused)
            {
                // Pause: stop timers and show a message
                gameTimer.Stop();
                flipBackTimer.Stop();
                isPaused = true;

                SoundManager.PlayPause();
                MessageBox.Show("Game paused");
            }
            else
            {
                // Resume: restart game timer
                gameTimer.Start();
                isPaused = false;

                SoundManager.PlayResume();
            }
        }

        // Connect this event to the Pause button in the Designer
        private void btnPause_Click(object sender, EventArgs e)
        {
            TogglePause();
        }

        // ---------------- GAME OVER ----------------
        private void EndGame()
        {
            // Stop game timer and play game end sound
            gameTimer.Stop();
            SoundManager.PlayGameEnd();

            // Disable all cards
            foreach (Control c in flpCards.Controls)
                c.Enabled = false;

            // SINGLEPLAYER
            if (!isMultiplayer)
            {
                // Save highscore (time + moves)
                HighscoreManager.SaveHighscore(player1, elapsedSeconds, logic.Moves, mode);

                // Show result screen instead of opening HighscoreForm automatically
                var result = new GameResultForm(
                    title: "Congratulations!",
                    subtitle: "You found all pairs!",
                    winnerText: null,
                    timeSeconds: elapsedSeconds,
                    movesOrPoints: logic.Moves,
                    movesLabel: "Moves",
                    backToMenuAction: () =>
                    {
                        new FormMainMenu(false, player1, null).Show();
                        this.Close();
                    }
                );

                result.Show();
                this.Hide();
                return;
            }

            // MULTIPLAYER
            int p1 = logic.Player1Points;
            int p2 = logic.Player2Points;

            string winner =
                p1 > p2 ? player1 :
                p2 > p1 ? player2 :
                "Draw";

            // Save both players (store points in the "Moves" field for multiplayer)
            HighscoreManager.SaveHighscore(player1, elapsedSeconds, p1, mode + " (Multi)");
            HighscoreManager.SaveHighscore(player2, elapsedSeconds, p2, mode + " (Multi)");

            var resultMulti = new GameResultForm(
                title: "Game Over!",
                subtitle: "All pairs were found!",
                winnerText: $"Winner: {winner}",
                timeSeconds: elapsedSeconds,
                movesOrPoints: Math.Max(p1, p2),
                movesLabel: "Points",
                backToMenuAction: () =>
                {
                    new FormMainMenu(true, player1, player2).Show();
                    this.Close();
                }
            );

            resultMulti.Show();
            this.Hide();
        }

        // ---------------- THEME ----------------
        private void ApplyTheme()
        {
            // Apply colors based on the selected theme in settings
            if (SettingsManager.Theme == "Light")
            {
                BackColor = Color.White;

                lblMode.ForeColor = Color.Black;
                lblUser.ForeColor = Color.Black;
                lblTimer.ForeColor = Color.Black;
                lblMoves.ForeColor = Color.Black;
            }
            else
            {
                BackColor = Color.FromArgb(30, 30, 30);

                lblMode.ForeColor = Color.White;
                lblUser.ForeColor = Color.White;
                lblTimer.ForeColor = Color.White;
                lblMoves.ForeColor = Color.White;
            }
        }
        private void btnBack_Click(object sender, EventArgs e)
        {
            SoundManager.PlayButtonClick();
            new FormMainMenu(isMultiplayer, player1, player2).Show();
            Close();
        }

    }
}
