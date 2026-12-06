using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Shared;
using Shared.DTO;

namespace EsportsForms
{
    /// <summary>
    /// Пассивное представление турнирной сетки на восемь команд
    /// </summary>
    public partial class TournamentForm : Form, ITournamentView
    {
        private bool _isUpdating;

        /// <summary>
        /// Возникает при изменении выбора команд в турнирной сетке
        /// </summary>
        public event Action<TournamentBracketDTO>? BracketSelectionChangedEvent;

        /// <summary>
        /// Возникает при запросе дополнительного сравнения команд
        /// </summary>
        public event Action? ExtraStatisticsRequestedEvent;

        /// <summary>
        /// Возникает при запросе управления командами
        /// </summary>
        public event Action? TeamsManagementRequestedEvent;

        /// <summary>
        /// Создает форму турнирной сетки
        /// </summary>
        public TournamentForm()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Заполняет четвертьфиналы списком команд
        /// </summary>
        public void ShowInitialTeams(List<string> teams)
        {
            ComboBox[] qfBoxes =
            {
                qf1_teamA, qf1_teamB,
                qf2_teamA, qf2_teamB,
                qf3_teamA, qf3_teamB,
                qf4_teamA, qf4_teamB
            };

            _isUpdating = true;

            try
            {
                for (int i = 0; i < qfBoxes.Length; i++)
                {
                    qfBoxes[i].Items.Clear();
                    qfBoxes[i].Items.AddRange(teams.ToArray());

                    qfBoxes[i].SelectedIndex =
                        i < teams.Count ? i : -1;
                }
            }
            finally
            {
                _isUpdating = false;
            }
        }

        /// <summary>
        /// Возвращает текущий выбор команд в турнирной сетке
        /// </summary>
        public TournamentBracketDTO GetCurrentSelection()
        {
            return new TournamentBracketDTO
            {
                QuarterFinals = new List<TournamentMatchDTO>
                {
                    GetSelection(qf1_teamA, qf1_teamB),
                    GetSelection(qf2_teamA, qf2_teamB),
                    GetSelection(qf3_teamA, qf3_teamB),
                    GetSelection(qf4_teamA, qf4_teamB)
                },

                SemiFinals = new List<TournamentMatchDTO>
                {
                    GetSelection(sf1_teamA, sf1_teamB),
                    GetSelection(sf2_teamA, sf2_teamB)
                },

                GrandFinal = GetSelection(final_teamA, final_teamB)
            };
        }

        private static TournamentMatchDTO GetSelection(ComboBox teamA, ComboBox teamB)
        {
            return new TournamentMatchDTO
            {
                TeamAName = teamA.SelectedItem?.ToString(),
                TeamBName = teamB.SelectedItem?.ToString()
            };
        }

        /// <summary>
        /// Отображает результаты всех матчей и победителя турнира
        /// </summary>
        public void ShowBracket(TournamentBracketDTO bracket)
        {
            _isUpdating = true;

            try
            {
                ApplyMatch(
                    qf1_teamA, qf1_teamB,
                    qf1_chanceA, qf1_chanceB,
                    bracket.QuarterFinals[0]);

                ApplyMatch(
                    qf2_teamA, qf2_teamB,
                    qf2_chanceA, qf2_chanceB,
                    bracket.QuarterFinals[1]);

                ApplyMatch(
                    qf3_teamA, qf3_teamB,
                    qf3_chanceA, qf3_chanceB,
                    bracket.QuarterFinals[2]);

                ApplyMatch(
                    qf4_teamA, qf4_teamB,
                    qf4_chanceA, qf4_chanceB,
                    bracket.QuarterFinals[3]);

                ApplyMatch(
                    sf1_teamA, sf1_teamB,
                    sf1_chanceA, sf1_chanceB,
                    bracket.SemiFinals[0]);

                ApplyMatch(
                    sf2_teamA, sf2_teamB,
                    sf2_chanceA, sf2_chanceB,
                    bracket.SemiFinals[1]);

                ApplyMatch(
                    final_teamA, final_teamB,
                    final_chanceA, final_chanceB,
                    bracket.GrandFinal);

                lblChampion.Text = bracket.ChampionName != null
                    ? $"🏆 ЧЕМПИОН: {bracket.ChampionName.ToUpper()}"
                    : "🏆 ЧЕМПИОН: —";
            }
            finally
            {
                _isUpdating = false;
            }
        }

        private static void SetComboItems(ComboBox combo, List<string> options, string? selectedName)
        {
            combo.Items.Clear();

            combo.Items.AddRange(options.ToArray());

            if (selectedName != null && combo.Items.Contains(selectedName))
                combo.SelectedItem = selectedName;
            else
                combo.SelectedIndex = -1;
        }

        private static void ApplyMatch( ComboBox teamA,ComboBox teamB,Label chanceA,Label chanceB,TournamentMatchDTO match)
        {
            SetComboItems(teamA, match.TeamAOptions, match.TeamAName);
            SetComboItems(teamB, match.TeamBOptions, match.TeamBName);

            if (!match.HasPrediction)
            {
                chanceA.Text = "0%";
                chanceB.Text = "0%";

                chanceA.BackColor = Color.FromArgb(60, 60, 80);
                chanceB.BackColor = Color.FromArgb(60, 60, 80);

                return;
            }

            chanceA.Text = $"{match.ProbabilityA:F0}%";
            chanceB.Text = $"{match.ProbabilityB:F0}%";

            chanceA.BackColor = match.TeamAIsWinner
                ? Color.FromArgb(35, 134, 54)
                : Color.FromArgb(200, 35, 51);

            chanceB.BackColor = match.TeamAIsWinner
                ? Color.FromArgb(200, 35, 51)
                : Color.FromArgb(35, 134, 54);
        }

        private void TeamsChanged(object? sender, EventArgs e)
        {
            if (_isUpdating)
                return;

            BracketSelectionChangedEvent?.Invoke(GetCurrentSelection());
        }

        private void btnExtraCalculate_Click(object? sender, EventArgs e)
        {
            ExtraStatisticsRequestedEvent?.Invoke();
        }

        private void btnTeams_Click(object? sender, EventArgs e)
        {
            TeamsManagementRequestedEvent?.Invoke();
        }
    }
}