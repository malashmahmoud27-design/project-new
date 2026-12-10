namespace project
{
    public class MaintenanceQueue
    {
        private class Node
        {
            public string Request;
            public Node Next;

            public Node(string request)
            {
                Request = request;
                Next = null;
            }
        }

        private Node front;
        private Node rear;

        public bool IsEmpty()
        {
            return front == null;
        }

        public void Enqueue(string request)
        {
            Node newNode = new Node(request);

            if (IsEmpty())
            {
                front = rear = newNode;
            }
            else
            {
                rear.Next = newNode;
                rear = newNode;
            }
        }

        public string Dequeue()
        {
            if (IsEmpty())
                return null;

            string request = front.Request;
            front = front.Next;

            if (front == null)
                rear = null;

            return request;
        }

        public string Peek()
        {
            if (IsEmpty())
                return null;

            return front.Request;
        }
    }
}