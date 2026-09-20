using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using EsportsCore.Services;

namespace EsportsForms
{
    public partial class Form1 : Form
    {
        private DataService _dataService;
        private ComparisonService _comparisonService;
        private static readonly HttpClient _httpClient = new HttpClient();

        public Form1()
        {
            InitializeComponent();
            ConfigureHttpClient();
            InitializeServices();
            StyleControls();
            LoadInitialData();
        }

        private void ConfigureHttpClient()
        {
            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36");
            _httpClient.DefaultRequestHeaders.Add("Accept", "image/webp,image/apng,image/*,*/*;q=0.8");
            _httpClient.DefaultRequestHeaders.Add("Referer", "https://www.hltv.org/");
        }

        private void InitializeServices()
        {
            _dataService = new DataService();
            _comparisonService = new ComparisonService(_dataService);
        }

        private void StyleControls()
        {
            this.BackColor = Color.FromArgb(240, 242, 245);

            pictureBoxA.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxB.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxA.BackColor = Color.White;
            pictureBoxB.BackColor = Color.White;
            pictureBoxA.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxB.BorderStyle = BorderStyle.FixedSingle;

            // Настройка левой статистики
            lblStatsA.TextAlign = ContentAlignment.TopLeft;
            lblStatsA.Font = new Font("Consolas", 10, FontStyle.Bold);
            lblStatsA.AutoSize = false;
            lblStatsA.Size = new Size(pictureBoxA.Width + 20, 120);
            lblStatsA.Location = new Point(pictureBoxA.Left, pictureBoxA.Bottom + 10);
            lblStatsA.BackColor = Color.Transparent;

            // Настройка правой статистики
            lblStatsB.TextAlign = ContentAlignment.TopRight;
            lblStatsB.Font = new Font("Consolas", 10, FontStyle.Bold);
            lblStatsB.AutoSize = false;
            lblStatsB.Size = new Size(pictureBoxB.Width + 20, 120);
            lblStatsB.Location = new Point(pictureBoxB.Right - lblStatsB.Width, pictureBoxB.Bottom + 10);
            lblStatsB.BackColor = Color.Transparent;

            // Настройка центрального результата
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

        private void LoadInitialData()
        {
            // Отключаем события на время первоначального заполнения
            comboBoxTeamA.SelectedIndexChanged -= ComboBoxTeamA_SelectedIndexChanged;
            comboBoxTeamB.SelectedIndexChanged -= ComboBoxTeamB_SelectedIndexChanged;

            comboBoxTeamA.Items.Clear();
            comboBoxTeamB.Items.Clear();
            comboBoxMap.Items.Clear();

            var teams = _dataService.GetAllTeams();
            foreach (var team in teams)
            {
                comboBoxTeamA.Items.Add(team.Name);
                comboBoxTeamB.Items.Add(team.Name);
            }

            var maps = _dataService.GetMaps();
            foreach (var map in maps)
            {
                comboBoxMap.Items.Add(map);
            }

            if (comboBoxTeamA.Items.Count > 0) comboBoxTeamA.SelectedIndex = 0;
            if (comboBoxTeamB.Items.Count > 1) comboBoxTeamB.SelectedIndex = 1;
            if (comboBoxMap.Items.Count > 0) comboBoxMap.SelectedIndex = 0;

            // Подключаем события обратно
            comboBoxTeamA.SelectedIndexChanged += ComboBoxTeamA_SelectedIndexChanged;
            comboBoxTeamB.SelectedIndexChanged += ComboBoxTeamB_SelectedIndexChanged;

            // Первоначальная загрузка логотипов
            UpdateTeamLogo(comboBoxTeamA, pictureBoxA);
            UpdateTeamLogo(comboBoxTeamB, pictureBoxB);
        }

        private void ComboBoxTeamA_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTeamLogo(comboBoxTeamA, pictureBoxA);
        }

        private void ComboBoxTeamB_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateTeamLogo(comboBoxTeamB, pictureBoxB);
        }

        private void UpdateTeamLogo(ComboBox combo, PictureBox pic)
        {
            if (combo.SelectedItem == null) return;

            var team = _dataService.GetTeam(combo.SelectedItem.ToString());
            if (team != null)
            {
                _ = LoadLogoAsync(pic, team.LogoUrl);
            }
        }

        private async Task LoadLogoAsync(PictureBox pictureBox, string urlOrPath)
        {
            if (string.IsNullOrEmpty(urlOrPath))
            {
                pictureBox.Image = CreatePlaceholder("?");
                return;
            }

            try
            {
                // 1. Проверяем, является ли путь ссылкой из сети
                if (urlOrPath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    urlOrPath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    var bytes = await _httpClient.GetByteArrayAsync(urlOrPath);
                    using (var ms = new MemoryStream(bytes))
                    {
                        pictureBox.Image = Image.FromStream(ms);
                    }
                    return;
                }

                // 2. Локальный файл на диске
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, urlOrPath);

                if (File.Exists(fullPath))
                {
                    using (var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                    {
                        pictureBox.Image = Image.FromStream(stream);
                    }
                }
                else
                {
                    pictureBox.Image = CreatePlaceholder("?");
                }
            }
            catch
            {
                pictureBox.Image = CreatePlaceholder("!");
            }
        }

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

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (comboBoxTeamA.SelectedItem == null || comboBoxTeamB.SelectedItem == null || comboBoxMap.SelectedItem == null)
            {
                MessageBox.Show("Выберите обе команды и карту!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string teamA = comboBoxTeamA.SelectedItem.ToString();
            string teamB = comboBoxTeamB.SelectedItem.ToString();
            string map = comboBoxMap.SelectedItem.ToString();

            if (teamA == teamB)
            {
                MessageBox.Show("Выберите две разные команды для сравнения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = _comparisonService.Compare(teamA, teamB, map);

            if (!result.Success)
            {
                lblResult.Text = result.Message;
                lblResult.ForeColor = Color.OrangeRed;
                lblStatsA.Text = "";
                lblStatsB.Text = "";
                return;
            }

            // Визуализация победителя
            string winner = result.WinnerName;
            Color winnerColor = winner == teamA ? Color.FromArgb(34, 139, 34) :
                                winner == teamB ? Color.FromArgb(220, 20, 60) :
                                Color.DarkSlateGray;

            lblResult.ForeColor = winnerColor;
            lblResult.Text = $"🏆 {result.WinnerName}\n\n" +
                             $"{result.Message}\n\n" +
                             $"Разница: {result.WinRateDiff:F1}%";

            // === СТАТИСТИКА СЛЕВА (моноширинный шрифт = ровные колонки) ===
            lblStatsA.ForeColor = Color.FromArgb(255, 255, 255);
            lblStatsA.Text = FormatStatsLeft(
                result.StatA.WinRate,
                result.StatA.MatchesPlayed,
                result.StatA.RoundsWon,
                result.StatA.RoundsLost
            );

            // === СТАТИСТИКА СПРАВА (зеркально) ===
            lblStatsB.ForeColor = Color.FromArgb(255,255,255);
            lblStatsB.Text = FormatStatsRight(
                result.StatB.WinRate,
                result.StatB.MatchesPlayed,
                result.StatB.RoundsWon,
                result.StatB.RoundsLost
            );
        }

        private string FormatStatsLeft(double winRate, int matches, int roundsWon, int roundsLost)
        {
            return $"Win Rate: {winRate,5:F1}%\n" +
                   $"Матчей:   {matches,5}\n" +
                   $"Раунды:   {roundsWon,3}-{roundsLost,-3}";
        }

        private string FormatStatsRight(double winRate, int matches, int roundsWon, int roundsLost)
        {
            return $"{winRate,5:F1}% :Win Rate\n" +
                   $"{matches,5} :Матчей\n" +
                   $"{roundsWon,3}-{roundsLost,-3} :Раунды";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}