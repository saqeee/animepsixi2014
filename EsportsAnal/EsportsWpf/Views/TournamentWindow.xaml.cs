using EsportsViewModels;

namespace EsportsWpf.Views
{
    /// <summary>Окно турнирной сетки</summary>
    public partial class TournamentWindow : View
    {
        /// <summary>Создает окно турнирной сетки</summary>
        public TournamentWindow(TournamentViewModel viewModel) : base(viewModel)
        {
            InitializeComponent();
        }
    }
}
