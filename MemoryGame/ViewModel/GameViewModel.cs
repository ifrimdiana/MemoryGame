using System.IO;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using MemoryGame.Model;
using MemoryGame.View;
using System.Windows.Threading;
using MemoryGame.Services;

namespace MemoryGame.ViewModel
{
    public class GameViewModel : INotifyPropertyChanged
    {
        #region Fields

        private User _currentUser;
        public List<string> ImagePaths { get; set; } = new();

        private int _pendingRows = 4;
        private int _pendingColumns = 4;
        private int _rows = 4;
        private int _columns = 4;

        private Card _firstSelectedTile;
        private Card _secondSelectedTile;

        private string _selectedCategory = "Breakfast";
        private bool _isCustomMode;

        private readonly GameTimerService _timerService;
        private string _timeRemainingDisplay;
        private int _timerSeconds = 180;
        private bool _isSettingsOpen;

        private readonly JsonService _jsonService = new JsonService();
        private readonly TileSelectionService _tileSelectionService = new TileSelectionService();
        private readonly FileImageService _fileImageService = new FileImageService();


        private SettingsWindow _settingsWindow;
        private Window _gameWindow;

        #endregion

        #region Properties

        public User CurrentUser
        {
            get => _currentUser;
            set
            {
                if (_currentUser != value)
                {
                    _currentUser = value;
                    OnPropertyChanged(nameof(CurrentUser));
                    OnPropertyChanged(nameof(AvatarImage));
                }
            }
        }

        public int PendingRows
        {
            get => _pendingRows;
            set
            {
                if (_pendingRows != value)
                {
                    _pendingRows = value;
                    OnPropertyChanged(nameof(PendingRows));
                }
            }
        }

        public int PendingColumns
        {
            get => _pendingColumns;
            set
            {
                if (_pendingColumns != value)
                {
                    _pendingColumns = value;
                    OnPropertyChanged(nameof(PendingColumns));
                }
            }
        }


        public bool IsCustomMode
        {
            get => _isCustomMode;
            set
            {
                if (_isCustomMode != value)
                {
                    _isCustomMode = value;
                    OnPropertyChanged(nameof(IsCustomMode));
                }
            }
        }

        public int TimerSeconds
        {
            get => _timerSeconds;
            set
            {
                _timerSeconds = value;
                OnPropertyChanged(nameof(TimerSeconds));
            }
        }

        public int Rows
        {
            get => _rows;
            set
            {
                _rows = value;
                OnPropertyChanged(nameof(Rows));
            }
        }

        public int Columns
        {
            get => _columns;
            set
            {
                _columns = value;
                OnPropertyChanged(nameof(Columns));
            }
        }

        public string AvatarImage => CurrentUser?.imagePath;

        public ObservableCollection<Card> Cards { get; set; }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (_selectedCategory != value)
                {
                    _selectedCategory = value;
                    OnPropertyChanged(nameof(SelectedCategory));
                }
            }
        }


        public bool IsSettingsOpen
        {
            get => _isSettingsOpen;
            set
            {
                if (_isSettingsOpen != value)
                {
                    _isSettingsOpen = value;
                    OnPropertyChanged(nameof(IsSettingsOpen));
                }
            }
        }

        public string TimeRemainingDisplay
        {
            get => _timeRemainingDisplay;
            set
            {
                _timeRemainingDisplay = value;
                OnPropertyChanged(nameof(TimeRemainingDisplay));
            }
        }

        private bool _showStartButton = true;
        public bool ShowStartButton
        {
            get => _showStartButton;
            set
            {
                _showStartButton = value;
                OnPropertyChanged(nameof(ShowStartButton));
            }
        }

        public void OnTileSelected(Card selectedTile)
        {
            _tileSelectionService.SelectTile(
                selectedTile,
                Cards,
                onWinCallback: OnWin,
                updateCardsCallback: () => OnPropertyChanged(nameof(Cards))
            );
        }

        #endregion

        #region Commands

        public ICommand NewGameCommand { get; }
        public ICommand TileSelectedCommand { get; }
        public ICommand SelectCategoryCommand { get; }
        public ICommand SaveGameCommand { get; }
        public ICommand OpenGameCommand { get; }
        public ICommand ExitCommand { get; }
        public ICommand OpenSettingsCommand { get; }
        public ICommand CloseWindowCommand { get; }

        #endregion

        #region Constructor

        public GameViewModel(User selectedUser)
        {
            _timerService = new GameTimerService();
            _timerService.TimeUpdated += (t) => TimeRemainingDisplay = t;
            _timerService.TimerExpired += OnGameTimeExpired;

            CurrentUser = selectedUser ?? throw new ArgumentNullException(nameof(selectedUser));

            IsSettingsOpen = true;
            ShowStartButton = false;

            NewGameCommand = new RelayCommand(ExecuteStartGame);
            TileSelectedCommand = new RelayCommand<Card>(OnTileSelected);
            SaveGameCommand = new RelayCommand(SaveGame);
            OpenGameCommand = new RelayCommand(LoadGame);
            OpenSettingsCommand = new RelayCommand(ShowSettingsWindow);
            ExitCommand = new RelayCommand(ExecuteExit);

            CloseWindowCommand = new RelayCommand(() => HideSettingsWindow());
            SelectCategoryCommand = new RelayCommand<string>(category =>
            {
                SelectedCategory = category;
            });

        }

        #endregion

        #region Methods

        #region Initialize Settings Window
        public void InitializeWindow(Window gameWindow)
        {
            _gameWindow = gameWindow;

            _gameWindow.Loaded += (s, e) =>
            {
                _settingsWindow = new SettingsWindow(this)
                {
                    Owner = _gameWindow,
                    WindowStartupLocation = WindowStartupLocation.Manual
                };

                CenterSettingsWindow();
                ShowSettingsWindow();
            };

            _gameWindow.LocationChanged += (s, e) => CenterSettingsWindow();
        }
        private void CenterSettingsWindow()
        {
            if (_gameWindow != null && _settingsWindow != null)
            {
                _settingsWindow.Left = _gameWindow.Left + (_gameWindow.Width - _settingsWindow.Width) / 2;
                _settingsWindow.Top = _gameWindow.Top + (_gameWindow.Height - _settingsWindow.Height) / 2;
            }
        }

        #endregion

        #region Show Settings Window

        private void ShowSettingsWindow()
        {
            if (_settingsWindow != null)
            {
                _settingsWindow.Show();
                IsSettingsOpen = true;
                _timerService?.Stop();
            }
        }

        #endregion

        #region Hide Settings Window

        private void HideSettingsWindow()
        {
            if (_settingsWindow != null)
            {
                _settingsWindow.Hide();
                IsSettingsOpen = false;
                _timerService?.Resume();
            }
        }

        #endregion

        #region Execute Exit
        private void ExecuteExit()
        {
            Window currentWindow = Application.Current.Windows.OfType<Window>().SingleOrDefault(x => x.IsActive);

            double currentTop = 100;
            double currentLeft = 100;

            if (currentWindow != null)
            {
                currentTop = currentWindow.Top;
                currentLeft = currentWindow.Left;
            }

            var loginWindow = new SignInWindow
            {
                WindowStartupLocation = WindowStartupLocation.Manual,
                Top = currentTop,
                Left = currentLeft
            };

            loginWindow.Show();

            foreach (Window window in Application.Current.Windows)
            {
                if (window != loginWindow)
                {
                    window.Close();
                }
            }
        }

        #endregion

        #region Register Result

        private void RegisterGameResult(bool isWin)
        {
            CurrentUser.GamesPlayed++;

            if (isWin)
                CurrentUser.GamesWon++;

            SaveUserStatistics(CurrentUser);
        }

        #endregion

        #region Save Statistics
        private void SaveUserStatistics(User updatedUser)
        {
            _jsonService.UpdateUserStatistics(updatedUser);
        }
        #endregion

        #region Save Game
        public void SaveGame()
        {
            if (CurrentUser == null) return;

            var savedGame = new SavedGame
            {
                Username = CurrentUser.username,
                SelectedCategory = SelectedCategory,
                Rows = Rows,
                Columns = Columns,
                TotalTime = _timerService.TotalTime,
                TimeRemaining = _timerService.TimeRemaining,
                Cards = Cards.Select(c => new CardState { ImagePath = c.ImagePath, IsMatched = c.IsMatched, IsFaceUp = c.IsFaceUp }).ToList()
            };

            _jsonService.SaveGame(CurrentUser, savedGame);
        }

        #endregion

        #region Load Game
        public void LoadGame()
        {
            HideSettingsWindow();

            if (CurrentUser == null) return;

            var savedGame = _jsonService.LoadGame(CurrentUser);
            if (savedGame == null)
            {
                MessageBox.Show("The file doesn't exist.");
                return;
            }

            SelectedCategory = savedGame.SelectedCategory;
            Rows = savedGame.Rows;
            Columns = savedGame.Columns;

            Cards = new ObservableCollection<Card>(savedGame.Cards.Select(c => new Card(c.ImagePath)
            {
                IsFaceUp = c.IsFaceUp,
                IsMatched = c.IsMatched
            }));
            OnPropertyChanged(nameof(Cards));

            _timerService.TotalTime = savedGame.TotalTime;
            _timerService.Start(savedGame.TimeRemaining);
        }

        #endregion

        #region Time Expired
        private void OnGameTimeExpired()
        {
            MessageBox.Show("Time's up! You lost the game.");
            _timerService.Stop();
            RegisterGameResult(false);
            Cards.Clear();
            ShowStartButton = true;

        }

        #endregion

        #region Execute Game
        private void ExecuteStartGame()
        {
            HideSettingsWindow();

            ShowStartButton = false;

            if (IsCustomMode)
            {
                if ((PendingRows * PendingColumns) % 2 == 0 && PendingRows >= 2 && PendingRows <= 6 && PendingColumns >= 2 && PendingColumns <= 6)
                {
                    Rows = PendingRows;
                    Columns = PendingColumns;
                    StartNewGame(Rows, Columns);
                }
                else
                {
                    MessageBox.Show("Dimensions must be from 2 to 6, with an even total number of cards.");
                }
            }
            else
            {
                Rows = 4;
                Columns = 4;
                StartNewGame(4, 4);
            }


        }

        #endregion

        #region Start Game
        public void StartNewGame(int rows, int cols)
        {
            ShowStartButton = false;

            LoadImageFromCategory(SelectedCategory);

            int totalCards = rows * cols;
            var selected = ImagePaths.OrderBy(_ => Guid.NewGuid()).Take(totalCards / 2).ToList();
            var duplicated = selected.Concat(selected).OrderBy(_ => Guid.NewGuid()).ToList();
            Cards = new ObservableCollection<Card>(duplicated.Select(path => new Card(path)));

            _rows = rows; 
            _columns = cols; 

            OnPropertyChanged(nameof(Cards));
            OnPropertyChanged(nameof(Rows));
            OnPropertyChanged(nameof(Columns));

            _timerService.Reset();
            _timerService.Start(TimeSpan.FromSeconds(TimerSeconds));

        }

        #endregion

        #region Load Images
        private void LoadImageFromCategory(string category)
        {
            try
            {
                ImagePaths = new ObservableCollection<string>(_fileImageService.LoadImagesFromCategory(category)).ToList();

            }
            catch (DirectoryNotFoundException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        #endregion

        #region On Win
        private void OnWin()
        {
            TimeRemainingDisplay = "";
            _timerService.Stop();
            MessageBox.Show("You Won :)");
            RegisterGameResult(true);
            Cards.Clear();
            ShowStartButton = true;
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
