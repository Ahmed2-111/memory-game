namespace Memory_Game.Forms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelBackground;
        private Label lblTitle;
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
            panelBackground = new Panel();
            lblTitle = new Label();
            rbSingleplayer = new RadioButton();
            rbMultiplayer = new RadioButton();
            btnContinue = new Button();
            lblPlayer1 = new Label();
            txtPlayer1 = new TextBox();
            lblPlayer2 = new Label();
            txtPlayer2 = new TextBox();
            btnStart = new Button();
            panelBackground.SuspendLayout();
            SuspendLayout();
            // 
            // panelBackground
            // 
            panelBackground.BackColor = Color.Black;
            panelBackground.BorderStyle = BorderStyle.FixedSingle;
            panelBackground.Controls.Add(btnStart);
            panelBackground.Controls.Add(txtPlayer2);
            panelBackground.Controls.Add(lblPlayer2);
            panelBackground.Controls.Add(txtPlayer1);
            panelBackground.Controls.Add(lblPlayer1);
            panelBackground.Controls.Add(btnContinue);
            panelBackground.Controls.Add(rbMultiplayer);
            panelBackground.Controls.Add(rbSingleplayer);
            panelBackground.Controls.Add(lblTitle);
            panelBackground.Location = new Point(-4, 1);
            panelBackground.Name = "panelBackground";
            panelBackground.Size = new Size(498, 453);
            panelBackground.TabIndex = 0;
            panelBackground.Paint += panelBackground_Paint;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.ControlLightLight;
            lblTitle.Location = new Point(100, 49);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(328, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🎮 Memory Spiel";
            lblTitle.Click += lblTitle_Click;
            // 
            // rbSingleplayer
            // 
            rbSingleplayer.AutoSize = true;
            rbSingleplayer.BackColor = Color.Transparent;
            rbSingleplayer.ForeColor = SystemColors.Window;
            rbSingleplayer.Location = new Point(100, 168);
            rbSingleplayer.Name = "rbSingleplayer";
            rbSingleplayer.Size = new Size(113, 24);
            rbSingleplayer.TabIndex = 1;
            rbSingleplayer.TabStop = true;
            rbSingleplayer.Text = "Einzelspieler";
            rbSingleplayer.UseVisualStyleBackColor = false;
            rbSingleplayer.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // rbMultiplayer
            // 
            rbMultiplayer.AutoSize = true;
            rbMultiplayer.BackColor = Color.Transparent;
            rbMultiplayer.ForeColor = SystemColors.Window;
            rbMultiplayer.Location = new Point(100, 198);
            rbMultiplayer.Name = "rbMultiplayer";
            rbMultiplayer.Size = new Size(108, 24);
            rbMultiplayer.TabIndex = 2;
            rbMultiplayer.TabStop = true;
            rbMultiplayer.Text = "Mehrspieler";
            rbMultiplayer.UseVisualStyleBackColor = false;
            rbMultiplayer.CheckedChanged += rbMultiplayer_CheckedChanged;
            // 
            // btnContinue
            // 
            btnContinue.BackColor = Color.Transparent;
            btnContinue.ForeColor = Color.Black;
            btnContinue.Location = new Point(265, 179);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new Size(113, 29);
            btnContinue.TabIndex = 3;
            btnContinue.Text = "Weiter";
            btnContinue.UseVisualStyleBackColor = false;
            btnContinue.Click += btnContinue_Click_1;
            // 
            // lblPlayer1
            // 
            lblPlayer1.AutoSize = true;
            lblPlayer1.BackColor = Color.White;
            lblPlayer1.Location = new Point(113, 282);
            lblPlayer1.Name = "lblPlayer1";
            lblPlayer1.Size = new Size(70, 20);
            lblPlayer1.TabIndex = 4;
            lblPlayer1.Text = "Spieler 1:";
            lblPlayer1.Visible = false;
            lblPlayer1.Click += lblPlayer1_Click;
            // 
            // txtPlayer1
            // 
            txtPlayer1.Location = new Point(83, 319);
            txtPlayer1.Name = "txtPlayer1";
            txtPlayer1.Size = new Size(125, 27);
            txtPlayer1.TabIndex = 5;
            txtPlayer1.Visible = false;
            // 
            // lblPlayer2
            // 
            lblPlayer2.AutoSize = true;
            lblPlayer2.BackColor = Color.White;
            lblPlayer2.Location = new Point(289, 282);
            lblPlayer2.Name = "lblPlayer2";
            lblPlayer2.Size = new Size(70, 20);
            lblPlayer2.TabIndex = 6;
            lblPlayer2.Text = "Spieler 2:";
            lblPlayer2.Visible = false;
            lblPlayer2.Click += lblPlayer2_Click;
            // 
            // txtPlayer2
            // 
            txtPlayer2.Location = new Point(265, 319);
            txtPlayer2.Name = "txtPlayer2";
            txtPlayer2.Size = new Size(125, 27);
            txtPlayer2.TabIndex = 7;
            txtPlayer2.Visible = false;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(193, 399);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(94, 29);
            btnStart.TabIndex = 8;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Visible = false;
            btnStart.Click += btnstart_Click;
            // 
            // FormLogin
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(492, 453);
            Controls.Add(panelBackground);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Memory Spiel – Login";
            panelBackground.ResumeLayout(false);
            panelBackground.PerformLayout();
            ResumeLayout(false);
        }
        private RadioButton rbSingleplayer;
        private RadioButton rbMultiplayer;
        private Button btnContinue;
        private Label lblPlayer1;
        private TextBox txtPlayer1;
        private TextBox txtPlayer2;
        private Label lblPlayer2;
        private Button btnStart;
    }
}