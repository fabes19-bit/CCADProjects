using System;

namespace Assignment5_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==========================================================");
                Console.WriteLine("     Data Structures & Algorithms - Assignment 5.2        ");
                Console.WriteLine("==========================================================");
                Console.WriteLine("1. Question 1: Length of Last Word");
                Console.WriteLine("2. Question 2: Print First n Natural Numbers (Recursion)");
                Console.WriteLine("3. Question 3: Print Numbers n to 1 (Recursion)");
                Console.WriteLine("4. Question 4: Palindrome Check (Recursion)");
                Console.WriteLine("5. Run All 4 Questions Sequentially");
                Console.WriteLine("6. Exit");
                Console.Write("Select an option (1-6): ");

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
                        RunQuestion4();
                        break;
                    case "5":
                        RunQuestion1();
                        Console.WriteLine();
                        RunQuestion2();
                        Console.WriteLine();
                        RunQuestion3();
                        Console.WriteLine();
                        RunQuestion4();
                        break;
                    case "6":
                        running = false;
                        Console.WriteLine("Exiting program. Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please enter 1-6.");
                        break;
                }
            }
        }

        static void RunQuestion1()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 1: Length of Last Word");
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine($"\"Hello World\"          -> {LengthOfLastWord("Hello World")}");
            Console.WriteLine($"\" fly me to the moon \" -> {LengthOfLastWord(" fly me to the moon ")}");

            Console.Write("Enter a custom string (or Enter to skip): ");
            string? input = Console.ReadLine();
            if (!string.IsNullOrEmpty(input))
            {
                Console.WriteLine($"Length of last word: {LengthOfLastWord(input)}");
            }
        }

        public static int LengthOfLastWord(string s)
        {
            if (string.IsNullOrEmpty(s)) return 0;

            int i = s.Length - 1;
            int length = 0;

            while (i >= 0 && s[i] == ' ') i--;
            while (i >= 0 && s[i] != ' ')
            {
                length++;
                i--;
            }
            return length;
        }

        static void RunQuestion2()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 2: Print First n Natural Numbers (Recursion)");
            Console.WriteLine("----------------------------------------------------------");
            int n = ReadPositiveInt("How many numbers to print : ");
            PrintNaturalNumbers(n);
            Console.WriteLine();
        }

        public static void PrintNaturalNumbers(int n)
        {
            if (n <= 0) return;
            PrintNaturalNumbers(n - 1);
            Console.Write(n == 1 ? $"{n}" : $" {n}");
        }

        static void RunQuestion3()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 3: Print Numbers n to 1 (Recursion)");
            Console.WriteLine("----------------------------------------------------------");
            int n = ReadPositiveInt("How many numbers to print : ");
            PrintDescending(n);
            Console.WriteLine();
        }

        public static void PrintDescending(int n)
        {
            if (n <= 0) return;
            Console.Write(n == 1 ? $"{n}" : $"{n} ");
            PrintDescending(n - 1);
        }

        static void RunQuestion4()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 4: Recursive Palindrome Check");
            Console.WriteLine("----------------------------------------------------------");
            Console.Write("Input a string : ");
            string input = Console.ReadLine() ?? "";
            bool isPal = IsPalindromeRecursive(input, 0, input.Length - 1);
            Console.WriteLine(isPal ? "The string is Palindrome." : "The string is not Palindrome.");
        }

        public static bool IsPalindromeRecursive(string text, int left, int right)
        {
            if (string.IsNullOrEmpty(text) || left >= right) return true;
            if (char.ToUpperInvariant(text[left]) != char.ToUpperInvariant(text[right])) return false;
            return IsPalindromeRecursive(text, left + 1, right - 1);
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
