# Implement Lab 5 using MVVM with ViewModelFirst in the EsportsAnal solution

You are a C# developer. Do not merely produce a plan: fully implement Lab 5 in the existing solution at C:/Users/eshba/source/repos/saqeee/animepsixi2014/EsportsAnal/EsportsAnal.slnx. Add the projects and files, make the changes, build the solution and verify the result. Work carefully without breaking existing functionality.

## 1. Required outcomes

1. Two new projects must appear in the solution.
   - EsportsViewModels: a net10.0 class library containing the base ViewModel, its descendants, ViewModelManager, commands and DTO mappers.
   - EsportsWpf: a net10.0-windows WPF app with OutputType WinExe and UseWPF true, containing the base View and ViewManager plus the tournament bracket, team comparison and team management windows.
2. Add both projects to EsportsAnal.slnx.
3. Implement INotifyPropertyChanged in Shared/DTO only in DTOs, never in domain entities.
4. In EsportsViewModels, every DTO collection must be a BindingList<T>.
5. EsportsWpf must implement ViewModelFirst: first create and initialize the ViewModel; then ViewManager receives an event saying it is ready and creates the corresponding window.
6. New and modified user code must contain no reflection and no object type.
7. Every public type and every public member in new and modified files must have a short XML summary following section 8.
8. The solution must build with dotnet build EsportsAnal.slnx and the app must launch through EsportsWpf.

## 2. What must not be changed and what is forbidden

Do not modify DataAccessLayer or EsportsCore. Domain models and business logic stay as they are. Do not change the behavior of the existing EsportsForms, EsportsPresenter, EsportsConsole, the existing WinForms/console startup, the existing AplliBT.Run method or SimpleConfigModule. In EsportsBT you may only add a small new composition class for the WPF startup. In Shared you may modify only DTOs, and only to implement INotifyPropertyChanged and initialize properties safely.

Fully forbidden in new and modified user code:
- typeof and System.Type
- GetType and any Reflection methods
- GetProperties, GetProperty, SetValue, GetValue, PropertyInfo, MethodInfo, Activator
- dynamic and Expression
- DependencyProperty and DependencyProperty registration
- the standard System.Windows.Input.ICommand and implementations with Execute(object) or CanExecute(object)
- custom implementations of IValueConverter or any other WPF interface containing object in its signatures
- declarations of fields, parameters, return values, collections, local variables, templates or casts of type object
- any attempt to bypass the ban through dynamic reflection or borrowed generic methods using object

Instead of the standard ICommand, use your own strongly typed IUiCommand interface with parameterless CanExecute() and Execute() methods and a RelayCommand implementation. For buttons, use your own ActionButton with a regular CLR ActionCommand property of type IUiCommand and no DependencyProperty. For logos, do not use IValueConverter: create a separate WPF LogoView control with a regular CLR property string? LogoPath. For highlighting and visibility, use DataTrigger in XAML. Standard XAML Binding, StringFormat, DataTrigger and other declarative WPF features are allowed. Data binding through Binding is not considered reflection in user code.

If you need to subscribe to an event with an EventHandler<T> delegate, do not write a handler with an explicit object sender parameter. Use a lambda (_, e) => ... and store it in a field for unsubscribing.

In WPF window code-behind, allow only a constructor calling InitializeComponent. Do not put event handlers, business logic, service creation or DataContext assignment there. The base View assigns DataContext.

ViewModel must not reference WPF or WinForms and must not create windows. Only ViewManager creates windows. ViewModel communicates with ViewManager through events and commands.

Leave all business logic in EsportsCore. ViewModel may contain only presentation orchestration, service calls, DTO conversion, input validation, user messages and synchronization.

## 3. What already exists in the solution

Solution path: C:/Users/eshba/source/repos/saqeee/animepsixi2014/EsportsAnal/EsportsAnal.slnx. Projects target .NET 10.

Projects:
- DataAccessLayer: SQLite DAL, repositories, UnitOfWork and DataAccessFactory. Do not touch.
- EsportsCore: domain models Team and MapStat and business logic services. Do not touch.
- Shared: DTOs and MVP view interfaces. Update only the DTOs here.
- EsportsPresenter: old MVP presenters TournamentPresenter, Form1Presenter and TeamsPresenter. Do not use them as the ViewModel layer.
- EsportsForms: old WinForms windows. Repeat the behavior of these windows in the new WPF interface without changing the old windows.
- EsportsBT: composition root with Ninject, SimpleConfigModule and AplliBT.Run. You may add only a new factory for the WPF startup here.
- EsportsConsole: console version. Do not touch it.

You may borrow only MVVM ideas from C:/Users/eshba/OneDrive/Рабочий стол/Pizza-main: PizzaWpf/Views/View.cs, PizzaWpf/Views/ViewManager.cs, PizzaWpf/Controls/ActionButton.cs, Presenter/ViewModel.cs, Presenter/ViewModelManager.cs, Presenter/RelayCommand.cs and DTOs implementing INotifyPropertyChanged. Do not copy their entities or pizza domain. Write code for our EsportsAnal solution.

Existing DTOs in Shared/DTO:
- TeamDTO: string Name, string Logo and constructor TeamDTO(string name, string logo).
- MapStatDTO: string MapName, double WinRate, int MatchesPlayed, int RoundsWon, int RoundsLost.
- ComparisonDTO: bool Success, string Message, string TeamAName, string TeamBName, string WinnerName, double WinRateDiff, MapStatDTO? StatA, MapStatDTO? StatB.
- TournamentMatchDTO: string? TeamAName, string? TeamBName, List<string> TeamAOptions, List<string> TeamBOptions, double ProbabilityA, double ProbabilityB, bool HasPrediction, bool TeamAIsWinner, string? WinnerName.
- TournamentBracketDTO: List<TournamentMatchDTO> QuarterFinals, List<TournamentMatchDTO> SemiFinals, TournamentMatchDTO GrandFinal, string? ChampionName.

Preserve property names and the TeamDTO constructor. Initialize all DTO string properties to string.Empty unless something else is required. Nested DTOs and lists must never be null. Implement INotifyPropertyChanged in DTOs using private fields, a SetField<T> method and CallerMemberName. Do not change domain classes Team or MapStat.

Services available through EsportsCore.Services.IAppServices:
- ITeamQueryService TeamQuery: List<Team> GetAllTeams(), Team? GetTeam(string teamName), List<string> GetMaps().
- ITeamEditorService TeamEditor: event EventHandler<TeamDataChangedEventArgs>? DataChanged; bool AddTeam(string name, string logo, out string error); bool UpdateTeam(string oldName, string newName, string logo, out string error); bool DeleteTeam(string name, out string error); bool SaveMapStat(string teamName, MapStat stat, out string error); bool DeleteMapStat(string teamName, string mapName, out string error).
- ITeamComparisonService Comparison: CompareResult Compare(string teamAName, string teamBName, string mapName).
- ITournamentService Tournament: TourMatch PredictMatch(Team? a, Team? b), TourBracketRes CalculateBracket(List<Team> teams8).

TeamDataChangedEventArgs has ChangeType with values TeamDataChangeType.TeamAdded, TeamUpdated, TeamDeleted, MapStatSaved, MapStatDeleted and TeamName. CompareResult uses properties Success, Message, TeamA, TeamB, WinnerName, WinRateDiff, StatA, StatB. TourMatch uses ProbabilityA, ProbabilityB, Winner.

Existing composition in EsportsBT.AplliBT: create SimpleConfigModule(DataAccessFactory.CreateUnitOfWork), then StandardKernel, then call DatabaseSeeder.SeedIfEmpty(), then get IAppServices. Use the same approach for the new WPF startup.

## 4. Structure of EsportsViewModels

Create project EsportsViewModels with TargetFramework net10.0, ImplicitUsings enable, Nullable enable. Reference EsportsCore and Shared. Namespace EsportsViewModels.

File ViewModel.cs:
- public abstract class ViewModel : INotifyPropertyChanged.
- Events PropertyChanged, Ready and CloseRequested. Ready and CloseRequested have type Action<ViewModel>.
- public abstract void Initialize().
- protected bool SetField<TValue>(ref TValue field, TValue value, [CallerMemberName] string? propertyName = null).
- protected void OnPropertyChanged([CallerMemberName] string? propertyName = null).
- protected void NotifyReady().
- protected void RequestClose().
- public virtual void Dispose() for unsubscribing from business logic events.

File RelayCommand.cs:
- public interface IUiCommand with event Action? CanExecuteChanged, bool CanExecute(), void Execute().
- public sealed class RelayCommand : IUiCommand with constructor RelayCommand(Action execute, Func<bool>? canExecute = null) and method RaiseCanExecuteChanged(). Execute checks CanExecute.

File IConfirmationService.cs:
- public interface IConfirmationService with method bool Confirm(string message, string title).
- Implement this interface in the WPF layer using MessageBox with Yes and No buttons. ViewModel must never call MessageBox.

File PresentationMapper.cs:
- Static methods converting Team to TeamDTO, MapStat to MapStatDTO, CompareResult to ComparisonDTO and, if needed, tournament prediction results to DTOs.
- Map domain MapStat to MapStatDTO and back for saving stats.

File ViewModelManager.cs:
- public sealed class ViewModelManager : IDisposable.
- Events ViewModelReady and ViewModelCloseRequested of type Action<ViewModel>.
- Constructor accepts IAppServices and IConfirmationService.
- Start() creates the main TournamentViewModel, registers it and calls Initialize().
- NotifyViewClosed(ViewModel viewModel) unsubscribes events and removes the VM.
- Child windows are created on ComparisonRequested and TeamsRequested events from the main VM: a new ComparisonViewModel and a new TeamsViewModel.
- Register each VM by subscribing to Ready and CloseRequested and calling Initialize(). After Ready the manager raises ViewModelReady. After CloseRequested it raises ViewModelCloseRequested.
- Manager Dispose releases all VMs and unsubscribes events. Reopening child windows must work.

## 5. ViewModel behavior

### 5.1. TournamentViewModel
- Inherits ViewModel.
- Properties: BindingList<TeamDTO> Teams with all teams; BindingList<TournamentMatchDTO> QuarterFinals with 4 matches; BindingList<TournamentMatchDTO> SemiFinals with 2 matches; TournamentMatchDTO GrandFinal; string? ChampionName; string StatusMessage; commands OpenComparisonCommand and OpenTeamsCommand.
- Events ComparisonRequested and TeamsRequested of type Action? Their commands raise these events.
- Initialize loads teams through TeamQuery.GetAllTeams, converts them to DTOs, fills QuarterFinals with four matches and SemiFinals with two matches and sets GrandFinal to one match. Every match must have non-null TeamAOptions and TeamBOptions lists.
- Repeat the initial filling from old TournamentForm.ShowInitialTeams: the eight starting quarterfinal slots receive teams in order Teams[0], Teams[1], ... Teams[7]. If fewer teams exist, the remaining slot stays empty. In every match, TeamAOptions and TeamBOptions contain all team names.
- Repeat the bracket recalculation logic from TournamentPresenter.CalculateMatch, GetPairOptions and ChooseTeam. For each quarterfinal call Tournament.PredictMatch for the selected teams. For semifinals take TeamAOptions and TeamBOptions from the participants of the corresponding quarterfinals: winner of the first quarterfinal in one leg and winner of the second in the other. For the final take options from the semifinal participants. Preserve the current selection if it is among the allowed options; otherwise choose the previous match winner if allowed, otherwise the first option. If participants are missing or equal, HasPrediction stays false, probabilities stay zero and WinnerName is empty.
- For a calculated match fill ProbabilityA, ProbabilityB, HasPrediction = true, TeamAIsWinner and WinnerName. ChampionName equals the final WinnerName.
- Update match DTOs in place with INotifyPropertyChanged notifications instead of replacing them, so bindings are preserved. Subscribe to match PropertyChanged in the VM and recalculate when TeamAName or TeamBName changes. Guard against recursion with a flag.
- Synchronization: subscribe to TeamEditor.DataChanged. On TeamAdded, TeamUpdated or TeamDeleted reload teams and rebuild the starting quarterfinals as on load. On MapStatSaved or MapStatDeleted recalculate the current bracket from current selected DTOs. Use a stored lambda (_, e) => ... and unsubscribe in Dispose.
- Do not create windows directly. Navigation commands only raise events.

### 5.2. ComparisonViewModel
- Properties: BindingList<TeamDTO> Teams; TeamDTO? SelectedTeamA; TeamDTO? SelectedTeamB; BindingList<string> Maps; string? SelectedMap; string? TeamALogoPath; string? TeamBLogoPath; ComparisonDTO Result; string StatusMessage; RelayCommand CalculateCommand.
- Initialize loads teams and maps from TeamQuery. By default select the first team for A, the second for B if it exists, and the first map. Update logo paths. Call NotifyReady.
- When SelectedTeamA or SelectedTeamB changes, update TeamALogoPath or TeamBLogoPath via TeamQuery.GetTeam(name). If the team does not exist, set the path to null.
- CalculateCommand checks that both teams and the map are selected and the teams differ. On error, write a clear message to StatusMessage without MessageBox. Otherwise call Comparison.Compare and convert the result to ComparisonDTO with nested MapStatDTOs. Fill Success, Message, TeamAName, TeamBName, WinnerName, WinRateDiff, StatA, StatB. Update Result with property notification. On failure show the service message.
- Synchronization: on TeamAdded, TeamUpdated or TeamDeleted reload teams and maps, preserving selected teams by name if they still exist, otherwise choose defaults. Update logos. On MapStatSaved or MapStatDeleted reset Result to Success = false with message Статистика изменилась. Выполните сравнение повторно. Unsubscribe from DataChanged in Dispose.

### 5.3. TeamsViewModel
- Properties: BindingList<TeamDTO> Teams; TeamDTO? SelectedTeam; string TeamName; string TeamLogo; BindingList<MapStatDTO> SelectedTeamStats; BindingList<string> AvailableMaps; string? SelectedMap; MapStatDTO? SelectedStat; string WinRateText; string MatchesText; string RoundsWonText; string RoundsLostText; string StatusMessage; bool IsError; RelayCommand AddTeamCommand, UpdateTeamCommand, DeleteTeamCommand, ClearSelectionCommand, SaveMapStatCommand, DeleteMapStatCommand, CloseCommand.
- Initialize loads maps and teams. No team is selected initially. Call NotifyReady.
- On team selection load its DTO and stats via TeamQuery.GetTeam. Sort stats by MapName. Copy TeamName and TeamLogo into input fields. Reset stats fields to 0 or empty. On SelectedStat selection fill SelectedMap, WinRateText, MatchesText, RoundsWonText and RoundsLostText from that stat. If no team is selected clear stats and fields.
- AddTeamCommand calls TeamEditor.AddTeam with TeamName and TeamLogo. UpdateTeamCommand requires a selected team and calls UpdateTeam with the old selected team name and the new TeamName and TeamLogo. DeleteTeamCommand requires a selected team, asks confirmation through IConfirmationService with text Удалить команду {имя} вместе со всей статистикой? and title Подтверждение, and on agreement calls TeamEditor.DeleteTeam. ClearSelectionCommand clears selection and fields.
- SaveMapStatCommand requires a selected team and SelectedMap. Parse WinRateText, MatchesText, RoundsWonText and RoundsLostText using the current culture. Validate WinRate from 0 to 100 and MatchesPlayed, RoundsWon, RoundsLost as non-negative integers. On error show a message without crashing. Create MapStat and call TeamEditor.SaveMapStat. On success write Статистика по карте {map} сохранена. DeleteMapStatCommand requires a team and a map and calls TeamEditor.DeleteMapStat. On service error write error to StatusMessage and set IsError true. On success set IsError false.
- Closing the window uses CloseCommand, which calls RequestClose.
- Synchronization: subscribe to TeamEditor.DataChanged. TeamAdded and TeamUpdated reload the list and select the team by e.TeamName. TeamDeleted reloads the list and clears selection. MapStatSaved and MapStatDeleted reload the selected team stats and update fields. Unsubscribe in Dispose. Wrap all service calls in try/catch and show the exception text in StatusMessage so the window does not crash.

## 6. EsportsBT project

Add a new file MvvmCompositionRoot.cs to EsportsBT with public sealed class MvvmCompositionRoot : IDisposable. It creates StandardKernel with new SimpleConfigModule(DataAccessFactory.CreateUnitOfWork), calls DatabaseSeeder.SeedIfEmpty, obtains IAppServices and stores the kernel. Add a public property Services of type IAppServices. Dispose releases the kernel. Do not add an EsportsBT reference to EsportsViewModels to avoid a cycle. Do not change existing AplliBT or SimpleConfigModule.

## 7. EsportsWpf project

Create EsportsWpf with OutputType WinExe, TargetFramework net10.0-windows, UseWPF true, ImplicitUsings enable and Nullable enable. Reference EsportsViewModels, EsportsBT, EsportsCore and Shared.

Files and classes:

App.xaml and App.xaml.cs. Do not set StartupUri in App.xaml and do not create windows there. In OnStartup create MvvmCompositionRoot, create WpfConfirmationService implementing IConfirmationService, create ViewManager with Services and the confirmation service and call Start. In OnExit dispose ViewManager and MvvmCompositionRoot.

Views/View.cs: public class View : Window. Constructor protected View(ViewModel viewModel) stores viewModel and assigns DataContext = viewModel. Add public property ViewModel ViewModel and public event Action<View>? ViewClosed. Raise ViewClosed in OnClosed. No business logic.

Views/ViewManager.cs: public sealed class ViewManager : IDisposable. Creates ViewModelManager and subscribes to ViewModelReady and ViewModelCloseRequested. Start launches ViewModelManager. Dispose unsubscribes and disposes ViewModelManager. ShowView(ViewModel) creates View through CreateView, stores it in Dictionary<ViewModel, View>, and subscribes to ViewClosed. For the main TournamentViewModel, TournamentWindow becomes Application.Current.MainWindow. For child windows Owner is the main window. Then call view.Show(). CreateView uses ordinary is checks for TournamentViewModel, ComparisonViewModel and TeamsViewModel. In every window assign commands to named ActionButtons through ActionCommand. Do not use reflection. When a child window closes remove it from the dictionary and call NotifyViewClosed. When the main window closes close all child windows, call NotifyViewClosed for the main VM and call Application.Current.Shutdown.

Controls/ActionButton.cs: public sealed class ActionButton : Button with a regular CLR property public IUiCommand? ActionCommand. In the setter unsubscribe from the old command, subscribe to the new command's CanExecuteChanged and update IsEnabled. In OnClick call Execute only if CanExecute. Do not use DependencyProperty or object.

Controls/LogoView.cs: WPF control for a team logo with a regular CLR property public string? LogoPath. Load the image from AppContext.BaseDirectory + LogoPath. If the file is missing show a ? placeholder; on load error show a ! placeholder. Do not use IValueConverter or object. You may inherit Grid or UserControl and place an Image and TextBlock inside. Update the logo when LogoPath changes.

Services/WpfConfirmationService.cs: implement IConfirmationService through MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) and return true if the result is Yes.

Views/TournamentWindow.xaml and .xaml.cs. Title Управление турнирной сеткой. Show quarterfinals, semifinals and final. Team A and B choices use ComboBox with ItemsSource TeamAOptions/TeamBOptions and TwoWay SelectedItem bound to TeamAName/TeamBName. Show probabilities ProbabilityA and ProbabilityB through StringFormat and highlight winners through DataTrigger on HasPrediction and TeamAIsWinner: winner green, loser red, uncalculated match neutral. Show the champion. Buttons with x:Name and x:FieldModifier public: OpenComparisonButton and OpenTeamsButton. Code-behind contains only a constructor with base(viewModel) and InitializeComponent.

Views/ComparisonWindow.xaml and .xaml.cs. Title Сравнение команд. Two team ComboBoxes with TwoWay SelectedItem on SelectedTeamA and SelectedTeamB, ItemsSource Teams and DisplayMemberPath Name. Map ComboBox SelectedItem on SelectedMap. Two LogoView controls bound to TeamALogoPath and TeamBLogoPath. Result text fields bound to Result WinnerName Message WinRateDiff and statistics Result.StatA and Result.StatB. Button with x:Name CalculateButton and x:FieldModifier public. Code-behind contains only the constructor and InitializeComponent.

Views/TeamsWindow.xaml and .xaml.cs. Title Управление командами. Team list as ListBox or ListView with ItemsSource Teams, TwoWay SelectedItem on SelectedTeam and Name display. Fields TeamName and TeamLogo. Selected team stats table with ItemsSource SelectedTeamStats, SelectedItem on SelectedStat and columns MapName, WinRate, MatchesPlayed, RoundsWon, RoundsLost. Map ComboBox with ItemsSource AvailableMaps and SelectedItem on SelectedMap. Fields WinRateText, MatchesText, RoundsWonText, RoundsLostText. StatusMessage text with color via DataTrigger on IsError. Buttons with x:Name and x:FieldModifier public: AddTeamButton, UpdateTeamButton, DeleteTeamButton, ClearSelectionButton, SaveMapStatButton, DeleteMapStatButton, CloseButton. Code-behind contains only the constructor and InitializeComponent.

All windows must inherit views:View and have a constructor accepting the corresponding ViewModel, calling base(viewModel) and InitializeComponent. No event handlers in window code-behind. ViewManager assigns commands to buttons right after creating the window.

## 8. Mandatory XML summary rules

Every public type (class, interface, enum) and every public member (constructor, property, method, event, enum value) in new and modified files must have an XML comment of the form:
/// <summary>Короткое понятное пояснение</summary>

Requirements for summary text:
- Write in Russian, short and simple, like an ordinary developer, without template phrases such as данный класс предназначен для.
- The summary text must contain no commas and no periods at all, not even at the end of a sentence. Do not use abbreviations with dots or ellipses. Do not write multiple sentences. Prefer one short phrase.
- Never replace the Cyrillic letter е with ё. If a word is spelled with ё, write е. For example write создает not создаёт, and счет not счёт.
- No markdown, no emoji, no English explanations, no repeating the class name, no filler.
- The explanation must be meaningful, not a random set of words.
- Write summaries only for public members. Private fields and methods need no comments.

Examples of correct summaries:
/// <summary>Хранит выбранные команды</summary>
/// <summary>Создаёт главную модель представления</summary>
/// <summary>Окно сравнения команд</summary>
/// <summary>Открывает окно управления командами</summary>
/// <summary>Обновляет список статистики</summary>

Examples of incorrect summaries:
/// <summary>Хранит команды, карты и статистику.</summary> — contains a comma and a period
/// <summary>Создает окно команд</summary> — ё was replaced by е
/// <summary>Данный класс представляет собой модель представления, которая предназначена для работы с командами.</summary> — long, templated and contains punctuation
/// <summary>GetAllTeams</summary> — does not explain the meaning in Russian and repeats the method name

Follow this rule even when XML documentation generation is disabled in the project and the compiler does not warn about missing comments.

## 9. Workflow

1. First read the existing Shared/DTO, EsportsCore.Services, EsportsPresenter.Presenters, EsportsForms and EsportsBT files and confirm the behavior.
2. Update only DTOs in Shared. Check that existing projects still compile.
3. Create EsportsViewModels and implement the base classes, commands, mapper and ViewModelManager.
4. Implement TournamentViewModel, ComparisonViewModel and TeamsViewModel.
5. Add MvvmCompositionRoot to EsportsBT.
6. Create EsportsWpf with App, View, ViewManager, ActionButton, LogoView, WpfConfirmationService and the three XAML windows.
7. Add both projects to EsportsAnal.slnx.
8. Build the whole solution with dotnet build EsportsAnal.slnx. Fix all errors and warnings.
9. Check that forbidden constructs are absent from new and modified files.
10. Run EsportsWpf and verify the scenarios.

## 10. Verification scenarios

Tournament bracket:
- At startup TournamentWindow opens and the team list is loaded from the database.
- Quarterfinals are filled with the first eight teams in order.
- Changing teams in a ComboBox recalculates probabilities, winners, next-round options and the champion.
- Semifinal options come from the participants of the corresponding quarterfinals, and final options come from the semifinal participants.
- If a selected team is no longer allowed, the previous match winner is substituted; otherwise the first option is used.
- The open comparison button opens ComparisonWindow.
- The team management button opens TeamsWindow.

Team comparison:
- By default the first team is selected for A, the second for B and the first map is selected.
- Changing a team updates its logo.
- A missing logo shows placeholder ?, a load error shows !.
- Calculation displays the winner, message, win-rate difference and both teams' statistics.
- Empty selection or identical teams shows an error without crashing.
- After stats are changed in another window the old result is reset and the user is asked to compare again.

Team management:
- Teams and maps load.
- Selecting a team fills its name, logo and map stats.
- Selecting a stats row fills the map and numeric fields.
- Adding and updating teams works and shows messages.
- Deleting a team asks for confirmation and deletes only after Yes.
- Clearing selection resets the selected team and fields.
- Saving and deleting stats works with numeric validation and shows error messages.
- Closing the team management window does not break the main window.

Synchronization:
- After adding, renaming or deleting a team the main tournament window and comparison window update.
- After saving or deleting stats the tournament recalculates and comparison invalidates the old result.
- Reopening child windows after closing works without subscription errors.
- After closing the main window the app exits without lingering child windows.

Static checks for new and modified code:
- No typeof, GetType, GetProperties, GetProperty, PropertyInfo, Activator, dynamic, DependencyProperty, ICommand or IValueConverter.
- No object in field declarations, parameters, return values, collections, local variables, templates or casts in new and modified user files.
- WPF window code-behind contains nothing except the constructor and InitializeComponent.
- ViewModel does not reference WPF and does not create windows.
- DTOs implement INotifyPropertyChanged and domain entities are unchanged.
- ViewModel uses BindingList<TeamDTO>, BindingList<MapStatDTO>, BindingList<TournamentMatchDTO> or BindingList<string> for lists.
- DataAccessLayer and EsportsCore are unchanged.
- Every public member in new and modified files has an XML summary without commas, periods or replacing ё with е.

## 11. Final report

After implementation return a brief report:
- which files were created and changed
- how to launch the app
- build results
- which scenarios were checked manually
- confirmation that new code has no reflection, object, ICommand or IValueConverter
- confirmation that DataAccessLayer and EsportsCore are unchanged
- a list of public members without summaries if any remain; there should be none

Note: old MVP presenters and the untouched DAL already contain object and reflection. They must not be touched. WPF Binding inside the platform also uses reflection. The ban applies to new and modified user code.
