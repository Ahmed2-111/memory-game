namespace Memory_Game.Forms
{
    partial class GameResultForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblWinner;
        private Label lblScore;
        private Label lblMovesLabel;
        private Label lblTime;
        private Button btnBackToMenu;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblWinner = new Label();
            lblScore = new Label();
            lblMovesLabel = new Label();
            lblTime = new Label();
            btnBackToMenu = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.Location = new Point(0, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(500, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Glückwunsch!";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitle
            // 
            lblSubtitle.Font = new Font("Segoe UI", 12F);
            lblSubtitle.Location = new Point(0, 80);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(500, 30);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Du hast alle Paare gefunden!";
            lblSubtitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblWinner
            // 
            lblWinner.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblWinner.Location = new Point(0, 120);
            lblWinner.Name = "lblWinner";
            lblWinner.Size = new Size(500, 35);
            lblWinner.TabIndex = 2;
            lblWinner.Text = "Gewinner: Spieler 1";
            lblWinner.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblScore
            // 
            lblScore.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblScore.Location = new Point(0, 170);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(500, 60);
            lblScore.TabIndex = 3;
            lblScore.Text = "0";
            lblScore.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMovesLabel
            // 
            lblMovesLabel.Font = new Font("Segoe UI", 12F);
            lblMovesLabel.Location = new Point(0, 235);
            lblMovesLabel.Name = "lblMovesLabel";
            lblMovesLabel.Size = new Size(500, 25);
            lblMovesLabel.TabIndex = 4;
            lblMovesLabel.Text = "Züge";
            lblMovesLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTime
            // 
            lblTime.Font = new Font("Segoe UI", 12F);
            lblTime.Location = new Point(0, 270);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(500, 25);
            lblTime.TabIndex = 5;
            lblTime.Text = "00:00";
            lblTime.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnBackToMenu
            // 
            btnBackToMenu.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnBackToMenu.Location = new Point(150, 320);
            btnBackToMenu.Name = "btnBackToMenu";
            btnBackToMenu.Size = new Size(200, 40);
            btnBackToMenu.TabIndex = 6;
            btnBackToMenu.Text = "Zurück zum Menü";
            btnBackToMenu.Click += btnBackToMenu_Click;
            // 
            // GameResultForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(524, 390);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(lblWinner);
            Controls.Add(lblScore);
            Controls.Add(lblMovesLabel);
            Controls.Add(lblTime);
            Controls.Add(btnBackToMenu);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "GameResultForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Spielergebnis";
            ResumeLayout(false);
        }
    }
}
