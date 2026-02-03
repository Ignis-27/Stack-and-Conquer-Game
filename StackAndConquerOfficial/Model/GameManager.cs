using System.Collections.Generic;

namespace StackAndConquerOfficial.Model
{
    public class GameManager
    {
        private List<Player> players;
        private Deck deck;
        private Stack stack;
        private int currentPlayerIndex;
        private bool isWildTurn;

        public bool GameEnded { get; set; }

        public bool IsWildTurn => isWildTurn;

        public GameManager(List<string> playerNames, List<bool> isComputerFlags)
        {
            deck = new Deck();
            stack = new Stack();
            players = new List<Player>();
            currentPlayerIndex = 0;
            isWildTurn = false;

            for (int i = 0; i < playerNames.Count; i++)
                players.Add(new Player(i, playerNames[i]) { IsComputer = isComputerFlags[i] });

            DealCards();

            if (deck.CardsRemaining > 0)
            {
                var initialCard = deck.DrawCard();
                if (initialCard != null)
                {
                    stack.AddCard(initialCard);
                }
            }
        }

        public GameManager(List<string> playerNames)
            : this(playerNames, new List<bool>(new bool[playerNames.Count]))
        { }

        private void DealCards()
        {
            for (int i = 0; i < 5; i++)
            {
                foreach (var player in players)
                {
                    if (deck.CardsRemaining > 0)
                        player.AddCardToHand(deck.DrawCard());
                }
            }
        } 

        public Player GetCurrentPlayer() => players[currentPlayerIndex];
        public Card? GetTopCard() => stack.GetTopCard();

        public bool PlayCard(Card card)
        {
            var player = GetCurrentPlayer();
            var topCard = stack.GetTopCard();

            if (!isWildTurn && !Rules.IsValidMove(card, topCard))
                return false;

            player.RemoveCardFromHand(card);
            stack.AddCard(card);

            isWildTurn = card.Rank == 2;
            if (card.Rank == 10)
            {
                Rules.ApplyPowerCardEffect(card, stack);
                isWildTurn = false;
            }

            return true;
        }

        public void PickUpStack()
        {
            var player = GetCurrentPlayer();
            player.AddCardsToHand(stack.PickUpStack());
            isWildTurn = false;
        }

        public void NextTurn()
        {
            currentPlayerIndex = (currentPlayerIndex + 1) % players.Count;
        }

        public bool IsGameOver(out Player? winner)
        {
            foreach (var player in players)
            {
                if (player.HasNoCardsLeft())
                {
                    winner = player;
                    GameEnded = true;
                    return true;
                }
            }
            winner = null;
            return false;
        }

    }
}
