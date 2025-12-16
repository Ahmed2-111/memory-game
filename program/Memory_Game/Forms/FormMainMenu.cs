using Memory_game.Logic;
using System;
using System.Windows.Forms;

namespace Memory_Game.Forms
{
    public partial class FormMainMenu : Form
    {
        // Standard-Theme für das Spiel
        private string selectedTheme = "Früchte";

        // Spielmodus und Spielernamen
        private bool isMultiplayer;
        private string player1;
        private string player2;

        // Konstruktor erhält Spielmodus und Spielernamen vom Login-Form
        public FormMainMenu(bool isMultiplayer, string player1, string player2)
        {
            InitializeComponent();

            this.isMultiplayer = isMultiplayer;
            this.player1 = player1;
            this.player2 = player2;
        }

        // Startet das Spiel im einfachen Schwierigkeitsgrad
        private void BtnStartEasy_Click(object sender, EventArgs e)
        {
            var game = new GameForm(
                "Einfach",       // Schwierigkeitsgrad
                isMultiplayer,   // Einzel- oder Mehrspieler
                player1,         // Spieler 1
                player2          // Spieler 2 (null bei Einzelspieler)
            );

            game.Show();
            this.Hide();
        }

        // Startet das Spiel im mittleren Schwierigkeitsgrad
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

        // Startet das Spiel im schweren Schwierigkeitsgrad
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
    }
}
