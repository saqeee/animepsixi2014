
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Shared;
using Shared.DTO;

namespace EsportsForms
{
    /// <summary>
    /// Пассивное представление для сравнения двух команд по выбранной карте
    /// </summary>
    public partial class Form1 : Form, IForm1View
    {
        /// <summary>
        /// Возникает при выборе первой команды
        /// </summary>
        public event Action<string?>? TeamASelectionChangedEvent;

        /// <summary>
        /// Возникает при выборе второй команды
        /// </summary>
        public event Action<string?>? TeamBSelectionChangedEvent;

        /// <summary>
        /// Возникает при запросе сравнения команд
        /// </summary>
        public event Action<string, string, string>? CompareRequestedEvent;

        /// <summary>
        /// Создает форму сравнения команд
        /// </summary>
        public Form1()
        {
            InitializeComponent();
            StyleControls();
        }

        private void StyleControls()
        {
            this.BackColor = Color.FromArgb(24, 24, 37);

            pictureBoxA.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxB.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxA.BackColor = Color.White;
            pictureBoxB.BackColor = Color.White;
            pictureBoxA.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxB.BorderStyle = BorderStyle.FixedSingle;

            lblStatsA.TextAlign = ContentAlignment.TopLeft;
            lblStatsA.Font = new Font("Consolas", 10, FontStyle.Bold);
            lblStatsA.AutoSize = false;
            lblStatsA.Size = new Size(pictureBoxA.Width + 20, 120);
            lblStatsA.Location = new Point(pictureBoxA.Left, pictureBoxA.Bottom + 10);
            lblStatsA.BackColor = Color.Transparent;

            lblStatsB.TextAlign = ContentAlignment.TopRight;
            lblStatsB.Font = new Font("Consolas", 10, FontStyle.Bold);
            lblStatsB.AutoSize = false;
            lblStatsB.Size = new Size(pictureBoxB.Width + 20, 120);
            lblStatsB.Location = new Point(pictureBoxB.Right - lblStatsB.Width, pictureBoxB.Bottom + 10);
            lblStatsB.BackColor = Color.Transparent;

            lblResult.TextAlign = ContentAlignment.MiddleCenter;
            lblResult.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblResult.AutoSize = false;
            lblResult.Size = new Size(280, 120);
            lblResult.Location = new Point(
                (this.ClientSize.Width - lblResult.Width) / 2,
                pictureBoxA.Bottom + 10
            );
            lblResult.BackColor = Color.Transparent;
        }

        /// <summary>
        /// Отображает список команд
        /// </summary>
        public void ShowTeams(List<TeamDTO> teams)
        {
            comboBoxTeamA.SelectedIndexChanged -= ComboBoxTeamA_SelectedIndexChanged;
            comboBoxTeamB.SelectedIndexChanged -= ComboBoxTeamB_SelectedIndexChanged;

            comboBoxTeamA.Items.Clear();
            comboBoxTeamB.Items.Clear();

            foreach (var team in teams)
            {
                comboBoxTeamA.Items.Add(team.Name);
                comboBoxTeamB.Items.Add(team.Name);
            }

            if (comboBoxTeamA.Items.Count > 0)
                comboBoxTeamA.SelectedIndex = 0;

            if (comboBoxTeamB.Items.Count > 1)
                comboBoxTeamB.SelectedIndex = 1;

            comboBoxTeamA.SelectedIndexChanged += ComboBoxTeamA_SelectedIndexChanged;
            comboBoxTeamB.SelectedIndexChanged += ComboBoxTeamB_SelectedIndexChanged;

            TeamASelectionChangedEvent?.Invoke(comboBoxTeamA.SelectedItem?.ToString());
            TeamBSelectionChangedEvent?.Invoke(comboBoxTeamB.SelectedItem?.ToString());
        }

        /// <summary>
        /// Отображает список доступных карт
        /// </summary>
        public void ShowMaps(List<string> maps)
        {
            comboBoxMap.Items.Clear();

            foreach (var map in maps)
            {
                comboBoxMap.Items.Add(map);
            }

            if (comboBoxMap.Items.Count > 0)
                comboBoxMap.SelectedIndex = 0;
        }

        /// <summary>
        /// Показывает логотип первой команды
        /// </summary>
        public void ShowTeamALogo(string? logoPath)
        {
            if (logoPath == null)
                return;

            SetLogo(pictureBoxA, logoPath);
        }

        /// <summary>
        /// Показывает логотип второй команды
        /// </summary>
        public void ShowTeamBLogo(string? logoPath)
        {
            if (logoPath == null)
                return;

            SetLogo(pictureBoxB, logoPath);
        }

        private void SetLogo(PictureBox pictureBox, string logoPath)
        {
            Image? oldImage = pictureBox.Image;
            pictureBox.Image = LoadLogo(logoPath, pictureBox);
            oldImage?.Dispose();
        }

        /// <summary>
        /// Загружает логотип из файла или показывает заглушку
        /// </summary>
        private Image LoadLogo(string logoPath, PictureBox pictureBox)
        {
            if (string.IsNullOrWhiteSpace(logoPath))
            {
                return CreatePlaceholder("?", pictureBox);
            }

            try
            {
                string fullPath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    logoPath);

                if (!File.Exists(fullPath))
                {
                    return CreatePlaceholder("?", pictureBox);
                }

                using (var original = Image.FromFile(fullPath))
                {
                    return new Bitmap(original);
                }
            }
            catch (Exception)
            {
                return CreatePlaceholder("!", pictureBox);
            }
        }

        /// <summary>
        /// Создает заглушку для недоступного логотипа
        /// </summary>
        private Image CreatePlaceholder(string text, PictureBox pictureBox)
        {
            var bmp = new Bitmap(
                Math.Max(1, pictureBox.Width),
                Math.Max(1, pictureBox.Height));

            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(230, 230, 230));

                using (var font = new Font("Arial", 28, FontStyle.Bold))
                {
                    var textSize = g.MeasureString(text, font);

                    g.DrawString(
                        text,
                        font,
                        Brushes.Gray,
                        (bmp.Width - textSize.Width) / 2,
                        (bmp.Height - textSize.Height) / 2);
                }
            }

            return bmp;
        }

        private void ComboBoxTeamA_SelectedIndexChanged(object? sender, EventArgs e)
        {
            TeamASelectionChangedEvent?.Invoke(
                comboBoxTeamA.SelectedItem?.ToString());
        }

        private void ComboBoxTeamB_SelectedIndexChanged(object? sender, EventArgs e)
        {
            TeamBSelectionChangedEvent?.Invoke(
                comboBoxTeamB.SelectedItem?.ToString());
        }

        private void btnCalculate_Click(object? sender, EventArgs e)
        {
            string? teamA = comboBoxTeamA.SelectedItem?.ToString();
            string? teamB = comboBoxTeamB.SelectedItem?.ToString();
            string? map = comboBoxMap.SelectedItem?.ToString();

            if (teamA == null || teamB == null || map == null)
            {
                MessageBox.Show(
                    "Выберите обе команды и карту!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (teamA == teamB)
            {
                MessageBox.Show(
                    "Выберите две разные команды для сравнения!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            CompareRequestedEvent?.Invoke(teamA, teamB, map);
        }

        /// <summary>
        /// Отображает результат сравнения команд
        /// </summary>
        public void ShowComparisonResult(ComparisonDTO result)
        {
            if (!result.Success || result.StatA == null || result.StatB == null)
            {
                lblResult.Text = result.Message;
                lblResult.ForeColor = Color.OrangeRed;
                lblStatsA.Text = "";
                lblStatsB.Text = "";
                return;
            }

            string winner = result.WinnerName;

            Color winnerColor = winner == result.TeamAName
                ? Color.FromArgb(34, 139, 34)
                : winner == result.TeamBName
                    ? Color.FromArgb(220, 20, 60)
                    : Color.DarkSlateGray;

            lblResult.ForeColor = winnerColor;
            lblResult.Text = $"🏆 {result.WinnerName}\n\n" +
                             $"{result.Message}\n\n" +
                             $"Разница: {result.WinRateDiff:F1}%";

            lblStatsA.ForeColor = Color.FromArgb(255, 255, 255);
            lblStatsA.Text = FormatStatsLeft(
                result.StatA.WinRate,
                result.StatA.MatchesPlayed,
                result.StatA.RoundsWon,
                result.StatA.RoundsLost);

            lblStatsB.ForeColor = Color.FromArgb(255, 255, 255);
            lblStatsB.Text = FormatStatsRight(
                result.StatB.WinRate,
                result.StatB.MatchesPlayed,
                result.StatB.RoundsWon,
                result.StatB.RoundsLost);
        }

        /// <summary>
        /// Форматирует статистику для левой колонки
        /// </summary>
        private string FormatStatsLeft(
            double winRate, int matches, int roundsWon, int roundsLost)
        {
            return $"Win Rate: {winRate,5:F1}%\n" +
                   $"Матчей:   {matches,5}\n" +
                   $"Раунды:   {roundsWon,3}-{roundsLost,-3}";
        }

        /// <summary>
        /// Форматирует статистику для правой колонки
        /// </summary>
        private string FormatStatsRight(
            double winRate, int matches, int roundsWon, int roundsLost)
        {
            return $"{winRate,5:F1}% :Win Rate\n" +
                   $"{matches,5} :Матчей\n" +
                   $"{roundsWon,3}-{roundsLost,-3} :Раунды";
        }
    }
}
