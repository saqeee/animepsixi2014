using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using EsportsCore.Models;
using EsportsCore.Services;

namespace EsportsForms
{
    /// <summary>
    /// Окно управления командами CRUD
    /// </summary>
    [DesignerCategory("Code")]
    public class TeamsForm : Form
    {
        private readonly DataService _dataService;

        private readonly List<MapStat> _shownStats = new List<MapStat>();

        private readonly ListBox listTeams = new ListBox();

        private readonly TextBox txtName = new TextBox();

        private readonly TextBox txtLogo = new TextBox();

        /// <summary>Список статистики по картам выбранной команды</summary>
        private readonly ListBox listMaps = new ListBox();

        /// <summary>Выбор карты для сохранения или удаления статистики</summary>
        private readonly ComboBox comboMap = new ComboBox();

        /// <summary>Поле WR в процентах</summary>
        private readonly NumericUpDown numWinRate = new NumericUpDown();

        /// <summary>Поле количества матчей</summary>
        private readonly NumericUpDown numMatches = new NumericUpDown();

        /// <summary>Поле выигранных раундов</summary>
        private readonly NumericUpDown numRoundsWon = new NumericUpDown();

        /// <summary>Поле проигранных раундов.</summary>
        private readonly NumericUpDown numRoundsLost = new NumericUpDown();

        /// <summary>Строка с сообщением об ошибке</summary>
        private readonly Label lblStatus = new Label();

        /// <summary>
        /// Создаёт окно и показывает список команд.
        /// </summary>
        public TeamsForm(DataService dataService)
        {
            _dataService = dataService;
            BuildUi();
            RefreshTeams(null);
        }


        /// <summary>
        /// Создает и расставляет все элементы окна
        /// </summary>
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

            // слева: список команд
            Controls.Add(MakeLabel("Команды", 12, 10));
            StyleInput(listTeams);
            listTeams.BorderStyle = BorderStyle.FixedSingle;
            listTeams.Location = new Point(12, 32);
            listTeams.Size = new Size(200, 440);
            listTeams.SelectedIndexChanged += ListTeams_SelectedIndexChanged;
            Controls.Add(listTeams);

            // справа сверху: данные команды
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

            Label hint = MakeLabel("Путь от папки программы, например Services/logo/navi.png", 230, 108);
            hint.ForeColor = Color.Gray;
            hint.Font = new Font("Segoe UI", 8F);
            Controls.Add(hint);

            Controls.Add(MakeButton("Добавить", 230, 132, 90, Color.FromArgb(166, 227, 161), btnAdd_Click));
            Controls.Add(MakeButton("Сохранить", 330, 132, 100, Color.FromArgb(203, 166, 247), btnUpdate_Click));
            Controls.Add(MakeButton("Удалить", 440, 132, 90, Color.FromArgb(243, 139, 168), btnDelete_Click));
            Controls.Add(MakeButton("Очистить", 540, 132, 90, Color.FromArgb(180, 190, 254), btnClear_Click));

            // справа снизу: статистика по картам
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
            comboMap.Items.AddRange(_dataService.GetMaps().ToArray());
            if (comboMap.Items.Count > 0) comboMap.SelectedIndex = 0;
            comboMap.Location = new Point(230, 360);
            comboMap.Size = new Size(100, 23);
            Controls.Add(comboMap);

            SetupNumber(numWinRate, 340, 90, 100, 1);
            SetupNumber(numMatches, 440, 80, 100000, 0);
            SetupNumber(numRoundsWon, 530, 110, 1000000, 0);
            SetupNumber(numRoundsLost, 650, 110, 1000000, 0);

            Controls.Add(MakeButton("Сохранить карту", 230, 400, 150, Color.FromArgb(166, 227, 161), btnSaveMap_Click));
            Controls.Add(MakeButton("Удалить карту", 390, 400, 150, Color.FromArgb(243, 139, 168), btnDeleteMap_Click));

            lblStatus.AutoSize = false;
            lblStatus.Location = new Point(12, 485);
            lblStatus.Size = new Size(640, 36);
            Controls.Add(lblStatus);

            Controls.Add(MakeButton("Закрыть", 670, 490, 100, Color.FromArgb(180, 190, 254), btnClose_Click));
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

        /// <summary>
        /// Создаёт кнопку в стиле остальных окон.
        /// </summary>
        /// <param name="text">Надпись на кнопке.</param>
        /// <param name="x">Позиция по горизонтали.</param>
        /// <param name="y">Позиция по вертикали.</param>
        /// <param name="width">Ширина кнопки.</param>
        /// <param name="color">Цвет кнопки.</param>
        /// <param name="onClick">Обработчик нажатия.</param>
        /// <returns>Готовая кнопка.</returns>
        private static Button MakeButton(string text, int x, int y, int width, Color color, EventHandler onClick)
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

        /// <summary>
        /// Настраивает числовое поле и добавляет его на форму.
        /// </summary>
        /// <param name="box">Числовое поле.</param>
        /// <param name="x">Позиция по горизонтали.</param>
        /// <param name="width">Ширина поля.</param>
        /// <param name="maximum">Максимальное значение.</param>
        /// <param name="decimals">Сколько знаков после запятой показывать.</param>
        private void SetupNumber(NumericUpDown box, int x, int width, int maximum, int decimals)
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
        /// Перечитывает список команд из хранилища и выделяет нужную.
        /// </summary>
        /// <param name="selectName">Название команды, которую надо выделить (null - никакую).</param>
        private void RefreshTeams(string? selectName)
        {
            listTeams.Items.Clear();

            foreach (var team in _dataService.GetAllTeams())
            {
                listTeams.Items.Add(team.Name);
            }

            listTeams.SelectedIndex = selectName == null ? -1 : listTeams.Items.IndexOf(selectName);
            ShowSelectedTeam();
        }

        /// <summary>
        /// Возвращает команду, выбранную в списке.
        /// </summary>
        /// <returns>Команда или null, если ничего не выбрано.</returns>
        private Team? GetSelectedTeam()
        {
            string? name = listTeams.SelectedItem as string;
            return name == null ? null : _dataService.GetTeam(name);
        }

        /// <summary>
        /// Показывает данные выбранной команды в полях и список её карт. Если команда не выбрана, очищает поля.
        /// </summary>
        private void ShowSelectedTeam()
        {
            var team = GetSelectedTeam();

            if (team == null)
            {
                txtName.Text = string.Empty;
                txtLogo.Text = string.Empty;
            }
            else
            {
                txtName.Text = team.Name;
                txtLogo.Text = team.Logo;
            }

            RefreshMaps();
        }

        /// <summary>
        /// Перечитывает список карт выбранной команды.
        /// </summary>
        private void RefreshMaps()
        {
            listMaps.Items.Clear();
            _shownStats.Clear();

            var team = GetSelectedTeam();
            if (team == null) return;

            foreach (var stat in team.MapStats.Values.OrderBy(s => s.MapName))
            {
                _shownStats.Add(stat);
                listMaps.Items.Add($"{stat.MapName}: {stat.WinRate:F1}%, матчей {stat.MatchesPlayed}, раунды {stat.RoundsWon}-{stat.RoundsLost}");
            }
        }

        /// <summary>
        /// Показывает сообщение внизу окна: красным для ошибки, зелёным для успеха.
        /// </summary>
        /// <param name="text">Текст сообщения.</param>
        /// <param name="isError">True, если это ошибка.</param>
        private void ShowStatus(string text, bool isError)
        {
            lblStatus.Text = text;
            lblStatus.ForeColor = isError ? Color.OrangeRed : Color.LightGreen;
        }

        // ---------- обработчики выбора ----------

        /// <summary>
        /// При выборе команды показывает её данные.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void ListTeams_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ShowSelectedTeam();
        }

        /// <summary>
        /// При выборе карты в списке переносит её значения в поля для редактирования.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void ListMaps_SelectedIndexChanged(object? sender, EventArgs e)
        {
            int index = listMaps.SelectedIndex;
            if (index < 0 || index >= _shownStats.Count) return;

            var stat = _shownStats[index];
            comboMap.SelectedIndex = comboMap.FindStringExact(stat.MapName);
            numWinRate.Value = (decimal)stat.WinRate;
            numMatches.Value = stat.MatchesPlayed;
            numRoundsWon.Value = stat.RoundsWon;
            numRoundsLost.Value = stat.RoundsLost;
        }

        // ---------- обработчики кнопок: команды ----------

        /// <summary>
        /// CREATE: добавляет новую команду с названием и логотипом из полей.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!_dataService.AddTeam(txtName.Text, txtLogo.Text, out string error))
            {
                ShowStatus(error, true);
                return;
            }

            string? addedName = _dataService.GetTeam(txtName.Text)?.Name;
            RefreshTeams(addedName);
            ShowStatus($"Команда {addedName} добавлена. Теперь можно внести статистику по картам.", false);
        }

        /// <summary>
        /// UPDATE: сохраняет новые название и логотип выбранной команды.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            var team = GetSelectedTeam();
            if (team == null)
            {
                ShowStatus("Сначала выберите команду в списке.", true);
                return;
            }

            if (!_dataService.UpdateTeam(team.Name, txtName.Text, txtLogo.Text, out string error))
            {
                ShowStatus(error, true);
                return;
            }

            string? newName = _dataService.GetTeam(txtName.Text)?.Name;
            RefreshTeams(newName);
            ShowStatus("Изменения сохранены.", false);
        }

        /// <summary>
        /// DELETE: удаляет выбранную команду после подтверждения.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            var team = GetSelectedTeam();
            if (team == null)
            {
                ShowStatus("Сначала выберите команду в списке.", true);
                return;
            }

            var answer = MessageBox.Show($"Удалить команду {team.Name} вместе со всей статистикой?",
                "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            string deletedName = team.Name;
            if (!_dataService.DeleteTeam(deletedName, out string error))
            {
                ShowStatus(error, true);
                return;
            }

            RefreshTeams(null);
            ShowStatus($"Команда {deletedName} удалена.", false);
        }

        /// <summary>
        /// Снимает выделение и очищает поля, чтобы ввести данные новой команды.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnClear_Click(object? sender, EventArgs e)
        {
            RefreshTeams(null);
            ShowStatus(string.Empty, false);
        }

        // ---------- обработчики кнопок: статистика по картам ----------

        /// <summary>
        /// Сохраняет статистику по выбранной карте: создаёт новую или заменяет существующую.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnSaveMap_Click(object? sender, EventArgs e)
        {
            var team = GetSelectedTeam();
            if (team == null)
            {
                ShowStatus("Сначала выберите команду в списке.", true);
                return;
            }

            string? map = comboMap.SelectedItem?.ToString();
            if (map == null)
            {
                ShowStatus("Выберите карту.", true);
                return;
            }

            var stat = new MapStat
            {
                MapName = map,
                WinRate = (double)numWinRate.Value,
                MatchesPlayed = (int)numMatches.Value,
                RoundsWon = (int)numRoundsWon.Value,
                RoundsLost = (int)numRoundsLost.Value
            };

            if (!_dataService.SaveMapStat(team.Name, stat, out string error))
            {
                ShowStatus(error, true);
                return;
            }

            RefreshMaps();
            ShowStatus($"Статистика по карте {map} сохранена.", false);
        }

        /// <summary>
        /// Удаляет статистику выбранной команды по карте, выбранной в выпадающем списке.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnDeleteMap_Click(object? sender, EventArgs e)
        {
            var team = GetSelectedTeam();
            if (team == null)
            {
                ShowStatus("Сначала выберите команду в списке.", true);
                return;
            }

            string? map = comboMap.SelectedItem?.ToString();
            if (map == null)
            {
                ShowStatus("Выберите карту.", true);
                return;
            }

            if (!_dataService.DeleteMapStat(team.Name, map, out string error))
            {
                ShowStatus(error, true);
                return;
            }

            RefreshMaps();
            ShowStatus($"Статистика по карте {map} удалена.", false);
        }

        /// <summary>
        /// Закрывает окно.
        /// </summary>
        /// <param name="sender">Источник события.</param>
        /// <param name="e">Данные события.</param>
        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
