using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EsportsCore.Models;
using EsportsCore.Services;

namespace EsportsForms
{
    /// <summary>
    /// Главное окно: турнирная сетка с прогнозом, переход к детальному сравнению и к управлению командами.
    /// </summary>
    public partial class TournamentForm : Form
    {
        /// <summary>Данные о командах. Это единственный набор данных: его же получают все остальные окна.</summary>
        private readonly DataService _dataService;

        /// <summary>
        /// Сервис расчёта прогнозов матчей. Та же логика, что и в консоли,
        /// никакого дублирования математики внутри формы нет.
        /// </summary>
        private readonly TournamentService _tourService = new TournamentService();

        /// <summary>Флаг защиты от бесконечной рекурсии: расчёт сетки меняет списки, а они снова вызывают расчёт.</summary>
        private bool _isUpdating = false;

        /// <summary>
        /// Создаёт окно со своим набором данных.
        /// </summary>
        public TournamentForm() : this(new DataService())
        {
        }

        /// <summary>
        /// Создаёт окно с переданными данными.
        /// </summary>
        /// <param name="dataService">Источник данных о командах.</param>
        public TournamentForm(DataService dataService)
        {
            _dataService = dataService;
            InitializeComponent();
        }

        /// <summary>
        /// При загрузке формы заполняет списки команд.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void TournamentForm_Load(object? sender, EventArgs e)
        {
            InitInitialTeams();
        }

        /// <summary>
        /// Заполняет списки четвертьфиналов командами (каждому списку своя) и запускает расчёт сетки.
        /// Если команд меньше 8, лишние списки остаются пустыми.
        /// </summary>
        private void InitInitialTeams()
        {
            string[] teamNames = _dataService.GetAllTeams().Select(t => t.Name).ToArray();

            ComboBox[] qfBoxes = new ComboBox[] {
                qf1_teamA, qf1_teamB, qf2_teamA, qf2_teamB,
                qf3_teamA, qf3_teamB, qf4_teamA, qf4_teamB
            };

            _isUpdating = true;
            try
            {
                for (int i = 0; i < qfBoxes.Length; i++)
                {
                    qfBoxes[i].Items.Clear();
                    qfBoxes[i].Items.AddRange(teamNames);
                    qfBoxes[i].SelectedIndex = i < teamNames.Length ? i : -1;
                }
            }
            finally
            {
                _isUpdating = false;
            }

            RunFullCalculation();
        }

        /// <summary>
        /// Считает одну пару: проверяет выбор, показывает проценты и цвета, возвращает победителя.
        /// Сама математика прогноза живёт в TournamentService.
        /// </summary>
        /// <param name="cbA">Список первой команды.</param>
        /// <param name="cbB">Список второй команды.</param>
        /// <param name="lblA">Метка с шансом первой команды.</param>
        /// <param name="lblB">Метка с шансом второй команды.</param>
        /// <returns>Победитель пары или null, если выбор неполный или команды одинаковые.</returns>
        private Team? ProcessPair(ComboBox cbA, ComboBox cbB, Label lblA, Label lblB)
        {
            string? nameA = cbA.SelectedItem?.ToString();
            string? nameB = cbB.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(nameA) || string.IsNullOrEmpty(nameB) || nameA == nameB)
            {
                lblA.Text = "0%";
                lblB.Text = "0%";
                lblA.BackColor = Color.FromArgb(60, 60, 80);
                lblB.BackColor = Color.FromArgb(60, 60, 80);
                return null;
            }

            Team? teamA = _dataService.GetTeam(nameA);
            Team? teamB = _dataService.GetTeam(nameB);

            TourMatch match = _tourService.PredictMatch(teamA, teamB);

            lblA.Text = $"{match.ProbabilityA:F0}%";
            lblB.Text = $"{match.ProbabilityB:F0}%";

            // подсветка: фаворит зелёный, аутсайдер красный
            bool aIsFavorite = match.Winner == teamA;
            lblA.BackColor = aIsFavorite ? Color.FromArgb(35, 134, 54) : Color.FromArgb(200, 35, 51);
            lblB.BackColor = aIsFavorite ? Color.FromArgb(200, 35, 51) : Color.FromArgb(35, 134, 54);

            return match.Winner;
        }

        /// <summary>
        /// Пересчитывает всю сетку с автоматическим переходом победителей в следующий раунд.
        /// </summary>
        private void RunFullCalculation()
        {
            if (_isUpdating) return;

            _isUpdating = true;
            try
            {
                // 1. четыре матча 1/4 финала
                Team? wQf1 = ProcessPair(qf1_teamA, qf1_teamB, qf1_chanceA, qf1_chanceB);
                Team? wQf2 = ProcessPair(qf2_teamA, qf2_teamB, qf2_chanceA, qf2_chanceB);
                Team? wQf3 = ProcessPair(qf3_teamA, qf3_teamB, qf3_chanceA, qf3_chanceB);
                Team? wQf4 = ProcessPair(qf4_teamA, qf4_teamB, qf4_chanceA, qf4_chanceB);

                // доступные команды для полуфиналов - строго участники предыдущих матчей
                UpdateSemiFinalBoxes(sf1_teamA, qf1_teamA, qf1_teamB, wQf1?.Name);
                UpdateSemiFinalBoxes(sf1_teamB, qf2_teamA, qf2_teamB, wQf2?.Name);

                UpdateSemiFinalBoxes(sf2_teamA, qf3_teamA, qf3_teamB, wQf3?.Name);
                UpdateSemiFinalBoxes(sf2_teamB, qf4_teamA, qf4_teamB, wQf4?.Name);

                // 2. два матча 1/2 финала
                Team? wSf1 = ProcessPair(sf1_teamA, sf1_teamB, sf1_chanceA, sf1_chanceB);
                Team? wSf2 = ProcessPair(sf2_teamA, sf2_teamB, sf2_chanceA, sf2_chanceB);

                // доступные команды для финала
                UpdateSemiFinalBoxes(final_teamA, sf1_teamA, sf1_teamB, wSf1?.Name);
                UpdateSemiFinalBoxes(final_teamB, sf2_teamA, sf2_teamB, wSf2?.Name);

                // 3. гранд-финал
                Team? champion = ProcessPair(final_teamA, final_teamB, final_chanceA, final_chanceB);

                // победитель турнира
                if (lblChampion != null)
                {
                    lblChampion.Text = champion != null ? $"🏆 ЧЕМПИОН: {champion.Name.ToUpper()}" : "🏆 ЧЕМПИОН: —";
                }
            }
            finally
            {
                // флаг сбрасывается всегда, даже если выше случилась ошибка
                _isUpdating = false;
            }
        }

        /// <summary>
        /// Заполняет список следующего раунда командами из предыдущего матча.
        /// Прежний выбор сохраняется, если команда всё ещё есть в списке, иначе выбирается победитель.
        /// </summary>
        /// <param name="targetCb">Список, который заполняем.</param>
        /// <param name="matchTeamA">Список первой команды предыдущего матча.</param>
        /// <param name="matchTeamB">Список второй команды предыдущего матча.</param>
        /// <param name="winnerName">Прогнозируемый победитель предыдущего матча.</param>
        private void UpdateSemiFinalBoxes(ComboBox targetCb, ComboBox matchTeamA, ComboBox matchTeamB, string? winnerName)
        {
            string? currentSelected = targetCb.SelectedItem?.ToString();

            targetCb.Items.Clear();

            // добавляем только тех, кто играл в матче раундом ниже
            if (matchTeamA.SelectedItem != null) targetCb.Items.Add(matchTeamA.SelectedItem.ToString()!);
            if (matchTeamB.SelectedItem != null && matchTeamB.SelectedItem.ToString() != matchTeamA.SelectedItem?.ToString())
            {
                targetCb.Items.Add(matchTeamB.SelectedItem.ToString()!);
            }

            if (!string.IsNullOrEmpty(currentSelected) && targetCb.Items.Contains(currentSelected))
            {
                targetCb.SelectedItem = currentSelected;
            }
            else if (!string.IsNullOrEmpty(winnerName) && targetCb.Items.Contains(winnerName))
            {
                targetCb.SelectedItem = winnerName;
            }
            else if (targetCb.Items.Count > 0)
            {
                targetCb.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Открывает окно детального сравнения двух команд (Form1).
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnExtraCalculate_Click(object? sender, EventArgs e)
        {
            using var detailForm = new Form1(_dataService);
            detailForm.ShowDialog();
        }

        /// <summary>
        /// Открывает окно управления командами (CRUD). После закрытия обновляет сетку, потому что команды могли измениться.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnTeams_Click(object? sender, EventArgs e)
        {
            using var teamsForm = new TeamsForm(_dataService);
            teamsForm.ShowDialog();

            InitInitialTeams();
        }

        /// <summary>
        /// Пересчитывает сетку при любом изменении выбора в списках.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void TeamsChanged(object? sender, EventArgs e)
        {
            RunFullCalculation();
        }
    }
}
