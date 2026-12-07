using System;
using System.Collections.Generic;

namespace Assignment4_3_2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("   Assignment 4.3 - Question 2: Array Element Frequency   ");
            Console.WriteLine("==========================================================\n");

            int count = ReadPositiveInt("Input the number of elements to be stored in the array :");
            int[] arr = new int[count];

            Console.WriteLine($"Input {count} elements in the array :");
            for (int i = 0; i < count; i++)
            {
                arr[i] = ReadInt($"element - {i} : ");
            }

            Dictionary<int, int> frequencies = CountFrequencies(arr);

            Console.WriteLine("\nFrequency of all elements of array :");
            foreach (KeyValuePair<int, int> entry in frequencies)
            {
                Console.WriteLine($"{entry.Key} occurs {entry.Value} times");
            }
        }

        public static Dictionary<int, int> CountFrequencies(int[] arr)
        {
            var freq = new Dictionary<int, int>();
            if (arr == null) return freq;

            foreach (int item in arr)
            {
                if (freq.TryGetValue(item, out int currentCount))
                {
                    freq[item] = currentCount + 1;
                }
                else
                {
                    freq[item] = 1;
                }
            }

            return freq;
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
