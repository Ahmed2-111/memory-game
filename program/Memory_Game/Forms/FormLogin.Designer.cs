namespace Memory_Game.Forms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;


        private PictureBox pictureBox1;
        private RadioButton rbSingleplayer;
        private RadioButton rbMultiplayer;
        private Button btnContinue;
        private TextBox txtPlayer1;
        private TextBox txtPlayer2;
        private Button btnStart;
        private Label lblPlayer1;
        private Label lblPlayer2;
        private Panel panelBackground;

        private Button button1; // minimize
        private Button button2; // close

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
            pictureBox1 = new PictureBox();
            rbSingleplayer = new RadioButton();
            rbMultiplayer = new RadioButton();
            btnContinue = new Button();
            txtPlayer1 = new TextBox();
            txtPlayer2 = new TextBox();
            btnStart = new Button();
            lblPlayer1 = new Label();
            lblPlayer2 = new Label();
            panelBackground = new Panel();
            button1 = new Button();
            button2 = new Button();
            pictureBox2 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelBackground.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(-1, -1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(645, 510);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // rbSingleplayer
            // 
            rbSingleplayer.AutoSize = true;
            rbSingleplayer.BackColor = Color.Transparent;
            rbSingleplayer.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold);
            rbSingleplayer.ForeColor = Color.White;
            rbSingleplayer.Location = new Point(138, 279);
            rbSingleplayer.Name = "rbSingleplayer";
            rbSingleplayer.Size = new Size(151, 22);
            rbSingleplayer.TabIndex = 9;
            rbSingleplayer.Text = "Einzelspieler";
            rbSingleplayer.UseVisualStyleBackColor = false;
            // 
            // rbMultiplayer
            // 
            rbMultiplayer.AutoSize = true;
            rbMultiplayer.BackColor = Color.Transparent;
            rbMultiplayer.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold);
            rbMultiplayer.ForeColor = Color.White;
            rbMultiplayer.Location = new Point(138, 322);
            rbMultiplayer.Name = "rbMultiplayer";
            rbMultiplayer.Size = new Size(143, 22);
            rbMultiplayer.TabIndex = 8;
            rbMultiplayer.Text = "Mehrspieler";
            rbMultiplayer.UseVisualStyleBackColor = false;
            // 
            // btnContinue
            // 
            btnContinue.BackColor = Color.DarkTurquoise;
            btnContinue.Font = new Font("Showcard Gothic", 10.2F, FontStyle.Bold);
            btnContinue.Location = new Point(342, 386);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new Size(211, 34);
            btnContinue.TabIndex = 7;
            btnContinue.Text = "Weiter";
            btnContinue.UseVisualStyleBackColor = false;
            btnContinue.Click += btnContinue_Click;
            // 
            // txtPlayer1
            // 
            txtPlayer1.Location = new Point(428, 274);
            txtPlayer1.Name = "txtPlayer1";
            txtPlayer1.Size = new Size(125, 27);
            txtPlayer1.TabIndex = 6;
            txtPlayer1.Visible = false;
            // 
            // txtPlayer2
            // 
            txtPlayer2.Location = new Point(428, 333);
            txtPlayer2.Name = "txtPlayer2";
            txtPlayer2.Size = new Size(125, 27);
            txtPlayer2.TabIndex = 5;
            txtPlayer2.Visible = false;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.DarkTurquoise;
            btnStart.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold);
            btnStart.Location = new Point(138, 381);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(151, 49);
            btnStart.TabIndex = 4;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Visible = false;
            btnStart.Click += btnstart_Click;
            // 
            // lblPlayer1
            // 
            lblPlayer1.AutoSize = true;
            lblPlayer1.BackColor = Color.Transparent;
            lblPlayer1.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold);
            lblPlayer1.ForeColor = Color.White;
            lblPlayer1.Location = new Point(331, 278);
            lblPlayer1.Name = "lblPlayer1";
            lblPlayer1.Size = new Size(91, 18);
            lblPlayer1.TabIndex = 3;
            lblPlayer1.Text = "Spieler 1:";
            lblPlayer1.Visible = false;
            // 
            // lblPlayer2
            // 
            lblPlayer2.AutoSize = true;
            lblPlayer2.BackColor = Color.Transparent;
            lblPlayer2.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold);
            lblPlayer2.ForeColor = Color.White;
            lblPlayer2.Location = new Point(330, 337);
            lblPlayer2.Name = "lblPlayer2";
            lblPlayer2.Size = new Size(92, 18);
            lblPlayer2.TabIndex = 2;
            lblPlayer2.Text = "Spieler 2:";
            lblPlayer2.Visible = false;
            // 
            // panelBackground
            // 
            panelBackground.BackColor = Color.Black;
            panelBackground.BorderStyle = BorderStyle.FixedSingle;
            panelBackground.Controls.Add(button1);
            panelBackground.Controls.Add(button2);
            panelBackground.Controls.Add(btnContinue);
            panelBackground.Controls.Add(btnStart);
            panelBackground.Controls.Add(rbMultiplayer);
            panelBackground.Controls.Add(rbSingleplayer);
            panelBackground.Controls.Add(lblPlayer2);
            panelBackground.Controls.Add(txtPlayer2);
            panelBackground.Controls.Add(lblPlayer1);
            panelBackground.Controls.Add(txtPlayer1);
            panelBackground.Controls.Add(pictureBox2);
            panelBackground.Controls.Add(pictureBox1);
            panelBackground.Location = new Point(0, -1);
            panelBackground.Name = "panelBackground";
            panelBackground.Size = new Size(645, 510);
            panelBackground.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.Azure;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Arial", 12F, FontStyle.Bold);
            button1.Location = new Point(560, 5);
            button1.Name = "button1";
            button1.Size = new Size(35, 28);
            button1.TabIndex = 1;
            button1.Text = "–";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(192, 0, 0);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Arial", 10F, FontStyle.Bold);
            button2.Location = new Point(600, 5);
            button2.Name = "button2";
            button2.Size = new Size(35, 28);
            button2.TabIndex = 0;
            button2.Text = "X";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.login_background_clear_bottom;
            pictureBox2.Location = new Point(-1, -1);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(641, 510);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 10;
            pictureBox2.TabStop = false;
            // 
            // FormLogin
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(642, 510);
            Controls.Add(panelBackground);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Memory Spiel – Login";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelBackground.ResumeLayout(false);
            panelBackground.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
        }

        private PictureBox pictureBox2;
    }
}