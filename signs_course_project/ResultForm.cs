using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace signs_course_project
{
    public partial class ResultsForm : Form
    {
        private Label lblCorrect;
        private Label lblWrong;
        private ListBox listBoxWrongWords;

        public ResultsForm(int correct, int wrong, List<string> wrongWords)
        {
            InitializeComponent();
            lblCorrect.Text = correct.ToString();
            lblWrong.Text = wrong.ToString();

            listBoxWrongWords.Items.Clear();
            foreach (string word in wrongWords)
            {
                listBoxWrongWords.Items.Add(word);
            }
        }

        private void InitializeComponent()
        {
            this.Size = new Size(300, 400);
            this.Text = "Результаты уровня:";
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            Label lblTitle = new Label
            {
                Text = "Уровень завершен!",
                Font = new Font("Arial", 14, FontStyle.Bold),
                Location = new Point(50, 20), // Changed from 80 to 50 (more left)
                Size = new Size(200, 25),
                TextAlign = ContentAlignment.MiddleLeft // Ensure left alignment
            };

            Label lblCorrectTitle = new Label
            {
                Text = "Правильные:",
                Location = new Point(20, 60),
                Size = new Size(100, 20)
            };
            lblCorrect = new Label
            {
                Text = "0",
                Location = new Point(130, 60),
                Size = new Size(50, 20)
            };

            Label lblWrongTitle = new Label
            {
                Text = "Неправильные:",
                Location = new Point(20, 90),
                Size = new Size(100, 20)
            };
            lblWrong = new Label
            {
                Text = "0",
                Location = new Point(130, 90),
                Size = new Size(50, 20)
            };

            Label lblWrongWordsTitle = new Label
            {
                Text = "Неправильные слова:",
                Location = new Point(20, 120),
                Size = new Size(150, 20)
            };
            listBoxWrongWords = new ListBox
            {
                Location = new Point(20, 150),
                Size = new Size(240, 150)
            };

            Button btnClose = new Button
            {
                Text = "Закрыть",
                Location = new Point(110, 320),
                Size = new Size(75, 30)
            };
            btnClose.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                lblTitle, lblCorrectTitle, lblCorrect, lblWrongTitle, lblWrong,
                lblWrongWordsTitle, listBoxWrongWords, btnClose
            });
        }
    }
}