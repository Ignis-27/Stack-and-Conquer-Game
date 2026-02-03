namespace StackAndConquerOfficial.Model
{
    public enum Suit
    {
        Hearts,
        Diamonds,
        Clubs,
        Spades
    }

    public class Card
    {
        public int Rank { get; set; } // 2-14 (Jack = 11, Queen = 12, King = 13, Ace = 14)
        public Suit Suit { get; set; }

        public bool IsPowerCard => Rank == 2 || Rank == 10;

        public string GetCardName()
        {
            return $"{GetRankName()} of {Suit}";
        }

        public override string ToString()
        {
            return $"{Rank} of {Suit}";
        }


        private string GetRankName()
        {
            return Rank switch
            {
                11 => "Jack",
                12 => "Queen",
                13 => "King",
                14 => "Ace",
                _ => Rank.ToString()
            };
        }

        public string GetImagePath()
        {
            string rankName = Rank switch
            {
                11 => "jack",
                12 => "queen",
                13 => "king",
                14 => "ace",
                _ => Rank.ToString()
            };

            // This path is relative to the output directory
            return System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "Cards", "png", $"{rankName}_of_{Suit.ToString().ToLower()}.png");

        }


    }
}
