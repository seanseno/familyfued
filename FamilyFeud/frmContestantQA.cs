using System;
using System.Drawing;
using System.Windows.Forms;
using System.Media;

namespace FamilyFeud
{
    public partial class frmContestantQA : Form
    {
        private Label[] answerLabels;
        private int labelsPerColumn = 4;
        private int answerLabelWidth = 500;
        private int answerLabelHeight = 50;
        private string currentQuestion;
        private int strikeCount = 0;
        private const int maxStrikes = 3;

        public frmContestantQA(string question, string[] answers)
        {
            InitializeComponent();
            this.BackColor = Color.DarkSlateBlue;
            this.currentQuestion = question;

            // Create question label
            CreateCenteredQuestionLabel(currentQuestion);

            // Create answer labels dynamically based on file
            CreateAnswerGrid(answers);

            // Keep grid centered on resize
            this.Resize += (s, e) => CenterAnswerGrid();
        }

        private Label lblQuestion;

        private void CreateCenteredQuestionLabel(string question)
        {
            lblQuestion = new Label
            {
                AutoSize = false,
                Text = question,
                ForeColor = Color.White,
                BackColor = Color.DarkBlue,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 80,
                Dock = DockStyle.Top,
                Padding = new Padding(0, 20, 0, 10)
            };
            this.Controls.Add(lblQuestion);
        }

        private void CreateAnswerGrid(string[] answers)
        {
            int totalAnswers = answers.Length;
            answerLabels = new Label[totalAnswers];

            for (int i = 0; i < totalAnswers; i++)
            {
                Label lblAnswer = new Label
                {
                    Width = answerLabelWidth,
                    Height = answerLabelHeight,
                    Text = $"{i + 1}. ", // show number initially
                    ForeColor = Color.Black,
                    BackColor = Color.LightYellow,
                    Font = new Font("Segoe UI", 12, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft,
                    BorderStyle = BorderStyle.FixedSingle,
                    Padding = new Padding(10, 5, 5, 5),
                    AutoSize = false
                };
                answerLabels[i] = lblAnswer;
                this.Controls.Add(lblAnswer);
            }

            CenterAnswerGrid();
        }

        private void CenterAnswerGrid()
        {
            if (answerLabels == null || answerLabels.Length == 0) return;

            int totalAnswers = answerLabels.Length;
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

                answerLabels[i].Location = new Point(x, y);
            }
        }

        public void UpdateAnswer(int index, string text)
        {
            if (index >= 0 && index < answerLabels.Length)
            {
                Action update = () =>
                {
                    Label lbl = answerLabels[index];
                    lbl.Text = $"{index + 1}. {text}";

                    // Blink green effect
                    System.Windows.Forms.Timer blinkTimer = new System.Windows.Forms.Timer();
                    int blinkCount = 0;
                    int maxBlinks = 6; // 3 cycles
                    Color originalColor = lbl.BackColor;
                    Color blinkColor = Color.LimeGreen;

                    blinkTimer.Interval = 300;
                    blinkTimer.Tick += (s, e) =>
                    {
                        lbl.BackColor = lbl.BackColor == originalColor ? blinkColor : originalColor;
                        blinkCount++;
                        if (blinkCount >= maxBlinks)
                        {
                            blinkTimer.Stop();
                            lbl.BackColor = Color.LimeGreen;
                        }
                    };
                    blinkTimer.Start();
                };

                if (this.InvokeRequired)
                    this.Invoke(update);
                else
                    update();
            }
        }

        public void ShowStrike()
        {
            strikeCount++;
            if (strikeCount > maxStrikes) strikeCount = maxStrikes;

            string strikesText = new string('X', strikeCount);
            SystemSounds.Beep.Play();

            Label lblStrike = new Label
            {
                Text = strikesText,
                Font = new Font("Segoe UI", 150, FontStyle.Bold),
                ForeColor = Color.Red,
                BackColor = Color.Transparent,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblStrike.Location = new Point(
                (this.ClientSize.Width - lblStrike.Width) / 2,
                (this.ClientSize.Height - lblStrike.Height) / 2
            );

            this.Controls.Add(lblStrike);
            lblStrike.BringToFront();

            System.Windows.Forms.Timer blinkTimer = new System.Windows.Forms.Timer();
            int blinkCount = 0;
            int maxBlinks = 6;
            blinkTimer.Interval = 250;
            blinkTimer.Tick += (s, e) =>
            {
                lblStrike.Visible = !lblStrike.Visible;
                blinkCount++;
                if (blinkCount >= maxBlinks)
                {
                    blinkTimer.Stop();
                    lblStrike.Visible = true;

                    System.Windows.Forms.Timer removeTimer = new System.Windows.Forms.Timer();
                    removeTimer.Interval = 500;
                    removeTimer.Tick += (s2, e2) =>
                    {
                        removeTimer.Stop();
                        this.Controls.Remove(lblStrike);
                        lblStrike.Dispose();
                    };
                    removeTimer.Start();
                }
            };
            blinkTimer.Start();
        }

        public void ResetStrikes()
        {
            strikeCount = 0;
        }
        public void ShowWrongEffect(int count)
        {
            // Save the original question text and style
            string originalText = lblQuestion.Text;
            Color originalColor = lblQuestion.ForeColor;
            Font originalFont = lblQuestion.Font;

            // Change to big red X
            if(count==1)
                lblQuestion.Text = "X";
            if (count == 2)
                lblQuestion.Text = "XX";
            if (count == 3)
                lblQuestion.Text = "XXX";

            lblQuestion.ForeColor = Color.Red;
            lblQuestion.Font = new Font(lblQuestion.Font.FontFamily, 35, FontStyle.Bold);
            //lblQuestion.TextAlign = ContentAlignment.MiddleCenter;

            // Force refresh so the X appears immediately
            lblQuestion.Refresh();

            // Timer to restore after 2 seconds
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer.Interval = 2000; // 2 seconds
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                // Restore original question text and style
                lblQuestion.Text = originalText;
                lblQuestion.ForeColor = originalColor;
                lblQuestion.Font = originalFont;
                lblQuestion.Refresh();
            };
            timer.Start();
        }
        public void UpdateQuestionAndAnswers(string question, string[] answers)
        {
            // Update question
            lblQuestion.Text = question;

            // Remove old answer labels
            if (answerLabels != null)
            {
                foreach (var lbl in answerLabels)
                {
                    this.Controls.Remove(lbl);
                    lbl.Dispose();
                }
            }

            // Create new answer grid
            CreateAnswerGrid(answers);
        }
    }
}
