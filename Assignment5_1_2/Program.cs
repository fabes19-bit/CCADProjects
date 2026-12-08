using System;

namespace Assignment5_1_2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("  Assignment 5.1 - Question 2: Sum of Individual Digits   ");
            Console.WriteLine("==========================================================\n");

            int number = ReadInt("Enter a number: ");
            int sum = SumOfDigits(number);

            Console.WriteLine($"The sum of the digits of the number {number} is : {sum}");
        }

        /// <summary>
        /// Calculates the sum of the individual digits of an integer using modulo 10 extraction.
        /// </summary>
        public static int SumOfDigits(int number)
        {
            long remaining = Math.Abs((long)number);
            int sum = 0;

            while (remaining > 0)
            {
                sum += (int)(remaining % 10);
                remaining /= 10;
            }

            return sum;
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? line = Console.ReadLine();
                if (line == null) Environment.Exit(0);
                if (int.TryParse(line.Trim(), out int val)) return val;
                Console.WriteLine("Please enter a valid integer.");
            }
        }
    }
}
