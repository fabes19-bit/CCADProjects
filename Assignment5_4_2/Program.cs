using System;
using System.Collections.Generic;

namespace Assignment5_4_2
{
    public class Program
    {
        private static readonly Queue<int> tokenQueue = new Queue<int>();

        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("  Assignment 5.4 - Question 2: Matrix Right Diagonal Sum  ");
            Console.WriteLine("==========================================================\n");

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

            int rightDiagonalSum = SumRightDiagonal(matrix);
            Console.WriteLine($"Addition of the right Diagonal elements is :{rightDiagonalSum}");
        }

        /// <summary>
        /// Computes the sum of the right (anti) diagonal elements: matrix[i, size - 1 - i].
        /// Runs in O(N) single loop rather than O(N^2).
        /// </summary>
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
