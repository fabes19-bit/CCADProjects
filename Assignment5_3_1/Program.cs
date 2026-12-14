using System;
using System.Collections.Generic;

namespace Assignment5_3_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("     Assignment 5.3 - Question 1: Can Place Flowers       ");
            Console.WriteLine("==========================================================\n");

            Console.WriteLine("--- Assignment Examples ---");
            int[] ex1 = { 1, 0, 0, 0, 1 };
            Console.WriteLine($"flowerbed = [{string.Join(",", ex1)}], n = 1 -> {CanPlaceFlowers(ex1, 1).ToString().ToLower()}");

            int[] ex2 = { 1, 0, 0, 0, 1 };
            Console.WriteLine($"flowerbed = [{string.Join(",", ex2)}], n = 2 -> {CanPlaceFlowers(ex2, 2).ToString().ToLower()}\n");

            Console.Write("Enter flowerbed plots (0s and 1s separated by spaces/commas, or Enter to skip): ");
            string? line = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(line))
            {
                string[] parts = line.Split(new[] { ' ', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                var plots = new List<int>();
                foreach (string part in parts)
                {
                    if (int.TryParse(part, out int val) && (val == 0 || val == 1))
                    {
                        plots.Add(val);
                    }
                }

                Console.Write("Enter number of new flowers (n): ");
                if (int.TryParse(Console.ReadLine()?.Trim(), out int n))
                {
                    int[] bed = plots.ToArray();
                    Console.WriteLine($"flowerbed = [{string.Join(",", bed)}], n = {n} -> {CanPlaceFlowers(bed, n).ToString().ToLower()}");
                }
            }
        }

        /// <summary>
        /// Greedy O(N) scan checking whether n flowers can be planted without adjacent flowers.
        /// Clones input so the caller's original array is not mutated.
        /// </summary>
        public static bool CanPlaceFlowers(int[] flowerbed, int n)
        {
            if (n <= 0) return true;
            if (flowerbed == null || flowerbed.Length == 0) return false;

            int[] bed = (int[])flowerbed.Clone();
            int planted = 0;

            for (int i = 0; i < bed.Length; i++)
            {
                if (bed[i] == 0)
                {
                    bool emptyLeft = (i == 0) || (bed[i - 1] == 0);
                    bool emptyRight = (i == bed.Length - 1) || (bed[i + 1] == 0);

                    if (emptyLeft && emptyRight)
                    {
                        bed[i] = 1;
                        planted++;
                        if (planted >= n)
                        {
                            return true;
                        }
                    }
                }
            }

            return planted >= n;
        }
    }
}
