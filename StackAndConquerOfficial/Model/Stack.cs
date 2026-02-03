using System.Collections.Generic;

namespace StackAndConquerOfficial.Model
{
    public class Stack
    {
        private List<Card> cards;

        public Stack()
        {
            cards = new List<Card>();
        }

        public void AddCard(Card card)
        {
            if (card != null)
                cards.Add(card);
        }

        public void AddCards(List<Card> newCards)
        {
            if (newCards != null)
                cards.AddRange(newCards);
        }

        public Card? GetTopCard()
        {
            if (cards.Count == 0)
                return null;
            return cards[^1]; // ^1 means "last item" (C# 8+)
        }

        public List<Card> PickUpStack()
        {
            List<Card> pickedUpCards = new List<Card>(cards);
            cards.Clear();
            return pickedUpCards;
        }

        public void Clear()
        {
            cards.Clear();
        }

        public int Count => cards.Count;
    }
}
