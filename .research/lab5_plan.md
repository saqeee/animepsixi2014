# План выполнения лабораторной работы №5 (MVVM / ViewModelFirst)

## 0. Что требуется по методичке и лекции
- Создать **новый WPF-проект View** (net10.0-windows, UseWPF). В code-behind окон — только конструктор/InitializeComponent; DataContext задаётся в базовом View.
- В новом View сделать `ViewManager` и базовый класс `View`.
- В старом слое Presenter **или в новом проекте** сделать базовый `ViewModel` (INotifyPropertyChanged + события готовности/запроса закрытия), наследников под окна и `ViewModelManager`.
- **Не изменять** DataAccessLayer, EsportsCore (Model + BL) и существующую бизнес-логику.
- Реализовать `INotifyPropertyChanged` в DTO (Shared/DTO), а не в доменных сущностях. ViewModel работает именно с DTO, списки DTO — через `BindingList<T>`.
- После вызова бизнес-функций синхронизировать DTO с моделью: перечитывать данные через сервисы, сохранять выбранные элементы, обновлять связанные окна.
- **ViewModelFirst**: сначала создаётся и инициализируется ViewModel, затем ViewManager получает событие о готовой VM и создаёт соответствующее окно. VM не знает о View.
- **Без рефлексии и без object в новом коде**: не использовать `typeof`, `GetType`, `Activator`, `GetProperty`, `DependencyProperty`, `ICommand.Execute(object)`, не объявлять параметры/поля/коллекции типа `object`.
- Стандартный `ICommand` имеет `Execute(object?)`, поэтому взять приём однокурсников: собственный типизированный `IUiCommand` без параметров + `RelayCommand` + `ActionButton` с обычным CLR-свойством `ActionCommand`.

## 1. Что именно взято из проекта однокурсников Pizza-main (только ЛР5)
Смотреть нужно на:
- `PizzaWpf/App.xaml.cs`, `PizzaWpf/Views/View.cs`, `PizzaWpf/Views/ViewManager.cs`;
- `PizzaWpf/Controls/ActionButton.cs`;
- `PizzaWpf/Views/MainWindow.xaml`, `PizzaEditWindow.xaml`, `DiscountsWindow.xaml` (образец разметки и code-behind);
- `Presenter/ViewModel.cs`, `Presenter/ViewModelManager.cs`, `Presenter/RelayCommand.cs`;
- `Presenter/PizzaListViewModel.cs`, `Presenter/PizzaEditViewModel.cs`, `Presenter/DiscountsViewModel.cs`;
- `Shared/PizzaDto.cs`, `Shared/DiscountDto.cs`, `Presenter/DtoMapper.cs`, `Presenter/CompositionRoot.cs`;
- пояснения `INSTALL_MVVM.txt`.

Не относятся к ЛР5 и игнорируются: `EmployeeLibrary`, `EmployeeApp` (другие паттерны), старые WinForms/консольные представления, `README_LR4.md`.

Ключевые приёмы эталона:
1. `ViewModel` наследует `INotifyPropertyChanged`, содержит `Ready`/`CloseRequested`, `Initialize()`, `SetField<T>`, `NotifyReady()`, `RequestClose()`.
2. `ViewModelManager` создаёт главную VM, регистрирует дочерние VM по событиям навигации, подписывается на `Ready`/`CloseRequested`, после закрытия окна отписывается и удаляет VM.
3. `ViewManager` подписан на события `ViewModelManager`; по типу VM через обычный `is` создаёт конкретное окно, передаёт VM в базовый `View` (там `DataContext = VM`), назначает команды именованным `ActionButton`, выставляет `Owner`/главное окно, хранит `Dictionary<ViewModel, View>`, при закрытии главного закрывает дочерние и завершает приложение.
4. `ActionButton : Button` хранит `IUiCommand? ActionCommand` (CLR-свойство, не DependencyProperty), подписывается на `CanExecuteChanged`, в `OnClick()` вызывает `Execute()` без параметров.
5. DTO реализуют INPC; в VM используются `BindingList<PizzaDto>`/`BindingList<DiscountDto>`; при обновлении список временно отключает уведомления, очищается, заполняется заново, затем `ResetBindings()`; выбор сохраняется по Id.
6. Дочерние VM (редактирование/скидки) вызывают бизнес-методы, валидируют ввод и получают callback обновления главной VM; после изменений в модели список перечитывается из сервиса.
7. В окнах эталона code-behind содержит только конструктор и `InitializeComponent()`, команды назначает `ViewManager`.
8. Оговорка эталона: в старых MVP-презентерах уже есть `object? sender`, а в нетронутом DAL — рефлексия; сам WPF Binding внутри платформы тоже использует рефлексию. Запрет относится к новому WPF/VM-коду; DAL/Model/BL по условию трогать нельзя.

## 2. Что сейчас есть в нашем проекте
Корень решения: `C:/Users/eshba/source/repos/saqeee/animepsixi2014/EsportsAnal/EsportsAnal.slnx`; проекты на .NET 10.
- `DataAccessLayer` — DAL (репозитории, UnitOfWork, SQLite); не трогаем.
- `EsportsCore` — доменные модели (`Team`, `MapStat`) и бизнес-сервисы (`DataService`, `TeamComparisonService`, `TournamentService`, валидаторы); не трогаем.
- `Shared` — DTO (`TeamDTO`, `MapStatDTO`, `ComparisonDTO`, `TournamentBracketDTO`, `TournamentMatchDTO`) и интерфейсы представлений MVP. DTO пока **не реализуют INotifyPropertyChanged**.
- `EsportsPresenter` — три MVP-презентера (`TournamentPresenter`, `Form1Presenter`, `TeamsPresenter`); в новых файлах не переиспользуем их как слой VM (в них есть `object? sender`).
- `EsportsForms` — WinForms-представления: `TournamentForm` (главное окно, турнирная сетка на 8 команд), `Form1` (сравнение двух команд по карте), `TeamsForm` (CRUD команд + статистика по картам).
- `EsportsBT` — композиционный корень: Ninject, `SimpleConfigModule`, `AplliBT.Run`, сидирование БД через `DatabaseSeeder`.
- `EsportsConsole` — консольная версия; для ЛР5 не используется.

Сервисные контракты, с которыми будет работать VM (без изменений в BL): `ITeamQueryService.GetAllTeams()/GetTeam(name)/GetMaps()`, `ITeamEditorService.AddTeam/UpdateTeam/DeleteTeam/SaveMapStat/DeleteMapStat` + событие `DataChanged`, `ITeamComparisonService.Compare(teamAName, teamBName, mapName)`, `ITournamentService.PredictMatch(teamA, teamB)`/`CalculateBracket`. Сейчас `TournamentPresenter` сам собирает сетку и вызывает `PredictMatch`; эту презентационную оркестрацию повторить в `TournamentViewModel`, не меняя алгоритмы BL.

## 3. Целевая архитектура для нашего решения
Добавить два новых проекта (оба включить в `EsportsAnal.slnx`):

### 3.1. `EsportsViewModels` (net10.0, class library) — новый слой VM
Ссылки: `EsportsCore`, `Shared`. Не ссылается на WPF/WinForms. Внутри:
- `ViewModel.cs` — абстрактный базовый класс: `INotifyPropertyChanged`, `event Action<ViewModel>? Ready`, `event Action<ViewModel>? CloseRequested`, `Initialize()`, `SetField<T>`, `OnPropertyChanged`, `NotifyReady()`, `RequestClose()`, при необходимости `Dispose()` для отписки от событий BL.
- `ViewModelManager.cs` — создаёт главную `TournamentViewModel` через `IAppServices`, регистрирует дочерние VM по событиям `ComparisonRequested`/`TeamsRequested`, вызывает `Initialize()`, поднимает события `ViewModelReady`/`ViewModelCloseRequested`; после `NotifyViewClosed` удаляет VM и отписывает события. Здесь же централизованная синхронизация: подписка на `TeamEditor.DataChanged` через лямбду `(_, e) => HandleDataChanged(e)` (имя `object` не пишем) и вызовы `RefreshFromModel` у активных VM.
- `RelayCommand.cs` — типизированный `IUiCommand` (`event Action? CanExecuteChanged; bool CanExecute(); void Execute();`) и `RelayCommand`; никаких `object`-параметров.
- `PresentationMapper.cs` — преобразования доменных `Team`/`MapStat`/результатов `CompareResult`/`TourMatch` в DTO и обратно (например, DTO -> `new MapStat` перед вызовом `SaveMapStat`); бизнес-валидация остаётся в BL.
- `TournamentViewModel.cs`, `ComparisonViewModel.cs`, `TeamsViewModel.cs` — конкретные VM (ниже).

### 3.2. `EsportsWpf` (net10.0-windows, WinExe, UseWPF=true) — новый слой View
Ссылки: `EsportsViewModels`, `EsportsBT` (только запуск/композиция), `EsportsCore` (интерфейсы сервисов), `Shared` (DTO). Не ссылается на `EsportsForms`. Внутри:
- `App.xaml` / `App.xaml.cs`: в `OnStartup` собрать сервисы существующим способом (`SimpleConfigModule(DataAccessFactory.CreateUnitOfWork)`, `StandardKernel`, `DatabaseSeeder.SeedIfEmpty()`, `IAppServices`), создать `ViewManager(services)` и вызвать `Start()`; в `OnExit` освободить VM-менеджер, подписки, kernel/БД.
- `Views/View.cs`: `public class View : Window`, конструктор принимает конкретную `ViewModel`, сохраняет её и ставит `DataContext = viewModel`, событие `ViewClosed` в `OnClosed`.
- `Views/ViewManager.cs`: подписан на `ViewModelReady`/`ViewModelCloseRequested`; создаёт нужное окно через `is`-паттерн; назначает команды именованным кнопкам; для главного окна ставит `Application.Current.MainWindow`, для дочерних — `Owner`; хранит словарь VM->View; при закрытии дочернего уведомляет `ViewModelManager`, при закрытии главного закрывает дочерние и вызывает `Application.Current.Shutdown()`; отписывается в `Dispose()`.
- `Controls/ActionButton.cs`: копия приёма эталона (`IUiCommand? ActionCommand`, CLR-свойство, подписка на `CanExecuteChanged`, вызов в `OnClick()`), без DependencyProperty/рефлексии.
- `Views/TournamentWindow.xaml(.cs)` (главное), `ComparisonWindow.xaml(.cs)`, `TeamsWindow.xaml(.cs)`: XAML с `{Binding ...}` к VM, code-behind — только конструктор + `InitializeComponent()`.
- `Converters/`: WPF-конвертеры для логотипа (путь -> ImageSource, загрузка из `AppContext.BaseDirectory` с заглушкой при отсутствии, по аналогии с `Form1.LoadLogo/CreatePlaceholder`), при необходимости форматирование/подсветка исходов матчей. Вся визуальная логика — в View-слое.
- `Services/WpfDialogService.cs` + типизированный интерфейс подтверждения (например `IConfirmationService` в VM-проекте): для подтверждения удаления команды, т.к. MessageBox не должен вызываться из VM. Передаётся через `ViewManager`/`ViewModelManager` в `TeamsViewModel`.

### 3.3. Изменение `Shared` (только DTO)
- Реализовать `INotifyPropertyChanged` с приватными полями и `SetField` во всех DTO, которые привязаны/обновляются: `TeamDTO`, `MapStatDTO`, `ComparisonDTO`, `TournamentMatchDTO`, `TournamentBracketDTO`. Инициализировать строковые свойства `string.Empty`, вложенные DTO/списки — безопасными значениями.
- Сохранить существующие имена свойств, конструктор `TeamDTO(string name, string logo)` и типы коллекций, чтобы не сломать старые WinForms/презентеры/консоль.
- В VM использовать `BindingList<TeamDTO>` (списки команд) и `BindingList<MapStatDTO>` (статистика выбранной команды); при желании `BindingList<TournamentMatchDTO>` для матчей. Событие INPC у DTO обеспечит обновление отдельных строк без пересоздания списка.

### 3.4. Композиция `EsportsBT`
- Добавить в `EsportsBT` небольшой `MvvmCompositionRoot`/фабрику запуска: создаёт kernel с существующим `SimpleConfigModule(DataAccessFactory.CreateUnitOfWork)`, сидирует БД, возвращает `IAppServices` и `Dispose` для освобождения kernel. Существующий `AplliBT.Run`, `SimpleConfigModule` и `EsportsConsole`/WinForms не менять по смыслу.

Итоговая схема зависимостей:
`EsportsWpf (View, XAML, ViewManager, ActionButton)` -> `EsportsViewModels (ViewModel, ViewModelManager, команды)` -> `EsportsCore (BL/Model, без изменений) + Shared (DTO с INPC)`; `EsportsWpf` -> `EsportsBT (композиция)` -> Ninject/сервисы/DAL.
`EsportsForms`, `EsportsPresenter`, `EsportsConsole` остаются существующими MVP-реализациями; новый WPF их не использует.

## 4. Поведение конкретных ViewModel
### 4.1. `TournamentViewModel` (главное окно, аналог `TournamentPresenter`/`TournamentForm`)
- Свойства: `BindingList<TeamDTO> Teams` (или список имён/команд для ComboBox), коллекции `QuarterFinals` (4), `SemiFinals` (2), `GrandFinal` (1) с DTO `TournamentMatchDTO`, `ChampionName`, `StatusMessage`; команды `OpenComparisonCommand`, `OpenTeamsCommand`; события `ComparisonRequested`/`TeamsRequested` для `ViewModelManager`.
- `Initialize()`: загрузить команды через `TeamQuery.GetAllTeams()`, преобразовать в DTO, заполнить 8 стартовых слотов QF первыми командами (как `ShowInitialTeams` в WinForms), пересчитать сетку, затем `NotifyReady()`.
- При изменении выбора команд в матчах пересчитывать сетку: для QF — через `PredictMatch` по выбранным командам; для SF/Final — варианты формировать из победителей/участников предыдущих пар, сохранять пользовательский выбор, если он допустим, иначе брать победителя предыдущего матча/первый вариант (как `ChooseTeam`/`GetPairOptions` в текущем презентере); заполнять вероятности, `TeamAIsWinner`, `WinnerName`, `ChampionName`; обновлять свойства DTO (INPC) без замены объектов, чтобы не терять привязки.
- Синхронизация: при `DataChanged` — `TeamAdded/Updated/Deleted`: перечитать команды и пересобрать стартовые слоты + пересчитать; `MapStatSaved/Deleted`: пересчитать текущий выбор. Сохранить сообщения/поведение существующего презентера.
- Навигация: команды не создают окна сами, а поднимают события, которые обрабатывает `ViewModelManager` (создаёт `ComparisonViewModel`/`TeamsViewModel`).

### 4.2. `ComparisonViewModel` (аналог `Form1Presenter`/`Form1`)
- Свойства: `BindingList<TeamDTO> Teams`; `SelectedTeamA`/`SelectedTeamB` (или имена); `BindingList<string> Maps`/`string SelectedMap`; `TeamALogoPath`/`TeamBLogoPath`; результат `ComparisonDTO Result` (или отдельные свойства результата: победитель, сообщение, разница, статистика A/B); `StatusMessage`; команда `CalculateCommand` (и, при необходимости, `RefreshCommand`).
- `Initialize()`: загрузить команды и карты из `ITeamQueryService`, по умолчанию выбрать A=первая, B=вторая (как текущий `Form1.ShowTeams`), карту=первая, обновить логотипы через `TeamQuery.GetTeam(name).Logo`, `NotifyReady()`.
- Изменение выбора A/B обновляет путь логотипа соответствующей команды (INPC). `Calculate`: проверить, что обе команды и карта выбраны, команды различаются; вызвать `_services.Comparison.Compare(...)`; преобразовать `CompareResult` + StatA/StatB в `ComparisonDTO`/`MapStatDTO`; вывести победителя, сообщение, разницу, статистику или текст ошибки. Проверки — в VM, а не в code-behind.
- Синхронизация по `DataChanged`: `TeamAdded/Updated/Deleted` — перечитать команды/карты, сохранить выбор по имени, обновить логотипы; `MapStatSaved/Deleted` — сбросить/инвалидировать прошлый результат с сообщением «Статистика изменилась. Выполните сравнение повторно.» (как в `Form1Presenter`).

### 4.3. `TeamsViewModel` (аналог `TeamsPresenter`/`TeamsForm`)
- Свойства: `BindingList<TeamDTO> Teams`; `TeamDTO? SelectedTeam`; `string TeamName`, `string TeamLogo`; `BindingList<MapStatDTO> SelectedTeamStats`; `BindingList<string> AvailableMaps`; `string? SelectedMap`; `string? SelectedStat…` (для выбора сохранённой статистики); строковые поля ввода `WinRateText`, `MatchesText`, `RoundsWonText`, `RoundsLostText` (парсинг в VM с `CultureInfo.CurrentCulture`, без NumericUpDown); `StatusMessage`, `IsError`; команды `AddTeamCommand`, `UpdateTeamCommand`, `DeleteTeamCommand`, `ClearSelectionCommand`, `SaveMapStatCommand`, `DeleteMapStatCommand`, `CloseCommand`.
- `Initialize()`: загрузить карты `TeamQuery.GetMaps()` и команды `GetAllTeams()` -> DTO; выбрать ничего; `NotifyReady()`.
- Выбор команды: загрузить её DTO и статистику по картам (упорядочить по `MapName`, как сейчас), заполнить поля; сбросить числовые/строковые поля ввода в 0/пусто. Очистка выбора — сбросить команду, статистику и поля.
- `AddTeam`/`UpdateTeam`/`DeleteTeam`: сформировать DTO, вызвать соответствующие методы `ITeamEditorService`; при ошибке показать `error` в `StatusMessage`/`IsError`; при успехе — дождаться `DataChanged`/перечитать данные, сохранить выбранную команду по имени, показать сообщение. Удаление команды — через типизированный сервис подтверждения (реализация MessageBox в WPF-слое), как сейчас в `TeamsForm.btnDelete_Click`.
- `SaveMapStat`/`DeleteMapStat`: проверить выбор команды/карты и корректность чисел (0..100 для WR, неотрицательные счётчики; BL-валидация остаётся в сервисе), создать `MapStat` из DTO/полей и вызвать `TeamEditor.SaveMapStat/DeleteMapStat`; после успеха перечитать статистику выбранной команды/команд; вывести сообщение об ошибке/успехе. При выборе строки статистики заполнять поля ввода сохранёнными значениями.
- Синхронизация: подписка на `TeamEditor.DataChanged`; `TeamAdded/Updated` -> обновить список, выделить команду по имени; `TeamDeleted` -> сбросить выбор; `MapStatSaved/Deleted` -> обновить статистику выбранной команды; при закрытии отписаться.

## 5. Порядок реализации (пошагово)
1. Зафиксировать/проверить чистоту рабочей копии; не менять `DataAccessLayer`, `EsportsCore`, `EsportsForms`, старые `EsportsPresenter`-файлы, `EsportsConsole` по смыслу.
2. Обновить только `Shared/DTO/*`: добавить INPC, аккуратно инициализировать строки/коллекции; проверить, что старые проекты компилируются с новыми DTO.
3. Создать проект `EsportsViewModels` и добавить в решение; реализовать `ViewModel`, `IUiCommand`/`RelayCommand`, `ViewModelManager`, `PresentationMapper`.
4. Реализовать `TournamentViewModel` (первым, как главную), затем `ComparisonViewModel`, затем `TeamsViewModel`; покрыть навигационные события, синхронизацию с `DataChanged`, валидацию ввода.
5. Добавить в `EsportsBT` композиционную фабрику для получения `IAppServices`/Ninject kernel и сидирования БД для нового WPF-запуска.
6. Создать проект `EsportsWpf` и добавить в решение: `App`, `View`, `ViewManager`, `ActionButton`, конвертеры, сервис диалогов; реализовать три окна XAML с привязками и code-behind только из конструктора и `InitializeComponent()`.
7. Назначить `EsportsWpf` запускаемым проектом; собрать решение (`dotnet build`), исправить ошибки/предупреждения, убедиться, что WPF-запуск создаёт БД/сидирует данные так же, как текущий `AplliBT.Run`.
8. Провести ручное тестирование по сценариям ниже и статическую проверку требований; проверить `git diff`, что DAL/EsportsCore не изменены, а Shared изменён только в DTO.
9. При желании оформить краткий `README_LR5.md`: запуск `EsportsWpf`, схема слоёв, где реализованы ViewManager/ViewModelManager, и пояснение про отсутствие рефлексии/`object` в новом коде.

## 6. Проверка результата
Функциональные сценарии:
- Запуск: главное окно `TournamentWindow` открывается из VM-first цепочки; данные команд загружены; ошибок БД/DI нет.
- Турнир: 4 четвертьфинала, 2 полуфинала, финал; выбор команд пересчитывает вероятности/победителей; варианты следующих раундов строятся из победителей; чемпион обновляется; ручной выбор в следующем раунде сохраняется, если допустим.
- Сравнение: A/B по умолчанию разные; список карт; логотипы/заглушки; расчёт выводит победителя, разницу, статистику; ошибки пустого выбора/одинаковых команд показываются в UI.
- Команды: добавление/переименование/смена логотипа/удаление с подтверждением; выбор команды заполняет поля и статистику; сохранение/удаление статистики по карте с валидацией; очистка выбора; закрытие окна без утечек подписок.
- Синхронизация: после изменения команд в `TeamsWindow` обновляются список/сетка в главном окне и список в окне сравнения; после изменения статистики главное окно пересчитывает турнир, а окно сравнения инвалидирует старый результат; повторное открытие дочерних окон работает.

Статическая проверка нового кода (`EsportsWpf/**`, `EsportsViewModels/**`):
- Нет `typeof`, `GetType`, `GetProperties`, `PropertyInfo`, `Activator`, `DependencyProperty`, `GetValue`, `SetValue`, `ICommand`; нет объявлений/полей/параметров/приведений `object`.
- В code-behind WPF-окон нет обработчиков событий/бизнес-логики — только конструктор + `InitializeComponent()`; `DataContext` задаётся в базовом `View`.
- VM не ссылается на WPF-типы и не создаёт окна; View не вызывает BL напрямую.
- DTO в `Shared` реализуют INPC; коллекции DTO в VM — `BindingList<T>`; доменные сущности не реализуют INPC.
- `DataAccessLayer` и `EsportsCore` не изменены; старые MVP-проекты компилируются.

Примечание: старые MVP-файлы и нетронутый DAL содержат `object`/рефлексию — это существующий код, не относящийся к новой реализации; WPF Binding сам использует рефлексию внутри платформы. В новом пользовательском коде эти конструкции отсутствуют.
