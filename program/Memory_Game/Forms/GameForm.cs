// Zugriff auf Datenbank-Logik (Highscore speichern)
using Memory_Game.Data;

// Zugriff auf Spiellogik (Board, Karten, Spieler)
using Memory_Game.Logic;


using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace Memory_Game.Forms
{
    // GameForm ist das Hauptspielfenster
    public partial class GameForm : Form
    {
        // Speichert, ob Multiplayer gespielt wird
        private readonly bool isMultiplayer;

        // Namen der Spieler
        private readonly string player1;
        private readonly string player2;

        // Aktueller Schwierigkeitsgrad
        private readonly string mode;

        // Timer für die Spielzeit
        private Timer gameTimer;

        // Timer zum Zurückdrehen der Karten
        private Timer flipBackTimer;

        // Vergangene Spielzeit in Sekunden
        private int elapsedSeconds = 0;

        // Dictionary für Bilder je nach Modus
        private Dictionary<string, List<Image>> imageSets = new();

        // Zentrale Spiellogik
        private GameLogic logic;



        //        KONSTRUKTOR
        public GameForm(string mode, bool isMultiplayer, string player1 = null, string player2 = null)
        {
           
            InitializeComponent();

            // Übergabeparameter speichern
            this.mode = mode;
            this.isMultiplayer = isMultiplayer;
            this.player1 = player1 ?? "Spieler 1";
            this.player2 = player2 ?? "Spieler 2";

            // Bilder laden
            LoadResources();

            // Timer starten
            InitTimers();

            // Spiellogik initialisieren
            logic = new GameLogic(mode, imageSets, isMultiplayer);

            // UI initialisieren
            InitializeTopBar();
            BuildUIBoard();
            UpdateUI();
        }



        //        TIMER
        private void InitTimers()
        {
            // Timer für Spielzeit
            gameTimer = new Timer();
            gameTimer.Interval = 1000;            // 1 Sekunde
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();

            // Timer zum Umdrehen der Karten
            flipBackTimer = new Timer();
            flipBackTimer.Interval = 900;          // kurze Verzögerung
            flipBackTimer.Tick += FlipBackTimer_Tick;
        }



        //        RESSOURCEN
        private void LoadResources()
        {
            // Jedem Schwierigkeitsgrad werden Bilder zugewiesen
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



        //        UI KOPFZEILE
        private void InitializeTopBar()
        {
            // Anzeige des Modus
            lblMode.Text = $"Modus: {mode}";

            // Anzeige der Spieler
            lblUser.Text = isMultiplayer
                ? $"{player1} VS {player2}"
                : $"Spieler: {player1}";

            // Startwerte
            lblTimer.Text = "Zeit: 00:00";
            lblMoves.Text = "Züge: 0";
        }



        //        SPIELFELD
        private void BuildUIBoard()
        {
            // Vorhandene Karten entfernen
            flpCards.Controls.Clear();

            // Für jede Karte ein Button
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
                    Tag = i // Index der Karte
                };

                // Klick-Event
                btn.Click += Card_Click;

                // Button hinzufügen
                flpCards.Controls.Add(btn);
            }
        }

        
        
        
        private void Card_Click(object sender, EventArgs e)
        {
            //  prüfen ob Button
            if (sender is not Button btn)
                return;

            int index = (int)btn.Tag;

            // Während Animation keine Eingaben
            if (logic.IsBusy)
                return;

            // Karte umdrehen
            if (!logic.TryFlipCard(index, out bool isMatch, out bool isComplete))
                return;

            UpdateUI();

            // Kein Treffer  Karten zurückdrehen
            if (!isMatch && logic.TwoCardsOpened)
            {
                flipBackTimer.Start();
                return;
            }

            // Spiel beendet?
            if (isComplete)
                EndGame();
        }



        //        KARTEN ZURÜCKDREHEN
        private void FlipBackTimer_Tick(object sender, EventArgs e)
        {
            // Timer stoppen
            flipBackTimer.Stop();

            // Karten zurücksetzen
            logic.ResetFailedPair();

            // Spieler wechseln im Multiplayer
            if (isMultiplayer)
                logic.SwitchPlayer();

            UpdateUI();
        }


        //        UI AKTUALISIEREN
        private void UpdateUI()
        {
            // Alle Karten aktualisieren
            for (int i = 0; i < logic.Board.Cards.Count; i++)
            {
                var card = logic.Board.Cards[i];
                var btn = (Button)flpCards.Controls[i];

                // Bild anzeigen oder Fragezeichen
                btn.BackgroundImage =
                    (card.IsMatched || card.IsRevealed)
                        ? card.Image
                        : Properties.Resources.questionmark;
            }

            // Zug-Anzeige aktualisieren
            lblMoves.Text = $"Züge: {logic.Moves}";
        }



        //        ZEITMESSUNG
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            elapsedSeconds++;

            lblTimer.Text =
                $"Zeit: {elapsedSeconds / 60:00}:{elapsedSeconds % 60:00}";
        }


       
        //        SPIEL ENDE
        private void EndGame()
        {
            // Timer stoppen
            gameTimer.Stop();

            // Karten deaktivieren
            foreach (Control c in flpCards.Controls)
                c.Enabled = false;

            // singelplayer
            if (!isMultiplayer)
            {
                // Highscore speichern
                HighscoreManager.SaveHighscore(
                    player1,
                    elapsedSeconds,
                    logic.Moves,
                    mode
                );

                MessageBox.Show(
                    $"Spiel beendet!\n\n" +
                    $"Name: {player1}\n" +
                    $"Zeit: {elapsedSeconds} Sekunden\n" +
                    $"Züge: {logic.Moves}\n" +
                    $"Modus: {mode}"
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
                    "Unentschieden";

                // Beide Spieler speichern
                HighscoreManager.SaveHighscore(player1, elapsedSeconds, p1, mode + " (Multi)");
                HighscoreManager.SaveHighscore(player2, elapsedSeconds, p2, mode + " (Multi)");

                MessageBox.Show(
                    $"Spiel beendet!\n\n" +
                    $"Gewinner: {winner}\n\n" +
                    $"{player1}: {p1}\n" +
                    $"{player2}: {p2}"
                );
            }

            // Highscore anzeigen
            this.Hide();
            new HighscoreForm().Show();
        }



        //        ZURÜCK
        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormMainMenu(isMultiplayer, player1, player2).Show();
            this.Close();
        }
    }
}
