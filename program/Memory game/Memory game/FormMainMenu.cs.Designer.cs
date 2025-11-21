namespace Memory_Spiel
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
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();

            this.panelEasy = new Panel();
            this.panelMedium = new Panel();
            this.panelHard = new Panel();

            this.btnStartEasy = new Button();
            this.btnStartMedium = new Button();
            this.btnStartHard = new Button();

            this.lblEasy = new Label();
            this.lblMedium = new Label();
            this.lblHard = new Label();

            this.lblEasyInfo = new Label();
            this.lblMediumInfo = new Label();
            this.lblHardInfo = new Label();

            // 
            // FormMainMenu
            // 
            this.BackColor = Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Memory Spiel – Hauptmenü";

            // Title
            lblTitle.Text = "🎮 Memory Spiel";
            lblTitle.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(250, 40);

            lblSubtitle.Text = "Finde alle Kartenpaare und trainiere dein Gedächtnis!";
            lblSubtitle.Font = new Font("Segoe UI", 12);
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(260, 100);

            // EASY PANEL
            panelEasy.BackColor = Color.FromArgb(240, 255, 240);
            panelEasy.Size = new Size(230, 200);
            panelEasy.Location = new Point(70, 180);
            panelEasy.BorderStyle = BorderStyle.FixedSingle;

            lblEasy.Text = "Einfach";
            lblEasy.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblEasy.Location = new Point(70, 10);
            lblEasy.AutoSize = true;

            lblEasyInfo.Text = "4x3 Karten (6 Paare)";
            lblEasyInfo.Font = new Font("Segoe UI", 10);
            lblEasyInfo.Location = new Point(50, 60);
            lblEasyInfo.AutoSize = true;

            btnStartEasy.Text = "▶ Spiel starten";
            btnStartEasy.Font = new Font("Segoe UI", 10);
            btnStartEasy.Location = new Point(55, 130);
            btnStartEasy.Size = new Size(120, 30);
            btnStartEasy.Click += BtnStartEasy_Click;

            panelEasy.Controls.Add(lblEasy);
            panelEasy.Controls.Add(lblEasyInfo);
            panelEasy.Controls.Add(btnStartEasy);

            // MEDIUM PANEL
            panelMedium.BackColor = Color.FromArgb(255, 250, 210);
            panelMedium.Size = new Size(230, 200);
            panelMedium.Location = new Point(340, 180);
            panelMedium.BorderStyle = BorderStyle.FixedSingle;

            lblMedium.Text = "Mittel";
            lblMedium.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblMedium.Location = new Point(80, 10);
            lblMedium.AutoSize = true;

            lblMediumInfo.Text = "4x4 Karten (8 Paare)";
            lblMediumInfo.Font = new Font("Segoe UI", 10);
            lblMediumInfo.Location = new Point(50, 60);
            lblMediumInfo.AutoSize = true;

            btnStartMedium.Text = "▶ Spiel starten";
            btnStartMedium.Font = new Font("Segoe UI", 10);
            btnStartMedium.Location = new Point(55, 130);
            btnStartMedium.Size = new Size(120, 30);
            btnStartMedium.Click += BtnStartMedium_Click;

            panelMedium.Controls.Add(lblMedium);
            panelMedium.Controls.Add(lblMediumInfo);
            panelMedium.Controls.Add(btnStartMedium);

            // HARD PANEL
            panelHard.BackColor = Color.FromArgb(255, 235, 235);
            panelHard.Size = new Size(230, 200);
            panelHard.Location = new Point(610, 180);
            panelHard.BorderStyle = BorderStyle.FixedSingle;

            lblHard.Text = "Schwer";
            lblHard.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblHard.Location = new Point(75, 10);
            lblHard.AutoSize = true;

            lblHardInfo.Text = "6x4 Karten (12 Paare)";
            lblHardInfo.Font = new Font("Segoe UI", 10);
            lblHardInfo.Location = new Point(40, 60);
            lblHardInfo.AutoSize = true;

            btnStartHard.Text = "▶ Spiel starten";
            btnStartHard.Font = new Font("Segoe UI", 10);
            btnStartHard.Location = new Point(55, 130);
            btnStartHard.Size = new Size(120, 30);
            btnStartHard.Click += BtnStartHard_Click;

            panelHard.Controls.Add(lblHard);
            panelHard.Controls.Add(lblHardInfo);
            panelHard.Controls.Add(btnStartHard);

            // Add items to Form
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSubtitle);
            this.Controls.Add(panelEasy);
            this.Controls.Add(panelMedium);
            this.Controls.Add(panelHard);

            this.ResumeLayout(false);
        }
    }
}
