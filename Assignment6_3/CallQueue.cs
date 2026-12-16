using System;
using System.Collections;
using System.Collections.Generic;

namespace Assignment6_3
{
    /// <summary>
    /// Linked-list node holding a Caller payload and a pointer to the next node.
    /// </summary>
    public class CallerNode
    {
        public Caller Data { get; }
        public CallerNode? Next { get; set; }

        public CallerNode(Caller data)
        {
            Data = data;
        }
    }

    /// <summary>
    /// First-In, First-Out (FIFO) Call Queue implemented with a custom singly linked list.
    /// Enqueue at Tail in O(1), Dequeue from Head in O(1), and iterate via IEnumerable<Caller>.
    /// </summary>
    public class CallQueue : IEnumerable<Caller>
    {
        private CallerNode? _head; // Front of the queue (next caller to be served)
        private CallerNode? _tail; // Rear of the queue (most recently joined caller)

        public int Count { get; private set; }
        public bool IsEmpty => _head == null;

        /// <summary>
        /// Adds a caller to the back (tail) of the linked-list queue in O(1) time.
        /// </summary>
        public void Enqueue(Caller caller)
        {
            if (caller == null) throw new ArgumentNullException(nameof(caller));

            var newNode = new CallerNode(caller);
            if (_tail == null)
            {
                // Empty queue: new node is both Head and Tail
                _head = newNode;
                _tail = newNode;
            }
            else
            {
                _tail.Next = newNode;
                _tail = newNode;
            }

            Count++;
        }

        /// <summary>
        /// Removes and returns the caller at the front (head) of the queue in O(1) time.
        /// </summary>
        public Caller Dequeue()
        {
            if (_head == null)
            {
                throw new InvalidOperationException("Call queue is empty: no callers to dequeue.");
            }

            Caller served = _head.Data;
            _head = _head.Next;

            if (_head == null)
            {
                // Queue became empty; reset Tail as well
                _tail = null;
            }

            Count--;
            return served;
        }

        /// <summary>
        /// Views the next caller in line without removing them in O(1) time.
        /// </summary>
        public Caller Peek()
        {
            if (_head == null)
            {
                throw new InvalidOperationException("Call queue is empty.");
            }
            return _head.Data;
        }

        /// <summary>
        /// Allows iterating through the queue from Head (Front) to Tail (Back) using foreach.
        /// </summary>
        public IEnumerator<Caller> GetEnumerator()
        {
            CallerNode? current = _head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
