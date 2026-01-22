using Memory_game.Logic;
using Memory_Game.Logic;
using System;
using System.Windows.Forms;

namespace Memory_Game.Forms
{
    public partial class FormMainMenu : Form
    {
        // Default theme for the game
        private string selectedTheme = "Früchte";

        // Game mode and player names
        private bool isMultiplayer;
        private string player1;
        private string player2;

        // Constructor receives game mode and player names from the login form
        public FormMainMenu(bool isMultiplayer, string player1, string player2)
        {
            InitializeComponent();

            this.isMultiplayer = isMultiplayer;
            this.player1 = player1;
            this.player2 = player2;
        }

        // Starts the game on easy difficulty
        private void BtnStartEasy_Click(object sender, EventArgs e)
        {
            var game = new GameForm(
                "Einfach",       // difficulty level
                isMultiplayer,   // singleplayer or multiplayer
                player1,         // player 1
                player2          // player 2 (null in singleplayer)
            );

            game.Show();
            this.Hide();
        }

        // Starts the game on medium difficulty
        private void BtnStartMedium_Click(object sender, EventArgs e)
        {
            var game = new GameForm(
                "Mittel",
                isMultiplayer,
                player1,
                player2
            );

            game.Show();
            this.Hide();
        }

        // Starts the game on hard difficulty
        private void BtnStartHard_Click(object sender, EventArgs e)
        {
            var game = new GameForm(
                "Schwer",
                isMultiplayer,
                player1,
                player2
            );

            game.Show();
            this.Hide();
        }

        private void panelEasy_Paint(object sender, PaintEventArgs e)
        {
        }

        private void FormMainMenu_Load(object sender, EventArgs e)
        {
        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SoundManager.PlayButtonClick();
            new SettingsForm().ShowDialog();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            HighscoreForm highscoreForm = new HighscoreForm();
            highscoreForm.Show();
        }
    }
}
