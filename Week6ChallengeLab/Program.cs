using System;
using System.Collections.Generic;

namespace Week6ChallengeLab
{
    public class Program
    {
        private static readonly Queue<int> tokenQueue = new Queue<int>();

        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("   Week 6 Challenge Lab: Rotate Matrix 90° Clockwise      ");
            Console.WriteLine("   (Strict In-Place Algorithm — O(1) Auxiliary Space)     ");
            Console.WriteLine("==========================================================\n");

            // Example 1 from prompt
            int[,] example = {
                { 1, 2, 3 },
                { 4, 5, 6 },
                { 7, 8, 9 }
            };

            Console.WriteLine("--- Example 1: Original 3x3 Matrix ---");
            PrintMatrix(example);

            RotateClockwise90InPlace(example, showSteps: true);

            Console.WriteLine("\n--- Final Output (Rotated 90° Clockwise) ---");
            PrintMatrix(example);

            // Optional custom matrix test
            Console.Write("\nTest a custom n x n matrix? Enter size n (or 0/Enter to exit): ");
            string? line = Console.ReadLine();
            if (int.TryParse(line?.Trim(), out int n) && n > 0)
            {
                int[,] custom = new int[n, n];
                Console.WriteLine($"Enter {n * n} elements row by row (spaces or one-by-one):");
                for (int r = 0; r < n; r++)
                {
                    for (int c = 0; c < n; c++)
                    {
                        custom[r, c] = ReadElement($"element [{r},{c}]: ");
                    }
                }

                Console.WriteLine("\nOriginal Matrix:");
                PrintMatrix(custom);

                RotateClockwise90InPlace(custom, showSteps: false);

                Console.WriteLine("\nRotated 90° Clockwise (In-Place):");
                PrintMatrix(custom);
            }
        }

        /// <summary>
        /// Rotates an n x n 2D matrix 90 degrees clockwise IN-PLACE without allocating another matrix.
        /// Step 1: Transpose across the main diagonal (swap matrix[i, j] with matrix[j, i]).
        /// Step 2: Reverse each row horizontally.
        /// Time Complexity: O(N^2), Space Complexity: O(1).
        /// </summary>
        public static void RotateClockwise90InPlace(int[,] matrix, bool showSteps = false)
        {
            if (matrix == null) return;
            int n = matrix.GetLength(0);
            if (n != matrix.GetLength(1))
            {
                throw new ArgumentException("Matrix must be square (n x n) for in-place rotation.");
            }

            // Step 1: Transpose in-place
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    (matrix[i, j], matrix[j, i]) = (matrix[j, i], matrix[i, j]);
                }
            }

            if (showSteps)
            {
                Console.WriteLine("\nStep 1 (After In-Place Transpose):");
                PrintMatrix(matrix);
            }

            // Step 2: Reverse each row in-place
            for (int row = 0; row < n; row++)
            {
                int left = 0;
                int right = n - 1;
                while (left < right)
                {
                    (matrix[row, left], matrix[row, right]) = (matrix[row, right], matrix[row, left]);
                    left++;
                    right--;
                }
            }
        }

        public static void PrintMatrix(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            for (int r = 0; r < rows; r++)
            {
                Console.Write("  |");
                for (int c = 0; c < cols; c++)
                {
                    Console.Write($" {matrix[r, c],3} |");
                }
                Console.WriteLine();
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
