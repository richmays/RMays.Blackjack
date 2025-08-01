using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RMays.Blackjack.Engine
{
    public interface IDeck
    {
        void Shuffle();
        int Pop();
        void Reset();
        int Size();

        string Save();
        void Load(string deckConfig);
    }
}
