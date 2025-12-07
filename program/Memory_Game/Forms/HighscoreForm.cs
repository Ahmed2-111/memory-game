using System;
using System.Drawing;
using System.Windows.Forms;

namespace Memory_Game.Forms
{
    public partial class HighscoreForm : Form
    {
        public HighscoreForm()
        {
            InitializeComponent();

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormMainMenu(false, "Spieler 1", null).Show();
            this.Close();
        }
    }
}
