using System;
using System.Windows.Threading;

namespace MemoryGame.Services
{
    public class GameTimerService
    {
        private DispatcherTimer _timer;
        private TimeSpan _timeRemaining;

        public event Action<string> TimeUpdated;
        public event Action TimerExpired;

        public TimeSpan TotalTime { get; set; }
        public TimeSpan TimeRemaining => _timeRemaining;

        public void Start(TimeSpan totalTime)
        {
            TotalTime = totalTime;
            _timeRemaining = totalTime;

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += OnTick;
            _timer.Start();
        }

        public void Stop()
        {
            _timer?.Stop();
        }

        public void Resume()
        {
            _timer?.Start();
        }

        public void Reset()
        {
            Stop();
            _timeRemaining = TotalTime;
        }

        private void OnTick(object sender, EventArgs e)
        {
            _timeRemaining = _timeRemaining.Subtract(TimeSpan.FromSeconds(1));
            TimeUpdated?.Invoke(_timeRemaining.ToString(@"mm\:ss"));

            if (_timeRemaining <= TimeSpan.Zero)
            {
                _timer.Stop();
                TimerExpired?.Invoke();
            }
        }
    }
}

