using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using EsportsCore.Services;

namespace EsportsForms
{
    /// <summary>
    /// Форма сравнения двух команд по выбранной карте
    /// </summary>
    public partial class Form1 : Form
    {
        // ЛР3: форма знает только LogicService
        private readonly LogicService _logicService;

        /// <summary>
        /// Создаёт форму, которая работает с бизнес-логикой, внедрённой через Ninject
        /// </summary>
        /// <param name="logicService">Единая точка доступа к бизнес-логике</param>
        public Form1(LogicService logicService)
        {
            _logicService = logicService;
            InitializeComponent();
            StyleControls();
            LoadInitialData();
        }

        // БЫЛО:
        // private readonly DataService _dataService;
        // private readonly LogicService _comparisonService;
        // public Form1() : this(new DataService()) { }
        // public Form1(DataService dataService) { _dataService = dataService; _comparisonService = new LogicService(dataService); ... }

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
        /// Заполняет списки команд и карт и показывает логотипы выбранных команд
        /// </summary>
        private void LoadInitialData()
        {
            // пока заполняем списки, обработчики выбора отключены, чтобы они не срабатывали зря
            comboBoxTeamA.SelectedIndexChanged -= ComboBoxTeamA_SelectedIndexChanged;
            comboBoxTeamB.SelectedIndexChanged -= ComboBoxTeamB_SelectedIndexChanged;

            comboBoxTeamA.Items.Clear();
            comboBoxTeamB.Items.Clear();
            comboBoxMap.Items.Clear();

            foreach (var team in _logicService.GetAllTeams())
            {
                comboBoxTeamA.Items.Add(team.Name);
                comboBoxTeamB.Items.Add(team.Name);
            }

            foreach (var map in _logicService.GetMaps())
            {
                comboBoxMap.Items.Add(map);
            }

            if (comboBoxTeamA.Items.Count > 0) comboBoxTeamA.SelectedIndex = 0;
            if (comboBoxTeamB.Items.Count > 1) comboBoxTeamB.SelectedIndex = 1;
            if (comboBoxMap.Items.Count > 0) comboBoxMap.SelectedIndex = 0;

            comboBoxTeamA.SelectedIndexChanged += ComboBoxTeamA_SelectedIndexChanged;
            comboBoxTeamB.SelectedIndexChanged += ComboBoxTeamB_SelectedIndexChanged;

            UpdateTeamLogo(comboBoxTeamA, pictureBoxA);
            UpdateTeamLogo(comboBoxTeamB, pictureBoxB);
        }

        /// <summary>
        /// Обновляет логотип первой команды при смене выбора
        /// </summary>
        private void ComboBoxTeamA_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateTeamLogo(comboBoxTeamA, pictureBoxA);
        }

        /// <summary>
        /// Обновляет логотип второй команды при смене выбора
        /// </summary>
        private void ComboBoxTeamB_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateTeamLogo(comboBoxTeamB, pictureBoxB);
        }

        /// <summary>
        /// Показывает логотип команды, выбранной в списке
        /// </summary>
        private void UpdateTeamLogo(ComboBox combo, PictureBox pic)
        {
            string? teamName = combo.SelectedItem?.ToString();
            if (teamName == null) return;

            var team = _logicService.GetTeam(teamName);
            if (team == null) return;

            Image? oldImage = pic.Image;
            pic.Image = LoadLogo(team.Logo);
            oldImage?.Dispose();
        }

        /// <summary>
        /// Загружает логотип из файла. Если файла нет или он не читается, возвращает заглушку
        /// </summary>
        private Image LoadLogo(string logoPath)
        {
            if (string.IsNullOrWhiteSpace(logoPath))
            {
                return CreatePlaceholder("?");
            }

            try
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, logoPath);

                if (!File.Exists(fullPath))
                {
                    return CreatePlaceholder("?");
                }

                using (var original = Image.FromFile(fullPath))
                {
                    return new Bitmap(original);
                }
            }
            catch (Exception)
            {
                return CreatePlaceholder("!");
            }
        }

        /// <summary>
        /// Рисует серую заглушку с символом, когда логотип недоступен
        /// </summary>
        private Image CreatePlaceholder(string text)
        {
            var bmp = new Bitmap(Math.Max(1, pictureBoxA.Width), Math.Max(1, pictureBoxA.Height));
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(230, 230, 230));
                using (var font = new Font("Arial", 28, FontStyle.Bold))
                {
                    var textSize = g.MeasureString(text, font);
                    g.DrawString(text, font, Brushes.Gray,
                        (bmp.Width - textSize.Width) / 2,
                        (bmp.Height - textSize.Height) / 2);
                }
            }
            return bmp;
        }

        private void btnCalculate_Click(object? sender, EventArgs e)
        {
            string? teamA = comboBoxTeamA.SelectedItem?.ToString();
            string? teamB = comboBoxTeamB.SelectedItem?.ToString();
            string? map = comboBoxMap.SelectedItem?.ToString();

            if (teamA == null || teamB == null || map == null)
            {
                MessageBox.Show("Выберите обе команды и карту!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (teamA == teamB)
            {
                MessageBox.Show("Выберите две разные команды для сравнения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = _logicService.Compare(teamA, teamB, map);

            if (!result.Success)
            {
                lblResult.Text = result.Message;
                lblResult.ForeColor = Color.OrangeRed;
                lblStatsA.Text = "";
                lblStatsB.Text = "";
                return;
            }

            string winner = result.WinnerName;
            Color winnerColor = winner == teamA ? Color.FromArgb(34, 139, 34) :
                                winner == teamB ? Color.FromArgb(220, 20, 60) :
                                Color.DarkSlateGray;

            lblResult.ForeColor = winnerColor;
            lblResult.Text = $"🏆 {result.WinnerName}\n\n" +
                             $"{result.Message}\n\n" +
                             $"Разница: {result.WinRateDiff:F1}%";

            lblStatsA.ForeColor = Color.FromArgb(255, 255, 255);
            lblStatsA.Text = FormatStatsLeft(
                result.StatA.WinRate,
                result.StatA.MatchesPlayed,
                result.StatA.RoundsWon,
                result.StatA.RoundsLost
            );

            lblStatsB.ForeColor = Color.FromArgb(255, 255, 255);
            lblStatsB.Text = FormatStatsRight(
                result.StatB.WinRate,
                result.StatB.MatchesPlayed,
                result.StatB.RoundsWon,
                result.StatB.RoundsLost
            );
        }

        /// <summary>
        /// Форматирует статистику для левой колонки
        /// </summary>
        private string FormatStatsLeft(double winRate, int matches, int roundsWon, int roundsLost)
        {
            return $"Win Rate: {winRate,5:F1}%\n" +
                   $"Матчей:   {matches,5}\n" +
                   $"Раунды:   {roundsWon,3}-{roundsLost,-3}";
        }

        /// <summary>
        /// Форматирует статистику для правой колонки
        /// </summary>
        private string FormatStatsRight(double winRate, int matches, int roundsWon, int roundsLost)
        {
            return $"{winRate,5:F1}% :Win Rate\n" +
                   $"{matches,5} :Матчей\n" +
                   $"{roundsWon,3}-{roundsLost,-3} :Раунды";
        }
    }
}
