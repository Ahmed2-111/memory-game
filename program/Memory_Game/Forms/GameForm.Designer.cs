using System.Drawing;
using System.Windows.Forms;

namespace Memory_Game.Forms
{
    partial class GameForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTop;
        private Panel pnlBottom;
        private Label lblMode;
        private Label lblUser;
        private Label lblPlayerTurn;
        private Label lblP1;
        private Label lblP2;
        private Label lblTimer;
        private Label lblMoves;
        private Button btnBack;
        private FlowLayoutPanel flpCards;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new Panel();
            lblUser = new Label();
            lblMoves = new Label();
            lblTimer = new Label();
            lblMode = new Label();
            pnlBottom = new Panel();
            btnBack = new Button();
            flpCards = new FlowLayoutPanel();
            dateTimePicker1 = new DateTimePicker();
            lblPlayerTurn = new Label();
            lblP1 = new Label();
            lblP2 = new Label();
            pnlTop.SuspendLayout();
            pnlBottom.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.BackColor = Color.DarkSlateGray;
            pnlTop.Controls.Add(lblUser);
            pnlTop.Controls.Add(lblMoves);
            pnlTop.Controls.Add(lblTimer);
            pnlTop.Controls.Add(lblMode);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1021, 113);
            pnlTop.TabIndex = 0;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 12F);
            lblUser.ForeColor = Color.White;
            lblUser.Location = new Point(269, 31);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(89, 28);
            lblUser.TabIndex = 1;
            lblUser.Text = "Spieler: -";
            // 
            // lblMoves
            // 
            lblMoves.AutoSize = true;
            lblMoves.Font = new Font("Segoe UI", 12F);
            lblMoves.ForeColor = Color.White;
            lblMoves.Location = new Point(663, 31);
            lblMoves.Name = "lblMoves";
            lblMoves.Size = new Size(76, 28);
            lblMoves.TabIndex = 3;
            lblMoves.Text = "Züge: 0";
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Font = new Font("Segoe UI", 12F);
            lblTimer.ForeColor = Color.White;
            lblTimer.Location = new Point(455, 31);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(102, 28);
            lblTimer.TabIndex = 2;
            lblTimer.Text = "Zeit: 00:00";
            // 
            // lblMode
            // 
            lblMode.AutoSize = true;
            lblMode.Font = new Font("Segoe UI", 12F);
            lblMode.ForeColor = Color.White;
            lblMode.Location = new Point(14, 31);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(90, 28);
            lblMode.TabIndex = 0;
            lblMode.Text = "Modus: -";
            // 
            // pnlBottom
            // 
            pnlBottom.BackColor = Color.DarkSlateGray;
            pnlBottom.Controls.Add(btnBack);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 782);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1021, 85);
            pnlBottom.TabIndex = 1;
            // 
            // btnBack
            // 
            btnBack.BackColor = Color.FromArgb(192, 0, 0);
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.Font = new Font("Segoe UI", 10F);
            btnBack.ForeColor = Color.White;
            btnBack.Location = new Point(20, 20);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(103, 43);
            btnBack.TabIndex = 4;
            btnBack.Text = "Zurück";
            btnBack.UseVisualStyleBackColor = false;
            btnBack.Click += btnBack_Click;
            // 
            // flpCards
            // 
            flpCards.BackColor = Color.DarkSlateGray;
            flpCards.Dock = DockStyle.Fill;
            flpCards.Location = new Point(0, 113);
            flpCards.Name = "flpCards";
            flpCards.Padding = new Padding(20);
            flpCards.Size = new Size(1021, 669);
            flpCards.TabIndex = 0;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(14, 16);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(250, 27);
            dateTimePicker1.TabIndex = 0;
            // 
            // lblPlayerTurn
            // 
            lblPlayerTurn.Location = new Point(20, 50);
            lblPlayerTurn.Name = "lblPlayerTurn";
            lblPlayerTurn.Size = new Size(100, 23);
            lblPlayerTurn.TabIndex = 2;
            lblPlayerTurn.Text = "Am Zug: Spieler 1";
            // 
            // lblP1
            // 
            lblP1.Location = new Point(20, 70);
            lblP1.Name = "lblP1";
            lblP1.Size = new Size(100, 23);
            lblP1.TabIndex = 3;
            lblP1.Text = "Punkte P1: 0";
            // 
            // lblP2
            // 
            lblP2.Location = new Point(20, 90);
            lblP2.Name = "lblP2";
            lblP2.Size = new Size(100, 23);
            lblP2.TabIndex = 4;
            lblP2.Text = "Punkte P2: 0";
            // 
            // GameForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(25, 25, 25);
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1021, 867);
            Controls.Add(flpCards);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            Controls.Add(lblPlayerTurn);
            Controls.Add(lblP1);
            Controls.Add(lblP2);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "GameForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Memory Game";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        private DateTimePicker dateTimePicker1;
    }
}
