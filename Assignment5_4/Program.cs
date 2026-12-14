using System;
using System.Collections.Generic;

namespace Assignment5_4
{
    internal class Program
    {
        private static readonly Queue<int> tokenQueue = new Queue<int>();

        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==========================================================");
                Console.WriteLine("     Data Structures & Algorithms - Assignment 5.4        ");
                Console.WriteLine("==========================================================");
                Console.WriteLine("1. Question 1: Display Individual Digits (Recursion)");
                Console.WriteLine("2. Question 2: Sum of Right Diagonal of a Matrix");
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
            Console.WriteLine("  Question 1: Recursive Digit Display");
            Console.WriteLine("----------------------------------------------------------");

            long number = ReadLong("Input any number : ");
            Console.Write($"The digits in the number {number} are : ");
            if (number < 0) Console.Write("- ");
            DisplayDigits(Math.Abs(number));
            Console.WriteLine();
        }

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

        static void RunQuestion2()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 2: Matrix Right Diagonal Sum");
            Console.WriteLine("----------------------------------------------------------");
            tokenQueue.Clear();

            int size = ReadPositiveInt("Input the size of the square matrix : ");
            int[,] matrix = new int[size, size];

            Console.WriteLine("Input elements in the first matrix :");
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    matrix[i, j] = ReadElement($"element - [{i}],[{j}] : ");
                }
            }

            Console.WriteLine("\nThe matrix is :");
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    Console.Write(j == 0 ? $"{matrix[i, j]}" : $" {matrix[i, j]}");
                }
                Console.WriteLine();
            }

            int rightSum = SumRightDiagonal(matrix);
            Console.WriteLine($"Addition of the right Diagonal elements is :{rightSum}");
        }

        public static int SumRightDiagonal(int[,] matrix)
        {
            int size = matrix.GetLength(0);
            int sum = 0;
            for (int i = 0; i < size; i++)
            {
                sum += matrix[i, size - 1 - i];
            }
            return sum;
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

        private static int ReadElement(string prompt)
        {
            while (tokenQueue.Count == 0)
            {
                Console.Write(prompt);
                string? line = Console.ReadLine();
                if (line == null) Environment.Exit(0);
                if (string.IsNullOrWhiteSpace(line)) continue;

                string[] parts = line.Split(new[] { ' ', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string part in parts)
                {
                    if (int.TryParse(part, out int val))
                    {
                        tokenQueue.Enqueue(val);
                    }
                }
            }

            return tokenQueue.Dequeue();
        }
    }
}
