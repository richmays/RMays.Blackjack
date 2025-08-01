using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMays.Blackjack.Engine
{
    /// <summary>
    /// Define a deck; it's a collection of integers (representations of cards) and frequencies.
    /// Argh.  There's 2 paths:
    /// - Array of chars (A, 2, 3, ... , 9, T, J, Q, K) of length 52 * N, where N is the number of decks.
    ///   - Useful for Monte Carlo simulation
    /// - Dictionary of (card_rank, frequency).
    ///   - Useful for finding the actual chance.
    /// Let's do the array of chars first.
    /// OH we can use both if we want!  We have the same interface (IDeck).  Why not create 2 implementations of a deck?  Brilliant!  Then we can see which is faster.
    /// </summary>
    public class Deck : IDeck, ICloneable, IDisposable
    {
 //       private Dictionary<int, int> NumCardsInDeck;
        private int NumberOfDecks = 1;
        private string DeckContents;
        

        public Deck(int numberOfDecks)
        {
            NumberOfDecks = numberOfDecks;
            Initialize();
        }

        public object Clone()
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
        }

        private void Initialize()
        {
            /*
            NumCardsInDeck = new Dictionary<int, int>
            {
                { 2, 4 * NumberOfDecks },
                { 3, 4 * NumberOfDecks },
                { 4, 4 * NumberOfDecks },
                { 5, 4 * NumberOfDecks },
                { 6, 4 * NumberOfDecks },
                { 7, 4 * NumberOfDecks },
                { 8, 4 * NumberOfDecks },
                { 9, 4 * NumberOfDecks },
                { 10, 16 * NumberOfDecks }, // T J Q K
                { 11, 4 * NumberOfDecks } // A
            };
            */
        }

        public int Pop()
        {
            throw new NotImplementedException();
        }

        public void Reset()
        {
            Initialize();
        }

        public void Shuffle()
        {
        }

        public string Save()
        {
            throw new NotImplementedException();
        }

        public void Load(string deckConfig)
        {
            throw new NotImplementedException();
        }

        public int Size()
        {
            throw new NotImplementedException();
        }

    }
}
