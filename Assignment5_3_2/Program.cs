using System;

namespace Assignment5_3_2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("      Assignment 5.3 - Question 2: Climbing Stairs        ");
            Console.WriteLine("==========================================================\n");

            Console.WriteLine("--- Assignment Examples ---");
            Console.WriteLine($"ClimbStairs(2) -> {ClimbStairs(2)}");
            Console.WriteLine($"ClimbStairs(3) -> {ClimbStairs(3)}\n");

            Console.Write("Enter number of steps (n): ");
            string? line = Console.ReadLine();
            if (int.TryParse(line?.Trim(), out int n) && n >= 0)
            {
                Console.WriteLine($"Distinct ways to climb {n} step(s): {ClimbStairs(n)}");
            }
            else if (!string.IsNullOrWhiteSpace(line))
            {
                Console.WriteLine("Please enter a valid non-negative integer.");
            }
        }

        /// <summary>
        /// Computes the number of distinct ways to reach the nth step taking 1 or 2 steps at a time.
        /// Iterative Fibonacci / DP approach: Time O(N), Space O(1).
        /// </summary>
        public static long ClimbStairs(int n)
        {
            if (n <= 0) return 0;
            if (n == 1) return 1;
            if (n == 2) return 2;

            long twoStepsBack = 1;
            long oneStepBack = 2;

            for (int i = 3; i <= n; i++)
            {
                long current = oneStepBack + twoStepsBack;
                twoStepsBack = oneStepBack;
                oneStepBack = current;
            }

            return oneStepBack;
        }
    }
}
