using System.Windows.Forms;

namespace Memory_Spiel
{
    public static class GameInitializer
    {

        public static void StartNewGame(GameSettings settings, Form parent)
        {
            // Neues Spiel-Fenster erstellen
            var gameForm = new FormGame(settings.PairCount, settings.Theme);

            gameForm.FormClosed += (_, __) => parent.Show();

            parent.Hide();
            gameForm.Show();
        }
    }
    
}
