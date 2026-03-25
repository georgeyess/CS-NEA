using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CS_NEA
{
    public enum level
    {
        ALevel,
        GCSE,
        NonSpecific
    }
    
    internal class Flashcard
    {
        public string front { get; set; }
        public string back { get; set; }
    }

    internal class FlashcardSet
    {
        public string setName { get; set; }public string topic { get; set; }
        public List<Flashcard> cards { get; set; }
        public level level;
    }
}
