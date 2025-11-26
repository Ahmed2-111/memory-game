
using System;
using System.Windows.Forms;
namespace Memory_Game.Forms
{
    public partial class FormMainMenu : Form
    {
        private string selectedTheme = "Früchte";
        public FormMainMenu()
        {
            InitializeComponent();

          
        }

        
        private void BtnStartEasy_Click(object sender, EventArgs e)
        {
           
            var game = new GameForm("Einfach");
            game.Show();
            this.Hide();
        }

        private void BtnStartMedium_Click(object sender, EventArgs e)
        {
            
            var game = new GameForm("Mittel");
            game.Show();
            this.Hide();
        }

        private void BtnStartHard_Click(object sender, EventArgs e)
        {
            var game = new GameForm("schwer");
            game.Show();
            this.Hide();

        }


    }
}
