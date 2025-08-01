using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMays.Blackjack.Engine
{
    /// <summary>
    /// The gamestate.  Contains the dealer's up card, player's total points, frequency of each card remaining in the deck,
    /// and other flags (eg. can the player split, can the player surrender, can the player buy insurance etc)
    /// </summary>
    public class DeckState
    {
        public byte DealerUpCardValue { get; set; }
        public byte PlayerPoints { get; set; }
        /// <summary>
        /// How many of each card remain in the deck
        /// Index 0: number of T, J, Q, Ks
        /// Index 1: number of As
        /// Index 2: number of 2s
        /// ...
        /// Index 8: number of 8s
        /// Index 9: number of 9s
        /// </summary>
        public byte[] Frequencies { get; set; }

        public DeckState()
        {
            DealerUpCardValue = 0;
            PlayerPoints = 0;
            Frequencies = new byte[10];
            for (int i = 0; i < 10; i++)
            {
                Frequencies[i] = 0;
            }
        }

        public void Reset(int decks)
        {
            DealerUpCardValue = 0;
            PlayerPoints = 0;
            Frequencies[0] = (byte)(decks * 16);
            for (int i = 1; i < 10; i++)
            {
                Frequencies[i] = (byte)(decks * 4);
            }
        }

        public override string ToString()
        {
            StringBuilder result = new StringBuilder($"{DealerUpCardValue}|{PlayerPoints}|A:{Frequencies[1]}");
            for (int i = 2; i < 10; i++)
            {
                result.Append($",{i}:{Frequencies[i]}");
            }
            result.Append($",T:{Frequencies[0]}");
            return result.ToString();
        }

        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }
    }
}
