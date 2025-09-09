using System;

namespace LibrarySystem
{
    public class TextBook : LibraryItem
    {
        private string publisher;
        public string Publisher { get => publisher; }

        public TextBook(int id, string title, string publisher) : base(id, title, ItemType.TextBook)
        {
            this.publisher = publisher;
        }

        public override string GetDetails()
        {
            return $"The textbook's Title is {Title} and its Publisher is {Publisher}";
        }
    }
}