using System.Threading.Tasks;
using System.Windows;
using StackAndConquerOfficial.Model;
using StackAndConquerOfficial.View;

namespace StackAndConquerOfficial.Controller
{
    public class GameController
    {
        private GameManager game;
        private MainWindow view;

        public GameController(MainWindow mainWindow, List<string> playerNames, List<bool> isComputerFlags)
        {
            view = mainWindow;
            game = new GameManager(playerNames, isComputerFlags);
            UpdateView();
            ProcessComputerTurnIfNeeded();
        }

        public void PlaySelectedCard()
        {
            int? selectedIndex = view.GetSelectedCardIndex();
            if (selectedIndex == null) return;

            var player = game.GetCurrentPlayer();
            if (selectedIndex < 0 || selectedIndex >= player.Hand.Count) return;

            var card = player.Hand[(int)selectedIndex];
            if (!game.PlayCard(card))
            {
                MessageBox.Show("Invalid move.");
                return;
            }

            game.NextTurn();
            UpdateView();
            ProcessComputerTurnIfNeeded();
        }

        public void PickUpStack()
        {
            game.PickUpStack();
            game.NextTurn();
            UpdateView();
            ProcessComputerTurnIfNeeded();
        }

        private void ProcessComputerTurnIfNeeded()
        {
            if (game.GameEnded) return; // <- Add this

            var currentPlayer = game.GetCurrentPlayer();
            if (currentPlayer.IsComputer)
            {
                Task.Delay(1000).ContinueWith(_ =>
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        if (!game.GameEnded && game.GetCurrentPlayer().IsComputer) // <- extra safeguard
                        {
                            ProcessComputerTurn();
                        }
                    });
                });
            }
        }

        private void ProcessComputerTurn()
        {
            if (game.GameEnded) return; // <- Prevent logic

            var currentPlayer = game.GetCurrentPlayer();
            var topCard = game.GetTopCard();
            Card? cardToPlay = AIplayer.ChooseCard(currentPlayer, topCard, game.IsWildTurn);

            if (cardToPlay != null)
            {
                game.PlayCard(cardToPlay);
            }
            else
            {
                game.PickUpStack();
            }

            game.NextTurn();
            UpdateView();
            ProcessComputerTurnIfNeeded();
        }


        private void UpdateView()
        {
            if (game.GameEnded)
                return;

            if (game.IsGameOver(out var winner))
            {
                MessageBox.Show($"{winner!.Name} wins!");
                view.DisableGameControls();
                game.GameEnded = true;
                return; // Prevent further updates
            }

            var topCard = game.GetTopCard();
            view.UpdateTopCard(topCard?.GetImagePath());

            var hand = game.GetCurrentPlayer().Hand;
            string[] imagePaths = hand.ConvertAll(c => c.GetImagePath()).ToArray();
            view.UpdatePlayerHand(imagePaths);

            view.UpdateCurrentPlayer(game.GetCurrentPlayer().Name);
        }

    }
}
