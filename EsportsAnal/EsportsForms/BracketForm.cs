using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EsportsCore.Models;
using EsportsCore.Services;

namespace EsportsForms
{
    public partial class BracketForm : Form
    {
        private readonly DataService _dataService = new DataService();
        private readonly TournamentService _tournamentService;

        // Внутренний класс для удобного управления карточкой матча
        private class MatchCard
        {
            public Panel MainPanel;
            public ComboBox CbTeamA;
            public ComboBox CbTeamB;
            public Label LblProbA;
            public Label LblProbB;
            public Label LblTitle;
        }

        private MatchCard[] _matches = new MatchCard[7]; // 4 (1/4), 2 (1/2), 1 (Финал)
        private Label _lblChampion;

        public BracketForm()
        {
            InitializeComponent();
            _tournamentService = new TournamentService(_dataService);
            BuildBracketUI();
        }

        private void BuildBracketUI()
        {
            this.Text = "ПЛЕЙ-ОФФ — ESPORTS PREDICTOR 2026";
            this.Size = new Size(1150, 720);
            this.BackColor = Color.FromArgb(15, 18, 28);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Заголовки столбцов
            AddHeaderLabel("1/4 ФИНАЛА", 30, 20, Color.LightGray);
            AddHeaderLabel("1/2 ФИНАЛА", 380, 20, Color.LightGray);
            AddHeaderLabel("🏆 ГРАНД-ФИНАЛ", 730, 20, Color.Gold);

            int[] qfY = { 65, 185, 305, 425 };
            int[] sfY = { 125, 365 };
            int finalY = 245;

            var allTeams = _dataService.GetAllTeams();

            // 1. Создаем 4 карточки 1/4 финала
            for (int i = 0; i < 4; i++)
            {
                _matches[i] = CreateMatchCard($"Матч #{i + 1} (1/4)", 30, qfY[i]);
                PopulateComboBox(_matches[i].CbTeamA, allTeams);
                PopulateComboBox(_matches[i].CbTeamB, allTeams);

                if (i * 2 < allTeams.Count) _matches[i].CbTeamA.SelectedIndex = i * 2;
                if (i * 2 + 1 < allTeams.Count) _matches[i].CbTeamB.SelectedIndex = i * 2 + 1;
            }

            // 2. Создаем 2 карточки 1/2 финала
            for (int i = 0; i < 2; i++)
            {
                int matchIdx = 4 + i;
                _matches[matchIdx] = CreateMatchCard($"Полуфинал #{i + 1}", 380, sfY[i]);
                PopulateComboBox(_matches[matchIdx].CbTeamA, allTeams);
                PopulateComboBox(_matches[matchIdx].CbTeamB, allTeams);
            }

            // 3. Создаем карточку Гранд-Финала
            _matches[6] = CreateMatchCard("🏆 ГРАНД-ФИНАЛ", 730, finalY, isFinal: true);
            PopulateComboBox(_matches[6].CbTeamA, allTeams);
            PopulateComboBox(_matches[6].CbTeamB, allTeams);

            // Метка Чемпиона под финалом
            _lblChampion = new Label
            {
                Location = new Point(730, finalY + 115),
                Size = new Size(290, 40),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.Gold,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(25, 30, 45)
            };
            this.Controls.Add(_lblChampion);

            // Кнопка полного авторасчета
            Button btnCalculate = new Button
            {
                Text = "⚡ РАССЧИТАТЬ ВСЮ СЕТКУ",
                Location = new Point(30, 580),
                Size = new Size(290, 50),
                BackColor = Color.FromArgb(0, 140, 240),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.Click += BtnCalculateAll_Click;
            this.Controls.Add(btnCalculate);

            // Кнопка перехода к детальному анализу по картам
            Button btnDetail = new Button
            {
                Text = "🔍 ДОП. СВЕДЕНИЯ (Анализ по картам)",
                Location = new Point(730, 580),
                Size = new Size(290, 50),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnDetail.FlatAppearance.BorderSize = 0;
            btnDetail.Click += (s, e) =>
            {
                Form1 detailForm = new Form1();
                detailForm.ShowDialog();
            };
            this.Controls.Add(btnDetail);

            // Первичный расчет при запуске
            CalculateAllBracket();
        }

        private MatchCard CreateMatchCard(string title, int x, int y, bool isFinal = false)
        {
            Panel pnl = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(290, 100),
                BackColor = isFinal ? Color.FromArgb(35, 35, 55) : Color.FromArgb(28, 32, 48),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblTitle = new Label
            {
                Text = title,
                Location = new Point(5, 3),
                Size = new Size(280, 18),
                Font = new Font("Segoe UI", 8, FontStyle.Bold),
                ForeColor = isFinal ? Color.Gold : Color.Gray
            };
            pnl.Controls.Add(lblTitle);

            // Элементы Команды А
            ComboBox cbA = new ComboBox
            {
                Location = new Point(8, 25),
                Size = new Size(180, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(40, 45, 65),
                ForeColor = Color.White
            };
            Label lblProbA = new Label
            {
                Location = new Point(192, 25),
                Size = new Size(88, 25),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(45, 50, 70)
            };

            // Элементы Команды B
            ComboBox cbB = new ComboBox
            {
                Location = new Point(8, 60),
                Size = new Size(180, 25),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(40, 45, 65),
                ForeColor = Color.White
            };
            Label lblProbB = new Label
            {
                Location = new Point(192, 60),
                Size = new Size(88, 25),
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(45, 50, 70)
            };

            pnl.Controls.Add(cbA);
            pnl.Controls.Add(lblProbA);
            pnl.Controls.Add(cbB);
            pnl.Controls.Add(lblProbB);

            this.Controls.Add(pnl);

            var card = new MatchCard
            {
                MainPanel = pnl,
                CbTeamA = cbA,
                CbTeamB = cbB,
                LblProbA = lblProbA,
                LblProbB = lblProbB,
                LblTitle = lblTitle
            };

            // Обработка ручного клика/выбора в ЛЮБОМ ComboBox
            cbA.SelectedIndexChanged += (s, e) => UpdateSingleCard(card);
            cbB.SelectedIndexChanged += (s, e) => UpdateSingleCard(card);

            return card;
        }

        private void PopulateComboBox(ComboBox cb, List<Team> teams)
        {
            cb.Items.Clear();
            foreach (var t in teams)
            {
                cb.Items.Add(t.Name);
            }
        }

        private void UpdateSingleCard(MatchCard card)
        {
            string nameA = card.CbTeamA.SelectedItem?.ToString();
            string nameB = card.CbTeamB.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(nameA) || string.IsNullOrEmpty(nameB) || nameA == nameB)
            {
                card.LblProbA.Text = "-";
                card.LblProbA.BackColor = Color.FromArgb(45, 50, 70);
                card.LblProbB.Text = "-";
                card.LblProbB.BackColor = Color.FromArgb(45, 50, 70);
                return;
            }

            var teamA = _dataService.GetTeam(nameA);
            var teamB = _dataService.GetTeam(nameB);

            var matchResult = _tournamentService.PredictMatch(teamA, teamB);

            card.LblProbA.Text = $"{matchResult.ProbabilityA:F0}%";
            card.LblProbB.Text = $"{matchResult.ProbabilityB:F0}%";

            // Подсветка: Зеленая плашка — фаворит, Красная — аутсайдер
            if (matchResult.Winner == teamA)
            {
                card.LblProbA.BackColor = Color.FromArgb(35, 140, 60); // Зелёный
                card.LblProbB.BackColor = Color.FromArgb(170, 40, 50);  // Красный
            }
            else
            {
                card.LblProbA.BackColor = Color.FromArgb(170, 40, 50);  // Красный
                card.LblProbB.BackColor = Color.FromArgb(35, 140, 60); // Зелёный
            }

            // Обновление чемпиона при изменениях в финале
            if (card == _matches[6] && matchResult.Winner != null)
            {
                _lblChampion.Text = $"🏆 ЧЕМПИОН: {matchResult.Winner.Name.ToUpper()}";
            }
        }

        private void BtnCalculateAll_Click(object sender, EventArgs e)
        {
            CalculateAllBracket();
        }

        private void CalculateAllBracket()
        {
            // 1. Расчет 1/4 финала
            for (int i = 0; i < 4; i++)
            {
                UpdateSingleCard(_matches[i]);
            }

            // 2. Авто-подстановка победителей 1/4 в 1/2 финала
            SetCbWinner(_matches[0], _matches[4].CbTeamA);
            SetCbWinner(_matches[1], _matches[4].CbTeamB);
            SetCbWinner(_matches[2], _matches[5].CbTeamA);
            SetCbWinner(_matches[3], _matches[5].CbTeamB);

            UpdateSingleCard(_matches[4]);
            UpdateSingleCard(_matches[5]);

            // 3. Авто-подстановка победителей 1/2 в Финал
            SetCbWinner(_matches[4], _matches[6].CbTeamA);
            SetCbWinner(_matches[5], _matches[6].CbTeamB);

            UpdateSingleCard(_matches[6]);
        }

        private void SetCbWinner(MatchCard sourceMatch, ComboBox targetCb)
        {
            string nameA = sourceMatch.CbTeamA.SelectedItem?.ToString();
            string nameB = sourceMatch.CbTeamB.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(nameA) || string.IsNullOrEmpty(nameB)) return;

            var teamA = _dataService.GetTeam(nameA);
            var teamB = _dataService.GetTeam(nameB);
            var matchResult = _tournamentService.PredictMatch(teamA, teamB);

            if (matchResult.Winner != null)
            {
                targetCb.SelectedItem = matchResult.Winner.Name;
            }
        }

        private void AddHeaderLabel(string text, int x, int y, Color color)
        {
            Label lbl = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = color
            };
            this.Controls.Add(lbl);
        }
    }
}