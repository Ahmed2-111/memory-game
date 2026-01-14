namespace Memory_Game.Forms
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.CheckBox chkSoundEnabled;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblSound;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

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
            chkSoundEnabled = new System.Windows.Forms.CheckBox();
            cmbCategory = new System.Windows.Forms.ComboBox();
            lblSound = new System.Windows.Forms.Label();
            lblCategory = new System.Windows.Forms.Label();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblSound
            // 
            lblSound.AutoSize = true;
            lblSound.Location = new System.Drawing.Point(30, 30);
            lblSound.Name = "lblSound";
            lblSound.Size = new System.Drawing.Size(115, 20);
            lblSound.Text = "Sound aktivieren";
            // 
            // chkSoundEnabled
            // 
            chkSoundEnabled.Location = new System.Drawing.Point(200, 28);
            chkSoundEnabled.Name = "chkSoundEnabled";
            chkSoundEnabled.Size = new System.Drawing.Size(20, 24);
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Location = new System.Drawing.Point(30, 80);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new System.Drawing.Size(145, 20);
            lblCategory.Text = "Bild-Kategorie";
            // 
            // cmbCategory
            // 
            cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbCategory.Location = new System.Drawing.Point(200, 77);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new System.Drawing.Size(180, 28);
            // 
            // btnSave
            // 
            btnSave.Location = new System.Drawing.Point(200, 130);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(80, 30);
            btnSave.Text = "Speichern";
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new System.Drawing.Point(300, 130);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(80, 30);
            btnCancel.Text = "Abbrechen";
            btnCancel.Click += btnCancel_Click;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(420, 200);
            Controls.Add(lblSound);
            Controls.Add(chkSoundEnabled);
            Controls.Add(lblCategory);
            Controls.Add(cmbCategory);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SettingsForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Einstellungen";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
