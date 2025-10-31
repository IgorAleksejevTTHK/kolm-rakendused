using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.IO;

namespace Tund7
{
    public partial class Form3 : Form
    {
        TableLayoutPanel tableLayout;
        PictureBox firstClicked = null;
        PictureBox secondClicked = null;
        bool inputLocked = false;
        Random random = new Random();
        System.Windows.Forms.Timer revealTimer, colorTimer;
        MenuStrip menuStrip;
        ToolStripMenuItem gameMenu, addIconsItem, levelMenu, level4x4, level6x6;
        string iconDir = @"../../../ikoonid";
        Label timeLabel;
        System.Windows.Forms.Timer gameTimer;
        int timeLeft = 60;
        int successStreak = 0;
        int failStreak = 0;
        private int gridSize = 0; // Начинаем с 0 - уровень не выбран
        private int totalPairs;

        public Form3()
        {
            InitializeMyComponent();
            ShowLevelSelection();
        }

        private void InitializeMyComponent()
        {
            SuspendLayout();
            ClientSize = new Size(550, 620);
            Name = "Form3";
            Text = "Kooste mäng";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
        }

        private void ShowLevelSelection()
        {
            // Очищаем форму
            Controls.Clear();

            // Создаем панель для выбора уровня
            Panel selectionPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.LightSteelBlue
            };

            Label titleLabel = new Label
            {
                Text = "Vali mängu tase",
                Font = new Font("Segoe UI", 18F, FontStyle.Bold),
                ForeColor = Color.DarkBlue,
                AutoSize = true,
                TextAlign = ContentAlignment.MiddleCenter
            };
            titleLabel.Location = new Point((Width - titleLabel.Width) / 2, 80);

            // Кнопки выбора уровня
            Button btn4x4 = CreateLevelButton("4x4 (Lihtne) - 60 sek", 180);
            Button btn6x6 = CreateLevelButton("6x6 (Raske) - 90 sek", 260);

            btn4x4.Click += (s, e) => StartGame(4);
            btn6x6.Click += (s, e) => StartGame(6);

            selectionPanel.Controls.Add(titleLabel);
            selectionPanel.Controls.Add(btn4x4);
            selectionPanel.Controls.Add(btn6x6);

            Controls.Add(selectionPanel);
        }

        private Button CreateLevelButton(string text, int top)
        {
            return new Button
            {
                Text = text,
                Font = new Font("Segoe UI", 14F, FontStyle.Regular),
                Size = new Size(250, 50),
                Location = new Point((Width - 250) / 2, top),
                BackColor = Color.CornflowerBlue,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
        }

        private void StartGame(int level)
        {
            gridSize = level;
            totalPairs = gridSize * gridSize / 2;

            // Устанавливаем время в зависимости от уровня
            timeLeft = (level == 6) ? 90 : 60; // 90 секунд для 6x6, 60 для 4x4

            // Очищаем форму и инициализируем игровой UI
            Controls.Clear();
            InitUI();
        }

        private void InitUI()
        {
            // Меню
            menuStrip = new MenuStrip();

            gameMenu = new ToolStripMenuItem("Mäng");
            addIconsItem = new ToolStripMenuItem("Lisa ikoone...");
            addIconsItem.Click += AddIconsItem_Click;

            ToolStripMenuItem newGameItem = new ToolStripMenuItem("Uus mäng");
            newGameItem.Click += (s, e) => ShowLevelSelection();

            gameMenu.DropDownItems.Add(newGameItem);
            gameMenu.DropDownItems.Add(addIconsItem);

            levelMenu = new ToolStripMenuItem("Tase");
            level4x4 = new ToolStripMenuItem("4x4 (60 sek)", null, LevelSelected);
            level6x6 = new ToolStripMenuItem("6x6 (90 sek)", null, LevelSelected);
            levelMenu.DropDownItems.Add(level4x4);
            levelMenu.DropDownItems.Add(level6x6);
            menuStrip.Items.Add(gameMenu);
            menuStrip.Items.Add(levelMenu);

            MainMenuStrip = menuStrip;
            Controls.Add(menuStrip);

            // Таймер
            gameTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            gameTimer.Tick += GameTimer_Tick;

            // Label для времени
            timeLabel = new Label
            {
                Text = $"Aeg: {timeLeft} s",
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.Black,
                BackColor = Color.LightSteelBlue,
                Dock = DockStyle.Bottom,
                Height = 35,
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(timeLabel);

            // Инициализация таблицы
            InitTableLayout();

            // Таймеры
            revealTimer = new System.Windows.Forms.Timer { Interval = 750 };
            revealTimer.Tick += RevealTimer_Tick;

            colorTimer = new System.Windows.Forms.Timer { Interval = 500 };
            colorTimer.Tick += ColorTimer_Tick;

            // Запускаем игру
            if (!AssignIconsToSquares())
            {
                // Если не удалось загрузить иконки, возвращаемся к выбору уровня
                ShowLevelSelection();
                return;
            }
            gameTimer.Start();
        }

        private void InitTableLayout()
        {
            tableLayout = new TableLayoutPanel
            {
                RowCount = gridSize,
                ColumnCount = gridSize,
                Dock = DockStyle.Fill,
                BackColor = Color.CornflowerBlue,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset
            };

            // Очищаем стили
            tableLayout.RowStyles.Clear();
            tableLayout.ColumnStyles.Clear();

            for (int i = 0; i < gridSize; i++)
            {
                tableLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / gridSize));
                tableLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / gridSize));
            }

            // Очищаем контролы
            tableLayout.Controls.Clear();

            for (int i = 0; i < gridSize; i++)
            {
                for (int j = 0; j < gridSize; j++)
                {
                    PictureBox pic = new PictureBox
                    {
                        Dock = DockStyle.Fill,
                        BackColor = Color.CornflowerBlue,
                        SizeMode = PictureBoxSizeMode.CenterImage,
                        Margin = new Padding(5),
                        Tag = null
                    };
                    pic.Click += Picture_Click;
                    tableLayout.Controls.Add(pic, j, i);
                }
            }

            // Добавляем таблицу обратно на форму
            Controls.Add(tableLayout);
            tableLayout.BringToFront();
        }

        // Выбор уровня из меню
        private void LevelSelected(object sender, EventArgs e)
        {
            if (sender == level4x4)
                ChangeLevel(4);
            else if (sender == level6x6)
                ChangeLevel(6);
        }

        // Смена уровня во время игры
        private void ChangeLevel(int level)
        {
            gridSize = level;
            totalPairs = gridSize * gridSize / 2;

            // Устанавливаем время в зависимости от уровня
            timeLeft = (level == 6) ? 120 : 60; // 90 секунд для 6x6, 60 для 4x4

            // Останавливаем таймер
            gameTimer.Stop();

            // Очищаем текущую таблицу
            if (tableLayout != null)
            {
                Controls.Remove(tableLayout);
                tableLayout.Dispose();
            }

            // Пересоздаем UI
            InitTableLayout();
            if (!AssignIconsToSquares())
            {
                // Если не удалось загрузить иконки, возвращаемся к выбору уровня
                ShowLevelSelection();
                return;
            }

            // Сбрасываем таймер
            timeLabel.Text = $"Aeg: {timeLeft} s";
            inputLocked = false;
            gameTimer.Start();
        }

        // Заполнение иконками - возвращает false если не удалось
        private bool AssignIconsToSquares()
        {
            // Создаем директорию если её нет
            if (!Directory.Exists(iconDir))
            {
                Directory.CreateDirectory(iconDir);
            }

            var files = Directory.GetFiles(iconDir, "*.png").ToList();

            // Проверяем, есть ли достаточно иконок для выбранного уровня
            if (files.Count < totalPairs)
            {
                int requiredPairs = totalPairs;
                int availablePairs = files.Count;

                MessageBox.Show($"Kaust 'ikoonid' peab sisaldama vähemalt {requiredPairs} PNG-faili!\nPraegu on {availablePairs} faili.\n\nPalun lisa rohkem ikoone või vali madalam tase.",
                    "Viga", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Обрезаем иконки, чтобы их было достаточно для пар
            var iconFiles = files.Take(totalPairs).ToList();

            // Создаем пары - дублируем иконки
            var pairedIcons = new List<string>();
            pairedIcons.AddRange(iconFiles); // оригиналы
            pairedIcons.AddRange(iconFiles); // копии для пар

            // Перемешиваем
            pairedIcons = pairedIcons.OrderBy(_ => random.Next()).ToList();

            // Проверяем, что у нас достаточно иконок для всех ячеек
            int totalCells = gridSize * gridSize;
            if (pairedIcons.Count < totalCells)
            {
                MessageBox.Show($"Viga: pole piisavalt ikoone! Vaja: {totalCells}, Saadaval: {pairedIcons.Count}",
                    "Viga", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Заполняем ячейки сетки
            int index = 0;
            foreach (Control c in tableLayout.Controls)
            {
                if (c is PictureBox box)
                {
                    if (index < pairedIcons.Count)
                    {
                        box.Image = null;
                        box.BackColor = Color.CornflowerBlue;
                        box.Tag = pairedIcons[index];
                        box.Enabled = true;
                        index++;
                    }
                    else
                    {
                        // Если иконок не хватает, отключаем ячейку
                        box.Image = null;
                        box.BackColor = Color.Gray;
                        box.Tag = null;
                        box.Enabled = false;
                    }
                }
            }

            firstClicked = null;
            secondClicked = null;
            inputLocked = false;
            successStreak = 0;
            failStreak = 0;

            return true;
        }

        // Обработка клика на иконку
        private void Picture_Click(object sender, EventArgs e)
        {
            if (inputLocked)
                return;

            PictureBox clicked = sender as PictureBox;
            if (clicked == null || clicked.Tag == null)
                return;

            if (clicked.Image != null)
                return;

            // Проверяем существование файла
            string filePath = clicked.Tag.ToString();
            if (!File.Exists(filePath))
            {
                MessageBox.Show($"Pildifaili ei leitud: {Path.GetFileName(filePath)}");
                return;
            }

            clicked.BackColor = Color.Yellow;

            try
            {
                using (var original = Image.FromFile(filePath))
                {
                    int newWidth = (int)(clicked.Width * 0.8);
                    int newHeight = (int)(clicked.Height * 0.8);
                    Bitmap scaled = new Bitmap(original, new Size(newWidth, newHeight));
                    clicked.Image = scaled;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Pildi laadimine ebaõnnestus: {ex.Message}");
                return;
            }

            if (firstClicked == null)
            {
                firstClicked = clicked;
                return;
            }

            if (secondClicked == null)
            {
                secondClicked = clicked;
                inputLocked = true;
                colorTimer.Start();
            }
        }

        // Добавление иконок
        private void AddIconsItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Title = "Vali pildifailid (.png)";
                dlg.Filter = "PNG failid (*.png)|*.png";
                dlg.Multiselect = true;

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    foreach (string file in dlg.FileNames)
                    {
                        try
                        {
                            string dest = Path.Combine(iconDir, Path.GetFileName(file));
                            File.Copy(file, dest, true);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Faili ei saanud kopeerida:\n{file}\n{ex.Message}",
                                "Viga", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                    MessageBox.Show("Ikoonid on lisatud!\nUued pildid kasutatakse järgmises mängus.",
                        "Valmis", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // Таймер игры
        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;
                timeLabel.Text = $"Aeg: {timeLeft} s";
            }
            else
            {
                gameTimer.Stop();
                inputLocked = true;
                DialogResult res = MessageBox.Show(
                    "Aeg läbi!\nKas soovid uut mängu?",
                    "Mäng läbi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);
                if (res == DialogResult.Yes)
                {
                    ShowLevelSelection();
                }
                else
                {
                    Close();
                }
            }
        }

        // Проверка совпадений
        private void RevealTimer_Tick(object sender, EventArgs e)
        {
            revealTimer.Stop();

            if (firstClicked != null)
            {
                firstClicked.ForeColor = firstClicked.BackColor;
                firstClicked.Text = string.Empty;
            }

            if (secondClicked != null)
            {
                secondClicked.ForeColor = secondClicked.BackColor;
                secondClicked.Text = string.Empty;
            }

            firstClicked = null;
            secondClicked = null;
            inputLocked = false;
        }

        // Таймер для скрытия иконок, если они не совпали
        private void ColorTimer_Tick(object sender, EventArgs e)
        {
            colorTimer.Stop();

            if (firstClicked == null || secondClicked == null)
            {
                inputLocked = false;
                return;
            }

            bool match = Path.GetFileName(firstClicked.Tag.ToString()) ==
                         Path.GetFileName(secondClicked.Tag.ToString());

            if (match)
            {
                firstClicked.BackColor = Color.LightGreen;
                secondClicked.BackColor = Color.LightGreen;
                firstClicked.Enabled = false;
                secondClicked.Enabled = false;

                successStreak++;
                failStreak = 0;

                if (successStreak >= 2)
                {
                    timeLeft += 4;
                    successStreak = 0;
                    if (timeLeft > 99) timeLeft = 99;
                    timeLabel.Text = $"Aeg: {timeLeft} s (+4)";
                }

                var t = new System.Windows.Forms.Timer { Interval = 500 };
                t.Tick += (_, _) =>
                {
                    t.Stop();

                    firstClicked = null;
                    secondClicked = null;
                    inputLocked = false;
                    CheckForWinner();
                };
                t.Start();
            }
            else
            {
                firstClicked.BackColor = Color.LightCoral;
                secondClicked.BackColor = Color.LightCoral;
                failStreak++;
                successStreak = 0;

                if (failStreak >= 2)
                {
                    timeLeft -= 2;
                    if (timeLeft < 0) timeLeft = 0;
                    failStreak = 0;
                    timeLabel.Text = $"Aeg: {timeLeft} s (-2)";
                }

                var t = new System.Windows.Forms.Timer { Interval = 500 };
                t.Tick += (_, _) =>
                {
                    t.Stop();

                    firstClicked.Image = null;
                    secondClicked.Image = null;
                    firstClicked.BackColor = Color.CornflowerBlue;
                    secondClicked.BackColor = Color.CornflowerBlue;
                    firstClicked = null;
                    secondClicked = null;

                    inputLocked = false;
                };
                t.Start();
            }
        }

        private void CheckForWinner()
        {
            // Проверяем, остались ли ещё активные карточки
            foreach (Control c in tableLayout.Controls)
            {
                if (c is PictureBox box && box.Enabled)
                    return; // ещё есть незакрытые пары
            }

            // Все пары найдены - останавливаем таймер
            gameTimer.Stop();
            inputLocked = true;

            DialogResult res = MessageBox.Show(
                "🎉 Suurepärane! Kõik paarid leitud!\nKas soovid uut mängu?",
                "Võit!",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (res == DialogResult.Yes)
            {
                ShowLevelSelection();
            }
            else
            {
                Close();
            }
        }
    }
}