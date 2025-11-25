using Memory_Game.Logic;
using System;
using System.Windows.Forms;
namespace Memory_Game.Forms
{
    public partial class FormMainMenu : Form
    {
        public FormMainMenu()
        {
            InitializeComponent();
        }
        private void BtnStartEasy_Click(object sender, EventArgs e)
        {
            var settings = new GameSettings("Einfach", "Früchte");
            GameInitializer.StartNewGame(settings, this);
        }

        private void BtnStartMedium_Click(object sender, EventArgs e)
        {
            var settings = new GameSettings("Mittel", "Früchte");
            GameInitializer.StartNewGame(settings, this);
        }

        private void BtnStartHard_Click(object sender, EventArgs e)
        {
            var settings = new GameSettings("Schwer", "Früchte");
            GameInitializer.StartNewGame(settings, this);
        }
    }
}
