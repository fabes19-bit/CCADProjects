using System;
using System.Collections.Generic;

namespace Assignment4_3_3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("    Assignment 4.3 - Question 3: Unique Array Elements    ");
            Console.WriteLine("==========================================================\n");

            int count = ReadPositiveInt("Input the number of elements to be stored in the array :");
            int[] arr = new int[count];

            Console.WriteLine($"Input {count} elements in the array :");
            for (int i = 0; i < count; i++)
            {
                arr[i] = ReadInt($"element - {i} : ");
            }

            List<int> uniqueElements = FindUniqueElements(arr);

            Console.WriteLine("\nThe unique elements found in the array are :");
            if (uniqueElements.Count == 0)
            {
                Console.WriteLine("(None — all elements appear more than once)");
            }
            else
            {
                foreach (int item in uniqueElements)
                {
                    Console.WriteLine(item);
                }
            }
        }

        public static List<int> FindUniqueElements(int[] arr)
        {
            var result = new List<int>();
            if (arr == null || arr.Length == 0) return result;

            var counts = new Dictionary<int, int>();
            foreach (int item in arr)
            {
                counts[item] = counts.TryGetValue(item, out int current) ? current + 1 : 1;
            }

            foreach (int item in arr)
            {
                if (counts[item] == 1)
                {
                    result.Add(item);
                }
            }

            return result;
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
