using System;
using System.Collections.Generic;

namespace Assignment6_1
{
    public class HouseNode
    {
        public int HouseNumber { get; set; }
        public string BriefAddress { get; set; }
        public string HouseType { get; set; }
        public HouseNode? Next { get; set; }

        public HouseNode(int houseNumber, string briefAddress, string houseType)
        {
            HouseNumber = houseNumber;
            BriefAddress = briefAddress;
            HouseType = houseType;
        }
    }

    public class HouseLinkedList
    {
        public HouseNode? Head { get; private set; }

        public void AddLast(int houseNumber, string briefAddress, string houseType)
        {
            var node = new HouseNode(houseNumber, briefAddress, houseType);
            if (Head == null)
            {
                Head = node;
                return;
            }

            HouseNode current = Head;
            while (current.Next != null) current = current.Next;
            current.Next = node;
        }

        public HouseNode? Search(int houseNumber)
        {
            HouseNode? current = Head;
            while (current != null)
            {
                if (current.HouseNumber == houseNumber) return current;
                current = current.Next;
            }
            return null;
        }

        public void DisplayAll()
        {
            HouseNode? current = Head;
            while (current != null)
            {
                Console.WriteLine($"  #{current.HouseNumber} | {current.BriefAddress} | {current.HouseType} -> {(current.Next != null ? $"#{current.Next.HouseNumber}" : "null")}");
                current = current.Next;
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n==========================================================");
                Console.WriteLine("     Data Structures & Algorithms - Assignments 6.1       ");
                Console.WriteLine("==========================================================");
                Console.WriteLine("1. Question 1: Custom Singly Linked List of Houses + Search");
                Console.WriteLine("2. Question 2: Explore C# LinkedList<T> Class");
                Console.WriteLine("3. Question 3: Move Zeroes In-Place");
                Console.WriteLine("4. Run All 3 Questions Sequentially");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option (1-5): ");

                string? raw = Console.ReadLine();
                if (raw == null) break;

                switch (raw.Trim())
                {
                    case "1": RunQuestion1(); break;
                    case "2": RunQuestion2(); break;
                    case "3": RunQuestion3(); break;
                    case "4":
                        RunQuestion1();
                        Console.WriteLine();
                        RunQuestion2();
                        Console.WriteLine();
                        RunQuestion3();
                        break;
                    case "5": running = false; break;
                    default: Console.WriteLine("Invalid option. Enter 1-5."); break;
                }
            }
        }

        static void RunQuestion1()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 1: Custom House Singly Linked List");
            Console.WriteLine("----------------------------------------------------------");
            var houses = new HouseLinkedList();
            houses.AddLast(101, "101 Maple Street", "Ranch");
            houses.AddLast(204, "204 Oak Avenue", "Colonial");
            houses.AddLast(315, "315 Pine Road", "Victorian");
            houses.DisplayAll();

            Console.Write("Enter house number to search (e.g., 204): ");
            if (int.TryParse(Console.ReadLine()?.Trim(), out int target))
            {
                HouseNode? found = houses.Search(target);
                Console.WriteLine(found != null
                    ? $"Found: #{found.HouseNumber} - {found.BriefAddress} ({found.HouseType})"
                    : $"House #{target} not found.");
            }
        }

        static void RunQuestion2()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 2: System.Collections.Generic.LinkedList<T>");
            Console.WriteLine("----------------------------------------------------------");
            var list = new LinkedList<string>();
            list.AddLast("Node B");
            list.AddFirst("Node A");
            list.AddLast("Node D");
            var nodeB = list.Find("Node B");
            if (nodeB != null) list.AddAfter(nodeB, "Node C");
            Console.WriteLine($"Doubly LinkedList<string>: {string.Join(" <-> ", list)}");
            list.Remove("Node B");
            Console.WriteLine($"After removing Node B:     {string.Join(" <-> ", list)}");
        }

        static void RunQuestion3()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 3: Move Zeroes In-Place");
            Console.WriteLine("----------------------------------------------------------");
            int[] nums = { 0, 1, 0, 3, 12 };
            Console.Write($"Input:  [{string.Join(",", nums)}] -> ");
            MoveZeroes(nums);
            Console.WriteLine($"Output: [{string.Join(",", nums)}]");
        }

        public static void MoveZeroes(int[] nums)
        {
            int insertPos = 0;
            for (int i = 0; i < nums.Length; i++)
            {
                if (nums[i] != 0)
                {
                    if (i != insertPos) (nums[insertPos], nums[i]) = (nums[i], nums[insertPos]);
                    insertPos++;
                }
            }
        }
    }
}
