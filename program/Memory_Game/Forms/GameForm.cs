using System.Drawing;
using System.Windows.Forms;

namespace Memory_game.Forms
{
    public partial class GameForm : Form
    {
        private string mode;
       
        
        public GameForm(string mode)
        {
            InitializeComponent();
            this.mode = mode;

            InitializeTopBar();
            CreateBoardBasedOnMode();
        }

        
      
        private void InitializeTopBar()
        {
            lblMode.Text = "Modus: " + mode;
            lblUser.Text = "Spieler: -";
            lblTimer.Text = "Zeit: 00:00";
            lblMoves.Text = "Züge: 0";
        }

        private void CreateBoardBasedOnMode()
        {
            int cardCount;

            switch (mode)
            {
                case "Einfach":
                    cardCount = 6;
                    break;
                case "Mittel":
                    cardCount = 8;
                    break;
                case "Schwer":
                    cardCount = 12;
                    break;
                default:
                    cardCount = 6;
                    break;
            }

            CreateCardGrid(cardCount);
        }

        private void CreateCardGrid(int cardCount)
        {
            flpCards.Controls.Clear();

            for (int i = 0; i < cardCount; i++)
            {
                Button card = CreateCardButton();
                flpCards.Controls.Add(card);
            }
        }

        private Button CreateCardButton()
        {
            Button card = new Button();
            card.Width = 90;
            card.Height = 90;
            card.Margin = new Padding(8);
            card.FlatStyle = FlatStyle.Flat;
            card.FlatAppearance.BorderSize = 0;
            card.BackColor = Color.FromArgb(45, 45, 48);
            card.Cursor = Cursors.Hand;
            return card;
        }

        private void btnBack_Click(object sender, System.EventArgs e)
        {
            FormMainMenu menu = new FormMainMenu();
            menu.Show();
            this.Close();
        }
    }
}
