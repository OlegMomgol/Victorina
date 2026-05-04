using System;
using System.Windows.Forms;

namespace QuizFinal
{
    public partial class Form1 : Form
    {
        string[] questions = new string[]
        {
            "Столица России?",
            "2 + 2 × 2 = ?",
            "Сколько дней в неделе?",
            "Какого цвета трава?",
            "Кто написал 'Евгений Онегин'?"
        };

        string[][] options = new string[][]
        {
            new string[] { "Москва", "Санкт-Петербург", "Новосибирск", "Казань" },
            new string[] { "6", "8", "4", "2" },
            new string[] { "5", "6", "7", "8" },
            new string[] { "Красная", "Синяя", "Зелёная", "Жёлтая" },
            new string[] { "Лермонтов", "Пушкин", "Толстой", "Достоевский" }
        };

        int[] correctAnswers = new int[] { 0, 0, 2, 2, 1 };

        int currentQuestion = 0;
        int score = 0;

        public Form1()
        {
            InitializeComponent();
            ShowQuestion();
        }

        void ShowQuestion()
        {
            if (currentQuestion >= questions.Length)
            {
                ShowResult();
                return;
            }

            questionLabel.Text = questions[currentQuestion];

            radioButton1.Text = options[currentQuestion][0];
            radioButton2.Text = options[currentQuestion][1];
            radioButton3.Text = options[currentQuestion][2];
            radioButton4.Text = options[currentQuestion][3];

            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            radioButton4.Checked = false;

            progressBar1.Maximum = questions.Length;
            progressBar1.Value = currentQuestion;
            progressLabel.Text = "Вопрос " + (currentQuestion + 1) + " из " + questions.Length;

            if (currentQuestion == questions.Length - 1)
                this.nextButton.Text = "Результат";
            else
                this.nextButton.Text = "Далее";
        }

        void CheckAndSaveAnswer()
        {
            int selected = -1;
            if (radioButton1.Checked) selected = 0;
            else if (radioButton2.Checked) selected = 1;
            else if (radioButton3.Checked) selected = 2;
            else if (radioButton4.Checked) selected = 3;

            if (selected == correctAnswers[currentQuestion])
                score++;
        }

        private void nextButton_Click(object sender, EventArgs e)
        {
            if (!radioButton1.Checked && !radioButton2.Checked &&
                !radioButton3.Checked && !radioButton4.Checked)
            {
                MessageBox.Show("Выбери ответ!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CheckAndSaveAnswer();
            currentQuestion++;
            ShowQuestion();
        }

        void ShowResult()
        {
            MessageBox.Show("Правильных ответов: " + score + " из " + questions.Length,
                "Результат!", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult result = MessageBox.Show("Начать заново?", "Викторина",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                currentQuestion = 0;
                score = 0;
                ShowQuestion();
            }
            else
            {
                Close();
            }
        }
    }
}