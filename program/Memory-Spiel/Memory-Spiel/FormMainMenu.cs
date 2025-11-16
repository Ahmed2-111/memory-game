using System;
using System.Windows.Forms;

namespace Memory_Spiel
{
    public partial class FormMainMenu : Form
    {
        public FormMainMenu()
        {
            InitializeComponent();
            cmbDifficulty.SelectedIndex = 1;  
            cmbTheme.SelectedIndex = 0;
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            
            string difficulty = cmbDifficulty.SelectedItem?.ToString() ?? "Mittel";
            string theme = cmbTheme.SelectedItem?.ToString() ?? "Früchte";

           
            var settings = new GameSettings(difficulty, theme);
            GameInitializer.StartNewGame(settings, this);
        }
    }
}
