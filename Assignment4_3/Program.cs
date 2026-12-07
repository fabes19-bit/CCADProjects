using System;
using System.Collections.Generic;

namespace Assignment4_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==========================================================");
                Console.WriteLine("          20483 Programming in C# - Assignments 4.3       ");
                Console.WriteLine("==========================================================");
                Console.WriteLine("1. Question 1: Electricity Bill Calculator");
                Console.WriteLine("2. Question 2: Frequency of Each Array Element");
                Console.WriteLine("3. Question 3: Print Unique Elements in Array");
                Console.WriteLine("4. Run All 3 Questions Sequentially");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option (1-5): ");

                string? rawChoice = Console.ReadLine();
                if (rawChoice == null) break;
                string choice = rawChoice.Trim();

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
            Console.WriteLine("  Question 1: Electricity Bill Calculator");
            Console.WriteLine("----------------------------------------------------------");

            int customerId = ReadPositiveInt("Customer IDNO: ");
            Console.Write("Customer Name: ");
            string name = Console.ReadLine()?.Trim() ?? "Customer";
            if (string.IsNullOrWhiteSpace(name)) name = "Customer";
            int units = ReadNonNegativeInt("Units Consumed: ");

            decimal rate = units < 200 ? 1.20m :
                           units < 400 ? 1.50m :
                           units < 600 ? 1.80m : 2.00m;

            decimal amountCharges = units * rate;
            decimal surcharge = amountCharges > 400m ? amountCharges * 0.15m : 0m;
            decimal netAmount = amountCharges + surcharge;

            Console.WriteLine($"\nCustomer IDNO :{customerId}");
            Console.WriteLine($"Customer Name :{name}");
            Console.WriteLine($"unit Consumed :{units}");
            Console.WriteLine($"Amount Charges @$ {rate:F2} per unit : {amountCharges:F2}");
            Console.WriteLine($"Surcharge Amount : {surcharge:F2}");
            Console.WriteLine($"Net Amount Paid By the Customer : {netAmount:F2}");
        }

        static void RunQuestion2()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 2: Array Element Frequency");
            Console.WriteLine("----------------------------------------------------------");

            int n = ReadPositiveInt("Input the number of elements to be stored in the array :");
            int[] arr = new int[n];
            Console.WriteLine($"Input {n} elements in the array :");
            for (int i = 0; i < n; i++)
            {
                arr[i] = ReadInt($"element - {i} : ");
            }

            var freq = new Dictionary<int, int>();
            foreach (int item in arr)
            {
                freq[item] = freq.TryGetValue(item, out int count) ? count + 1 : 1;
            }

            Console.WriteLine("\nFrequency of all elements of array :");
            foreach (var kvp in freq)
            {
                Console.WriteLine($"{kvp.Key} occurs {kvp.Value} times");
            }
        }

        static void RunQuestion3()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 3: Unique Array Elements");
            Console.WriteLine("----------------------------------------------------------");

            int n = ReadPositiveInt("Input the number of elements to be stored in the array :");
            int[] arr = new int[n];
            Console.WriteLine($"Input {n} elements in the array :");
            for (int i = 0; i < n; i++)
            {
                arr[i] = ReadInt($"element - {i} : ");
            }

            var counts = new Dictionary<int, int>();
            foreach (int item in arr)
            {
                counts[item] = counts.TryGetValue(item, out int count) ? count + 1 : 1;
            }

            Console.WriteLine("\nThe unique elements found in the array are :");
            bool anyUnique = false;
            foreach (int item in arr)
            {
                if (counts[item] == 1)
                {
                    Console.WriteLine(item);
                    anyUnique = true;
                }
            }
            if (!anyUnique)
            {
                Console.WriteLine("(None — all elements appear more than once)");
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
                Console.WriteLine("Please enter a valid positive integer.");
            }
        }

        private static int ReadNonNegativeInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? line = Console.ReadLine();
                if (line == null) Environment.Exit(0);
                if (int.TryParse(line.Trim(), out int val) && val >= 0) return val;
                Console.WriteLine("Please enter a valid non-negative integer.");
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
