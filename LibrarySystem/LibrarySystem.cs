// See https://aka.ms/new-console-template for more information
namespace LibrarySystem
{
    public enum ItemType
    {Novels,Magazine,TextBook}

    public abstract class LibraryItem
    {
        private int id;
        private string title;
        private ItemType type;

        public int Id { get => id; } 
        public string Title { get => title; } 
        public ItemType Type { get => type; } 

        protected LibraryItem(int id, string title, ItemType type)
        {
            this.id = id;
            this.title = title;
            this.type = type;
        }

        public abstract string GetDetails();
    }
}
