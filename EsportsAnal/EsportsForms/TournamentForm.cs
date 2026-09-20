using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EsportsCore.Models;
using EsportsCore.Services;

namespace EsportsForms
{
    // главная форма турнирной сетки
    public partial class TournamentForm : Form
    {
        // сервис для получения данных команд и статистики
        private readonly DataService _dataService = new DataService();

        // флаг для защиты от бесконечной рекурсии (StackOverflow)
        private bool _isUpdating = false;

        public TournamentForm()
        {
            InitializeComponent();
        }

        // при загрузке формы заполняем команды
        private void TournamentForm_Load(object sender, EventArgs e)
        {
            InitInitialTeams();
        }

        // инициализация стартовых 8 команд для четвертьфиналов
        private void InitInitialTeams()
        {
            var allTeams = _dataService.GetAllTeams();
            List<string> teamNames = allTeams.Select(t => t.Name).ToList();

            ComboBox[] qfBoxes = new ComboBox[] {
                qf1_teamA, qf1_teamB, qf2_teamA, qf2_teamB,
                qf3_teamA, qf3_teamB, qf4_teamA, qf4_teamB
            };

            _isUpdating = true;

            for (int i = 0; i < qfBoxes.Length && i < teamNames.Count; i++)
            {
                qfBoxes[i].Items.Clear();
                qfBoxes[i].Items.AddRange(teamNames.ToArray());
                qfBoxes[i].SelectedIndex = i; // каждому комбобоксу своя команда
            }

            _isUpdating = false;

            // запускаем расчет сетки
            RunFullCalculation();
        }

        // обработка пары: расчет шансов по среднему винрейте из DataService
        private Team ProcessPair(ComboBox cbA, ComboBox cbB, Label lblA, Label lblB)
        {
            string nameA = cbA.SelectedItem?.ToString();
            string nameB = cbB.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(nameA) || string.IsNullOrEmpty(nameB) || nameA == nameB)
            {
                lblA.Text = "0%";
                lblB.Text = "0%";
                lblA.BackColor = Color.FromArgb(60, 60, 80);
                lblB.BackColor = Color.FromArgb(60, 60, 80);
                return null;
            }

            Team teamA = _dataService.GetTeam(nameA);
            Team teamB = _dataService.GetTeam(nameB);

            // считаем средний винрейт по всем картам команды
            double winrateA = (teamA != null && teamA.MapStats.Count > 0) ? teamA.MapStats.Values.Average(m => m.WinRate) : 50.0;
            double winrateB = (teamB != null && teamB.MapStats.Count > 0) ? teamB.MapStats.Values.Average(m => m.WinRate) : 50.0;

            double chanceA = (winrateA / (winrateA + winrateB)) * 100.0;
            double chanceB = 100.0 - chanceA;

            lblA.Text = $"{chanceA:F0}%";
            lblB.Text = $"{chanceB:F0}%";

            // подсветка: фаворит зелёный, аутсайдер красный
            if (chanceA >= chanceB)
            {
                lblA.BackColor = Color.FromArgb(35, 134, 54);  // зелёный
                lblB.BackColor = Color.FromArgb(200, 35, 51);  // красный
                return teamA;
            }
            else
            {
                lblA.BackColor = Color.FromArgb(200, 35, 51);  // красный
                lblB.BackColor = Color.FromArgb(35, 134, 54);  // зелёный
                return teamB;
            }
        }

        // полный расчет всей сетки с авто-пробросом победителей дальше
        private void RunFullCalculation()
        {
            if (_isUpdating) return;

            _isUpdating = true;

            // 1. Считаем 4 матча 1/4 финала
            Team wQf1 = ProcessPair(qf1_teamA, qf1_teamB, qf1_chanceA, qf1_chanceB);
            Team wQf2 = ProcessPair(qf2_teamA, qf2_teamB, qf2_chanceA, qf2_chanceB);
            Team wQf3 = ProcessPair(qf3_teamA, qf3_teamB, qf3_chanceA, qf3_chanceB);
            Team wQf4 = ProcessPair(qf4_teamA, qf4_teamB, qf4_chanceA, qf4_chanceB);

            // Обновляем доступные команды для полуфиналов (строго из победителей предыдущих этапов)
            UpdateSemiFinalBoxes(sf1_teamA, qf1_teamA, qf1_teamB, wQf1?.Name);
            UpdateSemiFinalBoxes(sf1_teamB, qf2_teamA, qf2_teamB, wQf2?.Name);

            UpdateSemiFinalBoxes(sf2_teamA, qf3_teamA, qf3_teamB, wQf3?.Name);
            UpdateSemiFinalBoxes(sf2_teamB, qf4_teamA, qf4_teamB, wQf4?.Name);

            // 2. Считаем 2 матча 1/2 финала
            Team wSf1 = ProcessPair(sf1_teamA, sf1_teamB, sf1_chanceA, sf1_chanceB);
            Team wSf2 = ProcessPair(sf2_teamA, sf2_teamB, sf2_chanceA, sf2_chanceB);

            // Обновляем доступные команды для финала
            UpdateSemiFinalBoxes(final_teamA, sf1_teamA, sf1_teamB, wSf1?.Name);
            UpdateSemiFinalBoxes(final_teamB, sf2_teamA, sf2_teamB, wSf2?.Name);

            // 3. Считаем Гранд-Финал
            Team champion = ProcessPair(final_teamA, final_teamB, final_chanceA, final_chanceB);

            // Выводим победителя турнира
            if (lblChampion != null)
            {
                lblChampion.Text = champion != null ? $"🏆 ЧЕМПИОН: {champion.Name.ToUpper()}" : "🏆 ЧЕМПИОН: —";
            }

            _isUpdating = false;
        }

        // заполняет комбобокс командами-победителями из предыдущего матча
        private void UpdateSemiFinalBoxes(ComboBox targetCb, ComboBox matchTeamA, ComboBox matchTeamB, string winnerName)
        {
            string currentSelected = targetCb.SelectedItem?.ToString();

            targetCb.Items.Clear();

            // добавляем только те команды, которые участвовали в матче рангом выше
            if (matchTeamA.SelectedItem != null) targetCb.Items.Add(matchTeamA.SelectedItem.ToString());
            if (matchTeamB.SelectedItem != null && matchTeamB.SelectedItem.ToString() != matchTeamA.SelectedItem?.ToString())
            {
                targetCb.Items.Add(matchTeamB.SelectedItem.ToString());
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

        // кнопка открытия детального анализа (Form1)
        private void btnExtraCalculate_Click(object sender, EventArgs e)
        {
            Form1 detailForm = new Form1();
            detailForm.ShowDialog();
        }

        // события изменения выбора в выпадающих списках
        private void TeamsChanged(object sender, EventArgs e)
        {
            RunFullCalculation();
        }
    }
}