namespace DoAnCTDLNhom10
{
    public class Node
    {
        public ClipboardItem Data;
        public Node Next;

        public Node(ClipboardItem data)
        {
            Data = data;
            Next = null;
        }
    }
}