using Memory_Game.Data;
using Memory_Game.Logic;

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Memory_Game.Forms
{
    public partial class GameForm : Form
    {
        private readonly bool isMultiplayer;
        private readonly string player1;
        private readonly string player2;
        private readonly string mode;

        private Timer gameTimer = null!;
        private Timer flipBackTimer = null!;

        private bool isPaused = false;
        private int elapsedSeconds = 0;

        private Dictionary<string, List<Image>> imageSets = new();
        private GameLogic logic = null!;

        // ---------------- KONSTRUKTOR ----------------
        public GameForm(string mode, bool isMultiplayer, string player1 = null, string player2 = null)
        {
            InitializeComponent();

            this.mode = mode;
            this.isMultiplayer = isMultiplayer;
            this.player1 = player1 ?? "Spieler 1";
            this.player2 = player2 ?? "Spieler 2";

            LoadResources();
            InitTimers();

            logic = new GameLogic(mode, imageSets, isMultiplayer);

            InitializeTopBar();
            BuildUIBoard();
            UpdateUI();
        }

        // ---------------- TIMER ----------------
        private void InitTimers()
        {
            gameTimer = new Timer { Interval = 1000 };
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            flipBackTimer = new Timer { Interval = 900 };
            flipBackTimer.Tick += FlipBackTimer_Tick;
        }

        // ---------------- RESSOURCEN (CATEGORIES) ----------------
        private void LoadResources()
        {
            imageSets.Clear();

            string category = SettingsManager.ImageCategory;
            List<Image> allImages = new();

            // -------- Bilder je Kategorie --------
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

            // 🔒 Sicherheitsprüfung (einmalig)
            if (allImages.Count < 12)
            {
                MessageBox.Show(
                    $"Die Kategorie '{category}' benötigt mindestens 12 Bilder.\n" +
                    $"Vorhanden: {allImages.Count}",
                    "Fehler",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                // Fallback: Tiere
                SettingsManager.ImageCategory = "Tiere";
                LoadResources();
                return;
            }

            // -------- Zuweisung je Modus --------
            imageSets["Einfach"] = allImages.Take(6).ToList();   // 6 Paare
            imageSets["Mittel"] = allImages.Take(8).ToList();   // 8 Paare
            imageSets["Schwer"] = allImages.Take(12).ToList();  // 12 Paare
        }


        // ---------------- UI ----------------
        private void InitializeTopBar()
        {
            lblMode.Text = $"Modus: {mode}";
            lblUser.Text = isMultiplayer
                ? $"{player1} VS {player2}"
                : $"Spieler: {player1}";

            lblTimer.Text = "Zeit: 00:00";
            lblMoves.Text = "Züge: 0";

            lblTimer.Visible = SettingsManager.ShowTimer;
            ApplyTheme();
        }

        private void BuildUIBoard()
        {
            flpCards.Controls.Clear();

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
                    Tag = i
                };

                btn.Click += Card_Click;
                flpCards.Controls.Add(btn);
            }
        }

        // ---------------- SPIELLOGIK ----------------
        private void Card_Click(object? sender, EventArgs e)
        {
            if (isPaused || sender is not Button btn)
                return;

            int index = (int)btn.Tag;
            if (logic.IsBusy) return;

            if (!logic.TryFlipCard(index, out bool isMatch, out bool isComplete))
                return;

            SoundManager.PlayCardFlip();
            UpdateUI();

            if (!isMatch && logic.TwoCardsOpened)
            {
                SoundManager.PlayMatchFail();
                flipBackTimer.Start();
                return;
            }

            if (isMatch)
                SoundManager.PlayMatchSuccess();

            if (isComplete)
                EndGame();
        }

        private void FlipBackTimer_Tick(object? sender, EventArgs e)
        {
            flipBackTimer.Stop();
            logic.ResetFailedPair();

            if (isMultiplayer)
                logic.SwitchPlayer();

            UpdateUI();
        }

        private void UpdateUI()
        {
            for (int i = 0; i < logic.Board.Cards.Count; i++)
            {
                var card = logic.Board.Cards[i];
                var btn = (Button)flpCards.Controls[i];

                btn.BackgroundImage =
                    (card.IsMatched || card.IsRevealed)
                        ? card.Image
                        : Properties.Resources.questionmark;
            }

            lblMoves.Text = $"Züge: {logic.Moves}";
        }

        // ---------------- ZEIT ----------------
        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            if (isPaused) return;

            elapsedSeconds++;
            lblTimer.Text = $"Zeit: {elapsedSeconds / 60:00}:{elapsedSeconds % 60:00}";
        }

        // ---------------- PAUSE / RESUME ----------------
        private void TogglePause()
        {
            if (!isPaused)
            {
                gameTimer.Stop();
                flipBackTimer.Stop();
                isPaused = true;
                SoundManager.PlayPause();
                MessageBox.Show("Spiel pausiert");
            }
            else
            {
                gameTimer.Start();
                isPaused = false;
                SoundManager.PlayResume();
            }
        }

        // اربط هذا الحدث بزر Pause من Designer
        private void btnPause_Click(object sender, EventArgs e)
        {
            TogglePause();
        }

        // ---------------- SPIEL ENDE ----------------
        private void EndGame()
        {
            gameTimer.Stop();
            SoundManager.PlayGameEnd();

            foreach (Control c in flpCards.Controls)
                c.Enabled = false;

            HighscoreManager.SaveHighscore(player1, elapsedSeconds, logic.Moves, mode);

            MessageBox.Show("Spiel beendet!");
            Hide();
            new HighscoreForm().Show();
        }

        // ---------------- THEME ----------------
        private void ApplyTheme()
        {
            if (SettingsManager.Theme == "Light")
            {
                BackColor = Color.White;
                lblMode.ForeColor = Color.Black;
                lblUser.ForeColor = Color.Black;
            }
            else
            {
                BackColor = Color.FromArgb(30, 30, 30);
                lblMode.ForeColor = Color.White;
                lblUser.ForeColor = Color.White;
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
