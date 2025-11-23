namespace Memory_game.Forms
{
    partial class FormLogin
    {
        private System.ComponentModel.IContainer components = null;

        private Panel panelBackground;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Button btnLogin;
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
            lblSubtitle = new Label();
            lblUsername = new Label();
            txtUsername = new TextBox();
            btnLogin = new Button();
            panelBackground.SuspendLayout();
            SuspendLayout();
            // 
            // panelBackground
            // 
            panelBackground.BackColor = Color.Black;
            panelBackground.BorderStyle = BorderStyle.FixedSingle;
            panelBackground.Controls.Add(lblTitle);
            panelBackground.Controls.Add(lblSubtitle);
            panelBackground.Controls.Add(lblUsername);
            panelBackground.Controls.Add(txtUsername);
            panelBackground.Controls.Add(btnLogin);
            panelBackground.Location = new Point(-4, 1);
            panelBackground.Name = "panelBackground";
            panelBackground.Size = new Size(498, 453);
            panelBackground.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = SystemColors.ControlLightLight;
            lblTitle.Location = new Point(53, 54);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(328, 50);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "🎮 Memory Spiel";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 11F);
            lblSubtitle.ForeColor = SystemColors.ControlLightLight;
            lblSubtitle.Location = new Point(121, 146);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(174, 25);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Bitte melde dich an";
            lblSubtitle.Click += lblSubtitle_Click;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.ForeColor = SystemColors.ControlLightLight;
            lblUsername.Location = new Point(67, 251);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(125, 23);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Benutzername:";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 12F);
            txtUsername.Location = new Point(67, 277);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(300, 34);
            txtUsername.TabIndex = 3;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(72, 133, 237);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(67, 353);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(300, 40);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // FormLogin
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(488, 453);
            Controls.Add(panelBackground);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Memory Spiel – Login";
            panelBackground.ResumeLayout(false);
            panelBackground.PerformLayout();
            ResumeLayout(false);
        }
    }
}