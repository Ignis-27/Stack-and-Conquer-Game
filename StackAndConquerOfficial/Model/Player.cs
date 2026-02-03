namespace StackAndConquerOfficial.Model
{
    public class Player
    {
        public int PlayerId { get; set; }
        public string Name { get; set; }
        public List<Card> Hand { get; private set; }

        public bool IsComputer { get; set; } = false;

        public Player(int playerId, string? name = null)
        {
            PlayerId = playerId;
            Name = string.IsNullOrWhiteSpace(name) ? $"Player {playerId + 1}" : name;
            Hand = new List<Card>();
        }

        public void AddCardToHand(Card card) => Hand.Add(card);
        public void AddCardsToHand(List<Card> cards) => Hand.AddRange(cards);
        public bool HasPlayableCard(Card topCard) => Hand.Exists(card => Rules.IsValidMove(card, topCard));
        public void RemoveCardFromHand(Card card) => Hand.Remove(card);
        public bool HasNoCardsLeft() => Hand.Count == 0;
    }
}
