using System;

namespace Assignment6_1_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("  Assignment 6.1 - Q1: House Singly Linked List & Search  ");
            Console.WriteLine("==========================================================\n");

            var street = new HouseLinkedList();
            street.AddLast(101, "101 Maple Street, Austin, TX", "Ranch");
            street.AddLast(204, "204 Oak Avenue, Austin, TX", "Colonial");
            street.AddLast(315, "315 Pine Road, Austin, TX", "Victorian");
            street.AddLast(420, "420 Cedar Lane, Austin, TX", "Craftsman");

            bool running = true;
            while (running)
            {
                Console.WriteLine("\n--- House Linked List Menu ---");
                Console.WriteLine("1. Display All Houses in Linked List");
                Console.WriteLine("2. Search House by House Number");
                Console.WriteLine("3. Add New House Node");
                Console.WriteLine("4. Exit");
                Console.Write("Select an option (1-4): ");

                string? raw = Console.ReadLine();
                if (raw == null) break;

                switch (raw.Trim())
                {
                    case "1":
                        Console.WriteLine($"\nAll Houses ({street.Count} nodes):");
                        street.DisplayAll();
                        break;

                    case "2":
                        int target = ReadInt("Enter house number to search: ");
                        HouseNode? found = street.SearchByNumber(target);
                        if (found != null)
                        {
                            Console.WriteLine("\nHouse Found!");
                            Console.WriteLine($"  Number:  {found.HouseNumber}");
                            Console.WriteLine($"  Address: {found.BriefAddress}");
                            Console.WriteLine($"  Type:    {found.HouseType}");
                            Console.WriteLine($"  Next ->  {(found.Next != null ? $"House #{found.Next.HouseNumber}" : "null (Tail)")}");
                        }
                        else
                        {
                            Console.WriteLine($"No house with number {target} was found in the linked list.");
                        }
                        break;

                    case "3":
                        int num = ReadInt("Enter new house number: ");
                        if (street.SearchByNumber(num) != null)
                        {
                            Console.WriteLine($"House #{num} already exists in the list.");
                            break;
                        }
                        Console.Write("Enter brief address: ");
                        string addr = Console.ReadLine()?.Trim() ?? "";
                        Console.Write("Enter house type (e.g., Ranch, Colonial): ");
                        string type = Console.ReadLine()?.Trim() ?? "";

                        street.AddLast(
                            num,
                            string.IsNullOrWhiteSpace(addr) ? $"{num} Unknown St" : addr,
                            string.IsNullOrWhiteSpace(type) ? "Single-Family" : type);

                        Console.WriteLine($"Added House #{num} to the end of the linked list.");
                        break;

                    case "4":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Enter 1-4.");
                        break;
                }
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
