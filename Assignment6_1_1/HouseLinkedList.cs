using System;

namespace Assignment6_1_1
{
    /// <summary>
    /// Custom singly linked list managing a chain of HouseNode objects.
    /// </summary>
    public class HouseLinkedList
    {
        public HouseNode? Head { get; private set; }
        public int Count { get; private set; }

        public void AddLast(int houseNumber, string briefAddress, string houseType)
        {
            var newNode = new HouseNode(houseNumber, briefAddress, houseType);
            if (Head == null)
            {
                Head = newNode;
            }
            else
            {
                HouseNode current = Head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
            Count++;
        }

        public HouseNode? SearchByNumber(int houseNumber)
        {
            HouseNode? current = Head;
            while (current != null)
            {
                if (current.HouseNumber == houseNumber)
                {
                    return current;
                }
                current = current.Next;
            }
            return null;
        }

        public void DisplayAll()
        {
            if (Head == null)
            {
                Console.WriteLine("The linked list is currently empty.");
                return;
            }

            HouseNode? current = Head;
            int position = 1;
            while (current != null)
            {
                string link = current.Next != null ? $" -> House #{current.Next.HouseNumber}" : " -> null";
                Console.WriteLine($"  Node {position}: [{current}]{link}");
                current = current.Next;
                position++;
            }
        }
    }
}
