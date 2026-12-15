using System;
using System.Collections.Generic;

namespace Assignment6_1_2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine(" Assignment 6.1 - Q2: Exploring C# LinkedList<T> Class    ");
            Console.WriteLine("==========================================================\n");

            // System.Collections.Generic.LinkedList<T> is a doubly linked list
            var playlist = new LinkedList<string>();

            Console.WriteLine("1. Adding nodes with AddLast & AddFirst:");
            playlist.AddLast("Track 2: Warmup");
            playlist.AddLast("Track 3: Focus Flow");
            playlist.AddFirst("Track 1: Intro");
            playlist.AddLast("Track 5: Outro");
            PrintLinkedList(playlist);

            Console.WriteLine("\n2. Finding a node with Find(...) & inserting with AddAfter / AddBefore:");
            LinkedListNode<string>? track3Node = playlist.Find("Track 3: Focus Flow");
            if (track3Node != null)
            {
                playlist.AddAfter(track3Node, "Track 4: Deep Work");
                Console.WriteLine($"Inserted after '{track3Node.Value}'.");
                Console.WriteLine($"  track3Node.Previous -> {track3Node.Previous?.Value ?? "null"}");
                Console.WriteLine($"  track3Node.Next     -> {track3Node.Next?.Value ?? "null"}");
            }
            PrintLinkedList(playlist);

            Console.WriteLine("\n3. Accessing First & Last properties directly in O(1):");
            Console.WriteLine($"  Head (First): {playlist.First?.Value}");
            Console.WriteLine($"  Tail (Last):  {playlist.Last?.Value}");
            Console.WriteLine($"  Total Count:  {playlist.Count}");

            Console.WriteLine("\n4. Removing a node with Remove(...) & RemoveFirst():");
            playlist.Remove("Track 2: Warmup");
            playlist.RemoveFirst();
            PrintLinkedList(playlist);
        }

        private static void PrintLinkedList(LinkedList<string> list)
        {
            Console.Write("  List: ");
            Console.WriteLine(string.Join(" <-> ", list));
        }
    }
}
