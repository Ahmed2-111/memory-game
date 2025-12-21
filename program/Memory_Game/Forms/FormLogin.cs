using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Memory_Game.Forms
{
    public partial class FormLogin : Form
    {
        // Constructor of the login form
        public FormLogin()
        {
            InitializeComponent();

            // Hide UI elements at startup
            // (they will be shown after selecting the game mode)
            lblPlayer1.Visible = false;
            txtPlayer1.Visible = false;

            lblPlayer2.Visible = false;
            txtPlayer2.Visible = false;

            btnStart.Visible = false;
        }

        // Exit button (closes the window)
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Minimize button
        private void button1_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        // Continue button: checks the selected game mode
        // and shows the appropriate input fields
        private void btnContinue_Click(object sender, EventArgs e)
        {
            // Singleplayer mode
            if (rbSingleplayer.Checked)
            {
                // Show player 1
                lblPlayer1.Visible = true;
                txtPlayer1.Visible = true;

                // Player 2 stays hidden
                lblPlayer2.Visible = false;
                txtPlayer2.Visible = false;

                btnStart.Visible = true;
            }
            // Multiplayer mode
            else if (rbMultiplayer.Checked)
            {
                // Show both player name inputs
                lblPlayer1.Visible = true;
                txtPlayer1.Visible = true;

                lblPlayer2.Visible = true;
                txtPlayer2.Visible = true;

                btnStart.Visible = true;
            }
            // No mode selected
            else
            {
                MessageBox.Show("Please select a game mode!");
            }
        }

        // Start button: opens the main menu
        // and passes the player information
        private void btnstart_Click(object sender, EventArgs e)
        {
            // Start singleplayer
            if (rbSingleplayer.Checked)
            {
                FormMainMenu menu = new FormMainMenu(
                    false,                      // multiplayer disabled
                    txtPlayer1.Text.Trim(),     // player 1 name
                    null                         // no player 2
                );

                menu.Show();
                this.Hide();
                return;
            }

            // Start multiplayer
            if (rbMultiplayer.Checked)
            {
                FormMainMenu menu = new FormMainMenu(
                    true,                       // multiplayer enabled
                    txtPlayer1.Text.Trim(),     // player 1 name
                    txtPlayer2.Text.Trim()      // player 2 name
                );

                menu.Show();
                this.Hide();
                return;
            }
        }
    }
}
