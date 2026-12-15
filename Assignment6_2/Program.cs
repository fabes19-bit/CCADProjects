using System;

namespace Assignment6_2
{
    public class ArrayStack
    {
        private readonly int[] _items;
        private int _top = -1;

        public ArrayStack(int capacity = 5) => _items = new int[capacity];
        public bool IsEmpty => _top == -1;
        public bool IsFull => _top == _items.Length - 1;

        public void Push(int value)
        {
            if (IsFull) throw new InvalidOperationException("Stack Overflow: stack is full.");
            _items[++_top] = value;
        }

        public int Pop()
        {
            if (IsEmpty) throw new InvalidOperationException("Stack Underflow: stack is empty.");
            return _items[_top--];
        }

        public void Display()
        {
            if (IsEmpty) { Console.WriteLine("  [Empty]"); return; }
            for (int i = _top; i >= 0; i--)
                Console.WriteLine($"  [{i}] {_items[i]}{(i == _top ? " <-- top" : "")}");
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
                Console.WriteLine("     Data Structures & Algorithms - Assignments 6.2       ");
                Console.WriteLine("==========================================================");
                Console.WriteLine("1. Question 1: Stack Implementation Using Array (Push/Pop)");
                Console.WriteLine("2. Question 2: Product of Array Except Self (O(n), No Division)");
                Console.WriteLine("3. Run Both Questions");
                Console.WriteLine("4. Exit");
                Console.Write("Select an option (1-4): ");

                string? raw = Console.ReadLine();
                if (raw == null) break;

                switch (raw.Trim())
                {
                    case "1": RunQuestion1(); break;
                    case "2": RunQuestion2(); break;
                    case "3":
                        RunQuestion1();
                        Console.WriteLine();
                        RunQuestion2();
                        break;
                    case "4": running = false; break;
                    default: Console.WriteLine("Invalid option. Enter 1-4."); break;
                }
            }
        }

        static void RunQuestion1()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 1: Array Stack (Push & Pop)");
            Console.WriteLine("----------------------------------------------------------");
            var stack = new ArrayStack(5);
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            Console.WriteLine("After Push(10), Push(20), Push(30):");
            stack.Display();
            Console.WriteLine($"Pop() -> {stack.Pop()}");
            Console.WriteLine("After Pop():");
            stack.Display();
        }

        static void RunQuestion2()
        {
            Console.WriteLine("\n----------------------------------------------------------");
            Console.WriteLine("  Question 2: Product of Array Except Self");
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine($"[1,2,3,4]     -> [{string.Join(",", ProductExceptSelf(new[] { 1, 2, 3, 4 }))}]");
            Console.WriteLine($"[-1,1,0,-3,3] -> [{string.Join(",", ProductExceptSelf(new[] { -1, 1, 0, -3, 3 }))}]");
        }

        public static int[] ProductExceptSelf(int[] nums)
        {
            int n = nums.Length;
            int[] answer = new int[n];
            int prefix = 1;
            for (int i = 0; i < n; i++)
            {
                answer[i] = prefix;
                prefix *= nums[i];
            }
            int suffix = 1;
            for (int i = n - 1; i >= 0; i--)
            {
                answer[i] *= suffix;
                suffix *= nums[i];
            }
            return answer;
        }
    }
}
