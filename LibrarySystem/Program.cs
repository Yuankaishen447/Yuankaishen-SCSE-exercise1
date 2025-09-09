using System;

namespace LibrarySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            LibraryManager library = new LibraryManager();

            library.AddItem(new Novel(1, "The Legend of the Blue Silver Grass", "Tang Jia San Shao"));
            library.AddItem(new Magazine(2, "National Geographic", 12345678));
            library.AddItem(new TextBook(3, "Physics", "Jiangsu Phoenix Education Publishing House Co., Ltd"));

            Member alice = new Member("Alice");
            Member bob = new Member("Bob");

            library.RegisterMember(alice);
            library.RegisterMember(bob);

            library.ShowCatalog();

            LibraryItem item1 = library.FindItemById(1);
            alice.BorrowItem(item1);

            LibraryItem item2 = library.FindItemById(2);
            alice.BorrowItem(item2);

            LibraryItem item3 = library.FindItemById(3);
            alice.BorrowItem(item3);

            LibraryItem item4 = new Novel(4, "Battle Through the Heavens", "Potato Tiancan");
            alice.BorrowItem(item4);

            alice.ReturnItem(item1);
        }
    }
}