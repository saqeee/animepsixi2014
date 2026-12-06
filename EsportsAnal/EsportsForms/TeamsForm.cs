
using Shared;
using Shared.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace EsportsForms
{
    /// <summary>
    /// Пассивное представление для управления командами и статистикой карт
    /// </summary>
    [DesignerCategory("Code")]
    public class TeamsForm : Form, ITeamsView
    {
        private readonly List<MapStatDTO> _shownStats = new List<MapStatDTO>();

        private bool _isUpdatingTeams;
        private string? _selectedTeamName;

        private readonly ListBox listTeams = new ListBox();
        private readonly TextBox txtName = new TextBox();
        private readonly TextBox txtLogo = new TextBox();
        private readonly ListBox listMaps = new ListBox();
        private readonly ComboBox comboMap = new ComboBox();
        private readonly NumericUpDown numWinRate = new NumericUpDown();
        private readonly NumericUpDown numMatches = new NumericUpDown();
        private readonly NumericUpDown numRoundsWon = new NumericUpDown();
        private readonly NumericUpDown numRoundsLost = new NumericUpDown();
        private readonly Label lblStatus = new Label();

        /// <summary>
        /// Возникает при добавлении команды
        /// </summary>
        public event Action<TeamDTO>? AddTeamEvent;

        /// <summary>
        /// Возникает при изменении команды
        /// </summary>
        public event Action<string, TeamDTO>? UpdateTeamEvent;

        /// <summary>
        /// Возникает при удалении команды
        /// </summary>
        public event Action<string>? DeleteTeamEvent;

        /// <summary>
        /// Возникает при выборе команды
        /// </summary>
        public event Action<string?>? TeamSelectionChangedEvent;

        /// <summary>
        /// Возникает при сохранении статистики карты
        /// </summary>
        public event Action<string, MapStatDTO>? SaveMapStatEvent;

        /// <summary>
        /// Возникает при удалении статистики карты
        /// </summary>
        public event Action<string, string>? DeleteMapStatEvent;

        /// <summary>
        /// Создает форму управления командами
        /// </summary>
        public TeamsForm()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            Text = "Управление командами (CRUD)";
            BackColor = Color.FromArgb(24, 24, 37);
            ForeColor = Color.White;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ClientSize = new Size(780, 530);
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            Controls.Add(MakeLabel("Команды", 12, 10));
            StyleInput(listTeams);
            listTeams.BorderStyle = BorderStyle.FixedSingle;
            listTeams.Location = new Point(12, 32);
            listTeams.Size = new Size(200, 440);
            listTeams.SelectedIndexChanged += ListTeams_SelectedIndexChanged;
            Controls.Add(listTeams);

            Controls.Add(MakeLabel("Название", 230, 10));
            StyleInput(txtName);
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Location = new Point(230, 30);
            txtName.Size = new Size(310, 23);
            Controls.Add(txtName);

            Controls.Add(MakeLabel("Логотип", 230, 62));
            StyleInput(txtLogo);
            txtLogo.BorderStyle = BorderStyle.FixedSingle;
            txtLogo.Location = new Point(230, 82);
            txtLogo.Size = new Size(310, 23);
            Controls.Add(txtLogo);

            Label hint = MakeLabel(
                "Путь от папки программы, например Services/logo/navi.png", 230, 108);
            hint.ForeColor = Color.Gray;
            hint.Font = new Font("Segoe UI", 8F);
            Controls.Add(hint);

            Controls.Add(MakeButton("Добавить", 230, 132, 90,
                Color.FromArgb(166, 227, 161), btnAdd_Click));

            Controls.Add(MakeButton("Сохранить", 330, 132, 100,
                Color.FromArgb(203, 166, 247), btnUpdate_Click));

            Controls.Add(MakeButton("Удалить", 440, 132, 90,
                Color.FromArgb(243, 139, 168), btnDelete_Click));

            Controls.Add(MakeButton("Очистить", 540, 132, 90,
                Color.FromArgb(180, 190, 254), btnClear_Click));

            Controls.Add(MakeLabel("Статистика по картам выбранной команды", 230, 182));
            StyleInput(listMaps);
            listMaps.BorderStyle = BorderStyle.FixedSingle;
            listMaps.Location = new Point(230, 204);
            listMaps.Size = new Size(540, 120);
            listMaps.SelectedIndexChanged += ListMaps_SelectedIndexChanged;
            Controls.Add(listMaps);

            Controls.Add(MakeLabel("Карта", 230, 340));
            Controls.Add(MakeLabel("Win Rate, %", 340, 340));
            Controls.Add(MakeLabel("Матчей", 440, 340));
            Controls.Add(MakeLabel("Раунды выиграны", 530, 340));
            Controls.Add(MakeLabel("Раунды проиграны", 650, 340));

            StyleInput(comboMap);
            comboMap.DropDownStyle = ComboBoxStyle.DropDownList;
            comboMap.Location = new Point(230, 360);
            comboMap.Size = new Size(100, 23);
            Controls.Add(comboMap);

            SetupNumber(numWinRate, 340, 90, 100, 1);
            SetupNumber(numMatches, 440, 80, 100000, 0);
            SetupNumber(numRoundsWon, 530, 110, 1000000, 0);
            SetupNumber(numRoundsLost, 650, 110, 1000000, 0);

            Controls.Add(MakeButton("Сохранить карту", 230, 400, 150,
                Color.FromArgb(166, 227, 161), btnSaveMap_Click));

            Controls.Add(MakeButton("Удалить карту", 390, 400, 150,
                Color.FromArgb(243, 139, 168), btnDeleteMap_Click));

            lblStatus.AutoSize = false;
            lblStatus.Location = new Point(12, 485);
            lblStatus.Size = new Size(640, 36);
            Controls.Add(lblStatus);

            Controls.Add(MakeButton("Закрыть", 670, 490, 100,
                Color.FromArgb(180, 190, 254), btnClose_Click));
        }

        private static Label MakeLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.White
            };
        }

        private static Button MakeButton(
            string text, int x, int y, int width, Color color, EventHandler onClick)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 30),
                BackColor = color,
                ForeColor = Color.FromArgb(24, 24, 37),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            button.FlatAppearance.BorderSize = 0;
            button.Click += onClick;

            return button;
        }

        private static void StyleInput(Control control)
        {
            control.BackColor = Color.FromArgb(40, 42, 60);
            control.ForeColor = Color.White;
        }

        private void SetupNumber(
            NumericUpDown box, int x, int width, int maximum, int decimals)
        {
            StyleInput(box);
            box.Minimum = 0;
            box.Maximum = maximum;
            box.DecimalPlaces = decimals;
            box.Location = new Point(x, 360);
            box.Size = new Size(width, 23);
            Controls.Add(box);
        }

        /// <summary>
        /// Отображает список команд и выбирает указанную команду
        /// </summary>
        public void ShowTeams(List<TeamDTO> teams, string? selectedTeamName)
        {
            _isUpdatingTeams = true;

            listTeams.Items.Clear();

            foreach (var team in teams)
            {
                listTeams.Items.Add(team.Name);
            }

            if (selectedTeamName != null)
            {
                listTeams.SelectedIndex =
                    listTeams.Items.IndexOf(selectedTeamName);
            }
            else
            {
                listTeams.SelectedIndex = -1;
            }

            _isUpdatingTeams = false;
        }

        /// <summary>
        /// Отображает выбранную команду и ее статистику
        /// </summary>
        public void ShowSelectedTeam(TeamDTO? team, List<MapStatDTO> stats)
        {
            _selectedTeamName = team?.Name;

            txtName.Text = team?.Name ?? string.Empty;
            txtLogo.Text = team?.Logo ?? string.Empty;

            listMaps.Items.Clear();
            _shownStats.Clear();

            numWinRate.Value = 0;
            numMatches.Value = 0;
            numRoundsWon.Value = 0;
            numRoundsLost.Value = 0;

            foreach (var stat in stats)
            {
                _shownStats.Add(stat);

                listMaps.Items.Add(
                    $"{stat.MapName}: {stat.WinRate:F1}%, матчей " +
                    $"{stat.MatchesPlayed}, раунды {stat.RoundsWon}-{stat.RoundsLost}");
            }
        }

        /// <summary>
        /// Отображает список доступных карт
        /// </summary>
        public void ShowMaps(List<string> maps)
        {
            comboMap.Items.Clear();

            foreach (var map in maps)
            {
                comboMap.Items.Add(map);
            }

            if (comboMap.Items.Count > 0)
            {
                comboMap.SelectedIndex = 0;
            }
        }

        /// <summary>
        /// Показывает сообщение пользователю
        /// </summary>
        public void ShowMessage(string message, bool isError)
        {
            lblStatus.Text = message;
            lblStatus.ForeColor = isError ? Color.OrangeRed : Color.LightGreen;
        }

        private void ListTeams_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isUpdatingTeams)
                return;

            string? name = listTeams.SelectedItem as string;
            TeamSelectionChangedEvent?.Invoke(name);
        }

        private void ListMaps_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int index = listMaps.SelectedIndex;

            if (index < 0 || index >= _shownStats.Count)
                return;

            var stat = _shownStats[index];

            comboMap.SelectedIndex = comboMap.FindStringExact(stat.MapName);
            numWinRate.Value = (decimal)stat.WinRate;
            numMatches.Value = stat.MatchesPlayed;
            numRoundsWon.Value = stat.RoundsWon;
            numRoundsLost.Value = stat.RoundsLost;
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            var team = new TeamDTO(txtName.Text, txtLogo.Text);
            AddTeamEvent?.Invoke(team);
        }

        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (_selectedTeamName == null)
            {
                ShowMessage("Сначала выберите команду в списке.", true);
                return;
            }

            var team = new TeamDTO(txtName.Text, txtLogo.Text);

            UpdateTeamEvent?.Invoke(_selectedTeamName, team);
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedTeamName == null)
            {
                ShowMessage("Сначала выберите команду в списке.", true);
                return;
            }

            var answer = MessageBox.Show(
                $"Удалить команду {_selectedTeamName} вместе со всей статистикой?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer == DialogResult.Yes)
            {
                DeleteTeamEvent?.Invoke(_selectedTeamName);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            if (listTeams.SelectedIndex >= 0)
            {
                listTeams.SelectedIndex = -1;
            }
            else
            {
                TeamSelectionChangedEvent?.Invoke(null);
            }

            ShowMessage(string.Empty, false);
        }

        private void btnSaveMap_Click(object? sender, EventArgs e)
        {
            if (_selectedTeamName == null)
            {
                ShowMessage("Сначала выберите команду в списке.", true);
                return;
            }

            string? map = comboMap.SelectedItem?.ToString();

            if (map == null)
            {
                ShowMessage("Выберите карту.", true);
                return;
            }

            var stat = new MapStatDTO
            {
                MapName = map,
                WinRate = (double)numWinRate.Value,
                MatchesPlayed = (int)numMatches.Value,
                RoundsWon = (int)numRoundsWon.Value,
                RoundsLost = (int)numRoundsLost.Value
            };

            SaveMapStatEvent?.Invoke(_selectedTeamName, stat);
        }

        private void btnDeleteMap_Click(object? sender, EventArgs e)
        {
            if (_selectedTeamName == null)
            {
                ShowMessage("Сначала выберите команду в списке.", true);
                return;
            }

            string? map = comboMap.SelectedItem?.ToString();

            if (map == null)
            {
                ShowMessage("Выберите карту.", true);
                return;
            }

            DeleteMapStatEvent?.Invoke(_selectedTeamName, map);
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
