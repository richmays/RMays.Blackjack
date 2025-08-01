using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMays.Blackjack.Engine
{
    public class StringDeck : IDeck
    {
        private int NumberOfDecks;
        private string Cards = "";
        private Random random = new Random();

        public StringDeck(int numberOfDecks)
        {
            NumberOfDecks = numberOfDecks;
            Reset();
        }

        public void Reset()
        {
            var sbCards = new StringBuilder();
            for (int i = 0; i < NumberOfDecks; i++)
            {
                for (int s = 0; s < 4; s++)
                {
                    sbCards.Append("A23456789TJQK");
                }
            }
            Cards = sbCards.ToString();
        }

        public int Pop()
        {
            var card = Cards[0];
            Cards = Cards.Substring(1);
            return card;
        }

        public string Save()
        {
            return $"{NumberOfDecks}|{Cards}";
        }

        public void Load(string deckConfig)
        {
            NumberOfDecks = int.Parse(deckConfig.Split('|')[0]);
            Cards = deckConfig.Split('|')[1];
        }

        public void Shuffle()
        {
            var arrCards = Cards.ToCharArray();
            for (int i = 0; i < arrCards.Length - 1; i++)
            {
                var j = random.Next(i, arrCards.Length);

                var tmp = arrCards[j];
                arrCards[j] = arrCards[i];
                arrCards[i] = tmp;
            }

            Cards = new string(arrCards);
        }

        public int Size()
        {
            return Cards.Length;
        }
    }
}
