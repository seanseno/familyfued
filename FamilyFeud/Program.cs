using System;
using System.IO;
using System.Windows.Forms;

namespace FamilyFeud
{
    static class Program
    {
        public static frmContestantQA contestantForm;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string filePath = @"C:\Sean\FamilyFeud\Questions\default.txt";

            if (!File.Exists(filePath))
            {
                MessageBox.Show($"File not found: {filePath}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length < 2)
            {
                MessageBox.Show("File must have at least 1 question and 1 answer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string question = lines[0];
            string[] answers = new string[lines.Length - 1];
            Array.Copy(lines, 1, answers, 0, answers.Length);

            // Pick primary and secondary monitors
            Screen primaryScreen = Screen.PrimaryScreen;
            Screen secondaryScreen = Screen.AllScreens.FirstOrDefault(s => !s.Primary) ?? primaryScreen;

            // Contestant screen (secondary monitor, fullscreen)
            Program.contestantForm = new frmContestantQA(question, answers)
            {
                StartPosition = FormStartPosition.Manual,
                FormBorderStyle = FormBorderStyle.None,
                Bounds = secondaryScreen.Bounds
            };
            Program.contestantForm.Show();

            // Host screen (primary monitor)
            frmQA mainForm = new frmQA(question, answers)
            {
                StartPosition = FormStartPosition.Manual,
                Location = primaryScreen.Bounds.Location
            };
            Application.Run(mainForm);
        }
    }

}
