using System;

namespace Assignment5_2_4
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("  Assignment 5.2 - Question 4: Recursive Palindrome Check ");
            Console.WriteLine("==========================================================\n");

            Console.Write("Input a string : ");
            string input = Console.ReadLine() ?? "";

            bool isPalindrome = IsPalindrome(input, 0, input.Length - 1);
            Console.WriteLine(isPalindrome ? "The string is Palindrome." : "The string is not Palindrome.");
        }

        /// <summary>
        /// Recursively checks whether a string reads the same forward and backward.
        /// Case-insensitive comparison for robust word checks (e.g., RADAR or Radar).
        /// </summary>
        public static bool IsPalindrome(string text, int left, int right)
        {
            if (string.IsNullOrEmpty(text) || left >= right)
            {
                return true; // Base case: 0 or 1 remaining character is always a palindrome
            }

            if (char.ToUpperInvariant(text[left]) != char.ToUpperInvariant(text[right]))
            {
                return false;
            }

            return IsPalindrome(text, left + 1, right - 1);
        }
    }
}
