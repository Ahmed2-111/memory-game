using Memory_Game.Data;

using System;
using System.Linq;
using System.Windows.Forms;

namespace Memory_Game.Forms
{
    public partial class HighscoreForm : Form
    {
        public HighscoreForm()
        {
            InitializeComponent();

            // Load highscores immediately when the window opens
            LoadHighscores();
        }

        private void LoadHighscores()
        {
            // Ensure the list is empty
            lvHighscores.Items.Clear();

            // Retrieve highscores from the database
            var list = HighscoreManager.LoadHighscores();

            // If no data is available
            if (list == null || list.Count == 0)
            {
                MessageBox.Show(
                    "No highscores found!",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            // Sorting
            var sortedList = list
                .OrderBy(h => h.TimeSeconds)   // First by time (fastest first)
                .ThenBy(h => h.Moves)          // If same time, by number of moves
                .ToList();

            // Fill the ListView
            foreach (var entry in sortedList)
            {
                // First column = player name
                ListViewItem item = new ListViewItem(entry.PlayerName);

                // Game mode (Easy / Medium / Hard / Multi)
                item.SubItems.Add(entry.GameMode);

                // Time formatted as mm:ss
                string timeFormatted =
                    TimeSpan
                    .FromSeconds(entry.TimeSeconds)
                    .ToString(@"mm\:ss");

                item.SubItems.Add(timeFormatted);

                // Number of moves / points
                item.SubItems.Add(entry.Moves.ToString());

                // Add entry to ListView
                lvHighscores.Items.Add(item);
            }
        }

        //        BACK BUTTON
        private void btnBack_Click(object sender, EventArgs e)
        {
            // Close the highscore window
            this.Close();
        }
    }
}
