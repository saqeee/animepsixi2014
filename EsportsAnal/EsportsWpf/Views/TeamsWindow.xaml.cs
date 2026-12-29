using EsportsViewModels;

namespace EsportsWpf.Views
{
    /// <summary>Окно управления командами</summary>
    public partial class TeamsWindow : View
    {
        /// <summary>Создает окно управления командами</summary>
        public TeamsWindow(TeamsViewModel viewModel) : base(viewModel)
        {
            InitializeComponent();
        }
    }
}
