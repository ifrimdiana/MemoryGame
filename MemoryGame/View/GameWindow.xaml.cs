using System.Windows;
using MemoryGame.ViewModel;
using MemoryGame.Model;

namespace MemoryGame.View
{
    public partial class GameWindow : Window
    {
        private readonly GameViewModel _viewModel;
        public GameWindow(User selectedUser)
        {
            InitializeComponent();
            _viewModel = new GameViewModel(selectedUser);
            DataContext = _viewModel;

            _viewModel.InitializeWindow(this);
        }
    }

}
