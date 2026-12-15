using System;

namespace Assignment6_2_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("   Assignment 6.2 - Q1: Stack Using Array (Push & Pop)    ");
            Console.WriteLine("==========================================================\n");

            // Quick LIFO Demonstration
            Console.WriteLine("--- Quick Push / Pop Demo (Capacity = 5) ---");
            var stack = new ArrayStack(5);
            stack.Push(10);
            stack.Push(20);
            stack.Push(30);
            Console.WriteLine("Pushed 10, 20, 30 onto the stack:");
            stack.Display();

            int popped = stack.Pop();
            Console.WriteLine($"\nPopped top item: {popped} (Last-In, First-Out)");
            stack.Display();

            // Interactive Menu
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n--- Array Stack Operations ---");
                Console.WriteLine("1. Push");
                Console.WriteLine("2. Pop");
                Console.WriteLine("3. Peek");
                Console.WriteLine("4. Display Stack");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option (1-5): ");

                string? raw = Console.ReadLine();
                if (raw == null) break;

                switch (raw.Trim())
                {
                    case "1":
                        Console.Write("Enter integer to push: ");
                        string? pushLine = Console.ReadLine();
                        if (pushLine == null) { running = false; break; }
                        if (int.TryParse(pushLine.Trim(), out int val))
                        {
                            try
                            {
                                stack.Push(val);
                                Console.WriteLine($"Pushed {val} onto stack.");
                                stack.Display();
                            }
                            catch (InvalidOperationException ex)
                            {
                                Console.WriteLine(ex.Message);
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid integer.");
                        }
                        break;

                    case "2":
                        try
                        {
                            int removed = stack.Pop();
                            Console.WriteLine($"Popped {removed} from stack.");
                            stack.Display();
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case "3":
                        try
                        {
                            Console.WriteLine($"Top element (Peek): {stack.Peek()}");
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case "4":
                        stack.Display();
                        break;

                    case "5":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Enter 1-5.");
                        break;
                }
            }
        }
    }
}
