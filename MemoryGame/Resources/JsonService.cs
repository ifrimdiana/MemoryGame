using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using MemoryGame.Model;

namespace MemoryGame.Services
{
    public class JsonService
    {
        private const string UserFilePath = "users.json";
        private const string SavedGamesFolder = "saved_games";

        public void SaveUserToFile(User user)
        {
            var filePath = "users.json";
            List<User> usersList = new List<User>();

            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                usersList = JsonSerializer.Deserialize<List<User>>(json);
            }

            usersList.Add(user);

            var updatedJson = JsonSerializer.Serialize(usersList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, updatedJson);
        }

        public bool DeleteUser(User user)
        {
            bool userDeleted = false;

            string usersPath = "users.json";
            if (File.Exists(usersPath))
            {
                var json = File.ReadAllText(usersPath);
                var usersList = JsonSerializer.Deserialize<List<User>>(json);

                var userToDelete = usersList.FirstOrDefault(u => u.username == user.username);
                if (userToDelete != null)
                {
                    usersList.Remove(userToDelete);
                    var updatedJson = JsonSerializer.Serialize(usersList, new JsonSerializerOptions { WriteIndented = true });
                    File.WriteAllText(usersPath, updatedJson);
                    userDeleted = true;
                }
            }

            string savePath = Path.Combine("saved_games", $"{user.username}.json");
            if (File.Exists(savePath))
            {
                File.Delete(savePath);
            }

            return userDeleted;
        }
        public List<User> LoadUsers()
        {
            string filePath = "users.json";
            if (!File.Exists(filePath))
                return new List<User>();

            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }


        public void SaveGame(User user, SavedGame savedGame)
        {
            Directory.CreateDirectory(SavedGamesFolder);
            var path = Path.Combine(SavedGamesFolder, $"{user.username}.json");
            var options = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(path, JsonSerializer.Serialize(savedGame, options));
        }

        public SavedGame LoadGame(User user)
        {
            var path = Path.Combine(SavedGamesFolder, $"{user.username}.json");
            if (!File.Exists(path)) return null;

            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<SavedGame>(json);
        }

        public void UpdateUserStatistics(User updatedUser)
        {
            List<User> usersList = new();

            if (File.Exists(UserFilePath))
            {
                var json = File.ReadAllText(UserFilePath);
                usersList = JsonSerializer.Deserialize<List<User>>(json);
            }

            var existing = usersList.FirstOrDefault(u => u.username == updatedUser.username);
            if (existing != null)
            {
                existing.GamesPlayed = updatedUser.GamesPlayed;
                existing.GamesWon = updatedUser.GamesWon;
            }
            else
            {
                usersList.Add(updatedUser);
            }

            var updatedJson = JsonSerializer.Serialize(usersList, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(UserFilePath, updatedJson);
        }
    }
}
