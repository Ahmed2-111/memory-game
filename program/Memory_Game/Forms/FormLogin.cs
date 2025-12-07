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
        public FormLogin()
        {
            InitializeComponent();

            // Textboxen verstecken
            lblPlayer1.Visible = false;
            txtPlayer1.Visible = false;

            lblPlayer2.Visible = false;
            txtPlayer2.Visible = false;

            btnStart.Visible = false;
        }



        private void btnContinue_Click(object sender, EventArgs e)
        {
            // Einzelspieler ausgewählt
            if (rbSingleplayer.Checked)
            {
                lblPlayer1.Visible = true;
                txtPlayer1.Visible = true;

                // Spieler 2 bleibt ausgeblendet
                lblPlayer2.Visible = false;
                txtPlayer2.Visible = false;

                btnStart.Visible = true;
            }
            // Mehrspieler ausgewählt
            else if (rbMultiplayer.Checked)
            {
                lblPlayer1.Visible = true;
                txtPlayer1.Visible = true;

                lblPlayer2.Visible = true;
                txtPlayer2.Visible = true;

                btnStart.Visible = true;
            }
            else
            {
                MessageBox.Show("Bitte wähle einen Spielmodus aus!");
            }
        }


        private void lblSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void panelBackground_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void rbMultiplayer_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void lblPlayer1_Click(object sender, EventArgs e)
        {

        }

        private void lblPlayer2_Click(object sender, EventArgs e)
        {

        }

        private void btnContinue_Click_1(object sender, EventArgs e)
        {
            if (rbSingleplayer.Checked)
            {
                lblPlayer1.Visible = true;
                txtPlayer1.Visible = true;

                lblPlayer2.Visible = false;
                txtPlayer2.Visible = false;

                btnStart.Visible = true;
            }
            else if (rbMultiplayer.Checked)
            {
                lblPlayer1.Visible = true;
                txtPlayer1.Visible = true;

                lblPlayer2.Visible = true;
                txtPlayer2.Visible = true;

                btnStart.Visible = true;
            }
            else
            {
                MessageBox.Show("Bitte wähle einen Spielmodus aus!");
            }

        }

        private void btnstart_Click(object sender, EventArgs e)
        {
            if (rbSingleplayer.Checked)
            {
                FormMainMenu menu = new FormMainMenu(false, txtPlayer1.Text.Trim(), null);
                menu.Show();
                this.Hide();
                return;
            }

            if (rbMultiplayer.Checked)
            {
                FormMainMenu menu = new FormMainMenu(true, txtPlayer1.Text.Trim(), txtPlayer2.Text.Trim());
                menu.Show();
                this.Hide();
                return;
            }

        }
    }
}
