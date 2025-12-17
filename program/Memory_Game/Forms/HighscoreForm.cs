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

            // Lädt die Highscores direkt beim Öffnen des Fensters
            LoadHighscores();
        }

        
       
        private void LoadHighscores()
        {
            // Sicherstellen, dass die Liste leer ist
            lvHighscores.Items.Clear();

            // Highscores aus der Datenbank abrufen
            var list = HighscoreManager.LoadHighscores();

            // Falls keine Daten vorhanden sind
            if (list == null || list.Count == 0)
            {
                MessageBox.Show(
                    "Keine Highscores gefunden!",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
                return;
            }

            
            // Sortierung
            var sortedList = list
                .OrderBy(h => h.TimeSeconds)      // Zuerst nach Zeit (schnellste zuerst),
                .ThenBy(h => h.Moves)            // bei gleicher Zeit nach Anzahl der Züge
                .ToList();

            
            // Listview Füllen
            foreach (var entry in sortedList)
            {
                // Erster Eintrag = Spielername
                ListViewItem item = new ListViewItem(entry.PlayerName);

                // Spielmodus (Einfach / Mittel / Schwer / Multi)
                item.SubItems.Add(entry.GameMode);

                // Zeit im Format mm:ss
                string timeFormatted =
                    TimeSpan
                    .FromSeconds(entry.TimeSeconds)
                    .ToString(@"mm\:ss");

                item.SubItems.Add(timeFormatted);

                // Anzahl der Züge / Punkte
                item.SubItems.Add(entry.Moves.ToString());

                // Eintrag zur ListView hinzufügen
                lvHighscores.Items.Add(item);
            }
        }


        
        //        ZURÜCK BUTTON
        private void btnBack_Click(object sender, EventArgs e)
        {
           
            this.Close();               // Highscore-Fenster schließen


        }
    }
}
