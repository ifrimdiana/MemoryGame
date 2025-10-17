using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows;
using MemoryGame.Model;
using MemoryGame.View;
using MemoryGame.Services;

namespace MemoryGame.ViewModel
{
    public class SignInViewModel : INotifyPropertyChanged
    {

        #region Fields

        private User _selectedUser;

        private readonly JsonService _jsonService = new JsonService();
        private readonly WindowService _windowService = new WindowService();

        #endregion

        #region Properties
        public User SelectedUser
        {
            get => _selectedUser;
            set
            {
                if (_selectedUser != value)
                {
                    _selectedUser = value;
                    OnPropertyChanged(nameof(SelectedUser));
                }
            }
        }
        public ObservableCollection<User> Users { get; set; } = new ObservableCollection<User>();

        #endregion

        #region Commands

        public ICommand OpenSignUpCommand { get; }
        public ICommand OpenGameCommand { get; }
        public ICommand DeleteUserCommand { get; }
        public ICommand ViewStatisticsCommand { get; }
        public ICommand ViewInfoCommand { get; }

        #endregion

        #region Constructor

        public SignInViewModel()
        {
            LoadUsers();
            OpenSignUpCommand = new RelayCommand(OpenSignUpWindow);
            OpenGameCommand = new RelayCommand(OpenGameWindow);
            DeleteUserCommand = new RelayCommand(DeleteSelectedUser);
            ViewStatisticsCommand = new RelayCommand(OpenStatisticsWindow);
            ViewInfoCommand = new RelayCommand(OpenInfoWindow);
        }

        #endregion

        #region Methods

        #region Load Users
        private void LoadUsers()
        {
            var usersList = _jsonService.LoadUsers();
            foreach (var user in usersList)
            {
                Users.Add(user);
            }
        }

        #endregion

        #region Delete User

        private void DeleteSelectedUser()
        {
            if (SelectedUser == null)
                return;

            var confirm = MessageBox.Show(
                $"Sigur dorești să ștergi utilizatorul '{SelectedUser.username}'?",
                "Confirmare ștergere",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            if (_jsonService.DeleteUser(SelectedUser))
            {
                Users.Remove(SelectedUser);
                SelectedUser = null;
                MessageBox.Show("Utilizatorul a fost șters cu succes.");
            }
            else
            {
                MessageBox.Show("Eroare la ștergerea utilizatorului.");
            }
        }

        #endregion

        #region Open Windows

        #region Open InfoWindow
        private void OpenInfoWindow()
        {
            var signInWindow = Application.Current.Windows
                .OfType<SignInWindow>()
                .FirstOrDefault();

            if (signInWindow == null)
                return;

            var infoWindow = new StudentInfoWindow();
            _windowService.OpenCentered(signInWindow, infoWindow);
        }
        #endregion

        #region Open StatisticsWindow
        private void OpenStatisticsWindow()
        {
            var signInWindow = Application.Current.Windows
                .OfType<SignInWindow>()
                .FirstOrDefault();

            if (signInWindow == null)
                return;

            var statisticsWindow = new StatisticsWindow();
            _windowService.OpenCentered(signInWindow, statisticsWindow);
        }
        #endregion

        #region Open SignUpWindow
        private void OpenSignUpWindow()
        {
            var currentWindow = Application.Current.Windows
                .OfType<Window>()
                .FirstOrDefault(w => w.IsActive);

            if (currentWindow == null)
                return;

            var signUpWindow = new SignUpWindow();
            _windowService.OpenCentered(currentWindow, signUpWindow);
        }

        #endregion

        #region Open GameWindow
        private void OpenGameWindow()
        {
            var signInWindow = Application.Current.Windows
                .OfType<SignInWindow>()
                .FirstOrDefault();

            if (signInWindow == null)
                return;

            var gameWindow = new GameWindow(SelectedUser);

            _windowService.OpenCenteredDialog(signInWindow, gameWindow);

            signInWindow.Close();
        }

        #endregion

        #endregion

        #endregion

        #region Events

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        #endregion

    }
}
