using System;
using System.Collections.Generic;
using System.Linq;

namespace Unscramble
{
    class Program
    {
        static void Main()
        {
            //Dictionary
            string[] words = { "face", "read", "sweet", "greet", "cat", "fall", "bat", "sat", "tab" };

            // Build BST
            BinarySearchTree tree = new BinarySearchTree();
            foreach (string w in words)
                tree.Insert(w);

            // Get input
            Console.Write("Enter scrambled word: ");
            string input = Console.ReadLine().ToLower();

            // Sort input letters
            string sortedInput = String.Concat(input.OrderBy(c => c));

            // Find matches
            List<string> matches = new List<string>();
            tree.FindMatches(tree.Root, sortedInput, matches);

            // Output
            if (matches.Count > 0)
            {
                Console.WriteLine("\nPossible unscrambled words:");
                foreach (string word in matches)
                    Console.WriteLine(word);
            }
            else
            {
                Console.WriteLine("\nNo matching words found.");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

