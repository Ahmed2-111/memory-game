using System;
using System.Windows.Forms;

namespace Memory_Spiel
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FormMainMenu());
        }
    }
}
