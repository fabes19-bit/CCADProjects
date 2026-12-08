using System;
using System.Collections.Generic;

namespace Assignment5_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==========================================================");
                Console.WriteLine("     Data Structures & Algorithms - Assignment 5.1        ");
                Console.WriteLine("==========================================================");
                Console.WriteLine("1. Question 1: Integer Palindrome Check");
                Console.WriteLine("2. Question 2: Sum of Individual Digits");
                Console.WriteLine("3. Question 3: Contains Duplicate (HashSet)");
                Console.WriteLine("4. Run All 3 Questions Sequentially");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option (1-5): ");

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
                        RunQuestion3();
                        break;
                    case "4":
                        RunQuestion1();
                        Console.WriteLine();
                        RunQuestion2();
                        Console.WriteLine();
                        RunQuestion3();
                        break;
                    case "5":
                        running = false;
                        Console.WriteLine("Exiting program. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please enter 1-5.");
                        break;
                }
            }
        }

        static void RunQuestion1()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 1: Integer Palindrome");
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine($"IsPalindrome(121)  -> {IsPalindrome(121).ToString().ToLower()}");
            Console.WriteLine($"IsPalindrome(-121) -> {IsPalindrome(-121).ToString().ToLower()}");

            Console.Write("Enter an integer to test: ");
            string? line = Console.ReadLine();
            if (int.TryParse(line?.Trim(), out int x))
            {
                Console.WriteLine($"IsPalindrome({x}) -> {IsPalindrome(x).ToString().ToLower()}");
            }
        }

        public static bool IsPalindrome(int x)
        {
            if (x < 0 || (x % 10 == 0 && x != 0)) return false;

            int reversedHalf = 0;
            while (x > reversedHalf)
            {
                reversedHalf = (reversedHalf * 10) + (x % 10);
                x /= 10;
            }
            return x == reversedHalf || x == reversedHalf / 10;
        }

        static void RunQuestion2()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 2: Sum of Individual Digits");
            Console.WriteLine("----------------------------------------------------------");
            int number = ReadInt("Enter a number: ");
            Console.WriteLine($"The sum of the digits of the number {number} is : {SumOfDigits(number)}");
        }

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

        static void RunQuestion3()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 3: Contains Duplicate");
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine($"[1,2,3,1]             -> {ContainsDuplicate(new[] { 1, 2, 3, 1 }).ToString().ToLower()}");
            Console.WriteLine($"[1,2,3,4]             -> {ContainsDuplicate(new[] { 1, 2, 3, 4 }).ToString().ToLower()}");
            Console.WriteLine($"[1,1,1,3,3,4,3,2,4,2] -> {ContainsDuplicate(new[] { 1, 1, 1, 3, 3, 4, 3, 2, 4, 2 }).ToString().ToLower()}");

            Console.Write("Enter custom integers (comma/space separated, or Enter to skip): ");
            string? line = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(line))
            {
                string[] parts = line.Split(new[] { ' ', ',', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                var list = new List<int>();
                foreach (string part in parts)
                {
                    if (int.TryParse(part, out int val)) list.Add(val);
                }
                int[] arr = list.ToArray();
                Console.WriteLine($"[{string.Join(",", arr)}] -> {ContainsDuplicate(arr).ToString().ToLower()}");
            }
        }

        public static bool ContainsDuplicate(int[] nums)
        {
            if (nums == null || nums.Length < 2) return false;
            var seen = new HashSet<int>();
            foreach (int num in nums)
            {
                if (!seen.Add(num)) return true;
            }
            return false;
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
