using System;
using System.Drawing;
using System.Windows.Forms;

namespace MemoryGame
{
    // Nur Dummy-Version, damit du FormMainMenu testen kannst
    public partial class FormGame : Form

    {
        public FormGame(int pairCount, string theme)
        {
            Text = $"Test-Spiel – {theme} ({pairCount} Paare)";
            BackColor = Color.White;
            Width = 600;
            Height = 400;
            StartPosition = FormStartPosition.CenterScreen;

            Label info = new Label
            {
                Text = $"Das ist ein Testfenster.\n" +
                       $"Thema: {theme}\n" +
                       $"Paare: {pairCount}\n\n" +
                       $"(Hier würde später das Spielfeld erscheinen.)",
                Font = new Font("Segoe UI", 12, FontStyle.Regular),
                AutoSize = true,
                Location = new Point(60, 100)
            };
            Controls.Add(info);


            Button btnClose = new Button
            {
                Text = "Zurück zum Menü",
                Location = new Point(200, 250),
                Size = new Size(180, 40)
            };
            btnClose.Click += (s, e) => Close();
            Controls.Add(btnClose);
        }
        private void BtnClose_Click(object sender, EventArgs e)
        {
            // Fenster schließen
            this.Close();
        }



    }
}
