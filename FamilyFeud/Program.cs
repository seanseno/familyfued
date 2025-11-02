using System;
using System.IO;
using System.Linq;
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

            string question;
            string[] answers;

            if (!File.Exists(filePath))
            {
                // If file doesn't exist, use fallback data
                question = "No question file found!";
                answers = new string[] { "Please create the question file.", "Default answer 1", "Default answer 2" };
            }
            else
            {
                string[] lines = File.ReadAllLines(filePath);
                if (lines.Length < 2)
                {
                    question = lines.Length > 0 ? lines[0] : "Missing question text!";
                    answers = new string[] { "Missing answers in file!" };
                }
                else
                {
                    question = lines[0];
                    answers = new string[lines.Length - 1];
                    Array.Copy(lines, 1, answers, 0, answers.Length);
                }
            }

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
