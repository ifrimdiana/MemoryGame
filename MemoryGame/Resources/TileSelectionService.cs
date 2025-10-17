using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using MemoryGame.Model;

namespace MemoryGame.Services
{
    public class TileSelectionService
    {
        private Card _firstSelectedTile;
        private Card _secondSelectedTile;

        public void Reset()
        {
            _firstSelectedTile = null;
            _secondSelectedTile = null;
        }

        public bool SelectTile(
            Card selectedTile,
            ObservableCollection<Card> cards,
            Action onWinCallback,
            Action updateCardsCallback)
        {
            if (selectedTile.IsFaceUp || selectedTile.IsMatched)
                return false;

            selectedTile.IsFaceUp = true;

            if (_firstSelectedTile == null)
            {
                _firstSelectedTile = selectedTile;
            }
            else if (_secondSelectedTile == null && selectedTile != _firstSelectedTile)
            {
                _secondSelectedTile = selectedTile;

                if (_firstSelectedTile.ImagePath == _secondSelectedTile.ImagePath)
                {
                    _firstSelectedTile.IsMatched = true;
                    _secondSelectedTile.IsMatched = true;
                    Reset();

                    if (cards.All(c => c.IsMatched))
                    {
                        onWinCallback?.Invoke();
                    }
                }
                else
                {
                    Task.Delay(500).ContinueWith(_ =>
                    {
                        _firstSelectedTile.IsFaceUp = false;
                        _secondSelectedTile.IsFaceUp = false;
                        Reset();
                        updateCardsCallback?.Invoke();
                    }, TaskScheduler.FromCurrentSynchronizationContext());
                }
            }

            return true;
        }
    }
}
