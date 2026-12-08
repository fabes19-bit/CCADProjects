using System;
using System.Collections.Generic;

namespace Assignment5_1_3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("    Assignment 5.1 - Question 3: Contains Duplicate       ");
            Console.WriteLine("==========================================================\n");

            Console.WriteLine("--- Assignment Examples ---");
            int[] ex1 = { 1, 2, 3, 1 };
            Console.WriteLine($"Input: [{string.Join(",", ex1)}] -> {ContainsDuplicate(ex1).ToString().ToLower()}");

            int[] ex2 = { 1, 2, 3, 4 };
            Console.WriteLine($"Input: [{string.Join(",", ex2)}] -> {ContainsDuplicate(ex2).ToString().ToLower()}");

            int[] ex3 = { 1, 1, 1, 3, 3, 4, 3, 2, 4, 2 };
            Console.WriteLine($"Input: [{string.Join(",", ex3)}] -> {ContainsDuplicate(ex3).ToString().ToLower()}\n");

            Console.Write("Enter integers separated by commas or spaces (or press Enter to skip): ");
            string? line = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(line))
            {
                string[] parts = line.Split(new[] { ' ', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                var parsed = new List<int>();
                foreach (string part in parts)
                {
                    if (int.TryParse(part, out int val))
                    {
                        parsed.Add(val);
                    }
                }
                int[] userArray = parsed.ToArray();
                Console.WriteLine($"Input: [{string.Join(",", userArray)}] -> {ContainsDuplicate(userArray).ToString().ToLower()}");
            }
        }

        /// <summary>
        /// Returns true if any value appears at least twice in the array; false if all elements are distinct.
        /// Uses HashSet<int> for O(N) average time complexity.
        /// </summary>
        public static bool ContainsDuplicate(int[] nums)
        {
            if (nums == null || nums.Length < 2)
            {
                return false;
            }

            var seen = new HashSet<int>();
            foreach (int num in nums)
            {
                if (!seen.Add(num))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
