using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Tund7
{
    public partial class Form2 : Form
    {
        enum Difficulty { Easy, Medium, Hard }

        Difficulty currentDifficulty = Difficulty.Medium;
        Random random = new Random();

        Label[] leftLabels, rightLabels, signLabels, equalsLabels;
        NumericUpDown[] resultInputs;
        Button startButton, nextButton;
        ProgressBar progressBar;
        System.Windows.Forms.Timer timer;
        ComboBox sectionBox;
        Label sectionTitle;

        int sectionCount = 1;
        int currentSection = 1;
        int timeLeft;
        bool quizRunning = false;
        bool isPaused = false;

        List<MathProblem[]> sections = new();

        struct MathProblem
        {
            public int Left;
            public int Right;
            public char Op;
            public int Answer;
            public int Correct;
        }

        public Form2()
        {
            InitializeComponent();
            InitUI();
        }

        private void InitUI()
        {
            Width = 480;  // Увеличил ширину формы для размещения элементов
            Height = 500;
            Text = "Matemaatika viktoriin";
            BackColor = Color.White;
            Font = new Font("Segoe UI", 12F);

            leftLabels = new Label[4];
            rightLabels = new Label[4];
            signLabels = new Label[4];
            equalsLabels = new Label[4];
            resultInputs = new NumericUpDown[4];

            int top = 50;
            for (int i = 0; i < 4; i++)
            {
                leftLabels[i] = MakeLabel(50, top, "?");
                signLabels[i] = MakeLabel(110, top, "+");
                rightLabels[i] = MakeLabel(150, top, "?");
                equalsLabels[i] = MakeLabel(200, top, "=");
                resultInputs[i] = MakeNumeric(230, top);
                top += 50;

                Controls.Add(leftLabels[i]);
                Controls.Add(signLabels[i]);
                Controls.Add(rightLabels[i]);
                Controls.Add(equalsLabels[i]);
                Controls.Add(resultInputs[i]);
            }

            sectionTitle = new Label
            {
                Text = "Sektsioon 0 / 0",
                Location = new Point(50, 260),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold)
            };
            Controls.Add(sectionTitle);

            sectionBox = new ComboBox
            {
                Location = new Point(sectionTitle.Right + 10, 260), // Комбобокс справа от заголовка секции
                Width = 60,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            for (int i = 1; i <= 5; i++) sectionBox.Items.Add(i);
            sectionBox.SelectedIndex = 0;
            Controls.Add(sectionBox);

            startButton = new Button
            {
                Text = "Alusta viktoriini",
                Size = new Size(150, 35),
                Location = new Point(sectionBox.Right + 15, 255), // Справа от комбобокса с отступом
                BackColor = Color.DodgerBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            startButton.Click += StartButton_Click;
            Controls.Add(startButton);

            nextButton = new Button
            {
                Text = "Järgmine ➜",
                Size = new Size(150, 35),
                Location = new Point(230, 300),
                Enabled = false,
                BackColor = Color.LightGray
            };
            nextButton.Click += NextButton_Click;
            Controls.Add(nextButton);

            progressBar = new ProgressBar
            {
                Location = new Point(50, 350),
                Size = new Size(380, 25), // Ширина увеличена под новую ширину формы
                Maximum = 60,
                Value = 60
            };
            Controls.Add(progressBar);

            timer = new System.Windows.Forms.Timer { Interval = 1000 };
            timer.Tick += Timer_Tick;

            SetAnswerInputsEnabled(false);
        }

        private Label MakeLabel(int x, int y, string text) => new()
        {
            Text = text,
            Location = new Point(x, y),
            AutoSize = true,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold)
        };

        private NumericUpDown MakeNumeric(int x, int y) => new()
        {
            Location = new Point(x, y),
            Size = new Size(70, 30),
            Maximum = 1000,
            TextAlign = HorizontalAlignment.Center,
            Font = new Font("Segoe UI", 12F)
        };

        private void StartButton_Click(object sender, EventArgs e)
        {
            sectionCount = (int)sectionBox.SelectedItem;
            currentSection = 1;
            sections.Clear();

            startButton.Enabled = false;
            nextButton.Enabled = true;
            sectionBox.Enabled = false;
            quizRunning = true;
            SetAnswerInputsEnabled(true);

            timeLeft = 30 * sectionCount;
            progressBar.Maximum = timeLeft;
            progressBar.Value = timeLeft;

            GenerateSections();
            LoadSection(currentSection);
            timer.Start();
        }

        private void GenerateSections()
        {
            sections.Clear();
            for (int s = 0; s < sectionCount; s++)
            {
                var problems = new MathProblem[4];
                for (int i = 0; i < 4; i++)
                {
                    char op = "+-×"[random.Next(0, 3)];
                    int left = op == '×' ? random.Next(1, 11) : random.Next(1, 51);
                    int right = op == '×' ? random.Next(1, 11) : random.Next(1, 51);
                    int correct = op switch
                    {
                        '+' => left + right,
                        '-' => left - right,
                        '×' => left * right,
                        _ => 0
                    };
                    problems[i] = new MathProblem { Left = left, Right = right, Op = op, Correct = correct };
                }
                sections.Add(problems);
            }
        }

        private void LoadSection(int index)
        {
            if (index < 1 || index > sections.Count) return;
            var problems = sections[index - 1];
            for (int i = 0; i < 4; i++)
            {
                leftLabels[i].Text = problems[i].Left.ToString();
                rightLabels[i].Text = problems[i].Right.ToString();
                signLabels[i].Text = problems[i].Op.ToString();
                resultInputs[i].Value = 0;
            }
            sectionTitle.Text = $"Sektsioon {currentSection} / {sectionCount}";
        }

        private void NextButton_Click(object sender, EventArgs e)
        {
            SaveCurrentSection();
            currentSection++;
            if (currentSection <= sectionCount)
                LoadSection(currentSection);
            else
                EndQuiz();
        }

        private void SaveCurrentSection()
        {
            if (currentSection < 1 || currentSection > sections.Count) return;
            var problems = sections[currentSection - 1];
            for (int i = 0; i < 4; i++)
            {
                problems[i].Answer = (int)resultInputs[i].Value;
            }
            sections[currentSection - 1] = problems;
        }

        private void EndQuiz()
        {
            quizRunning = false;
            timer.Stop();
            startButton.Enabled = true;
            nextButton.Enabled = false;
            sectionBox.Enabled = true;
            SetAnswerInputsEnabled(false);

            int total = 0, correct = 0;
            var report = new System.Text.StringBuilder();
            foreach (var sec in sections)
            {
                foreach (var p in sec)
                {
                    total++;
                    if (p.Answer == p.Correct) correct++;
                }
            }
            report.AppendLine($"Õigeid vastuseid: {correct}/{total}");
            MessageBox.Show(report.ToString(), "Tulemused");
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!quizRunning) return;
            if (timeLeft > 0)
            {
                timeLeft--;
                progressBar.Value = timeLeft;
            }
            else
            {
                timer.Stop();
                EndQuiz();
            }
        }

        private void SetAnswerInputsEnabled(bool enabled)
        {
            foreach (var n in resultInputs) n.Enabled = enabled;
        }
    }
}
