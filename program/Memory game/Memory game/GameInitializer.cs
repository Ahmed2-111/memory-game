using Memory_game;
using System.Windows.Forms;

namespace MemoryGame
{
    public static class GameInitializer
    {
        public static void StartNewGame(GameSettings settings, Form parent)
        {
            // Neues Spiel-Fenster erstellen
            var gameForm = new FormGame(settings.PairCount, settings.Theme);

            
            

            // Schließe Hauptmenü, wenn Spiel startet
            gameForm.FormClosed += (_, __) => parent.Show();

            parent.Hide();
            gameForm.Show();
        }
    }
}
