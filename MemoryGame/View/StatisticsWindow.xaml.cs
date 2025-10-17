using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;
using MemoryGame.Model;

namespace MemoryGame.View
{
    public partial class StatisticsWindow : Window
    {
        public StatisticsWindow()
        {
            InitializeComponent();

            string path = "users.json";

            if (File.Exists(path))
            {
                var json = File.ReadAllText(path);
                var users = JsonSerializer.Deserialize<List<User>>(json);
                UsersListView.ItemsSource = users;
            }
            else
            {
                MessageBox.Show("No statistics saved.");
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
