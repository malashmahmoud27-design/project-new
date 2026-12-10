using System;

namespace project
{
    public class MobileStack
    {
        private class Node
        {
            public Mobile Data;
            public Node Next;

            public Node(Mobile data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node top;

        public bool IsEmpty()
        {
            return top == null;
        }

        public void Push(Mobile mobile)
        {
            Node newNode = new Node(mobile);
            newNode.Next = top;
            top = newNode;
        }

        public Mobile Pop()
        {
            if (IsEmpty())
                return null;

            Mobile mobile = top.Data;
            top = top.Next;

            return mobile;
        }

        public Mobile Peek()
        {
            if (IsEmpty())
                return null;

            return top.Data;
        }
    }
}