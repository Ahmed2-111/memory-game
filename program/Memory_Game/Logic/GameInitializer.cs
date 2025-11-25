using Memory_Game.Forms;
using System.Windows.Forms;

namespace Memory_Game.Logic
{
    public static class GameInitializer
    {
        public static void StartNewGame(GameSettings settings, Form parent)
        {
            // Neues Spiel-Fenster erstellen
            var gameForm = new GameForm(settings.PairCount, settings.Theme);

            
            

            // Schließe Hauptmenü, wenn Spiel startet
           gameForm.FormClosed += (_, __) => parent.Show();

            parent.Hide();
            gameForm.Show();
        }
    }
}
