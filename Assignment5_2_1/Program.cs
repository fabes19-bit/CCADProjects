using System;

namespace Assignment5_2_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("   Assignment 5.2 - Question 1: Length of Last Word       ");
            Console.WriteLine("==========================================================\n");

            Console.WriteLine("--- Assignment Examples ---");
            string ex1 = "Hello World";
            Console.WriteLine($"Input: \"{ex1}\" -> {LengthOfLastWord(ex1)}");

            string ex2 = " fly me to the moon ";
            Console.WriteLine($"Input: \"{ex2}\" -> {LengthOfLastWord(ex2)}\n");

            Console.Write("Enter a string of words and spaces (or press Enter to skip): ");
            string? input = Console.ReadLine();
            if (!string.IsNullOrEmpty(input))
            {
                Console.WriteLine($"Length of last word: {LengthOfLastWord(input)}");
            }
        }

        /// <summary>
        /// Scans backwards from the end of the string to find the length of the last non-space word.
        /// Time: O(N), Space: O(1) — zero string splitting or heap allocations.
        /// </summary>
        public static int LengthOfLastWord(string s)
        {
            if (string.IsNullOrEmpty(s))
            {
                return 0;
            }

            int i = s.Length - 1;
            int length = 0;

            // Skip trailing spaces
            while (i >= 0 && s[i] == ' ')
            {
                i--;
            }

            // Count characters of the last word
            while (i >= 0 && s[i] != ' ')
            {
                length++;
                i--;
            }

            return length;
        }
    }
}
