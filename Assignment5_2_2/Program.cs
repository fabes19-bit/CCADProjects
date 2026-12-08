using System;

namespace Assignment5_2_2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine(" Assignment 5.2 - Question 2: Natural Numbers (Recursion) ");
            Console.WriteLine("==========================================================\n");

            int n = ReadPositiveInt("How many numbers to print : ");
            PrintNaturalNumbers(n);
            Console.WriteLine();
        }

        /// <summary>
        /// Prints the first n natural numbers (1 to n) using head recursion.
        /// </summary>
        public static void PrintNaturalNumbers(int n)
        {
            if (n <= 0)
            {
                return; // Base case
            }

            PrintNaturalNumbers(n - 1);
            Console.Write(n == 1 ? $"{n}" : $" {n}");
        }

        private static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? line = Console.ReadLine();
                if (line == null) Environment.Exit(0);
                if (int.TryParse(line.Trim(), out int val) && val > 0) return val;
                Console.WriteLine("Please enter a positive integer.");
            }
        }
    }
}
