using NUnit.Framework;
using RMays.Blackjack.Engine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMays.Blackjack.EngineTests
{
    [TestFixture]
    public class DeckTests
    {
        [Test]
        public void Deck_FairShuffler()
        {
            var deck = new StringDeck(1);
            deck.Load("1|AKQ");
            Dictionary<string, int> freq = new Dictionary<string, int>();
            freq.Add("AKQ", 0);
            freq.Add("AQK", 0);
            freq.Add("KAQ", 0);
            freq.Add("KQA", 0);
            freq.Add("QAK", 0);
            freq.Add("QKA", 0);

            for(int i = 0; i < 10000000; i++)
            {
                deck.Load("1|AKQ");
                deck.Shuffle();
                var result = deck.Save();
                freq[result.Split('|')[1]]++;
            }

            foreach(var key in freq.Keys)
            {
                Console.WriteLine(key + ":" + freq[key]);
            }
        }
    }
}
