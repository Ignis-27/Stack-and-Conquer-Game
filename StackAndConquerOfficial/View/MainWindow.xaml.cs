using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using StackAndConquerOfficial.Controller;

namespace StackAndConquerOfficial.View
{
    public partial class MainWindow : Window
    {
        private GameController controller;

        public MainWindow(List<string> playerNames, List<bool> isComputerFlags)
        {
            InitializeComponent();
            controller = new GameController(this, playerNames, isComputerFlags);
        }

        public void UpdateTopCard(string? imagePath)
        {
            if (!string.IsNullOrEmpty(imagePath))
            {
                string fullPath = Path.GetFullPath(imagePath);
                TopCardImage.Source = File.Exists(fullPath) ? new BitmapImage(new Uri(fullPath)) : null;
            }
            else
            {
                TopCardImage.Source = null;
            }
        }

        public void UpdateCurrentPlayer(string playerName)
        {
            CurrentPlayerLabel.Text = $"Current Player: {playerName}";
        }

        public void UpdatePlayerHand(string[] imagePaths)
        {
            PlayerHandList.ItemsSource = imagePaths;
        }

        public int? GetSelectedCardIndex()
        {
            return PlayerHandList.SelectedIndex >= 0 ? PlayerHandList.SelectedIndex : null;
        }

        private void PlayCard_Click(object sender, RoutedEventArgs e)
        {
            controller.PlaySelectedCard();
        }

        private void PickUpStack_Click(object sender, RoutedEventArgs e)
        {
            controller.PickUpStack();
        }

        public void SetInputEnabled(bool isEnabled)
        {
            PlayCard_Click_Button.IsEnabled = isEnabled;
            PickUpStack_Click_Button.IsEnabled = isEnabled;
        }

        public void DisableGameControls()
        {
            PlayerHandList.IsEnabled = false;
            foreach (var child in LogicalTreeHelper.GetChildren(this))
            {
                if (child is Button button)
                {
                    button.IsEnabled = false;
                }
            }
        }


    }
}
