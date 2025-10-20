using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Unscramble
{
    class BinarySearchTree
    {
        public Node Root;

        // Insert a word into the BST
        public void Insert(string word)
        {
            Root = InsertRec(Root, word);
        }

        private Node InsertRec(Node root, string word)
        {
            if (root == null)
                return new Node(word);

            if (string.Compare(word, root.Word) < 0)
                root.Left = InsertRec(root.Left, word);
            else
                root.Right = InsertRec(root.Right, word);

            return root;
        }

        // Search for words that match the scrambled input
        public void FindMatches(Node node, string sortedInput, List<string> matches)
        {
            if (node == null)
                return;

            // Left branch
            FindMatches(node.Left, sortedInput, matches);

            // Check current word
            string sortedWord = String.Concat(node.Word.OrderBy(c => c));
            if (sortedWord == sortedInput)
                matches.Add(node.Word);

            // Right branch
            FindMatches(node.Right, sortedInput, matches);
        }
    }
}
