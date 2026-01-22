using System;
using System.Windows.Forms;

namespace Memory_Game.Forms
{
    // Displays the game result after finishing a match
    // Used for both singleplayer and multiplayer modes
    public partial class GameResultForm : Form
    {
        // Action that navigates back to the main menu
        private readonly Action _backToMenuAction;

        // Constructor receives all data required to display the result screen
        public GameResultForm(
            string title,
            string subtitle,
            string? winnerText,
            int timeSeconds,
            int movesOrPoints,
            string movesLabel,
            Action backToMenuAction)
        {
            InitializeComponent();

            // Store callback for returning to the main menu
            _backToMenuAction = backToMenuAction;

            // Set main title and subtitle
            lblTitle.Text = title;
            lblSubtitle.Text = subtitle;

            // Show winner text only if provided (multiplayer)
            if (string.IsNullOrWhiteSpace(winnerText))
            {
                lblWinner.Visible = false;
            }
            else
            {
                lblWinner.Visible = true;
                lblWinner.Text = winnerText;
            }

            // Display score / moves / points
            lblScore.Text = movesOrPoints.ToString();
            lblMovesLabel.Text = movesLabel;

            // Format and display time (mm:ss)
            TimeSpan ts = TimeSpan.FromSeconds(timeSeconds);
            lblTime.Text = ts.ToString(@"mm\:ss");
        }

        // Back button handler: return to main menu
        private void btnBackToMenu_Click(object sender, EventArgs e)
        {
            _backToMenuAction?.Invoke();
            Close();
        }
    }
}
