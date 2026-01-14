using Memory_Game.Logic;
using System;
using System.Windows.Forms;

namespace Memory_Game.Forms
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
        {
            InitializeComponent();
            LoadSettings();
        }

        // ---------------- EINSTELLUNGEN LADEN ----------------
        private void LoadSettings()
        {
            chkSoundEnabled.Checked = SettingsManager.SoundEnabled;

            cmbCategory.Items.Clear();
            cmbCategory.Items.AddRange(new string[]
            {
                "Tiere",
                "Früchte",
                "Gemüse",
                "Fahrzeuge"
            });

            cmbCategory.SelectedItem = SettingsManager.ImageCategory;
        }

        // ---------------- SPEICHERN ----------------
        private void btnSave_Click(object sender, EventArgs e)
        {
            SettingsManager.SoundEnabled = chkSoundEnabled.Checked;

            if (cmbCategory.SelectedItem != null)
                SettingsManager.ImageCategory = cmbCategory.SelectedItem.ToString()!;

            SoundManager.PlayButtonClick();
            MessageBox.Show("Einstellungen gespeichert!", "Info");

            Close();
        }

        // ---------------- ABBRECHEN ----------------
        private void btnCancel_Click(object sender, EventArgs e)
        {
            SoundManager.PlayButtonClick();
            Close();
        }
    }
}
