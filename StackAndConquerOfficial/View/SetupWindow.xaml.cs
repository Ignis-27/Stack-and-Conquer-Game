using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;

namespace StackAndConquerOfficial.View
{
    public partial class SetupWindow : Window
    {
        public class PlayerNameEntry : INotifyPropertyChanged
        {
            public string Label { get; set; } = string.Empty;

            private string name = string.Empty;
            public string Name
            {
                get => name;
                set
                {
                    if (name != value)
                    {
                        name = value;
                        OnPropertyChanged(nameof(Name));
                    }
                }
            }

            private bool isComputer;
            public bool IsComputer
            {
                get => isComputer;
                set
                {
                    if (isComputer != value)
                    {
                        isComputer = value;
                        OnPropertyChanged(nameof(IsComputer));

                        if (isComputer)
                        {
                            // Extract player number from label and assign default AI name
                            if (int.TryParse(Label.Replace("Player ", "").Replace(":", ""), out int number))
                            {
                                Name = $"AI {number}";
                            }
                        }
                    }
                }
            }

            public event PropertyChangedEventHandler? PropertyChanged;
            protected void OnPropertyChanged(string propertyName)
                => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private List<PlayerNameEntry> playerNames = new();

        public SetupWindow()
        {
            InitializeComponent();
            PlayerCountComboBox.SelectionChanged += (s, e) => UpdatePlayerInputs();
            UpdatePlayerInputs();
        }

        private void UpdatePlayerInputs()
        {
            int count = PlayerCountComboBox.SelectedIndex + 2;
            playerNames.Clear();

            for (int i = 0; i < count; i++)
            {
                bool isAI = (i == 1); // Default Player 2 as AI
                playerNames.Add(new PlayerNameEntry
                {
                    Label = $"Player {i + 1}:",
                    Name = isAI ? $"AI {i + 1}" : $"Player {i + 1}",
                    IsComputer = isAI
                });
            }

            PlayerNamesPanel.ItemsSource = null;
            PlayerNamesPanel.ItemsSource = playerNames;
        }

        private void StartGame_Click(object sender, RoutedEventArgs e)
        {
            List<string> names = new();
            List<bool> isComputerFlags = new();

            foreach (var entry in playerNames)
            {
                if (entry.IsComputer)
                {
                    int index = playerNames.IndexOf(entry);
                    names.Add($"AI {index + 1}");
                    isComputerFlags.Add(true);
                }
                else
                {
                    names.Add(string.IsNullOrWhiteSpace(entry.Name) ? "Player" : entry.Name);
                    isComputerFlags.Add(false);
                }
            }

            var gameWindow = new MainWindow(names, isComputerFlags);
            gameWindow.Show();
            this.Close();
        }
    }
}
