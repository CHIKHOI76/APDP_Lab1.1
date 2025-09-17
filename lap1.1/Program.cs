using Lap1._1;

namespace Lab1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Book book = new Book("C# Programming", 29.99m, 10, "John Doe");
            book.SellCopy();
            book.OrderCopies(5);
            Console.WriteLine(book.ToString());

            Magazine magazine = new Magazine("Tech Monthly", 5.99m, 20, 10, 1);
            magazine.SellCopy();
            magazine.AdjustQty(10);
            magazine.RecNewIssue();
            magazine.SellCopy();
            Console.WriteLine(magazine.ToString());

        }
    }
}
