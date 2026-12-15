using System;

namespace Assignment6_2_1
{
    /// <summary>
    /// Array-backed Last-In, First-Out (LIFO) Stack implementation.
    /// Uses a fixed-size int[] array and a _top index pointer initialized to -1 (empty).
    /// </summary>
    public class ArrayStack
    {
        private readonly int[] _items;
        private int _top;

        public int Capacity => _items.Length;
        public int Count => _top + 1;
        public bool IsEmpty => _top == -1;
        public bool IsFull => _top == _items.Length - 1;

        public ArrayStack(int capacity = 5)
        {
            if (capacity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), "Stack capacity must be positive.");
            }
            _items = new int[capacity];
            _top = -1; // -1 indicates no elements are currently in the stack
        }

        /// <summary>
        /// Pushes an element onto the top of the stack in O(1) time.
        /// Throws InvalidOperationException if the backing array is already full (Stack Overflow).
        /// </summary>
        public void Push(int value)
        {
            if (IsFull)
            {
                throw new InvalidOperationException($"Stack Overflow: cannot push {value}, stack is full (capacity {Capacity}).");
            }

            _top++;
            _items[_top] = value;
        }

        /// <summary>
        /// Removes and returns the top element of the stack in O(1) time.
        /// Throws InvalidOperationException if the stack is empty (Stack Underflow).
        /// </summary>
        public int Pop()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Stack Underflow: cannot pop from an empty stack.");
            }

            int poppedValue = _items[_top];
            _top--;
            return poppedValue;
        }

        /// <summary>
        /// Returns the top element without removing it in O(1) time.
        /// </summary>
        public int Peek()
        {
            if (IsEmpty)
            {
                throw new InvalidOperationException("Stack is empty: nothing to peek.");
            }
            return _items[_top];
        }

        public void Display()
        {
            if (IsEmpty)
            {
                Console.WriteLine("  [Stack is empty] (top = -1)");
                return;
            }

            Console.WriteLine($"  Stack (Top -> Bottom, count = {Count}/{Capacity}):");
            for (int i = _top; i >= 0; i--)
            {
                string pointer = i == _top ? "  <-- top" : "";
                Console.WriteLine($"    [{i}] { _items[i] }{pointer}");
            }
        }
    }
}
