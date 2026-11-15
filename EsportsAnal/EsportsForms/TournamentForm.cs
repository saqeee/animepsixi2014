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
    /// прогноз турнирной сетки на 8 команд
    /// </summary>
    public partial class TournamentForm : Form
    {
        private readonly ITeamQueryService _teamQuery;
        private readonly ITeamEditorService _teamEditor;
        private readonly ITeamComparisonService _comparison;
        private readonly ITournamentService _tournament;

        private bool _isUpdating = false;

        /// <summary>Создает форму и получает нужные сервисы</summary>
        /// <param name="teamQuery">Чтение команд</param>
        /// <param name="teamEditor">Изменение команд</param>
        /// <param name="comparison">Сравнение команд на карте</param>
        /// <param name="tournament">Прогноз матчей</param>
        public TournamentForm(
            ITeamQueryService teamQuery,
            ITeamEditorService teamEditor,
            ITeamComparisonService comparison,
            ITournamentService tournament)
        {
            _teamQuery = teamQuery;
            _teamEditor = teamEditor;
            _comparison = comparison;
            _tournament = tournament;
            InitializeComponent();
        }

        private void TournamentForm_Load(object? sender, EventArgs e)
        {
            InitInitialTeams();
        }

        /// <summary>
        /// Заполняет списки четвертьфиналов командами
        /// Если команд меньше 8, лишние списки остаются пустыми
        /// </summary>
        private void InitInitialTeams()
        {
            string[] teamNames = _teamQuery.GetAllTeams().Select(t => t.Name).ToArray();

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

            Team? teamA = _teamQuery.GetTeam(nameA);
            Team? teamB = _teamQuery.GetTeam(nameB);

            TourMatch match = _tournament.PredictMatch(teamA, teamB);

            lblA.Text = $"{match.ProbabilityA:F0}%";
            lblB.Text = $"{match.ProbabilityB:F0}%";

            bool aIsFavorite = match.Winner == teamA;
            lblA.BackColor = aIsFavorite ? Color.FromArgb(35, 134, 54) : Color.FromArgb(200, 35, 51);
            lblB.BackColor = aIsFavorite ? Color.FromArgb(200, 35, 51) : Color.FromArgb(35, 134, 54);

            return match.Winner;
        }

        private void RunFullCalculation()
        {
            if (_isUpdating) return;

            _isUpdating = true;
            try
            {
                // четыре матча 1/4 финала
                Team? wQf1 = ProcessPair(qf1_teamA, qf1_teamB, qf1_chanceA, qf1_chanceB);
                Team? wQf2 = ProcessPair(qf2_teamA, qf2_teamB, qf2_chanceA, qf2_chanceB);
                Team? wQf3 = ProcessPair(qf3_teamA, qf3_teamB, qf3_chanceA, qf3_chanceB);
                Team? wQf4 = ProcessPair(qf4_teamA, qf4_teamB, qf4_chanceA, qf4_chanceB);

                // доступные команды для полуфиналов строго участники предыдущих матчей
                UpdateSemiFinalBoxes(sf1_teamA, qf1_teamA, qf1_teamB, wQf1?.Name);
                UpdateSemiFinalBoxes(sf1_teamB, qf2_teamA, qf2_teamB, wQf2?.Name);

                UpdateSemiFinalBoxes(sf2_teamA, qf3_teamA, qf3_teamB, wQf3?.Name);
                UpdateSemiFinalBoxes(sf2_teamB, qf4_teamA, qf4_teamB, wQf4?.Name);

                // два матча 1/2 финала
                Team? wSf1 = ProcessPair(sf1_teamA, sf1_teamB, sf1_chanceA, sf1_chanceB);
                Team? wSf2 = ProcessPair(sf2_teamA, sf2_teamB, sf2_chanceA, sf2_chanceB);

                // доступные команды для финала
                UpdateSemiFinalBoxes(final_teamA, sf1_teamA, sf1_teamB, wSf1?.Name);
                UpdateSemiFinalBoxes(final_teamB, sf2_teamA, sf2_teamB, wSf2?.Name);

                // финал
                Team? champion = ProcessPair(final_teamA, final_teamB, final_chanceA, final_chanceB);

                // победитель турнира
                if (lblChampion != null)
                {
                    lblChampion.Text = champion != null ? $"🏆 ЧЕМПИОН: {champion.Name.ToUpper()}" : "🏆 ЧЕМПИОН: —";
                }
            }
            finally
            {
                _isUpdating = false;
            }
        }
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

        private void btnExtraCalculate_Click(object? sender, EventArgs e)
        {
            using var detailForm = new Form1(_teamQuery, _comparison);
            detailForm.ShowDialog();
        }

        private void btnTeams_Click(object? sender, EventArgs e)
        {
            using var teamsForm = new TeamsForm(_teamQuery, _teamEditor);
            teamsForm.ShowDialog();

            InitInitialTeams();
        }

        private void TeamsChanged(object? sender, EventArgs e)
        {
            RunFullCalculation();
        }
    }
}