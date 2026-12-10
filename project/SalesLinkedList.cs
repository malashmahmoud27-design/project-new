using System;
using System.Text;

namespace project
{
    public class SalesLinkedList
    {
        private class Node
        {
            public Mobile Data;
            public DateTime SaleDate;
            public Node Next;

            public Node(Mobile mobile, DateTime date)
            {
                Data = mobile;
                SaleDate = date;
                Next = null;
            }
        }

        private Node head;

        public void Add(Mobile mobile)
        {
            Add(mobile, DateTime.Now);
        }

        public void Add(Mobile mobile, DateTime saleDate)
        {
            Node newNode = new Node(mobile, saleDate);

            if (head == null)
            {
                head = newNode;
                return;
            }

            Node current = head;

            while (current.Next != null)
                current = current.Next;

            current.Next = newNode;
        }

        public Mobile Search(string id)
        {
            Node current = head;

            while (current != null)
            {
                if (current.Data.ID == id)
                    return current.Data;

                current = current.Next;
            }

            return null;
        }

        public string DisplayAll()
        {
            StringBuilder result = new StringBuilder();

            Node current = head;

            while (current != null)
            {
                result.AppendLine(
                    "ID: " + current.Data.ID +
                    " | Name: " + current.Data.Name +
                    " | Date: " + current.SaleDate.ToString()
                );

                current = current.Next;
            }

            return result.ToString();
        }

        public bool Delete(string id)
        {
            if (head == null)
                return false;

            if (head.Data.ID == id)
            {
                head = head.Next;
                return true;
            }

            Node current = head;

            while (current.Next != null)
            {
                if (current.Next.Data.ID == id)
                {
                    current.Next = current.Next.Next;
                    return true;
                }

                current = current.Next;
            }

            return false;
        }
    }
}