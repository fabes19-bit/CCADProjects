using System;

namespace Assignment6_3
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("   Assignment 6.3: Customer Call Queue (Linked List)      ");
            Console.WriteLine("==========================================================\n");

            var callQueue = new CallQueue();
            int nextTicketId = 1001;

            // 1. Demonstrate Enqueueing
            Console.WriteLine("--- 1. Enqueueing Callers into Linked-List Queue ---");
            EnqueueCaller(callQueue, new Caller(nextTicketId++, "Alice Morgan", "(512) 555-0101", "Billing inquiry"));
            EnqueueCaller(callQueue, new Caller(nextTicketId++, "Marcus Vance", "(512) 555-0144", "Password reset"));
            EnqueueCaller(callQueue, new Caller(nextTicketId++, "Elena Reyes", "(512) 555-0188", "Cloud portal access"));

            // 2. Demonstrate Iterating over Elements
            Console.WriteLine("\n--- 2. Iterating Over Queue (Front -> Back) ---");
            DisplayQueue(callQueue);

            // 3. Demonstrate Dequeuing (FIFO)
            Console.WriteLine("\n--- 3. Dequeuing Next Caller (FIFO) ---");
            Caller served = callQueue.Dequeue();
            Console.WriteLine($"Now serving: {served}");
            Console.WriteLine("\nRemaining Call Queue:");
            DisplayQueue(callQueue);

            // 4. Interactive Menu
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n--- Call Queue Operations ---");
                Console.WriteLine("1. Enqueue New Caller");
                Console.WriteLine("2. Iterate & Display Call Queue");
                Console.WriteLine("3. Dequeue (Serve Next Caller)");
                Console.WriteLine("4. Peek Next Caller");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option (1-5): ");

                string? raw = Console.ReadLine();
                if (raw == null) break;

                switch (raw.Trim())
                {
                    case "1":
                        Console.Write("Customer Name: ");
                        string? name = Console.ReadLine()?.Trim();
                        if (name == null) { running = false; break; }
                        if (string.IsNullOrWhiteSpace(name)) name = "Walk-in Caller";

                        Console.Write("Phone Number: ");
                        string phone = Console.ReadLine()?.Trim() ?? "";
                        if (string.IsNullOrWhiteSpace(phone)) phone = "N/A";

                        Console.Write("Issue Summary: ");
                        string issue = Console.ReadLine()?.Trim() ?? "";
                        if (string.IsNullOrWhiteSpace(issue)) issue = "General support";

                        EnqueueCaller(callQueue, new Caller(nextTicketId++, name, phone, issue));
                        break;

                    case "2":
                        DisplayQueue(callQueue);
                        break;

                    case "3":
                        try
                        {
                            Caller next = callQueue.Dequeue();
                            Console.WriteLine($"Served & Dequeued: {next}");
                            DisplayQueue(callQueue);
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case "4":
                        try
                        {
                            Console.WriteLine($"Next in line (Front): {callQueue.Peek()}");
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                        break;

                    case "5":
                        running = false;
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please enter 1-5.");
                        break;
                }
            }
        }

        private static void EnqueueCaller(CallQueue queue, Caller caller)
        {
            queue.Enqueue(caller);
            Console.WriteLine($"  + Enqueued: {caller}");
        }

        private static void DisplayQueue(CallQueue queue)
        {
            if (queue.IsEmpty)
            {
                Console.WriteLine("  [Call queue is currently empty]");
                return;
            }

            Console.WriteLine($"  Queue Count: {queue.Count}");
            int position = 1;
            foreach (Caller caller in queue)
            {
                string marker = position == 1 ? " (Next / Head)" : position == queue.Count ? " (Tail)" : "";
                Console.WriteLine($"    {position}. {caller}{marker}");
                position++;
            }
        }
    }
}
