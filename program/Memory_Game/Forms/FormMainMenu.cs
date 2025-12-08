
using Memory_game.Logic;
using System;
using System.Windows.Forms;
namespace Memory_Game.Forms
{
    public partial class FormMainMenu : Form
    {
        private string selectedTheme = "Früchte";

        private bool isMultiplayer;
        private string player1;
        private string player2;

        public FormMainMenu(bool isMultiplayer, string player1, string player2)
        {
            InitializeComponent();

            this.isMultiplayer = isMultiplayer;
            this.player1 = player1;
            this.player2 = player2;

        }


        private void BtnStartEasy_Click(object sender, EventArgs e)
        {

            var game = new GameForm("Einfach", isMultiplayer, player1, player2);
            game.Show();
            this.Hide();
        }

        private void BtnStartMedium_Click(object sender, EventArgs e)
        {

            var game = new GameForm("Mittel", isMultiplayer, player1, player2);
            game.Show();
            this.Hide();
        }

        private void BtnStartHard_Click(object sender, EventArgs e)
        {
            var game = new GameForm("schwer", isMultiplayer, player1, player2);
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
