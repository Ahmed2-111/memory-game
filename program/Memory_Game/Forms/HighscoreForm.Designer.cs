namespace Memory_Game.Forms
{
    partial class HighscoreForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private ListView lvHighscores;
        private Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lvHighscores = new ListView();
            this.btnBack = new Button();

            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.White;
            this.lblTitle.Location = new Point(30, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new Size(214, 50);
            this.lblTitle.Text = "Highscores";

            // 
            // lvHighscores
            // 
            this.lvHighscores.BackColor = Color.White;
            this.lvHighscores.FullRowSelect = true;
            this.lvHighscores.GridLines = true;
            this.lvHighscores.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            this.lvHighscores.Location = new Point(60, 93);
            this.lvHighscores.Name = "lvHighscores";
            this.lvHighscores.Size = new Size(532, 350);
            this.lvHighscores.View = View.Details;

            //  SPALTEN 
            this.lvHighscores.Columns.Add("Spieler", 120);
            this.lvHighscores.Columns.Add("Modus", 100);
            this.lvHighscores.Columns.Add("Zeit", 90);
            this.lvHighscores.Columns.Add("Züge", 90);
            this.lvHighscores.Columns.Add("Punkte", 90);

            // 
            // btnBack
            // 
            this.btnBack.BackColor = Color.Firebrick;
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.Font = new Font("Segoe UI", 10F);
            this.btnBack.ForeColor = Color.White;
            this.btnBack.Location = new Point(12, 468);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new Size(120, 40);
            this.btnBack.Text = "Zurück";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new EventHandler(this.btnBack_Click);

            // 
            // HighscoreForm
            // 
            this.BackColor = Color.DarkSlateGray;
            this.ClientSize = new Size(649, 532);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lvHighscores);
            this.Controls.Add(this.btnBack);
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "HighscoreForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Highscores";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
