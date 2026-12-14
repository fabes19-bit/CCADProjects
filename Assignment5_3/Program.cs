using System;
using System.Collections.Generic;

namespace Assignment5_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==========================================================");
                Console.WriteLine("     Data Structures & Algorithms - Assignment 5.3        ");
                Console.WriteLine("==========================================================");
                Console.WriteLine("1. Question 1: Can Place Flowers (Greedy)");
                Console.WriteLine("2. Question 2: Climbing Stairs (Dynamic Programming)");
                Console.WriteLine("3. Run Both Questions Sequentially");
                Console.WriteLine("4. Exit");
                Console.Write("Select an option (1-4): ");

                string? raw = Console.ReadLine();
                if (raw == null) break;
                string choice = raw.Trim();

                switch (choice)
                {
                    case "1":
                        RunQuestion1();
                        break;
                    case "2":
                        RunQuestion2();
                        break;
                    case "3":
                        RunQuestion1();
                        Console.WriteLine();
                        RunQuestion2();
                        break;
                    case "4":
                        running = false;
                        Console.WriteLine("Exiting program. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please enter 1-4.");
                        break;
                }
            }
        }

        static void RunQuestion1()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 1: Can Place Flowers");
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine($"flowerbed = [1,0,0,0,1], n = 1 -> {CanPlaceFlowers(new[] { 1, 0, 0, 0, 1 }, 1).ToString().ToLower()}");
            Console.WriteLine($"flowerbed = [1,0,0,0,1], n = 2 -> {CanPlaceFlowers(new[] { 1, 0, 0, 0, 1 }, 2).ToString().ToLower()}");

            Console.Write("Enter custom plots (0s and 1s, or Enter to skip): ");
            string? line = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(line))
            {
                string[] parts = line.Split(new[] { ' ', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                var plots = new List<int>();
                foreach (string part in parts)
                {
                    if (int.TryParse(part, out int val) && (val == 0 || val == 1)) plots.Add(val);
                }

                Console.Write("Enter n: ");
                if (int.TryParse(Console.ReadLine()?.Trim(), out int n))
                {
                    int[] bed = plots.ToArray();
                    Console.WriteLine($"[{string.Join(",", bed)}], n = {n} -> {CanPlaceFlowers(bed, n).ToString().ToLower()}");
                }
            }
        }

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
                        if (planted >= n) return true;
                    }
                }
            }
            return planted >= n;
        }

        static void RunQuestion2()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 2: Climbing Stairs");
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine($"ClimbStairs(2) -> {ClimbStairs(2)}");
            Console.WriteLine($"ClimbStairs(3) -> {ClimbStairs(3)}");

            Console.Write("Enter custom steps (n, or Enter to skip): ");
            string? line = Console.ReadLine();
            if (int.TryParse(line?.Trim(), out int n) && n >= 0)
            {
                Console.WriteLine($"Distinct ways to climb {n} step(s): {ClimbStairs(n)}");
            }
        }

        public static long ClimbStairs(int n)
        {
            if (n <= 0) return 0;
            if (n == 1) return 1;
            if (n == 2) return 2;

            long prev2 = 1;
            long prev1 = 2;
            for (int i = 3; i <= n; i++)
            {
                long curr = prev1 + prev2;
                prev2 = prev1;
                prev1 = curr;
            }
            return prev1;
        }
    }
}
