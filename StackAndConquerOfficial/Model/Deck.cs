using System;
using System.Collections.Generic;

namespace StackAndConquerOfficial.Model
{
    public class Deck
    {
        private List<Card> cards;
        private Random rng = new Random();

        public Deck()
        {
            cards = new List<Card>();
            InitializeDeck();
            Shuffle();
        }

        private void InitializeDeck()
        {
            cards.Clear();
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                for (int rank = 2; rank <= 14; rank++)
                {
                    cards.Add(new Card { Rank = rank, Suit = suit });
                }
            }
        }

        public void Shuffle()
        {
            int n = cards.Count;
            for (int i = n - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                (cards[i], cards[j]) = (cards[j], cards[i]);
            }
        }

        public Card? DrawCard()
        {
            if (cards.Count == 0) return null;

            Card topCard = cards[0];
            cards.RemoveAt(0);
            return topCard;
        }

        public int CardsRemaining => cards.Count;
    }
}
