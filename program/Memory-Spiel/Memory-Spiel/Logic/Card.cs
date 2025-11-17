using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Memory_Spiel.Logic
{
    public class Card
    {
        public int Id { get; set; }
        public string Symbol { get; set; }
        public bool IsRevealed { get; private set; }
        public bool IsMatched { get; private set; }

        public Card(int id, string symbol)
        {
            Id = id;
            Symbol = symbol;
            IsRevealed = false;
            IsMatched = false;
        }

        public void Flip()
        {
            if (!IsMatched)
                IsRevealed = !IsRevealed;
        }

        public bool Match(Card other)
        {
            if (other == null) return false;

            if (this.Symbol == other.Symbol)
            {
                this.IsMatched = true;
                other.IsMatched = true;
                return true;
            }
            return false;
        }
    }
}
