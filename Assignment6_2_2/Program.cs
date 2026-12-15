using System;
using System.Collections.Generic;

namespace Assignment6_2_2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine(" Assignment 6.2 - Q2: Product of Array Except Self (O(n)) ");
            Console.WriteLine("==========================================================\n");

            Console.WriteLine("--- Assignment Examples ---");
            int[] ex1 = { 1, 2, 3, 4 };
            Console.WriteLine($"Input:  [{string.Join(",", ex1)}]");
            Console.WriteLine($"Output: [{string.Join(",", ProductExceptSelf(ex1))}]\n");

            int[] ex2 = { -1, 1, 0, -3, 3 };
            Console.WriteLine($"Input:  [{string.Join(",", ex2)}]");
            Console.WriteLine($"Output: [{string.Join(",", ProductExceptSelf(ex2))}]\n");

            Console.Write("Enter integers separated by spaces or commas (or Enter to skip): ");
            string? line = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(line))
            {
                string[] parts = line.Split(new[] { ' ', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                var list = new List<int>();
                foreach (string part in parts)
                {
                    if (int.TryParse(part, out int val))
                    {
                        list.Add(val);
                    }
                }
                int[] userArr = list.ToArray();
                if (userArr.Length > 0)
                {
                    Console.WriteLine($"Input:  [{string.Join(",", userArr)}]");
                    Console.WriteLine($"Output: [{string.Join(",", ProductExceptSelf(userArr))}]");
                }
            }
        }

        /// <summary>
        /// Computes answer[i] = product of all elements of nums except nums[i]
        /// in O(N) time without using division.
        /// Pass 1 computes prefix products (left of i).
        /// Pass 2 multiplies by suffix products (right of i).
        /// </summary>
        public static int[] ProductExceptSelf(int[] nums)
        {
            if (nums == null || nums.Length == 0)
            {
                return Array.Empty<int>();
            }

            int n = nums.Length;
            int[] answer = new int[n];

            // Pass 1: answer[i] holds the product of all elements strictly to the left of i
            int prefixProduct = 1;
            for (int i = 0; i < n; i++)
            {
                answer[i] = prefixProduct;
                prefixProduct *= nums[i];
            }

            // Pass 2: multiply each position by the product of all elements strictly to the right of i
            int suffixProduct = 1;
            for (int i = n - 1; i >= 0; i--)
            {
                answer[i] *= suffixProduct;
                suffixProduct *= nums[i];
            }

            return answer;
        }
    }
}
