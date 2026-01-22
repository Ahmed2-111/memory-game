namespace Memory_Game.Forms
{
    partial class FormMainMenu
    {
        private System.ComponentModel.IContainer components = null;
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMainMenu));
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
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            btnSettings = new Button();
            btnShowStatistics_Click = new Button();
            panelEasy.SuspendLayout();
            panelMedium.SuspendLayout();
            panelHard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            SuspendLayout();
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.BackColor = Color.Ivory;
            lblSubtitle.Font = new Font("Showcard Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubtitle.Location = new Point(152, 334);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(653, 26);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Finde alle Kartenpaare und trainiere dein Gedächtnis!";
            lblSubtitle.Click += lblSubtitle_Click;
            // 
            // panelEasy
            // 
            panelEasy.BackColor = Color.MediumSeaGreen;
            panelEasy.BorderStyle = BorderStyle.FixedSingle;
            panelEasy.Controls.Add(lblEasy);
            panelEasy.Controls.Add(lblEasyInfo);
            panelEasy.Controls.Add(btnStartEasy);
            panelEasy.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelEasy.Location = new Point(70, 375);
            panelEasy.Name = "panelEasy";
            panelEasy.Size = new Size(230, 200);
            panelEasy.TabIndex = 2;
            panelEasy.Paint += panelEasy_Paint;
            // 
            // lblEasy
            // 
            lblEasy.AutoSize = true;
            lblEasy.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEasy.Location = new Point(55, 11);
            lblEasy.Name = "lblEasy";
            lblEasy.Size = new Size(93, 24);
            lblEasy.TabIndex = 0;
            lblEasy.Text = "Einfach";
            // 
            // lblEasyInfo
            // 
            lblEasyInfo.AutoSize = true;
            lblEasyInfo.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEasyInfo.Location = new Point(21, 62);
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
            panelMedium.BackColor = Color.PaleGoldenrod;
            panelMedium.BorderStyle = BorderStyle.FixedSingle;
            panelMedium.Controls.Add(lblMedium);
            panelMedium.Controls.Add(lblMediumInfo);
            panelMedium.Controls.Add(btnStartMedium);
            panelMedium.Font = new Font("Showcard Gothic", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            panelMedium.Location = new Point(340, 375);
            panelMedium.Name = "panelMedium";
            panelMedium.Size = new Size(230, 200);
            panelMedium.TabIndex = 3;
            // 
            // lblMedium
            // 
            lblMedium.AutoSize = true;
            lblMedium.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblMedium.Location = new Point(80, 10);
            lblMedium.Name = "lblMedium";
            lblMedium.Size = new Size(81, 24);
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
            panelHard.BackColor = Color.OrangeRed;
            panelHard.BorderStyle = BorderStyle.FixedSingle;
            panelHard.Controls.Add(lblHard);
            panelHard.Controls.Add(lblHardInfo);
            panelHard.Controls.Add(btnStartHard);
            panelHard.Location = new Point(610, 374);
            panelHard.Name = "panelHard";
            panelHard.Size = new Size(230, 200);
            panelHard.TabIndex = 4;
            // 
            // lblHard
            // 
            lblHard.AutoSize = true;
            lblHard.Font = new Font("Stencil", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHard.Location = new Point(75, 10);
            lblHard.Name = "lblHard";
            lblHard.Size = new Size(90, 24);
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
            // pictureBox1
            // 
            pictureBox1.Location = new Point(-2, -2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(904, 617);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.login_background_with_logo;
            pictureBox2.Location = new Point(-2, -2);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(904, 711);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 6;
            pictureBox2.TabStop = false;
            // 
            // btnSettings
            // 
            btnSettings.BackColor = Color.White;
            btnSettings.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSettings.Image = (Image)resources.GetObject("btnSettings.Image");
            btnSettings.ImageAlign = ContentAlignment.MiddleLeft;
            btnSettings.Location = new Point(503, 634);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(337, 47);
            btnSettings.TabIndex = 7;
            btnSettings.Text = "Einstellungen";
            btnSettings.UseVisualStyleBackColor = false;
            btnSettings.Click += btnSettings_Click;
            // 
            // btnShowStatistics_Click
            // 
            btnShowStatistics_Click.BackColor = Color.White;
            btnShowStatistics_Click.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnShowStatistics_Click.Image = (Image)resources.GetObject("btnShowStatistics_Click.Image");
            btnShowStatistics_Click.ImageAlign = ContentAlignment.MiddleLeft;
            btnShowStatistics_Click.Location = new Point(103, 634);
            btnShowStatistics_Click.Name = "btnShowStatistics_Click";
            btnShowStatistics_Click.Size = new Size(337, 47);
            btnShowStatistics_Click.TabIndex = 8;
            btnShowStatistics_Click.Text = "Spielstatistik anzeigen";
            btnShowStatistics_Click.UseVisualStyleBackColor = false;
            btnShowStatistics_Click.Click += button1_Click_1;
            // 
            // FormMainMenu
            // 
            BackColor = Color.IndianRed;
            ClientSize = new Size(900, 707);
            Controls.Add(btnShowStatistics_Click);
            Controls.Add(btnSettings);
            Controls.Add(panelHard);
            Controls.Add(panelMedium);
            Controls.Add(panelEasy);
            Controls.Add(lblSubtitle);
            Controls.Add(pictureBox2);
            Controls.Add(pictureBox1);
            Name = "FormMainMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Memory Spiel – Hauptmenü";
            Load += FormMainMenu_Load;
            panelEasy.ResumeLayout(false);
            panelEasy.PerformLayout();
            panelMedium.ResumeLayout(false);
            panelMedium.PerformLayout();
            panelHard.ResumeLayout(false);
            panelHard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button btnSettings;
        private Button btnShowStatistics_Click;
    }
}