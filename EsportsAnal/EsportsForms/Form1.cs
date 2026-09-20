using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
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
            ConfigureHttpClient(); // Настраиваем HttpClient для обхода блокировки HLTV
            InitializeServices();
            LoadInitialData();
            StyleControls();
        }

        private void ConfigureHttpClient()
        {
            // HLTV блокирует запросы без User-Agent — прикидываемся браузером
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
            // Настройка формы
            this.BackColor = Color.FromArgb(240, 242, 245);

            // PictureBox (картинки команд)
            pictureBoxA.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxB.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxA.BackColor = Color.White;
            pictureBoxB.BackColor = Color.White;
            pictureBoxA.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxB.BorderStyle = BorderStyle.FixedSingle;

            // Статистика слева — МОНОШИРИННЫЙ шрифт для ровных колонок
            lblStatsA.TextAlign = ContentAlignment.TopLeft;
            lblStatsA.Font = new Font("Courier New", 10, FontStyle.Regular); // Моноширинный!
            lblStatsA.AutoSize = false;
            lblStatsA.Size = new Size(pictureBoxA.Width + 20, 120);
            lblStatsA.Location = new Point(pictureBoxA.Left, pictureBoxA.Bottom + 10);
            lblStatsA.BackColor = Color.Transparent;

            // Статистика справа — тоже моноширинный, выравнивание по правому краю
            lblStatsB.TextAlign = ContentAlignment.TopRight;
            lblStatsB.Font = new Font("Courier New", 10, FontStyle.Regular);
            lblStatsB.AutoSize = false;
            lblStatsB.Size = new Size(pictureBoxB.Width + 20, 120);
            lblStatsB.Location = new Point(pictureBoxB.Left - 20, pictureBoxB.Bottom + 10);
            lblStatsB.BackColor = Color.Transparent;

            // Результат в центре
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

            // Автообновление логотипов при смене команды
            comboBoxTeamA.SelectedIndexChanged += (s, e) => LoadTeamLogo(comboBoxTeamA, pictureBoxA);
            comboBoxTeamB.SelectedIndexChanged += (s, e) => LoadTeamLogo(comboBoxTeamB, pictureBoxB);

            LoadTeamLogo(comboBoxTeamA, pictureBoxA);
            LoadTeamLogo(comboBoxTeamB, pictureBoxB);
        }

        private void LoadTeamLogo(ComboBox combo, PictureBox pic)
        {
            if (combo.SelectedItem == null) return;

            var team = _dataService.GetTeam(combo.SelectedItem.ToString());
            if (team != null)
            {
                LoadLogoAsync(pic, team.LogoUrl);
            }
        }

        private async void LoadLogoAsync(PictureBox pictureBox, string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                pictureBox.Image = CreatePlaceholder("?");
                return;
            }

            try
            {
                var bytes = await _httpClient.GetByteArrayAsync(url);
                using (var ms = new MemoryStream(bytes))
                {
                    pictureBox.Image = Image.FromStream(ms);
                }
            }
            catch (Exception ex)
            {
                // Если не загрузилось — красивая заглушка
                pictureBox.Image = CreatePlaceholder("!");
                Console.WriteLine($"❌ Ошибка загрузки {url}: {ex.Message}");
            }
        }

        // Создаём красивую заглушку вместо пустого места
        private Image CreatePlaceholder(string text)
        {
            var bmp = new Bitmap(pictureBoxA.Width, pictureBoxA.Height);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(230, 230, 230));
                g.DrawString(text, new Font("Arial", 32, FontStyle.Bold),
                    Brushes.Gray, bmp.Width / 2 - 15, bmp.Height / 2 - 20);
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

            var result = _comparisonService.Compare(teamA, teamB, map);

            if (!result.Success)
            {
                lblResult.Text = result.Message;
                lblResult.ForeColor = Color.OrangeRed;
                lblStatsA.Text = "";
                lblStatsB.Text = "";
                return;
            }

            // === ЦВЕТНАЯ ВИЗУАЛИЗАЦИЯ РЕЗУЛЬТАТА ===
            string winner = result.WinnerName;
            Color winnerColor = winner == teamA ? Color.FromArgb(34, 139, 34) : // Зелёный для Team A
                                winner == teamB ? Color.FromArgb(220, 20, 60) :  // Красный для Team B
                                Color.Gray; // Серый для ничьи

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

        // Форматирование статистики СЛЕВА с ровными отступами
        private string FormatStatsLeft(double winRate, int matches, int roundsWon, int roundsLost)
        {
            return $"Win Rate: {winRate,6:F1}%\n" +
                   $"Матчей:   {matches,6}\n" +
                   $"Раунды:   {roundsWon,3}-{roundsLost,-3}";
        }

        // Форматирование статистики СПРАВА (зеркально)
        private string FormatStatsRight(double winRate, int matches, int roundsWon, int roundsLost)
        {
            return $"{winRate,6:F1}%  :Win Rate\n" +
                   $"{matches,6}  :Матчей\n" +
                   $"{roundsWon,3}-{roundsLost,-3}  :Раунды";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}