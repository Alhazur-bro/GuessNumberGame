namespace GuessNumberGame
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            buttonCheck = new Button();
            buttonRestart = new Button();
            buttonStart = new Button();
            labelMessage = new Label();
            textBoxInput = new TextBox();
            labelAttempts = new Label();
            textBoxMin = new TextBox();
            textBoxMax = new TextBox();
            labelRange = new Label();
            listBoxHistory = new ListBox();
            comboBoxDifficulty = new ComboBox();
            labelDifficulty = new Label();
            labelCustomMin = new Label();
            labelCustomMax = new Label();
            labelAttemptsLimit = new Label();
            textBoxMaxAttempts = new TextBox();
            SuspendLayout();
            // 
            // buttonCheck
            // 
            buttonCheck.BackColor = Color.FromArgb(0, 200, 255);
            buttonCheck.FlatStyle = FlatStyle.Flat;
            buttonCheck.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonCheck.ForeColor = Color.White;
            buttonCheck.Location = new Point(300, 168);
            buttonCheck.Name = "buttonCheck";
            buttonCheck.Size = new Size(120, 40);
            buttonCheck.TabIndex = 5;
            buttonCheck.Text = "✅ Проверить";
            buttonCheck.UseVisualStyleBackColor = false;
            // 
            // buttonRestart
            // 
            buttonRestart.BackColor = Color.FromArgb(255, 80, 100);
            buttonRestart.FlatStyle = FlatStyle.Flat;
            buttonRestart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonRestart.ForeColor = Color.White;
            buttonRestart.Location = new Point(430, 168);
            buttonRestart.Name = "buttonRestart";
            buttonRestart.Size = new Size(120, 40);
            buttonRestart.TabIndex = 6;
            buttonRestart.Text = "🔁 Заново";
            buttonRestart.UseVisualStyleBackColor = false;
            // 
            // buttonStart
            // 
            buttonStart.BackColor = Color.FromArgb(0, 180, 255);
            buttonStart.FlatAppearance.BorderSize = 0;
            buttonStart.FlatStyle = FlatStyle.Flat;
            buttonStart.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonStart.ForeColor = Color.White;
            buttonStart.Location = new Point(300, 113);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(250, 40);
            buttonStart.TabIndex = 3;
            buttonStart.Text = "🚀 Старт игры";
            buttonStart.UseVisualStyleBackColor = false;
            buttonStart.Click += ButtonStart_Click;
            // 
            // labelMessage
            // 
            labelMessage.AutoSize = true;
            labelMessage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelMessage.ForeColor = Color.FromArgb(0, 255, 180);
            labelMessage.Location = new Point(30, 211);
            labelMessage.Name = "labelMessage";
            labelMessage.Size = new Size(336, 23);
            labelMessage.TabIndex = 7;
            labelMessage.Text = "Введите число и нажмите 'Проверить'";
            // 
            // textBoxInput
            // 
            textBoxInput.BackColor = Color.FromArgb(28, 28, 45);
            textBoxInput.BorderStyle = BorderStyle.FixedSingle;
            textBoxInput.Font = new Font("Segoe UI", 11F);
            textBoxInput.ForeColor = Color.FromArgb(0, 255, 200);
            textBoxInput.Location = new Point(30, 176);
            textBoxInput.Name = "textBoxInput";
            textBoxInput.PlaceholderText = "Введите число";
            textBoxInput.Size = new Size(250, 32);
            textBoxInput.TabIndex = 4;
            textBoxInput.TextAlign = HorizontalAlignment.Center;
            // 
            // labelAttempts
            // 
            labelAttempts.AutoSize = true;
            labelAttempts.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelAttempts.ForeColor = Color.FromArgb(0, 200, 255);
            labelAttempts.Location = new Point(30, 271);
            labelAttempts.Name = "labelAttempts";
            labelAttempts.Size = new Size(106, 23);
            labelAttempts.TabIndex = 8;
            labelAttempts.Text = "Попыток: 0";
            // 
            // textBoxMin
            // 
            textBoxMin.BackColor = Color.FromArgb(28, 28, 45);
            textBoxMin.BorderStyle = BorderStyle.FixedSingle;
            textBoxMin.Font = new Font("Segoe UI", 10F);
            textBoxMin.ForeColor = Color.FromArgb(0, 255, 200);
            textBoxMin.Location = new Point(30, 140);
            textBoxMin.Name = "textBoxMin";
            textBoxMin.PlaceholderText = "От";
            textBoxMin.Size = new Size(80, 30);
            textBoxMin.TabIndex = 1;
            textBoxMin.TextAlign = HorizontalAlignment.Center;
            textBoxMin.Visible = false;
            // 
            // textBoxMax
            // 
            textBoxMax.BackColor = Color.FromArgb(28, 28, 45);
            textBoxMax.BorderStyle = BorderStyle.FixedSingle;
            textBoxMax.Font = new Font("Segoe UI", 10F);
            textBoxMax.ForeColor = Color.FromArgb(0, 255, 200);
            textBoxMax.Location = new Point(120, 140);
            textBoxMax.Name = "textBoxMax";
            textBoxMax.PlaceholderText = "До";
            textBoxMax.Size = new Size(80, 30);
            textBoxMax.TabIndex = 2;
            textBoxMax.TextAlign = HorizontalAlignment.Center;
            textBoxMax.Visible = false;
            // 
            // labelRange
            // 
            labelRange.AutoSize = true;
            labelRange.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelRange.ForeColor = Color.FromArgb(0, 200, 255);
            labelRange.Location = new Point(30, 75);
            labelRange.Name = "labelRange";
            labelRange.Size = new Size(245, 25);
            labelRange.TabIndex = 0;
            labelRange.Text = "Введите диапазон чисел:";
            labelRange.Visible = false;
            // 
            // listBoxHistory
            // 
            listBoxHistory.BackColor = Color.FromArgb(25, 25, 40);
            listBoxHistory.BorderStyle = BorderStyle.FixedSingle;
            listBoxHistory.Font = new Font("Consolas", 9F);
            listBoxHistory.ForeColor = Color.FromArgb(0, 255, 220);
            listBoxHistory.FormattingEnabled = true;
            listBoxHistory.ItemHeight = 18;
            listBoxHistory.Location = new Point(30, 308);
            listBoxHistory.Name = "listBoxHistory";
            listBoxHistory.Size = new Size(520, 164);
            listBoxHistory.TabIndex = 9;
            // 
            // comboBoxDifficulty
            // 
            comboBoxDifficulty.BackColor = Color.FromArgb(28, 28, 45);
            comboBoxDifficulty.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDifficulty.FlatStyle = FlatStyle.Flat;
            comboBoxDifficulty.Font = new Font("Segoe UI", 10F);
            comboBoxDifficulty.ForeColor = Color.FromArgb(0, 255, 200);
            comboBoxDifficulty.FormattingEnabled = true;
            comboBoxDifficulty.Items.AddRange(new object[] { "Легкий (1-50, без ограничений)", "Средний (1-100, до 15 попыток)", "Сложный (1-500, до 10 попыток)", "Эксперт (1-1000, до 7 попыток)", "Пользовательский" });
            comboBoxDifficulty.Location = new Point(30, 41);
            comboBoxDifficulty.Name = "comboBoxDifficulty";
            comboBoxDifficulty.Size = new Size(520, 31);
            comboBoxDifficulty.TabIndex = 10;
            // 
            // labelDifficulty
            // 
            labelDifficulty.AutoSize = true;
            labelDifficulty.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelDifficulty.ForeColor = Color.FromArgb(0, 200, 255);
            labelDifficulty.Location = new Point(30, 5);
            labelDifficulty.Name = "labelDifficulty";
            labelDifficulty.Size = new Size(203, 25);
            labelDifficulty.TabIndex = 11;
            labelDifficulty.Text = "Уровень сложности:";
            // 
            // labelCustomMin
            // 
            labelCustomMin.AutoSize = true;
            labelCustomMin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelCustomMin.ForeColor = Color.FromArgb(0, 200, 255);
            labelCustomMin.Location = new Point(30, 113);
            labelCustomMin.Name = "labelCustomMin";
            labelCustomMin.Size = new Size(31, 20);
            labelCustomMin.TabIndex = 12;
            labelCustomMin.Text = "От:";
            labelCustomMin.Visible = false;
            // 
            // labelCustomMax
            // 
            labelCustomMax.AutoSize = true;
            labelCustomMax.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelCustomMax.ForeColor = Color.FromArgb(0, 200, 255);
            labelCustomMax.Location = new Point(120, 113);
            labelCustomMax.Name = "labelCustomMax";
            labelCustomMax.Size = new Size(34, 20);
            labelCustomMax.TabIndex = 13;
            labelCustomMax.Text = "До:";
            labelCustomMax.Visible = false;
            // 
            // labelAttemptsLimit
            // 
            labelAttemptsLimit.AutoSize = true;
            labelAttemptsLimit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelAttemptsLimit.ForeColor = Color.FromArgb(0, 200, 255);
            labelAttemptsLimit.Location = new Point(211, 79);
            labelAttemptsLimit.Name = "labelAttemptsLimit";
            labelAttemptsLimit.Size = new Size(128, 20);
            labelAttemptsLimit.TabIndex = 14;
            labelAttemptsLimit.Text = "Лимит попыток:";
            labelAttemptsLimit.Visible = false;
            // 
            // textBoxMaxAttempts
            // 
            textBoxMaxAttempts.BackColor = Color.FromArgb(28, 28, 45);
            textBoxMaxAttempts.BorderStyle = BorderStyle.FixedSingle;
            textBoxMaxAttempts.Font = new Font("Segoe UI", 10F);
            textBoxMaxAttempts.ForeColor = Color.FromArgb(0, 255, 200);
            textBoxMaxAttempts.Location = new Point(360, 77);
            textBoxMaxAttempts.Name = "textBoxMaxAttempts";
            textBoxMaxAttempts.PlaceholderText = "0 = без лимита";
            textBoxMaxAttempts.Size = new Size(100, 30);
            textBoxMaxAttempts.TabIndex = 15;
            textBoxMaxAttempts.TextAlign = HorizontalAlignment.Center;
            textBoxMaxAttempts.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(18, 18, 30);
            ClientSize = new Size(580, 484);
            Controls.Add(textBoxMaxAttempts);
            Controls.Add(labelAttemptsLimit);
            Controls.Add(labelCustomMax);
            Controls.Add(labelCustomMin);
            Controls.Add(labelDifficulty);
            Controls.Add(comboBoxDifficulty);
            Controls.Add(labelRange);
            Controls.Add(textBoxMin);
            Controls.Add(textBoxMax);
            Controls.Add(buttonStart);
            Controls.Add(textBoxInput);
            Controls.Add(buttonCheck);
            Controls.Add(buttonRestart);
            Controls.Add(labelMessage);
            Controls.Add(labelAttempts);
            Controls.Add(listBoxHistory);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.WhiteSmoke;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "🎮 Угадай число - Игра";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCheck;
        private Button buttonRestart;
        private Button buttonStart;
        private Label labelMessage;
        private TextBox textBoxInput;
        private Label labelAttempts;
        private TextBox textBoxMin;
        private TextBox textBoxMax;
        private Label labelRange;
        private ListBox listBoxHistory;
        private ComboBox comboBoxDifficulty;
        private Label labelDifficulty;
        private Label labelCustomMin;
        private Label labelCustomMax;
        private Label labelAttemptsLimit;
        private TextBox textBoxMaxAttempts;
    }
}