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

        private ComboBox[] _qfComboBoxes = new ComboBox[8];

        public BracketForm()
        {
            InitializeComponent();
            _tournamentService = new TournamentService(_dataService);
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text = "ПЛЕЙ-ОФФ — IEM COLOGNE MAJOR";
            this.Size = new Size(1000, 650);
            this.BackColor = Color.FromArgb(20, 24, 38);
            this.StartPosition = FormStartPosition.CenterScreen;

            var teams = _dataService.GetAllTeams();

            // Заголовки этапов
            AddLabel("1/4 ФИНАЛА", 30, 20, 14, Color.White);
            AddLabel("1/2 ФИНАЛА", 340, 20, 14, Color.White);
            AddLabel("ГРАНД-ФИНАЛ", 650, 20, 14, Color.Gold);

            // 1/4 Финала: 8 выпадающих списков
            int topOffset = 70;
            for (int i = 0; i < 8; i++)
            {
                var cb = new ComboBox
                {
                    Location = new Point(30, topOffset + (i * 55) + (i % 2 == 1 ? 15 : 0)),
                    Size = new Size(160, 28),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold)
                };

                foreach (var t in teams) cb.Items.Add(t.Name);
                if (i < teams.Count) cb.SelectedIndex = i;

                _qfComboBoxes[i] = cb;
                this.Controls.Add(cb);
            }

            // Кнопка расчета сетки
            Button btnCalculate = new Button
            {
                Text = "РАССЧИТАТЬ СЕТКУ",
                Location = new Point(30, 530),
                Size = new Size(200, 45),
                BackColor = Color.FromArgb(0, 150, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };
            btnCalculate.Click += BtnCalculate_Click;
            this.Controls.Add(btnCalculate);

            // Кнопка открытия 2-й формы (детального анализа по картам)
            Button btnDetail = new Button
            {
                Text = "🔍 ДОП. СВЕДЕНИЯ (Анализ маппула)",
                Location = new Point(680, 530),
                Size = new Size(270, 45),
                BackColor = Color.FromArgb(40, 167, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnDetail.Click += (s, e) =>
            {
                Form1 detailForm = new Form1();
                detailForm.ShowDialog();
            };
            this.Controls.Add(btnDetail);

            CalculateAndRenderBracket();
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            CalculateAndRenderBracket();
        }

        private void CalculateAndRenderBracket()
        {
            var oldDynamicLabels = this.Controls.OfType<Label>().Where(l => l.Tag?.ToString() == "dynamic").ToList();
            foreach (var l in oldDynamicLabels) this.Controls.Remove(l);

            List<Team> selectedTeams = new List<Team>();
            for (int i = 0; i < 8; i++)
            {
                string name = _qfComboBoxes[i].SelectedItem?.ToString();
                selectedTeams.Add(_dataService.GetTeam(name));
            }

            var result = _tournamentService.CalculateBracket(selectedTeams);

            // 1/2 финала
            int sfTop = 100;
            for (int i = 0; i < 2; i++)
            {
                var match = result.SemiFinals[i];
                RenderMatchResult(match, 340, sfTop + (i * 180));
            }

            // Гранд-Финал
            RenderMatchResult(result.GrandFinal, 650, 190, true);
        }

        // Исправлена опечатка в объявлении типа: bool isFinal = false
        private void RenderMatchResult(BracketMatch match, int x, int y, bool isFinal = false)
        {
            if (match == null) return;

            string textA = $"{match.TeamA?.Name ?? "TBD"} ({match.ProbabilityA:F0}%)";
            string textB = $"{match.TeamB?.Name ?? "TBD"} ({match.ProbabilityB:F0}%)";

            Color colorA = match.Winner == match.TeamA ? Color.LimeGreen : Color.Crimson;
            Color colorB = match.Winner == match.TeamB ? Color.LimeGreen : Color.Crimson;

            AddDynamicLabel(textA, x, y, 11, colorA);
            AddDynamicLabel(textB, x, y + 30, 11, colorB);

            if (isFinal && match.Winner != null)
            {
                AddDynamicLabel($"🏆 ЧЕМПИОН: {match.Winner.Name}", x, y + 80, 13, Color.Gold);
            }
        }

        private Label AddLabel(string text, int x, int y, float size, Color color)
        {
            Label lbl = new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", size, FontStyle.Bold),
                ForeColor = color
            };
            this.Controls.Add(lbl);
            return lbl;
        }

        private void AddDynamicLabel(string text, int x, int y, float size, Color color)
        {
            Label lbl = AddLabel(text, x, y, size, color);
            lbl.Tag = "dynamic";
        }
    }
}