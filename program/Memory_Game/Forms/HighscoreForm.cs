using Memory_Game.Logic;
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
            LoadHighscores();
        }

        private void LoadHighscores()

        {
          

            lvHighscores.Items.Clear();
            

            var list = HighscoreManager.LoadHighscores();

            if (list == null || list.Count == 0)
            {
                MessageBox.Show("Keine Highscores gefunden!", "Info");
                return;
            }

            // Sortieren nach Zeit (ascending)
            list = list.OrderBy(h => h.TimeSeconds).ToList();

            foreach (var entry in list)
            {
                string timeFormatted = $"{entry.TimeSeconds / 60:00}:{entry.TimeSeconds % 60:00}";

                ListViewItem item = new ListViewItem(entry.Player);
                item.SubItems.Add(entry.Mode);
                item.SubItems.Add(timeFormatted);
                item.SubItems.Add(entry.Moves.ToString());
                item.SubItems.Add("0");

                lvHighscores.Items.Add(item);
            }
        }



        private void btnBack_Click(object sender, EventArgs e)
        {
            new FormMainMenu(false, "Spieler 1", null).Show();
            this.Close();
        }
    }
}
