using System;

namespace Assignment5_1_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("    Assignment 5.1 - Question 1: Integer Palindrome       ");
            Console.WriteLine("==========================================================\n");

            Console.WriteLine("--- Assignment Examples ---");
            Console.WriteLine($"IsPalindrome(121)  -> {IsPalindrome(121).ToString().ToLower()}");
            Console.WriteLine($"IsPalindrome(-121) -> {IsPalindrome(-121).ToString().ToLower()}");
            Console.WriteLine($"IsPalindrome(10)   -> {IsPalindrome(10).ToString().ToLower()}\n");

            Console.Write("Enter an integer to test: ");
            string? line = Console.ReadLine();
            if (int.TryParse(line?.Trim(), out int x))
            {
                bool result = IsPalindrome(x);
                Console.WriteLine($"IsPalindrome({x}) -> {result.ToString().ToLower()}");
            }
            else if (!string.IsNullOrWhiteSpace(line))
            {
                Console.WriteLine("Invalid integer.");
            }
        }

        /// <summary>
        /// Determines whether an integer is a palindrome by reversing only half of the digits.
        /// Time: O(log10 n), Space: O(1) — zero string allocations.
        /// </summary>
        public static bool IsPalindrome(int x)
        {
            // Negative numbers (e.g., -121) and non-zero numbers ending in 0 (e.g., 10) cannot be palindromes.
            if (x < 0 || (x % 10 == 0 && x != 0))
            {
                return false;
            }

            int reversedHalf = 0;
            while (x > reversedHalf)
            {
                reversedHalf = (reversedHalf * 10) + (x % 10);
                x /= 10;
            }

            // Even digit count: x == reversedHalf
            // Odd digit count: x == reversedHalf / 10 (middle digit doesn't affect palindrome)
            return x == reversedHalf || x == reversedHalf / 10;
        }
    }
}
