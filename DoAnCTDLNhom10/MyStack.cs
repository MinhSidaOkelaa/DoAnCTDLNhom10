namespace DoAnCTDLNhom10
{
    public class MyStack
    {
        private Node top;
        public int Count { get; private set; }

        public MyStack()
        {
            top = null;
            Count = 0;
        }

        public void Push(ClipboardItem item)
        {
            Node newNode = new Node(item);
            newNode.Next = top;
            top = newNode;
            Count++;
        }

        public ClipboardItem Pop()
        {
            if (top == null) return null;
            ClipboardItem item = top.Data;
            top = top.Next;
            Count--;
            return item;
        }

        public ClipboardItem Peek()
        {
            if (top == null) return null;
            return top.Data;
        }

        public bool IsEmpty()
        {
            return top == null;
        }

        public ClipboardItem[] ToArray()
        {
            ClipboardItem[] array = new ClipboardItem[Count];
            Node current = top;
            int i = 0;
            while (current != null)
            {
                array[i] = current.Data;
                current = current.Next;
                i++;
            }
            return array;
        }

        public void Clear()
        {
            top = null;
            Count = 0;
        }
    }
}