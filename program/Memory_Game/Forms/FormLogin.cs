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
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() != "")
            {
                this.Hide();
                FormMainMenu menu = new FormMainMenu();
                menu.Show();
            }
            else
            {
                MessageBox.Show("Bitte Username eingeben!", "Warnung",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblSubtitle_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
