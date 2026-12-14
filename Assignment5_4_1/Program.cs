using System;

namespace Assignment5_4_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("  Assignment 5.4 - Question 1: Recursive Digit Display    ");
            Console.WriteLine("==========================================================\n");

            long number = ReadLong("Input any number : ");
            Console.Write($"The digits in the number {number} are : ");

            long absNumber = Math.Abs(number);
            if (number < 0)
            {
                Console.Write("- ");
            }
            DisplayDigits(absNumber);
            Console.WriteLine();
        }

        /// <summary>
        /// Recursively displays the individual digits of a non-negative integer from left to right.
        /// Uses head recursion so digits print in natural order during call-stack unwinding.
        /// </summary>
        public static void DisplayDigits(long n)
        {
            if (n < 10)
            {
                Console.Write(n);
                return;
            }

            DisplayDigits(n / 10);
            Console.Write($" {n % 10}");
        }

        private static long ReadLong(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? line = Console.ReadLine();
                if (line == null) Environment.Exit(0);
                if (long.TryParse(line.Trim(), out long val)) return val;
                Console.WriteLine("Please enter a valid integer.");
            }
        }
    }
}
