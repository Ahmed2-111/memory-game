namespace Memory_Game.Forms
{
    partial class FormMainMenu
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblSubtitle;

        private Panel panelEasy;
        private Panel panelMedium;
        private Panel panelHard;

        private Button btnStartEasy;
        private Button btnStartMedium;
        private Button btnStartHard;

        private Label lblEasy;
        private Label lblMedium;
        private Label lblHard;

        private Label lblEasyInfo;
        private Label lblMediumInfo;
        private Label lblHardInfo;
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
            lblTitle = new Label();
            lblSubtitle = new Label();
            panelEasy = new Panel();
            lblEasy = new Label();
            lblEasyInfo = new Label();
            btnStartEasy = new Button();
            panelMedium = new Panel();
            lblMedium = new Label();
            lblMediumInfo = new Label();
            btnStartMedium = new Button();
            panelHard = new Panel();
            lblHard = new Label();
            lblHardInfo = new Label();
            btnStartHard = new Button();
            panelEasy.SuspendLayout();
            panelMedium.SuspendLayout();
            panelHard.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTitle.Location = new Point(250, 40);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(407, 62);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🎮 Memory Spiel";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 12F);
            lblSubtitle.Location = new Point(260, 100);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(473, 28);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Finde alle Kartenpaare und trainiere dein Gedächtnis!";
            // 
            // panelEasy
            // 
            panelEasy.BackColor = Color.FromArgb(240, 255, 240);
            panelEasy.BorderStyle = BorderStyle.FixedSingle;
            panelEasy.Controls.Add(lblEasy);
            panelEasy.Controls.Add(lblEasyInfo);
            panelEasy.Controls.Add(btnStartEasy);
            panelEasy.Location = new Point(70, 180);
            panelEasy.Name = "panelEasy";
            panelEasy.Size = new Size(230, 200);
            panelEasy.TabIndex = 2;
            panelEasy.Paint += panelEasy_Paint;
            // 
            // lblEasy
            // 
            lblEasy.AutoSize = true;
            lblEasy.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblEasy.Location = new Point(70, 10);
            lblEasy.Name = "lblEasy";
            lblEasy.Size = new Size(97, 32);
            lblEasy.TabIndex = 0;
            lblEasy.Text = "Einfach";
            // 
            // lblEasyInfo
            // 
            lblEasyInfo.AutoSize = true;
            lblEasyInfo.Font = new Font("Segoe UI", 10F);
            lblEasyInfo.Location = new Point(50, 60);
            lblEasyInfo.Name = "lblEasyInfo";
            lblEasyInfo.Size = new Size(154, 23);
            lblEasyInfo.TabIndex = 1;
            lblEasyInfo.Text = "12 Karten (6 Paare)";
            // 
            // btnStartEasy
            // 
            btnStartEasy.Font = new Font("Segoe UI", 10F);
            btnStartEasy.Location = new Point(55, 130);
            btnStartEasy.Name = "btnStartEasy";
            btnStartEasy.Size = new Size(120, 30);
            btnStartEasy.TabIndex = 2;
            btnStartEasy.Text = "▶ Spiel starten";
            btnStartEasy.Click += BtnStartEasy_Click;
            // 
            // panelMedium
            // 
            panelMedium.BackColor = Color.FromArgb(255, 250, 210);
            panelMedium.BorderStyle = BorderStyle.FixedSingle;
            panelMedium.Controls.Add(lblMedium);
            panelMedium.Controls.Add(lblMediumInfo);
            panelMedium.Controls.Add(btnStartMedium);
            panelMedium.Location = new Point(340, 180);
            panelMedium.Name = "panelMedium";
            panelMedium.Size = new Size(230, 200);
            panelMedium.TabIndex = 3;
            // 
            // lblMedium
            // 
            lblMedium.AutoSize = true;
            lblMedium.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblMedium.Location = new Point(80, 10);
            lblMedium.Name = "lblMedium";
            lblMedium.Size = new Size(82, 32);
            lblMedium.TabIndex = 0;
            lblMedium.Text = "Mittel";
            // 
            // lblMediumInfo
            // 
            lblMediumInfo.AutoSize = true;
            lblMediumInfo.Font = new Font("Segoe UI", 10F);
            lblMediumInfo.Location = new Point(50, 60);
            lblMediumInfo.Name = "lblMediumInfo";
            lblMediumInfo.Size = new Size(154, 23);
            lblMediumInfo.TabIndex = 1;
            lblMediumInfo.Text = "16 Karten (8 Paare)";
            // 
            // btnStartMedium
            // 
            btnStartMedium.Font = new Font("Segoe UI", 10F);
            btnStartMedium.Location = new Point(55, 130);
            btnStartMedium.Name = "btnStartMedium";
            btnStartMedium.Size = new Size(120, 30);
            btnStartMedium.TabIndex = 2;
            btnStartMedium.Text = "▶ Spiel starten";
            btnStartMedium.Click += BtnStartMedium_Click;
            // 
            // panelHard
            // 
            panelHard.BackColor = Color.FromArgb(255, 235, 235);
            panelHard.BorderStyle = BorderStyle.FixedSingle;
            panelHard.Controls.Add(lblHard);
            panelHard.Controls.Add(lblHardInfo);
            panelHard.Controls.Add(btnStartHard);
            panelHard.Location = new Point(610, 180);
            panelHard.Name = "panelHard";
            panelHard.Size = new Size(230, 200);
            panelHard.TabIndex = 4;
            // 
            // lblHard
            // 
            lblHard.AutoSize = true;
            lblHard.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblHard.Location = new Point(75, 10);
            lblHard.Name = "lblHard";
            lblHard.Size = new Size(95, 32);
            lblHard.TabIndex = 0;
            lblHard.Text = "Schwer";
            // 
            // lblHardInfo
            // 
            lblHardInfo.AutoSize = true;
            lblHardInfo.Font = new Font("Segoe UI", 10F);
            lblHardInfo.Location = new Point(40, 60);
            lblHardInfo.Name = "lblHardInfo";
            lblHardInfo.Size = new Size(163, 23);
            lblHardInfo.TabIndex = 1;
            lblHardInfo.Text = "24 Karten (12 Paare)";
            // 
            // btnStartHard
            // 
            btnStartHard.Font = new Font("Segoe UI", 10F);
            btnStartHard.Location = new Point(55, 130);
            btnStartHard.Name = "btnStartHard";
            btnStartHard.Size = new Size(120, 30);
            btnStartHard.TabIndex = 2;
            btnStartHard.Text = "▶ Spiel starten";
            btnStartHard.Click += BtnStartHard_Click;
            // 
            // FormMainMenu
            // 
            BackColor = Color.IndianRed;
            ClientSize = new Size(900, 600);
            Controls.Add(lblTitle);
            Controls.Add(lblSubtitle);
            Controls.Add(panelEasy);
            Controls.Add(panelMedium);
            Controls.Add(panelHard);
            Name = "FormMainMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Memory Spiel – Hauptmenü";
            panelEasy.ResumeLayout(false);
            panelEasy.PerformLayout();
            panelMedium.ResumeLayout(false);
            panelMedium.PerformLayout();
            panelHard.ResumeLayout(false);
            panelHard.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}