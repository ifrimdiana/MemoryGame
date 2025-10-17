using MemoryGame.ViewModel;
using System.Windows;

namespace MemoryGame.View
{
    public partial class SettingsWindow : Window
    {
        public SettingsWindow(GameViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel; // IMPORTANT!!
        }

 
    }
}