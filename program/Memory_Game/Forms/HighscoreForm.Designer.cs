namespace Memory_Game.Forms
{
    partial class HighscoreForm
    {
       

       private Label lblTitle;
        private ListView lvHighscores;
        private Button btnBack;

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lvHighscores = new ListView();
            btnBack = new Button();

            SuspendLayout();

            // Title
            lblTitle.Text = "🏆 Highscores";
            lblTitle.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(30, 20);
            lblTitle.AutoSize = true;

            // Highscore List
            lvHighscores.Location = new Point(30, 80);
            lvHighscores.Size = new Size(520, 350);
            lvHighscores.View = View.Details;
            lvHighscores.Columns.Add("Spieler", 150);
            lvHighscores.Columns.Add("Modus", 100);
            lvHighscores.Columns.Add("Zeit", 100);
            lvHighscores.Columns.Add("Züge", 100);
            lvHighscores.FullRowSelect = true;

            // Back Button
            btnBack.Text = "Zurück";
            btnBack.Font = new Font("Segoe UI", 10);
            btnBack.BackColor = Color.Gray;
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(30, 450);
            btnBack.Size = new Size(120, 40);
            btnBack.Click += btnBack_Click;

            // Form
            this.Text = "Highscores";
            this.BackColor = Color.FromArgb(25, 25, 25);
            this.ClientSize = new Size(600, 520);
            this.Controls.Add(lblTitle);
            this.Controls.Add(lvHighscores);
            this.Controls.Add(btnBack);

            ResumeLayout(false);
            PerformLayout();
         }
    }
}