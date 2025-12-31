using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MoodDetector
{
    public partial class FormInput : Form
    {
    

        public FormInput()
        {
            InitializeComponent();

            // Populate favorite color options
            cmbColor.Items.AddRange(new string[]
            {
        "Red", "Blue", "Green", "Yellow", "Purple", "Black", "White", "Orange"
            });

            // TrackBar value change handler
            trackBarMood.ValueChanged += trackMoodLevel_ValueChanged;

        }

        private void trackMoodLevel_ValueChanged(object sender, EventArgs e)
        {
            label2.Text = $"Mood Level: {trackBarMood.Value}";
        }






        private void button1_Click(object sender, EventArgs e)
        {
            string favoriteColor = cmbColor.SelectedItem?.ToString() ?? "Mystery";
            int moodLevel = trackBarMood.Value;
            string dayDescription = txtDay.Text.Trim();

            string detectedMood = "";

            // Playful mood logic
            if (moodLevel >= 8)
                detectedMood = "Ecstatic";
            else if (moodLevel >= 5)
                detectedMood = "Chill";
            else
                detectedMood = "Sleepy";

            // Mix in randomness
            string[] possibleMoods = { "Confused", "Hungry but Hopeful", "Mischievous", "Zen", "Hyperactive" };
            Random rnd = new Random();
            if (rnd.Next(0, 2) == 0) // 50% chance to randomize mood
                detectedMood = possibleMoods[rnd.Next(possibleMoods.Length)];

            // Funny explanation
            string explanation = $"Your day feels like '{favoriteColor}', your vibe is {moodLevel}/10, and your thoughts say: \"{dayDescription}\".\n\nMood detected: {detectedMood}! 😄";

            // Show in messagebox or open ResultForm
            MessageBox.Show(explanation, "Mood Result", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Optionally open ResultForm:
            // ResultForm result = new ResultForm(detectedMood, explanation);
            // result.Show();
            // this.Hide();
        }

    }
}
