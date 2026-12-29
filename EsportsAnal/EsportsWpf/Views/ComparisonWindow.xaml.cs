using EsportsViewModels;

namespace EsportsWpf.Views
{
    /// <summary>Окно сравнения команд</summary>
    public partial class ComparisonWindow : View
    {
        /// <summary>Создает окно сравнения команд</summary>
        public ComparisonWindow(ComparisonViewModel viewModel) : base(viewModel)
        {
            InitializeComponent();
        }
    }
}
