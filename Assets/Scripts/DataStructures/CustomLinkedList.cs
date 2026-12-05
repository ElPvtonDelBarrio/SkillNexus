
using System;
using System.Collections.Generic;

namespace SkillNexus.DataStructures
{
    public class CustomLinkedList<T>
    {
        // Attributes
        private Node<T> head;
        private int count;

        // Constructor
        public CustomLinkedList()
        {
            head = null;
            count = 0;
        }

        // Returns the number of elements
        public int Count
        {
            get { return count; }
        }

        // Checks whether the list is empty
        public bool IsEmpty()
        {
            return count == 0;
        }

        // Adds an element at the end of the list
        public void Add(T item)
        {
            Node<T> newNode = new Node<T>(item);

            if (head == null)
            {
                head = newNode;
                count++;
                return;
            }

            Node<T> current = head;

            while (current.Next != null)
            {
                current = current.Next;
            }

            current.Next = newNode;
            count++;
        }

        // Searches for an element safely
        public bool Find(T item)
        {
            Node<T> current = head;

            while (current != null)
            {
                if (EqualityComparer<T>.Default.Equals(
                    current.Data, item))
                {
                    return true;
                }

                current = current.Next;
            }

            return false;
        }

        // Removes the first occurrence of an element
        public bool Remove(T item)
        {
            if (head == null)
            {
                return false;
            }

            if (EqualityComparer<T>.Default.Equals(
                head.Data, item))
            {
                head = head.Next;
                count--;
                return true;
            }

            Node<T> current = head;

            while (current.Next != null)
            {
                if (EqualityComparer<T>.Default.Equals(
                    current.Next.Data, item))
                {
                    current.Next = current.Next.Next;
                    count--;
                    return true;
                }

                current = current.Next;
            }

            return false;
        }

        // Traverses all elements safely
        public void Traverse(Action<T> action)
        {
            if (action == null)
            {
                throw new ArgumentNullException(nameof(action));
            }

            Node<T> current = head;

            while (current != null)
            {
                action(current.Data);
                current = current.Next;
            }
        }
    }
}
