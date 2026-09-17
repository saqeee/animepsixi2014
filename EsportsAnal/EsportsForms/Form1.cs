using System;
using System.Drawing;
using System.Windows.Forms;
using EsportsCore;

namespace EsportsForms
{
    public partial class Form1 : Form
    {
        private MapAnalyticsLogic _logic;

        public Form1()
        {
            InitializeComponent();

            // Инициализируем нашу бизнес-логику
            _logic = new MapAnalyticsLogic();

            // Заполняем тестовыми данными (чтобы сразу было что выбирать)
            LoadTestData();

            // Заполняем выпадающие списки при запуске
            LoadDataIntoComboBoxes();
        }

        private void LoadTestData()
        {
            _logic.AddStat("Spirit", "Mirage", 85.0, 10, "Normal");
            _logic.AddStat("MOUZ", "Mirage", 65.0, 8, "Normal");
            _logic.AddStat("Spirit", "Inferno", 50.0, 6, "Normal");
            _logic.AddStat("MOUZ", "Inferno", 90.0, 5, "Normal");
        }

        private void LoadDataIntoComboBoxes()
        {
            var teams = _logic.GetAllTeamNames();

            // Заполняем выпадающие списки строками
            comboBoxTeamA.DataSource = new BindingSource(teams, null);

            var teamsForB = _logic.GetAllTeamNames();
            comboBoxTeamB.DataSource = new BindingSource(teamsForB, null);
            if (comboBoxTeamB.Items.Count > 1)
                comboBoxTeamB.SelectedIndex = 1; // Выберем вторую команду по умолчанию

            // Заполняем список карт
            comboBoxMap.Items.Add("Mirage");
            comboBoxMap.Items.Add("Inferno");
            comboBoxMap.Items.Add("Anubis");
            comboBoxMap.Items.Add("Nuke");
            comboBoxMap.SelectedIndex = 0;
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            string teamA = comboBoxTeamA.Text;
            string teamB = comboBoxTeamB.Text;
            string map = comboBoxMap.Text;

            // Защита от выбора одинаковых команд
            if (teamA == teamB)
            {
                MessageBox.Show("Выберите две разные команды для сравнения!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Ищем стату по карте через новые методы
            var statA = _logic.GetTeamMapStat(teamA, map);
            var statB = _logic.GetTeamMapStat(teamB, map);

            double wrA = statA?.Wrate ?? 0.0;
            double wrB = statB?.Wrate ?? 0.0;
            int gamesA = statA?.MapCount ?? 0;
            int gamesB = statB?.MapCount ?? 0;

            // Выводим статку на экран под картинками
            lblStatsA.Text = $"Винрейт: {wrA}%\nИгр: {gamesA}";
            lblStatsB.Text = $"Винрейт: {wrB}%\nИгр: {gamesB}";

            // Вызываем метод сравнения
            string resultText = _logic.CompareTeamsOnMap(map, teamA, teamB);
            lblResult.Text = resultText;
        }
    }
}