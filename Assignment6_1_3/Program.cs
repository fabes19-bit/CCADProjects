using System;
using System.Collections.Generic;

namespace Assignment6_1_3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("   Assignment 6.1 - Q3: Move Zeroes In-Place              ");
            Console.WriteLine("==========================================================\n");

            Console.WriteLine("--- Assignment Examples ---");
            int[] ex1 = { 0, 1, 0, 3, 12 };
            Console.Write($"Input:  [{string.Join(",", ex1)}] -> ");
            MoveZeroes(ex1);
            Console.WriteLine($"Output: [{string.Join(",", ex1)}]");

            int[] ex2 = { 0 };
            Console.Write($"Input:  [{string.Join(",", ex2)}] -> ");
            MoveZeroes(ex2);
            Console.WriteLine($"Output: [{string.Join(",", ex2)}]\n");

            Console.Write("Enter integers separated by spaces or commas (or Enter to skip): ");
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
                int[] userArr = parsed.ToArray();
                Console.Write($"Input:  [{string.Join(",", userArr)}] -> ");
                MoveZeroes(userArr);
                Console.WriteLine($"Output: [{string.Join(",", userArr)}]");
            }
        }

        /// <summary>
        /// Moves all 0's to the end of nums in-place while preserving relative order of non-zeros.
        /// Two-pointer compaction: Time O(N), Auxiliary Space O(1) (zero array copies).
        /// </summary>
        public static void MoveZeroes(int[] nums)
        {
            if (nums == null || nums.Length <= 1)
            {
                return;
            }

            int insertPos = 0;

            // Pass 1: Shift all non-zero elements to the front in original relative order
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] != 0)
                {
                    if (i != insertPos)
                    {
                        (nums[insertPos], nums[i]) = (nums[i], nums[insertPos]);
                    }
                    insertPos++;
                }
            }
        }
    }
}
