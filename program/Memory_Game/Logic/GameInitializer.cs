using Memory_Game.Forms;
using System.Windows.Forms;

namespace Memory_Game.Logic
{
    public static class GameInitializer
    {
        public static void StartNewGame(GameSettings settings, Form parent)
        {
            

            string mode = settings.Mode;
            

            var gameForm = new GameForm(mode);

            
            

            
           gameForm.FormClosed += (_, __) => parent.Show();

            parent.Hide();
            gameForm.Show();
        }
    }
}
