using System;
using System;
using System.Collections.Generic;

namespace MemoryGame.Model
{
    public class SavedGame
    {
        public string Username { get; set; }
        public string SelectedCategory { get; set; }
        public int Rows { get; set; }
        public int Columns { get; set; }
        public List<CardState> Cards { get; set; }
        public TimeSpan TimeRemaining { get; set; }
        public TimeSpan TotalTime { get; set; }
    }

    public class CardState
    {
        public string ImagePath { get; set; }
        public bool IsMatched { get; set; }
        public bool IsFaceUp { get; set; }
    }
}
