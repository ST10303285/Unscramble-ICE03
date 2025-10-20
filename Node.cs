using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Unscramble
{
    class Node
    {
        public string Word;
        public Node Left;
        public Node Right;

        public Node(string word)
        {
            Word = word;
        }
    }
}
