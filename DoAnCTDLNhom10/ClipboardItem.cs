using System;

namespace DoAnCTDLNhom10
{
    public class ClipboardItem
    {
        public string Content { get; set; }
        public int Length { get; set; }
        public DateTime CopiedTime { get; set; }

        public ClipboardItem(string content)
        {
            Content = content;
            Length = content.Length;
            CopiedTime = DateTime.Now;
        }

        public override string ToString()
        {
            return Content;
        }
    }
}