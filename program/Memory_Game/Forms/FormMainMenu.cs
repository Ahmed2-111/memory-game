using Memory_game.Logic;
using MemoryGame;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Memory_game.Forms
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
