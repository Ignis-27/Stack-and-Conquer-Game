using System.Collections.Generic;

namespace StackAndConquerOfficial.Model
{
    internal class AIplayer
    {
        /// <summary> 
        /// Chooses a valid card from the player's hand based on the top card and wild turn status.
        /// Returns the first valid card found, or null if no valid card is available.
        /// </summary>
        public static Card? ChooseCard(Player player, Card? topCard, bool isWildTurn)
        {
            foreach (var card in player.Hand)
            {
                if (isWildTurn || Rules.IsValidMove(card, topCard))
                {
                    return card;
                }
            }
            return null;
        }
    }
}
