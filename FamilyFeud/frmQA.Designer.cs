namespace FamilyFeud
{
    partial class frmQA
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnWrong = new Button();
            btnLoadQuestion = new Button();
            SuspendLayout();
            // 
            // btnWrong
            // 
            btnWrong.Location = new Point(12, 653);
            btnWrong.Name = "btnWrong";
            btnWrong.Size = new Size(83, 37);
            btnWrong.TabIndex = 0;
            btnWrong.Text = "Wrong";
            btnWrong.UseVisualStyleBackColor = true;
            btnWrong.Click += btnWrong_Click;
            // 
            // btnLoadQuestion
            // 
            btnLoadQuestion.Location = new Point(101, 653);
            btnLoadQuestion.Name = "btnLoadQuestion";
            btnLoadQuestion.Size = new Size(108, 37);
            btnLoadQuestion.TabIndex = 1;
            btnLoadQuestion.Text = "Load Question";
            btnLoadQuestion.UseVisualStyleBackColor = true;
            btnLoadQuestion.Click += btnLoadQuestion_Click;
            // 
            // frmQA
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1059, 719);
            Controls.Add(btnLoadQuestion);
            Controls.Add(btnWrong);
            Name = "frmQA";
            Text = "frmQA";
            ResumeLayout(false);
        }

        #endregion

        private Button btnWrong;
        private Button btnLoadQuestion;
    }
}