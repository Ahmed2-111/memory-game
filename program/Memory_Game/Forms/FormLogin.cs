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
        // Konstruktor des Login-Forms
        public FormLogin()
        {
            InitializeComponent();

            // UI-Elemente zu Beginn ausblenden
            // (werden erst nach Auswahl des Spielmodus angezeigt)
            lblPlayer1.Visible = false;
            txtPlayer1.Visible = false;

            lblPlayer2.Visible = false;
            txtPlayer2.Visible = false;

            btnStart.Visible = false;
        }

        // Beenden-Button (schließt das Fenster)
        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Minimieren-Button
        private void button1_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        // Weiter-Button: prüft den gewählten Spielmodus
        // und zeigt die passenden Eingabefelder an
        private void btnContinue_Click(object sender, EventArgs e)
        {
            // Einzelspieler-Modus
            if (rbSingleplayer.Checked)
            {
                // Spieler 1 anzeigen
                lblPlayer1.Visible = true;
                txtPlayer1.Visible = true;

                // Spieler 2 bleibt verborgen
                lblPlayer2.Visible = false;
                txtPlayer2.Visible = false;

                btnStart.Visible = true;
            }
            // Mehrspieler-Modus
            else if (rbMultiplayer.Checked)
            {
                // Beide Spielernamen anzeigen
                lblPlayer1.Visible = true;
                txtPlayer1.Visible = true;

                lblPlayer2.Visible = true;
                txtPlayer2.Visible = true;

                btnStart.Visible = true;
            }
            // Kein Modus ausgewählt
            else
            {
                MessageBox.Show("Bitte wähle einen Spielmodus aus!");
            }
        }

        // Start-Button: öffnet das Hauptmenü
        // und übergibt die Spielerinformationen
        private void btnstart_Click(object sender, EventArgs e)
        {
            // Einzelspieler starten
            if (rbSingleplayer.Checked)
            {
                FormMainMenu menu = new FormMainMenu(
                    false,                      // kein Multiplayer
                    txtPlayer1.Text.Trim(),     // Name Spieler 1
                    null                         // kein Spieler 2
                );

                menu.Show();
                this.Hide();
                return;
            }

            // Mehrspieler starten
            if (rbMultiplayer.Checked)
            {
                FormMainMenu menu = new FormMainMenu(
                    true,                       // Multiplayer aktiv
                    txtPlayer1.Text.Trim(),     // Name Spieler 1
                    txtPlayer2.Text.Trim()      // Name Spieler 2
                );

                menu.Show();
                this.Hide();
                return;
            }
        }
    }
}
