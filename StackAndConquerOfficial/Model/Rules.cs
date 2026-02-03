namespace StackAndConquerOfficial.Model
{
    public static class Rules
    {
        // Determines if the move is valid based on current stack top
        public static bool IsValidMove(Card playedCard, Card? topCard)
        {
            if (topCard == null)
            {
                return true;
            }

            if (playedCard.Rank == 2)
            {
                return true;
            }

            bool valid = playedCard.Rank >= topCard.Rank;
            return valid;
        }

        // Applies power card effects and returns true if stack should be cleared
        public static bool ApplyPowerCardEffect(Card playedCard, Stack stack)
        {
            if (playedCard.Rank == 10)
            {
                // 10 burns the stack (removes all cards from game)
                stack.Clear();
                return true;
            }

            // 2 allows the next player to play any card, so we let GameManager track that state
            return false;
        }

        // Optional: helper to identify if a card is a power card
        public static bool IsPowerCard(Card card)
        {
            return card.Rank == 2 || card.Rank == 10;
        }
    }
}
