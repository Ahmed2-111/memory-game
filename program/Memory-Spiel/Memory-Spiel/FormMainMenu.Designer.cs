using System.Windows.Forms;

namespace Memory_Spiel
{
    partial class FormMainMenu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private ComboBox cmbDifficulty;
        private ComboBox cmbTheme;
        private Button btnStart;

        private void InitializeComponent()
        {
            cmbDifficulty = new ComboBox();
            cmbTheme = new ComboBox();
            btnStart = new Button();
            SuspendLayout();
            // 
            // cmbDifficulty
            // 
            cmbDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDifficulty.Items.AddRange(new object[] { "Einfach", "Mittel", "Schwer" });
            cmbDifficulty.Location = new Point(365, 85);
            cmbDifficulty.Margin = new Padding(3, 4, 3, 4);
            cmbDifficulty.Name = "cmbDifficulty";
            cmbDifficulty.Size = new Size(138, 28);
            cmbDifficulty.TabIndex = 0;
            // 
            // cmbTheme
            // 
            cmbTheme.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTheme.Items.AddRange(new object[] { "Früchte", "Emoji", "Tiere" });
            cmbTheme.Location = new Point(365, 146);
            cmbTheme.Margin = new Padding(3, 4, 3, 4);
            cmbTheme.Name = "cmbTheme";
            cmbTheme.Size = new Size(138, 28);
            cmbTheme.TabIndex = 1;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(186, 119);
            btnStart.Margin = new Padding(3, 4, 3, 4);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(86, 31);
            btnStart.TabIndex = 2;
            btnStart.Text = "Start";
            btnStart.Click += btnStart_Click;
            // 
            // FormMainMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 400);
            Controls.Add(cmbDifficulty);
            Controls.Add(cmbTheme);
            Controls.Add(btnStart);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormMainMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Memory Spiel – Hauptmenü";
            ResumeLayout(false);
        }
    }
}
