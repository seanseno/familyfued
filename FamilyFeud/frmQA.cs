using System;
using System.Drawing;
using System.Windows.Forms;
using WMPLib;

namespace FamilyFeud
{
    public partial class frmQA : Form
    {
        private int labelsPerColumn = 4;
        private int answerLabelWidth = 500;
        private int answerLabelHeight = 50;
        private string currentQuestion;
        private string[] answers;
        private int count = 0;
        public frmQA(string question, string[] answers)
        {
            InitializeComponent();
            this.BackColor = Color.DarkSlateBlue;
            this.currentQuestion = question;
            this.answers = answers;

            // Create question label
            CreateCenteredQuestionLabel(currentQuestion);

            // Create answer buttons dynamically based on answers length
            CreateAnswerButtons(answers, Program.contestantForm);

            // Handle resize to center buttons
            this.Resize += (s, e) => CenterAnswerButtons();
        }

        private Label lblQuestion;
        private Button[] answerButtons;

        private void CreateCenteredQuestionLabel(string question)
        {
            lblQuestion = new Label
            {
                AutoSize = false,
                Text = question,
                ForeColor = Color.White,
                BackColor = Color.DarkBlue,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 80,
                Dock = DockStyle.Top,
                Padding = new Padding(0, 20, 0, 10)
            };
            this.Controls.Add(lblQuestion);
        }

        private void CreateAnswerButtons(string[] answers, frmContestantQA contestantForm)
        {
            int totalAnswers = answers.Length;
            answerButtons = new Button[totalAnswers];

            for (int i = 0; i < totalAnswers; i++)
            {
                Button btn = new Button
                {
                    Width = answerLabelWidth,
                    Height = answerLabelHeight,
                    Text = answers[i],
                    ForeColor = Color.Black,
                    BackColor = Color.LightYellow,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat
                };
                btn.FlatAppearance.BorderSize = 0;

                int index = i; // capture for lambda
                btn.Click += (s, e) =>
                {
                    // Reveal answer on contestant screen
                    PlaySound("correct.mp3");
                    Program.contestantForm.UpdateAnswer(index, btn.Text);

                    // Highlight clicked button
                    btn.BackColor = Color.Gray;
                    btn.ForeColor = Color.White;
                    btn.Enabled = false;
                };

                answerButtons[i] = btn;
                this.Controls.Add(btn);
            }

            CenterAnswerButtons(); // initial centering
        }

        private void CenterAnswerButtons()
        {
            if (answerButtons == null || answerButtons.Length == 0) return;

            int totalAnswers = answerButtons.Length;
            int totalColumns = (int)Math.Ceiling((double)totalAnswers / labelsPerColumn);
            int totalRows = Math.Min(labelsPerColumn, totalAnswers);

            int totalGridWidth = totalColumns * answerLabelWidth;
            int horizontalGap = (this.ClientSize.Width - totalGridWidth) / (totalColumns + 1);

            int availableHeight = this.ClientSize.Height - lblQuestion.Height;
            int totalGridHeight = totalRows * answerLabelHeight;
            int verticalGap = (availableHeight - totalGridHeight) / (totalRows + 1);

            for (int i = 0; i < totalAnswers; i++)
            {
                int col = i / labelsPerColumn;
                int row = i % labelsPerColumn;

                int x = horizontalGap + col * (answerLabelWidth + horizontalGap);
                int y = lblQuestion.Height + verticalGap + row * (answerLabelHeight + verticalGap);

                answerButtons[i].Location = new Point(x, y);
            }
        }

        private void btnWrong_Click(object sender, EventArgs e)
        {
            PlaySound("wrong.mp3");
            count++;
            Program.contestantForm.ShowWrongEffect(count);
        }
        private void PlaySound(string fileName)
        {
            string soundPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sounds", fileName);

            if (File.Exists(soundPath))
            {
                WindowsMediaPlayer player = new WindowsMediaPlayer();
                player.URL = soundPath;
                player.settings.volume = 100;
                player.controls.play();
            }
            else
            {
                MessageBox.Show($"Sound file not found:\n{soundPath}", "Missing Sound", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLoadQuestion_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Text Files|*.txt";
                ofd.Title = "Select Question File";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = ofd.FileName;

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

                    // Update frmQA question label
                    lblQuestion.Text = question;

                    // Reset all buttons
                    foreach (var btn in answerButtons)
                    {
                        this.Controls.Remove(btn);
                        btn.Dispose();
                    }

                    // Create new buttons
                    CreateAnswerButtons(answers, Program.contestantForm);

                    // Update contestant form
                    Program.contestantForm.UpdateQuestionAndAnswers(question, answers);
                }
            }
        }
    }
}
