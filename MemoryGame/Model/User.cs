using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemoryGame.Model
{
    public class User
    {
        public string username { get; set; }
        public string imagePath { get; set; }
        public int GamesPlayed { get; set; }
        public int GamesWon { get; set; }

        public User() { }

        public User(string username, string imagePath)
        {
            this.username = username;
            this.imagePath = imagePath;
        }
    }
}
