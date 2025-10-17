using System.IO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows;
using MemoryGame.Model;
using MemoryGame.Services;

namespace MemoryGame.ViewModel
{
    public class SignUpViewModel : INotifyPropertyChanged
    {
        #region Fields

        private string username;
        private int currentAvatarIndex;

        private readonly JsonService _jsonService = new JsonService();
        private readonly FileImageService _fileImageService = new FileImageService();

        #endregion

        #region Properties
        public string Username
        {
            get => username;
            set
            {
                username = value;
                OnPropertyChanged(nameof(Username));
            }
        }

        public int CurrentAvatarIndex
        {
            get => currentAvatarIndex;
            set
            {
                if (value >= 0 && value < AvailableAvatars.Count)
                {
                    currentAvatarIndex = value;
                    OnPropertyChanged(nameof(CurrentAvatarImage));
                }
            }
        }

        public string CurrentAvatarImage => AvailableAvatars.Count > 0 ? AvailableAvatars[CurrentAvatarIndex] : null;
        public ObservableCollection<string> AvailableAvatars { get; set; } = new();

        #endregion

        #region Commands
        public ICommand NextAvatarCommand { get; }
        public ICommand PreviousAvatarCommand { get; }
        public ICommand CreateUserCommand { get; }
        public ICommand CloseWindowCommand { get; }

        #endregion

        #region Constructor
        public SignUpViewModel()
        {
            LoadAvailableAvatars();

            if (AvailableAvatars.Count > 0)
            {
                CurrentAvatarIndex = 0;
            }

            NextAvatarCommand = new RelayCommand(() =>
            {
                if (CurrentAvatarIndex < AvailableAvatars.Count - 1)
                    CurrentAvatarIndex++;
            });

            PreviousAvatarCommand = new RelayCommand(() =>
            {
                if (CurrentAvatarIndex > 0)
                    CurrentAvatarIndex--;
            });

            CreateUserCommand = new RelayCommand(CreateUser);
            CloseWindowCommand = new RelayCommand<Window>(ExecuteCloseWindow);

        }

        #endregion

        #region Methods

        private void ExecuteCloseWindow(Window window)
        {
            window?.Close();
        }


        #region Load Avatars
        private void LoadAvailableAvatars()
        {
            try
            {
                AvailableAvatars = new ObservableCollection<string>(_fileImageService.GetAvailableAvatars());
            }
            catch (DirectoryNotFoundException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        #endregion

        #region Create User
        private void CreateUser()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(CurrentAvatarImage))
                return;

            var user = new User(Username, CurrentAvatarImage);
            _jsonService.SaveUserToFile(user);

            var currentWindow = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.DataContext == this);
            currentWindow?.Close();
        }

        #endregion

        #endregion

        #region Events
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        #endregion
    }

}
