using System;

namespace Assignment5_2_3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine(" Assignment 5.2 - Question 3: Print n to 1 (Recursion)    ");
            Console.WriteLine("==========================================================\n");

            int n = ReadPositiveInt("How many numbers to print : ");
            PrintDescending(n);
            Console.WriteLine();
        }

        /// <summary>
        /// Prints numbers from n down to 1 using tail recursion.
        /// </summary>
        public static void PrintDescending(int n)
        {
            if (n <= 0)
            {
                return; // Base case
            }

            Console.Write(n == 1 ? $"{n}" : $"{n} ");
            PrintDescending(n - 1);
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
