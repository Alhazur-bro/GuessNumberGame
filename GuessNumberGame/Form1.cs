using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
namespace GuessNumberGame
{
    public partial class Form1 : Form
    {
        private int secretNumber;
        private int attempts;
        private int maxAttempts;
        private int minNumber = 1;
        private int maxNumber = 100;
        private Random random = new Random();
        private List<string> history = new List<string>();
        public Form1()
        {
           InitializeComponent();
            comboBoxDifficulty.SelectedIndex = 1;
            buttonCheck.Click += buttonCheck_Click;
            buttonRestart.Click += buttonRestart_Click;
            buttonStart.Click += ButtonStart_Click;
            comboBoxDifficulty.SelectedIndexChanged += ComboBoxDifficulty_SelectedIndexChanged;
            buttonCheck.Enabled = false;
            textBoxInput.Enabled = false;
            labelMessage.Text = "Выбери уровень сложности и нажми 'Старт игры'.";
            UpdateAttemptsDisplay();
        }
        private void ComboBoxDifficulty_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isCustom = comboBoxDifficulty.SelectedIndex == 4;

            labelCustomMin.Visible = isCustom;
            labelCustomMax.Visible = isCustom;
            textBoxMin.Visible = isCustom;
            textBoxMax.Visible = isCustom;
            labelAttemptsLimit.Visible = isCustom;
            textBoxMaxAttempts.Visible = isCustom;
            labelRange.Visible = isCustom;

            if (isCustom)
            {
                textBoxMin.Text = "1";
                textBoxMax.Text = "100";
                textBoxMaxAttempts.Text = "0";
            }
        }
        private void SetDifficultySettings(int difficultyIndex)
        {
            switch (difficultyIndex)
            {
                case 0:
                    minNumber = 1;
                    maxNumber = 50;
                    maxAttempts = 0;
                    break;
                case 1:
                    minNumber = 1;
                    maxNumber = 100;
                    maxAttempts = 15;
                    break;
                case 2:
                    minNumber = 1;
                    maxNumber = 500;
                    maxAttempts = 10;
                    break;
                case 3:
                    minNumber = 1;
                    maxNumber = 1000;
                    maxAttempts = 7;
                    break;
                case 4:
                    if (!int.TryParse(textBoxMin.Text, out minNumber) ||
                        !int.TryParse(textBoxMax.Text, out maxNumber))
                    {
                        MessageBox.Show("Введите корректные значения диапазона!", "Ошибка");
                        return;
                    }
                    if (!int.TryParse(textBoxMaxAttempts.Text, out maxAttempts))
                        maxAttempts = 0;
                    break;
            }
            if (minNumber >= maxNumber)
            {
                MessageBox.Show("Минимальное число должно быть меньше максимального!", "Ошибка диапазона");
                return;
            }
            if (minNumber < 1) minNumber = 1;
        }
        private void StartNewGame()
        {
            secretNumber = random.Next(minNumber, maxNumber + 1);
            attempts = 0;
            string attemptsInfo = maxAttempts > 0 ? $"Максимум попыток: {maxAttempts}" : "Без ограничения попыток";
            labelMessage.Text = $"Я загадал число от {minNumber} до {maxNumber}. {attemptsInfo}";
            UpdateAttemptsDisplay();
            textBoxInput.Text = "";
            textBoxInput.Enabled = true;
            buttonCheck.Enabled = true;
            buttonStart.Enabled = false;
        }
        private void UpdateAttemptsDisplay()
        {
            if (maxAttempts > 0)
            {
                labelAttempts.Text = $"Попыток: {attempts} из {maxAttempts}";
                labelAttempts.ForeColor = attempts >= maxAttempts * 0.8 ? Color.OrangeRed : Color.FromArgb(0, 200, 255);
            }
            else
            {
                labelAttempts.Text = $"Попыток: {attempts}";
                labelAttempts.ForeColor = Color.FromArgb(0, 200, 255);
            }
        }
        private void ButtonStart_Click(object sender, EventArgs e)
        {
            try
            {
                SetDifficultySettings(comboBoxDifficulty.SelectedIndex);
                StartNewGame();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при запуске игры: {ex.Message}", "Ошибка");
            }
        }
        private void buttonCheck_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textBoxInput.Text))
                {
                    MessageBox.Show("Введите число!", "Ошибка");
                    return;
                }

                int userNumber = int.Parse(textBoxInput.Text);

                if (userNumber < minNumber || userNumber > maxNumber)
                {
                    MessageBox.Show($"Число должно быть от {minNumber} до {maxNumber}!", "Ошибка диапазона");
                    return;
                }

                attempts++;
                UpdateAttemptsDisplay();

                if (maxAttempts > 0 && attempts >= maxAttempts && userNumber != secretNumber)
                {
                    labelMessage.Text = $"Игра окончена! Число было: {secretNumber}\nВыберите уровень сложности и нажмите 'Старт игры'.";
                    textBoxInput.Enabled = false;
                    buttonCheck.Enabled = false;
                    buttonStart.Enabled = true;

                    string record = $"❌ ПРОИГРЫШ — Число {secretNumber} ({minNumber}-{maxNumber}) — {attempts} попыток";
                    history.Add(record);
                    listBoxHistory.Items.Add(record);

                    return;
                }

                if (userNumber < secretNumber)
                    labelMessage.Text = "Моё число больше!";
                else if (userNumber > secretNumber)
                    labelMessage.Text = "Моё число меньше!";
                else
                {
                    labelMessage.Text = $"🎉 Ты угадал число {secretNumber} за {attempts} попыток!\nВыберите уровень сложности и нажмите 'Старт игры'.";
                    textBoxInput.Enabled = false;
                    buttonCheck.Enabled = false;
                    buttonStart.Enabled = true;

                    string record = $"✅ ПОБЕДА — Число {secretNumber} ({minNumber}-{maxNumber}) — {attempts} попыток";
                    history.Add(record);
                    listBoxHistory.Items.Add(record);
                }
            }
            catch
            {
                MessageBox.Show("Введите целое число!", "Ошибка ввода");
            }
        }
        private void buttonRestart_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }
    }
}