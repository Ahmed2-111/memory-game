using System;
using System.Drawing;
using System.Windows.Forms;

namespace Memory_Game.Forms
{
    public partial class HighscoreForm : Form
    {
        public HighscoreForm()
        {
            InitializeComponent();

        }

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // HighscoreForm
            // 
            ClientSize = new Size(282, 253);
            Name = "HighscoreForm";
            ResumeLayout(false);
        }
    }
}
